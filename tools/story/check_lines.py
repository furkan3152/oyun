"""Do the lines of the game hold together? Reads every file in StreamingAssets/lines and says what is wrong with it.

    python3 tools/story/check_lines.py            all files, exit code 1 if something is wrong
    python3 tools/story/check_lines.py --seconds  also the length of every recording, by voice
    python3 tools/story/check_lines.py --lines DIR --extra FILE.json   another folder; more lines on top (id -> line)

Rules: docs/tasarim/04-line-format.md. The same rules stop a build in game/Assets/OneWatching/Editor/LineImporter.cs.
"""
import argparse, collections, glob, json, os, re, sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
STREAM = os.path.join(ROOT, 'game', 'Assets', 'StreamingAssets')
CODE = os.path.join(ROOT, 'game', 'Assets', 'OneWatching')
FIELDS = {'who', 'text', 'tts', 'dir', 'beat', 'user', 'speaker', 'voice', 'when', 'kind', 'spot', 'audio_ref', 'audio_note', 'vo', 'group', 'note', 'tone', 'where', 'caption', 'order', 'choice'}
WHO = {'danny', 'mom', 'zoe', 'nell', 'sam', 'ricky', 'pa', 'detective', 'crowd', 'peeky', 'chat', 'note', 'ui'}
USERS = {'user_4471829', 'rkowalski_', 'deb.from.shoes', 'tina_m', 'bigwalt', 'marcy.g', 'coach_phil', 'hallmonitor', 'sleepy_vic', 'notkevin', 'jojo.wav', 'lena_kay', 'softpretzel_', 'nightshift_kat', 'zoes_lawyer'}
ACTIONS = re.compile(r'\{([^}]*)\}')
BEAT = re.compile(r'^(sys|(c[0-9]|co[0-9]|end|ep|coop|epilogue)(\.[A-Za-z0-9_]+)*)$')
LONGEST, WORDS = 11.0, 22
# Syllables a second, measured against finished recordings: Danny 2.4 s for his intro, his mother 4.4 s for "And I'd say, don't look at it".
PACE = {'danny': 4.9, 'zoe': 5.1, 'mom': 4.4, 'guard': 3.6, 'guard_young': 4.0, 'ricky': 4.5, 'nell': 4.7, 'sam': 4.6, 'officer_a': 4.6, 'officer_b': 4.6, 'kid': 4.3, 'danny_age_7': 4.3, 'dad': 4.2, 'pa': 3.6, 'dispatcher': 5.0, 'whisper': 3.8, 'clerk': 4.0, 'crowd_player': 4.0, 'crowd_woman': 4.0, 'woman_outside': 3.4}
# Names of the first night that the second one, for two players, may not give away.
SECRETS = re.compile(r'\b(Sam|Sammy|Nell|1996|tape|contest|sister|unique)\b', re.I)
# He is a man of 29. Nobody calls him that, with one exception.
YOUNG = re.compile(r"\b(kid|kiddo|son|boy|dude|bro)\b", re.I)
YOUNG_OK = {'bark_chat_sanity_05', 'e4_gary_18', 'c4_07_detective_04', 'c4_07_detective_05', 'mom_vm4_mom_03', 'c1_01_chat_06', 'c2_04_n01_04', 'c2_06_n03_06'}


def voice(x): return x.get('voice') or x.get('who')
def spoken(x): return x.get('tts') or x['text']


def syllables(word):
    w = re.sub(r"[^a-z']", '', word.lower()); w = re.sub(r"'(s|d|m|ll|re|ve|t)$", '', w)
    if not w: return 1
    n = len(re.findall(r'[aeiouy]+', re.sub(r'(?<=[^aeioul])e$|(?<=[^aeiouytd])ed$|(?<=[^aeiouysxzcg])es$', '', w)))
    return max(1, n)


def seconds(x):
    """How long the line takes to say: syllables, a stop at every mark, a little air at both ends."""
    t = re.sub(r'\[[^\]]*\]', '', spoken(x)).replace('\u2019', "'"); s = sum(map(syllables, re.findall(r"[A-Za-z0-9']+", t))) / PACE.get(voice(x), 4.6)
    if re.search(r'whisper|barely|hardly any voice', x.get('dir', ''), re.I): s *= 1.12
    body = t.strip().rstrip('.!?\u2014 '); s += .5 * len(re.findall(r'\.\.\.', body)) + .32 * len(re.findall(r'(?<!\.)[.!?](?=[\s"])', body)) + .12 * len(re.findall(r'[,;:\u2014]', body))
    return round(s + .3, 1)


