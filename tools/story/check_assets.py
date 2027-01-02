"""Everything the game asks for by name, held against what lies in the folders.

    python3 tools/story/check_assets.py            the gaps, and how many names were compared
    python3 tools/story/check_assets.py -v         every name too, with the first place that asks for it
    python3 tools/story/check_assets.py -u         arguments the script cannot follow

How it finds the names: it knows the handful of calls that load something (BASE). A method that hands one of its own
parameters to such a call is one itself, and so on until nothing new is found; so Thing(c, "pen", ...), Kit.Act(...) and
whatever the next chapter invents are followed without a list. Of an argument it takes every text it can become: both
sides of ?:, the arms of a switch, the lists a foreach walks through, constants. "door_{x}" becomes a pattern.
Data files are read for the names they hold. Exit code 1 when something is missing."""
import collections, fnmatch, glob, json, os, re, sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__)))); A = os.path.join(ROOT, 'game', 'Assets'); C = os.path.join(A, 'OneWatching')
SOUND, PROP, CLIP, ACT, POSE, WHO, PIC, FACE = 'sound', 'model', 'clip of a person', 'act of Danny', 'pose', 'person', 'picture', 'face'
TYPES = {'AudioClip': SOUND, 'GameObject': PROP, 'AnimationClip': CLIP, 'Texture2D': PIC, 'Texture': PIC, 'Font': 'font', 'Shader': 'shader', 'TextAsset': 'text', 'ThemeStyleSheet': 'style', 'PanelSettings': 'style'}
# method, argument -> what it loads.  Interface methods have no body that could be followed.
BASE = {('Sfx', 0): SOUND, ('Loop', 0): SOUND, ('SfxAt', 0): SOUND, ('SpawnProp', 0): PROP, ('PlayAnim', 0): ACT, ('Play', 0): CLIP, ('SetPose', 0): POSE, ('SpawnCharacter', 0): WHO, ('SpawnMannequin', 3): POSE, ('Expression', 0): FACE, ('Jingle', 0): 'instrument', ('Pic', 0): PIC}
# names that also mean something else; the file has to end like this for the call to count
ONLY = {('Loop', 0): None, ('Play', 0): None}
# Not a gap although no file has the name: pattern, where, reason.  Keep it short; a line nobody needs is reported.
KNOWN = [
    # one of two names, the other one is there
    ('model', 'Peeky_Rig', 'Bodies.cs', 'older name of the body; Peeky is asked for too and is there'),
    ('model', 'peeky_suit', 'Bodies.cs', 'older name of the body; Peeky is asked for too and is there'),
    ('model', 'set_bedroom', 'BedroomSet.cs', 'second choice after "bedroom", which is there'),
    ('model', 'mop', 'MopTool.cs', 'the mop is made in code when there is no model: a pole and 34 strings'),
    ('text', 'music_manifest', '', 'second name of the list "music", which is there'),
    ('style', 'ow_panel', '', 'an asset of Unity, made by UI/Service/PanelAsset.cs when the editor opens the project; without it one is made at run time'),
    ('picture', 'cookie_flashlight', 'Torch.cs', 'the light pattern is drawn in code when there is no picture'),
    # the first half of a name; the second half is added in a way this file does not follow
    ('model', 'mannequin', '', 'the beginning of a name: every model that starts so (All)'),
    ('model', 'door_leaf_', 'WorldDoor.cs', 'the beginning of a name, the kind of door follows'),
    ('sound', 'doll_note_', '', 'the beginning of a name, 01 to 12 follow'),
    ('picture', 'peeky_*', 'Dress.cs', 'the beginning of a name, _albedo and so on follow'),
    ('picture', '*_1996', 'Dress.cs', 'the older look of a texture, used where there is one'),
    ('clip of a person', 'Danny@*', '', 'a clip that would replace an act of his by the same name, used where there is one'),
    ('sound', 'open', 'WorldDoor.cs', 'the end of a name: door_<kind>_open'), ('sound', 'close', 'WorldDoor.cs', 'the end of a name: door_<kind>_close'),
    ('sound', 'peek', 'WorldDoor.cs', 'the end of a name'), ('sound', 'ease', 'WorldDoor.cs', 'the end of a name'),
    ('sound', 'tile', 'PartnerAvatar.cs', 'the end of a name: foot_<floor>'), ('sound', 'carpet', 'PartnerAvatar.cs', 'the end of a name: foot_<floor>'), ('sound', 'concrete', 'PartnerAvatar.cs', 'the end of a name: foot_<floor>'), ('sound', 'foam', 'PartnerAvatar.cs', 'the end of a name: foot_<floor>'),
    # not a file at all
    ('sound', 'box', 'Endings', 'an instrument (Kit.Notes), not a recording'), ('sound', 'bedroom', 'AudioDirector.Space.cs', 'the name of a room, compared with'),
    ('model', 'smooth_?', '', 'end of a texture name (Dress), the same method also gets models'), ('model', '[*]_m', '', 'end of a texture name (Dress)'),
    ('clip of a person', 'smooth_?', '', 'end of a texture name (Dress)'), ('clip of a person', '[*]_[mn]', '', 'end of a texture name (Dress)'),
    ('clip of a person', 'down', 'DannyMotion.cs', 'the name of a stage inside an act'), ('clip of a person', 'plinth', 'DannyMotion.cs', 'the name of a stage inside an act'),
    ('person', '*', 'Ch3.Tapes.cs:44', 'a row of poses, not of people'),
    ('pose', 'curtain', 'EnemyService.cs', 'a family of poses (PoseSentence.Inside)'), ('pose', 'row', 'EnemyService.cs', 'a family of poses (PoseSentence.Inside)'),
    ('pose', 'neutral', '', 'the version of a night (Mind.Neutral), chosen between by a switch that ends in a pose'),
    ('model', 'chain_tag', 'Endings.Door.cs', 'the id of the thing in the world; its kind is tag_hold'), ('model', 'pose_doors', 'Endings.Door.cs', 'the id of a place'),
    ('face', 'idle', 'Ch1.Ready.cs', 'no such face means the neutral one, and that is what is wanted there'),
    ('part', 'Crowd', '', 'the short name of a shader (Dress.Find)'), ('part', 'Actor', '', 'the short name of a shader (Dress.Find)'),
    ('part', 'Arms', '', 'FpArms.cs gives the model this name when it hangs it on the camera'),
    ('file', 'ui_scanlines.png', '', 'a tile of 8 by 8 points, 90 bytes are right'),
]

