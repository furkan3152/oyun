#!/usr/bin/env python3
"""All sources and licence texts in one file that goes with the game, and a check that the rolling credits name them.
python3 tools/dev/licences.py [--check]     writes game/Assets/StreamingAssets/THIRD-PARTY.txt; --check: writes nothing, ends with 1 if the file is old
Both ways end with 1 if a source or a licence of docs/tech/credits-*.md has no line in the credits of the game."""
import glob, json, os, re, sys
R = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')); OUT = R + '/game/Assets/StreamingAssets/THIRD-PARTY.txt'; FONTS = R + '/game/Assets/Art/UI/Fonts'
MIT = """Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE."""
# what a document may name -> what the rolling credits must say then. Tools that leave nothing in the game are no concern of a player.
SAY = {'ambientcg.com': 'ambientCG', 'polyhaven.com': 'Poly Haven', 'makehumancommunity.org': 'MakeHuman Community', 'extensions.blender.org/add-ons/mpfb': 'MakeHuman Community', 'universal-animation-library': 'Quaternius', 'opengameart.org': 'OpenGameArt', 'archive.org': 'Internet Archive',
       'nps.gov': 'National Park Service', 'LDNOOBW': 'Shutterstock', 'VoxCPM2': 'VoxCPM2', 'Newtonsoft': 'Json.NET', 'dejavu-fonts': 'DejaVu', 'unity.com': 'Unity', 'JetBrains Mono': 'JetBrains Mono', 'Caladea': 'Caladea', 'Inter Display': 'Inter', '(MRT)': 'MRT', 'Namuhekam': 'Namuhekam', 'spamrakuen': 'spamrakuen'}
LICENCES = {r'CC0': 'CC0 1.0', r'CC.BY.4\.0(?! \(model)': 'CC BY 4.0', r'OFL|Open Font License': 'SIL', r'\bMIT\b': 'MIT', r'[Pp]ublic domain': 'public domain', r'Apache': 'Apache'}
SITE = re.compile(r'https?://(?:www\.)?([^/\s)|]+)'); KNOWN = ('ambientcg.com', 'polyhaven.com', 'makehumancommunity.org', 'extensions.blender.org', 'opengameart.org', 'archive.org', 'nps.gov', 'creativecommons.org', 'github.com', 'huggingface.co', 'unity.com', 'dejavu-fonts.github.io')
def docs(): return {os.path.basename(f): open(f, encoding='utf-8').read() for f in sorted(glob.glob(R + '/docs/tech/credits-*.md'))}
def shipped(name, t): return t.split('## Tools used for casting')[0] if name == 'credits-voices.md' else t
def plain(cell): return re.sub(r'\s+', ' ', re.sub(r'`|\*\*', '', cell)).strip()
def rows(t):
    for l in t.splitlines():
        if not l.startswith('|') or re.match(r'\|[\s:|-]+\|$', l): continue
        c = [plain(x) for x in l.strip().strip('|').split('|')]; u = next((x for x in c if 'http' in x), None)
        if u: yield c, u
