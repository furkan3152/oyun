"""Ears for record.py. Runs in the /opt/asr venv; one JSON request per stdin line, one JSON answer per stdout line.
Request: {"wav": path, "text": expected words, "ref": optional reference wav}. Answer: heard, wer, similarity, pitch and artefact measures."""
import json, re, sys, os
os.environ.setdefault("OMP_NUM_THREADS", "1"); os.environ.setdefault("OMP_WAIT_POLICY", "PASSIVE") # spinning threads cost 3x on a busy machine
import numpy as np, soundfile as sf, scipy.signal as ss
import parselmouth, onnxruntime as ort, kaldi_native_fbank as knf
from faster_whisper import WhisperModel
from huggingface_hub import hf_hub_download

ONES = "zero one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen sixteen seventeen eighteen nineteen".split()
TENS = "x x twenty thirty forty fifty sixty seventy eighty ninety".split()
def number(n):
    if n < 20: return ONES[n]
    if n < 100: return TENS[n // 10] + ("" if n % 10 == 0 else " " + ONES[n % 10])
    if 1900 <= n < 2000: return "nineteen " + ("hundred" if n == 1900 else number(n - 1900))
    if n < 1000: return ONES[n // 100] + " hundred" + ("" if n % 100 == 0 else " " + number(n % 100))
    if n < 1000000: return number(n // 1000) + " thousand" + ("" if n % 1000 == 0 else " " + number(n % 1000))
    return str(n)
SAME = {"gonna": "going to", "gotta": "got to", "wanna": "want to", "ok": "okay", "til": "till", "until": "till", "cmon": "come on", "ya": "you", "anytime": "any time", "alright": "all right", "aww": "aw", "ooo": "ooh",
        "hon": "hun", "mmhm": "mm hm", "mhm": "mm hm", "hmm": "huh", "favor": "favour", "whos": "who is", "couldve": "could have", "shouldve": "should have", "nite": "night", "nobodyd": "nobody would", "alright": "all right", "kinda": "kind of", "sorta": "sort of", "lemme": "let me", "outta": "out of", "gimme": "give me", "whatd": "what did", "whered": "where did", "whys": "why is", "whats": "what is", "heres": "here is", "theres": "there is", "thats": "that is", "hes": "he is", "shes": "she is", "its": "it is", "im": "i am", "youre": "you are", "theyre": "they are", "weve": "we have", "ive": "i have", "ladys": "ladies", "ladies": "ladies", "percent": "%", "sammy": "sammy", "sami": "sammy", "nel": "nell",
        "cause": "because", "yay": "yeah", "merrifield": "merryfield", "mariefield": "merryfield", "maryfield": "merryfield", "peaky": "peeky", "peekie": "peeky", "picky": "peeky", "zoey": "zoe", "tory": "tori", "marrying": "marrying"}
def words(s):
    s = s.lower().replace("’", "'").replace("%", " percent ").replace("911", " nine one one "); s = re.sub(r"\$(\d+)", r"\1 dollars", s); s = re.sub(r"(\d),(\d)", r"\1\2", s); s = re.sub(r"(\d)\.(\d)", r"\1 point \2", s); s = re.sub(r"(\d+):(\d+)", r"\1 \2", s)
    s = re.sub(r"(\d+)(th|st|nd|rd|s)\b", r"\1", s); s = re.sub(r"\d+", lambda m: " " + number(int(m.group())) + " ", s)
    s = re.sub(r"merr?y field|mary field", "merryfield", s); s = re.sub(r"\bsh+\b", "shh", s); s = re.sub(r"[^a-z' ]", " ", s).replace("'", "")
    return " ".join(SAME.get(w, w) for w in s.split()).split()
def wer(a, b):
    """Word errors, but joined/split words ("goodnight" / "good night") do not count."""
    if "".join(a) == "".join(b): return 0.0
    d = np.arange(len(b) + 1, dtype=float)
    for i, x in enumerate(a, 1):
        p = d.copy(); d[0] = i
        for j, y in enumerate(b, 1): d[j] = min(p[j] + 1, d[j - 1] + 1, p[j - 1] + (x != y))
    return float(d[-1] / max(1, len(a)))

asr = WhisperModel("small.en", device="cpu", compute_type="int8", cpu_threads=1)
_o = ort.SessionOptions(); _o.intra_op_num_threads = 1; _o.inter_op_num_threads = 1
spk = ort.InferenceSession(hf_hub_download("Wespeaker/wespeaker-voxceleb-resnet34-LM", "voxceleb_resnet34_LM.onnx"), _o)
def embed(x16):
    o = knf.FbankOptions(); o.frame_opts.samp_freq = 16000; o.frame_opts.dither = 0; o.frame_opts.window_type = "hamming"; o.mel_opts.num_bins = 80; o.energy_floor = 0
    f = knf.OnlineFbank(o); f.accept_waveform(16000, (x16 * 32768).tolist()); f.input_finished()
    m = np.stack([f.get_frame(i) for i in range(f.num_frames_ready)]); m -= m.mean(0)
    e = spk.run(None, {spk.get_inputs()[0].name: m[None].astype(np.float32)})[0][0]; return e / np.linalg.norm(e)
_refs = {}
def ref_embed(p):
    k = (p, os.path.getmtime(p))
    if k not in _refs: _refs[k] = embed(load16(p)[0])
    return _refs[k]
def load16(p):
    x, sr = sf.read(p, dtype="float32"); x = x if x.ndim == 1 else x.mean(1)
    return ss.resample_poly(x, 1, sr // 16000).astype(np.float32), x, sr
def measure(q):
    x16, x, sr = load16(q["wav"]); r = {"seconds": round(len(x) / sr, 3)}
    if len(x16) < 3200: return {**r, "heard": "", "wer": 1.0, "short": True}
    want = words(q["text"])
    segs, _ = asr.transcribe(np.pad(x16, 4800), language="en", beam_size=3, condition_on_previous_text=False, temperature=0.0, initial_prompt=q.get("prompt"), without_timestamps=True)
    segs = list(segs); r["heard"] = " ".join(s.text.strip() for s in segs); r["wer"] = round(wer(want, words(r["heard"])), 3); r["conf"] = round(float(np.mean([s.avg_logprob for s in segs])) if segs else -9, 3)
    n = int(.02 * sr); fr = x[: len(x) // n * n].reshape(-1, n); db = 10 * np.log10((fr ** 2).mean(1) + 1e-12); top = np.percentile(db, 95)
    r["noise_db"] = round(float(np.percentile(db, 5) - top), 1); r["peak"] = round(float(np.abs(x).max()), 3); r["clipped"] = int((np.abs(x) > .985).sum())
    loud = db > top - 32; idx = np.flatnonzero(loud); gap = run = 0
    for v in loud[idx[0]: idx[-1] + 1] if len(idx) else []: run = 0 if v else run + 1; gap = max(gap, run)
    r["speech_seconds"] = round((idx[-1] - idx[0] + 1) * .02, 2) if len(idx) else 0; r["gap"] = round(gap * .02, 2); r["wps"] = round(len(want) / max(.1, r["speech_seconds"]), 2)
    d = np.abs(np.diff(x)); r["click"] = round(float(d.max() / (np.percentile(d, 99.5) + 1e-6)), 1)
    f0 = parselmouth.Sound(x16.astype(np.float64), 16000).to_pitch_ac(time_step=.01, pitch_floor=65, pitch_ceiling=700, voicing_threshold=.5).selected_array["frequency"]; v = f0[f0 > 0]
    act = max(1, int(loud.sum() * 2)); r["voiced"] = round(min(1, len(v) / act), 2)
    p2 = parselmouth.Sound(x16.astype(np.float64), 16000).to_pitch_ac(time_step=.01, pitch_floor=70, pitch_ceiling=420, voicing_threshold=.62).selected_array["frequency"]; r["hum"] = round(min(1, float((p2 > 0).sum()) / act), 2) # near 0 in a true whisper
    if len(v) > 8: r["f0"] = round(float(np.median(v)), 1); r["f0_range_st"] = round(float(12 * np.log2(np.percentile(v, 90) / np.percentile(v, 10))), 1)
    if len(v) > 8: # spread of the melody, second pass around this voice's own middle so that creaks and doubled octaves do not count
        a, b = np.percentile(v, [35, 65]); w = parselmouth.Sound(x16.astype(np.float64), 16000).to_pitch_ac(time_step=.01, pitch_floor=max(50, a * .62), pitch_ceiling=min(900, b * 2.1), voicing_threshold=.5, octave_jump_cost=.6).selected_array["frequency"]; w = w[w > 0]
        if len(w) > 8: r["f0"] = round(float(np.median(w)), 1); r["spread"] = round(float((12 * np.log2(w / np.median(w))).std()), 2)
    if q.get("embed") or q.get("ref"):
        e = embed(x16)
        if q.get("ref"): r["same"] = round(float(e @ ref_embed(q["ref"])), 3)
        if q.get("embed"): r["e"] = [round(float(a), 4) for a in e]
    return r
if __name__ == "__main__":
    print(json.dumps({"ready": True}), flush=True)
    for l in sys.stdin:
        if l.strip():
            try: a = measure(json.loads(l))
            except Exception as ex: a = {"error": repr(ex), "wer": 1.0}
            print(json.dumps(a), flush=True)
