#!/usr/bin/env python3
"""Makes the voice of every spoken line: game/Assets/Audio/VO/<id>.ogg (mono, 48 kHz) and durations.json (length and mouth).

  nice -n 12 /opt/asr/bin/python tools/voices/make.py                 everything that is new or changed (a few seconds a line)
  ... make.py c1_07 '^mom_vm'                                         only ids that match
  ... make.py --out DIR c1_07_mom_01                                  somewhere else, as wav: nothing in the game changes
  ... make.py --plan                                                  who says what through which source
  ... make.py --all                                                   everything again

Nobody in this game can be understood (docs/tasarim/00-decisions.md, 19). The same line is the same sound every time; no two lines share one. What a line
sounds like depends only on its id, its words, its direction, the settings in voices.json and the raw material of its voice."""
import argparse, glob, hashlib, json, os, re, subprocess, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE); sys.path.insert(1, os.path.join(os.path.dirname(HERE), "tts"))
import numpy as np, soundfile as sf
import post, sources, speak, tune, units
from lines import CAST, OUT, all_lines, dry_of
SR = units.SR; SET = json.load(open(os.path.join(HERE, "voices.json"), encoding="utf-8")); MADE = os.path.join(HERE, "made.json"); DUR = os.path.join(OUT, "durations.json"); SFX = os.path.join(units.HERE, "..", "..", "game/Assets/Audio/SFX")
TAKES = os.environ.get("VOICE_TAKES", "/tmp/claude-0/s/282951432626/scratchpad/voices")
# what the direction says he does besides speaking
LAUGH = re.compile(r"laugh|giggl|chuckl", re.I); NO_LAUGH = re.compile(r"no laugh|does not get out|stops halfway|running out|trying not to laugh|trying to laugh|close to laugh|close to a laugh|almost a laugh|nearly a laugh|nearly laughing|the laugh line|crowd has laughed|roar of laughter|a laugh is somewhere|trying to make a joke|no fun", re.I); LATE = re.compile(r"out the end|before she gets to the end|laugh in it|laughs in it|then a bit less", re.I)
WEEP = re.compile(r"\bcrying\b|weeping|sobb|wrecked", re.I); NOT_WEEP = re.compile(r"no crying|never a cry|no tears", re.I); AIR = re.compile(r"long breath|breath first|gasping|out of breath|breathing hard|catching his breath|a breath,|short breath|one held breath|sigh first|no breath|breath between|breath gone|gets her breath|breathless", re.I)

def settings(l):
    v = {**SET["voices"]["*"], **SET["voices"].get(l["voice"], {})}; name = l["register"]
    if WEEP.search(l["dir"]) and not NOT_WEEP.search(l["dir"]) and name != "whisper": name = "weeping"
    v = {**v, "hum": {**v["hum"]}, "sing": {**v["sing"]}}; v["hum"].setdefault("weeping", v["hum"].get("spent", v["hum"].get("real", 0))); return v, {**SET["registers"][name], "name": name}
def source_of(l):
    for q in SET["sources"]["rules"]:
        if re.search(q["match"], l["id"]): return q["source"]
    m = SET["sources"]["of_chain"]; k = next((m[c] for c in l["chain"] if c in m), "camcorder"); k = "tape" if "vhs" in l["chain"] and "doll" not in l["chain"] else k
    return "warmphone" if k == "phone" and l["voice"] == "mom" else "home" if k == "camcorder" and l["voice"] == "mom" else k
# colour the place adds on top: a door, glass, a foam head. The devices themselves are in sources.py
PLACE = {"door": "door", "glass": "glass", "plush": "plush", "foam": "foam", "through_foam": "through_foam", "handmic": "handmic"}

_v = {}
def takes():
    if "takes" not in _v:
        T = {}; by = sorted(all_lines(), key=lambda l: -len(l["id"]))
        for p in sorted(glob.glob(os.path.join(TAKES, "dry", "*.wav")) + glob.glob(os.path.join(TAKES, "proof29", "takes", "*.wav")) + glob.glob(os.path.join(TAKES, "rev", "proof*", "takes", "*.wav"))):
            l = next((l for l in by if os.path.basename(p).startswith(l["id"])), None)
            if l: T.setdefault((l["voice"], l["register"]), []).append(p)
        _v["takes"] = T
    return _v["takes"]