# ------------------------------------------------------------------ the sources
def clean(s):
    """Without comments; texts stay."""
    out, i, n = [], 0, len(s)
    while i < n:
        c = s[i]
        if s.startswith('//', i): j = s.find('\n', i); i = n if j < 0 else j; continue
        if s.startswith('/*', i): j = s.find('*/', i + 2); i = n if j < 0 else j + 2; out.append(' '); continue
        if c == "'" : m = re.compile(r"'(\\.[^']*|[^'\\])'").match(s, i); j = m.end() if m else i + 1; out.append(s[i:j]); i = j; continue
        if c == '"' or c in '$@' and re.compile(r'[$@]+"').match(s, i):
            j = text_end(s, i); out.append(s[i:j]); i = j; continue
        out.append(c); i += 1
    return ''.join(out)

def text_end(s, i):
    m = re.compile(r'[$@]*"').match(s, i); head = m.group(); i = m.end(); depth = 0
    while i < len(s):
        c = s[i]
        if depth == 0:
            if c == '\\' and '@' not in head: i += 2; continue
            if c == '"':
                if '@' in head and s.startswith('""', i): i += 2; continue
                return i + 1
            if c == '{' and '$' in head: i += 2 if s.startswith('{{', i) else 1; depth += 0 if s[i - 2:i] == '{{' else 1; continue
        else:
            if c == '"' or c in '$@' and re.compile(r'[$@]+"').match(s, i): i = text_end(s, i); continue
            depth += {'{': 1, '}': -1}.get(c, 0)
        i += 1
    return i

def close(s, i):
    """Index after the bracket that belongs to the one at i."""
    d = 0
    while i < len(s):
        c = s[i]
        if c == '"' or c in '$@' and re.compile(r'[$@]+"').match(s, i): i = text_end(s, i); continue
        if c == "'": m = re.compile(r"'(\\.[^']*|[^'\\])'").match(s, i); i = m.end() if m else i + 1; continue
        d += (c in '([{') - (c in ')]}'); i += 1
        if d == 0: return i
    return i

def split(s, sep=','):
    out, i, a = [], 0, 0
    while i < len(s):
        c = s[i]
        if c == '"' or c in '$@' and re.compile(r'[$@]+"').match(s, i): i = text_end(s, i); continue
        if c == "'": m = re.compile(r"'(\\.[^']*|[^'\\])'").match(s, i); i = m.end() if m else i + 1; continue
        if c in '([{': i = close(s, i); continue
        if c == '<': m = re.compile(r'<[\w\s,.\[\]?<>()]*>(?=[\s(\[>,])').match(s, i); i = m.end() if m else i + 1; continue
        if c == sep: out.append(s[a:i]); a = i + 1
        i += 1
    out.append(s[a:]); return [x.strip() for x in out] if ''.join(out).strip() else []

class Method:
    __slots__ = 'file cls name params body at open'.split()

DECL = re.compile(r'(?<![\w.])(?:[\w<>\[\],.?()]+(?:\s*,\s*[\w<>\[\],.?()]+)*[>\])?]?)\s+(?:[\w.]+\.)?(\w+)\s*(<\w+(?:,\s*\w+)*>)?\s*\(')
NOT = {'if', 'while', 'for', 'foreach', 'switch', 'return', 'new', 'await', 'using', 'lock', 'catch', 'is', 'and', 'or', 'not', 'in', 'throw', 'else', 'yield', 'when', 'nameof', 'typeof', 'case', 'out', 'ref'}

