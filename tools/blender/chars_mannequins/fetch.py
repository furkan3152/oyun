"""Downloads the CC0 inputs of the mannequins into the scratch cache (never into the repository) and checks their hashes.
MPFB (extensions.blender.org): only its data folder is used, the hm08 base mesh, targets and weights, which carry their own CC0 notice."""
import hashlib, os, subprocess, sys, zipfile

SCR = os.environ.get('OW_SCRATCH', '/tmp/claude-0/s/282951432626/scratchpad')
TMP = os.path.join(SCR, 'mannequins_v2')
MPFB = os.path.join(TMP, 'mpfb', 'data')
FILES = {
    'mpfb.zip': ('https://extensions.blender.org/download/sha256:c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad/add-on-mpfb-v2.0.18.zip',
                 'c075b3e9b94b8e5556a5f03f4653602d02ea306de08126e8f55ed6dee28a2dad', 'mpfb'),
}


def run():
    os.makedirs(os.path.join(TMP, 'dl'), exist_ok=True)
    for name, (url, sha, sub) in FILES.items():
        path = os.path.join(TMP, 'dl', name)
        if not os.path.exists(path):
            subprocess.run(['curl', '-sSfL', '-o', path, url], check=True)
        h = hashlib.sha256(open(path, 'rb').read()).hexdigest()
        if h != sha:
            sys.exit(f'{name}: unexpected hash {h}')
        out = os.path.join(TMP, sub)
        if not os.path.isdir(out):
            with zipfile.ZipFile(path) as z:
                for n in z.namelist():
                    if n.startswith('/') or '..' in n.split('/'):
                        sys.exit(f'{name}: unsafe path {n}')
                z.extractall(out)


if __name__ == '__main__':
    run()
