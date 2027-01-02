"""lighting.json -> docs/tasarim/06-lighting-plan.md. The words between the tables stand here; every number comes from the file.   python3 doc.py"""
import json, os, re, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import rig, design as D
J = rig.load(); O = os.path.join(rig.ROOT, 'docs/tasarim/06-lighting-plan.md'); S, Z, A, B, F = J['states'], J['zones'], J['lamps'], J['beats'], J['fittings']
def table(head, rows): return '| ' + ' | '.join(head) + ' |\n|' + '---|' * len(head) + '\n' + '\n'.join('| ' + ' | '.join(str(c).replace('|', '/').replace('\n', ' ') for c in r) + ' |' for r in rows) + '\n'
def code(x): return f'`{x}`'
def num(v): return f'{v:g}'
def lev(c): return ', '.join(f'{k} {num(v)}' if v != 1 else k for k, v in c.items())
def circuits(s):
    c = dict(s['circuits']); sh = {k: v for k, v in c.items() if k.startswith('shop_')}; r = {k: v for k, v in c.items() if k not in sh}; t = lev(r); g = {}
    for k, v in sh.items(): g.setdefault(v, []).append(k[5:])
    return t + ''.join('; shops ' + (f'at {num(v)}: ' if v != 1 else 'full: ') + (', '.join(k) if len(k) < 8 else 'all eight') for v, k in g.items())
def cost(b):
    L = rig.beat(J, b); return len(L)
def fitting_rows():
    for k, f in F.items(): yield code(k), f['what'], f['where'], num(f['kelvin']) + ' K' if f.get('kelvin') else f['hex'], f['form'], num(f['intensity']), num(f['range']), f"{num(f['angle'])} / {num(f.get('inner', 0))}" if f.get('angle') else '-', num(f['lens']), f['strike'], f['use'], 'yes' if f['shadow'] else 'no'
def state_rows():
    for k, s in S.items(): yield code(k), s['title'], s['when'], circuits(s), f"signs {num(s['battery']['sign'])}, heads {num(s['battery']['heads'])}", f"moon {num(s['sky']['moon'])}, glass {num(s['sky']['glass']['level'])} {s['sky']['glass']['hex']}, sun {num(s['sky']['sun'])}", s['note']
def post_rows():
    for k, s in S.items(): p = s['post']; yield code(k), s['engine_preset'], num(p['postExposure']), num(p['contrast']), num(p['saturation']), f"{num(p['temperature'])} / {num(p['tint'])}", p['colorFilter'], f"{p['splitShadows']} {p['splitHighlights']} {num(p['splitBalance'])}", num(p['bloomIntensity']), num(p['vignette']), num(p['grain']), f"{s['fog']['hex']} {num(s['fog']['density'])}", f"{s['ambient']['sky']} {s['ambient']['ground']} x{num(s['ambient']['level'])}"
def zone_rows():
    for z, q in Z.items():
        g = [sum(l['g'] == i for l in q['lamps']) for i in range(6)]; n = sum(g); yield code(z), q['district'], q['kind'], q['circuit'], q.get('section', '-'), q['ceiling'], q['fit'], f"{n} ({'/'.join(map(str, g))})" if n else '0', f"{num(q['bake']['main'])} / {num(q['bake']['emer'])}"
def lamp_rows():
    for i, l in A.items():
        if i.startswith('lamp_home_'): continue
        yield code(i), l['room'], l['fit'], l['source'], ' '.join(num(v) for v in l['pos']), ' '.join(num(v) for v in l['aim']) if l.get('aim') else '-', l['hex'], num(l['intensity']), num(l['range']), f"{num(l['angle'])}/{num(l['inner'])}" if l.get('angle') else 'all round', 'yes' if l['shadow'] else 'no'
def beat_text():
    ch = None
    for b, e in B.items():
        c = b.split('.')[0]
        if c != ch: ch = c; yield '\n### ' + ({'c0': 'Prologue', 'end': 'Endings'}.get(c) or 'Chapter ' + c[1:]) + '\n'
        L = ', '.join(code(i) + (f' {num(v)}' if v != 1 else '') for i, v in e['lamps'].items() if i != e['key']); o = '; '.join(f"`{z}` ceiling {num(v['main'])}" + (f" with gang {', '.join(map(str, v['gangs']))}" if v['gangs'] else ', no pools') for z, v in (e.get('zones') or {}).items())
        yield f"**{b}** · state `{e['state']}` · key `{e['key']}` · {cost(b)} lamps, shadows from {', '.join(code(x) for x in e['shadow']) or 'none'}\n- Silhouette: {e['silhouette']}. Eye: {e['eye']}.\n- Walk: {e['walk']}. Hiding: {e['hide']}.\n- Changes: {e['change']}.\n- Also burning: {L or 'nothing'}." + (f' Taken over: {o}.' if o else '') + '\n'