def load():
    files, methods = {}, []
    for p in sorted(glob.glob(C + '/**/*.cs', recursive=True)):
        if '/Tests/' in p or p.endswith('Synth.cs'): continue
        s = clean(open(p, encoding='utf-8-sig').read()); files[p] = s; name = os.path.basename(p).split('.')[0]
        for m in DECL.finditer(s):
            if m.group(1) in NOT or m.group(0).split()[0] in NOT or m.group(0).lstrip().startswith('.'): continue
            e = close(s, m.end() - 1); w = re.compile(r'\s*(?::\s*(?:base|this)\s*\()?(?:where [^{=]*)?').match(s, e).end(); rest = s[w:w + 2]
            if rest[:1] == '{': end = close(s, w)
            elif rest == '=>': end = w + len(split(s[w:w + 20000], ';')[0]) if ';' in s[w:] else len(s); end = until(s, w)
            else: continue
            x = Method(); x.file, x.cls, x.name, x.at = p, name, m.group(1), (w, end); x.params = [par(t) for t in split(s[m.end():e - 1])]; x.body = s[w:end]; x.open = bool(re.search(r'\b(public|internal)\b', s[max(s.rfind(';', 0, m.start()), s.rfind('{', 0, m.start()), s.rfind('}', 0, m.start())) + 1:m.start(1)])); methods.append(x)
    return files, methods

def until(s, i):
    while i < len(s):
        c = s[i]
        if c == '"' or c in '$@' and re.compile(r'[$@]+"').match(s, i): i = text_end(s, i); continue
        if c in '([{': i = close(s, i); continue
        if c in ';)}' : return i
        i += 1
    return i

def par(t):
    t = re.sub(r'^\[[^\]]*\]\s*', '', t); d = None
    if '=' in t: t, d = t.split('=', 1)
    w = t.split(); return (w[-1] if w else '', ' '.join(w[:-1]), (d or '').strip())

CALL = re.compile(r'(?<![\w])(\w+)\s*(?:<([\w.]+)>)?\s*\(')
def calls(s):
    for m in CALL.finditer(s):
        if m.group(1) in NOT: continue
        yield m, split(s[m.end():close(s, m.end() - 1) - 1])

def question(a):
    i = 0
    while i < len(a):
        if TEXT.match(a, i): i = text_end(a, i); continue
        if a[i] in '([{': i = close(a, i); continue
        if a[i] == '?':
            if a.startswith('??', i): i += 2; continue
            if a[i + 1:i + 2] not in '.[' or a[i + 1:i + 3] == '.' or re.match(r'\?\.\d', a[i:]): return i
        i += 1

def carried(a):
    """The names whose value the expression has: not those inside a call, which make something else of them."""
    a = strip(a); out, i = [], 0
    while i < len(a):
        if TEXT.match(a, i): i = text_end(a, i); continue
        m = re.compile(r'[A-Za-z_][\w.]*').match(a, i)
        if not m: i += 1; continue
        i = m.end(); k = re.compile(r'\s*(<[\w.]+>)?\s*\(').match(a, i)
        if k and m.group() not in NOT:
            e = close(a, k.end() - 1)
            if m.group().split('.')[-1] in PASS: out += carried(a[k.end():e - 1])
            i = e
        else: out.append(m.group())
    return out

