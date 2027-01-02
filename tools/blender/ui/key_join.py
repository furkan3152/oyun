"""Strips of key_set.py --crop -> whole sheets: /opt/bl/bin/python key_join.py DIR NAME STRIP,STRIP,... (from left to right, each overlaps the next by 2*16 pixels)"""
import sys, glob, os, numpy as np, bpy
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); import menu_grade as G
d, n, strips = sys.argv[1], sys.argv[2], sys.argv[3].split(','); O = 16
for f in sorted(glob.glob(f'{d}/{strips[0]}_*.exr')):
    l = os.path.basename(f)[len(strips[0]) + 1:-4]; p = [G.exr(f'{d}/{s}_{l}.exr') for s in strips]; p = [a[:, (O if i else 0):(-O if i < len(p) - 1 else None)] for i, a in enumerate(p)]; a = np.concatenate(p, 1).astype(np.float32)
    h, w, c = a.shape; a = np.dstack([a[..., :3], np.ones((h, w, 1), np.float32)]) if c >= 3 else np.dstack([np.repeat(a[..., :1], 3, 2), np.ones((h, w, 1), np.float32)])
    im = bpy.data.images.new('s', w, h, alpha=True, float_buffer=True, is_data=True); im.pixels.foreach_set(a[::-1].ravel()); im.filepath_raw = f'{d}/{n}_{l}.exr'; im.file_format = 'OPEN_EXR'; im.save(); bpy.data.images.remove(im); e = float(np.abs(G.exr(f'{d}/{n}_{l}.exr')[..., :3] - a[..., :3]).max()); assert e < .02 * max(1, float(a.max())), ('not what was put in', l, e); print('SHEET', l, w, h)
