"""Four stingers and Danny's five-second channel jingle."""
import numpy as np

import dsp
import inst
from dsp import SR, TAU, db
from seq import Song, export, glue
from theme import SMILE


def out(s, name, target, use, note, secs=None, tilt=-3.8, match=.35, key='D minor'):
    x = s.mix()['main']
    if secs:
        x = x[:int(secs * SR)]
    x = glue(x, target, match=match, tilt=tilt, ratio=1.5)
    export(name, dsp.fade(x, .0005, .25), None, key, None, loop=False, use=use, note=note)


def seen():
    """It was not standing like that a moment ago."""
    s = Song(60, 2, seed=101, loop=False, tail=2.5)
    r = np.random.default_rng(101)
    a = s.track('scrape', level=-20, send={'mall': -8}, bands=[('hp', 700)])
    n = int(.34 * SR)
    t = np.arange(n) / SR
    y = dsp.svf(r.standard_normal(n), 1800 + 1700 * t / .34 + 500 * np.sign(np.sin(TAU * 47 * t)), 5, 1) * np.hanning(n) ** .5 * (.5 + .5 * np.abs(np.sin(TAU * 33 * t)))
    a.put(y, 0)
    p = s.track('snap', level=-17, send={'mall': -7, 'room': -10})
    for i, o in enumerate((.34, .40, .43)):
        p.put(inst.porcelain(1, r, (1180, 1620, 900)[i], 1, 1.8), o, (1, .6, .8)[i], (i - 1) * .4)
    v = s.track('str', level=-18, send={'hall': -7}, bands=[('hp', 250)])
    for m in (80, 81, 86, 87):
        v.note(inst.strings, .36, 1.1, m, .9, att=.02, rel=.7, pont=True, voices=4, trem=14, gliss=.6)
    s.track('low', level=-20, send={'hall': -14}).put(inst.boom(.8, r, 41, .5), .34)
    out(s, 'Stinger_Seen', -16, 'mannequin changed pose / first sight', 'scrape, porcelain snap, high cluster; hit lands at 0.34 s', 3.2)


def grab():
    s = Song(60, 3, seed=102, loop=False, tail=3)
    r = np.random.default_rng(102)
    s.track('boom', level=-22, send={'hall': -12}).put(inst.boom(1, r, 44, .8), 0)
    p = s.track('smash', level=-18, send={'room': -7, 'hall': -12})
    for i in range(16):
        p.put(inst.porcelain(1, r, r.uniform(800, 2600), 1, 1.3), 0 if i < 4 else r.exponential(.09), r.uniform(.4, 1), r.uniform(-.8, .8))
    b = s.track('brass', level=-17, send={'hall': -10}, bands=[('hp', 60)])
    for m, k in ((38, 'trombone'), (44, 'trombone'), (49, 'trombone'), (50, 'trombone'), (61, 'trumpet'), (62, 'trumpet'), (68, 'trumpet')):
        b.note(inst.brass, 0, 1.3, m, 1, kind=k, players=2, fall=2.5)
    v = s.track('shriek', level=-17, send={'hall': -8}, bands=[('hp', 400), ('pk', 3000, -3, 1)])
    for m in (81, 82, 87, 88, 93, 94):
        v.note(inst.strings, 0, 1.6, m, 1, att=.01, rel=.5, bright=1, trem=15, voices=5, gliss=-3)
    c = s.track('claps', level=-20, send={'room': -8})
    y = inst.applause(int(1.6 * SR), r, 60, loop=False)
    c.put(dsp.fade(y, .4, .01), .5)   # applause swells and is cut: the last thing you hear is approval
    out(s, 'Stinger_Grab', -12, 'caught / death', 'full hit at 0 s, applause gated off at 2.1 s', 4.2, match=.4, tilt=-3.2)


