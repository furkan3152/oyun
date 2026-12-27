"""The post chain of URP 17.7 (UberPost, LutBuilderHdr, Neutral) in numpy, in its order: fog, bloom, vignette, exposure, white balance, contrast, filter, split toning, saturation, Neutral, grain.
Feeds a linear frame through the very numbers lighting.json gives the engine. Ported by reading com.unity.render-pipelines.universal/core 17.7.0; bloom is a blur pyramid of the same shape, not the same kernel."""
import numpy as np
from PIL import Image
from field import lin, srgb
LUM = np.array([.2126729, .7151522, .0721750], np.float32)
L2LMS = np.array([[3.90405e-1, 5.49941e-1, 8.92632e-3], [7.08416e-2, 9.63172e-1, 1.35775e-3], [2.31082e-2, 1.28021e-1, 9.36245e-1]]); LMS2L = np.array([[2.85847, -1.62879, -2.48910e-2], [-2.10182e-1, 1.15820, 3.24281e-4], [-4.18120e-2, -1.18169e-1, 1.06867]])
def logc(x): return .244161 * np.log10(np.maximum(5.555556 * x + .047996, 1e-9)) + .386036
def unlogc(x): return (10 ** ((x - .386036) / .244161) - .047996) / 5.555556
def balance(temp, tint):
    """ColorUtils.ColorBalanceToLMSCoeffs"""
    t1, t2 = temp / 65, tint / 65; x = .31271 - t1 * (.1 if t1 < 0 else .05); y = 2.87 * x - 3 * x * x - .27509507 + t2 * .05; X, Y, Z = x / y, 1., (1 - x - y) / y
    w2 = np.array([.7328 * X + .4296 * Y - .1624 * Z, -.7036 * X + 1.6975 * Y + .0061 * Z, .0030 * X + .0136 * Y + .9834 * Z]); return np.array([.949237, 1.03542, 1.08728]) / w2
def soft(b, s): return np.where(s >= .5, np.sqrt(b) * (2 * s - 1) + 2 * b * (1 - s), 2 * b * s + b * b * (1 - 2 * s))
def neutral(x):
    a, b, c, d, e, f, w = .2, .29, .24, .272, .02, .3, 5.3; g = lambda v: (v * (a * v + c * b) + d * e) / (v * (a * v + b) + d * f) - e / f; k = 1 / g(w); return np.maximum(g(np.maximum(x, 0) * k), 0) * k
def blur(im, r):
    h, w = im.shape[:2]; k = max(1, int(r / 2)); H, W = max(2, h // k), max(2, w // k); q = np.stack([np.asarray(Image.fromarray(im[..., i].astype(np.float32)).resize((W, H), Image.BOX)) for i in range(3)], -1); n = max(1, int(round(r / k))); ker = np.exp(-.5 * (np.arange(-3 * n, 3 * n + 1) / max(n, 1)) ** 2); ker /= ker.sum(); p = 3 * n
    for ax in (0, 1): q = np.apply_along_axis(lambda v: np.convolve(np.pad(v, p, 'edge'), ker, 'valid'), ax, q)
    return np.stack([np.asarray(Image.fromarray(q[..., i].astype(np.float32)).resize((w, h), Image.BILINEAR)) for i in range(3)], -1)
def bloom(im, inten, thr=1.1, scatter=.62):
    if inten <= 0: return im
    t = ((thr + .055) / 1.055) ** 2.4; kn = t / 2; b = im.max(-1, keepdims=True); s = np.clip(b - t + kn, 0, 2 * kn); m = np.maximum(b - t, s * s / (4 * kn + 1e-4)) / np.maximum(b, 1e-4); x = np.minimum(im, 60) * m; sc = .05 + .9 * scatter; h = im.shape[0]; up = None; R = [h * v for v in (.004, .008, .016, .032, .064, .128)]
    M = [blur(x, max(r, .8)) for r in R]; up = M[-1]
    for q in M[-2::-1]: up = q * (1 - sc) + up * sc
    return im + up * inten
def grade(im, p, trim=0., grain=True, seed=1):
    """im: linear, top down. p: a `post` block of lighting.json. Returns sRGB 0..1"""
    h, w = im.shape[:2]; x = bloom(im.astype(np.float32), p['bloomIntensity'], p.get('bloomThreshold', 1.1), p.get('bloomScatter', .62)); u, v = np.meshgrid((np.arange(w) + .5) / w - .5, (np.arange(h) + .5) / h - .5); k = p['vignette'] * 3; x = x * np.power(np.clip(1 - (u * k) ** 2 - (v * k) ** 2, 0, 1), p.get('vignetteSmoothness', .4) * 5)[..., None]
    x = x * 2 ** (p['postExposure'] + trim); x = (x @ L2LMS.T.astype(np.float32) * balance(p['temperature'], p['tint'])) @ LMS2L.T; x = unlogc((logc(np.maximum(x, 0)) - .4135884) * (1 + p['contrast'] / 100) + .4135884); x = np.maximum(x * lin(p['colorFilter']), 0)
    g = np.power(x, 1 / 2.2); l = np.clip(np.clip(g, 0, 1) @ LUM + p['splitBalance'] / 100, 0, 1)[..., None]; hx = lambda c: np.array([int(c[i:i + 2], 16) / 255 for i in (1, 3, 5)]); g = soft(g, .5 + (hx(p['splitShadows']) - .5) * (1 - l)); g = np.maximum(soft(g, .5 + (hx(p['splitHighlights']) - .5) * l), 0); x = np.power(g, 2.2)
    l = (x @ LUM)[..., None]; x = np.maximum(l + (x - l) * (1 + p['saturation'] / 100), 0); x = np.clip(neutral(x), 0, 1); y = srgb(x)
    if grain and p['grain'] > 0:
        n = np.random.default_rng(seed).normal(0, .28, (h, w, 1)); lum = (x @ LUM)[..., None]; a = 1 + (1 - np.sqrt(lum) - 1) * p.get('grainResponse', .8); y = np.clip(y + y * n * p['grain'] * a, 0, 1)
    return y
def fog(im, depth, hexc, density): f = np.exp(-(depth * density) ** 2)[..., None]; return im * f + lin(hexc) * (1 - f)
def save(y, path): Image.fromarray((np.clip(y, 0, 1) * 255 + .5).astype(np.uint8)).save(path)
def measure(y):
    """what the eye gets: share of black, of near-black, median, brightest tenth, mean chroma"""
    l = y @ LUM; return dict(black=round(float((l < .025).mean()), 3), dark=round(float((l < .12).mean()), 3), median=round(float(np.median(l)), 3), top=round(float(np.percentile(l, 95)), 3), white=round(float((l > .97).mean()), 3))
if __name__ == '__main__':
    from design import S
    for k, s in S.items():
        r = np.array([.002, .01, .03, .1, .18, .5, 1, 3])[None, :, None] * np.ones((4, 1, 3)); y = grade(r, s['post'], grain=False); print(f'{k:16s}', np.round(y[1, :, 1], 3))
