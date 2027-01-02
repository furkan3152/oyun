#!/usr/bin/env python3
"""Plays the night on paper, thousands of times, and checks the design of the endings and of the adaptive scares.

  python3 tools/story/simulate.py                 everything (about a minute and a half of computing); exit code 1 when a check fails
  python3 tools/story/simulate.py --check         only the files: ids, JSON, grammar, beats, anchors, windows, every possible state
  python3 tools/story/simulate.py --runs 60000    more nights          --seed 7   other nights
  python3 tools/story/simulate.py --without late  switch a rule off to see what it is worth (names: RULES below)
  python3 tools/story/simulate.py --root DIR      other design files, for a before/after comparison

What is proven and what is assumed: the parts "files" and "states" are proofs, they go through everything there is. The rest depends on
people.py, which is guesswork about players. "sweep" shows how much of the result is left when that guesswork is wrong.
"""
import argparse, itertools, multiprocessing, os, re, sys, zlib
from collections import Counter, defaultdict
from math import exp
import numpy as np
sys.dont_write_bytecode = True; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from design import Bad, Condition, Design, HABITS, short
import people as P

RULES = {'late': 'an unanswered message can still be answered on the phone until she writes again (09, 2.1)',
         'roof': 'up to three questions he never answered come in again on the roof, as texts, and can be answered there (09, 2.1)',
         'doll': 'who left the doll behind meets her again in c4.03 (09, 2.1)',
         'second': 'a return that was begun can be finished later the same night (09, 2.1)',
         'meant': 'trembling, letting go of the button or testing the mouse is no refusal (09, 2.1)',
         'awake': 'staying on the plinth needs a deliberate input near its end (09, 3.4)'}
WARM = {'end.6_morning', 'end.7_take_his_hand'}
NAME = {'end.3_number_eight': 'Number 8', 'end.7_take_his_hand': 'Take His Hand', 'end.5_viral': 'Viral', 'end.6_morning': 'Morning', 'end.4_red_light': 'Red Light'}
SLOT_AT = {'c2.02': .35, 'c2.05': .8, 'c3.02': .85, 'c4.02': .85, 'c3.01': .35}          # where in its beat a scare falls; .5 otherwise
QUIET = 40 / 60          # ScareQuiet of Director.cs in minutes: a slot that comes sooner after the last scare waits
sign = lambda s: '+' if s > 0 else '−'
bad, notes = [], []
def need(ok, text):
    if not ok: bad.append(text)
    return ok
def head(text): print('\n' + text + '\n' + '-' * len(text))

# ================================================================ the habits, 10 sections 1.1 and 3
class Mind:
    def __init__(self, d, seen=()): self.d, self.e, self.state, self.turned, self.last, self.used, self.seen, self.log, self.acts = d, {h: [0., 0.] for h in HABITS}, dict.fromkeys(HABITS, 0), {}, [], Counter(), set(seen), [], {h: [0, 0] for h in HABITS}
    def note(self, h, plus, w=1.): self.e[h][0 if plus else 1] += w; self.acts[h][0 if plus else 1] += 1
    def border(self, chapter):
        if chapter >= self.d.fade_from:
            for v in self.e.values(): v[0] *= self.d.fade; v[1] *= self.d.fade
    def lean(self, h): a, b = self.e[h]; return (a - b) / (a + b + self.d.k)
    def read(self):
        for h in HABITS:
            x = self.lean(h); s = 1 if x > 0 else -1
            if abs(x) >= self.d.on - 1e-9: self.state[h] = s
            elif abs(x) < self.d.off or s != self.state[h]: self.state[h] = 0
    def pick(self, versions, minute, number=0):
        """what this slot shows: (habit, sign, kind) or None for the neutral version"""
        d, last = self.d, self.last; before = last[-1] if last else None; c = []
        for (h, s), (kind, _) in versions.items():
            if self.state[h] != s or kind == 'turn' and minute - self.turned.get(h, -99) < d.rest: continue
            if self.used[h] >= d.quota or len(last) >= d.running and all(x and x[0] == h for x in last[-d.running:]): continue
            c.append((h, s, kind))
        if not c and number in d.eager:                                                   # 10, section 3, rule 6: the four slots people talk about take a weaker lean
            for (h, s), (kind, _) in versions.items():
                if self.lean(h) * s >= d.eager_from - 1e-9 and self.acts[h][0 if s > 0 else 1] >= d.eager_least and self.used[h] < d.quota and not (kind == 'turn' and minute - self.turned.get(h, -99) < d.rest) and not (len(last) >= d.running and all(x and x[0] == h for x in last[-d.running:])): c.append((h, s, kind))
        gift_first = before is not None and before[2] == 'turn'
        c.sort(key=lambda v: (v[2] == 'turn' if gift_first else 0, -round(abs(self.lean(v[0])), 6), HABITS.index(v[0])))
        got = c[0] if c else None
        if got and before and before[0] == got[0]:
            other = next((v for v in c[1:] if v[0] != got[0]), None)
            if other and abs(self.lean(got[0])) - abs(self.lean(other[0])) <= d.near: got = other
        if got and got[2] == 'turn': self.turned[got[0]] = minute
        if got: self.used[got[0]] += 1
        last.append(got); return got