def eyes():
    """Red light on. It is looking at you now."""
    s = Song(60, 4, seed=103, loop=False, tail=4)
    r = np.random.default_rng(103)
    n = int(2.2 * SR)
    t = np.arange(n) / SR
    w = s.track('whine', level=-24, send={'hall': -10})
    f = 900 * 2 ** (2.1 * (t / 2.2) ** 2)
    y = np.sin(TAU * np.cumsum(f) / SR) * (.35 + .65 * (np.sin(TAU * np.cumsum(9 + 14 * t) / SR) > 0)) * (t / 2.2) ** 1.5
    w.put(dsp.fade(y, .1, .008), 0)
    a = s.track('rev', level=-20, send={'room': -12})
    y = inst.applause(int(2.2 * SR), r, 50, loop=False)
    e = (t / 2.2) ** 3
    a.put(dsp.fade(y[::-1][:n] * e[:, None], .01, .006), 0)
    c = s.track('sub', level=-20, send={'hall': -16})
    c.put(inst.boom(1, r, 36.7, 1.2), 2.24)
    v = s.track('voice', level=-20, send={'void': -8, 'plate': -10}, bands=[('hp', 180)])
    v.put(inst.voice([(0, .28, 76, .9, 'mi'), (.28, .52, 72, .8, 'i'), (.62, 1.9, 69, .9, 'mu')], r, scale=1.05, vib=(5.5, 35, .3)), 2.4)   # peek-y boo
    v.put(inst.voice([(0, .28, 70, .9, 'mi'), (.28, .52, 66, .8, 'i'), (.62, 1.9, 63, .9, 'mu')], r, scale=.8, vib=(5.5, 35, .3)) * .6, 2.42)
    out(s, 'Stinger_PeekyEyes', -15, 'Peeky notices you', 'rising lens whine + reversed applause cut at 2.2 s, boom, three sung notes "peek-y boo"', 6.5)


def caught():
    """Clickbait death card: HE WAS RIGHT BEHIND ME (NOT CLICKBAIT). Sitcom trombones play the frown."""
    s = Song(138, 4, seed=104, loop=False, tail=2.5, swing=.6)
    r = np.random.default_rng(104)
    b = s.track('bone', level=-17, send={'studio': -8}, bands=[('hp', 90), ('pk', 1100, 3, .9)])
    for k, (bb, d, m) in enumerate(((0, .85, 65), (1, .85, 64), (2, .85, 63), (3, 3.2, 61))):
        for o in (0, -4 if k < 3 else -5):
            b.line(inst.lead, [(bb, d, m + o)], .9, kind='trombone', scoop=.6, vib=(6.2, 60 if k == 3 else 10, .15))
    p = s.track('pizz', level=-23, send={'studio': -9})
    for bb, m in ((0, 41), (1, 40), (2, 39), (3, 37)):
        p.note(inst.pizz, bb, .5, m, .9); p.note(inst.uke, bb, .3, m + 24, .8)
    k = s.track('kit', level=-22, send={'studio': -7})
    k.hit(inst.kick(1, r), 0); k.hit(inst.snare(1, r), 6.5, .8); k.hit(inst.snare(1, r), 6.75, .8); k.hit(inst.crash(1, r, .7), 7, .8); k.hit(inst.kick(1, r), 7)
    c = s.track('laugh', level=-28, send={'studio': -4})
    c.put(dsp.fade(inst.applause(int(1.5 * SR), r, 14, .8, loop=False), .05, .5), s.t(7.4))
    x = s.mix()['main']
    x = dsp.speaker(x, 160, 9000, 6)
    x = glue(x, -14, match=.35)
    export('Stinger_DeathCard', dsp.fade(x[:int(5.0 * SR)], .0005, .5), 138, 'F minor', 4, loop=False, use='clickbait death card', note='sitcom trombones, rimshot, too few people clapping')


