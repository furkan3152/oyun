#!/usr/bin/env python3
"""Compares the sound names written in the game's C# with this set.  Prints names the code asks for that have no recording (they fall back to the built-in synth)."""
import os, re, sys, glob
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import ROOT, REG, OUT
import build
C = os.path.join(ROOT, "game", "Assets", "OneWatching")
def code():
    out = {}
    pat = re.compile(r'\b(?:Sfx|SfxAt|Loop|LoopAt|LoopOn|Sound|Click|Play|PlayUi|Ui|Caption|sfx|sound|Clip|clip|loop|PlayAt|Sting|Amb|Hum)\(\s*(?:[\w.]+\s*,\s*)?"([a-z][a-z0-9_]+)"'); q = re.compile(r'"([a-z]+(?:_[a-z0-9]+)+)"')
    for p in glob.glob(C + "/**/*.cs", recursive=True):
        if p.endswith("Synth.cs"): continue
        s = open(p, encoding="utf-8", errors="replace").read()
        for m in pat.finditer(s): out.setdefault(m.group(1), set()).add(os.path.basename(p))
        for line in s.split("\n"):
            if re.search(r"\b(Sfx|SfxAt|Loop|LoopAt|Sound|Clip)\(", line):
                for m in q.finditer(line[re.search(r"\b(Sfx|SfxAt|Loop|LoopAt|Sound|Clip)\(", line).start():][:160]): out.setdefault(m.group(1), set()).add(os.path.basename(p))
    t = open(C + "/Audio/SoundTable.cs", encoding="utf-8").read(); alias = dict(re.findall(r'\["(\w+)"\]\s*=\s*"(\w+)"', t)); return out, alias
if __name__ == "__main__":
    build.load(); names, alias = code(); music = {os.path.splitext(os.path.basename(p))[0].lower() for p in glob.glob(OUT + "/**/*.ogg", recursive=True)}
    low = {n.lower() for n in REG}
    def ok(n):
        n = n.lower(); a = alias.get(n) or ("foot_" + n[9:] if n.startswith("footstep_") else None); return n in low or n in music or (a or "") in low or n + "_1" in low or n + "_1" in music
    for n in sorted(names):
        if not ok(n): print(f"{n:28s} {', '.join(sorted(names[n]))}")
