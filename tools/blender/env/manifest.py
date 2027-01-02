"""Collects everything the game needs into game/Assets/Art/Env/manifest.json (see docs in _doc).  python3 manifest.py [--layout FILE]
--layout: for another plan than the game's the list is made from <cache>/fbx and <cache>/lightmaps and written to <cache>/manifest.json; paths inside are those of the game"""
import os, sys, json; HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from lib import mats, lean
ROOT = os.path.abspath(HERE + '/../../..'); ART = ROOT + '/game/Assets/Art'; from lib.arch import CACHE as _C, OTHER; CACHE = _C + '/zones'; ENV = _C + '/fbx' if OTHER else ART + '/Env'; LMS = _C + '/lightmaps' if OTHER else ART + '/Lightmaps'; DJ = _C + '/doors.json' if OTHER else HERE + '/doors.json'; OUT = _C + '/manifest.json' if OTHER else ART + '/Env/manifest.json'
def main():
    import build; build.registry()      # the files in zones/ bring materials of their own; without them the game paints those surfaces grey
    zones = {}; used = set(); lows = False; old = json.load(open(OUT))['zones'] if os.path.exists(OUT) else {}
    for f in sorted(os.listdir(ENV)):
        if not f.endswith('.fbx') or f.startswith('door_') or f.endswith('_low.fbx'): continue
        n = f[:-4]; p = f'{CACHE}/{n}.json'
        if not os.path.exists(p):
            if n in old: zones[n] = old[n]
            continue
        j = json.load(open(p)); used |= set(j['mats']); z = dict(mesh=n, fbx=f'Env/{f}', main=f'{n}_main', emer=f'{n}_emer', lm_main=f'Lightmaps/{n}_main.exr', lm_emer=f'Lightmaps/{n}_emer.exr', main_scale=1, emer_scale=1, rgbm=False, exponent=1, size=j['size'], tris=j['tris'], texels_per_m=j['density'])
        if os.path.exists(f'{LMS}/{n}_day.exr'): z.update(day=f'{n}_day', lm_day=f'Lightmaps/{n}_day.exr', day_scale=1)
        z.update(fixtures=j['fixtures'], cols=j['cols'])
        for k in ('glass', 'rail_glass', 'sky_glass', 'extra', 'named', 'heads', 'parts'):
            if j.get(k): z[k] = j[k]
        if os.path.exists(f'{ENV}/{n}_low.fbx'): z['low'] = n + '_low'; lows = True
        zones[n] = z
    D = json.load(open(DJ)) if os.path.exists(DJ) else dict(doors={}, models={})
    for m in D['models'].values(): used |= set(m['mats'])
    if lows: used |= {n for n in mats.M if n.startswith('mat_lean_')}      # the light rooms wear these
    lost = sorted(u for u in used if u not in mats.M and u not in mats.ALIAS)
    if lost: raise SystemExit(f'materials that nobody describes: {lost}')
    M = {}
    for n, d in mats.M.items():
        if n in mats.ALIAS or n == 'emi_screens' or (n not in used and not any(mats.ALIAS.get(u) == n for u in used)): continue
        s = d['set']; e = {k: v for k, v in d.items() if v is not None and k != 'light'}; e['files'] = {k: f'Textures/{t}' for k, t in (('albedo', f'{s}_a.jpg'), ('normal', f"{d.get('nset') or s}_n.jpg"), ('mask', f"{d.get('mset') or d.get('nset') or s}_m.png")) if os.path.exists(f'{ART}/Textures/{t}')}; M[n] = e
    doc = dict(space='positions are layout space: metres, x east, y up, z south. FBX: 1 unit = 1 m, object transform = identity, vertices in world position; Unity shows (x, y, -layout.z)',
               lightmap='<zone>_<layer>.exr: linear half-float RGB, no alpha, top row first. UV2 (Unity uv1/TEXCOORD1), v up. value = light leaving a white matt surface (irradiance / pi), so colour = albedo * (main.rgb * main_scale * mainPower * tint + emer.rgb * emer_scale * emerPower). No gamma, no RGBM. Import as linear (sRGB off), clamp, BC6H, mips off or box with 1 px gutter',
               materials='set -> Textures/<set>_a.jpg sRGB albedo, <nset|set>_n.jpg OpenGL (Y+) normal, <mset|nset|set>_m.png linear (R metallic, G AO, B height, A smoothness). final albedo = col * map, metallic = metal, smoothness = A * smooth, nstr = normal strength, tile = metres per repeat (UV0 is ALREADY divided by it: material tiling stays 1). emi = sRGB emission colour, estr = its radiance (same units as the lightmap), layer = zone power it follows, etex = emission picture, alpha < 1 = transparent',
               fixtures='lamp positions for the moving light pool; intensity = watts of the bake light', cols='colliders for solid things that are only in the room models', parts='a large room lies in the FBX as several objects of about 13 m, each with its box; always = runs along the whole room (long walls, skirtings), never leave it out', low='FBX with fewer triangles for the weakest phones, same light maps, same names of objects', rail_glass='[[x,z],[x,z],y0,y1]', sky_glass='quads [x,y,z] x4', glass='["esc", outline [[x,y]..], z]: escalator side panels', doors='doorId -> model; pivot bottom centre of the leaf, hinge edge -x, free edge +x, both faces finished')
    json.dump(dict(_doc=doc, zones=zones, materials=M, doors=D['doors'], door_models={k: dict(w=v['w'], h=v['h'], tris=v['tris']) for k, v in D['models'].items()}), open(OUT + '.new', 'w'), indent=1); os.replace(OUT + '.new', OUT); print('MANIFEST', len(zones), 'zones', len(M), 'materials', len(D['doors']), 'doors')
if __name__ == '__main__': main()
