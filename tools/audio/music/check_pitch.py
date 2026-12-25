"""Is the tune really there and in tune?  For every melody note of a mix: cents error of the strongest partial near the
target and its prominence over the neighbouring semitones."""
import numpy as np

from dsp import SR, mtof


def check(x, notes, t, tr=0, octv=0):
    """notes in beats, t(beat)->seconds. Returns (median cents, worst cents, share of notes that are a clear local peak)."""
    m = x.mean(1)
    err, ok = [], []
    for b, d, p, *_ in notes:
        a, z = t(b) + .04, t(b + d)
        s = m[int(a * SR):int(z * SR)]
        if len(s) < 3000:
            continue
        N = 1 << 18
        S = np.abs(np.fft.rfft(s * np.hanning(len(s)), N))
        f = mtof(p + tr + octv)
        at = lambda c: S[int(round(f * 2 ** (c / 1200) * N / SR))]
        g = np.arange(-60, 61, 2)
        v = np.array([at(c) for c in g])
        err.append(g[v.argmax()])
        ok.append(v.max() > 2 * max(at(-100), at(100)))
    err = np.array(err)
    return float(np.median(err)), int(np.abs(err).max()), float(np.mean(ok))
