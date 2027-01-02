#!/usr/bin/env python3
"""Compiles Unity package runtime assemblies from the Editor's bundled sources, for licence-free type-checking.
usage: packrefs.py <outdir> <AssemblyName> [...]   prints 'ok|FAIL name'
PACK_EDITOR=1 builds them as the Editor does: with UNITY_EDITOR and the UnityEditor modules."""
import json, os, re, subprocess, sys, tarfile, glob
ED = os.environ.get('UNITY_DATA', '/root/Unity/Hub/Editor/6000.7.1f1/Editor/Data')
if len(sys.argv) < 3 or sys.argv[1].startswith('-'): sys.exit(__doc__)
out = sys.argv[1]; want = sys.argv[2:]
pk = os.path.join(out, 'pkgs'); dll = os.path.join(out, 'dll')
os.makedirs(pk, exist_ok=True); os.makedirs(dll, exist_ok=True)
for t in glob.glob(ED + '/Resources/PackageManager/Editor/*.tgz'):
    n = os.path.basename(t)[:-4]
    if any(k in n for k in ('netcode.gameobjects', 'ai.navigation', 'newtonsoft', 'services.', 'transport', 'mono-cecil')) and not os.path.isdir(f'{pk}/{n}'):
        with tarfile.open(t) as f: f.extractall(f'{pk}/{n}', filter='data')
roots = [ED + '/Resources/PackageManager/BuiltInPackages', pk]
asm, guid, versions, pre = {}, {}, {'Unity': '6000.7.1'}, []
SKIP = re.compile(r'HighDefinition|Entities|Unity\.Transforms|VisualEffectGraph|Timeline|Universal\.2D')
for root in roots:
    for d, ds, fs in os.walk(root):
        ds[:] = [x for x in ds if not x.endswith('~') and x not in ('Tests', 'Samples')]
        if SKIP.search(d.replace(' ', '')) or 'high-definition' in d or 'com.unity.entities' in d or 'visualeffectgraph' in d or 'com.unity.timeline' in d: ds[:] = []; continue
        for f in fs:
            p = os.path.join(d, f)
            if f == 'package.json':
                try: j = json.load(open(p)); versions[j['name']] = j['version']
                except Exception: pass
            elif f.endswith('.asmdef'):
                try: j = json.load(open(p, encoding='utf-8-sig'))
                except Exception: continue
                asm[j['name']] = (p, j)
                if os.path.exists(p + '.meta'):
                    m = re.search(r'guid: (\w+)', open(p + '.meta').read()); m and guid.__setitem__('GUID:' + m[1], j['name'])
            elif f.endswith('.dll'): pre.append(p)
CSC = glob.glob(ED + '/DotNetSdk/sdk/*/Roslyn/bincore/csc.dll')[0]
base = glob.glob(ED + '/NetStandard/ref/2.1.0/*.dll') + glob.glob(ED + '/Managed/UnityEngine/UnityEngine*.dll') + glob.glob(ED + '/Managed/UnityEngine/Unity.Scripting.dll')
DEF = ['UNITY_STANDALONE', 'UNITY_STANDALONE_LINUX', 'UNITY_64', 'ENABLE_INPUT_SYSTEM', 'ENABLE_MONO', 'NET_STANDARD', 'NET_STANDARD_2_1', 'NET_STANDARD_2_0', 'CSHARP_7_3_OR_NEWER', 'UNITY_6000', 'ENABLE_UNITYWEBREQUEST', 'ENABLE_AUDIO', 'ENABLE_PHYSICS', 'ENABLE_VR_MODULE']
DEF += [f'UNITY_{y}_{m}_OR_NEWER' for y in range(2017, 2024) for m in range(1, 4)] + [f'UNITY_6000_{m}_OR_NEWER' for m in range(0, 8)]
EDITOR = bool(os.environ.get('PACK_EDITOR'))
if EDITOR:
    DEF += ['UNITY_EDITOR', 'UNITY_EDITOR_LINUX', 'UNITY_EDITOR_64']; base += glob.glob(ED + '/Managed/UnityEngine/UnityEditor*.dll') + glob.glob(ED + '/NetStandard/Extensions/2.0.0/*.dll') + glob.glob(ED + '/NetStandard/compat/*/shims/netfx/*.dll')
done = {}
def ver(s): return tuple(int(x) for x in re.findall(r'\d+', s.split('-')[0])[:3] + ['0'] * 3)[:3]
def ok(expr, v):
    v = ver(v); e = expr.strip()
    if not e: return True
    if e[0] in '[(':
        a, _, b = e[1:-1].partition(','); 
        if not _: return v == ver(a)
        return (not a.strip() or (v >= ver(a) if e[0] == '[' else v > ver(a))) and (not b.strip() or (v <= ver(b) if e[-1] == ']' else v < ver(b)))
    return v >= ver(e)
def build(n):
    n = guid.get(n, n)
    if n in done: return done[n]
    if SKIP.search(n): return None
    done[n] = None
    if n not in asm: return None
    p, j = asm[n]
    if j.get('includePlatforms') == ['Editor'] and not EDITOR: return None
    refs = [r for r in (build(x) for x in j.get('references', [])) if r]
    refs += [done[x] for x in ('UnityEngine.UI', 'UnityEditor.UI', 'Unity.InputSystem') if done.get(x)]
    allrefs = set(refs)
    for r in refs: allrefs |= trans.get(r, set())
    root = os.path.dirname(p); src = []
    for d, ds, fs in os.walk(root):
        if d != root and any(f.endswith('.asmdef') for f in fs): ds[:] = []; continue
        asmref = [f for f in fs if f.endswith('.asmref')]
        if d != root and asmref: ds[:] = []; continue
        ds[:] = [x for x in ds if not x.endswith('~')]
        src += [os.path.join(d, f) for f in fs if f.endswith('.cs')]
    defs = DEF + [v['define'] for v in j.get('versionDefines', []) if (v['name'] in versions and ok(v['expression'], versions[v['name']])) or v['name'].startswith('com.unity.modules')]
    names = {os.path.basename(x): x for x in pre}
    pr = [names[x] for x in j.get('precompiledReferences', []) if x in names] if j.get('overrideReferences') else [x for x in pre if '/Editor/' not in x.split('PackageManager/')[-1].split('/', 1)[-1] and re.search(r'Newtonsoft.Json.dll|Unsafe.dll|Burst.Unsafe', x) and 'AOT' not in x]
    o = f'{dll}/{n}.dll'; rsp = f'{dll}/{n}.rsp'
    gens = glob.glob(ED + '/Tools/**/Unity.*Generator*.dll', recursive=True) if n.startswith('Unity.InputSystem') else []
    open(rsp, 'w').write('\n'.join(['-nologo -nostdlib -unsafe -target:library -langversion:' + ('9.0' if n == 'UnityEngine.TestRunner' else 'preview') + ' -nowarn:1701,1702,0618,0649,0169,0414,0108,0067,0672,0612,0436', f'-out:"{o}"', '-define:' + ','.join(sorted(set(defs)))] + [f'-r:"{x}"' for x in base + sorted(allrefs) + pr] + [f'"{x}"' for x in src]))
    r = subprocess.run([ED + '/DotNetSdk/dotnet', CSC, '-noconfig', '@' + rsp], capture_output=True, text=True)
    if r.returncode:
        errs = [l for l in r.stdout.splitlines() if 'error' in l]; print('FAIL', n, len(errs)); print('   ' + '\n   '.join(e[-260:] for e in errs[:4])); return None
    print('ok', n); done[n] = o; trans[o] = allrefs; return o
trans = {}
for w in want: build(w)
