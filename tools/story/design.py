"""Reads the design out of the design files, so that the numbers below belong to what is written there and not to a copy.
endings.json (grammar of 09-endings.md 2.4), 02-beat-sheet.md, 09-endings.md, 10-player-mind.md, 11-cast.md, lines and lines-next, layout.json."""
import glob, json, os, re

HABITS = ('LOOK', 'HIDE', 'SHOW', 'TALK', 'CARE', 'PROBE', 'OBEY')            # the fixed order for equal leans (10, 1.1)

# ---------------------------------------------------------------- conditions: the same rules as EndingRules.cs in 09, 2.4
class Bad(ValueError): pass
class Condition:
    TOKEN = re.compile(r"\s*(?:([^\W\d]\w*)|(\d[\d.]*)|('[^']*')|([<>=!]=?)|([()]))")
    def __init__(self, src):
        self.src, self.t, p, src = src, [], 0, src.rstrip()
        while p < len(src):
            m = self.TOKEN.match(src, p)
            if not m: self.fail(f"'{src[p:].strip()[:1]}'" if "'" not in src[p:p + 2] else 'open quote')
            self.t.append(m.group(m.lastindex)); p = m.end()
        self.names = {w for w in self.t if re.match(r'[^\W\d]', w) and w not in ('and', 'or', 'not', 'true', 'false')}
    def fail(self, what): raise Bad(f'condition "{self.src}": {what}')
    def eval(self, names):
        self.v, self.i = names, 0; r = self._or()
        if self.i < len(self.t): self.fail(f"'{self.t[self.i]}'")
        return r
    def _take(self, w):
        if self.i < len(self.t) and self.t[self.i] == w: self.i += 1; return True
        return False
    def _or(self):
        a = self._and()
        while self._take('or'): a = self._and() or a                          # both sides are always read
        return a
    def _and(self):
        a = self._not()
        while self._take('and'): a = self._not() and a
        return a
    def _not(self):
        if self._take('not'): return not self._not()
        if self._take('('):
            r = self._or()
            return r if self._take(')') else self.fail('missing )')
        a = self._value(); op = self.t[self.i] if self.i < len(self.t) and self.t[self.i][0] in '<>=!' else None
        if op is None: return a if isinstance(a, bool) else self.fail('yes or no expected')
        self.i += 1; b = self._value()
        if type(a) is not type(b): self.fail('different kinds compared')
        if op in ('==', '!='): return (a == b) == (op == '==')
        if not isinstance(a, float): self.fail('only numbers have an order')
        return {'<=': a <= b, '>=': a >= b, '<': a < b, '>': a > b}[op] if op in ('<=', '>=', '<', '>') else self.fail(f"'{op}'")
    def _value(self):
        if self.i >= len(self.t): self.fail('something is missing')
        w = self.t[self.i]; self.i += 1
        if w in ('true', 'false'): return w == 'true'
        if w[0] == "'": return w[1:-1]
        if w[0].isdigit(): return float(w)
        if not (w[0].isalpha() or w[0] == '_'): self.fail(f"'{w}'")
        if w not in self.v: self.fail(f'unknown name {w}')
        v = self.v[w]; return float(v) if isinstance(v, int) and not isinstance(v, bool) else v

# ---------------------------------------------------------------- the files
def table(text, start, stop='\n#'):
    """rows of the first markdown table after `start`"""
    at = text.find(start)
    if at < 0: return []
    end = text.find(stop, at + len(start)); body = text[at:end if end > 0 else None]; rows = []
    for line in body.split('\n')[1:]:
        if line.startswith('|'): rows.append([c.strip() for c in line.strip()[1:-1].split('|')])
        elif rows: break
    return [r for r in rows[1:] if not set(''.join(r)) <= set('-: ')]
short = lambda beat: beat.split('_')[0]

