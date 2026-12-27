#!/usr/bin/env python3
"""Downloads the CC0 and public domain recordings listed in sources.json (OpenGameArt, Internet Archive, National Park Service) into the cache used by kit.py (env OW_SFX_CACHE), so build.py can be repeated.
python3 tools/audio/sfx/fetch_sources.py [key ...]      needs curl, unzip, tar; py7zr for .7z archives.  Nothing that is downloaded is ever executed."""
import json, os, re, subprocess, sys, urllib.parse as u
H = os.path.dirname(os.path.abspath(__file__)); R = os.environ.get("OW_SFX_CACHE", "/tmp/claude-0/s/282951432626/scratchpad/sfx/oga")
def unpack(p, o):
    n = p.lower()
    if n.endswith(".zip"): subprocess.run(["unzip", "-qn", p, "-d", o], check=False)
    elif n.endswith(".7z"): import py7zr; py7zr.SevenZipFile(p).extractall(o)
    elif re.search(r"\.tar(\.\w+)?$|\.tgz$", n): subprocess.run(["tar", "xf", p, "-C", o], check=False)
def main(keys):
    man = json.load(open(os.path.join(H, "sources.json")))
    for key, d in man.items():
        if keys and key not in keys: continue
        assert {"CC0", "Public domain"} & set(d["licences"]), key
        o = os.path.join(R, key); os.makedirs(o, exist_ok=True)
        for f in d["files"]:
            p = os.path.join(o, u.unquote(f.split("/")[-1]))
            if os.path.exists(p + ".ok"): continue
            rng = ["-r", f"0-{d['first_bytes'] - 1}"] if "first_bytes" in d else ["-C", "-"]
            if subprocess.run(["curl", "-sSL", "--retry", "3", "-m", "1500", *rng, "-o", p, f]).returncode in (0, 33): unpack(p, o); open(p + ".ok", "w").close()
            else: print("failed", f)
        print(key, "-", d["title"], "by", d["author"])
if __name__ == "__main__": main(sys.argv[1:])