class Check:
    def __init__(s): s.bad, s.note = [], []
    def need(s, ok, text):
        if not ok: s.bad.append(text)
        return ok


def load(folder, c, extra=None):
    lines, home = {}, {}
    for f in sorted(glob.glob(os.path.join(folder, '*.json'))) + ([extra] if extra else []):
        name = os.path.basename(f)
        def pairs(p, name=name):
            for k, n in collections.Counter(k for k, _ in p).items(): c.need(n == 1, f'{name}: {k} is written {n} times')
            return dict(p)
        try: d = json.load(open(f, encoding='utf-8'), object_pairs_hook=pairs)
        except ValueError as e: c.need(False, f'{name}: no JSON ({e})'); continue
        for k, x in d.items():
            if not c.need(isinstance(x, dict), f'{name}: {k} is no line'): continue
            if f != extra: c.need(k not in lines, f'{k} is in {home.get(k)} and in {name}')
            lines[k], home[k] = x, name
    return lines, home


def shape(lines, home, c, voices, actions):
    for k, x in lines.items():
        n = f'{home[k]}: {k}'; t = x.get('text'); vo = x.get('vo'); ui = home[k].startswith('ui_')
        c.need(re.fullmatch(r'[a-z0-9_.]+', k), f'{n}: small letters, digits, _ and . only'); c.need(isinstance(t, str) and t.strip(), f'{n}: no text')
        t = t if isinstance(t, str) else ''; c.need(set(x) <= FIELDS, f'{n}: unknown field {sorted(set(x) - FIELDS)}'); c.need(vo is None or isinstance(vo, bool), f'{n}: vo is true or false')
        c.need(ui or x.get('who'), f'{n}: nobody says it'); c.need(not x.get('who') or x['who'] in WHO, f"{n}: unknown who {x.get('who')}")
        if x.get('who') == 'chat': c.need(x.get('user') in USERS, f"{n}: unknown chat name {x.get('user')}")
        c.need(ui and not x.get('beat') or BEAT.match(x.get('beat') or ''), f"{n}: beat {x.get('beat')}")
        if x.get('user') == 'user_4471829': c.need(t == t.lower(), f'{n}: she writes no capitals'); c.need(not re.search(r'\w,\s|;', t), f'{n}: she writes " . " and no comma')
        for hole in ACTIONS.findall(t):
            c.need(re.fullmatch(r'[A-Za-z_]+', hole), f'{n}: hole {{{hole}}} has no name')
            if hole[:1].isupper(): c.need(hole in actions, f'{n}: no such key in the game: {hole}')
        r = x.get('audio_ref')
        if r: c.need(r in lines and lines[r].get('vo') is True, f'{n}: audio_ref {r} is no recorded line'); c.need(not vo, f'{n}: audio_ref and a recording of its own')
        if x.get('spot'): c.need(re.fullmatch(r'N(0[1-9]|10)', x['spot']), f"{n}: spot {x['spot']}")
        if YOUNG.search(t) and k not in YOUNG_OK and x.get('who') not in ('ui', 'note'): c.need(False, f'{n}: "{YOUNG.search(t).group()}", and he is 29')
        if re.match(r'co\d_', k) and not k.startswith('co_') and SECRETS.search(t): c.need(False, f'{n}: gives away the first night: {SECRETS.search(t).group()}')
        if not vo: continue
        d = x.get('dir', ''); c.need(len(d.split()) >= 4, f'{n}: spoken, and the voice is told nothing'); w = len(spoken(x).split()); c.need(w <= WORDS, f'{n}: {w} words in one breath')
        s = seconds(x); c.need(s <= LONGEST, f'{n}: about {s} s, more than {LONGEST:.0f}'); c.need(not re.search(r'\d', spoken(x)), f'{n}: digits; write in tts how they are said')
        if voice(x) not in voices: c.note.append(f'{n}: the voice {voice(x)} is not in tools/tts/cast.json yet')


LITERAL = re.compile(r'"((?:c\d_|co\d?_|e\d_|ep_|t\d_|note_|mom_|bark_|core_|mind_|death_|who_|sr_|content_|cap_)[a-z0-9_]*)"')
SPOKEN_OF = re.compile(r'\bT\.S\("([a-z0-9_]+)"[,)]|StoryContext\.T\("([a-z0-9_]+)"\)')
NOT_LINES = {'cap_boy', 'note_dale', 'note_phonebill', 'note_9', 'note_1', 'note_2', 'note_3', 'note_contestants', 'mind_book', 'mind_last', 'mind_seen', 'mind_seen_new', 'mom_called', 'mom_vm', 'death_mannequin', 'death_peeky', 'note_4', 'note_99', 'co4_04_chat_01', 'note_11', 'content_warning_seen', 'sr_best_', 'sr_gold_', 'sr_time_', 'sr_seed_'}  # counters, sounds, save fields, ids a test makes up, and props (a cap, the papers that lie about); note_11 is the number of c4_01_note_01