def danny():
    """Royalty-free-sounding, made in an afternoon, loved."""
    s = Song(126, 3, seed=105, loop=False, tail=1.2, swing=.56, div=.25)
    r = np.random.default_rng(105)
    u = s.track('uke', level=-20, pan=-.25, send={'room': -9}, bands=[('hp', 180), ('pk', 2500, 3, .8)])
    C = {'F': (69, 60, 65, 69), 'Dm': (69, 62, 65, 69), 'Bb': (70, 62, 65, 70), 'C': (67, 60, 64, 72), 'F6': (69, 62, 65, 72)}
    for b0, c in ((0, 'F'), (2, 'Dm'), (4, 'Bb'), (6, 'C')):
        for o, v in ((0, 1), (.75, .5), (1, .8), (1.5, .7), (1.75, .5)):
            u.chord(inst.uke, b0 + o, .35, C[c], .85 * v, strum=.009)
    u.chord(inst.uke, 8, 2.2, C['F6'], 1, strum=.022)
    w = s.track('whistle', level=-18.5, pan=.1, send={'room': -7, 'plate': -14}, bands=[('hp', 500)], hum=.012)
    ev = [(b * .5, d * .5, m + 12) for b, d, m in SMILE[:6]] + [(3, .9, 86), (4, .7, 89), (4.75, .25, 86), (5, .5, 82), (5.5, .5, 81), (6, .75, 82), (6.75, .25, 86), (7, .8, 88), (8, 1.6, 89)]
    w.line(inst.lead, ev, .85, kind='whistle', porta=.07, vib=(5.8, 30, .18), gate=.9)
    g = s.track('glock', level=-25, pan=.3, send={'room': -8})
    for b, d, m in ev:
        g.note(inst.glock, b, 1, m, .7)
    [g.note(inst.glock, 8 + i * .12, 1, m, .7) for i, m in enumerate((89, 93, 96, 101))]
    b = s.track('bass', level=-22)
    for bb, m in ((0, 41), (1.5, 41), (2, 38), (3.5, 38), (4, 34), (5.5, 34), (6, 36), (7, 36), (7.5, 40), (8, 41)):
        b.note(inst.bass, bb, .45 if bb < 8 else 1.6, m, .9)
    k = s.track('kit', level=-22, send={'room': -8})
    for o in np.arange(0, 8, 1):
        k.hit(inst.kick(1, r, 55, .8, .1), o, .9)
        for j in range(4):
            k.hit(inst.clap1(r, 1), o + (1 if o % 2 == 0 else 0), .5 if o % 2 == 0 else 0, (j - 1.5) * .4, hum=.011)
        k.hit(inst.tamb(.7, r), o + .5, .5)
    k.hit(inst.kick(1, r, 55, .8, .1), 8); [k.hit(inst.clap1(r, 1), 8, .6, (j - 2) * .3, hum=.012) for j in range(5)]
    v = s.track('hey', level=-23, send={'room': -8})   # three cousins shouting "hey!"
    for j in range(3):
        v.put(inst.voice([(0, .10, 65 + 4 * j, 1, 'e'), (.10, .26, 68 + 4 * j, 1, 'ei')], r, scale=.95 + .1 * j, porta=.05, tail=.1, breath=3), s.t(8) + j * .012, 1, (j - 1) * .5)
    x = s.mix()['main']
    x = dsp.eq(dsp.saturate(x, 7), [('lp', 12000), ('pk', 3500, 2, .8)])
    x = glue(x, -13, match=.4, tilt=-3.2, thr=-26, ratio=3)
    export('Jingle_DannyIsHere', dsp.fade(x[:5 * SR], .0005, .35), 126, 'F major', 3, loop=False, use='DannyIsHere channel intro', note='ukulele, whistle, claps, hey! - the smile motif at double speed')


CUES = {'Stinger_Seen': seen, 'Stinger_Grab': grab, 'Stinger_PeekyEyes': eyes, 'Stinger_DeathCard': caught, 'Jingle_DannyIsHere': danny}
