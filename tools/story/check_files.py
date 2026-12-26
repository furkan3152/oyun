"""The part of simulate.py that needs no players: do the files fit together? Called by simulate.py; prints one block."""
import glob, json, os, re
from design import short

NEW_VOICES = {'guard_young'}                                                        # announced in 09, section 7, not yet in tools/tts/cast.json
FIELDS = {'who', 'user', 'speaker', 'voice', 'text', 'dir', 'vo', 'beat', 'when', 'where', 'audio_ref', 'audio_note', 'caption', 'choice', 'group', 'kind', 'note', 'order', 'spot', 'tts'}
plain = lambda t: re.sub(r'[^a-z0-9 ]', '', re.sub(r"[’']", '', t.lower().replace('\n', ' '))).split()

def run(d, need, notes):
    print('\nFILES: ids, JSON, beats, places\n' + '-' * 31); old, new, where = {}, {}, {}
    streaming = os.path.join(d.root, 'game', 'Assets', 'StreamingAssets')
    for f in glob.glob(os.path.join(streaming, 'lines', '*.json')) + glob.glob(os.path.join(d.root, 'docs', 'tasarim', 'lines-next', '*.json')) + [os.path.join(streaming, 'endings.json')]:
        def pairs(p, f=f):
            twice = {k for k, _ in p if sum(k == x for x, _ in p) > 1} if len(p) < 40 or len({k for k, _ in p}) < len(p) else set(); need(not twice, f'{os.path.basename(f)}: written twice: {", ".join(sorted(twice))}'); return dict(p)
        json.load(open(f, encoding='utf-8'), object_pairs_hook=pairs)
    for files, into in ((d.line_files, old), (d.next_files, new)):
        for f, lines in files.items():
            for k, x in lines.items(): need(k not in where, f'line {k} is in {where.get(k)} and in {f}'); where[k] = f; into[k] = x
    lines = old | new; beats = set(d.beats) | d.optional | d.scenes | {x.get('beat') for x in old.values()}; users = {x['user'] for x in old.values() if x.get('user')}; who = {x['who'] for x in old.values()}; retired, moved = set(d.retired), {}
    # ---- the new lines
    for k, x in new.items():
        need(set(x) <= FIELDS, f'{k}: unknown field {set(x) - FIELDS}'); need(x.get('who') in who, f"{k}: unknown who {x.get('who')}"); need(x.get('beat') in beats, f"{k}: unknown beat {x.get('beat')}"); need(bool(x.get('text', '').strip()), f'{k}: no text')
        if x['who'] == 'chat': need(x.get('user') in users, f"{k}: unknown user {x.get('user')}")
        if x.get('vo'): need(x.get('dir'), f'{k}: spoken without a direction'); need(len(x['text'].split()) <= 22, f"{k}: {len(x['text'].split())} words in one take")
        if 'voice' in x: need(x['voice'] in d.voices | NEW_VOICES, f"{k}: unknown voice {x['voice']}")
        if 'audio_ref' in x: r = x['audio_ref']; need(r in lines and lines[r].get('vo') and r not in retired, f'{k}: audio_ref {r} is no recorded line'); need(not x.get('vo'), f'{k}: audio_ref and own recording')
    # ---- lists for the owner of the old lines
    for r in d.moved: need(len(r) == 3 and r[0] in old, f'moved.txt: {r[0]} does not exist'); need(r[1] in FIELDS, f'moved.txt: unknown field {r[1]}'); need(r[1] != 'beat' or r[2] in beats, f'moved.txt: unknown beat {r[2]}'); need((r[0], r[1]) not in moved, f'moved.txt: {r[0]} {r[1]} twice'); moved[(r[0], r[1])] = r[2]; need(r[0] not in retired, f'{r[0]} is moved and retired')
    for r in d.retired: need(r in old, f'retired.txt: {r} does not exist')
    # ---- endings.json against 09
    rules = d.rules; menus = {re.sub('`', '', r[1]) for r in __import__('design').table(d.e09, '## 5. The menu')}
    for e in d.endings:
        for k in ('window', 'scene'): need(e[k] in beats, f"{e['id']}: unknown {k} {e[k]}")
        for k in ('title', 'filmed_by'): need(e[k] in lines and e[k] not in retired, f"{e['id']}: no line {e[k]}")
        need(e.get('epilogue') in ('middle', 'after', 'coda'), f"{e['id']}: epilogue is middle, after or coda, not {e.get('epilogue')}"); need(e['menu'] in menus, f"{e['id']}: menu trace {e['menu']} is not in 09, section 5")
    need(4 <= len(d.endings) <= 5, f'{len(d.endings)} endings, 4 or 5 were asked for'); need(len({e['id'] for e in d.endings}) == len(d.endings) and [e['order'] for e in d.endings] == list(range(1, len(d.endings) + 1)), 'endings.json: ids or order')
    T = __import__('design').table; strip = lambda c: c.replace('`', '').strip()
    need([(strip(r[1]), strip(r[2]), strip(r[3])) for r in T(d.e09, '### 2.3')] == [(e['id'], short(e['window']), e['when']) for e in d.endings], '09, 2.3 and endings.json say different things'); need([(strip(r[0]), strip(r[1])) for r in T(d.e09, '### 2.2')][:2] == [(e['id'], e['when']) for e in d.texts][:2], '09, 2.2 and endings.json say different things')
    for k, v in d.counts.items(): need(sorted(d.tables[k]) == sorted(v), f'{k}: 09, 2.1 and endings.json list different beats'); [need(b in d.known or b == 'pose' or b in {short(o) for o in d.optional}, f'{k}: unknown beat {b}') for b in v]
    for r in T(d.e09, '| Night | clips'): pass
    nights = T(d.e09, '**Tests to add:**')
    for r in nights:
        v = d.fresh(); v |= dict(clips_night=int(r[1]), night_answers=int(r[2]), night_refusals=int(r[3]), night_returns=int(r[4]), doll_in_bag=r[5] == 'yes'); v['night_text'] = d.text(v); stays = r[6] == 'yes' and d.offers('end.3_number_eight', v); v |= dict(plinth_seconds=d.plinth if stays else 5, plinth_input=stays, hand_taken=r[7] == 'yes')
        got = next(x for x in (d.ending(short(w), v) for w in d.windows) if x); title = {'end.4_red_light': 'Red Light', 'end.6_morning': 'Morning', 'end.5_viral': 'Viral', 'end.3_number_eight': 'Number 8', 'end.7_take_his_hand': 'Take His Hand'}[got]; need(title == r[8], f'09, test night "{r[0]}": the rules give {title}, the table says {r[8]}')
    # ---- 10: slots and chances
    need(len(d.slots) == 14, f'{len(d.slots)} slots'); [need(b in d.known, f'10, slot {i}: unknown beat {b}') for i, b, *_ in d.slots]; [need(b in d.known or b == 'c4.90', f'10, 1.3: unknown beat {b}') for b in d.chances]; order = [short(b) for b in d.beats]; need([order.index(b) for _, b, *_ in d.slots] == sorted(order.index(b) for _, b, *_ in d.slots), '10: slots are not in the order of the night')
    first = {}
    for b in sorted(d.chances, key=lambda b: order.index(b) if b in order else 99): [first.setdefault(h, []).append(b) for h in d.chances[b]]
    # ---- every id that 09, 10 and 11 mention
    places = set().union(*(d.layout[k] for k in ('anchors', 'hide', 'pose', 'doors', 'rooms', 'windows') if isinstance(d.layout[k], dict))); named = lines.keys() | places | beats | set(rules['variables']) | menus | {e['id'] for e in d.texts} | {f for f in FIELDS} | users | NEW_VOICES | set(d.rules['endings'][0]); heard = [plain(x['text']) for x in lines.values()] + [plain(r[2]) for r in d.moved if r[1] == 'text']; joined = '\n'.join(' '.join(h) for h in heard); unknown, quotes, silent, signs = set(), 0, [], []
    for name, text in (('09', d.e09), ('10', d.m10), ('11', d.c11)):
        prose = re.sub(r'```.*?```', '', text, flags=re.S)
        for tok in re.findall(r'`([^`\n]+)`', prose):
            if re.fullmatch(r'[a-z]+\d*(?:_[a-z0-9]+)+', tok) and tok not in named: unknown.add(f'{name}: {tok}')
            if re.fullmatch(r'(?:c\d|end|ep)\.\w+', tok) and tok not in beats and tok not in d.known and tok not in {short(x) for x in d.optional}: unknown.add(f'{name}: {tok}')
        for b in set(re.findall(r'\bc[0-5]\.\d\d\b', prose)): need(b in d.known or b in {short(x) for x in d.optional | d.scenes}, f'{name}: beat {b} does not exist')
        for row in prose.split('\n'):
            if row.startswith(('| `end.', '**Code:**')): continue                                      # "told to a friend" is nobody's line
            for q in row.split('"')[1::2] if name == '09' else ():
                if len(plain(q)) < 3: continue
                quotes += 1; silent += [q for part in re.split(r'\s*(?:\.\.\.|—)\s*', q) if len(plain(part)) >= 3 and ' '.join(plain(part)) not in joined]
            for q in row.split('`')[1::2]:                                                # what stands on a screen or a sign
                if ' ' in q and not re.search(r'[{}<>=\[\]()|]|×|\.json|python3|simulate|^-|\*', q) and ' '.join(plain(q)) not in joined: signs.append(f'{name}: {q}')
    if unknown: notes.append('names in the documents that are no line, place, beat or variable: ' + ', '.join(sorted(unknown)))
    need(not signs, 'texts on screens and signs that no line file has: ' + ' / '.join(dict.fromkeys(signs)))
    need(not silent, f'09 quotes sentences that are in no line file: ' + ' / '.join(dict.fromkeys(silent)))
    print(f'{len(old):,} lines in the game, {len(new)} new ones ({sum(bool(x.get("vo")) for x in new.values())} to record), {len(d.moved)} moved, {len(retired)} retired. {len(d.beats)} beats and {len(d.scenes)} new scenes. {len(nights)} test nights of 09 give the ending the table says.')