# ------------------------------------------------------------------ what an argument can become
TEXT = re.compile(r'[$@]*"')
class World:
    def __init__(w):
        w.files, w.methods = load(); w.sinks = dict(BASE); w.names = collections.defaultdict(list); w.lost = []; w.fields = {}; w.seen = {}; w.own = collections.defaultdict(dict)
        for m in w.methods: w.names[m.name].append(m)
        for p, s in w.files.items():
            for m in re.finditer(r'(?:const string|static readonly [\w<>\[\](), .]+|static [\w<>\[\](), .]+|string)\s+(\w+)\s*=\s*(?!=|>)', s): w.fields.setdefault((os.path.basename(p).split('.')[0], m.group(1)), s[m.end():until(s, m.end())])
        w.owner = {p: sorted([m for m in w.methods if m.file == p], key=lambda m: m.at[0] - m.at[1]) for p in w.files}

    def spread(w):
        while True:
            new = 0
            for m in w.methods:
                names = {p[0]: i for i, p in enumerate(m.params) if 'string' in p[1]}
                if not names: continue
                this = 1 if m.params[0][1].startswith('this ') else 0
                for c, args in calls(m.body):
                    for i, a in enumerate(args):
                        k = w.kind(c, i, args, m.cls)
                        if not k: continue
                        for n in carried(a):
                            if n in names and names[n] - this >= 0:
                                key = (m.name, names[n] - this)
                                if key in STOP or key in BASE and m.open: continue
                                if m.cls not in w.own[key]: w.own[key][m.cls] = k; new += 1
                                if m.open and m.name not in NEAR and key not in w.sinks: w.sinks[key] = k; new += 1
            if not new: return

    def kind(w, c, i, args, cls):
        n, t = c.group(1), c.group(2)
        kit = n in ('Sfx', 'Loop') and re.fullmatch('[a-z]{1,2}', args[0]) and len(args) > 2 and '"' not in args[0] and re.search(r'^\$?"|^(want|name|ambient|s)$', args[1])   # Kit.Sfx(c, wanted, stand-in, ...)
        if n in ('Sfx', 'Loop'): return SOUND if (i in (1, 2) if kit else i == 0) else None
        if re.match(r'-?[\d.]+f?$|new\b|.*(Vector3|\bPos\(|\bBy\(|\bP\()', args[i]): return None
        if n in ('Get', 'Has', 'Need', 'All') and i == 0 and c.string[max(0, c.start() - 13):c.start()] == 'AssetCatalog.': return TYPES.get(t)
        a = args[i]; m = re.match(r'(\w+)\s*:(?!:)', a)
        if m:
            for x in w.names.get(n, []):
                for j, p in enumerate(x.params):
                    if p[0] == m.group(1) and (w.own[(n, j)].get(cls) or (n, j) in w.sinks): return w.own[(n, j)].get(cls) or w.sinks[(n, j)]
            return None
        return w.own.get((n, i), {}).get(cls) or (SOUND if (n, i) == ('Play', 0) and cls.startswith('Death') else None) or w.sinks.get((n, i))

    def texts(w, a, p, at, deep=0):
        """Every text the expression can be; None in the list: could not be followed."""
        a = strip(a); out = set()
        if deep > 5: return {None}
        q = question(a)
        if q is not None:                                                                                 # only what stands behind the ? counts
            b = split(a[q + 1:], ':'); return w.texts(b[0], p, at, deep + 1) | (w.texts(':'.join(b[1:]), p, at, deep + 1) if len(b) > 1 else set())
        # a call inside: only its own arguments when it chooses between names
        rest, i = [], 0
        while i < len(a):
            c = a[i]
            if TEXT.match(a, i): j = text_end(a, i); rest.append(('t', a[i:j])); i = j; continue
            m = re.compile(r'[A-Za-z_][\w.]*').match(a, i)
            if m:
                j = m.end(); k = re.compile(r'\s*(<[\w.]+>)?\s*\(').match(a, j)
                if k and m.group() not in NOT:
                    e = close(a, k.end() - 1); f = m.group().split('.')[-1]
                    if f in PASS:
                        for x in split(a[k.end():e - 1]): out |= w.texts(x, p, at, deep + 1)
                    elif f in ('ToLower', 'ToLowerInvariant', 'ToString', 'Trim'): out |= w.texts(m.group().rsplit('.', 1)[0], p, at, deep + 1)
                    elif f != 'Has': out |= w.returns(f, p, deep)
                    i = e; continue
                if k is None and m.group() not in WORDS: rest.append(('i', m.group()))
                i = j
                if i < len(a) and a[i] == '[': i = close(a, i)
                continue
            if c == '(' and (rest and rest[-1] == ('o', '+') or re.match(r'\s*\+', a[close(a, i):])): rest.append(('i', '')); i = close(a, i); continue
            if c in '+?:{': rest.append(('o', c))
            i += 1
        # neighbours joined by + become one pattern
        k = 0
        while k < len(rest):
            kind, v = rest[k]
            if kind == 'o': k += 1; continue
            group = [rest[k]]
            while k + 2 < len(rest) and rest[k + 1] == ('o', '+'): group.append(rest[k + 2]); k += 2
            k += 1
            if len(group) > 1: out.add(''.join(literal(x) if t == 't' else '*' for t, x in group))
            elif kind == 't': out.add(literal(v))
            else: out |= w.variable(v, p, at, deep)
        return out

    def returns(w, f, p, deep):
        k = (f, p)
        if k not in w.seen: w.seen[k] = set(); w.seen[k] = w.results(f, p, deep)
        return w.seen[k]
    def results(w, f, p, deep):
        out = set()
        for m in [m for m in w.names.get(f, []) if m.file == p] or w.names.get(f, []):
            if deep > 3: return {None}
            if m.body.startswith('=>'): out |= w.texts(m.body[2:], m.file, m.at[0], deep + 1)
            else:
                for r in re.finditer(r'\breturn\b([^;]*)', m.body): out |= w.texts(r.group(1), m.file, m.at[0], deep + 1)
        return out or {None}

    def variable(w, v, p, at, deep):
        k = (v, p, next((m.at for m in reversed(w.owner[p]) if m.at[0] <= at < m.at[1]), None))
        if k not in w.seen: w.seen[k] = set(); w.seen[k] = w.values(v, p, at, deep)
        return w.seen[k]
    def values(w, v, p, at, deep):
        s = w.files[p]; inside = [m for m in w.owner[p] if m.at[0] <= at < m.at[1]]; n = v
        for m in reversed(inside):
            if any(n == q[0] for q in m.params): return set() if any((m.name, i - (1 if m.params[0][1].startswith('this ') else 0)) in w.sinks for i, q in enumerate(m.params) if q[0] == n) else {None}
        out = set()
        for m in reversed(inside):
            b = m.body
            for d in re.finditer(r'(?<![\w.])%s\s*(\?\?)?=(?![=>])' % re.escape(n), b): out |= w.texts(b[d.end():until(b, d.end())].split(', out ')[0] if ',' not in b[d.end():until(b, d.end())] else split(b[d.end():until(b, d.end())])[0], p, at, deep + 1)
            for d in re.finditer(r'foreach\s*\(\s*(?:var|string|\([^)]*\))\s*(\([^)]*\)|\w+)?\s*in\s', b):
                if not re.search(r'\b%s\b' % re.escape(n), d.group()): continue
                e = b[d.end():close(b, d.start() + b[d.start():].index('(')) - 1]; out |= {x for x in w.listed(e, p, at, deep, place(d.group(), n))}
            for d in re.finditer(r'\bvar\s*\(([^)]*)\)\s*=', b):
                q = [x.strip() for x in d.group(1).split(',')]
                if n in q: out |= w.listed(b[d.end():until(b, d.end())], p, at, deep, q.index(n))
            if out: return out
        base = os.path.basename(p).split('.')[0]; q = v.split('.'); f = w.fields.get((base, n)) if len(q) == 1 else next((x for (y, z), x in w.fields.items() if z == q[-1] and y == q[-2]), None) or (w.fields.get((base, q[-1])) if q[-2][0].isupper() else None)
        return w.listed(f, p, at, deep, None) if f is not None else {None}

    def listed(w, e, p, at, deep, place):
        """Texts of a list; place: which member of each row."""
        e = strip(e); out = set(); n = re.fullmatch(r'[\w.]+', e.strip())
        if n: return w.variable(n.group(), p, at, deep + 1) if deep < 5 else {None}
        rows = [m for m in re.finditer(r'(?<!\w)\(', e)] if place is not None else []
        if rows:
            i = 0
            for m in rows:
                if m.start() < i: continue
                i = close(e, m.start()); q = split(e[m.start() + 1:i - 1])
                if len(q) > place: out |= w.texts(q[place], p, at, deep + 1)
            if out: return out
        i = 0
        while i < len(e):                                                                                 # a plain list; rows with several members say nothing without the place
            if TEXT.match(e, i): j = text_end(e, i); out.add(literal(e[i:j])); i = j; continue
            if e[i] == '(' and (q := close(e, i)) and len(split(e[i + 1:q - 1])) > 1: return {None}
            i += 1
        return out or {None}

