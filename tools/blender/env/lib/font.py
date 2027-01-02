"""Original rounded stroke lettering ("Merryfield Round") + outlines from system fonts. Returns shapely polygons / skeleton polylines."""
import math, functools
from shapely.geometry import LineString, Polygon, MultiLineString
from shapely.ops import unary_union
from shapely import affinity
from .geo import arcpts, polys
def a(cx, cy, rx, ry, a0, a1, n=14): return [(cx + rx * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cy + ry * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]
# glyph: (width, [polylines]) cap height 1, stroke centre lines inset later
def G():
    g = {}; W = .62
    g['A'] = (.74, [[(0, 0), (.37, 1), (.74, 0)], [(.13, .33), (.61, .33)]])
    g['B'] = (W, [[(0, 0), (0, 1), (.32, 1)] + a(.32, .76, .24, .24, 90, -90) + [(0, .52)], [(.32, .52)] + a(.34, .26, .28, .26, 90, -90) + [(0, 0)]])
    g['C'] = (.7, [a(.4, .5, .4, .5, 48, 312, 24)])
    g['D'] = (.68, [[(0, 0), (0, 1), (.2, 1)] + a(.2, .5, .48, .5, 90, -90, 20) + [(0, 0)]])
    g['E'] = (.54, [[(.54, 1), (0, 1), (0, 0), (.54, 0)], [(0, .52), (.44, .52)]])
    g['F'] = (.52, [[(.52, 1), (0, 1), (0, 0)], [(0, .52), (.42, .52)]])
    g['G'] = (.76, [a(.4, .5, .4, .5, 50, 350, 24) + [(.79, .47), (.45, .47)]])
    g['H'] = (W, [[(0, 0), (0, 1)], [(W, 0), (W, 1)], [(0, .52), (W, .52)]])
    g['I'] = (0., [[(0, 0), (0, 1)]])
    g['J'] = (.46, [[(.46, 1), (.46, .26)] + a(.23, .24, .23, .24, 0, -165)])
    g['K'] = (.62, [[(0, 0), (0, 1)], [(.6, 1), (.03, .45)], [(.2, .6), (.62, 0)]])
    g['L'] = (.5, [[(0, 1), (0, 0), (.5, 0)]])
    g['M'] = (.84, [[(0, 0), (.06, 1), (.42, .3), (.78, 1), (.84, 0)]])
    g['N'] = (.64, [[(0, 0), (0, 1), (.64, 0), (.64, 1)]])
    g['O'] = (.82, [a(.41, .5, .41, .5, 0, 360, 32)])
    g['P'] = (.6, [[(0, 0), (0, 1), (.32, 1)] + a(.32, .72, .28, .28, 90, -90) + [(0, .44)]])
    g['Q'] = (.82, [a(.41, .5, .41, .5, 0, 360, 32), [(.52, .24), (.82, -.05)]])
    g['R'] = (.62, [[(0, 0), (0, 1), (.32, 1)] + a(.32, .73, .27, .27, 90, -90) + [(0, .46)], [(.28, .46), (.62, 0)]])
    g['S'] = (.58, [a(.29, .74, .27, .26, 35, 270, 16) + a(.29, .25, .29, .25, 90, -145, 16)[1:]])
    g['T'] = (.66, [[(0, 1), (.66, 1)], [(.33, 1), (.33, 0)]])
    g['U'] = (.64, [[(0, 1), (0, .32)] + a(.32, .32, .32, .32, 180, 360, 18) + [(.64, 1)]])
    g['V'] = (.7, [[(0, 1), (.35, 0), (.7, 1)]])
    g['W'] = (.98, [[(0, 1), (.24, 0), (.49, .78), (.74, 0), (.98, 1)]])
    g['X'] = (.64, [[(0, 0), (.64, 1)], [(0, 1), (.64, 0)]])
    g['Y'] = (.66, [[(0, 1), (.33, .46), (.66, 1)], [(.33, .46), (.33, 0)]])
    g['Z'] = (.6, [[(0, 1), (.6, 1), (0, 0), (.6, 0)]])
    g['0'] = (.6, [a(.3, .5, .3, .5, 0, 360, 28)]); g['1'] = (.24, [[(0, .8), (.24, 1), (.24, 0)]]); g['2'] = (.56, [a(.28, .72, .28, .28, 165, -30, 14) + [(0, 0), (.58, 0)]])
    g['3'] = (.56, [a(.26, .75, .25, .25, 150, -90, 12) + a(.27, .26, .29, .26, 90, -150, 14)[1:]]); g['4'] = (.62, [[(.46, 0), (.46, 1), (0, .3), (.62, .3)]]); g['5'] = (.56, [[(.52, 1), (.08, 1), (.04, .56)] + a(.26, .31, .3, .31, 125, -150, 16)])
    g['6'] = (.58, [[(.46, 1)] + a(.32, .4, .32, .5, 130, 180, 6) + a(.29, .29, .29, .29, 180, -180, 24)]); g['7'] = (.56, [[(0, 1), (.56, 1), (.18, 0)]]); g['8'] = (.58, [a(.29, .76, .24, .24, 0, 360, 24), a(.29, .27, .29, .27, 0, 360, 24)]); g['9'] = (.58, [a(.29, .7, .29, .29, 0, 360, 24), [(.58, .7)] + a(.22, .55, .36, .55, 0, -65, 8)])
    g['!'] = (0., [[(0, 1), (0, .36)], [(0, .02), (0, .0)]]); g["'"] = (0., [[(0, 1), (0, .8)]]); g['.'] = (0., [[(0, .02), (0, 0)]]); g[','] = (0.04, [[(.04, .02), (0, -.14)]]); g['-'] = (.34, [[(0, .48), (.34, .48)]]); g['&'] = (.74, [[(.74, 0), (.12, .74)] + a(.28, .82, .18, .18, 200, -30, 12) + [(.1, .42)] + a(.28, .24, .28, .24, 140, 330, 14) + [(.72, .44)]])
    g[':'] = (0., [[(0, .62), (0, .6)], [(0, .1), (0, .08)]]); g['/'] = (.4, [[(0, 0), (.4, 1)]]); g['%'] = (.7, [[(.08, 0), (.62, 1)], a(.14, .82, .14, .18, 0, 360, 16), a(.56, .18, .14, .18, 0, 360, 16)]); g['$'] = (.58, g['S'][1] + [[(.29, 1.12), (.29, -.12)]]); g['?'] = (.52, [a(.26, .74, .26, .26, 170, -60, 14) + [(.26, .36)], [(.26, .02), (.26, 0)]])
    return g
GL = G()
def skeleton(txt, h=1., gap=.3, slant=0., arch=0., wide=1., jump=0.):
    """list of polylines, centred on x=0, baseline y=0. arch>0 raises the middle (smile<0); jump alternates letters"""
    x = 0; out = []
    for i, c in enumerate(txt.upper()):
        if c == ' ': x += .42 * wide + gap * .4; continue
        w, ls = GL[c]; dy = jump * (1 if i % 2 else -1)
        out += [[(x + px * wide + py * slant, py + dy) for px, py in l] for l in ls]; x += w * wide + gap
    W = max(x - gap, 0.); res = []
    for l in out:
        res.append([((px - W / 2) * h, (py + arch * (1 - ((px - W / 2) / max(W / 2, 1e-6)) ** 2)) * h) for px, py in l])
    return res, W * h
def text(txt, h=1., weight=.2, gap=None, round=True, **k):
    """chunky polygon lettering; h = cap height including stroke"""
    gap = weight + .1 if gap is None else gap; s = h * (1 - weight); sk, W = skeleton(txt, s, gap / (1 - weight), **k); r = weight * h / 2
    g = unary_union([LineString(l if len(l) > 1 and l[0] != l[-1] or len(l) > 2 else l).buffer(r, quad_segs=5, cap_style=1 if round else 3, join_style=1 if round else 2, mitre_limit=1.6) for l in sk])
    return affinity.translate(g, 0, r).simplify(h * .004), W + 2 * r
FONTS = dict(serif='Bitstream Charter:bold:italic', sans='Inter Display:black', sansb='Inter:bold', mono='JetBrains Mono:bold')
@functools.lru_cache(None)
def fontfile(k):
    import subprocess
    pat = {'serif': 'Caladea:bold:italic', 'sans': 'Inter Display:style=Black', 'sansb': 'Inter:style=Bold', 'mono': 'JetBrains Mono:style=Bold'}[k]
    f, i = subprocess.check_output(['fc-match', '-f', '%{file}|%{index}', pat], text=True).split('|'); return f, int(i)
@functools.lru_cache(None)
def _tt(k):
    from fontTools.ttLib import TTFont, TTCollection
    f, i = fontfile(k); t = TTFont(f, fontNumber=i & 0xffff if f.endswith('.ttc') else -1); return t, t.getGlyphSet(), t.getBestCmap(), t['head'].unitsPerEm
def outline(txt, h=1., font='sans', track=0., flat=6):
    from fontTools.pens.recordingPen import DecomposingRecordingPen
    t, gs, cm, em = _tt(font); cap = getattr(t['OS/2'], 'sCapHeight', 0) or em * .7; s = h / cap; x = 0; res = []
    for c in txt:
        gn = cm.get(ord(c), '.notdef'); pen = DecomposingRecordingPen(gs); gs[gn].draw(pen); cur = None; cs = []
        for op, ar in pen.value:
            if op == 'moveTo': cur = [ar[0]]
            elif op == 'lineTo': cur.append(ar[0])
            elif op == 'qCurveTo':
                pts = list(ar); p0 = cur[-1]
                if pts[-1] is None: pts = pts[:-1] + [pts[0]]
                for i in range(len(pts) - 1):
                    c1 = pts[i]; p1 = pts[i + 1] if i == len(pts) - 2 else ((pts[i][0] + pts[i + 1][0]) / 2, (pts[i][1] + pts[i + 1][1]) / 2)
                    for q in range(1, flat + 1): u = q / flat; cur.append(((1 - u) ** 2 * p0[0] + 2 * u * (1 - u) * c1[0] + u * u * p1[0], (1 - u) ** 2 * p0[1] + 2 * u * (1 - u) * c1[1] + u * u * p1[1]))
                    p0 = p1
            elif op == 'curveTo':
                p0, (c1, c2, p1) = cur[-1], ar
                for q in range(1, flat + 1): u = q / flat; cur.append(tuple((1 - u) ** 3 * p0[i] + 3 * u * (1 - u) ** 2 * c1[i] + 3 * u * u * (1 - u) * c2[i] + u ** 3 * p1[i] for i in (0, 1)))
            elif op in ('closePath', 'endPath') and cur and len(cur) > 2: cs.append(Polygon(cur).buffer(0)); cur = None
        g = None
        for p in sorted(cs, key=lambda p: -p.area): g = p if g is None else g.symmetric_difference(p)
        if g is not None: res.append(affinity.translate(affinity.scale(g, s, s, origin=(0, 0)), x, 0))
        x += gs[gn].width * s + track * h
    x -= track * h; return affinity.translate(unary_union(res), -x / 2, 0).simplify(h * .003), x
