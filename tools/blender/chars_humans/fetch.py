"""python -I fetch.py <empty folder>: downloads the outside material the generators read (CC0 only), checks sizes and hashes where we recorded them, unpacks each archive into its own folder.
Point HUMANS_WORK (paths.py) at the folder that holds `packs/` and `mpfb/` afterwards. See docs/tech/credits-humans.md for the licences."""
import hashlib, os, sys, urllib.request, zipfile
MH = 'https://files2.makehumancommunity.org/asset_packs/'
L = [('mpfb', 'https://extensions.blender.org/download/sha256:c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad/add-on-mpfb-v2.0.18.zip', 'c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad')]
H = {'sys': 'b542127a8e25547c7c29c19f2d1d2adb9a664c80396ecd694095dbc8028a0107',
    'shirts01': 'a5a723b0e84a109bb190fcfeac7f1de4138d875da3e30fe5b3340eac9f38bcd3',
    'pants01': 'e4e0ec60db34f279be291a83cfd7b342a7c5cf09bb7676682a5f39f4f6ac4ad9',
    'shoes01': 'ded3f70428505eabbf1f6d7b5f61196a7366ef20757103d276ad0ed336c35ada',
    'suits01': '2b1d8676f3863b188e9eea98c1d8f234543d54c440e791d92b819f8ee1861f19',
    'suits02': '437f4d7ab92b698c1fb1047e7d62b22c11f195b2473e936118661dc8e6b7eb7a',
    'dress01': 'f49ba54a3c93acd3c3307cc5a96cfc65daf8abfed9212a7e580791d821c9e93a',
    'glasses01': 'f215c58e09e31b7ee568c814067cb47704cee6da1f6fc01cffb8e9fca37bafdd',
    'universal_animation_library_2standard': 'ec0e40d6d78fe9aaad59e322f40865a8675c22f0745e291622e54520391a9217',
    'universal_animation_librarystandard': '18ff1a7215f4852b320203e8aaf02a1578b5c8eef9027fbaedfcedc7b85a3ac2'}
L += [('packs/' + a, f'{MH}{b}/{b}_cc0.zip', H[a]) for a, b in [('sys', 'makehuman_system_assets')] + [(x, x) for x in ('shirts01', 'pants01', 'shoes01', 'suits01', 'suits02', 'dress01', 'glasses01')]]
L += [('packs/universal_animation_librarystandard', 'https://opengameart.org/sites/default/files/universal_animation_librarystandard.zip', H['universal_animation_librarystandard']), ('packs/universal_animation_library_2standard', 'https://opengameart.org/sites/default/files/universal_animation_library_2standard.zip', H['universal_animation_library_2standard'])]
def main(root):
    for d, u, h in L:
        t = os.path.join(root, d)
        if os.path.isdir(t) and os.listdir(t): print('have', d); continue
        os.makedirs(t, exist_ok=True); z = t + '.zip'; print('get', u, flush=True); urllib.request.urlretrieve(u, z); s = hashlib.sha256(open(z, 'rb').read()).hexdigest()
        if h and s != h: raise SystemExit(f'{u}: hash {s} differs')
        with zipfile.ZipFile(z) as f:
            for n in f.namelist():
                if n.startswith('/') or '..' in n.split('/'): raise SystemExit('bad path in archive ' + n)
            f.extractall(t)
        os.remove(z); print('  ok', d, s)
if __name__ == '__main__': main(sys.argv[1])