def place(head, n):
    q = re.search(r'\(([^()]*)\)\s*in\s$', head); q = [x.split()[-1] for x in q.group(1).split(',')] if q else []; return q.index(n) if n in q else None

def literal(t):
    m = re.match(r'[$@]*"', t); v = t[m.end():-1]
    if '$' not in m.group(): return v
    out, i = [], 0
    while i < len(v):
        if v[i] == '{': i = close(v, i); out.append('*'); continue
        out.append(v[i]); i += 1
    return ''.join(out)

def strip(a):
    """Texts that are only compared with, not used."""
    t = r'\$?"[^"]*"'; a = re.sub(r'(==|!=)\s*%s' % t, ' ', a); a = re.sub(r'%s\s*(==|!=)' % t, ' ', a); a = re.sub(r'\b(is|and|or)\s+(not\s+)?%s(\s+or\s+(not\s+)?%s)*' % (t, t), ' ', a)
    a = re.sub(r'(%s)(\s+or\s+%s)*\s*=>' % (t, t), ' : ', a); return re.sub(r'\bcase\s+%s' % t, ' ', a)

PASS = {'Sound', 'Any', 'Array', 'Concat', 'Pick', 'Or', 'First', 'Prefer'}                  # calls that give back one of their arguments
WORDS = {'null', 'true', 'false', 'is', 'not', 'and', 'or', 'new', 'default', 'this', 'when', 'out', 'var', 'string', 'switch', 'as', 'float', 'int'}
STOP = {(n, i) for n in 'Get Has Need All TryGet WarnOnce Warn'.split() for i in range(3)} | {('KillCam', 0)}                  # these load only when AssetCatalog is asked
NEAR = set('Face Make Put On Set Add Text Quad Box Shared Line Of At One Gesture Snap Strike Sheet Panel Run Prop Out Made Asset Model Figure Start Take Mark Thing Play'.split())   # too common a word: followed only inside its own class


# ------------------------------------------------------------------ what there is
def lit_after(text, start, end):
    i = text.index(start); return text[i:text.index(end, i)]

def nodes(p, kind=b'Model'):
    """Names of the objects, or of the materials, in an FBX file."""
    b = open(p, 'rb').read(); out = set(); tag = b'\x00\x01' + kind; i = b.find(tag)
    while i >= 0:
        for j in range(i - 1, max(0, i - 120), -1):
            if b[j - 4:j] == (i - j + len(tag)).to_bytes(4, 'little'): out.add(b[j:i].decode('utf-8', 'replace')); break             # its length stands before a text
        i = b.find(tag, i + 7)
    return out

