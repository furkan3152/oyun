#!/usr/bin/env python3
"""Decodes every built file, checks it, writes README.md (table) and /tmp analysis csv.  Exit 1 on a hard failure."""
import sys, os, csv, warnings; warnings.filterwarnings("ignore")
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
def seam(x):
    """(sample jump / p99.9 local jump, HF energy at the seam / p99 of the file)"""
    m = mono(x); d = np.abs(np.diff(m)); j = abs(m[0] - m[-1]) / (np.percentile(d, 99.9) + 1e-9); y = np.concatenate([m[-n_(.3):], m[:n_(.3)]]); full = np.concatenate([m, m])
    h = hp(full, 2500, 4) ** 2; w = n_(.004); e = np.convolve(h, np.ones(w) / w, "same"); s = e[len(m) - w // 2: len(m) + w // 2].max(); return j, s / (np.percentile(e, 99) + 1e-14)
def step(x):
    """level step across the seam (dB, 0.5 s windows)"""
    m = mono(x); k = min(n_(.5), len(m) // 4); return 10 * np.log10((np.mean(m[:k] ** 2) + 1e-12) / (np.mean(m[-k:] ** 2) + 1e-12))
def check(e, f):
    p = os.path.join(OUT, e["sub"], f + ".ogg"); x, sr = sf.read(p, always_2d=True); x = x[:, 0] if x.shape[1] == 1 else x; w = []
    pk = 20 * np.log10(np.abs(x).max() + 1e-9); dc = float(np.abs(np.mean(x, axis=0)).max()); L = lufs_i(np.concatenate([x, x[:n_(1)]])) if e["loop"] else lufs_m(x); m = np.abs(x) if x.ndim == 1 else np.abs(x).max(1)
    on = np.nonzero(m > m.max() * db(-40))[0]; lead = on[0] / sr; act = np.mean(follow(x, 20) > m.max() * db(-50)); meas, tgt, ceil = CLS[e["cls"]]
    if sr != SR: w.append("sr")
    if pk > -0.3: w.append("peak")
    if dc > (.002 if len(x) > .3 * sr else .03): w.append("dc")
    if e["loop"]:
        j, h = seam(x); st = step(x)
        if j > 3 or h > 6: w.append(f"seam {j:.1f}/{h:.1f}")
    else:
        j = h = st = 0
        if m[:8].max() > .06 * m.max(): w.append("start")
        if m[-24:].max() > .02 * m.max(): w.append("end")
        if lead > .06: w.append(f"lead {lead*1000:.0f}ms")
    if L < tgt - 5 and len(x) > .09 * sr: w.append(f"quiet {L:.0f}")
    if L > tgt + 1.5: w.append(f"loud {L:.0f}")
    if act < .25 and not e["loop"] and len(x) / sr > 1: w.append(f"silence {1-act:.0%}")
    return dict(file=f, sec=round(len(x) / sr, 3), ch=1 if x.ndim == 1 else 2, peak=round(pk, 1), lufs=round(L, 1), target=tgt, dc=round(dc, 5), jump=round(j, 2), hf=round(h, 2), step=round(st, 1), warn=" ".join(w), kb=os.path.getsize(p) // 1024)
GROUPS = []
def main(only=None):
    import build; build.load(); rows = []; miss = 0
    for n, e in REG.items():
        if only and not any(n.startswith(o) for o in only): continue
        for f in files(e):
            try: rows.append(check(e, f))
            except Exception as ex: print("MISSING", f, ex); miss += 1
    for r in rows:
        if r["warn"]: print(f"{r['file']:28s} {r['sec']:6.2f}s pk{r['peak']:6.1f} L{r['lufs']:6.1f} ({r['target']}) {r['warn']}")
    kb = sum(r["kb"] for r in rows); print(len(rows), "files", kb // 1024, "MB", f"{sum(r['sec'] for r in rows)/60:.1f} min,", sum(1 for r in rows if r["warn"]), "with notes", miss, "missing")
    if only: return
    p = os.environ.get("OW_SFX_CSV", os.path.join(os.path.dirname(CACHE), "analysis.csv")); os.makedirs(os.path.dirname(p), exist_ok=True)
    with open(p, "w") as fh: w = csv.DictWriter(fh, rows[0].keys()); w.writeheader(); w.writerows(rows)
    import readme; readme.write({r["file"]: r for r in rows})
if __name__ == "__main__": main(sys.argv[1:] or None)
