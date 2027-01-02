#!/opt/bl/bin/python
"""build.py with the furniture house, the East Wing, the edges of the plan and the small things of the chapters on its list. Same arguments. usage: w2_home_build.py [--no-ao] [--cache DIR] [type|module ...]"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); __file__ = os.path.join(HERE, 'build.py')
MINE = ['w2_home', 'w2_home_shops', 'w2_home_small', 'w2_eastwing', 'w2_edges']
src = open(__file__).read(); key = "CAT = os.path.join(ART, 'catalog.json')"; assert key in src
exec(compile(src.replace(key, f'MODS += [m for m in {MINE!r} if m not in MODS]\n' + key, 1), __file__, 'exec'))
