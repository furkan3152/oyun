#!/opt/bl/bin/python
"""Builds the prop library. usage: build.py [--no-ao] [--cache DIR] [type|module ...]   (nothing = everything)
Writes game/Assets/Art/Props/Models/<type>.fbx, catalog.json (sizes, parts, colliders), materials.json; caches .blend per type for previews."""
import sys, os, json, time
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import bpy, addon_utils
import lib
from lib import *
MODS = ['m_shop', 'm_toys', 'm_tech', 'm_mall', 'm_play', 'm_food', 'm_service', 'm_studio', 'm_chapel', 'm_home', 'm_small']
MODS += ['w2_tools', 'w2_backhouse', 'w2_toilets', 'w2_blood']   # second wave: things held in the hand, backstage, washrooms, blood
MODS += ['w2_home', 'w2_home_shops', 'w2_home_small', 'w2_eastwing', 'w2_edges']   # Bellamy's Home, the East Wing, Level P, small things of the chapters
MODS += ['w3_merge', 'w3_small', 'w3_home', 'w3_cars']   # third wave: what the chapters and the endings still asked for
MODS += ['w4_duo']   # the night for two
CAT = os.path.join(ART, 'catalog.json')
def u(v): return [round(-v[0], 3), round(v[2], 3), round(-v[1], 3)]
def main():
    a = sys.argv[1:]; ao = '--no-ao' not in a; cache = a[a.index('--cache') + 1] if '--cache' in a else '/tmp/ow_props_cache'; want = [x for i, x in enumerate(a) if not x.startswith('--') and (i == 0 or a[i - 1] != '--cache')]
    os.makedirs(cache, exist_ok=True); os.makedirs(ART + '/Models', exist_ok=True); addon_utils.enable('io_scene_fbx')
    mod_of = {}
    for m in MODS:
        if os.path.exists(f'{HERE}/{m}.py'): n0 = set(REG); __import__(m); mod_of.update({k: m for k in set(REG) - n0})
    todo = [t for t in REG if not want or t in want or mod_of[t] in want]; cat = json.load(open(CAT)) if os.path.exists(CAT) else {}; types = cat.get('types', {})
    bad = []
    for t in todo:
        t0 = time.time(); bpy.ops.wm.read_factory_settings(use_empty=True); lib._img.clear(); fn, o = REG[t]; p = Prop(t)
        try: fn(p)
        except Exception as e: import traceback; bad.append(t); print('FAILED', t, repr(e), traceback.format_exc().strip().splitlines()[-4:-1]); continue
        objs = finish(p, ao=ao and o.get('ao', True), sharp=o.get('sharp', 48), ground=not o.get('wall', False), ao_dist=o.get('ao_dist'), recenter=o.get('recenter', True), weld=o.get('weld'))
        bpy.ops.object.select_all(action='DESELECT'); [ob.select_set(True) for ob in objs]; bpy.context.view_layer.objects.active = objs[0]
        bpy.ops.export_scene.fbx(filepath=f'{ART}/Models/{t}.fbx', use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL', use_space_transform=True, bake_space_transform=True, axis_forward='-Z', axis_up='Y', object_types={'MESH'}, mesh_smooth_type='OFF', use_mesh_modifiers=False, colors_type='LINEAR', bake_anim=False, add_leaf_bones=False, path_mode='STRIP', use_metadata=False)
        bpy.data.libraries.write(f'{cache}/{t}.blend', set(objs), fake_user=True)
        cols = None
        if p.colliders: cols = [[*u((c[0] + p.off.x, c[1] + p.off.y, c[2] + p.off.z + c[5] / 2)), round(c[3], 3), round(c[5], 3), round(c[4], 3)] for c in p.colliders]
        types[t] = dict(size=[round(p.size.x, 3), round(p.size.z, 3), round(p.size.y, 3)], tris=p.tris, cat=mod_of[t][2:], wall=o.get('wall', False), parts={ob.name: u(ob.location) for ob in objs}, materials=sorted({m.name for ob in objs for m in ob.data.materials}), colliders=cols, **({'extra': p.extra} if p.extra else {}))
        print(f'{t:24s} {p.tris:6d} tris  size {types[t]["size"]}  parts {len(objs)} mats {len(types[t]["materials"])}  {time.time()-t0:.1f}s', flush=True)
    types = {k: types[k] for k in REG if k in types}
    doc = dict(units='metres, Unity local space: x right, y up, z forward (front). Pivot = bottom centre of the bounding box; wall props have their back plane at z = -size.z/2.', files='Models/<type>.fbx, scale 1, rotation 0. More than one part: root object with children named as in "parts" (value = pivot position).',
               colliders='null = one box (0,size.y/2,0,size). Else list of boxes [cx,cy,cz,sx,sy,sz].', vertexColor='rgb = ambient occlusion (linear, multiply)', uv0='main', uv1='box projection in metres for T_props_detail (R smoothness variation, G dirt mask, B scratches); on parts named screen_* uv1 = 0..1 over the screen (use it for render textures / video)')
    json.dump(dict(_doc=doc, types=types), open(CAT, 'w'), indent=1)
    allm = {m for t in types.values() for m in t['materials']}
    # The lighter versions (lighter.py) are made from the finished models: those of a rebuilt prop are out of date and leave the catalog, the others stay, with their materials.
    old = json.load(open(ART + '/materials.json'))['materials'] if os.path.exists(ART + '/materials.json') else {}; kept = {m: old[m] for t in types.values() for v in t.get('light', {}).values() for m in v.get('materials', ()) if m not in allm and m in old}
    stale = [t for t in todo if any(os.path.exists(f'{ART}/Models/{t}_{k}.fbx') for k in ('near', 'far', 'shade'))]
    print('if mats.py changed: lighter.py --stale, then lighter_check.py for the same names')
    if stale: print('NOW RUN lighter.py AND THEN lighter_check.py', *stale)
    from mats import MATS
    json.dump(dict(_doc=dict(textures='Textures/<file>; *_A sRGB albedo, *_N OpenGL normal (Y+), *_MS linear (rgb metallic, a smoothness); final albedo = baseColor(sRGB hex) x baseMap x vertexColor', tiling='multiply UV0', detail='strength of T_props_detail on UV1', emission='linear HDR colour, multiplied by baseMap when present; scale with zone power', surface='opaque|transparent|cutout'), materials={**{m: (MATS[m] if m in MATS else lib._poster_mat(m)) for m in sorted(allm)}, **kept}), open(ART + '/materials.json', 'w'), indent=1)
    if bad: print('FAILED TYPES', bad)
    print('types', len(types), 'tris', sum(t['tris'] for t in types.values()))
main()