# ================================================================ one night
class Night: pass
def play(d, p, u, z, rules, perfect=False, brave=False, flip=None, trace=False, habits=True):
    """p: a person. u, z: this night's luck, the same for the same person every time. perfect: nothing goes wrong by clumsiness or death. habits: False leaves the mind model out, for speed; endings never depend on it."""
    n = Night(); n.trace = []; say = n.trace.append if trace else (lambda *_: None)
    r = lambda key: u[KEYS[key]]
    def tell(beat, text): say((beat, text))
    v = d.fresh(); done = defaultdict(set); mind = Mind(d); skill = 1. if perfect else p['skill']; minute = 0.; n.deaths = n.catches = 0; n.slots = []; n.beat_times = []; n.accident = False; n.squeezed = n.roof = 0; entries = 0
    def note(h, plus, w=1.):
        nonlocal entries
        if not habits: return
        if flip == entries: plus = not plus                                            # one misreading, for the test of stability
        mind.note(h, plus, w); entries += 1
    def count(counter, beat):
        if beat not in done[counter]: done[counter].add(beat); v[counter] = len(done[counter])
    slots = {beat: (i, big, versions) for i, beat, big, versions in d.slots}
    picks = sorted(('c1.03', 'c1.04', 'c1.05', 'c1.06'), key=lambda b: r('pick' + b))[:2 + (r('third') < p['probe']) + (r('fourth') < p['probe'] * .6)]
    optional = {'c4.90'} if r('goes c4.90') < P.push(.45 * p['probe'] + .35 * p['care'] + .2 * p['notice'], -.5) else set()
    beats, chapter, n.border = d.night, 0, []
    texts, windows = {short(e['window']) for e in d.texts}, [short(w) for w in d.windows]
    for beat in beats:
        if beat in ('c1.03', 'c1.04', 'c1.05', 'c1.06') and beat not in picks or beat == 'c4.90' and beat not in optional: continue
        if habits:
            if int(beat[1]) != chapter: chapter = int(beat[1]); mind.border(chapter); n.border.append([mind.lean(h) for h in HABITS])
            mind.read()
        length = d.minutes.get(beat, 4.) * p['pace'] * (.88 + .24 * r('len' + beat))
        if habits and beat in slots:
            i, big, versions = slots[beat]; at = max(minute + length * SLOT_AT.get(beat, .5), n.slots[-1][2] + QUIET if n.slots else 0); n.squeezed += at > minute + length; got = mind.pick(versions, at, i); n.slots.append((i, got, at)); tell(beat, 'scare %d: %s' % (i, got[0] + sign(got[1]) + ' ' + got[2] if got else 'neutral'))
        used = dict.fromkeys(HABITS, 0)                                                                 # habits already read by an act of this beat
        # ---- she writes, or calls
        if beat in d.counts['night_answers']:
            invite, danger = P.ANSWER.get(beat, (.5, 0)); wants = r('a1' + beat) < P.push(p['talk'], invite); ok = wants
            if danger and not brave: ok = ok and r('a2' + beat) < P.push(p['nerve'], .2)
            if beat not in P.HEARD and not perfect: ok = ok and r('a3' + beat) < ((.50 + .45 * skill) if danger else (.80 + .18 * skill))
            late = wants and not ok and rules['late'] and beat != 'c1.07' and (perfect or r('a4' + beat) < .30 + .55 * p['talk'])
            if ok or late: count('night_answers', beat); note('TALK', True); tell(beat, 'answers her' + (' later, from a quiet place' if late else ''))
            elif not danger and r('a5' + beat) < .9: note('TALK', False)
            used['TALK'] += 1
        # ---- something worth filming
        spot = next((s for s, b in d.spots.items() if b == beat), None)
        if spot:
            took = r('f' + spot) < P.push(p['film'], P.CLIP[spot])
            if took and beat in d.counts['clips_night']: count('clips_night', beat)
            if took: tell(beat, 'films ' + spot)
            if beat in d.chances and 'SHOW' in d.chances[beat]: note('SHOW', took); used['SHOW'] += 1
        # ---- told to do something. c4.07, tape prompts, signs
        for key in ([beat] if beat in d.counts['night_refusals'] else []) + (['pose'] if beat == 'c3.09' and 'pose' in d.counts['night_refusals'] else []):
            a, b, invite, slip = P.REFUSE.get(key, (1, 0, 0, 0)); meant = r('r1' + key) < P.push(a * p['refuse'] + b * p['care'], invite); slipped = not rules['meant'] and not perfect and r('r2' + key) < slip * (1 - skill)
            if meant or slipped: count('night_refusals', key); tell(beat, 'does not do as told' if meant else 'slips, and it counts as a refusal')
            if 'OBEY' in d.chances.get(beat, ()): note('OBEY', not (meant or slipped)); used['OBEY'] += 1
        # ---- something lies on the floor
        if beat in d.counts['night_returns']:
            ease, invite, end = P.RETURN.get(beat, (.5, 0, .9)); sees = ease is None or r('c1' + beat) < (.99 if perfect else P.push(.25 + .65 * p['notice'], ease)); wants = r('c2' + beat) < P.push(p['care'], invite)
            brought = perfect or r('c3' + beat) < 1 - (1 - end) * (1.5 - skill) or rules['second'] and r('c4' + beat) < .85
            if sees and wants and brought: count('night_returns', beat); tell(beat, 'goes back for what has fallen')
            if sees and 'CARE' in d.chances.get(beat, ()): note('CARE', wants)
            used['CARE'] += 1
        if beat == 'c2.04':
            v['doll_in_bag'] = bool(r('doll') < P.doll(p)); note('CARE', v['doll_in_bag']); used['CARE'] += 1; tell(beat, 'takes the doll' if v['doll_in_bag'] else 'leaves the doll')
        if beat == 'c4.03' and rules['doll'] and not v['doll_in_bag'] and r('doll again') < P.doll_again(p): v['doll_in_bag'] = True; tell(beat, 'takes the doll after all')
        # ---- everything else that is read
        for j, h in enumerate(d.chances.get(beat, ()) if habits else ()):
            if used[h] > 0: used[h] -= 1; continue
            if r(f'h1{beat}{j}') < P.READ[h]:
                plus = r(f'h2{beat}{j}') < P.leans(p, h); note(h, plus)
                if h == 'HIDE' and plus and r(f'h3{beat}{j}') < .25: note(h, True, .5)      # stays longer than needed
        # ---- things go wrong
        lost = 0
        if beat in P.DEATHS and not perfect:
            mean = P.DEATHS[beat] * (1.6 - 1.2 * skill) * (.6 + .8 * p['look'] if beat in ('c2.08', 'c4.06') else 1); q, term, x = r('d' + beat), exp(-mean), exp(-mean)
            while q > x and lost < 12: lost += 1; term *= mean / lost; x += term
            n.deaths += lost
        if beat in P.CATCHES and not perfect: n.catches += sum(r(f'k{beat}{j}') < P.CATCHES[beat] * (1.3 - skill) for j in range(3))
        n.beat_times.append((beat, minute, length, lost)); minute += length * (1 + .45 * lost)
        # ---- the roof: his thumbs write
        if beat in texts and rules['roof']:
            open_ = [b for b in d.counts['night_answers'] if b not in P.HEARD and b not in done['night_answers']][-3:]
            if open_ and (perfect or r('reads thread') < P.reads_thread(p)):
                for b in open_:
                    if r('a6' + b) < P.roof_answer(p): count('night_answers', b); n.roof += 1; tell(beat, f'answers {b} on the roof')
        if beat in texts: v['night_text'] = d.text(v); tell(beat, f"writes: {v['night_text']} (answers {v['night_answers']}, clips {v['clips_night']})")
        # ---- the three windows
        if beat in windows:
            if beat == 'c5.05':
                offered = d.offers('end.3_number_eight', v); seconds = 4.; awake = True
                if offered:
                    if r('away') < p['away']: seconds, awake = float(d.plinth), bool(r('bump') < (.01 if rules['awake'] else .15)); n.accident = awake
                    else: seconds = P.stays_on_plinth(p, z[0])
                v['plinth_seconds'], v['plinth_input'] = min(d.plinth, int(seconds)), awake; tell(beat, f"the plinth: {'stays' if seconds >= d.plinth and awake else 'steps down after %d s' % min(d.plinth, seconds)}{'' if offered else ' (not offered)'}")
            if beat == 'c5.06' and d.offers('end.7_take_his_hand', v): n.offered_hand = True; v['hand_taken'] = bool(r('hand') < P.hand(p)); tell(beat, 'takes his hand' if v['hand_taken'] else 'walks past the hand')
            got = d.ending(beat, v)
            if got: n.ending = got; n.v = v; n.minutes = minute; n.entries = entries; tell(beat, NAME[got]); return n
    n.ending, n.v, n.minutes, n.entries = None, v, minute, entries; return n

