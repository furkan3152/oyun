"""Song / track / mixer. Tracks are levelled by measured loudness (LUFS of what is playing), so `level`
numbers are musical balances rather than arbitrary gains. Loops are rendered on a circle: every tail,
echo and filter state wraps from the last bar into the first."""
import json
import os

import numpy as np
import soundfile as sf

import dsp
from dsp import SR, compress, db, delay, eq, limiter, lufs, pan, reverb, sec, st, true_peak

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..'))
OUT = os.path.join(ROOT, 'game', 'Assets', 'Audio', 'Music')
WORK = os.environ.get('MUSIC_WORK', '/tmp/claude-0/s/282951432626/scratchpad/music')


_CACHE, _CSIZE = {}, [0]


def play(inst, m, dur, vel, rng, kw):
    """Sampler: every (instrument, note, length, dynamic) gets up to three round-robin takes, then they are reused."""
    if inst.__name__ not in ('strings', 'choir', 'epiano', 'harmonium', 'brass', 'spic', 'pad', 'vibes', 'pizz', 'nylon', 'steel', 'synbass', 'bass'):
        return inst(m, dur, vel, rng, **kw)
    d, v = max(.03, round(dur, 2)), max(.05, round(vel, 1))
    k = (inst.__name__, m, d, v, tuple(sorted((a, str(b)) for a, b in kw.items())))
    L = _CACHE.setdefault(k, [])
    if len(L) < 3 and _CSIZE[0] < 5e8:
        L.append(inst(m, d, v, rng, **kw).astype(np.float32))
        _CSIZE[0] += L[-1].nbytes
        y = L[-1]
    elif L:
        y = L[rng.integers(0, len(L))]
    else:
        y = inst(m, d, v, rng, **kw)
    return y * (vel / v)


class Track:
    def __init__(s, song, name, level=-24, pan=0, stem='main', send=None, bands=(), comp=None, hum=.004, vhum=.06, fx=None, echo=None, width=1.0, lag=0.0):
        s.song, s.name, s.level, s.pan, s.stem, s.send, s.bands = song, name, level, pan, stem, send or {}, list(bands)
        s.comp, s.hum, s.vhum, s.fx, s.echo, s.width, s.lag = comp, hum, vhum, fx, echo, width, lag
        s.buf = np.zeros((song.N + song.tail, 2), np.float32)
        s.rng = np.random.default_rng([song.seed, sum(map(ord, name))])

    def put(s, y, t, g=1.0, p=0.0):
        """Mix audio in at t seconds."""
        i = sec(t)
        y = pan(y, p) if p else st(y)
        if s.song.loop:
            i %= s.song.N
        elif i < 0:
            y, i = y[-i:], 0
        j = 0
        while j < len(y):  # tails longer than the buffer wrap on a loop, are cut on a one-shot
            k = min(len(y) - j, len(s.buf) - i)
            if k <= 0:
                break
            s.buf[i:i + k] += y[j:j + k] * g
            j += k
            if not s.song.loop:
                break
            i = s.song.tail  # end of buffer == N + tail, which is position `tail` of the next turn
        return s

    def hit(s, y, beat, vel=1.0, p=0.0, hum=None):
        h = s.hum if hum is None else hum
        return s.put(y, s.song.t(beat) + s.lag + s.rng.normal(0, h) if h else s.song.t(beat) + s.lag, vel * (1 + s.rng.normal(0, s.vhum)), p)

    def note(s, inst, beat, length, m, vel=.7, p=0.0, gate=1.0, dt=0.0, **kw):
        t0, t1 = s.song.t(beat), s.song.t(beat + length)
        v = float(np.clip(vel * (1 + s.rng.normal(0, s.vhum)), .05, 1))
        return s.put(play(inst, m, max(.03, (t1 - t0) * gate), v, s.rng, kw), t0 + s.lag + dt + (s.rng.normal(0, s.hum) if s.hum else 0), 1, p)

    def chord(s, inst, beat, length, ms, vel=.7, strum=0.0, gate=1.0, **kw):
        for i, m in enumerate(ms):
            s.note(inst, beat, length, m, vel, gate=gate, dt=i * strum, **kw)
        return s

    def line(s, fn, notes, vel=.7, gate=.97, p=0.0, offs=0.0, split=8.0, dynf=None, **kw):
        """Monophonic phrase instrument. notes [(beat, len, midi[, vel])]; phrases split where the line rests."""
        T = s.song.t
        ph, cur = [], []
        for e in notes:
            if cur and e[0] - (cur[-1][0] + cur[-1][1]) > .26:
                ph.append(cur); cur = []
            cur.append(e)
        ph.append(cur)
        for c in ph:
            t0 = T(c[0][0])
            ev = []
            for i, e in enumerate(c):
                v = e[3] if len(e) > 3 and e[3] is not None else vel
                if dynf:
                    v *= dynf(e[0])
                v = float(np.clip(v * (1 + s.rng.normal(0, s.vhum * .6)), .1, 1))
                a, b = T(e[0]) - t0, T(e[0] + e[1]) - t0
                if i:
                    a += s.rng.normal(0, s.hum)
                ev.append([a, a + (b - a) * gate, e[2], v] + list(e[4:5]))
            for x, y in zip(ev, ev[1:]):  # slurs join
                if y[0] - x[1] < .09 and gate > .9:
                    x[1] = y[0]
            s.put(fn([tuple(e) for e in ev], rng=s.rng, **kw), t0 + s.lag + offs, 1, p)
        return s

    def render(s):
        N, L = s.song.N, s.song.loop
        x = s.buf
        if L:
            y = x[:N].copy()
            r = x[N:]
            y[:len(r)] += r
            x = y
        x = eq(x, s.bands, L)
        if s.fx:
            x = s.fx(x)
        if s.comp:
            x = compress(x, loop=L, **s.comp)
        if s.width != 1:
            m = x.mean(1, keepdims=True)
            x = m + (x - m) * s.width
        l = lufs(x)
        if l > -90:
            x = x * db(s.level - l)
        return pan(x, s.pan) if s.pan else x