class Folder:
    def __init__(f, w):
        ext = lambda *e: {os.path.splitext(os.path.basename(p))[0].lower(): p for p in glob.glob(A + '/Art/**/*', recursive=True) if p.lower().endswith(e)}
        f.sounds = {os.path.splitext(os.path.basename(p))[0].lower(): p for p in glob.glob(A + '/Audio/**/*', recursive=True) if p.endswith(('.ogg', '.wav', '.mp3'))}
        f.models = ext('.fbx', '.prefab'); f.pics = ext('.png', '.jpg', '.jpeg', '.tga', '.exr', '.psd'); f.fonts = ext('.ttf', '.otf'); f.shaders = ext('.shader', '.shadergraph'); f.texts = ext('.json', '.txt') | {os.path.splitext(os.path.basename(p))[0].lower(): p for p in glob.glob(A + '/Audio/**/*.json', recursive=True)}; f.styles = ext('.tss', '.asset')
        f.catalog = json.load(open(A + '/Art/Props/catalog.json'))['types']; f.materials = json.load(open(A + '/Art/Props/materials.json'))
        f.clips = {}                                                                                      # clip -> (body it was made on or None, loop)
        for p in glob.glob(A + '/Art/Chars/Humans/Anims/*.json'):
            for k, v in json.load(open(p))['clips'].items(): f.clips[k.lower()] = (v.get('body'), v.get('loop'))
        table = open(C + '/Audio/SoundTable.cs', encoding='utf-8').read(); f.alias = dict(re.findall(r'\["(\w+)"\]\s*=\s*"(\w+)"', table)); f.synth = set()
        body = clean(open(C + '/Characters/Logic/BodyPose.cs', encoding='utf-8').read()); f.poses = set(re.findall(r'\["(\w+)"\]\s*=\s*"\w+"', body)) | set(re.findall(r'(?<!\w)(?:Add|P|Pose|Def|lib)\W+"(\w+)"', body)) | set(re.findall(r'\["(\w+)"\]\s*=', body))
        peeky = json.load(open(A + '/Art/Chars/Monsters/Peeky/Peeky.json')); who = w.files[next(p for p in w.files if p.endswith('PeekyActor.cs'))]
        f.poses |= set(peeky['clips']) | set(re.findall(r'"([a-z]\w+)"', ' '.join(m.body for m in w.methods if m.file.endswith('PeekyActor.cs') and m.name in ('Known', 'Sew', 'Peeps', 'SetPose', 'Posture', 'Hands'))))
        rig = clean(open(C + '/Characters/Rig/PeekyRig.cs', encoding='utf-8').read()); f.poses |= set(re.findall(r'case "(\w+)"', rig))
        acts = clean(open(C + '/Player/Logic/DannyMotion.cs', encoding='utf-8').read()); acts = acts[acts.index('Dictionary<string, DannyAct> Build()'):]; f.acts = set(re.findall(r'(?:\w+\(\s*|d\[|Name = )"(\w+)"', acts))
        person = w.files[next(p for p in w.files if p.endswith('PersonActor.cs'))]; f.known = {}; k = lit_after(person, 'Known(string n) => n switch', '};')
        for row in re.finditer(r'((?:"\w+"(?:\s+or\s+)?)+)\s*=>\s*\((null|"\w+"),\s*"(\w+)"\)', k):
            for n in re.findall(r'"(\w+)"', row.group(1)): f.known[n] = (row.group(2).strip('"'), row.group(3))
        f.play = set(re.findall(r'"(\w+)"', ' '.join(re.findall(r'case ("\w+")', person)))); f.faces = set(re.findall(r'"(\w+)"', ' '.join(re.findall(r'face (?:is|==) (?:not )?("\w+"(?: or "\w+")*)', person)))) | {'neutral'}
        bodies = w.files[next(p for p in w.files if p.endswith('/Bodies.cs'))]; cast = lit_after(bodies, 'string[] Cast(string kind)', 'default:'); f.cast = {}
        for row in re.finditer(r'((?:case "\w+":\s*)+)return new\[\] \{([^}]*)\}', cast):
            for n in re.findall(r'case "(\w+)"', row.group(1)): f.cast[n] = re.findall(r'"(\w+)"', row.group(2))
        f.parts = set(); f.of = {}
        for p in f.models.values(): n = nodes(p); f.of[os.path.splitext(os.path.basename(p))[0].lower()] = {x.lower() for x in n}; f.parts |= {x.lower() for x in n}

    def any(f, names, n): return bool(fnmatch.filter(names, n.lower())) if '*' in n else n.lower() in names
    def sound(f, n):
        n = n.lower()
        if f.any(f.sounds, n) or any(re.fullmatch(re.escape(n).replace(r'\*', '.*') + r'_\d+', x) for x in f.sounds): return None
        if n in f.alias: return 'only a neighbour: ' + f.alias[n]
        if re.match(r'door_\w*metal$|keypad_key_|peeky_breath_|footstep_', n): return None                                      # families with a rule in SoundTable.Alias
        return 'no recording'
    def check(f, kind, n):
        """None, or what is wrong."""
        if kind == SOUND: return f.sound(n)
        if kind == 'instrument': return None if all(f.any(f.sounds, f'jingle_{n}_{i}') for i in (1, 2, 3, 4)) else 'four notes are needed'
        if kind == PROP: return None if f.any(f.models, n) else 'no model'
        if kind == PIC: return None if f.any(f.pics, n) else 'no picture'
        if kind == 'font': return None if f.any(f.fonts, n) else 'no font'
        if kind == 'shader': return None if f.any(f.shaders, n) else 'no shader'
        if kind == 'text': return None if f.any(f.texts, n) else 'no text'
        if kind == 'style': return None if f.any(f.styles, n) else 'no style'
        if kind == FACE: return None if n in f.faces else 'no such face'
        if kind == POSE: return None if f.any(f.poses, n) or n in ('copy', 'idle') or n in f.known else 'no such pose'
        if kind == WHO:
            c = f.cast.get(n.lower(), [n]); return None if f.any(f.models, c[0]) else f'no model {c[0]}'
        if kind == ACT:
            if n.lower() in ('idle', 'walk'): return None
            for x in ('danny@' + n, 'danny_' + n, n):
                if f.any(f.clips, x): b = [f.clips[y][0] for y in f.clips if fnmatch.fnmatch(y, x.lower())]; return None if any(y in (None, 'Danny') for y in b) else f'clip made on {b[0]}, not on Danny'
            return None if f.any(f.acts, n) else 'neither an act nor a clip'
        if kind == CLIP:
            clip, pose = f.known.get(n, (n, n))
            if f.any(f.clips, clip) or n in f.play or f.any(f.poses, pose): return None
            return 'neither a clip nor a pose'
        return None

