#!/usr/bin/env python3
"""Builds the whole sound set.  /opt/audio/bin/python tools/audio/sfx/build.py [name-prefix ...] [-j 2]"""
import sys, os, importlib, time, warnings; warnings.filterwarnings("ignore")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
os.environ.setdefault("OMP_NUM_THREADS", "1"); os.environ.setdefault("OPENBLAS_NUM_THREADS", "1")
import json
from kit import REG, USED, build
HERE = os.path.dirname(os.path.abspath(__file__))
MODS = ["m_ui", "m_feet", "m_peeky", "m_human", "m_elec", "m_mech", "m_toys", "m_tape", "m_crowd", "m_stone", "m_mind", "m_amb", "m_game", "m_kill", "m_cars", "m_hands", "m_house", "m_work", "m_duo"]
def load():
    for m in MODS:
        if os.path.exists(os.path.join(os.path.dirname(os.path.abspath(__file__)), m + ".py")): importlib.import_module(m)
def job(n):
    t = time.time()
    try: f = build(n); return n, len(f), time.time() - t, None, {k: sorted(v) for k, v in USED.items()}
    except Exception as e:
        import traceback; return n, 0, time.time() - t, traceback.format_exc(limit=-3), {}
if __name__ == "__main__":
    a = [x for x in sys.argv[1:] if not x.startswith("-")]; load(); names = [n for n in REG if not a or any(n.startswith(p) for p in a) or REG[n]["fn"].__module__ in a]
    from multiprocessing import get_context
    tot = 0; bad = 0; up = os.path.join(HERE, "used.json"); used = {k: set(v) for k, v in json.load(open(up)).items()} if a and os.path.exists(up) else {}
    with get_context("fork").Pool(2) as p:
        for n, k, dt, err, u in p.imap_unordered(job, names):
            tot += k
            for q, v in u.items(): used.setdefault(q, set()).update(v)
            if err: bad += 1; print("FAIL", n, err)
            elif dt > 15: print(f"slow {n} {dt:.0f}s")
    print(f"built {tot} files from {len(names)} names, {bad} failed")
    json.dump({k: sorted(v) for k, v in sorted(used.items())}, open(up, "w"), indent=1)     # recordings that really went into the set (for the credits)
    if not a:
        import report; report.main()
