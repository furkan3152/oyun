"""Look at the music: analyze.py name [name...]  ->  <WORK>/img/<name>.png and a table of numbers.
Panels: waveform, log spectrogram, chroma with bar lines, 1/3-octave balance vs pink, loop seam."""
import glob
import json
import os
import sys

import matplotlib
import numpy as np
import soundfile as sf

matplotlib.use('Agg')
import matplotlib.pyplot as plt  # noqa: E402

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
sys.dont_write_bytecode = True
from dsp import SR, kweight, lufs, true_peak  # noqa: E402
from seq import OUT, WORK  # noqa: E402
from theme import NAMES  # noqa: E402


def stft(x, W=8192, hop=None):
    hop = hop or max(1024, len(x) // 1600)
    w = np.hanning(W)
    f = np.arange(0, max(1, len(x) - W), hop)
    return np.stack([np.abs(np.fft.rfft(x[i:i + W] * w)) for i in f], 1), hop


def logspec(x, bins=300):
    S, hop = stft(x)
    fr = np.fft.rfftfreq(8192, 1 / SR)
    e = np.geomspace(30, 20000, bins + 1)
    ix = np.searchsorted(fr, e)
    L = np.stack([S[a:max(b, a + 1)].max(0) for a, b in zip(ix, ix[1:])])
    return 20 * np.log10(L / L.max() + 1e-6), hop, e


def chroma(x):
    W = 16384
    S, hop = stft(x, W)
    fr = np.fft.rfftfreq(W, 1 / SR)
    ok = (fr > 65) & (fr < 2500)
    p = 69 + 12 * np.log2(np.maximum(fr, 1) / 440)
    near = np.abs(p - np.round(p)) < .30
    C = np.zeros((12, S.shape[1]))
    for c in range(12):
        C[c] = (S[ok & near & (np.round(p) % 12 == c)] ** 2).sum(0)
    C = np.sqrt(C)
    return C / (C.max(0) + 1e-9), hop, W


def bands(x):
    P = np.zeros(1 << 15)
    W = 1 << 16
    w = np.hanning(W)
    for i in range(0, max(1, len(x) - W), W // 2):
        s = x[i:i + W]
        s = np.pad(s, (0, W - len(s)))
        P += np.abs(np.fft.rfft(s * w))[1:] ** 2
    fr = np.fft.rfftfreq(W, 1 / SR)[1:]
    c = 1000 * 2.0 ** (np.arange(-15, 13) / 3)
    v = np.array([P[(fr >= f / 2 ** (1 / 6)) & (fr < f * 2 ** (1 / 6))].sum() for f in c])
    d = 10 * np.log10(v + 1e-12)
    return c, d - d[(c > 200) & (c < 4000)].mean()


def seam(x):
    """Discontinuity at the loop point against the same statistic everywhere else (second difference, z ratio)."""
    y = np.concatenate([x[-SR:], x[:SR]])
    d = np.abs(np.diff(y, 2, axis=0)).max(1)
    at = d[SR - 6:SR + 4].max()
    rms = lambda z: 10 * np.log10((z ** 2).mean() + 1e-12)
    return at / (np.percentile(d, 99.5) + 1e-9), rms(x[:SR // 10]) - rms(x[-SR // 10:])


def main(names):
    os.makedirs(WORK + '/img', exist_ok=True)
    for n in names:
        if n.endswith('+'):  # 'Chase+' = all stems of the group together, as in the game at full intensity
            fs = sorted(glob.glob(f'{OUT}/{n[:-1]}_*.ogg'))
            x = sum(sf.read(f)[0] for f in fs)
        else:
            fs = [f'{OUT}/{n}.ogg']
            x, sr = sf.read(fs[0])
            assert sr == SR
        src = os.path.basename(fs[0])[:-4]
        info = json.load(open(f'{WORK}/manifest/{src}.json')) if os.path.exists(f'{WORK}/manifest/{src}.json') else {}
        m = x.mean(1)
        fig = plt.figure(figsize=(16, 11))
        gs = fig.add_gridspec(4, 3, height_ratios=[.6, 1.5, 1.5, 1.2])
        T = len(m) / SR
        ax = fig.add_subplot(gs[0, :])
        q = max(1, len(m) // 4000)
        z = m[:len(m) // q * q].reshape(-1, q)
        t = np.arange(len(z)) * q / SR
        ax.fill_between(t, z.min(1), z.max(1), lw=0)
        ax.set_xlim(0, T); ax.set_ylim(-1, 1)
        ax.set_title(f"{n}   {lufs(x):.1f} LUFS   TP {20 * np.log10(true_peak(x)):.2f} dB   L/R corr {np.corrcoef(x.T)[0, 1]:.2f}   {T:.2f}s")
        L, hop, e = logspec(m)
        ax = fig.add_subplot(gs[1, :])
        ax.pcolormesh(np.arange(L.shape[1]) * hop / SR, e[:-1], L, vmin=-75, vmax=0, cmap='magma', shading='auto', rasterized=True)
        ax.set_yscale('log'); ax.set_xlim(0, T)
        C, hop, W = chroma(m)
        ax = fig.add_subplot(gs[2, :])
        ax.pcolormesh((np.arange(C.shape[1]) * hop + W / 2) / SR, np.arange(12), C, cmap='viridis', shading='auto', rasterized=True)
        ax.set_yticks(range(12), NAMES); ax.set_xlim(0, T)
        if info.get('bpm') and info.get('bars'):
            bl = info['beatsPerBar'] * 60 / info['bpm']
            for i in range(0, int(info['bars']) + 1, 4):
                ax.axvline(i * bl, color='w', lw=.6 if i % 8 else 1.4, alpha=.6)
        c, d = bands(m)
        ax = fig.add_subplot(gs[3, 0])
        ax.semilogx(c, d, 'o-'); ax.axhline(0, color='gray'); ax.set_ylim(-36, 14); ax.set_xticks([40, 100, 250, 500, 1000, 2500, 6000, 12000], ['40', '100', '250', '500', '1k', '2.5k', '6k', '12k'])
        ax.plot([40, 1000, 12500], [0, 0, -14], '--', color='orange'); ax.set_title('1/3 oct vs pink (dashed: typical record)'); ax.grid(alpha=.3)
        ax = fig.add_subplot(gs[3, 1])
        k = 1200
        ax.plot(np.arange(-k, k) / SR * 1000, np.concatenate([x[-k:], x[:k]])); ax.axvline(0, color='r', lw=.7)
        zr, dl = seam(x)
        ax.set_title(f'loop seam  click ratio {zr:.2f}  level step {dl:+.1f} dB')
        ax = fig.add_subplot(gs[3, 2])
        k2 = kweight(x) ** 2
        w = int(3 * SR) if T > 8 else int(.4 * SR)
        cs = np.concatenate([[0], np.cumsum(k2.sum(1))])
        s = np.arange(0, max(1, len(cs) - w - 1), SR // 4)
        ax.plot(s / SR, -.691 + 10 * np.log10((cs[np.minimum(s + w, len(cs) - 1)] - cs[s]) / w + 1e-9)); ax.set_ylim(-45, -5); ax.grid(alpha=.3); ax.set_title('short-term LUFS')
        fig.tight_layout()
        fig.savefig(f'{WORK}/img/{n}.png', dpi=75)
        plt.close(fig)
        b = lambda a, z: d[(c >= a) & (c < z)].mean()
        print(f"{n:26s} {T:7.2f}s {lufs(x):6.1f}LUFS TP{20 * np.log10(true_peak(x)):6.2f} corr{np.corrcoef(x.T)[0, 1]:5.2f} | sub{b(30, 60):6.1f} bass{b(60, 160):6.1f} mud{b(160, 420):6.1f} mid{b(420, 2000):6.1f} pres{b(2000, 6000):6.1f} air{b(6000, 14000):6.1f} | seam{zr:5.2f} {dl:+5.1f}dB", flush=True)


if __name__ == '__main__':
    main(sys.argv[1:])