def seq_text():
    for k, q in J['sequences'].items(): yield f"**{k}** ({q['beat']}, {num(q['seconds'])} s) {q['title']}. Flash rule: {q['flashes']}.\n" + '\n'.join('- ' + ' · '.join(str(x) for x in r if x != '') for r in q['steps']) + '\n'
def district_text():
    for k, d in J['districts'].items(): yield f"**{k}. {d['name']}** · key {d['key']}, shadow {d['shadow']}, contrast {num(d['contrast'])}\n- Day: {d['by_day']}. Night: {d['by_night']}. Dead: {d['dead']}.\n- Accent: {d['accent']}. Rule: {d['rule']}.\n"
def hide_rows():
    H = J['hides']; q = {}
    for h in H.values(): q.setdefault((h['quality'], h['reads']), []).append(h['room'])
    for (a, t), r in sorted(q.items(), key=lambda x: ['good', 'fair', 'poor', 'cover'].index(x[0][0])): yield a, len(r), t
def proof_rows():
    for v in json.load(open(HERE + '/proof.json')): yield v['view'], v['beat'], v['key'], f"{v['black']} %", v['middle'], v['bright']
FILL = dict(
    proof=lambda: table(['View', 'Beat', 'Key light', 'Black', 'Middle grey (0-255)', 'Brightest hundredth'], proof_rows()),
    fittings=lambda: table(['Fitting', 'What', 'Where', 'Colour', 'Form', 'Intensity', 'Range m', 'Angle / inner', 'Lens', 'Strike', 'Use', 'Shadow'], fitting_rows()),
    strikes=lambda: '\n'.join(f'- `{k}`: {v}' for k, v in J['strike'].items()) + '\n', districts=lambda: '\n'.join(district_text()),
    states=lambda: table(['State', 'Name', 'When', 'Circuits', 'Battery', 'Sky', 'Reading'], state_rows()), post=lambda: table(['State', 'Preset now', 'Post exposure', 'Contrast', 'Saturation', 'Temp / tint', 'Filter', 'Split: shadows, highlights, balance', 'Bloom', 'Vignette', 'Grain', 'Fog (exp2)', 'Ambient sky, ground, level'], post_rows()),
    branches=lambda: table(['Circuit', 'Fed by', 'Returns', 'Branches'], [(code(k), v['fed_by'] or '-', v['back'] or '-', '; '.join(f'`{a}` {b}' for a, b in (v.get('branches') or {}).items()) or '-') for k, v in J['circuits'].items()]),
    zones=lambda: table(['Zone', 'District', 'Kind', 'Circuit', 'Section', 'Ceiling', 'Fitting', 'Lamps (gang 0/1/2/3/4/5)', 'Bake main / emer'], zone_rows()),
    lamps=lambda: table(['Lamp', 'Room', 'Fitting', 'Source', 'Position', 'Aim', 'Colour', 'Int.', 'Range', 'Cone', 'Shadow'], lamp_rows()), beats=lambda: '\n'.join(beat_text()), sequences=lambda: '\n'.join(seq_text()), hides=lambda: table(['Quality', 'Places', 'What the light says'], hide_rows()),
    trims=lambda: ', '.join(f'{k} {v:+.2f}' for k, v in D.TRIM.items() if v), budget=lambda: table(['Item', 'Value'], [(k.replace('_', ' '), v if not isinstance(v, (dict, list)) else json.dumps(v)) for k, v in J['budget'].items()]),
    counts=lambda: f"{len(Z)} rooms, {len(F)} fittings, {len(S)} states, {len(A)} story lamps, {sum(len(q['lamps']) for q in Z.values())} ceiling lamps, {len(J['heads'])} battery heads, {len(B)} beats, {len(J['sequences'])} sequences", most=lambda: '%d lamps in %s' % max((cost(b), b) for b in B), laws=lambda: '\n'.join(f"- {k.replace('_', ' ')}: {v}" for k, v in J['laws'].items()) + '\n')
if __name__ == '__main__':
    t = open(HERE + '/plan.txt').read(); m = set(re.findall(r'\{\{(\w+)\}\}', t)) - set(FILL); assert not m, m
    for k, f in FILL.items():
        if '{{' + k + '}}' in t: t = t.replace('{{' + k + '}}', f().rstrip('\n'))
    open(O, 'w').write(t); print(O, len(t) // 1024, 'KB')
