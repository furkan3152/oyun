#!/usr/bin/env python3
"""Records every line marked `vo` into game/Assets/Audio/VO/<id>.ogg (mono, 48 kHz) and keeps durations.json up to date.

  nice -n 12 /opt/tts/bin/python tools/tts/record.py            record whatever is new or changed; stop and restart at any time
  ... record.py c1_01_danny_08 '^mom_vm'                        only these (regular expressions on the id)
  ... record.py --voice danny,mom        --first story          only these voices; order: story, important, short
  ... record.py --plan                                          what would be recorded, without loading anything
  ... record.py --again c1_01_danny_08                          new seeds, even if the line is finished
  ... record.py --rewet                                         redo effects and loudness from the kept dry masters

A line is redone when its words, direction, casting, reference voice, effects or loudness change. State: tools/tts/state.json (seed, score, what
the recogniser heard). Dry masters stay in $VOICE_TEMP/dry; if they are lost, the stored seed brings the same take back."""
import argparse, collections, fcntl, json, os, re, shutil, subprocess, sys, threading, time, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np, soundfile as sf
import post
from lines import CAST, OUT, REFS, TEMP, all_lines, dry_of, prompt, signature
RATE = 48000; GEN = CAST["generation"]; STATE = os.path.join(HERE, "state.json"); DUR = os.path.join(OUT, "durations.json"); DRY = os.path.join(TEMP, "dry"); TAKES = os.path.join(TEMP, "takes")

def read(p): return json.load(open(p, encoding="utf-8")) if os.path.exists(p) else {}
def write(p, d):
    t = os.path.join(TEMP, os.path.basename(p) + ".tmp") # never leave half-written files where the Unity importer can see them
    with open(t, "w", encoding="utf-8") as f: f.write("{\n" + ",\n".join(f"{json.dumps(k)}: {json.dumps(v, ensure_ascii=False)}" for k, v in sorted(d.items())) + "\n}\n")
    shutil.move(t, p)

class Ears:
    def __init__(s): s.p = subprocess.Popen(["/opt/asr/bin/python", os.path.join(HERE, "listen.py")], stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.DEVNULL, text=True, bufsize=1); assert json.loads(s.p.stdout.readline())["ready"]
    def __call__(s, **q): s.p.stdin.write(json.dumps(q) + "\n"); s.p.stdin.flush(); return json.loads(s.p.stdout.readline())

OWN = read(os.path.join(REFS, "refs.json"))
def judge(l, m, runaway):
    """Lower is better; the parts are kept so a bad line can be understood. Words first, then timing, artefacts and identity."""
    c = CAST["voices"][l["voice"]]["check"]; n = len(l["say"].split()); p = {}
    if m.get("error") or m.get("short"): return 9.0, {"broken": 9.0}
    whisper = l["register"] == "whisper"; short = n <= 2
    p["words"] = m["wer"] * (.8 if whisper or short else 2.0); lo, hi = c["wps"]; pauses = l["say"].count("...") + l["say"].count("—")
    if whisper: lo *= .55 # a whisper takes its time
    if not short: p["rate"] = .5 * max(0, m["wps"] / hi - 1) + .5 * max(0, lo / max(.1, m["wps"] * (1 + .15 * pauses)) - 1)
    elif m["speech_seconds"] > 1.2 + .8 * n + .6 * pauses: p["rate"] = .6
    p["gap"] = .4 * max(0, m["gap"] - (.9 + .8 * (pauses > 0))); p["clip"] = .3 * (m["clipped"] > 20); p["click"] = .2 * (m["click"] > 25)
    p["noise"] = .02 * max(0, m["noise_db"] + (18 if whisper else 28)); p["runaway"] = 1.0 * runaway
    if "same" in m: p["identity"] = 1.2 * max(0, (.30 if whisper or short else .42) - m["same"])
    if c["f0"] and not whisper and m.get("f0") and m["voiced"] > .25: p["pitch"] = .8 * max(0, m["f0"] / (c["f0"][1] * 1.25) - 1, c["f0"][0] * .85 / m["f0"] - 1)
    top = c.get("hold", {}).get(l["register"]); own = OWN.get(f"{l['voice']}_{l['register']}", {}).get("f0")
    if top and own and m.get("f0") and m["voiced"] > .25: p["another_man"] = .8 * max(0, m["f0"] / own / top - 1) # he has jumped out of his chest voice where the line does not ask for it
    if whisper and not CAST["voices"][l["voice"]]["registers"]["whisper"].get("soft"): p["not_whispered"] = .5 * max(0, m["hum"] - .35)
    if not whisper and n >= 4 and m.get("spread", 9) < 1.25: p["flat"] = .25 # read out, not said
    if not whisper and m.get("spread", 0) > 8: p["breaks"] = .3 # the voice tips over into falsetto in the middle of the line; a shout stays under 7.2
    if m.get("opens", -90) > -16: p["clipped_start"] = .22 # the voice was already sounding in the first hundredth of a second
    # Taste: decides between takes that are all correct. Closer to the reference, natural pace, not flat.
    t = .25 * max(0, .75 - m.get("same", .75)) + (0 if short else .06 * abs(np.log(max(.3, m["wps"]) / (lo * hi) ** .5))) + (0 if whisper or short else .06 * max(0, 2.2 - m.get("spread", 2.2))); p["taste"] = min(.3, t)
    return round(sum(p.values()), 3), {k: round(v, 3) for k, v in p.items() if v > .001}

