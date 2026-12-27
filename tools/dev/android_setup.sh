#!/usr/bin/env bash
# Puts the parts for Android builds (ARM64, IL2CPP) beside the Unity Editor. Needs: bash, curl, python3, 2.5 GB free, 1.6 GB of it for good.
# usage: tools/dev/android_setup.sh            install what is missing
#        tools/dev/android_setup.sh --check    only say what is there, and try the compiler
# The large package of the maker (2.6 GB, 8.1 GB unpacked) is read as a stream and never stored; only what a 64-bit IL2CPP build needs is written.
# Every download is held against its published sum before it reaches the Editor. A part that is there already is left alone: to renew one, remove its folder first.
# The command-line tools and CMake are not optional: the Editor stops the build without them (CMake because of the even frame pacing the game has switched on).
# Installing means accepting the Android SDK and NDK terms of Google: https://developer.android.com/studio/terms
set -euo pipefail
VER=6000.7.1f1; REV=d6f3d73be958
DATA="${UNITY_DATA:-/root/Unity/Hub/Editor/$VER/Editor/Data}"; DEST="$DATA/PlaybackEngines/AndroidPlayer"
[ -d "$DATA/PlaybackEngines" ] || { echo "No Editor $VER at $DATA (UNITY_DATA=<Editor/Data>)"; exit 1; }
STAGE="$(dirname "$DATA")/.android-setup"   # same disk as the Editor, but not where a running Editor looks for platforms

check() {
  local bad=0 p
  for p in UnityEditor.Android.Extensions.dll Variations/il2cpp/Release/Libs/arm64-v8a/libunity.so Variations/il2cpp/Development/Libs/arm64-v8a/libunity.so \
           Variations/il2cpp/Common/StaticLibs/arm64-v8a/libunityexternal.a OpenJDK/bin/javac NDK/source.properties SDK/build-tools/36.0.0/aapt2 \
           SDK/build-tools/36.0.0/apksigner SDK/platforms/android-36/android.jar SDK/platform-tools/adb SDK/cmdline-tools/21.0/bin/sdkmanager SDK/cmake/3.22.1/bin/cmake; do
    [ -e "$DEST/$p" ] || { echo "MISSING $p"; bad=1; }
  done
  [ $bad = 0 ] || return 1
  local t; t="$(mktemp -d)"
  printf '#include <vector>\n#include <string>\n#include <stdexcept>\n#include <atomic>\nstd::atomic<__int128> big;\nextern "C" int f(int n){std::vector<std::string> v(n,"a");try{return (int)v.at(n+1).size();}catch(std::out_of_range&){return (int)v.size();}}\n' > "$t/a.cpp"
  "$DEST/NDK/toolchains/llvm/prebuilt/linux-x86_64/bin/clang++" --target=aarch64-linux-android29 -O2 -shared -fPIC -static-libstdc++ "$t/a.cpp" -latomic -o "$t/a.so" || bad=1
  [ -s "$t/a.so" ] && "$DEST/NDK/toolchains/llvm/prebuilt/linux-x86_64/bin/llvm-strip" "$t/a.so" || bad=1
  rm -f "$t/a.cpp" "$t/a.so"; rmdir "$t"
  [ $bad = 0 ] && { echo "ANDROID PARTS OK"; du -sm "$DEST"; } || { echo "The compiler of the NDK does not work"; return 1; }
}
if [ "${1:-}" = --check ]; then check; exit; fi

free() { df -Pm "$DATA" | awk 'NR==2{print $4}'; }
[ "$(free)" -ge "${NEED_MB:-2500}" ] || { echo "Only $(free) MB free, ${NEED_MB:-2500} wanted"; exit 1; }
[ -e "$STAGE" ] && { echo "$STAGE is left from a run that broke off (or one is running). Look at it, remove it, start again."; exit 1; }
mkdir "$STAGE"; trap 'rm -rf -- "$STAGE"' EXIT

cat > "$STAGE/take.py" <<'E'
import hashlib, os, re, shutil, stat, subprocess, sys, zipfile, zlib
MB = 1 << 20

