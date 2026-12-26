"""chart-aware clean-up of a baked map: OIDN sees narrow islands (trims, frames, pipes) as noise borders, so islands thinner than ~2x WIDE px are blurred
inside their own outline. Island ids are rasterised from UV2 of the cached zone. Used by bake.finish()."""
import os, numpy as np, bpy
from PIL import Image, ImageDraw
CACHE = '/tmp/claude-0/s/282951432626/scratchpad/env/zones'
def labels(z, size):
    f = f'{CACHE}/raw/{z}_{size}.lab.npy'; b = f'{CACHE}/{z}.blend'
    if os.path.exists(f) and os.path.getmtime(f) > os.path.getmtime(b): return np.load(f)
    with bpy.data.libraries.load(b) as (src, dst): dst.meshes = src.meshes
    im = Image.new('I', (size, size), 0); d = ImageDraw.Draw(im); base = 1
    for me in dst.meshes:
        if not me or 'Lightmap' not in me.uv_layers: continue
        n = len(me.loops); uv = np.empty(n * 2, np.float32); me.uv_layers['Lightmap'].data.foreach_get('uv', uv); uv = uv.reshape(-1, 2); st = np.empty(len(me.polygons), np.int32); me.polygons.foreach_get('loop_start', st); T = uv[st[:, None] + np.arange(3)]
        _, k = np.unique(np.round(T.reshape(-1, 2) * size * 8).astype(np.int64) @ np.array([1 << 20, 1]), return_inverse=True); k = k.reshape(-1, 3); lab = np.arange(k.max() + 1)
        while True:
            m = lab[k].min(1); new = lab.copy(); np.minimum.at(new, k.ravel(), np.repeat(m, 3)); new = new[new]
            if (new == lab).all(): break
            lab = new
        c = lab[k[:, 0]] + base; base += len(lab); P = T * size - .5; P[..., 1] = size - 1 - P[..., 1]
        for t, i in zip(P.tolist(), c.tolist()): d.polygon([tuple(q) for q in t], fill=i, outline=i)
    for me in list(dst.meshes): me and bpy.data.meshes.remove(me)
    a = np.asarray(im).astype(np.int32); _, a = np.unique(a, return_inverse=True); a = a.reshape(size, size).astype(np.int32); np.save(f, a); return a
def blur(v, m, r):
    """masked gaussian, separable"""
    x = np.arange(-2 * r, 2 * r + 1); g = np.exp(-x * x / (2. * r * r)).astype(np.float32); q = np.dstack([v * m[..., None], m.astype(np.float32)])
    for ax in (0, 1): q = np.apply_along_axis(np.convolve, ax, np.pad(q, [(2 * r, 2 * r) if i == ax else (0, 0) for i in range(3)]), g, 'valid')
    return q[..., :3] / np.maximum(q[..., 3:], 1e-6)
def clean(a, z, wide=7):
    from scipy import ndimage as nd
    L = labels(z, a.shape[0]); a = a.copy(); dt = nd.distance_transform_edt(L > 0); sl = nd.find_objects(L); mx = nd.maximum(dt, L, np.arange(1, L.max() + 1)); done = 0
    hit = np.zeros(L.shape, bool)
    for i, s in enumerate(sl):
        if s is None or mx[i] > wide: continue
        m = L[s] == i + 1; w = max(2, min(6, int(round(mx[i] * .8 + 1)))); v = np.minimum(a[s], np.percentile(a[s][m], 90, axis=0) * 1.5 + 1e-4); b = blur(v, m, w); a[s][m] = b[m]; hit[s] |= m; done += 1
    # refill the padding around the cleaned islands from the nearest cleaned texel
    d, ix = nd.distance_transform_edt(L == 0, return_indices=True); near = (L == 0) & (d <= 4) & hit[ix[0], ix[1]]; a[near] = a[ix[0][near], ix[1][near]]; return a, done
