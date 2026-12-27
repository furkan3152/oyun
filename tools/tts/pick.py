"""Compares auditions: words, pitch, rate, noise, identity across takes and distance to every other voice. Usage: pick.py [invent|registers]
Writes $VOICE_TEMP/aud/scores.json, a ranking on screen and a spectrogram sheet per voice. `pick.py keep "danny_real_3=the reason" ...` stores the choice."""
import glob, json, os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); TEMP = os.environ.get("VOICE_TEMP", "/tmp/claude-0/s/282951432626/scratchpad/voices"); A = os.path.join(TEMP, "aud"); S = os.path.join(A, "scores.json")
import numpy as np, soundfile as sf
CAST = json.load(open(os.path.join(HERE, "cast.json")))
def sheets(names):
    import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt, scipy.signal as ss
    for v in names:
        fs = sorted(glob.glob(os.path.join(A, v + "_[0-9].wav")))
        if not fs: continue
        fig, ax = plt.subplots(len(fs), 1, figsize=(13, 2.1 * len(fs)), squeeze=False)
        for a, f in zip(ax[:, 0], fs):
            x, sr = sf.read(f); q, t, z = ss.spectrogram(x, sr, nperseg=1536, noverlap=1152); a.imshow(10 * np.log10(z[:512] + 1e-12), origin="lower", aspect="auto", extent=[0, len(x) / sr, 0, q[512] / 1000], vmin=-115, vmax=-45, cmap="magma"); a.set_ylabel(os.path.basename(f)[:-4], fontsize=7); a.tick_params(labelsize=6)
        fig.tight_layout(pad=.3); fig.savefig(os.path.join(A, v + ".png"), dpi=70); plt.close(fig)
if __name__ == "__main__":
    if sys.argv[1:2] == ["keep"]:
        import post; man = os.path.join(HERE, "refs", "refs.json"); R = json.load(open(man)) if os.path.exists(man) else {}
        for k in sys.argv[2:]: # name_register_take=why this one
            k, _, why = k.partition("="); v, _, n = k.rpartition("_"); x, sr = sf.read(os.path.join(A, k + ".wav")); x = post.loud(post.trim(post.clean(post.hp(x, sr, 55), sr), sr, .08, .15), sr, -23, -3); reg = v.rpartition("_")[2]; r = CAST["voices"][v[:-len(reg) - 1]]["registers"][reg]; x = post.loud(post.unvoice(x, sr), sr, -23, -3) if r.get("unvoice") and json.load(open(S)).get(k, {}).get("hum", 0) > .35 else x; x = post.loud(post.veil(x, sr, r["veil"]), sr, -23, -3) if r.get("veil") else x; sf.write(os.path.join(HERE, "refs", v + ".wav"), x[:int(sr * 11)], sr, subtype="PCM_16"); i = json.load(open(os.path.join(A, k + ".json"))); s = json.load(open(S)).get(k, {}); R[v] = {"prompt": i["text"], "seed": i["seed"], "take": int(n), **{m: s[m] for m in ("f0", "f0_range_st", "spread_st", "wps", "wer", "noise_db", "hum", "throat_cm") if m in s}, **({"why": why} if why else {})}
        json.dump(R, open(man, "w"), indent=1, ensure_ascii=False, sort_keys=True); sys.exit()
    import listen; T = json.load(open(S)) if os.path.exists(S) else {}
    for f in sorted(glob.glob(os.path.join(A, "*.wav"))):
        k = os.path.basename(f)[:-4]
        if k not in T: T[k] = listen.measure({"wav": f, "text": json.load(open(f[:-4] + ".json"))["line"], "embed": True}); json.dump(T, open(S, "w"))
    E = {k: np.array(r["e"]) for k, r in T.items() if "e" in r}; names = sorted({k.rpartition("_")[0] for k in T}); who = lambda n: next(v for v in sorted(CAST["voices"], key=len, reverse=True) if n.startswith(v + "_"))
    mean = {n: (lambda m: m / np.linalg.norm(m))(np.mean([E[k] for k in E if k.rpartition("_")[0] == n], 0)) for n in names}
    for n in names:
        print("\n" + n)
        for k in sorted(k for k in E if k.rpartition("_")[0] == n):
            r = T[k]; o = sorted(((float(E[k] @ mean[m]), m) for m in names if who(m) != who(n)), reverse=True)[:1] or [(0, "-")]
            print(f"  {k:22} wer {r['wer']:.2f} f0 {r.get('f0', 0):5.0f} range {r.get('f0_range_st', 0):4.1f} wps {r['wps']:.1f} len {r['seconds']:4.1f} gap {r['gap']:.2f} noise {r['noise_db']:5.1f} hum {r.get('hum', -1):.2f} click {r['click']:4.1f} clip {r['clipped']} | nearest other {o[0][1]} {o[0][0]:.2f} | {r['heard'][:70]}")
    sheets(sys.argv[1:] and [n for n in names if any(n.startswith(a) for a in sys.argv[1:])] or [])
