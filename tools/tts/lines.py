"""Reads cast.json and the line files and decides, for every recorded line, who says it, in which register, how, and through what."""
import glob, hashlib, json, os, re
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.dirname(os.path.dirname(HERE))
CAST = json.load(open(os.path.join(HERE, "cast.json"), encoding="utf-8"))
TEMP = os.environ.get("VOICE_TEMP", "/tmp/claude-0/s/282951432626/scratchpad/voices"); OUT = os.path.join(ROOT, "game/Assets/Audio/VO"); REFS = os.path.join(HERE, "refs")
# Stage notes the voice model cannot use, or would read aloud.
NOTES = [r"^1996 TV host.*?in a mall\.", r"^Twenty-three, big-brother warmth, voice boxed in by a foam mascot head\.", r"^Toy store clerk.*?a thousand times\.", r"^(Same|Mall|1996) (dispatcher|announcer|manager|events manager|cinema ad)[.,]", r"^voicemail greeting recorded years ago,", r"^same announcer,",
         r"\b(muffled|heard muffled)( (by|through) [^,.;]*)?\b", r"\b(through|from) (the|a|down the)( bedroom| closet)? (door|hall|kitchen|next room)\b", r"\b(on a bad line|engine or room tone under it|next room|black screen|outdoors|a little distance|toy speaker|echoing|thirty meters off|tinny laptop speaker|cheap little speaker)(?=[,;.])", r"^phone,", r"\(.*?\)", r"\breused in \S+", r"[^.,;]*\b(filter|same take|same file|tape six|tape two)\b[^.,;]*", r"stress (the \w+ )?'[^']*'( and '[^']*')?", r"\b(must not|do not) hint[^.;]*", r"\bPA echo[^.,;]*", r"\bhard cut[^.,;]*", r"[^.,;]*\bcrowd '\w+' after\b[^.,;]*", r"\bnail it\b", r"\brecorded in one take\b", r"[^.;]*\breplayed inside\b[^.;]*", r"\bleave it there\b", r"'[^']*' (is|lands|to a) [^.;,]*"]
def direction(d):
    for n in NOTES: d = re.sub(n, "", d, flags=re.I)
    d = re.sub(r"[()\[\]]", "", d.replace("THE ", "the ")).replace(";", ",").replace("'", "’"); d = re.sub(r"\s+", " ", d); d = re.sub(r"\s*([.,])(\s*[.,])+", r"\1", d).strip(" .,:")
    if len(d) > 170: d = d[:170].rsplit(".", 1)[0] if "." in d[:170] else d[:170].rsplit(",", 1)[0]
    return d
def spoken(t):
    t = re.sub(r"\[[^\]]*\]", "", t).replace("\n", " ").replace("’", "'").replace("“", '"').replace("”", '"'); t = re.sub(r"^\s*\.\.\.\s*", "", t); t = re.sub(r"\b([A-Z]{3,})\b", lambda m: m.group().capitalize(), t) if not re.search(r"\b(PA|TV)\b", t) else t
    return re.sub(r"\s+", " ", t).strip()
def pick(voice, id, d):
    regs = CAST["voices"][voice]["registers"]
    if CAST["register_ids"].get(id) in regs: return CAST["register_ids"][id]
    for r in CAST["register_rules"]:
        if voice in r["voices"] and r["register"] in regs and re.search(r["match"], d, re.I) and not re.search(r.get("unless", r"$^"), d, re.I): return r["register"]
    return next(iter(regs))
def all_lines():
    out = []
    for f in sorted(glob.glob(os.path.join(ROOT, "game/Assets/StreamingAssets/lines/*.json"))):
        for id, l in json.load(open(f, encoding="utf-8")).items():
            if not l.get("vo"): continue
            voice = l.get("voice") or l["who"]
            if voice not in CAST["voices"]: raise SystemExit(f"{id}: nobody is cast as '{voice}' (tools/tts/cast.json)")
            d = l.get("dir", ""); say = CAST["say"].get(id) or l.get("tts") or l["text"]; reg = pick(voice, id, d); imp = CAST["important"]
            chain = next((r["chain"] for r in CAST["treatment_rules"] if re.search(r["id"], id)), [])
            out.append({"id": id, "voice": voice, "register": reg, "dir": d, "act": CAST["act"].get(id) or direction(d), "say": spoken(say), "cut": say.rstrip().endswith("—") or "cut off" in d and "mid-word" in d, "chain": chain, "file": os.path.basename(f),
                        "important": voice in imp["voices"] or bool(re.search(imp["beats"], l.get("beat", ""))) or id in imp["ids"]})
    return out
def dry_of(l): return CAST["same_take"].get(l["id"], l["id"]) # one performance, several speakers
def lines_of(voice): return [l for l in all_lines() if l["voice"] == voice]
def signature(l):
    v = CAST["voices"][l["voice"]]; r = v["registers"][l["register"]]; ref = os.path.join(REFS, f"{l['voice']}_{l['register']}.wav"); g = CAST["generation"]
    h = hashlib.sha1(open(ref, "rb").read()).hexdigest() if os.path.exists(ref) else ""
    dry = hashlib.sha1(json.dumps([l["say"], l["act"], r["style"], h, g["cfg"], g["steps"], r.get("cfg"), l["cut"], CAST["model"]["id"]]).encode()).hexdigest()[:16]
    return dry, hashlib.sha1(json.dumps([dry, l["chain"], CAST["loudness_lufs"].get(l["register"]), VERSION]).encode()).hexdigest()[:16]
def prompt(l):
    """What the voice model is told: how this register sounds, how this line is played, and the words."""
    v = CAST["voices"][l["voice"]]["registers"][l["register"]]; act = l["act"][:1].lower() + l["act"][1:]; return f"({', '.join(x for x in (v['style'], act) if x)}){l['say']}"
VERSION = 2 # raise when post.py changes the sound
if __name__ == "__main__":
    import collections
    for l in all_lines(): print(f"{l['id']:24}{l['voice']+'/'+l['register']:18}{'*' if l['important'] else ' '}{'CUT ' if l['cut'] else ''}{'+'.join(l['chain']):20} ({l['act']}) {l['say']}")