def used(lines, c):
    """Every id the code writes out exists; every beginning it adds a number to has at least one line."""
    for folder, _, files in os.walk(CODE):
        for f in files:
            if not f.endswith('.cs'): continue
            src = re.sub(r'(?m)(?<![:"])//.*$', '', open(os.path.join(folder, f), encoding='utf-8', errors='replace').read()); test = 'Tests' in folder
            for m in list(LITERAL.finditer(src)) + list(SPOKEN_OF.finditer(src)):
                k = next(g for g in m.groups() if g); at = f'{f}:{src.count(chr(10), 0, m.start()) + 1}'
                if k in lines or k in NOT_LINES or test and m.re is LITERAL and re.match(r'(note|mom|c\d|co\d)', k): continue
                c.need(any(x.startswith(k + ('' if k.endswith('_') else '_')) for x in lines), f'{at} names {k}, and there is no such line')
    for i in range(1, 11): c.need(f'note_{i:02}' in lines and f'note_{i:02}_title' in lines, f'note_{i:02} and its title: the reader counts from 1 to 10')
    for n in range(1, 25): c.need(f'death_title_{n:02}' in lines, f'death_title_{n:02} is missing')


def data(lines, c):
    e = json.load(open(os.path.join(STREAM, 'endings.json'), encoding='utf-8')); m = json.load(open(os.path.join(STREAM, 'mind.json'), encoding='utf-8'))
    for x in e.get('endings', []) + (e.get('coop') or {}).get('endings', []):
        for k in ('title', 'filmed_by'): c.need(x.get(k) in lines, f"endings.json: {x.get('id')} has no line {x.get(k)}")
    beats = set()
    def walk(o):
        if isinstance(o, dict):
            for k, v in o.items(): beats.add(v) if k == 'beat' and isinstance(v, str) else walk(v)
        elif isinstance(o, list): [walk(v) for v in o]
        elif isinstance(o, str) and re.fullmatch(r'(mind|bark|c\d_\d\d|cap|ui)_[a-z0-9_]+', o): c.need(o in lines or not re.search(r'_\d\d$', o), f'mind.json names {o}, and there is no such line')
    walk(m); have = {x.get('beat', '') for x in lines.values()}
    for b in beats: c.need(b in have or any(h.split('_')[0] == b.split('_')[0] for h in have), f'mind.json: no line of the scene {b}')


def main():
    a = argparse.ArgumentParser(); a.add_argument('--lines', default=os.path.join(STREAM, 'lines')); a.add_argument('--extra'); a.add_argument('--seconds', action='store_true'); o = a.parse_args(); c = Check()
    lines, home = load(o.lines, c, o.extra); voices = set(json.load(open(os.path.join(ROOT, 'tools', 'tts', 'cast.json'), encoding='utf-8'))['voices'])
    src = open(next(os.path.join(p, 'GameInput.cs') for p, _, f in os.walk(CODE) if 'GameInput.cs' in f), encoding='utf-8').read(); enum = re.search(r'enum GameAction\s*\{(.*?)\}', src, re.S); actions = set(re.findall(r'\b([A-Z]\w*)\b', re.sub(r'//.*|/\*.*?\*/', '', enum.group(1)))) if enum else set()
    shape(lines, home, c, voices, actions); used(lines, c); data(lines, c); files = collections.OrderedDict()
    for k, x in lines.items(): f = files.setdefault(home[k], [0, 0]); f[0] += 1; f[1] += bool(x.get('vo'))
    for f, (n, v) in files.items(): print(f'{f:<20}{n:5} lines{v:5} spoken')
    print(f"{'':<20}{len(lines):5} lines{sum(v for _, v in files.values()):5} spoken")
    if o.seconds:
        by = collections.defaultdict(lambda: [0, 0.0])
        for x in lines.values():
            if x.get('vo'): b = by[voice(x)]; b[0] += 1; b[1] += seconds(x)
        for v, (n, s) in sorted(by.items(), key=lambda y: -y[1][1]): print(f'{v:<18}{n:4} takes{s:8.1f} s')
    for n in sorted(set(c.note)): print('  note:', n)
    for b in dict.fromkeys(c.bad): print('  WRONG:', b)
    print(f'{len(dict.fromkeys(c.bad))} wrong'); return 1 if c.bad else 0


if __name__ == '__main__': sys.exit(main())
