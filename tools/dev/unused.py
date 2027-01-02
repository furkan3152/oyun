#!/usr/bin/env python3
"""Which files of game/Assets/Art and game/Assets/Audio does nothing ask for? python3 tools/dev/unused.py [--all]
The game finds things by file name. A name counts as used when it stands whole in the code, the data, a style sheet, another asset (also inside a model), or when
a piece of text in the code is its beginning, at least 5 letters long, and the rest is a number or a name that is built while the game runs. The second kind is shown
with --all: it may still be unused. A list to look at, not one to delete by."""
import os, re, sys, collections
R = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../..')); A = R + '/game/Assets'
TEXT = ('.cs', '.json', '.uss', '.uxml', '.mat', '.asset', '.shader', '.hlsl', '.tss', '.prefab', '.unity', '.txt'); SKIP = ('.meta', '.md', '.txt')
files, words, lits = [], collections.defaultdict(set), set()
for d, _, fs in os.walk(A):
    for f in fs:
        p = os.path.join(d, f); rel = p[len(A) + 1:]; e = os.path.splitext(f)[1].lower()
        if rel.startswith(('Art/', 'Audio/')) and e not in SKIP and '/Licenses/' not in rel: files.append(rel)
        if '/Tests/' in rel or f == 'AssetCatalog.asset': continue
        if e in TEXT or e == '.fbx':
            s = open(p, 'rb').read().decode('latin-1')
            for w in set(re.findall(r'[A-Za-z0-9_@\-]{3,}', s)): words[w.lower()].add(rel)
            if e == '.cs':
                for l in re.findall(r'"((?:[^"\\\n]|\\.)*)"', s):
                    for q in re.split(r'\{[^}]*\}', l): lits.add(q.lower())
guid = collections.defaultdict(set)
for d, _, fs in os.walk(A):
    for f in fs:
        if f.endswith(('.mat', '.asset', '.prefab', '.unity', '.meta', '.uss', '.tss')) and f != 'AssetCatalog.asset':
            p = os.path.join(d, f)
            for g in set(re.findall(r'guid: ?=?([0-9a-f]{32})|guid=([0-9a-f]{32})', open(p, encoding='utf-8', errors='ignore').read())): guid[g[0] or g[1]].add(p)
pres = {l for l in lits if (len(l) >= 5 or len(l) == 4 and l[-1] == '_') and re.fullmatch(r'[a-z0-9_]+', l)}
def layout_name(s): return re.sub(r'_(far|near|shade|low|lod\d)$', '', s)                # the lighter models follow their thing
def bare(s): return re.sub(r'_(a|n|m|mos|bc|e|h|s|orm|ao|main|emer|dir|d)$', '', s)        # a texture is found by its material
none, built = [], []
for rel in sorted(files):
    st = os.path.splitext(os.path.basename(rel))[0]; n = st.lower(); g = re.search(r'guid: ([0-9a-f]{32})', open(A + '/' + rel + '.meta').read()).group(1) if os.path.exists(A + '/' + rel + '.meta') else None
    own = {rel}; c = {n, layout_name(n), bare(n), re.sub(r'_(\d+|[a-z])$', '', n) if rel.startswith('Audio') else n, re.sub(r'^(t_|m_)', '', bare(n))}
    if any(words.get(x, set()) - own for x in c) or (g and {x for x in guid.get(g, ()) if x != A + '/' + rel + '.meta'}): continue
    b = [n[:i] for i in range(len(n) - 1, 3, -1) if n[:i] in pres]; (built if b else none).append((rel, b[0] if b else ''))
def show(t, l):
    print(f'{t}: {len(l)} files, {sum(os.path.getsize(A + "/" + r) for r, _ in l) / 1e6:.1f} MB')
    for r, b in l: print(f'  {os.path.getsize(A + "/" + r) // 1024:6d} KB  {r}' + (f'   (begins like "{b}")' if b else ''))
print(len(files), 'files looked at'); show('asked for by nothing', none)
if '--all' in sys.argv: show('name may be built by the code', built)
else: print(len(built), 'more whose name may be built by the code: --all')