class Song:
    def __init__(s, bpm, bars, bpb=4, loop=True, tail=5.0, seed=1, swing=.5, div=.5, tempo=None, secs=None):
        s.bpm, s.bars, s.bpb, s.loop, s.seed, s.swing, s.div = bpm, bars, bpb, loop, seed, swing, div
        s.beats = bars * bpb
        s.tm = None
        if tempo is not None:  # tempo: function beat -> bpm multiplier
            g = np.arange(0, s.beats + 9, .125)
            inv = 60 / bpm / np.array([tempo(b) for b in g])
            s.tm = (g, np.concatenate([[0], np.cumsum((inv[1:] + inv[:-1]) / 2 * .125)]))
        s.N = sec(secs if secs else s._raw(s.beats))
        s.tail = min(sec(tail), s.N) if loop else sec(tail)
        s.tracks = []

    def _raw(s, b):
        if s.tm is not None:
            return float(np.interp(b, *s.tm)) if b >= 0 else b * 60 / s.bpm
        return b * 60 / s.bpm

    def t(s, b):
        if s.swing != .5:
            d = 2 * s.div
            q, r = divmod(b, d)
            u = r / d
            u = u * 2 * s.swing if u < .5 else s.swing + (u - .5) * 2 * (1 - s.swing)
            b = (q + u) * d
        return s._raw(b)

    def track(s, name, **k):
        s.tracks.append(Track(s, name, **k))
        return s.tracks[-1]

    def mix(s, stem_fx=None, rev_gain=0.0, auto=None):
        """-> {stem: stereo}. Each stem owns its reverb so stems stay independent."""
        L = s.loop
        stems, sends = {}, {}
        n = s.N if L else s.N + s.tail
        for t in s.tracks:
            x = t.render().astype(np.float32)
            t.buf = None
            if t.echo:
                e = delay(x, loop=L, **{k: v for k, v in t.echo.items() if k != 'mix'}) * db(t.echo.get('mix', -10))
                x = x + e
            stems[t.stem] = stems.get(t.stem, 0) + x * np.float32(1)
            for room, g in t.send.items():
                sends[(t.stem, room)] = sends.get((t.stem, room), 0) + x * db(g + rev_gain)
        for k in list(sends):
            stems[k[0]] = stems[k[0]] + reverb(sends.pop(k), k[1], L)
        if auto:  # section dynamics: [(beat, dB)]
            g = db(np.interp(np.arange(n) / SR, [s.t(b) for b, _ in auto], [v for _, v in auto]))[:, None]
            stems = {k: v * g for k, v in stems.items()}
        if stem_fx:
            stems = {k: stem_fx(k, v) for k, v in stems.items()}
        return stems


def glue(x, target=-16.0, bands=(), thr=None, ratio=1.8, ceil=-1.5, loop=False, drive=0, match=.6, tilt=-3.8):
    """Master bus: tonal balance, slow bus compression, soft saturation, true-peak limiter."""
    x = eq(x, [('hp', 28)] + list(bands), loop)
    if match:
        x = dsp.apply_curve(x, dsp.tonal_curve(x, match, tilt), loop)
    l = lufs(x)
    x = x * db(-18 - l)
    x = compress(x, thr=-20 if thr is None else thr, ratio=ratio, att=.03, rel=.25, loop=loop)
    if drive:
        x = dsp.saturate(x, drive, 0)
    for _ in range(3):  # limiting changes loudness a little; converge
        x = x * db(np.clip(target - lufs(x), -30, 30))
        x = limiter(x, ceil, loop=loop)
    return x


