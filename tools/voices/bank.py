"""Raw material for the voices: a few seconds per voice and register of a tongue that does not exist, plus laughter, weeping and breath.

  nice -n 12 /opt/tts/bin/python tools/voices/bank.py [--plan] [ids]      stop and restart at any time; needs about 4 GB of memory

Why nonsense and not the script: a syllable taken from "nobody" still carries "nobody". Here no word was ever said, so whole runs of syllables may stay
together, with the joins a throat makes and not the ones scissors make. Takes go to tools/voices/bank/<voice>_<register>_<n>.ogg, laughter to *_laugh_<n>."""
import argparse, json, os, random, re, subprocess, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); TTS = os.path.join(os.path.dirname(HERE), "tts"); sys.path.insert(0, TTS)
import numpy as np
BANK = os.path.join(HERE, "bank")
# how many takes of about five seconds; whoever is not named gets two
MANY = {"danny_real": 6, "danny_camera": 4, "danny_whisper": 5, "danny_afraid": 3, "danny_spent": 4, "danny_shout": 3, "mom_real": 5, "zoe_real": 4, "guard_real": 3, "officer_a_real": 3, "officer_b_real": 2, "zoe_whisper": 2, "ricky_real": 3, "nell_real": 3}
LAUGH = {"danny_real": "laughing quietly to himself, warm, only laughter", "mom_real": "laughing softly, tender, only laughter", "zoe_real": "short dry laugh, only laughter", "nell_real": "giggling, happy, only laughter", "ricky_real": "easy host's laugh, only laughter", "danny_spent": "crying quietly, sobbing breath, only weeping", "mom_real_weep": "crying softly, sobbing breath, only weeping"}
ON = "b d g k l m n p r s t v w h f th sh y b d m n l h w br fl pl st tr".split(); MID = "l m n r s t d v k th nd mb st ll nn w b g".split(); V = "a e i o u a e i o ai ee oo ow".split(); LOW = "a e i er en el a o y".split(); END = "n l s t m n l d".split() + [""] * 6
def nonsense(key, whisper=False):
    r = random.Random(key); said = set(re.findall(r"[a-z]+", " ".join(open(os.path.join(HERE, "..", "..", "game/Assets/StreamingAssets/lines", f), encoding="utf-8").read().lower() for f in ("ch1.json", "ch2.json", "ch4.json", "mom.json", "barks.json"))))
    def word():
        while True:
            n = r.choice((1, 2, 2, 2, 3)); w_ = r.choice(ON) + r.choice(V) + "".join(r.choice(MID) + r.choice(LOW) for _ in range(n - 1)); w = w_ + (("" if w_[-1] in "rnl" else r.choice(END)) if n > 1 else r.choice(("lm", "v", "nth", "b", "ft", "nd")))
            if w not in said: return w
    out = []
    for n, stop in r.choice((((4, ","), (3, "."), (4, "?")), ((2, "."), (5, ","), (3, "!")), ((3, "?"), (5, ".")), ((5, ","), (2, "..."), (3, ".")))): w = [word() for _ in range(n)]; out.append((" ".join(w).capitalize() if not out or out[-1][-1] in ".?!" else " ".join(w)) + stop)
    return " ".join(out)
def jobs():
    from lines import CAST, REFS
    J = []
    for v, c in CAST["voices"].items():
        for reg, r in c["registers"].items():
            k = f"{v}_{reg}"; ref = os.path.join(REFS, k + ".wav")
            if v == "creator_tori" or not os.path.exists(ref): continue
            for i in range(MANY.get(k, 2)):
                mood = ("", "asking, curious", "matter of fact, trailing off", "lively", "quiet, thinking", "tender")[i % 6]; J.append((i, f"{k}_{i}", f"({', '.join(x for x in (r['style'], mood) if x)}){nonsense(f'{k}{i}')}", ref, r.get("cfg", 2.0)))
    for k, how in LAUGH.items():
        v = k.replace("_weep", ""); wet = "weep" in how or "cry" in how
        for i in range(3): J.append((i * .5, f"{v}_{'weep' if wet else 'laugh'}_{i}", f"({how}){('Hh... hah... ah, hh, hh... ah.', 'Ah... hh... hhh, ah... hh.', 'Hhh... mm... hh, hh, ah.')[i] if wet else ('Haha! Ha, ha ha... hah.', 'Heh... ha ha ha. Ha.', 'Ha! ...Haha, ha.')[i]}", os.path.join(REFS, v + ".wav"), 2.0))
    lead = {"danny": 0, "mom": 1, "zoe": 2}; J.sort(key=lambda j: (int(j[0]) > 1, lead.get(j[1].split("_")[0], 3), j[0])); return J
def main():
    a = argparse.ArgumentParser(); a.add_argument("ids", nargs="*"); a.add_argument("--plan", action="store_true"); a.add_argument("--slots", type=int, default=4); a = a.parse_args(); os.makedirs(BANK, exist_ok=True); note = os.path.join(BANK, "bank.json"); N = json.load(open(note)) if os.path.exists(note) else {}
    todo = [j for j in jobs() if j[1] not in N and (not a.ids or any(re.search(p, j[1]) for p in a.ids))]; print(len(jobs()), "takes,", len(todo), "to record", flush=True)
    if a.plan: [print(j[1], j[2]) for j in todo]; return
    if not todo: return
    import post, record; record.polite(); import engine; m = engine.load(threads=2); print("ready", flush=True)
    for j, x, info in engine.speak_many(m, [{"id": k, "seed": zlib.crc32(k.encode()) % 2 ** 31, "text": t, "ref": ref, "cfg": cfg, "steps": 10, "max_seconds": 5 if "laugh" in k or "weep" in k else 9} for _, k, t, ref, cfg in todo], a.slots):
        x = post.trim(post.clean(post.hp(x.astype(np.float64), record.RATE, 45), record.RATE), record.RATE); x = x / (np.abs(x).max() + 1e-9) * .7
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", "48000", "-ac", "1", "-i", "-", "-map_metadata", "-1", "-c:a", "libvorbis", "-q:a", "7", os.path.join(BANK, j["id"] + ".ogg")], input=x.astype(np.float32).tobytes(), check=True)
        N[j["id"]] = {"say": j["text"], "seed": j["seed"], "len": round(len(x) / record.RATE, 2)}; json.dump(N, open(note, "w"), indent=0, ensure_ascii=False); print(j["id"], N[j["id"]]["len"], info, flush=True)
if __name__ == "__main__": main()