def write():
    D = docs(); o = ['1 WATCHING', 'Things in this game that somebody else made, where they come from, and on what terms. Everything else was made for it.', '']
    def head(s): o.extend(['', '=' * 72, s, '=' * 72, ''])
    head('WORD LIST (CC BY 4.0)'); o += ['"List of Dirty, Naughty, Obscene, and Otherwise Bad Words", (c) Shutterstock, Inc.', 'https://github.com/LDNOOBW/List-of-Dirty-Naughty-Obscene-and-Otherwise-Bad-Words', 'Licensed under Creative Commons Attribution 4.0 International: https://creativecommons.org/licenses/by/4.0/', 'Changed: parts of the English, Turkish, German, Spanish and French lists, without the mild and the ambiguous words, stored as hashes.', 'The authors of the list have nothing to do with this game. The list comes without any warranty.']
    head('VOICES'); o += ['Every voice in this game is synthetic, made with VoxCPM2 (OpenBMB, https://huggingface.co/openbmb/VoxCPM2, Apache License 2.0) and our own crackle.', 'No real person\'s voice was used or imitated. The model itself is not part of the game.']
    head('FOUND MATERIAL (CC0 1.0 or public domain)'); o += ['CC0 1.0: https://creativecommons.org/publicdomain/zero/1.0/. No thanks are asked for; they are due all the same.']; seen = set()
    for n, t in D.items():
        if n in ('credits-voices.md', 'credits-code.md', 'credits-ui.md'): continue
        l = []
        for c, u in rows(t):
            if c[0].lower() == 'title': continue
            a = c[1] if n == 'credits-sfx.md' else c[0] if n != 'credits-peeky.md' else c[1]; link = next(iter(re.findall(r'https?://[^\s)]+', u)), ''); k = (a, link)
            if k in seen: continue
            seen.add(k); l.append(f'  {c[0]}, {a}' if n == 'credits-sfx.md' else f'  {a}'); l[-1] += '\n      ' + link
        if l: o += ['', {'env': 'Surfaces', 'sfx': 'Sounds'}.get(n[8:-3], n[8:-3].capitalize()) + ':'] + l
    head('LETTERS (SIL Open Font License 1.1)'); ofl = None
    for f in sorted(glob.glob(FONTS + '/Licenses/*.txt')):
        t = open(f, encoding='utf-8').read().replace('\r', ''); i = t.index('This Font Software is licensed'); o += [t[:i].strip(), '']; ofl = ofl or t[i:].strip()
    o += [ofl, '', 'Drawn into pictures and signs, no font file is part of the game: Inter, JetBrains Mono, Caladea (SIL Open Font License 1.1), DejaVu (Bitstream Vera licence).']
    head('CODE'); o += ['Json.NET, Copyright (c) 2007 James Newton-King, The MIT License (MIT)', '', MIT, '', 'Made with Unity. Unity is a trademark of Unity Technologies, which has no part in this game.', '']
    return '\n'.join(o)
def check():
    J = json.load(open(R + '/game/Assets/StreamingAssets/lines/ui_credits.json', encoding='utf-8')); roll = '\n'.join(v['text'] for k, v in J.items() if re.match(r'ui_credits_\d\d$', k)); low = roll.lower().replace('\n', ' '); bad = []; n = 0
    for d, t in docs().items():
        t = shipped(d, t)
        for k, want in SAY.items():
            if k.lower() in t.lower(): n += 1; bad += [] if want.lower() in low else [f'{d} names {k}, the credits do not say "{want}"']
        for k, want in LICENCES.items():
            t2 = re.sub(r'Not used:.*', '', t)
            if re.search(k, t2): n += 1; bad += [] if want.lower() in low else [f'{d} has something under {want}, the credits do not say so']
        for s in SITE.findall(t):
            if not any(s == q or s.endswith('.' + q) for q in KNOWN): bad.append(f'{d}: {s} is a source nobody has told this check about')
    fonts = {re.split(r'[-.]', os.path.basename(f))[0].lower() for f in glob.glob(FONTS + '/*.ttf')}; flat = re.sub(r'[^a-z0-9]', '', low)
    for f in sorted(fonts): n += 1; bad += [] if f in flat else [f'font {f} is in the game and not in the credits']
    return n, bad
if __name__ == '__main__':
    t = write(); old = open(OUT, encoding='utf-8').read() if os.path.exists(OUT) else ''; n, bad = check()
    if '--check' in sys.argv: bad += [] if t == old else ['THIRD-PARTY.txt is older than the documents: run this without --check']
    elif t != old: open(OUT + '.new', 'w', encoding='utf-8').write(t); os.replace(OUT + '.new', OUT)
    [print('MISSING', b) for b in bad]; print(f'LICENCES {n} looked at, {len(bad)} missing; file of {len(t)} characters'); sys.exit(1 if bad else 0)