def finish(l, state, dur):
    """Dry master -> effects -> loudness -> ogg, length and mouth."""
    x, sr = sf.read(os.path.join(DRY, dry_of(l) + ".wav")); assert sr == RATE; y = post.wet(x, sr, l["chain"], l["id"])
    if len(y) > len(x): # a room or speaker tail: keep it only while it can be heard
        e = np.sqrt(np.convolve(y ** 2, np.ones(960) / 960, "same")); on = np.flatnonzero(e > e.max() * 10 ** (-42 / 20)); y = y[:max(len(x), min(len(y), on[-1] + 480))]; n = min(2400, len(y) // 4); y[-n:] *= np.linspace(1, 0, n)
    y = post.loud(y, sr, CAST["loudness_lufs"].get(l["register"], -20.5)); path = os.path.join(OUT, l["id"] + ".ogg"); t = os.path.join(TEMP, "encode.ogg")
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(sr), "-ac", "1", "-i", "-", "-map_metadata", "-1", "-c:a", "libvorbis", "-q:a", "5", t], input=y.astype(np.float32).tobytes(), check=True); shutil.move(t, path)
    dur[l["id"]] = {"len": round(len(y) / sr, 3), "env": post.mouth(x, sr)}; state[l["id"]]["wet"] = signature(l)[1]; write(DUR, dur); write(STATE, state)