def inside(root, name):
    parts = [p for p in name.split("/") if p not in ("", ".")]
    if name.startswith("/") or ".." in parts or "\\" in name or "\0" in name: raise SystemExit("bad path in the archive: %r" % name)
    return os.path.join(root, *parts), "/".join(parts)

def link_ok(root, at, to):
    if os.path.isabs(to) or not os.path.normpath(os.path.join(os.path.dirname(at), to)).startswith(root + os.sep): raise SystemExit("bad link in the archive: %r" % to)

def curl(url, start=0):
    return subprocess.Popen(["curl", "-fsS", "--proto", "=https", "--proto-redir", "=https", "-L", "-r", "%d-" % start, url], stdout=subprocess.PIPE)

class Net:
    """The bytes of a file on the net, hashed as they pass. A broken line is taken up again where it broke."""
    def __init__(s, url, size, algo):
        s.url, s.size, s.at, s.sum, s.tries = url, size, 0, hashlib.new(algo), 0
        s.p = curl(url)
    def chunk(s, n=MB):
        while s.at < s.size:
            b = s.p.stdout.read(min(n, s.size - s.at))
            if b: s.at += len(b); s.sum.update(b); return b
            s.p.wait(); s.tries += 1
            if s.tries > 8: raise SystemExit("the line broke too often: " + s.url)
            s.p = curl(s.url, s.at)
        return b""
    def done(s, want):
        while s.chunk(): pass
        s.p.stdout.close(); s.p.terminate(); s.p.wait()
        if s.sum.hexdigest() != want: raise SystemExit("wrong sum: %s has %s, published is %s" % (s.url, s.sum.hexdigest(), want))

