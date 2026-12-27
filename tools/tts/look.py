"""A closer listen than record.py needs: numbers and pictures for casting and proof takes. Runs in /opt/asr.
  look.py out.json out.png "wav|expected words|label" ...     (add --sheet-only to skip speech recognition)
Per take: words, pitch (median, middle 80 %, spread in semitones), pace, longest pauses, noise floor, clicks, clipped starts and ends, breath
(cepstral prominence, first harmonic), length of the throat from the formants (a man about 17 cm, a woman 15, a child of eight 12 to 13)."""
import json, os, sys
os.environ.setdefault("OMP_NUM_THREADS", "1"); sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import numpy as np, soundfile as sf, scipy.signal as ss, parselmouth
from parselmouth.praat import call

def pitch(snd, lo=60, hi=600):
    """Two passes, so that a creak or a doubled octave does not decide the range."""
    f = snd.to_pitch_ac(time_step=.01, pitch_floor=lo, pitch_ceiling=hi, voicing_threshold=.5).selected_array["frequency"]; v = f[f > 0]
    if len(v) < 12: return np.arange(len(f)) * .01, f
    a, b = np.percentile(v, [35, 65]); lo2, hi2 = max(50, a * .62), min(900, b * 2.1); p = snd.to_pitch_ac(time_step=.01, pitch_floor=lo2, pitch_ceiling=hi2, voicing_threshold=.5, octave_jump_cost=.6); return p.xs(), p.selected_array["frequency"]
def look(path):
    x, sr = sf.read(path, dtype="float64"); x = x if x.ndim == 1 else x.mean(1); s = parselmouth.Sound(x, sr); s16 = s.resample(16000); r = {"seconds": round(len(x) / sr, 2)}
    n = int(.01 * sr); fr = x[:len(x) // n * n].reshape(-1, n); db = 10 * np.log10((fr ** 2).mean(1) + 1e-12); top = np.percentile(db, 95); on = db > top - 30; i = np.flatnonzero(on)
    t, f = pitch(s16); v = f[f > 0]
    if len(v) > 10:
        st = 12 * np.log2(v / np.median(v)); r.update(f0=round(float(np.median(v)), 1), f0_10=round(float(np.percentile(v, 10))), f0_90=round(float(np.percentile(v, 90))), spread_st=round(float(st.std()), 2)) # below 1.5 sounds read out; ordinary talk 2 to 4
        k = np.convolve(np.where(f > 0, f, np.nan), np.ones(5) / 5, "same"); d = np.abs(np.diff(12 * np.log2(k))) * 100; r["moves_st_s"] = round(float(np.nanmean(d)), 1)
    runs, c = [], 0
    for q in on[i[0]:i[-1] + 1] if len(i) else []:
        if q: runs += [c] * (c >= 15); c = 0
        else: c += 1
    r["pauses"] = [round(p * .01, 2) for p in runs]; r["speech"] = round((i[-1] - i[0] + 1) * .01, 2) if len(i) else 0; r["level_sd_db"] = round(float(db[on].std()), 1); quiet = db[~on]
    r["noise_db"] = round(float((np.percentile(db, 5) if len(quiet) < 5 else np.median(quiet)) - top), 1)
    r["start_db"] = round(float(10 * np.log10((x[:int(.01 * sr)] ** 2).mean() + 1e-12) - top), 1); r["end_db"] = round(float(10 * np.log10((x[-int(.01 * sr):] ** 2).mean() + 1e-12) - top), 1) # above -20 the word is cut
    h = np.abs(ss.lfilter([1, -4, 6, -4, 1], [1], x)); w = np.sqrt(np.convolve(h ** 2, np.ones(960) / 960, "same")) + 1e-6; r["clicks"] = int((ss.find_peaks(h / w, height=14, distance=480)[0].size)); r["clipped"] = int((np.abs(x) > .985).sum())
    try:
        F = s16.to_formant_burg(time_step=.02, max_number_of_formants=5, maximum_formant=5000 if r.get("f0", 200) < 165 else 5500 if r.get("f0", 200) < 260 else 7000); tt = F.xs(); m = np.interp(tt, t, f, left=0, right=0) > 60; g = [np.nanmedian([F.get_value_at_time(k, q) for q in tt[m]]) for k in (3, 4)]
        r["throat_cm"] = round(float(np.mean([35000 * (2 * k - 1) / (4 * a) for k, a in zip((3, 4), g)])), 1); r["formants"] = [round(float(a)) for a in g]
        pc = call(s16, "To PowerCepstrogram", 60, .01, 5000, 50); r["cpp"] = round(call(pc, "Get CPPS", "no", .02, .0005, 60, 500, .05, "Parabolic", .001, .05, "Exponential decay", "Robust slow"), 1)
        r["hnr"] = round(float(np.median((lambda a: a[a > -100])(s16.to_harmonicity_ac(time_step=.02, minimum_pitch=60).values))), 1)
    except Exception as e: r["odd"] = repr(e)[:80]
    z = np.abs(np.fft.rfft(x * np.hanning(len(x)))) ** 2; q = np.fft.rfftfreq(len(x), 1 / sr); r["air_db"] = round(float(10 * np.log10(z[(q > 5000) & (q < 12000)].sum() / z[(q > 200) & (q < 3000)].sum())), 1)
    return r, (x, sr, t, f, db)
def sheet(items, out, wide=15):
    import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
    longest = max(len(d[0]) / d[1] for _, d, _ in items); fig, ax = plt.subplots(len(items), 1, figsize=(wide, 1.9 * len(items)), squeeze=False)
    for a, (name, (x, sr, t, f, db), r) in zip(ax[:, 0], items):
        q, u, z = ss.spectrogram(x, sr, nperseg=1536, noverlap=1152); m = q < 9000; a.imshow(10 * np.log10(z[m] + 1e-12), origin="lower", aspect="auto", extent=[0, len(x) / sr, 0, 9], vmin=-110, vmax=-45, cmap="gray_r"); b = a.twinx(); g = np.where(f > 0, f, np.nan); b.plot(t, g, ".", ms=2.5, color="tab:red"); b.set_ylim(50, max(300, np.nanpercentile(g, 98) * 1.5) if np.isfinite(g).any() else 300)
        e = np.clip((db - db.max() + 50) / 50, 0, 1) * 3; a.plot(np.arange(len(e)) * .01, e, color="tab:blue", lw=.8); a.set_xlim(0, longest); b.tick_params(labelsize=6); a.tick_params(labelsize=6); a.set_title(name, fontsize=8, loc="left", pad=1)
    fig.tight_layout(pad=.4); fig.savefig(out, dpi=72); plt.close(fig)
if __name__ == "__main__":
    args = [a for a in sys.argv[1:] if not a.startswith("--")]; out, png = args[:2]; quick = "--sheet-only" in sys.argv; res, items = {}, []
    if not quick: import listen
    for a in args[2:]:
        p, text, name = (a.split("|") + ["", ""])[:3]; name = name or os.path.basename(p)[:-4]; r, d = look(p)
        if not quick: m = listen.measure({"wav": p, "text": text, "embed": True}); r.update({k: m[k] for k in ("heard", "wer", "wps", "hum", "voiced", "gap") if k in m}); r["e"] = m.get("e")
        res[name] = r; items.append((f"{name}  {r.get('f0', 0)} Hz  spread {r.get('spread_st', 0)} st  {r.get('wps', '')} w/s  {text[:110]}", d, r))
    json.dump(res, open(out, "w")); sheet(items, png) if png != "-" else None
