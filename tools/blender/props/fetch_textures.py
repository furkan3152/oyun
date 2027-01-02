#!/usr/bin/env python3
"""Downloads CC0 materials from ambientcg.com and converts them for the props (albedo, GL normal, metallic+smoothness).
usage: fetch_textures.py [cache_dir]. Also writes docs/tech/credits-props.md."""
import os, sys, io, zipfile, urllib.request
import numpy as np
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, '..', '..', '..')
OUT = os.path.join(ROOT, 'game/Assets/Art/Props/Textures'); CACHE = sys.argv[1] if len(sys.argv) > 1 else os.path.expanduser('~/.cache/ow_props')
# name: (ambientcg id, mode, size) mode: keep = original colour, tint = neutral grey-scale albedo that is multiplied by the material colour
SRC = dict(wood_light=('Wood095', 'keep', 1024), wood_mid=('Wood092', 'keep', 1024), wood_dark=('Wood060', 'keep', 1024), wood_raw=('Wood096', 'keep', 1024),
 steel=('Metal009', 'tint', 512), rust=('Rust009', 'keep', 1024), paintworn=('PaintedMetal012', 'keep', 1024), cardboard=('Cardboard004', 'keep', 1024), marble=('Marble012', 'keep', 1024),
 concrete=('Concrete034', 'tint', 1024), rock=('Rock030', 'keep', 1024), leather=('Leather037', 'tint', 512), denim=('Fabric077', 'keep', 512), plaid=('Fabric080', 'keep', 512),
 weave=('Fabric036', 'tint', 512), knit=('Fabric085', 'tint', 512), fleece=('Fabric084', 'tint', 1024), velvet=('Fabric023', 'tint', 512))
def main():
    os.makedirs(CACHE, exist_ok=True); os.makedirs(OUT, exist_ok=True)
    cred = ['# Credits: props', '', 'Every downloaded asset used by the props. All other prop textures (palette, prints, posters, grunge) are drawn by `tools/blender/props/make_prints.py`.', '', '| Asset | URL | Licence | Used for |', '|---|---|---|---|']
    for n, (aid, mode, size) in SRC.items():
        z = os.path.join(CACHE, aid + '_1K-JPG.zip')
        if not os.path.exists(z):
            r = urllib.request.Request(f'https://ambientcg.com/get?file={aid}_1K-JPG.zip', headers={'User-Agent': 'Mozilla/5.0'})
            data = urllib.request.urlopen(r, timeout=120).read(); open(z, 'wb').write(data)
        zf = zipfile.ZipFile(z)
        def img(key):
            c = [m for m in zf.namelist() if m.endswith(f'_{key}.jpg')]
            return Image.open(io.BytesIO(zf.read(c[0]))).convert('RGB').resize((size, size), Image.LANCZOS) if c else None
        a = img('Color'); ao = img('AmbientOcclusion'); A = np.asarray(a, np.float32) / 255
        if ao is not None: A = A * (.45 + .55 * np.asarray(ao, np.float32) / 255)
        if mode == 'tint':
            g = A @ np.array([.3, .59, .11], np.float32); g = g / np.percentile(g, 85) * .93; g = np.clip(.93 + (g - .93) * (1.0 if n != 'fleece' else .75), 0, 1); A = np.repeat(g[..., None], 3, 2)
        Image.fromarray((np.clip(A, 0, 1) * 255).astype(np.uint8)).save(f'{OUT}/T_{n}_A.jpg', quality=90)
        img('NormalGL').save(f'{OUT}/T_{n}_N.jpg', quality=92)
        ro = np.asarray(img('Roughness'), np.float32)[..., 0]; me = img('Metalness'); me = np.asarray(me, np.float32)[..., 0] if me is not None else np.zeros_like(ro)
        ms = np.dstack([me, me, me, 255 - ro]).astype(np.uint8); Image.fromarray(ms, 'RGBA').resize((512, 512)).save(f'{OUT}/T_{n}_MS.png', optimize=True)
        cred.append(f'| {aid} (1K) | https://ambientcg.com/a/{aid} | CC0 1.0 | `T_{n}_*` |'); print(n, aid, 'smooth mean', round(1 - ro.mean() / 255, 2), 'metal', round(me.mean() / 255, 2))
    open(os.path.join(ROOT, 'docs/tech/credits-props.md'), 'w').write('\n'.join(cred) + '\n')
if __name__ == '__main__': main()