def package(url, size, md5, root, drop):
    """xar package > gzip > cpio (old portable format), all in one pass."""
    net = Net(url, size, "md5"); buf = b""
    while len(buf) < 28: buf += net.chunk()
    if buf[:4] != b"xar!": raise SystemExit("not a package")
    head, toc = int.from_bytes(buf[4:6], "big"), int.from_bytes(buf[8:16], "big")
    while len(buf) < head + toc: buf += net.chunk()
    text = zlib.decompress(buf[head:head + toc]).decode()
    # the block of the file named Payload: the last <data> before its name
    part = text[:text.index("<name>Payload</name>")].rsplit("<data>", 1)[1]
    skip, left = head + toc + int(re.search(r"<offset>(\d+)<", part)[1]), int(re.search(r"<length>(\d+)<", part)[1])
    while len(buf) < skip: buf = buf + net.chunk()
    raw = buf[skip:]
    def plain():
        nonlocal raw, left
        z = zlib.decompressobj(31)
        while left > 0:
            if not raw: raw = net.chunk()
            if not raw: raise SystemExit("package ends too early")
            raw = raw[:left]; left -= len(raw); b, raw = raw, b""
            while b:
                o = z.decompress(b, 4 * MB)
                if o: yield o
                if z.eof: b, z = z.unused_data, zlib.decompressobj(31)
                else: b = z.unconsumed_tail
    src, have = plain(), bytearray()
    def read(n):
        while len(have) < n:
            b = next(src, None)
            if b is None: raise SystemExit("package ends in the middle of a file")
            have.extend(b)
        b = bytes(have[:n]); del have[:n]; return b
    kept = bytes_ = left_out = 0
    while True:
        h = read(76)
        if h[:6] != b"070707": raise SystemExit("unknown entry in the package")
        mode, nlen, flen = int(h[18:24], 8), int(h[59:65], 8), int(h[65:76], 8)
        name = read(nlen)[:-1].decode()
        if name == "TRAILER!!!": break
        path, rel = inside(root, name); take = not drop(rel)
        if stat.S_ISDIR(mode):
            if take: os.makedirs(path, exist_ok=True)
        elif stat.S_ISREG(mode):
            out = None
            if take:
                os.makedirs(os.path.dirname(path), exist_ok=True); out = open(path, "xb"); kept += 1; bytes_ += flen
            else: left_out += 1
            while flen:
                b = read(min(flen, MB)); flen -= len(b)
                if out: out.write(b)
            if out: out.close(); os.chmod(path, mode & 0o755 | 0o644)
        else: raise SystemExit("neither file nor folder in the package: " + rel)
    net.done(md5)
    print("  %d files, %d MB kept, %d left out" % (kept, bytes_ // 1000000, left_out), flush=True)

def archive(url, size, algo, want, root, top, drop, tmp):
    """zip file: stored, checked, unpacked, removed. 'top' is the folder inside that is taken away."""
    net = Net(url, size, algo); f = os.path.join(tmp, "download.zip")
    with open(f, "xb") as o:
        while True:
            b = net.chunk()
            if not b: break
            o.write(b)
    net.done(want); kept = bytes_ = 0; links = []
    with zipfile.ZipFile(f) as z:
        for i in z.infolist():
            if top and not i.filename.startswith(top + "/"): raise SystemExit("unexpected folder in the archive: " + i.filename)
            path, rel = inside(root, i.filename[len(top) + 1:] if top else i.filename); mode = i.external_attr >> 16
            if not rel or drop(rel): continue
            if i.is_dir(): os.makedirs(path, exist_ok=True); continue
            os.makedirs(os.path.dirname(path), exist_ok=True)
            if stat.S_ISLNK(mode): links.append((path, z.read(i).decode())); continue
            with z.open(i) as r, open(path, "xb") as o: shutil.copyfileobj(r, o, MB)
            os.chmod(path, (mode & 0o755 or 0o644) | 0o644); kept += 1; bytes_ += i.file_size
    for path, to in links: link_ok(root, path, to); os.symlink(to, path)
    while True:     # links to what was left out, and links to those
        dead = [p for p, _ in links if os.path.islink(p) and not os.path.exists(p)]
        if not dead: break
        for p in dead: os.unlink(p)
    os.unlink(f); print("  %d files, %d MB kept" % (kept, bytes_ // 1000000), flush=True)

nothing = lambda rel: False
# 64-bit IL2CPP only. libunityruntime.a is for builds with engine stripping, which this game has off.
MODULE = re.compile(r"/Symbols(/|$)|/armv9(/|$)|/armeabi-v7a(/|$)|^Variations/il2cpp/Release_ThinLTO(/|$)|^Variations/mono(/|$)|/libunityruntime\.a$|^il2cpp/unityaot/arm32(/|$)").search
L = "toolchains/llvm/prebuilt/linux-x86_64/"
TOOLS = re.compile(r"clang(\+\+|-cpp|-18|-tblgen)?$|.*-linux-android.*clang(\+\+)?$|lld$|ld(\.lld|64\.lld)?$|lld-link$|llvm-(ar|ranlib|nm|objcopy|strip|objdump|readobj|readelf|size|strings|symbolizer|addr2line|cxxfilt)$|.*\.cfg$").match
def ndk(rel):
    if re.match(r"(simpleperf|shader-tools|sources|prebuilt|python-packages)(/|$)", rel): return True
    if not rel.startswith(L): return False
    r = rel[len(L):]
    if re.match(r"(musl|python3)(/|$)", r): return True
    if r.startswith("bin/"): return not TOOLS(r[4:])
    if re.match(r"lib/(liblldb|libpython|python|LLVMPolly)", r): return True
    if re.match(r"lib/[^/]*-(linux|windows)-[^/]*/", r): return not re.match(r"lib/x86_64-unknown-linux-gnu/.*\.so", r)
    m = re.match(r"lib/clang/18/lib/(.+)", r)
    if m: return not re.match(r"linux/(libclang_rt\.builtins-aarch64-android\.a|aarch64/lib(unwind|atomic)\.a)$", m[1])
    return bool(re.match(r"sysroot/usr/(lib|include)/(arm-linux-androideabi|i686-linux-android|x86_64-linux-android|riscv64-linux-android)(/|$)", r))

G, U = "https://dl.google.com/android/repository/", "https://download.unity3d.com/download_unity/"
# sums: md5 and sha384 from modules.json of the Editor; sha256 in the name of the file; sha1 from repository2-3.xml of Google.
# platform-tools 37.0.1 is no longer in that list: the sum is the one this file had on 27 December 2026.
PARTS = {
 "module": lambda out, tmp: package(U + sys.argv[5] + "/MacEditorTargetInstaller/UnitySetup-Android-Support-for-Editor-" + sys.argv[4] + ".pkg", 2564437102, "66283706b40f3879258d1f537d5f51aa", out, MODULE),
 "OpenJDK": lambda out, tmp: archive(U + "open-jdk/open-jdk-linux-x64/jdk17.0.21.1-2_df6c80ebd8d6c3359781933f68cc9fb4fc7fee3accbe11de1107fe7a7a17e843.zip", 119382791, "sha256", "df6c80ebd8d6c3359781933f68cc9fb4fc7fee3accbe11de1107fe7a7a17e843", out, "", nothing, tmp),
 "NDK": lambda out, tmp: archive(G + "android-ndk-r27c-linux.zip", 663987688, "sha1", "090e8083a715fdb1a3e402d0763c388abb03fb4e", out, "android-ndk-r27c", ndk, tmp),
 "SDK/build-tools/36.0.0": lambda out, tmp: archive(G + "build-tools_r36_linux.zip", 63737259, "sha1", "b0b6376977657e8ad9b969bacf4093601da2c6fb", out, "android-16", nothing, tmp),
 "SDK/platforms/android-36": lambda out, tmp: archive(G + "platform-36_r02.zip", 65878410, "sha1", "2c1a80dd4d9f7d0e6dd336ec603d9b5c55a6f576", out, "android-36", nothing, tmp),
 "SDK/platform-tools": lambda out, tmp: archive(G + "platform-tools_r37.0.1-linux.zip", 9054187, "sha1", "477254aa5f903c15cf51001717bdf347fb6b53e0", out, "platform-tools", nothing, tmp),
 "SDK/cmdline-tools/21.0": lambda out, tmp: archive(G + "commandlinetools-linux-15641748_latest.zip", 174244366, "sha384", "00098f6ea7367350230c318cad65635cab0d2556fa287c30891fe833d754f2f7eb9acb180feb70a9d45436c70e12001d", out, "cmdline-tools", nothing, tmp),
 "SDK/cmake/3.22.1": lambda out, tmp: archive(G + "cmake-3.22.1-linux.zip", 22308647, "sha1", "fd0a48b4a758310df8c7aa51f59840ed48fe7ed8", out, "", nothing, tmp),
}
os.makedirs(sys.argv[2]); PARTS[sys.argv[1]](sys.argv[2], sys.argv[3])
E

# The module goes in last: until then no Editor sees a platform that is only half there.
for part in OpenJDK NDK SDK/build-tools/36.0.0 SDK/platforms/android-36 SDK/platform-tools SDK/cmdline-tools/21.0 SDK/cmake/3.22.1; do
  [ -e "$DEST/$part" ] && { echo "$part: is there"; continue; }
  echo "$part"; nice -n 10 python3 -I "$STAGE/take.py" "$part" "$STAGE/new/$part" "$STAGE" "$VER" "$REV"
  if [ -d "$DEST" ]; then mkdir -p "$(dirname "$DEST/$part")"; mv "$STAGE/new/$part" "$DEST/$part"; fi
done
if [ -d "$DEST" ]; then echo "module: is there"
else
  echo "module (2.6 GB as a stream)"; nice -n 10 python3 -I "$STAGE/take.py" module "$STAGE/module" "$STAGE" "$VER" "$REV"
  for part in OpenJDK NDK SDK; do mv "$STAGE/new/$part" "$STAGE/module/$part"; done
  mv "$STAGE/module" "$DEST"
fi
echo "free now: $(free) MB"
check