class Design:
    def __init__(self, root):
        self.root = root; at = lambda *p: os.path.join(root, *p); read = lambda *p: open(at(*p), encoding='utf-8').read(); streaming = at('game', 'Assets', 'StreamingAssets')
        self.sheet, self.e09, self.m10, self.c11 = (read('docs', 'tasarim', n) for n in ('02-beat-sheet.md', '09-endings.md', '10-player-mind.md', '11-cast.md'))
        self.rules = json.load(open(os.path.join(streaming, 'endings.json'), encoding='utf-8')); self.layout = json.load(open(os.path.join(streaming, 'layout.json'), encoding='utf-8'))
        load = lambda pattern: {os.path.basename(f): json.load(open(f, encoding='utf-8')) for f in sorted(glob.glob(pattern))}
        self.line_files, self.next_files = load(os.path.join(streaming, 'lines', '*.json')), load(at('docs', 'tasarim', 'lines-next', '*.json'))
        listed = lambda n: [l.split('#')[0].strip() for l in read('docs', 'tasarim', 'lines-next', n).split('\n') if l.split('#')[0].strip()]
        self.moved, self.retired = [[c.strip() for c in l.split('|')] for l in listed('moved.txt')], listed('retired.txt')
        cast = at('tools', 'tts', 'cast.json'); self.voices = set(json.load(open(cast, encoding='utf-8'))['voices']) if os.path.exists(cast) else set()
        self._beats(); self._counts(); self._mind()

    def _beats(self):
        self.beats, self.minutes, self.hunted, self.enemy, self.saves = [], {}, {}, {}, set()
        for m in re.finditer(r'^### ((?:c\d|end|ep)\.\S+)(.*?)(?=^### |^## )', self.sheet, re.M | re.S):
            full, body = m.groups(); b = short(full); self.beats.append(full); g = re.search(r'\*\*Min:\*\* ([\d.]+)', body); self.minutes[b] = float(g.group(1)); h = re.search(r'\*\*Hunted:\*\* ([\d.]+)', body); self.hunted[b] = float(h.group(1)) if h else 0.; e = re.search(r'\*\*Enemy:\*\* ?(.*)', body); self.enemy[b] = e.group(1).split(' **Light')[0] if e else ''
            if re.search(r'\*\*CP:\*\* yes', body): self.saves.add(b)
        self.known = {short(b): b for b in self.beats}
        self.spots = {m.group(1): m.group(2) for m in re.finditer(r'^\| (N\d\d) \| (c\d\.\d\d) \|', self.sheet, re.M)}
        self.optional = set(re.findall(r'\*\*(c\d\.\d\d\w*)\*\*', self.sheet))
        self.scenes = set(re.findall(r'`(c\d\.\d\db?_\w+)`', self.e09)) - set(self.beats) - self.optional  # scenes that 09, section 4 adds
        self.new_beats = {short(b): b for b in self.scenes}

    def _counts(self):
        """opportunities per counter: from the tables of 09, 2.1, and from "counts" in endings.json when it is there"""
        self.tables = {}
        for name in ('night_answers', 'night_refusals', 'night_returns'):
            self.tables[name] = ['pose' if 'pose' in r[0] else re.match(r'c\d\.\d\d', r[0]).group(0) for r in table(self.e09, f'**`{name}`')]
        roof = min(short(e['window']) for e in self.rules['texts']); self.tables['clips_night'] = [b for b in self.spots.values() if b < roof]   # a clip after the text can no longer say anything
        self.counts = {k: [short(b) for b in v] for k, v in self.rules['counts'].items()} if 'counts' in self.rules else self.tables
        self.texts = sorted(self.rules['texts'], key=lambda e: e['order']); self.endings = sorted(self.rules['endings'], key=lambda e: e['order'])
        for e in self.texts + self.endings: e['_when'] = Condition(e['when']); e['_offer'] = Condition(e.get('offer', 'true'))
        self.plinth = int(re.search(r'plinth_seconds >= (\d+)', self.rules['endings'][0]['when']).group(1)); self.windows = []
        for e in self.endings:
            if e['window'] not in self.windows: self.windows.append(e['window'])
    def fresh(self): return {k: v['default'] for k, v in self.rules['variables'].items()}
    def text(self, v): return next((e['id'] for e in self.texts if e['_when'].eval(v)), None)
    def offers(self, ending, v): return next(e for e in self.endings if e['id'] == ending)['_offer'].eval(v)
    def ending(self, window, v): return next((e['id'] for e in self.endings if short(e['window']) == window and e['_when'].eval(v)), None)

    def _mind(self):
        t = self.m10; num = lambda pattern, default: float(m.group(1)) if (m := re.search(pattern, t)) else default
        self.k = num(r'against \+ ([\d.]+)\)', 3); self.on = num(r'ON from (\.\d+)', .4); self.off = num(r'OFF again below (\.\d+)', .25); self.fade = num(r'for and against × (\.\d+)', 1)
        self.fade_from = int(num(r'into Chapter (\d) on: for and against', 1)); self.rest = num(r'needs (\d+) minutes since', 10); self.running = int(num(r'at most (\d+) slots running', 99)); self.quota = int(num(r'at most (\d+) of the 14', 99))
        self.near = num(r'as strong \(within (\.\d+)\)', .15); self.chances = {}                                     # beat -> [habit, ...]
        m = re.search(r'Slots ([\d, and]+) are never neutral[^|]*?from (\.\d+)[^|]*?at least (\w+) entries', t); self.eager, self.eager_from, self.eager_least = (set(map(int, re.findall(r'\d+', m.group(1)))), float(m.group(2)), {'two': 2, 'three': 3, 'four': 4}[m.group(3)]) if m else (set(), 1., 99)
        for row in table(t, '### 1.3'):
            h = re.sub(r'\W', '', row[0])
            for cell in row[1:]:
                for b, n in re.findall(r'(c\d\.\d\d)(?: ×(\d))?', cell): self.chances.setdefault(b, []).extend([h] * int(n or 1))
        self.slots = []                                                                                               # [(number, beat, big, {(habit, sign): (kind, text)})]
        for r in table(t, '## 3. The fourteen slots', '\n## 4'):
            if not re.match(r'\d+\*?$', r[0]): continue
            versions = {}
            for kind, cell in (('gift', r[3]), ('turn', r[4] if len(r) > 4 else '')):
                for h, s, text in re.findall(r'(LOOK|HIDE|SHOW|TALK|CARE|PROBE|OBEY)([+−]) (.*?)(?=(?:LOOK|HIDE|SHOW|TALK|CARE|PROBE|OBEY)[+−]|$)', cell): versions[(h, 1 if s == '+' else -1)] = (kind, text.strip())
            self.slots.append((int(r[0].strip('*')), re.match(r'c\d\.\d\d', r[1]).group(0), '*' in r[0], versions))