def jitter(p, z): return {k: (P.sg(P.lg(x) + P.SPREAD * z[1 + i]) if k not in ('pace', 'away') else x * exp(.12 * z[1 + i]) if k == 'pace' else x) for i, (k, x) in enumerate(p.items())}
def mixture(g):
    types = g.choice(len(P.PEOPLE), size=g.integers(2, 4), replace=False); w = g.dirichlet(np.ones(len(types))); who = list(P.PEOPLE.values()); return {k: float(sum(a * who[t][k] for a, t in zip(w, types))) for k in P.T}
KEYS = {}                                                                               # name of a decision -> its random number, the same in every version of one night
def names(d):
    d.night = [short(b) for b in d.beats if re.match(r'c\d', b)]; d.night.insert(d.night.index('c4.05'), 'c4.90'); one = ['third', 'fourth', 'goes c4.90', 'doll', 'doll again', 'reads thread', 'away', 'bump', 'hand', 'r1pose', 'r2pose'] + ['f' + s for s in d.spots]
    for b in d.night: one += [x + b for x in ('pick', 'len', 'a1', 'a2', 'a3', 'a4', 'a5', 'a6', 'r1', 'r2', 'c1', 'c2', 'c3', 'c4', 'd')] + [f'k{b}{j}' for j in range(3)] + [f'h{i}{b}{j}' for i in (1, 2, 3) for j in range(len(d.chances.get(b, ())))]
    KEYS.clear(); KEYS.update({k: i for i, k in enumerate(one)})
class Crowd:
    """many nights of many people. The luck of a night depends only on seed, name and number, so the same night can be played again with one thing changed"""
    def __init__(self, d, rules, seed, jobs): self.d, self.rules, self.seed, self.jobs = d, rules, seed, jobs; names(d)
    def one(self, label, i, base):
        g = np.random.Generator(np.random.SFC64([self.seed, zlib.crc32(label.encode()), i])); z = g.standard_normal(16).tolist(); u = g.random(len(KEYS)).tolist(); return jitter(base or mixture(g), z), u, z
    def batch(self, job):
        label, base, a, b, fair, habits = job; out = []
        for i in range(a, b):
            p, u, z = self.one(label, i, base); n = play(self.d, p, u, z, self.rules, habits=habits); n.p, n.key = p, (label, i, base)
            if fair: n.ideal = play(self.d, p, u, z, self.rules, perfect=True, habits=False).ending; n.daring = play(self.d, p, u, z, self.rules, perfect=True, brave=True, habits=False).ending
            out.append(n)
        return out
    def groups(self, want, fair=False, habits=True):
        """want: name -> (how many, person or None for mixtures)"""
        jobs = [(k, b, a, min(a + 100, m), fair, habits) for k, (m, b) in want.items() for a in range(0, m, 100)]; out = defaultdict(list)
        if self.jobs > 1:
            with multiprocessing.get_context('fork').Pool(self.jobs) as pool: done = pool.map(self.batch, jobs, 2)
        else: done = map(self.batch, jobs)
        for j, ns in zip(jobs, done): out[j[0]] += ns
        return out
    def again(self, n, **how): return play(self.d, *self.one(*n.key), self.rules, **how)

# ================================================================ 1. the files
def check_files(d):
    from check_files import run
    return run(d, need, notes)

# ================================================================ 1b. the night for two: four facts, three endings (16, co3.07)
def check_two(d):
    head('TWO: every combination of the four facts of the night for two'); two = d.rules.get('coop') or {}; var, ends = two.get('variables', {}), sorted(two.get('endings', []), key=lambda e: e['order'])
    if not need(var and ends, 'endings.json has no block "coop"'): return
    need(all(v == {'type': 'bool', 'default': False} for v in var.values()), 'a fact of the night for two is no plain fact'); need(not set(var) & set(d.rules['variables']), 'a fact of the night for two has the name of one of the solo night')
    need(not {e['id'] for e in ends} & {e['id'] for e in d.endings}, 'an ending belongs to both nights'); need(all(e['when'] != 'true' for e in ends), 'an ending of the night for two begins by itself'); when = {e['id']: Condition(e['when']) for e in ends}; found = Counter(); names = list(var)
    for e in ends: need(when[e['id']].names <= set(var), f"{e['id']}: unknown name"); need(e['window'].startswith('co3.'), f"{e['id']}: its window is not in the last stretch")
    for at in ('co3.04', 'co3.05', 'co3.06'):
        for bits in itertools.product((False, True), repeat=len(names)):
            v = dict(zip(names, bits)); got = next((e['id'] for e in ends if short(e['window']) <= at and when[e['id']].eval(v)), None); found[got] += 1; need(any(bits) or got is None, f'{got} begins though nobody has done anything')
    need({e['id'] for e in ends} <= set(found), 'an ending of the night for two cannot be reached'); need(any(e['when'] == 'both_outside' for e in ends) and next((e['id'] for e in ends if when[e['id']].eval({**dict.fromkeys(names, False), 'both_outside': True})), None) == 'end.co_two', 'two who are outside do not get their ending')
    print(f"{sum(found.values())} states; " + ', '.join(f'{k or "the night goes on"} {n}' for k, n in found.most_common()))