NEAR = {"weeping": "spent", "spent": "real", "afraid": "real", "shout": "camera", "camera": "real", "close": "real", "real": "real"}
def voice(name, reg, rng):
    k = (name, reg)
    if k not in _v:
        S = units.load(name, reg, rng, takes().get(k, ())[:12]); n = lambda S: sum(len(s["u"]) for s in S)
        if n(S) < 24 and reg not in ("whisper", "real"): S += [s for s in units.load(name, NEAR[reg], rng, takes().get((name, NEAR[reg]), ())[:12])]
        _v[k] = S
    return _v[k]

def ogg(name):
    if name not in _v: x, sr = sf.read(name); _v[name] = x if x.ndim == 1 else x.mean(1)
    return _v[name]
def human(who, what, r):
    """Breath, laughter and weeping of the person himself. They are not speech and stay whole."""
    F = sorted(glob.glob(os.path.join(units.BANK, f"{who}_*{what}_*.ogg"))) if what != "breath" else sorted(glob.glob(os.path.join(SFX, "breath_in_[1-4].ogg")))
    if not F: return None
    x = post.trim(ogg(F[int(r.integers(len(F)))]).astype(float), SR)
    if what == "breath": x = post.hp(post.lp(x, SR, 4200), SR, 350)
    return x * .1 / (post.level(x) + 1e-9)

def gentle(y, most=1.0):
    """Nothing sharp: a crack above 4.5 kHz never stands higher than the voice is loud. Three hours are long."""
    import scipy.ndimage as nd, scipy.signal as ss
    h = ss.sosfiltfilt(ss.butter(3, 4200, "high", fs=SR, output="sos"), y); top = most * post.level(y); e = nd.maximum_filter1d(np.abs(h), 97); g = np.minimum(1, top / (e + 1e-9)); g = nd.uniform_filter1d(nd.minimum_filter1d(g, 97), 97); return y - h * (1 - g)

