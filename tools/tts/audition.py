"""Voice auditions. `audition.py invent` designs new voices from the written descriptions in cast.json; `audition.py registers` makes the
other registers (camera, whisper...) from an already chosen reference, so they stay the same person. Resumable. Files land in $VOICE_TEMP/aud."""
import json, os, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import soundfile as sf
from lines import CAST, TEMP, lines_of
OUT = os.path.join(TEMP, "aud"); os.makedirs(OUT, exist_ok=True)

def jobs(mode, only):
    todo = []
    for name, v in CAST["voices"].items():
        if only and name not in only: continue
        for reg, r in v["registers"].items():
            base = r.get("seed_from"); src = base if base and "/" in base else f"{name}/{base}" # "guard/real" takes another voice as the starting point: the same man, younger
            if bool(base) != (mode == "registers"): continue
            text = r["audition"] or " ".join([l["say"] for l in sorted(lines_of(name), key=lambda l: -len(l["say"]))][:2])
            for k in range(r.get("auditions") or (v["auditions"] if not base else 4)):
                path = os.path.join(OUT, f"{name}_{reg}_{k}.wav"); j = {"path": path, "seed": zlib.crc32(f"{name}{reg}".encode()) % 100000 + k, "max_seconds": 6 + len(text.split()) * .8, "line": text, "k": k}
                if base:
                    ref = os.path.join(HERE, "refs", src.replace("/", "_") + ".wav")
                    if not os.path.exists(ref): continue
                    j["text"] = f"({r['style_alt'] if k % 2 and 'style_alt' in r else r['style']}){text}"; j["ref"] = ref
                else: j["text"] = f"({v['person_alt'] if k % 2 and 'person_alt' in v else v['person']}, {r['describe']}){text}"
                if not os.path.exists(path): todo.append(j)
    first = {v: i for i, v in enumerate(only)}; todo.sort(key=lambda j: (j["k"] // 5, first.get(next((v for v in sorted(first, key=len, reverse=True) if os.path.basename(j["path"]).startswith(v + "_")), ""), 99), j["path"])); return todo # every voice gets a first look before anyone gets a tenth
if __name__ == "__main__":
    import engine
    q = jobs(sys.argv[1], sys.argv[2:]); print(len(q), "takes", flush=True)
    if q:
        for j, x, info in engine.speak_many(engine.load(), q, slots=int(os.environ.get("VOICE_SLOTS", 5))):
            sf.write(j["path"] + ".tmp", x, engine.RATE, format="WAV", subtype="PCM_24"); os.replace(j["path"] + ".tmp", j["path"]); json.dump({**{a: j[a] for a in ("text", "line", "seed")}, **info}, open(j["path"][:-4] + ".json", "w")); print(os.path.basename(j["path"]), round(len(x) / engine.RATE, 1), info, flush=True)