# ------------------------------------------------------------------ the question
def ask(w):
    """(kind, name) -> places; and what could not be followed."""
    want, lost = collections.defaultdict(list), []
    for p, s in w.files.items():
        cls = os.path.basename(p).split('.')[0]
        for c, args in calls(s):
            before = s[max(0, c.start() - 60):c.start()]
            if re.search(r'(?:void|string|bool|GameObject|int|Awaitable|AudioClip|ICharacter|IMannequin|\w>|static \w+)\s+(?:\w+\.)?$', before) and not re.search(r'(return|await|=>|else|in)\s+$', before): continue   # the method itself
            for i, a in enumerate(args):
                k = w.kind(c, i, args, cls)
                if not k: continue
                m = re.match(r'\w+\s*:(?!:)', a); a = a[m.end():] if m else a
                if k == CLIP and c.group(1) == 'Act' and re.fullmatch(r'[a-z]|_c', args[0]): k = ACT
                at = f'{os.path.relpath(p, C)}:{s.count(chr(10), 0, c.start()) + 1}'
                for t in w.texts(a, p, c.start()):
                    if t is None: lost.append((k, c.group(1), a[:70], at))
                    elif re.search('[A-Za-z0-9]', t) and not re.search(r'[\s:]', t): want[(k, t)].append(at)
    return want, lost

def table(w, want):
    """Names that stand in rows of data and reach a player of sounds through a member: InSound = "...", the words of the house, what the caretaker makes sound."""
    for p, s in w.files.items():
        for m in re.finditer(r'\b(\w*Sound|LoopName|sfx)\s*(?:=>?)\s*"(\w+)"', s): want[(SOUND, m.group(2))].append(f'{os.path.relpath(p, C)}:{s.count(chr(10), 0, m.start()) + 1}')
    for f, member in (('Characters/Logic/Care.cs', 'Opens'), ('Characters/Logic/Care.cs', 'Sound'), ('Audio/AudioLogic.cs', 'Words'), ('UI/Service/UIService.cs', 'sounds')):
        s = w.files[os.path.join(C, f)]; i = re.search(r'\b%s\b\s*(\(string family\) => family switch|=)' % member, s)
        if not i: print(f'{f}: {member} is gone, see table()'); continue
        t = s[i.end():until(s, i.end())]
        for n in re.findall(r'(?:=>|=)\s*"(\w+)"', t) or re.findall(r'"(\w+)"', t): want[(SOUND, n)].append(f + ': ' + member)

def parts(w, f):
    """Part(thing, "door_l"), Find(root, "blade_a"): is there an object of that name in any model, or one the code makes?"""
    made = {m.group(1).lower() for s in w.files.values() for m in re.finditer(r'new GameObject\(\$?"([^"]+)"|\.name = "([^"]+)"', s) if m.group(1)}; out = []
    for p, s in w.files.items():
        if '/Minigames/' in p or '/Rig/' in p or '/UI/' in p: continue
        for c, args in calls(s):
            if c.group(1) not in ('Part', 'Find', 'FindPart', 'Piece', 'Turn', 'Bone', 'Child'): continue
            for a in args[:2]:
                if re.fullmatch(r'"[\w .]+"', a) and a[1:-1].lower() not in f.parts | made: out.append(('part', a[1:-1], 'no model has it', [f'{os.path.relpath(p, C)}:{s.count(chr(10), 0, c.start()) + 1}']))
    return out

