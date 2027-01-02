"""Fewer materials for the lighter rooms: every material of a mesh is a draw, and a weak phone has 450 of them. What differs in little but its colour (plastic, enamel and leaves; wall paint; carpet; cloth) becomes one material, the colour goes into the points; metals, painted and stained woods likewise, matched by the mean of their pictures.
Never touched: what glows, what is clear, printed pictures, terrazzo (its shader is another), and mat_plastic_black, of which the eyes of the sign over the shops are made (Merged.Ink)."""
import os
import numpy as np
from .mats import M, mat, ALIAS
TEX = os.path.abspath(os.path.dirname(os.path.abspath(__file__)) + '/../../../../game/Assets/Art/Textures')
#            set of pictures                    metal  smooth nstr
for n, s, w in (('plain', 'smooth', (0, .95, .5)), ('paint', 'paint', (0, .95, 1.)), ('metal', 'steelwork', (.92, .95, .8)), ('wood', 'veneer', (0, 1., .8)), ('carpet', 'carpet', (0, .3, 1.)), ('cloth', 'velvet', (0, .3, 1.)), ('vinyl', 'leather', (0, 1., 1.)), ('block', 'block', (0, 1., 1.)), ('glaze', 'glaze_bone', (0, 1., 1.))):
    mat('mat_lean_' + n, s, '#ffffff', 1., *w, vao=1, **({'metal': dict(nset='brasswork', mset='brasswork'), 'wood': dict(nset='oak', mset='oak'), 'glaze': dict(nset='glaze', mset='glaze')}.get(n, {})))
KEEP = ('mat_plastic_black',); DARK = .012      # darker than this eight bits a colour are too few
WHOLE = {k: 'metal' for k in ('mat_brass', 'mat_steel', 'mat_steel_env', 'mat_steel_worn', 'mat_darkmetal', 'mat_chrome')} | {'mat_ceil_white': 'paint', 'mat_wood_smoked': 'wood', 'mat_wood_black': 'wood', 'mat_wood_fume': 'wood'}
SETS = dict(smooth='plain', laminate='plain', paint='paint', veneer='wood', carpet='carpet', velvet='cloth', leather='vinyl', block='block')
CRUMBS = 2.5      # square metres in the whole room: less than this of a material goes along with the plain ones, whatever picture it had
_mean = {}
def lin(h): h = h.lstrip('#'); return np.array([(c / 12.92) if c <= .04045 else ((c + .055) / 1.055) ** 2.4 for c in (int(h[i:i + 2], 16) / 255 for i in (0, 2, 4))])
def mean(s):
    if s not in _mean:
        from PIL import Image
        a = np.asarray(Image.open(f'{TEX}/{s}_a.jpg').convert('RGB').resize((256, 256), Image.BOX), float) / 255; _mean[s] = np.where(a <= .04045, a / 12.92, ((a + .055) / 1.055) ** 2.4).mean((0, 1))
    return _mean[s]
def of(name, area=1e9):
    """the common material and the colour of the points, or None: it stays as it is"""
    d = M[name]
    if name in KEEP or d['emi'] or d.get('alpha', 1) < 1 or d.get('through') or name.startswith('mat_lean_') or any(w in name for w in ('terrazzo', 'poster', 'glass')) or max(lin(d['col']) * mean(d['set'])) < DARK: return None
    k = WHOLE.get(name) or SETS.get(d['set']) or ('glaze' if d['set'].startswith('glaze_') else None) or ('metal' if d['set'] in ('brushed', 'brasswork', 'steelwork') and d['metal'] > .6 else None)
    if k == 'plain' and d['metal'] > .2 or k == 'paint' and name != 'mat_ceil_white' and d['smooth'] < .7: k = None      # chromed, zinc, foil; lime
    if not k and area < CRUMBS: k = 'metal' if d['metal'] > .5 else 'plain'
    if not k: return None
    t = 'mat_lean_' + k; return t, np.clip(lin(d['col']) * mean(d['set']) / mean(M[t]['set']), 0, 1)
def join(objs):
    """gives the parts of a room the common materials and their points the colours; returns the names that are new"""
    import bpy
    from . import blend
    area = {}; new = set()
    for o in objs:
        if o.type != 'MESH': continue
        a = np.empty(len(o.data.polygons), np.float32); o.data.polygons.foreach_get('area', a); m = np.empty(len(a), np.int32); o.data.polygons.foreach_get('material_index', m)
        for i, x in enumerate(o.data.materials): area[x.name] = area.get(x.name, 0) + float(a[m == i].sum())
    for o in objs:
        if o.type != 'MESH': continue
        me = o.data; m = np.empty(len(me.polygons), np.int32); me.polygons.foreach_get('material_index', m); names = [x.name for x in me.materials]; to = [of(n, area[n]) or (n, np.ones(3)) for n in names]; keep = list(dict.fromkeys(t for t, _ in to)); new |= {t for t in keep if t.startswith('mat_lean_')}
        c = np.concatenate([np.array([q for _, q in to]), np.ones((len(to), 1))], 1)[m]; at = me.color_attributes.new('Col', 'FLOAT_COLOR', 'CORNER'); at.data.foreach_set('color', np.repeat(c, 3, 0).astype(np.float32).ravel()); me.materials.clear(); [me.materials.append(blend.material(n)) for n in keep]; me.polygons.foreach_set('material_index', np.array([keep.index(t) for t, _ in to], np.int32)[m]); me.update()
    return new