# ================================================================ 2. every state there can be
def check_states(d):
    head('STATES: every combination the counters can have (a proof, not a sample)')
    broken = ['nite_answers >= 7', 'night_answers >=', 'night_answers >= 7 7', 'night_answers', "night_answers >= '7'", "night_text > 'come'", "night_text == 'come", '(night_answers >= 7', 'night_answers >= 7)', 'doll_in_bag and', 'or doll_in_bag', 'doll_in_bag & hand_taken', 'night_answers = 7', 'true or nite_answers >= 7', '']
    for text in broken:
        try: Condition(text).eval(d.fresh()); need(False, f'the broken condition "{text}" was accepted')
        except Bad: pass
    var = d.rules['variables']; order = {short(b): i for i, b in enumerate(d.beats)}; order['c4.90'] = order['c4.04'] + .5
    for k, beats in d.counts.items(): need(len(beats) == var[k]['max'], f"{k}: {len(beats)} opportunities but max is {var[k]['max']}")
    last_text = max(order[short(e['window'])] for e in d.texts)
    for e in d.texts:
        for k in e['_when'].names & set(d.counts): 
            late = [b for b in d.counts[k] if b in order and order[b] > last_text]
            if late: notes.append(f"{k}: {', '.join(late)} comes after the text on the roof and cannot change it any more ({len(d.counts[k]) - len(late)} count there)")
    at = [order[short(w)] for w in d.windows]; need(at == sorted(at), 'windows are not in the order of the night'); need(last_text < at[0], 'the text is written after the first window')
    for e in d.endings:
        need(set(e['_when'].names) | set(e['_offer'].names) <= set(var), f"{e['id']}: unknown name"); pos = order[short(e['window'])]
        for k in (e['_when'].names | e['_offer'].names) & set(d.counts): need(all(order.get(b, 0) <= pos for b in d.counts[k]), f"{e['id']} reads {k} before its last opportunity")
    need(d.endings[-1]['when'] == 'true' and short(d.endings[-1]['window']) == 'c5.07', 'the last ending is not a catch-all at the last window'); need(d.texts[-1]['when'] == 'true', 'the last text is not a catch-all')
    top = d.counts['clips_night']; clips = range(0, sum(order[b] < last_text for b in top) + 1); found, by_text, total, clash = Counter(), Counter(), 0, Counter()
    for c, a, f, ret, doll, sec, inp, hand in itertools.product(clips, range(var['night_answers']['max'] + 1), range(var['night_refusals']['max'] + 1), range(var['night_returns']['max'] + 1), (False, True), (0, d.plinth - 1, d.plinth), (False, True), (False, True)):
        v = d.fresh() | dict(clips_night=c, night_answers=a, night_refusals=f, night_returns=ret, doll_in_bag=doll); v['night_text'] = d.text(v)
        if not need(v['night_text'], f'no text for {v}'): break
        o8, o7 = d.offers('end.3_number_eight', v), d.offers('end.7_take_his_hand', v); v |= dict(plinth_seconds=sec if o8 else 4, plinth_input=inp, hand_taken=hand); total += 1
        got = next((x for x in (d.ending(short(w), v) for w in d.windows) if x), None); found[got] += 1; by_text[(v['night_text'], got)] += 1
        warm = v['night_text'] == 'come' or o7; clash['x'] += any(d.ending(short(e['window']), v) == e['id'] and not e['_offer'].eval(v) for e in d.endings[:2])
        if got == 'end.3_number_eight' and warm: clash['a night that had earned Morning or Take His Hand can still end on the plinth'] += 1
    need(not clash['x'], 'an ending plays without being offered'); need(None not in found, f'{found[None]} states have no ending'); need(set(found) - {None} == {e['id'] for e in d.endings}, 'an ending cannot be reached in any state')
    print(f'{total:,} states, exactly one ending in each; {len(broken)} broken conditions refused. ' + ', '.join(f'{NAME[k]} {v:,}' for k, v in found.most_common() if k))
    print('text on the roof -> endings: ' + '; '.join(f"{t}: {', '.join(NAME[e] for (x, e) in by_text if x == t)}" for t in dict.fromkeys(t for t, _ in by_text)))
    for k, n in clash.items():
        if k != 'x': need(False, f'{k} ({n:,} states)')

