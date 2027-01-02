#!/usr/bin/env python3
"""Measures finished voices, because nobody here can hear them.

  nice -n 12 /opt/asr/bin/python tools/voices/check.py [ids] [--dir DIR] [--json FILE] [--fast]

words  share of the written words that a speech recogniser finds again, in order (0 = nothing understood; small words turn up by chance)
same   likeness to the character's reference voice, 0 to 1 (the crackle lowers it)
--mark notes every line in which it understood half of the words, or a long one, in again.json: make.py then makes it anew. Repeat until nothing is marked.
--fast leaves the recogniser out and checks every file: loudness, peaks, length against durations.json, silence, cracks above 6 kHz, twins."""
import argparse, collections, json, os, re, subprocess, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); sys.path.insert(1, os.path.join(os.path.dirname(HERE), "tts"))
import numpy as np, soundfile as sf
import post
from lines import OUT, REFS, all_lines
SR = 48000
def found(want, heard):
    from difflib import SequenceMatcher; w = lambda s: re.findall(r"[a-z']+", s.lower()); a, b = w(want), w(heard); return [a[m.a + i] for m in SequenceMatcher(None, a, b, False).get_matching_blocks() for i in range(m.size)], len(a)
def heard_a_word(r): return bool(r["found"]) and (len(r["found"]) * 2 >= r["of"] or len(r["found"]) >= 4 and len(r["found"]) * 3 >= r["of"] or any(len(w) > 5 for w in r["found"]))
def main():
    a = argparse.ArgumentParser(); a.add_argument("ids", nargs="*"); a.add_argument("--dir", default=OUT); a.add_argument("--json"); a.add_argument("--fast", action="store_true"); a.add_argument("--every", type=int, default=1); a.add_argument("--mark", action="store_true"); a = a.parse_args()
    L = [l for l in all_lines() if not a.ids or any(re.search(p, l["id"]) for p in a.ids)][::a.every]; path = lambda l: next((p for p in (os.path.join(a.dir, l["id"] + e) for e in (".ogg", ".wav")) if os.path.exists(p)), None); L = [l for l in L if path(l) or a.fast]; R = {}
    if a.fast:
        dur = json.load(open(os.path.join(a.dir, "durations.json"))); bad = 0; shapes = {}; twins = [t for t in ("t1_doll_01", "t5_nell_01")]
        for l in L:
            p = path(l); w = []
            if not p: print(l["id"], "MISSING"); bad += 1; continue
            x, sr = sf.read(p); e = dur.get(l["id"]); lu = post.lufs(x, sr); pk = 20 * np.log10(np.abs(x).max() + 1e-9); hi = post.hp(x, sr, 6000, 4); crest = 20 * np.log10(np.abs(hi).max() / (post.level(x) + 1e-9) + 1e-9)
            f = np.abs(np.diff(x)).max(); m = x[:len(x) // 480 * 480].reshape(-1, 480); q = 10 * np.log10((m ** 2).mean(1) + 1e-12); quiet = np.percentile(q, 3) - np.percentile(q, 95)
            if sr != SR or x.ndim > 1: w.append(f"{sr} Hz")
            if not e or abs(e["len"] - len(x) / sr) > .03: w.append("length differs from durations.json")
            if e and "0123456789".find(max(e["env"])) < 5: w.append("mouth hardly opens")
            if pk > -1.0: w.append(f"peak {pk:.1f}")
            if crest > 3: w.append(f"sharp {crest:.1f}")
            if np.abs(x[:24]).max() > .02 or np.abs(x[-24:]).max() > .02: w.append("starts or ends hard")
            k = hash(np.round(q[:120]).astype(int).tobytes()); same = shapes.setdefault(k, l["id"])
            if same != l["id"] and l["id"] not in twins: w.append("same sound as " + same)
            R[l["id"]] = dict(lufs=round(lu, 1), peak=round(pk, 1), sharp=round(crest, 1), len=round(len(x) / sr, 2), quiet=round(quiet, 1), voice=l["voice"], register=l["register"])
            if w: bad += 1; print(l["id"], "; ".join(w))
        for k in ("lufs", "peak", "sharp", "len", "quiet"): v = np.array([r[k] for r in R.values()]); print(f"{k:6} low {np.percentile(v, 2):7.1f}  middle {np.median(v):7.1f}  high {np.percentile(v, 98):7.1f}")
        print(len(L), "lines,", round(sum(r["len"] for r in R.values()) / 60, 1), "minutes,", bad, "to look at")
    else:
        ears = subprocess.Popen(["/opt/asr/bin/python", os.path.join(os.path.dirname(HERE), "tts", "listen.py")], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, text=True, bufsize=1); ears.stdout.readline(); hit = total = 0; worst = []
        for l in L:
            ears.stdin.write(json.dumps({"wav": path(l), "text": l["say"], "ref": os.path.join(REFS, f"{l['voice']}_{l['register']}.wav")}) + "\n"); ears.stdin.flush(); r = json.loads(ears.stdout.readline()); f, n = found(l["say"], r.get("heard", "")); hit += len(f); total += n
            R[l["id"]] = {**{k: r.get(k) for k in ("same", "f0", "spread", "heard", "seconds")}, "found": f, "of": n}; big = [w for w in f if len(w) > 3]; print(f"{l['id']:22} {l['voice'] + '/' + l['register']:15} same {r.get('same')} f0 {r.get('f0')} spread {r.get('spread')} | {l['say'][:60]} | {r.get('heard', '')[:70]} {'<<< ' + ' '.join(big) if big else ''}", flush=True)
        S = [r["same"] for r in R.values() if r["same"] is not None]; print(f"{len(L)} lines: {hit} of {total} words found again ({100 * hit / max(1, total):.1f} %), likeness {np.median(S):.2f}")
    if a.mark and not a.fast: # these get another throw of the dice at the next run of make.py
        from lines import dry_of; p = os.path.join(HERE, "again.json"); N = json.load(open(p)) if os.path.exists(p) else {}; M = {dry_of(l) for l in L if heard_a_word(R[l["id"]])}
        for k in M: N[k] = N.get(k, 0) + 1
        json.dump(dict(sorted(N.items())), open(p, "w"), indent=0); print(len(M), "marked:", " ".join(sorted(M)))
    if a.json: json.dump(R, open(a.json, "w"), indent=0)
if __name__ == "__main__": main()
