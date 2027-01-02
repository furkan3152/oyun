"""Where things are. Downloaded CC0 data stays outside the repository (fetch.py gets it again)."""
import os
HERE = os.path.dirname(os.path.abspath(__file__)); REPO = os.path.abspath(HERE + '/../../..')
OUT = os.environ.get('HUMANS_OUT', REPO + '/game/Assets/Art/Chars/Humans')
WORK = os.environ.get('HUMANS_WORK', '/tmp/ow-work/humans_v2')
DATA, CACHE, SHOT, PRE = WORK + '/mpfb/data', WORK + '/cache', WORK + '/shot', os.environ.get('HUMANS_PREVIEWS', '/tmp/ow-work/previews')
PACK = WORK + '/packs'
for d in (CACHE, SHOT): os.makedirs(d, exist_ok=True)
