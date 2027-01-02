#!/usr/bin/env python3
"""Checks every id the story code uses against the layout and the line files. Exit 1 when something does not exist.
usage: python3 tools/story/check_refs.py [--list]   (--list prints the props, sounds, animations and characters the scenes expect)
OW_LAYOUT=<file>: against another plan of the building."""
import glob, json, os, re, sys
ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'); G = os.path.join(ROOT, 'game', 'Assets')
layout = json.load(open(os.environ.get('OW_LAYOUT') or os.path.join(G, 'StreamingAssets', 'layout.json')))
places = {**layout['anchors'], **layout['hide'], **layout['pose']}; doors = set(layout['doors']); rooms = set(layout['rooms']); lines = {}
for f in glob.glob(os.path.join(G, 'StreamingAssets', 'lines', '*.json')) + glob.glob(os.path.join(ROOT, 'game', 'story', 'lines', '*.json')): lines.update(json.load(open(f, encoding='utf-8')))
bad = []; used = set(); expect = {k: set() for k in ('prop', 'sfx', 'loop', 'anim', 'person', 'texture')}; beats = set(); saved = set()
S = r'"([^"\\]*)"'
def lit(expr): return re.findall(S, expr)
for f in sorted(glob.glob(os.path.join(G, 'OneWatching', 'Story', '**', '*.cs'), recursive=True)):
    name = os.path.relpath(f, os.path.join(G, 'OneWatching')); src = open(f, encoding='utf-8').read()
    def need(ok, what, id, at): 
        if not ok: bad.append(f'{name}:{src.count(chr(10), 0, at) + 1}: {what} "{id}" does not exist')
    for m in re.finditer(r'\b(?:StoryContext\.)?(?:Pos|Up|At|SfxAt)\(' + S, src):
        if m.group(0).lstrip('StoryContext.').startswith('SfxAt') or 'SfxAt' in m.group(0): continue
        if name.endswith('Bedroom.cs'): continue
        need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\bAt = ' + S, src): need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\b(?:Go|HideIn|EnterPose)\(' + S, src): need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\b(?:Day|Night)\(c, ' + S, src): need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\bInteract\(' + S + ', ' + S, src): need(m.group(2) in places, 'place', m.group(2), m.start())
    for m in re.finditer(r'\bFix\([\w.]+, ' + S, src): need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\bObjective\(' + S + ', ' + S, src): need(m.group(2) in places, 'place', m.group(2), m.start())
    for m in re.finditer(r'\bnew\(\d+, ' + S + ', ' + S, src): need(m.group(1) in places, 'place', m.group(1), m.start())
    for m in re.finditer(r'\bDoor\(' + S, src): need(m.group(1) in doors, 'door', m.group(1), m.start())
    for m in re.finditer(r'"((?:d_\w+ ?)+)"', src):
        for d in m.group(1).split(): need(d in doors, 'door', d, m.start())
    for m in re.finditer(r'"((?:c\d|e\d|mom_vm\d|bark|story_ui|who)_\w+?)"', src):
        i = m.group(1); used.add(i); need(i in lines or i.endswith('_') and any(k.startswith(i) for k in lines) or i.startswith('bark_') and any(k.startswith(i + '_') for k in lines) or i == 'bark_stray', 'line', i, m.start())
    for m in re.finditer(r'\bId = "((?:c\d\.|end\.)\w+)"', src): beats.add(m.group(1)); saved |= {m.group(1)} if 'Checkpoint = true' in src[m.start():m.start() + 90] else set()
    for m in re.finditer(r'\bSpawn\(([^;]*?), ', src): expect['prop'] |= {x for x in lit(m.group(1))}
    for m in re.finditer(r'\bProp\(' + S, src): expect['prop'].add(m.group(1))
    if name.endswith('Bedroom.cs'): expect['prop'] |= set(re.findall(r'\bAt\(' + S, src))
    for m in re.finditer(r'\b(?:Sfx|SfxAt)\(([^;]*?)[,)]', src): expect['sfx'] |= set(lit(m.group(1)))
    for m in re.finditer(r'\b(?:Loop|LoopAt)\(' + S, src): expect['loop'].add(m.group(1))
    for m in re.finditer(r'\b(?:Anim|Play|PlayAnim|SetPose)\(' + S, src): expect['anim'].add(m.group(1))
    for m in re.finditer(r'\bPerson\(' + S, src): expect['person'].add(m.group(1))
    for m in re.finditer(r'Texture2D>\(([^)]*)\)', src): expect['texture'] |= set(lit(m.group(1)))
# the endings for two stand in a document of their own (16)
sheet = open(os.path.join(ROOT, 'docs', 'tasarim', '02-beat-sheet.md'), encoding='utf-8').read(); planned = set(re.findall(r'^### ((?:c\d|end)\.\w+)', sheet, re.M)) | set(re.findall(r'^### .*\(`(\w+\.\w+)`\)', sheet, re.M)) | set(re.findall(r'\bend\.co_\w+', open(os.path.join(ROOT, 'docs', 'tasarim', '16-two-player-and-modes.md'), encoding='utf-8').read())); done = {b.split('.')[0] for b in beats if b.startswith('c')}
for b in sorted(beats - planned): bad.append(f'beat "{b}" is not in the beat sheet')
elsewhere = {'c1.07b_supper', 'c4.92_normal_album'}      # not beats of their own: Endings.Home.cs, and the album in the phone
for b in sorted(p for p in planned if p.split('.')[0] in done and p not in beats and p not in elsewhere): bad.append(f'beat "{b}" is planned but not written')
for i, l in sorted(lines.items()):
    p = re.match(r'(c\d)_', i)
    if p and p.group(1) in done and i not in used and l.get('who') != 'note': print(f'unused line: {i}  ({l.get("text", "")[:50]!r})')
print(f'{len(beats)} beats, {len(used)} lines used, {len(places)} places known'); [print(b) for b in bad]
if '--list' in sys.argv: [print(k + ':', ' '.join(sorted(v))) for k, v in expect.items()]
sys.exit(1 if bad else 0)
