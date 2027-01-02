"""SMILE AT MERRYFIELD - the one melody every cue is made of.

The seven-note SMILE motif falls and rises like a smile (E C A G | A C D). Three times it climbs by a third;
the fourth phrase carries the single WRONG NOTE, D flat, over a borrowed iv minor. FROWN is the same motif
upside down. Cues that heal replace D flat by D (healed=True). In MOM the wrong note has become the home key.
Beats are quarter notes, pitches are MIDI in F major.
"""
from itertools import product

NAMES = ['C', 'Db', 'D', 'Eb', 'E', 'F', 'Gb', 'G', 'Ab', 'A', 'Bb', 'B']

# beat, length, pitch
A6 = [(0, 1.5, 76), (1.5, .5, 72), (2, 1, 69), (3, 1, 67), (4, 1.5, 69), (5.5, .5, 72), (6, 2, 74),        # Smile! 'cause you're at Mer-ry-field
      (8, 1.5, 77), (9.5, .5, 74), (10, 1, 70), (11, 1, 69), (12, 1.5, 70), (13.5, .5, 74), (14, 2, 76),   # Stay! for just a lit-tle while
      (16, 1.5, 79), (17.5, .5, 76), (18, 1, 72), (19, 1, 71), (20, 1.5, 72), (21.5, .5, 76), (22, 2, 78)]  # Look! they're all a-look-ing now
END1 = [(24, 1.5, 81), (25.5, .5, 79), (26, 1.5, 77), (27.5, .5, 73), (28, 3, 72)]                          # when you smi-le for me
END2 = [(24, 1.5, 81), (25.5, .5, 79), (26, 1.5, 77), (27.5, .5, 73), (28, 1.5, 72), (29.5, .5, 76), (30, 2, 77)]
BR = [(0, 3, 74), (3, .5, 72), (3.5, .5, 74), (4, 2, 77), (6, 2, 73),      # Don't you move, | sweet-heart
      (8, 3, 72), (11, .5, 71), (11.5, .5, 72), (12, 2, 74), (14, 2, 71),  # don't you blink, | sweet-heart
      (16, 3, 70), (19, .5, 69), (19.5, .5, 70), (20, 1.5, 74), (21.5, .5, 76), (22, 1, 77), (23, 1, 79),
      (24, 3, 81), (27, 1, 78), (28, 2, 79), (30, 1, 74)]

F_, G_, A_, Bb_, C_, D_, Eb_, Ab_, Db_ = 5, 7, 9, 10, 0, 2, 3, 8, 1
# beat, length, root pc, quality
_a = [(0, 4, F_, 'maj9'), (4, 4, D_, 'm9'), (8, 4, G_, 'm9'), (12, 4, C_, '13'), (16, 4, A_, 'm9'), (20, 4, D_, '9')]
CH_A1 = _a + [(24, 2, G_, 'm9'), (26, 2, Bb_, 'm6'), (28, 2, F_, '69'), (30, 2, C_, '9sus')]
CH_A2 = _a + [(24, 2, G_, 'm9'), (26, 2, Bb_, 'm6'), (28, 4, F_, '69')]
CH_B = [(0, 4, Bb_, 'maj9'), (4, 4, Eb_, '9'), (8, 4, A_, 'm7'), (12, 4, Ab_, 'dim7'), (16, 4, G_, 'm9'), (20, 4, C_, '9sus'),
        (24, 2, A_, 'm7'), (26, 2, D_, '7b9'), (28, 2, G_, 'm9'), (30, 2, C_, '13')]


def shift(ev, b):
    return [(e[0] + b, *e[1:]) for e in ev]


def heal(mel):
    return [(b, d, 74 if m == 73 else m) for b, d, m in mel]


def heal_ch(ch):
    return [(b, d, G_, '9sus') if (r, q) == (Bb_, 'm6') else (b, d, r, q) for b, d, r, q in ch]


def melody(healed=False):
    m = A6 + END1 + shift(A6 + END2, 32) + shift(BR, 64) + shift(A6 + END2, 96)
    return heal(m) if healed else m


def chords(healed=False):
    c = CH_A1 + shift(CH_A2, 32) + shift(CH_B, 64) + shift(CH_A2, 96)
    return heal_ch(c) if healed else c


SMILE = A6[:7]
FROWN = [(0, 1.5, 69), (1.5, .5, 72), (2, 1, 76), (3, 1, 77), (4, 1.5, 76), (5.5, .5, 72), (6, 2, 71)]  # A C E F E C B

# comping sets are rootless; the bass owns the root
SETS = {'maj9': (4, 7, 11, 14), 'maj7': (4, 7, 11, 12), '69': (4, 9, 14, 7), 'm9': (3, 7, 10, 14), 'm7': (3, 7, 10, 12), 'm6': (3, 7, 9, 12),
        '13': (10, 4, 9, 14), '9': (10, 4, 14, 7), '7b9': (10, 4, 13, 7), 'dim7': (0, 3, 6, 9), '9sus': (5, 10, 14, 7), 'maj': (0, 4, 7), 'm': (0, 3, 7),
        'add9': (0, 4, 7, 14), 'madd9': (0, 3, 7, 14), 'sus2': (0, 2, 7), 'sus4': (0, 5, 7), '7': (10, 4, 7, 12), '5': (0, 7, 12), '7#9': (4, 10, 15, 7)}


def voice_chords(ch, lo=53, hi=72, tr=0, n=4):
    """Voice-led voicings: [(beat, len, root_midi_pc, [pitches])]."""
    out, prev = [], None
    for b, d, r, q in ch:
        pcs = sorted({(r + tr + i) % 12 for i in SETS[q][:n]})
        opts = [[p for p in range(lo, hi + 1) if p % 12 == c] for c in pcs]
        best, bs = None, 1e9
        for v in product(*opts):
            v = sorted(v)
            gaps = [y - x for x, y in zip(v, v[1:])]
            if min(gaps, default=3) < 1 or max(gaps, default=0) > 9:
                continue
            s = abs(sum(v) / len(v) - (lo + hi) / 2) * .5 + sum(3 for g in gaps if g == 1) + (4 if gaps and gaps[0] < 3 and v[0] < 56 else 0)
            s += sum(5 for i in range(len(v)) for j in range(i + 1, len(v)) if v[j] - v[i] == 13)
            if prev:
                s += sum(min(abs(x - y) for y in prev) for x in v) + .7 * abs(v[-1] - prev[-1])
            if s < bs:
                best, bs = v, s
        prev = best
        out.append((b, d, (r + tr) % 12, best))
    return out


def near(pc, ref):
    """Pitch with class pc closest to ref."""
    return min((ref + i for i in range(-6, 7)), key=lambda p: ((p - pc) % 12 != 0, abs(p - ref)))


def to_minor(m, tonic=9):
    """Bend a pitch of F major into the parallel dark mode (F minor, flat 2 instead of 2)."""
    pc = (m - 5) % 12
    return m + {4: -1, 9: -1, 11: -1, 2: -1}.get(pc, 0)


def name(m):
    return f"{NAMES[m % 12]}{m // 12 - 1}"
