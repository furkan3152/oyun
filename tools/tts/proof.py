"""Proof takes: a few lines, several takes each, into a folder of your choice. Never touches the game, state.json or the dry masters.
  proof.py --out DIR [--takes 3] c1_07_danny_04 c5_02_danny_03 "c2_01_danny_01=low, close, still out of breath"      speak ("=..." tries another direction; stops can be resumed, --more adds takes)
  proof.py --out DIR --mix mom_call "c1_07_mom_01 .5 c1_07_danny_01 .9 c1_07_mom_02"                                 one file, pauses in seconds, effects as in the game
  proof.py --out DIR --keep c1_07_danny_01_1                                                                          prefer this take
Every take stays in DIR/takes with its measurements in DIR/proof.json; the best one of each line is DIR/<id>.wav (dry) and DIR/<id>.wet.wav."""
import argparse, json, os, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import numpy as np, soundfile as sf
import post, record
from lines import CAST, REFS, all_lines, prompt
R = record.RATE
def main():
    a = argparse.ArgumentParser(); a.add_argument("ids", nargs="*"); a.add_argument("--out", required=True); a.add_argument("--takes", type=int, default=3); a.add_argument("--slots", type=int, default=5); a.add_argument("--mix", default=""); a.add_argument("--dry", action="store_true"); a.add_argument("--more", action="store_true"); a.add_argument("--keep", action="store_true"); a.add_argument("--register", default=""); a = a.parse_args()
    by = {l["id"]: l for l in all_lines()}; T = os.path.join(a.out, "takes"); os.makedirs(T, exist_ok=True); log = os.path.join(a.out, "proof.json"); J = json.load(open(log)) if os.path.exists(log) else {}
    if a.keep:
        for k in a.ids: i = k.rpartition("_")[0]; keep(a.out, i, {**by[i], "register": J[k]["register"]}, J, k)
        return
    if a.mix:
        out = [np.zeros(int(.3 * R))]
        for w in a.ids[0].split():
            if w[0] in ".0123456789": out.append(np.zeros(int(float(w) * R))); continue
            l = by[w]; x, _ = sf.read(os.path.join(a.out, w + ".wav")); y = x if a.dry else post.wet(x, R, l["chain"], w); out.append(post.loud(y, R, CAST["loudness_lufs"].get(l["register"], -20.5)))
        y = np.concatenate(out + [np.zeros(int(.4 * R))]); n = np.random.default_rng(1).normal(size=len(y)) * 10 ** (-66 / 20); sf.write(os.path.join(a.out, a.mix + ".wav"), y + post.lp(n, R, 2500), R, subtype="PCM_16"); print(a.mix, round(len(y) / R, 1), "s"); return
    import engine; jobs = []; lines = {}
    for s in a.ids:
        i, _, act = s.partition("="); l = dict(by[i]); l["act"] = act or l["act"]; l["register"] = a.register or l["register"]; lines[i] = l; have = len([k for k in J if k.rpartition("_")[0] == i]); n = len(l["say"].split())
        for k in range(have, have + a.takes if a.more else max(have, a.takes)): jobs.append({"id": i, "k": k, "seed": (zlib.crc32(i.encode()) + 7919 * k) % 2 ** 31, "text": prompt(l), "ref": os.path.join(REFS, f"{l['voice']}_{l['register']}.wav"), "cfg": CAST["voices"][l["voice"]]["registers"][l["register"]].get("cfg", CAST["generation"]["cfg"]), "steps": CAST["generation"]["steps"], "max_seconds": 3 + n * .85})
    if not jobs: [keep(a.out, i, l, J) for i, l in lines.items()]; return
    ears = record.Ears()
    for j, x, info in engine.speak_many(engine.load(), jobs, a.slots):
        l = lines[j["id"]]; opens = post.edge(x, R); x = post.trim(post.clean(post.hp(x.astype(np.float64), R, 45), R), R, cut=l["cut"]); p = os.path.join(T, f"{j['id']}_{j['k']}.wav"); sf.write(p, x, R, subtype="PCM_24"); r = ears(wav=p, text=l["say"], ref=j["ref"])
        if CAST["voices"][l["voice"]]["registers"][l["register"]].get("unvoice") and r.get("hum", 0) > .35: sf.write(p, post.unvoice(x, R), R, subtype="PCM_24"); r = ears(wav=p, text=l["say"], ref=j["ref"])
        r["opens"] = opens; s, why = record.judge(l, r, info["runaway"]); J[f"{j['id']}_{j['k']}"] = {"score": s, "why": why, "seed": j["seed"], "register": l["register"], "prompt": j["text"], **{k: v for k, v in r.items() if k != "e"}}; json.dump(J, open(log, "w"), indent=1, ensure_ascii=False)
        print(f"{j['id']}_{j['k']} {s} {why} f0 {r.get('f0')} spread {r.get('spread')} wps {r.get('wps')} same {r.get('same')} {r['seconds']} s | {r.get('heard')}", flush=True)
    for i, l in lines.items(): keep(a.out, i, l, J)
def keep(out, i, l, J, best=None):
    best = best or min((k for k in J if k.rpartition("_")[0] == i), key=lambda k: J[k]["score"]); x, _ = sf.read(os.path.join(out, "takes", best + ".wav")); t = CAST["loudness_lufs"].get(l["register"], -20.5)
    sf.write(os.path.join(out, i + ".wav"), x, R, subtype="PCM_24"); sf.write(os.path.join(out, i + ".wet.wav"), post.loud(post.wet(x, R, l["chain"], i), R, t), R, subtype="PCM_16"); print("kept", best, J[best]["score"])
if __name__ == "__main__": main()