# ================================================================ 3. thousands of nights
def shares(nights): c = Counter(n.ending for n in nights); return {e: c[e] / len(nights) for e in NAME}
def row(label, s, extra=''): return f'{label:20s}' + ''.join(f'{100 * s[e]:14.1f}' for e in NAME) + extra
def endings(d, crowd, runs):
    head(f'ENDINGS: {runs:,} first nights, share of each ending in % (people are assumptions, see people.py)'); each = max(100, runs // 2 // (len(P.PEOPLE) + 3))
    groups = crowd.groups({**{k: (each, b) for k, b in P.PEOPLE.items()}, 'mixtures': (runs - each * (len(P.PEOPLE) + 3), None), **{k: (each, b) for k, b in P.CLUMSY.items()}, 'presses everything': (each, P.MASHER)}, fair=True)
    print(f"{'':20s}" + ''.join(f'{x:>14s}' for x in NAME.values()) + '   deaths  answers clips refus. returns  minutes')
    mean = lambda ns, f: sum(map(f, ns)) / len(ns)
    def line(label, ns): print(row(label, shares(ns), f"{mean(ns, lambda n: n.deaths + n.catches):9.1f}" + ''.join(f'{mean(ns, lambda n: n.v[k]):8.1f}' for k in ('night_answers', 'clips_night', 'night_refusals', 'night_returns')) + f'{mean(ns, lambda n: n.minutes):9.0f}'))
    for k in [*P.PEOPLE, 'mixtures']: line(k, groups[k])
    w = sum(P.WEIGHT.values()); s = {k: shares(ns) for k, ns in groups.items()}; ordinary = {e: .5 * s['mixtures'][e] + .5 * sum(P.WEIGHT[k] / w * s[k][e] for k in P.PEOPLE) for e in NAME}; print(row('ORDINARY FIRST RUN', ordinary))
    for k in [*P.CLUMSY, 'presses everything']: line(k, groups[k])
    everyone = [n for ns in groups.values() for n in ns]; need(all(n.ending for n in everyone), 'a night without an ending'); print(f'{len(everyone):,} nights played, {sum(n.ending is None for n in everyone)} without an ending.')
    for e, x in ordinary.items(): need(.05 <= x <= .45, f'{NAME[e]}: {100 * x:.1f}% of ordinary first runs, wanted 5 to 45')
    return groups, ordinary
def fairness(d, crowd, groups):
    head('FAIRNESS: the same nights once more, with one thing changed'); print('"clumsy": warm ending if nothing had gone wrong by missed prompts, slips or deaths, but not as played.  "afraid": the same if they had also dared to answer in danger.\n"earned": what was wanted deserved a warm ending.')
    print(f"{'':20s}{'earned':>9s}{'got one':>9s}{'clumsy':>9s}{'afraid':>9s}   where the lost ones ended")
    for k in list(P.PEOPLE) + list(P.CLUMSY):
        ns = groups[k]; earned = lost = fear = 0; where = Counter()
        for n in ns:
            ideal = n.ideal in WARM; daring = n.daring in WARM; warm = n.ending in WARM; earned += ideal or warm; lost += ideal and not warm; fear += daring and not ideal and not warm
            if ideal and not warm: where[NAME[n.ending]] += 1
        m = len(ns); print(f"{k:20s}{100 * earned / m:8.1f}%{100 * (earned - lost) / max(1, earned):8.1f}%{100 * lost / m:8.1f}%{100 * fear / m:8.1f}%   {', '.join(f'{a} {b}' for a, b in where.most_common())}")
        if k in ('pacifist', 'cares for Mom', *P.CLUMSY): need((earned - lost) / max(1, earned) >= .9, f'{k}: only {100 * (earned - lost) / max(1, earned):.0f}% of the warm endings they had earned')
    eight = [n for ns in groups.values() for n in ns if n.ending == 'end.3_number_eight']; acc = sum(n.accident for n in eight); print(f'Number 8 reached by somebody who was not at the controls: {acc} of {len(eight)}'); need(acc <= .01 * max(1, len(eight)), 'Number 8 happens to people who have left the room')
def queue(d, groups):
    """09, 6.1: her voice, her voicemails and her messages stand in one queue. When does everything arrive, and does a fast player miss a chance?"""
    head('QUEUE: when Mom speaks and writes'); say = [('c1.07', .2, 'voice', 40), ('c2.01', .6, 'msg', 0), ('c2.03', .1, 'voice', 55), ('c2.07', .3, 'msg', 0), ('c2.09', .75, 'msg', 0), ('c3.01', .5, 'voice', 19), ('c3.07', .5, 'msg', 0), ('c3.11', .4, 'msg', 0),
                                                      ('c4.01', .7, 'voice', 38), ('c4.06', .3, 'msg', 0), ('c4.08', .45, 'voice', 10), ('c4.08', .7, 'msg', 0), ('c4.09', .15, 'msg', 0), ('c4.10', 0, 'voice', 47)]; waits, later, gone = defaultdict(list), Counter(), 0
    for k in P.PEOPLE:
        for n in groups[k]:
            t = {b: (m * 60, l * 60) for b, m, l, _ in n.beat_times}; voice_end = msg = -999.
            for b, at, kind, long in say:
                if b not in t: gone += 1; continue
                start, length = t[b]; plan = start + at * length
                if kind == 'voice': real = max(plan, msg + 60); voice_end = real + long
                else: real = max(plan, voice_end + 60, msg + 40); msg = real
                if real > start + length: later[(b, kind)] += 1
                if b == 'c4.10': waits[k].append(real - start)
    w = np.concatenate([waits[k] for k in waits]); total = sum(map(len, waits.values())); fast = np.array(waits['speedrunner']); print('messages that arrive only in the next beat: ' + (', '.join(f'{b} {kind} in {100 * n / total:.0f}% of nights' for (b, kind), n in later.items()) or 'none') + f'\nvoicemail 5 starts so many seconds into c4.10: usual {np.median(w):.0f}, 99 of 100 below {np.quantile(w, .99):.0f}; speedrunner usual {np.median(fast):.0f}, latest {fast.max():.0f}'); need(np.quantile(w, .99) <= 75, 'the queue keeps voicemail 5 waiting too long')
def witnesses(d, crowd, groups):
    head('WITNESSES: one plain night for each ending'); meant = {'end.4_red_light': 'first-time gamer', 'end.6_morning': 'cares for Mom', 'end.5_viral': 'camera addict', 'end.3_number_eight': 'careful', 'end.7_take_his_hand': 'pacifist'}
    for e, who in meant.items():
        ns = [n for n in groups[who] if n.ending == e]
        if not need(ns, f'{NAME[e]}: nobody of type "{who}" gets there'): continue
        mid = {k: np.median([n.v[k] for n in ns]) for k in d.counts}; n = min(ns, key=lambda n: sum(abs(n.v[k] - mid[k]) for k in mid) + .1 * n.deaths); t = crowd.again(n, trace=True)
        print(f"{NAME[e]}  ({who}: {len(ns)} of {len(groups[who])}; answers {n.v['night_answers']}, clips {n.v['clips_night']}, refusals {n.v['night_refusals']}, returns {n.v['night_returns']}, {n.deaths} deaths, {n.catches} catches)")
        text = [f'{b} {s}' for b, s in t.trace if not s.startswith('scare')]; line = '   '
        for x in text:
            if len(line) + len(x) > 150: print(line); line = '   '
            line += x + '; '
        print(line.rstrip('; '))
def sweep(d, crowd, groups, count):
    head('SWEEP: how much is left when the assumptions about people are wrong'); g = np.random.default_rng([crowd.seed, 99]); s = {k: shares(groups[k]) for k in P.PEOPLE}; mix = shares(groups['mixtures']); out = []
    for _ in range(4000):
        w = g.dirichlet(np.ones(len(s))); m = g.uniform(.2, .8); out.append([m * mix[e] + (1 - m) * sum(a * s[k][e] for a, k in zip(w, s)) for e in NAME])
    out = np.array(out); print(f"{'':44s}" + ''.join(f'{x:>14s}' for x in NAME.values())); print(f"{'any mixture of the types, 90% of cases':44s}" + ''.join(f'{100 * a:7.0f} to{100 * b:3.0f}%' for a, b in zip(*np.quantile(out, (.05, .95), axis=0)))); worst = 0
    def shifted(label, change):
        nonlocal worst
        g1 = crowd.groups({k: (count if P.WEIGHT[k] > 5 else count // 2, change(dict(b))) for k, b in P.PEOPLE.items()}, habits=False); n1 = [g1[k] for k in P.PEOPLE]; w = np.array([P.WEIGHT[k] for k in P.PEOPLE], float); w /= w.sum(); x = {e: sum(a * shares(ns)[e] for a, ns in zip(w, n1)) for e in NAME}; print(f'{label:44s}' + ''.join(f'{100 * x[e]:13.0f}%' for e in NAME)); return x
    for key, label in (('talk', 'answer her'), ('film', 'film'), ('care', 'go back for things'), ('refuse', 'refuse'), ('notice', 'notice things'), ('skill', 'play well')):
        for by, word in ((-.7, 'less'), (.7, 'more')): shifted(f'everybody would {label} {word}' if key not in ('notice', 'skill') else f'everybody would {label}, {word}', lambda p, key=key, by=by: p | {key: P.push(p[key], by)})
    keep = P.stays_on_plinth
    for f, label in ((.6, 'people step off the plinth sooner (×.6)'), (1.6, 'people stay on the plinth longer (×1.6)')):
        P.stays_on_plinth = lambda p, z, f=f: f * keep(p, z); shifted(label, lambda p: p)
    P.stays_on_plinth = keep

# ================================================================ 4. the habits
def signature(n): return tuple((g[0], g[1]) if g else None for _, g, _ in n.slots)
def minds(d, crowd, groups):
    head('HABITS: do the seven leans tell people apart?'); types = list(P.PEOPLE); border = {k: np.array([n.border[-1] for n in groups[k]]) for k in types}; late = {k: np.array([n.border[-2] for n in groups[k]]) for k in types}
    print('mean lean at the start of Chapter 4 (what the night believes)\n' + f"{'':20s}" + ''.join(f'{h:>8s}' for h in HABITS) + '     habits on, by slot 8 / 14')
    for k in types: print(f'{k:20s}' + ''.join(f'{x:8.2f}' for x in late[k].mean(0)) + f'{np.mean([sum(1 for _, g, _ in n.slots[:8] if g) for n in groups[k]]):14.1f} / {np.mean([sum(1 for _, g, _ in n.slots if g) for n in groups[k]]):.1f} slots bent')
    want = {'LOOK': 'look', 'HIDE': 'hide', 'SHOW': 'film', 'TALK': 'talk', 'CARE': 'care', 'PROBE': 'probe', 'OBEY': 'refuse'}; r = {}
    ns = [n for k in types for n in groups[k]]
    for i, h in enumerate(HABITS): r[h] = np.corrcoef([n.border[-2][i] for n in ns], [n.p[want[h]] for n in ns])[0, 1] * (-1 if h == 'OBEY' else 1)
    print('correlation of what is read with what the person is like: ' + ', '.join(f'{h} {x:.2f}' for h, x in r.items())); [need(x > .5, f'{h} hardly says anything about the player (r = {x:.2f})') for h, x in r.items()]
    # can one tell the type from the leans alone? split half, nearest centre
    half = {k: late[k][::2].mean(0) for k in types}; sd = np.concatenate([late[k][::2] - half[k] for k in types]).std(0); hit = np.mean([types[int(np.argmin([(((x - half[j]) / sd) ** 2).sum() for j in types]))] == k for k in types for x in late[k][1::2]]); print(f'type guessed from the leans alone: {100 * hit:.0f}% right (chance: {100 / len(types):.0f}%)'); need(hit > 3 / len(types), 'the leans do not tell the types apart')
def noise(d, crowd, groups):
    head('STABILITY: one wrong reading per night, tried at every place'); turned = compared = 0; changed = []; g = np.random.default_rng([crowd.seed, 5])
    for k in P.PEOPLE:
        for n in groups[k][:25]:
            base = signature(n)
            for i in range(0, n.entries, 3):
                m = crowd.again(n, flip=i); changed.append(sum(a != b for a, b in zip(base, signature(m))))
                for a, b in zip(sum(n.border, []), sum(m.border, [])):
                    if abs(a) >= d.on: compared += 1; turned += a * b < 0 and abs(b) >= d.off
    c = np.array(changed); print(f'a clear lean turned into its opposite: {turned} of {compared:,}. Slots that show something else: {c.mean():.1f} of 14 on average, none in {100 * (c == 0).mean():.0f}% of cases, more than 4 in {100 * (c > 4).mean():.1f}%.'); need(turned == 0, 'one wrong reading turns a clear lean round'); need(c.mean() < 2, 'one wrong reading changes too much of the night')
    same, other, alike = [], [], {True: [], False: []}; types = list(P.PEOPLE)
    for a, b in itertools.combinations_with_replacement(range(len(types)), 2):
        x, y = groups[types[a]][:60], groups[types[b]][60:120]; v = [np.mean([p != q for p, q in zip(signature(m), signature(n))]) for m, n in zip(x, y)]; (same if a == b else other).append((np.mean(v), types[a], types[b])); alike[a == b].append(np.mean([sum(p == q and p is not None for p, q in zip(signature(m), signature(n))) for m, n in zip(x, y)]))
    print(f'slots that differ between two nights: {14 * np.mean([s[0] for s in same]):.1f} of 14 for two people of one type, {14 * np.mean([s[0] for s in other]):.1f} for two types; closest pair {min(other)[1]} / {min(other)[2]} {14 * min(other)[0]:.1f}, furthest {max(other)[1]} / {max(other)[2]} {14 * max(other)[0]:.1f}.\nthe same bent scare in both nights: {np.mean(alike[True]):.1f} of 14 for one type, {np.mean(alike[False]):.1f} for two types'); need(np.mean([s[0] for s in other]) > 1.15 * np.mean([s[0] for s in same]), 'types do not get clearly different scares')
def scares(d, crowd, groups):
    head('SCARES: what the slots show'); types = list(P.PEOPLE); all_ns = [n for k in types + ['mixtures'] for n in groups[k]]; print(f"{'':20s}" + ''.join(f'{f"{i} {b}" + ("*" if big else ""):>9s}' for i, b, big, _ in d.slots) + '   (most frequent version)')
    for k in types:
        cells = []
        for j in range(len(d.slots)): c = Counter((g[0][:4] + sign(g[1]) if g else '·') for g in (n.slots[j][1] for n in groups[k])); (a, x) = c.most_common(1)[0]; cells.append(f'{a} {100 * x // len(groups[k])}')
        print(f'{k:20s}' + ''.join(f'{c:>9s}' for c in cells))
    neutral = np.mean([sum(g is None for _, g, _ in n.slots) for n in all_ns]); run3 = np.mean([any(n.slots[i][1] and all(n.slots[i + j][1] and n.slots[i + j][1][0] == n.slots[i][1][0] for j in (1, 2)) for i in range(12)) for n in all_ns]); most = [max(Counter(g[0] for _, g, _ in n.slots if g).values(), default=0) for n in all_ns]
    print(f'neutral slots per night: {neutral:.1f} of 14. Nights where one habit fills three slots running: {100 * run3:.1f}%. Slots of the most used habit: {np.mean(most):.1f} on average, more than 5 in {100 * np.mean(np.array(most) > 5):.1f}% of nights.'); need(run3 < .001, 'the same habit is played three times running: people will see the system'); need(np.mean(np.array(most) > 5) < .001, 'one habit fills more than a third of the night'); need(neutral <= 9, f'{neutral:.1f} of 14 slots stay neutral: the night hardly adapts')
    gaps, big, early = [], [], 0; big_beats = {'c3.09', 'c5.01'}
    for n in all_ns:
        t = [x[2] for x in n.slots]; gaps += [b - a for a, b in zip(t, t[1:])]; last = {}
        for (_, g, at) in n.slots:
            if g and g[2] == 'turn':
                if at - last.get(g[0], -99) < d.rest - 1e-9: early += 1
                last[g[0]] = at
        b = sorted([x[2] for x, s in zip(n.slots, d.slots) if s[2]] + [m + l * .6 for q, m, l, _ in n.beat_times if q in big_beats]); big += [y - x for x, y in zip(b, b[1:])]
    print(f'minutes between two scares: shortest {min(gaps):.1f}, 1 in 100 below {np.quantile(gaps, .01):.1f}, usual {np.median(gaps):.1f}. Between two of the five big ones: shortest {min(big):.1f}. A habit turned against the player again before {d.rest:.0f} minutes: {early}.'); print(f'scares that had to wait for ScareQuiet and found no room left in their beat: {sum(n.squeezed for n in all_ns)}'); need(not any(n.squeezed for n in all_ns), 'a scare finds no room left in its beat after ScareQuiet'); need(min(big) >= 3, 'two big scares within three minutes'); need(early == 0, 'a habit is betrayed twice too soon')
    # which versions can be seen at all: people with one or two extreme habits, that begin in any chapter
    seen = Counter(((i, *g[:2])) for n in all_ns for i, g, _ in n.slots if g); print('versions that ordinary nights hardly ever show (below 1 in 200): ', end=''); wanted = [(i, h, s) for i, _, _, v in d.slots for h, s in v]; print(', '.join(f'{i} {h}{sign(s)}' for i, h, s in wanted if seen[(i, h, s)] < len(all_ns) / 200) or 'none')
    can = reachable(d) | {k for k in seen}; never = [f'{i} {h}{sign(s)}' for i, h, s in wanted if (i, h, s) not in can]; print(f'versions that nobody saw, neither in these nights nor in 4,374 extreme ways of playing: {len(never)} of {len(wanted)}' + (': ' + ', '.join(never) if never else '')); need(not never, f'{len(never)} versions cannot be reached by any way of playing')
def reachable(d):
    """everything that somebody can see who has any set of habits and sticks to them, or shows them only from some chapter on"""
    out = set(); beats = [b for b in d.night if b != 'c4.90']; slots = {x[1]: x for x in d.slots}
    for who in itertools.product((0, 1, -1), repeat=len(HABITS)):
        for start in (0, 3):
            m, t, chapter, does = Mind(d), 0., 0, dict(zip(HABITS, who))
            for b in beats:
                if int(b[1]) != chapter: chapter = int(b[1]); m.border(chapter)
                m.read()
                if b in slots and (got := m.pick(slots[b][3], t, slots[b][0])): out.add((slots[b][0], *got[:2]))
                if chapter >= start: [m.note(h, does[h] > 0) for h in d.chances.get(b, ()) if does[h]]
                t += d.minutes[b]
    return out
# The three nights that 10, section 6 tells. One sign per chance of 1.3, in the order of the night: + for, - against, . nothing read
NIGHTS = {'A careful':  dict(LOOK='.----.-------', SHOW='+---+--------', TALK='+++.++++++', HIDE='++.++.+++-++-.++', PROBE='+.+.+-+..+-+.+.+-', CARE='.++-+-+.', OBEY='+++++-++-'),
          'B reckless': dict(LOOK='++++-.++.-+.-', SHOW='+.-.-+--.-+.-', TALK='++-.+..-+.+', HIDE='--.--.---.+-.+--', PROBE='.+-..-.+.-.-.-..-', CARE='+++++++.', OBEY='---+-----'),
          'C streamer': dict(LOOK='++.++.+-++.+.', SHOW='+++++++++++++', TALK='+++++++.+++', HIDE='.-+-+-.-+.-+-.+-', PROBE='+++.+-++.+-+.+.+-', CARE='-.----.', OBEY='-+-+-+-+.')}
def three_nights(d):
    head('THREE NIGHTS of 10, section 6'); out = {}
    for name, acts in NIGHTS.items():
        left = {h: list(s) for h, s in acts.items()}; m, t, chapter = Mind(d), 0., 0; print(name + '\n    ' + ''.join(f'{h:>7s}' for h in HABITS)); shown = []
        for b in d.night:
            if int(b[1]) != chapter:
                chapter = int(b[1]); m.border(chapter)
                if chapter > 1: print(f'  {chapter} ' + ''.join(f'{m.lean(h):7.2f}' for h in HABITS))
            m.read(); hit = next((x for x in d.slots if x[1] == b), None)
            if hit: got = m.pick(hit[3], t + d.minutes[b] * SLOT_AT.get(b, .5), hit[0]); shown.append(f'{hit[0]} ' + (got[0] + sign(got[1]) if got else 'neutral'))
            for h in d.chances.get(b, ()):
                c = left[h].pop(0) if left[h] else '.'
                if c != '.': m.note(h, c == '+')
            t += d.minutes.get(b, 4)
        out[name] = shown; print('    ' + ', '.join(shown)); need(not any(''.join(x).strip('.') for x in left.values()), f'night {name}: more signs than chances')
    pairs = [(a[0], b[0], sum(x == y and 'neutral' not in x for x, y in zip(out[a], out[b])), sum(x == y for x, y in zip(out[a], out[b]))) for a, b in itertools.combinations(out, 2)]; print('versions in common (without / with neutral ones): ' + ', '.join(f'{a} and {b}: {n} / {k}' for a, b, n, k in pairs)); return out

def second_nights(d, crowd, groups):
    fresh = [];
    for k in P.PEOPLE:
        for n in groups[k][:40]:
            used = {(i, g[:2] if g else None) for i, g, _ in n.slots}; same = 0; m = Mind(d); left = {i: [x for x in v if (i, x) not in used] for i, _, _, v in d.slots}
            fresh.append(sum(bool(left[i]) or (i, None) not in used for i, *_ in d.slots) / 14)
    print(f'second night, same way of playing: {100 * np.mean(fresh):.0f}% of the slots still have a version this player has not seen'); need(np.mean(fresh) > .95, 'a second night repeats the first')

# ================================================================ 5. breath
def breath(d, crowd, groups, count=30, dt=1., quiet=False, cap='design', air='design'):
    """Director.cs, second by second, over the minutes of real nights. Encounters come and go as people.THREAT assumes."""
    gone = [b for b, m in d.hunted.items() if m > 0 and (b not in P.THREAT or b[1] in '234' and b not in P.DEATHS)]; need(quiet or not gone, 'people.py knows no danger for beats in which something hunts: ' + ', '.join(gone))
    head('RELIEF: longest time without 28 quiet seconds, and how the pacing of Director.cs holds up'); cap = (float(m.group(1)) * 60 if (m := re.search(r'longer than ([\d.]+) minutes goes to relief', d.m10)) else None) if cap == 'design' else cap; air = 'relief only counts while nothing is near' in d.m10.lower() if air == 'design' else air; print('rule "a build-up ends after a while whatever happens": ' + (f'{cap / 60:.0f} minutes (10, section 7)' if cap else 'not in the design') + '; rule "relief only counts while nothing is near": ' + ('in the design' if air else 'not in the design')); out = {}; chase = {}
    for k in P.PEOPLE:
        ns = groups[k][:count]; m = len(ns); T = int(max(n.minutes for n in ns) * 60 / dt) + 1; g = np.random.default_rng([crowd.seed, 11, len(k)]); hot = np.zeros((m, T)); live = np.zeros((m, T), bool); died, done = np.zeros((m, T), bool), np.zeros((m, T), bool)
        gap, last, near, run = np.ones((m, T)), np.ones((m, T)), np.zeros((m, T)), np.zeros((m, T), bool)
        for j, n in enumerate(ns):
            live[j, :int(n.minutes * 60 / dt)] = True
            for b, start, length, lost in n.beat_times:
                a, e = int(start * 60 / dt), int((start + length * (1 + .45 * lost)) * 60 / dt)
                run[j, a:e] = b in ('c5.01', 'c5.02', 'c5.03')
                if b in P.THREAT: gap[j, a:e], last[j, a:e], near[j, a:e] = P.THREAT[b]
                done[j, min(T - 1, e)] = True
                for q in range(lost): died[j, min(T - 1, a + int((q + 1) * (e - a) / (lost + 1)))] = True
        tension, phase, pt, threat, left, calm, longest, since, panic, build, strain = (np.zeros(m) for _ in range(11)); strain += .2; worst, worst_run = np.zeros(m), np.zeros(m); reliefs = np.zeros(m); short_relief = 0; hide = np.array([n.p['hide'] for n in ns]); skill = np.array([n.p['skill'] for n in ns]); peaks = np.zeros(m); hunted = np.zeros(m)
        for t in range(T):
            on = live[:, t]; dead = died[:, t]; rel = phase == 2; free = ~run[:, t]; q = near[:, t] > 0; start = (left <= 0) & q & (g.random(m) < dt / gap[:, t] * np.where(rel, np.where(air & free, 0, .15), 1)); left = np.where(start, last[:, t] * (.6 + .8 * g.random(m)) * (1 + .5 * hide), left - dt); threat = np.where((left > 0) & q, near[:, t] * np.where(rel, .62, 1) * (1 - .25 * hide), 0)
            panic += dt * (.12 * (threat * (1.35 - .6 * skill) - panic)); target = np.clip(threat * .75 + panic * .35, 0, 1); rate = np.where(target > tension, .10 + .35 * threat, np.where(rel, .12, .035)); tension += np.clip(target - tension, -rate * dt, rate * dt); pt += np.where(rel & air & free & (threat >= .15), 0, dt); build = np.where((phase == 0) & (tension > .3), build + dt, np.where(phase == 0, build, 0)); floor = 28 + 22 * np.clip(strain / .7, 0, 1); roof = np.where(strain > .7, 70, 50)
            to = np.where((phase == 0) & (tension > .72), 1, np.where((phase == 1) & ((pt > 22) | (tension < .45) & (pt > 6)), 2, np.where((phase == 2) & ((pt > floor) & (tension < .3) | (pt > roof)), 0, phase)))
            if cap: to = np.where((phase == 0) & (build > cap) & free, 2, to)
            to = np.where(dead, 2, to); peaks += (to == 1) & (phase != 1) & on; reliefs += (to == 2) & (phase != 2) & on; pt = np.where((to != phase) | dead, 0, pt); build = np.where(to != phase, 0, build); tension = np.where(dead, np.minimum(tension, .15), tension); left = np.where(dead, 0, left); left = np.where((to == 2) & (phase != 2) & air & free, np.minimum(left, 10), left); phase = to
            strain = np.clip(strain + .15 * dead + np.where(phase == 2, -.05 / 30, 0) * dt + np.where(done[:, t], -.1, 0), 0, 1); calm = np.where(threat < .15, calm + dt, 0); since = np.where(calm >= 28, 0, since + dt); r = run[:, t]; worst = np.where(on & ~r, np.maximum(worst, since), worst); worst_run = np.where(on & r, np.maximum(worst_run, since), worst_run); since = np.where(on & r & ~run[:, min(T - 1, t + 1)], 0, since); hunted += on & (near[:, t] > 0)
        out[k] = worst / 60; chase[k] = worst_run / 60; quiet or print(f'{k:20s} usual {np.median(worst) / 60:4.1f} min, worst of {m} {worst.max() / 60:4.1f} min;  reliefs by the director {reliefs.mean():4.1f}, peaks {peaks.mean():4.1f}, minutes under threat {hunted.mean() * dt / 60:3.0f}')
    allw = np.concatenate(list(out.values())); runs = np.concatenate(list(chase.values())); print(f'all, outside the great chase: usual {np.median(allw):.1f}, 95 of 100 below {np.quantile(allw, .95):.1f}, worst {allw.max():.1f} minutes.  The chase itself (c5.01 to c5.03, meant to have none, three quiet minutes after it): usual {np.median(runs):.1f}, worst {runs.max():.1f}'); need(np.quantile(allw, .95) <= 6, f'relief is starved: 1 night in 20 has {np.quantile(allw, .95):.1f} minutes without 28 quiet seconds')

def main():
    a = argparse.ArgumentParser(formatter_class=argparse.RawDescriptionHelpFormatter, description=__doc__); a.add_argument('--runs', type=int, default=24000); a.add_argument('--seed', type=int, default=1); a.add_argument('--jobs', type=int, default=min(4, os.cpu_count() or 1)); a.add_argument('--check', action='store_true'); a.add_argument('--without', nargs='*', default=[], choices=list(RULES)); a.add_argument('--root', default=os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')); a = a.parse_args(); d = Design(a.root); rules = {k: k not in a.without for k in RULES}
    if a.without: print('without: ' + ', '.join(a.without))
    check_files(d); check_states(d); check_two(d)
    if not a.check:
        crowd = Crowd(d, rules, a.seed, a.jobs); groups, ordinary = endings(d, crowd, a.runs); fairness(d, crowd, groups); queue(d, groups); witnesses(d, crowd, groups); sweep(d, crowd, groups, max(100, a.runs // 80)); minds(d, crowd, groups); noise(d, crowd, groups); scares(d, crowd, groups); second_nights(d, crowd, groups); three_nights(d); breath(d, crowd, groups)
    head('RESULT'); [print('note: ' + n) for n in dict.fromkeys(notes)]; [print('FAILS: ' + b) for b in dict.fromkeys(bad)]; print(f'{len(set(bad))} failed checks' if bad else 'all checks pass'); return 1 if bad else 0
if __name__ == '__main__': sys.exit(main())