def master_stems(stems, target, bands=None, ceil=-1.5, loop=True, ratio=1.8, match=.5, tilt=-3.8):
    """One gain curve (from the sum) shared by every stem: stems null against the full mix and never clip together."""
    bands = bands or {}
    stems = {k: eq(v, [('hp', 28)] + list(bands.get('*', [])) + list(bands.get(k, [])), loop) for k, v in stems.items()}
    if match:
        c = dsp.tonal_curve(sum(stems.values()), match, tilt)
        stems = {k: dsp.apply_curve(v, c, loop) for k, v in stems.items()}
    for _ in range(4):
        full = sum(stems.values())
        g = db(target - lufs(full))
        stems = {k: v * g for k, v in stems.items()}
        full = full * g
        m = full.mean(1)
        lim = limiter(compress(full, -14 if target > -16 else target + 2, ratio, .03, .25, loop=loop), ceil, loop=loop)
        den = (full ** 2).sum(1)
        k = np.where(den > 1e-9, (full * lim).sum(1) / np.maximum(den, 1e-9), 1.0)
        stems = {a: v * k[:, None] for a, v in stems.items()}
    return {k: limiter(v, ceil, loop=loop) for k, v in stems.items()}


def seam_step(x):
    """(kink at the loop point, 99.5th percentile of kinks around it): second difference, 0.1 s each side."""
    k = SR // 10
    d = np.abs(np.diff(np.concatenate([x[-k:], x[:k]]), 2, axis=0)).max(1)
    return float(d[k - 3:k + 1].max()), float(np.percentile(d, 99.5))


def encode(path, x, q, loop):
    """Vorbis has no idea that the end meets the start: its rounding error can leave a tiny step there, which shows
    in quiet beds. Measure the step in the decoded file, lean both ends against it over 4 ms, encode again, keep the best."""
    best = None
    want = x[0] - x[-1]
    ramp = (.5 + .5 * np.cos(np.pi * np.arange(192) / 192)).astype(np.float32)[:, None]
    x = x.copy()
    for _ in range(7):
        with sf.SoundFile(path, 'w', SR, 2, format='OGG', subtype='VORBIS', compression_level=1 - q) as f:
            for i in range(0, len(x), 24000):
                f.write(x[i:i + 24000])
        if not loop:
            return
        with sf.SoundFile(path) as f:  # straight through: a seek to the end does not decode the same samples
            a = b = f.read(SR // 10)
            while len(c := f.read(SR * 4)):
                b = np.concatenate([b, c])[-(SR // 10):]
        j, p = seam_step(np.concatenate([a, b]))
        r = j / (p + 1e-5)
        if best is None or r < best[0]:
            best = r, open(path, 'rb').read()
        if r < .45 or j < 2e-4:
            break
        off = (a[0] - b[-1] - want).astype(np.float32) * .5
        x[:192] -= off * ramp
        x[-192:] += off * ramp[::-1]
    open(path, 'wb').write(best[1])


def export(name, x, bpm=None, key='', bars=None, bpb=4, loop=True, loop_start=0, loop_end=None, use='', group=None, q=.62, note=''):
    """Write <name>.ogg + float wav for analysis + manifest fragment."""
    os.makedirs(OUT, exist_ok=True)
    os.makedirs(WORK + '/wav', exist_ok=True)
    x = np.asarray(x, dtype=np.float32)
    path = f'{OUT}/{name}.ogg'
    encode(path, x, q, loop)
    sf.write(f'{WORK}/wav/{name}.wav', x, SR, subtype='FLOAT')
    y, _ = sf.read(path)
    assert len(y) == len(x), (name, len(y), len(x))
    m = dict(file=name + '.ogg', bpm=bpm, key=key, bars=bars, beatsPerBar=bpb, samples=len(x), seconds=round(len(x) / SR, 3), loop=loop,
             loopStart=loop_start if loop else None, loopEnd=(loop_end or len(x)) if loop else None, group=group, use=use, note=note,
             lufs=round(lufs(y), 1), truePeakDb=round(20 * np.log10(true_peak(y) + 1e-12), 2))
    os.makedirs(WORK + '/manifest', exist_ok=True)
    json.dump(m, open(f'{WORK}/manifest/{name}.json', 'w'), indent=1)
    print(f"{name:26s} {m['seconds']:7.2f}s  {m['lufs']:6.1f} LUFS  {m['truePeakDb']:6.2f} dBTP", flush=True)