def memory():
    """Free memory and free memory with swap, in MB."""
    v = {w.split(":")[0]: int(w.split()[1]) // 1024 for w in open("/proc/meminfo") if ":" in w}; return v["MemAvailable"], v["MemAvailable"] + v["SwapFree"]
def polite():
    """Waits until the machine has room, and leaves at once when it runs out: the other programs on it go first. Nothing finished is lost, start again and it goes on."""
    try: open("/proc/self/oom_score_adj", "w").write("900")
    except OSError: pass
    said = False
    while memory()[0] < 2600 or memory()[1] < 7000: said = said or print("waiting for memory", flush=True) or True; time.sleep(20)
    def watch():
        while True:
            time.sleep(5); a, b = memory()
            if a < 700 or b < 1800: print(f"out of memory ({a} MB free), stepping aside", flush=True); os._exit(3)
    threading.Thread(target=watch, daemon=True).start()

class Queue:
    """Can be topped up while the engine is drawing from it."""
    def __init__(s): s.q = collections.deque()
    def __iter__(s): return s
    def __next__(s):
        if s.q: return s.q.popleft()
        raise StopIteration

def main():
    a = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter); a.add_argument("ids", nargs="*"); a.add_argument("--voice", default=""); a.add_argument("--first", choices=("story", "important", "short"), default="story")
    a.add_argument("--plan", action="store_true"); a.add_argument("--again", action="store_true"); a.add_argument("--rewet", action="store_true"); a.add_argument("--slots", type=int, default=5); a.add_argument("--threads", type=int, default=2); a.add_argument("--limit", type=int, default=0); a = a.parse_args()
    for d in (OUT, DRY, TAKES): os.makedirs(d, exist_ok=True)
    lock = open(os.path.join(TEMP, "record.lock"), "w")
    if not a.plan:
        try: fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except OSError: raise SystemExit("another record.py is running")
    lines = all_lines(); by = {l["id"]: l for l in lines}; state, dur = read(STATE), read(DUR); keep = [l for l in lines if (not a.ids or any(re.search(p, l["id"]) for p in a.ids)) and (not a.voice or l["voice"] in a.voice.split(","))]
    order = "ch0 ch1 ch2 ch3 ch4 ch5 endings_a endings_b epilogue tapes mom barks coop".split(); rank = lambda l: order.index(l["file"][:-5]) if l["file"][:-5] in order else 99
    keep.sort(key={"story": rank, "important": lambda l: (not l["important"], rank(l)), "short": lambda l: len(l["say"])}[a.first])
    for gone in [i for i in state if i not in by]: # the line was cut from the script
        if not a.plan: state.pop(gone); dur.pop(gone, None); [os.remove(p) for p in (os.path.join(OUT, gone + ".ogg"),) if os.path.exists(p)]
    have = lambda l: os.path.exists(os.path.join(DRY, dry_of(l) + ".wav")); dry_ok = lambda l: state.get(dry_of(l), {}).get("dry") == signature(by[dry_of(l)])[0]
    speak, wet = {}, []
    for l in keep:
        done = state.get(l["id"], {}).get("wet") == signature(l)[1] and os.path.exists(os.path.join(OUT, l["id"] + ".ogg")) and l["id"] in dur
        if done and not a.again and not a.rewet: continue
        wet.append(l)
        if a.again or not (dry_ok(l) and have(l)): speak[dry_of(l)] = by[dry_of(l)]
    if a.limit: wet = wet[:a.limit]; speak = {dry_of(l): speak[dry_of(l)] for l in wet if dry_of(l) in speak}
    nt = lambda l: max(CAST["voices"][l["voice"]]["registers"][l["register"]].get("takes", 0), GEN["takes_important"] if l["important"] else GEN["takes"])
    print(f"{len(keep)} lines, {len(keep) - len(wet)} finished, {len(speak)} to speak ({sum(nt(l) for l in speak.values())} takes, about {sum(nt(l) * (.6 + len(l['say'].split()) / 2.7) for l in speak.values()) / 60:.0f} min of audio), {len(wet) - len(speak)} effects only", flush=True)
    missing = sorted({f"{l['voice']}_{l['register']}" for l in speak.values() if not os.path.exists(os.path.join(REFS, f"{l['voice']}_{l['register']}.wav"))})
    if missing: raise SystemExit("no reference take for: " + ", ".join(missing))
    if a.plan: return
    waiting = collections.defaultdict(list); [waiting[dry_of(l)].append(l) for l in wet]
    def release(id):
        for l in waiting.pop(id, []): state.setdefault(l["id"], {}); finish(l, state, dur)
    for id in list(waiting):
        if id not in speak: release(id)
    if not speak: return
    polite(); import engine
    q = Queue(); takes = collections.defaultdict(list); due = {}
    def ask(l, k, seed=None):
        v = CAST["voices"][l["voice"]]["registers"][l["register"]]; n = len(l["say"].split())
        q.q.append({"id": l["id"], "seed": seed if seed is not None else (zlib.crc32(l["id"].encode()) + 7919 * k) % 2 ** 31, "k": k, "text": prompt(l), "ref": os.path.join(REFS, f"{l['voice']}_{l['register']}.wav"), "cfg": v.get("cfg", GEN["cfg"]), "steps": GEN["steps"], "max_seconds": 3 + n * .85}); due[l["id"]] = due.get(l["id"], 0) + 1
    for id, l in speak.items():
        old = state.get(id, {}); start = old.get("tried", 0) if a.again else 0
        if not a.again and old.get("dry") == signature(l)[0]: ask(l, 0, old["seed"]) # same line, dry master lost: say it again exactly
        else: [ask(l, start + k) for k in range(nt(l))]
    ears = Ears(); t0 = time.time(); m = engine.load(threads=a.threads); print(f"model ready in {time.time() - t0:.0f} s", flush=True); t0 = time.time(); audio = 0; n = 0
    while q.q:
        for j, x, info in engine.speak_many(m, q, a.slots):
            l = by[j["id"]]; opens = post.edge(x, RATE); x = post.trim(post.clean(post.hp(x.astype(np.float64), RATE, 45), RATE), RATE, cut=l["cut"]); audio += len(x) / RATE; p = os.path.join(TAKES, f"{l['id']}_{j['k']}.wav"); sf.write(p, x, RATE, subtype="PCM_24")
            r = ears(wav=p, text=l["say"], ref=j["ref"])
            if CAST["voices"][l["voice"]]["registers"][l["register"]].get("unvoice") and r.get("hum", 0) > .35: sf.write(p, post.unvoice(x, RATE), RATE, subtype="PCM_24"); r = ears(wav=p, text=l["say"], ref=j["ref"]) # she kept her voice: take it away
            r["opens"] = opens; s, why = judge(l, r, info["runaway"]); takes[l["id"]].append((s, j, p, r, why)); due[l["id"]] -= 1
            if due[l["id"]]: continue
            best = min(takes[l["id"]], key=lambda t: t[0]); tried = len(takes[l["id"]])
            if best[0] > GEN["retake_above"] and tried < nt(l) + GEN["max_retakes"]: ask(l, max(t[1]["k"] for t in takes[l["id"]]) + 1); q.q.rotate(1); continue
            s, j, p, r, why = best; os.replace(p, os.path.join(DRY, l["id"] + ".wav")); [os.remove(t[2]) for t in takes[l["id"]] if os.path.exists(t[2])]
            state[l["id"]] = {"dry": signature(l)[0], "seed": j["seed"], "tried": max(t[1]["k"] for t in takes.pop(l["id"])) + 1, "score": s, "heard": r.get("heard", ""), **{k: r[k] for k in ("same", "f0", "wps") if k in r}, **({"why": why} if why else {})}; release(l["id"]) if l["id"] in waiting else write(STATE, state); n += 1
            print(f"{n}/{len(speak)} {l['id']} {len(sf.read(os.path.join(DRY, l['id'] + '.wav'))[0]) / RATE:.1f}s takes {tried} score {s} {'CHECK ' + str(why) if s > GEN['retake_above'] else ''} | {r.get('heard', '')} | {(time.time() - t0) / n:.0f} s/line, {(time.time() - t0) / max(audio, .1):.1f}x real time", flush=True)
    bad = [i for i in speak if state.get(i, {}).get("score", 0) > GEN["retake_above"]]; print("finished", len(speak), "lines in", round((time.time() - t0) / 60), "min; listen to:", " ".join(bad) or "none", flush=True)
if __name__ == "__main__": main()