def data(f):
    """What the files beside the pictures and models ask for."""
    bad = []; say = lambda k, n, why, at: bad.append((k, n, why, [at])); n = 0
    known = set(f.materials['materials']); env = json.load(open(A + '/Art/Env/manifest.json')); known |= set(env['materials'])
    for l in (A + '/StreamingAssets/layout.json', ROOT + '/tools/world/layout_next.json'):
        types = collections.Counter(p['type'] for p in json.load(open(l))['props']); n += len(types)
        for t in types:
            if t.lower() not in f.models: say(PROP, t, f'{types[t]} times', os.path.basename(l))
    for t, v in f.catalog.items():
        n += 1
        if t.lower() not in f.models: say(PROP, t, 'in the catalog, no file', 'catalog.json'); continue
        for x in v['parts']:
            if x.lower() not in f.of[t.lower()]: say('part', f'{t}/{x}', 'in the catalog, not in the model', 'catalog.json')
        for x in nodes(f.models[t.lower()], b'Material'):
            if re.sub(r'\.\d{3}$', '', x) not in known: say('material', x, 'no description', t)
    light = {f'{t}_{k}': v for t, c in f.catalog.items() for k, v in c.get('light', {}).items()}   # the lighter versions: the same parts, no material nobody knows
    for t, v in light.items():
        n += 1
        if t not in f.catalog and t.lower() not in f.models: say(PROP, t, 'a lighter version in the catalog, no file', 'catalog.json'); continue
        for x in nodes(f.models[t.lower()], b'Material'):
            if re.sub(r'\.\d{3}$', '', x) not in known: say('material', x, 'no description', t)
    for p in glob.glob(A + '/Art/Props/Models/*.fbx'):
        t = os.path.splitext(os.path.basename(p))[0]
        if t not in f.catalog and t not in light: say(PROP, t, 'a file the catalog does not know', 'Props/Models')
    for m, v in f.materials['materials'].items():
        for k in ('baseMap', 'normalMap', 'metallicSmoothnessMap', 'emissionMap'):
            if v.get(k): n += 1; os.path.splitext(os.path.basename(v[k]))[0].lower() in f.pics or say(PIC, v[k], 'no picture', 'materials.json: ' + m)
    for m, v in env['materials'].items():
        for k in v.get('files', {}).values(): n += 1; os.path.splitext(os.path.basename(k))[0].lower() in f.pics or say(PIC, k, 'no picture', 'manifest.json: ' + m)
    for z, v in env['zones'].items():
        for k in ('main', 'emer'):
            if v.get(k): n += 1; v[k].lower() in f.pics or say(PIC, v[k], 'no light map', 'manifest.json: ' + z)
        if v.get('mesh', z).lower() not in f.models: say(PROP, v['mesh'], 'no room', 'manifest.json')
    for p in glob.glob(A + '/Art/Chars/**/*.json', recursive=True):
        j = json.load(open(p))
        if not isinstance(j.get('materials'), dict): continue
        for m, v in j['materials'].items():
            for k, x in (v.items() if isinstance(v, dict) else []):
                if isinstance(x, str) and re.search(r'\.(png|jpg)$', x): n += 1; os.path.exists(os.path.join(os.path.dirname(p), x)) or os.path.splitext(os.path.basename(x))[0].lower() in f.pics or say(PIC, x, 'no picture', os.path.basename(p))
        for m in j.get('meshes', {}) if isinstance(j.get('meshes'), dict) else ():
            n += 1; m.lower() in f.parts or say('part', m, 'no object of that name', os.path.basename(p))
    for p in glob.glob(A + '/Art/Chars/Humans/Anims/*.json'):
        j = json.load(open(p)); inside = open(os.path.splitext(p)[0] + '.fbx', 'rb').read()
        for c in j['clips']: n += 1; re.search(rb'(?<![\w])' + c.encode() + rb'\x00\x01AnimStack', inside) or say(CLIP, c, 'in the list, not in the file', os.path.basename(p))
    for p in glob.glob(A + '/Art/UI/*.?ss'):
        for u in re.findall(r'url\("([^"]+)"\)', open(p).read()): n += 1; '://' in u or os.path.exists(os.path.join(os.path.dirname(p), u.split('?')[0])) or say(PIC, u, 'no file', os.path.basename(p))
    for p in glob.glob(A + '/Audio/**/*.ogg', recursive=True) + list(f.models.values()) + list(f.pics.values()):
        if os.path.getsize(p) < 200: say('file', os.path.basename(p), f'{os.path.getsize(p)} bytes', os.path.relpath(p, A))
    names = collections.Counter(os.path.basename(p).lower() for p in glob.glob(A + '/Art/**/*.fbx', recursive=True))
    for x, k in names.items():
        if k > 1 and x not in ('generator.fbx',): say(PROP, x, f'{k} files of one name', 'Art')                 # rooms have an id space of their own: generator is both
    return n, bad

def bodies(w, f, want):
    """Clips made on one body: who plays them, and the ones nobody plays."""
    out = []; asked = {n.lower() for (k, n) in want if k in (CLIP, ACT, POSE)}; asked |= {x[6:] for x in f.clips if x.startswith('danny_') and x[6:] in asked}
    for c, (body, _) in f.clips.items():
        if body and c not in asked and c.replace('danny_', '') not in asked: out.append(('clip', c, f'made on {body}, nobody plays it', ['-']))
    return out

def main():
    w = World(); w.spread(); f = Folder(w); want, lost = ask(w); table(w, want); gaps, used, unused = [], set(), bodies(w, f, want)
    if '-u' in sys.argv:
        for x in sorted(set(lost)): print('%-18s %-14s %-70s %s' % x)
    for (k, n), at in sorted(want.items()):
        bad = f.check(k, n)
        if '-v' in sys.argv: print(f'{k:18s} {n:36s} {at[0]}{"" if not bad else "   <-- " + bad}')
        if bad: gaps.append((k, n, bad, at))
    n, more = data(f); gaps += parts(w, f) + more; real, cleared = [], []
    for g in gaps:
        why = next((i for i, (k, pat, at, _) in enumerate(KNOWN) if k == g[0] and fnmatch.fnmatchcase(g[1], pat) and (not at or all(at in x for x in g[3]))), None)
        if why is None: real.append(g)
        else: used.add(why); cleared.append((g, KNOWN[why][3]))
    if '-v' in sys.argv:
        for g, why in cleared: print(f'cleared {g[0]:16s} {g[1]:30s} {why}')
    for i, k in enumerate(KNOWN):
        if i not in used: print('KNOWN has a line nobody needs any more:', *k[:3])
    for k, x, bad, at in unused: print(f'not used {x:22s} {bad}')
    for k, x, bad, at in real: print(f'MISSING {k:18s} {x:34s} {bad:34s} {", ".join(at[:3])}')
    count = collections.Counter(k for k, _ in want); print('Asked for by the code: ' + ', '.join(f'{v} {k}' for k, v in count.most_common()) + f'. Asked for by data files: {n}.')
    print(f'{len(cleared)} cleared with a reason, {len(real)} real gaps; {len(set(lost))} arguments carry a name from elsewhere (-u)'); return bool(real)

if __name__ == '__main__': sys.exit(main())
