"""One material less for every plain colour: what the second wave painted with a material of its own now lies in a flat cell of the palette and shares the material of its surface class.
Loaded by build.py before the props are built. `python3 w3_merge.py` paints the cells into T_props_palette.png (run it again after `make_prints.py palette`)."""
import os
from mats import MATS, PAL, PAL_N, rgb
CELLS = dict(dark=('matte', '141414'), rubber=('matte', '1B1B1C'), offblack=('matte', '26262A'), garment2=('leaf', '1F2D27'), offwhite=('plastic', 'D8CFBC'), white=('plastic', 'E4E0D6'), firebox=('plastic', '7A2B28'), hood=('plastic', 'C9C2B0'), enamel=('gloss', 'ECE7DC'))
for k, (_, h) in CELLS.items(): PAL.setdefault('w2_' + k, h)   # appended: the cells before them keep their places
MERGED = {'mat_w2h_' + k: ('mat_pal_' + s, 'w2_' + k) for k, (s, _) in CELLS.items()}; MERGED['mat_mirror'] = ('mat_w2h_mirror', None)
def patch():
    import lib
    if getattr(lib.Prop, 'merged', False): return
    old = lib.Prop.add
    def add(s, vs, fs, mat, col=None, uv=None, *a, **k):
        if mat in MERGED and mat not in s.remap: mat, col = MERGED[mat]; uv = None if mat.startswith('mat_pal') else uv
        return old(s, vs, fs, mat, col, uv, *a, **k)
    lib.Prop.add = add; lib.Prop.merged = True
if __name__ == '__main__':
    from PIL import Image
    f = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../../game/Assets/Art/Props/Textures/T_props_palette.png'); im = Image.open(f).convert('RGB'); c = im.width // PAL_N; K = list(PAL)
    for k in CELLS: i = K.index('w2_' + k); im.paste(rgb(PAL['w2_' + k]), (i % PAL_N * c, i // PAL_N * c, (i % PAL_N + 1) * c, (i // PAL_N + 1) * c))
    im.save(f, optimize=True); print(im.size, [K.index('w2_' + k) for k in CELLS])
else: patch()