def build(l, only=""):
    """One line. Returns (what the game plays, the bare voice for the mouth)."""
    key = dry_of(l); base = l if key == l["id"] else next(b for b in all_lines() if b["id"] == key); r = np.random.default_rng(zlib.crc32(("voice:" + key + again(key)).encode())); v, reg = settings(base); kind = source_of(l); whisper = reg["name"] == "whisper"
    raw = "spent" if reg["name"] == "weeping" and "spent" in CAST["voices"][l["voice"]]["registers"] else "real" if reg["name"] == "weeping" else reg["name"]; V = speak.Voice(voice(l["voice"], raw, v["range"]), r, whisper)
    tuned = SET["same_tune"].get(l["id"]); plan = tune.plan(base, v, reg, tuned); hum = 0 if whisper else v["hum"].get(reg["name"], 0) or V.hum
    if whisper: [p.update(st=0, glide=0) for p in plan if "st" in p]
    broken = float(np.clip(v["broken"] * reg["broken"], 0, 1)); T = sum(p.get("len", p.get("rest", 0)) for p in plan); q = np.linspace(0, T + 1, int((T + 1) * 6) + 2); w = np.convolve(r.normal(size=len(q) + 6), np.hanning(7) / 2, "same")[3:3 + len(q)]
    ends = []; t = .03
    for p in plan:
        t += p.get("len", p.get("rest", 0))
        if p.get("last"): ends.append(t)
    life = lambda s: float(np.clip(broken * (.62 + .42 * np.interp(s, q, w)) + sum(.45 * broken * np.exp(-((s - e + .06) / .11) ** 2) for e in ends), 0, 1)) # a breath burns down at its end
    y, cr, marks = V.say(plan, hum, life, r, .32 if reg["name"] == "weeping" else .12 if reg["name"] in ("spent", "afraid") else .0)
    # the stammer: at most one in a short line, on a stressed vowel, never on the first
    more = {"camcorder": .22, "tape": .55, "homevideo": .35, "cinema": .6, "doll": .8, "badline": .4, "stream": .4, "radio": .15, "speaker": .15}.get(kind, .0) * (1.7 if reg["name"] in ("afraid", "spent", "shout") else 1) * (.35 if l["voice"] == "mom" else 1)
    spots = [(t, L) for t, p, L in marks[1:] if p["stress"] and L > .13]; shift = []
    if spots and r.random() < more * min(1.5, .6 + T / 5): t0, _ = spots[int(r.integers(len(spots)))]; n0 = len(y); y = sources.catch(y, int((t0 + .03) * SR), int(r.integers(2, 4)), r); shift = [(t0 + .03, (len(y) - n0) / SR)]
    late = lambda s: s + sum(d for a, d in shift if s > a); cr = [(late(s), a) for s, a in cr]
    if reg["name"] in ("whisper",): y = y * 1.0
    dry = y.copy(); h = np.zeros(len(y)); extra = []; d = l["dir"]
    def put(x, at, gain): # at may lie before the line: then the line starts later
        nonlocal y, h, dry, cr
        if at < 0: m = -at; y, h, dry = (np.concatenate([np.zeros(m), a]) for a in (y, h, dry)); cr = [(s + m / SR, a) for s, a in cr]; at = 0
        need = at + len(x) - len(y)
        if need > 0: y, h, dry = (np.concatenate([a, np.zeros(need)]) for a in (y, h, dry))
        h[at:at + len(x)] += x * gain
    u = .03
    for p in plan: # breath in the silences of somebody who needs it
        if p.get("breath") and (reg["name"] in ("afraid", "spent", "weeping", "shout") or p["rest"] > .5 and r.random() < .4):
            b = human(l["voice"], "breath", r)
            if b is not None: m = int(min(p["rest"] * .92, .42) * SR); b = b[:m] * np.hanning(m)[:len(b[:m])] ** .5; put(b, int(late(u) * SR), {"afraid": .30, "spent": .20, "weeping": .28, "shout": .32}.get(reg["name"], .09))
        u += p.get("len", p.get("rest", 0))
    if LAUGH.search(d) and not NO_LAUGH.search(d):
        x = human(l["voice"], "laugh", r)
        if x is not None:
            m = min(len(x), int((.9 if T < 1.6 else 1.25) * SR)); x = x[:m].copy(); x[-SR // 6:] *= np.linspace(1, 0, SR // 6) ** 1.5
            if LATE.search(d) or r.random() < .5: put(x, len(y) - int(.05 * SR), .72)
            else: put(x, -len(x) + int(.05 * SR), .72)
    elif reg["name"] == "weeping":
        x = human(l["voice"], "weep", r)
        if x is not None: m = min(len(x), int(1.1 * SR)); x = x[:m].copy(); x[-SR // 6:] *= np.linspace(1, 0, SR // 6) ** 1.5; put(x, len(y) - int(.04 * SR), .55)
    elif AIR.search(d):
        b = human(l["voice"], "breath", r)
        if b is not None: m = int(.40 * SR); put(b[:m] * np.hanning(m)[:len(b[:m])] ** .5, -m + int(.03 * SR), .14)
    n = min(len(y), len(h)); y, h, dry = y[:n], h[:n], dry[:n]
    if v["soft"]: y = y * (1 - .5 * v["soft"]) + .62 * v["soft"] * post.lp(y, SR, 1500 if not whisper else 3200, 1); y = post.peak(y, SR, 5200, .7, -5 * v["soft"])
    if only == "clear": return post.loud(y + h, SR, CAST["loudness_lufs"].get(l["register"], -20.5)), dry
    breaks = int(r.poisson(reg["break"] * v["broken"] * T * .62)) if T > .7 else 0; z = np.random.default_rng(zlib.crc32(("source:" + l["id"]).encode()))
    y = y * .1 / (post.level(y) + 1e-9); h = h * 1.; y = sources.through(y, h, broken, cr, kind, z, min(breaks, 3))
    for c in l["chain"]:
        if c in PLACE: y = post.CHAINS[PLACE[c]](y, SR, z)
    e = np.sqrt(np.convolve(y ** 2, np.ones(960) / 960, "same")); on = np.flatnonzero(e > e.max() * 10 ** (-40 / 20)); y = y[max(0, on[0] - 720):min(len(y), on[-1] + 960)]; lead = max(0, on[0] - 720); dry = np.pad(dry[lead:], (0, max(0, len(y) - len(dry) + lead)))[:len(y)]
    k = min(720, len(y) // 5); y[:240] *= np.linspace(0, 1, 240); y[-k:] *= np.linspace(1, 0, k) ** 1.5
    return post.loud(gentle(y), SR, CAST["loudness_lufs"].get(l["register"], -20.5), -2.0), dry

def again(key):
    """A line in which somebody might hear a word by accident is thrown again (check.py --mark counts them in again.json)."""
    n = _v.setdefault("again", read(os.path.join(HERE, "again.json"))).get(key, 0); return f"#{n}" if n else ""
def sign(l):
    H = _v.setdefault("code", hashlib.sha1(b"".join(open(os.path.join(HERE, f), "rb").read() for f in ("units.py", "tune.py", "speak.py", "sources.py", "make.py", "voices.json"))).hexdigest())
    m = _v.setdefault(("mat", l["voice"]), hashlib.sha1("".join(f"{os.path.basename(p)}{os.path.getsize(p)}" for p in sorted(glob.glob(os.path.join(units.BANK, l["voice"] + "_*.ogg")) + glob.glob(os.path.join(units.REFS, l["voice"] + "_*.wav")))).encode()).hexdigest()); return hashlib.sha1(json.dumps([H, m, l["say"], l["dir"], l["voice"], l["register"], l["chain"], l["cut"], l["id"]] + [x for x in (again(dry_of(l)),) if x]).encode()).hexdigest()[:16]
def read(p): return json.load(open(p, encoding="utf-8")) if os.path.exists(p) else {}
def write(p, d):
    with open(p + ".new", "w", encoding="utf-8") as f: f.write("{\n" + ",\n".join(f"{json.dumps(k)}: {json.dumps(v)}" for k, v in sorted(d.items())) + "\n}\n")
    os.replace(p + ".new", p)
def encode(y, path):
    t = os.path.join(os.environ.get("TMPDIR", "/tmp"), f"voice_{os.getpid()}.ogg"); subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(SR), "-ac", "1", "-i", "-", "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact", "-c:a", "libvorbis", "-q:a", "4", t], input=y.astype(np.float32).tobytes(), check=True)
    import shutil; shutil.move(t, path)
def main():
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); a.add_argument("ids", nargs="*"); a.add_argument("--out"); a.add_argument("--plan", action="store_true"); a.add_argument("--all", action="store_true"); a.add_argument("--clear", action="store_true", help="without crackle, for measuring the voice alone"); a = a.parse_args()
    L = [l for l in all_lines() if not a.ids or any(re.search(p, l["id"]) for p in a.ids)]
    if a.plan: [print(f"{l['id']:24}{l['voice'] + '/' + settings(l)[1]['name']:20}{source_of(l):11}{l['say']}") for l in L]; return
    if a.out:
        os.makedirs(a.out, exist_ok=True)
        for l in L: y, _ = build(l, "clear" if a.clear else ""); sf.write(os.path.join(a.out, l["id"] + ".wav"), y, SR, subtype="PCM_16"); print(l["id"], round(len(y) / SR, 2), flush=True)
        return
    made, dur = read(MADE), read(DUR); have = {l["id"] for l in all_lines()}; os.makedirs(OUT, exist_ok=True)
    for gone in [i for i in set(made) | set(dur) if i not in have]: # the line was cut from the script
        made.pop(gone, 0); dur.pop(gone, 0); p = os.path.join(OUT, gone + ".ogg"); os.path.exists(p) and os.remove(p)
    todo = [l for l in L if a.all or made.get(l["id"]) != sign(l) or l["id"] not in dur or not os.path.exists(os.path.join(OUT, l["id"] + ".ogg"))]; print(len(L), "lines,", len(todo), "to make", flush=True)
    for i, l in enumerate(todo):
        y, dry = build(l); encode(y, os.path.join(OUT, l["id"] + ".ogg")); dur[l["id"]] = {"len": round(len(y) / SR, 3), "env": post.mouth(dry, SR)}; made[l["id"]] = sign(l)
        if i % 20 == 19 or i == len(todo) - 1: write(DUR, dur); write(MADE, made); print(i + 1, "/", len(todo), l["id"], flush=True)
if __name__ == "__main__": main()
