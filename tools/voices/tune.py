"""From a written line to what a voice does with it: syllables with stress, pitch, length and loudness, and the silences between them. No sound in here."""
import math, os, random, re, sys, zlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, os.path.join(os.path.dirname(HERE), "tts"))
LITTLE = set("a an the and or but of to in on at is it's its i i'm i've i'd me my you your you're he he's his him she she's her we we're they they're them it that that's this was were be been do does did don't have has had for with from as so if not no can can't could would will i'll you'll just there there's what who how when where why are am by up out".split())
ASKS = re.compile(r"^\W*(what|who|who's|how|when|where|why|which)\b", re.I)
PENTA = (0, 2, 4, 7, 9) # C D E G A: the notes of "Smile at Merryfield"

def syllables(w):
    w = re.sub(r"[^a-z']", "", w.lower().replace("\u2019", "'")); w = re.sub(r"'(s|d|m|ll|re|ve|t)$", "", w)
    return max(1, len(re.findall(r"[aeiouy]+", re.sub(r"(?<=[^aeioul])e$|(?<=[^aeiouytd])ed$|(?<=[^aeiouysxzcg])es$", "", w)))) if w else 1

PAUSE = {",": .15, ";": .22, ":": .22, "\u2014": .10, ".": .34, "!": .32, "?": .38, "...": .58, "\n": .4}
def phrases(text):
    """[(words, mark)], and whether the line opens with a hesitation."""
    t = re.sub(r"\[[^\]]*\]", " ", text).replace("\u2026", "...").replace("\u2019", "'"); lead = bool(re.match(r"\s*\.\.\.", t)); out = []
    for m in re.finditer(r"([^.,;:!?\u2014\n]*)(\.\.\.|[.,;:!?\u2014\n]|$)", t):
        w = re.findall(r"[A-Za-z0-9'%$-]+", m.group(1)); w = [x for y in w for x in y.split("-") if re.search(r"\w", x)]
        if w: out.append([w, m.group(2) or "."])
        elif out and m.group(2) and (m.group(2) == "..." or out[-1][1] in ",;:"): out[-1][1] = m.group(2)
    return out, lead

def lean(st, hum, strength):
    """Bends a pitch towards the nearest note of the song."""
    midi = 69 + 12 * math.log2(hum / 440) + st; best = min((12 * o + p for o in range(2, 9) for p in PENTA), key=lambda n: abs(n - midi)); return st + strength * (best - midi)

def plan(l, v, reg, seed=None):
    """l: id, say, dir, cut. v: voice settings, reg: register settings. Returns syllables and silences in order."""
    r = random.Random(zlib.crc32((seed or l["id"]).encode())); d = l["dir"].lower(); P, lead = phrases(l["say"]); name = reg["name"]
    pace = v["pace"] * reg["pace"] * (1.14 if re.search(r"\b(fast|faster|quick|rushed|rapid|jogging|running)\b", d) else 1) * (.88 if re.search(r"\b(slow|slowly|unhurried|stretch\w*)\b", d) else 1)
    sing = v["sing"].get(name, reg["sing"]) * (.72 if re.search(r"\b(flat|dead|deadpan|monotone|dull|dry)\b", d) else 1.15 if re.search(r"\b(giddy|joy|delighted|gleeful|sunny|excited|triumph)\b", d) else 1); hum = v["hum"].get(name, 0); out = []
    if lead: out.append({"rest": .16 + .10 * r.random(), "hesitates": True})
    said = -1; K = len(P)
    for k, (words, mark) in enumerate(P):
        S = []; ask = mark == "?"; wh = ask and bool(ASKS.match(" ".join(words))); end = mark in (".", "!", "?", "...") or k == K - 1; loud = mark == "!" or any(len(w) > 2 and w.isupper() for w in words)
        for i, w in enumerate(words):
            n = syllables(w); small = w.lower() in LITTLE and len(words) > 1 and i < len(words) - 1
            for j in range(n): S.append({"stress": (0 if small else 2 if n > 1 and j == (1 if n > 2 and re.match(r"(re|de|be|a|e|im|in|ex|un)[b-df-hj-np-tv-z]", w.lower()) else 0) else 2 if n == 1 else 0) + (1 if w.isupper() and len(w) > 2 else 0), "word": j == 0})
        n = len(S); nucleus = max((i for i in range(n) if S[i]["stress"]), default=n - 1); fall = 1 - .35 * k / max(1, K) # every sentence starts a little lower than the one before
        for i, s in enumerate(S):
            u = i / max(1, n - 1); st = sing * (.42 * fall - .62 * u + r.gauss(0, .10))
            if s["stress"]: st += sing * (.30 + .10 * r.random()) * (1.45 if i == nucleus else 1) * (1.35 if loud else 1)
            else: st -= sing * .10
            glide = 0.
            if i >= nucleus:
                q = (i - nucleus + 1) / (n - nucleus)
                if ask and not wh: st += sing * (.35 + .95 * q); glide = sing * .55 if i == n - 1 else 0
                elif ask: st += sing * (.45 - .5 * q); glide = sing * .28 if i == n - 1 else 0
                elif mark == "...": st -= sing * .18 * q; glide = -sing * .10
                elif mark in ",;:": st += sing * .28 * q; glide = sing * .15 if i == n - 1 else 0
                elif mark == "\u2014": st += sing * .15
                else: st -= sing * .55 * q; glide = -sing * .42 if i == n - 1 else 0
            long = (1.24 if s["stress"] else .78) * (1.12 if i == nucleus else 1) * r.uniform(.90, 1.12)
            if i == n - 1 and end: long *= {"...": 1.65, "!": 1.35, "?": 1.30}.get(mark, 1.38) * reg["hold"]
            elif i == n - 1: long *= 1.16
            if loud and i == nucleus and n <= 4: long *= 1.25
            last = i == n - 1; cut = last and (mark == "\u2014" or l["cut"] and k == K - 1)
            if cut: long *= .62
            if name == "weeping": st += r.gauss(0, .5)
            out.append({"st": lean(st, hum, v["tune"]) if hum else st, "glide": glide, "len": long / pace, "db": (1.8 if s["stress"] else -1.6) - 2.4 * u + (1.2 if i == nucleus else 0) - (1.8 if last and end and not ask and mark != "!" else 0), "stress": s["stress"], "first": i == 0, "last": last, "end": last and end, "cut": cut, "word": s["word"], "mark": mark})
            if not last and s["stress"] and name in ("afraid", "spent", "weeping") and r.random() < .10: out.append({"rest": r.uniform(.05, .11)})
        if k < K - 1:
            p = PAUSE.get(mark, .2) * r.uniform(.85, 1.2) * {"afraid": 1.05, "camera": .72, "spent": 1.45, "whisper": 1.15, "shout": .95, "weeping": 1.35}.get(name, 1); out.append({"rest": p, "breath": mark in (".", "!", "?", "...") and (name in ("afraid", "spent", "weeping") or p > .4)})
    return out
if __name__ == "__main__":
    print(phrases("...Okay, buddy. That's\u2014 yep. You can let go now."), [syllables(w) for w in "nobody Merryfield doesn't basically little".split()])
