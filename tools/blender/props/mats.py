"""Prop material table + palette. Pure python: used by the PIL texture scripts, the Blender generator and materials.json."""
import colorsys
# ---- palette: 16x16 cells in T_props_palette.png, each cell is a vertical gradient (v up = lighter) ----
PAL = dict(
 white='F3EEE4', cream='EAD9B4', bone='D9CBB0', black='17171B', charcoal='303138', grey='85868C', lightgrey='C2C4C8', steel='9AA3AD',
 red='D5322A', darkred='861B1F', orange='EE7A24', amber='F4A321', yellow='F6C62A', mustard='DB9E1B', gold='C8963C', brass='B88A3E',
 green='3BA24E', darkgreen='1D5637', leaf='4A8B3A', olive='7C8433', lime='A6CE39', mint='8AD2B4', teal='1B9C97', darkteal='125B5E',
 sky='5DBBE6', blue='2963C5', navy='1C2B57', denim='46648F', purple='6F43AF', lilac='B498DD', pink='F088AF', magenta='D63680',
 brown='6A4025', tan='B78858', peach='F2B48C', terracotta='BC5B3A', burgundy='5E1A2B', sand='CFB88C', stone='8F8A80', soil='3A2A20',
 skin='E3AC84', bread='CF8B3F', cheese='F8BC3A', patty='4F2C1B', lettuce='76B63E', tomato='CC3322', copper='B5683C', gunmetal='474C55',
 seagreen='2F7F6B', coral='F2695C', plum='4A2454', ivory='FBF3DA', rust='8A4522', concrete='9B988F', blanket='7FA6C9', wine='7C2338',
)
PAL_N = 16
def pal_uv(col, t):
    i = list(PAL).index(col); cx, cy = i % PAL_N, i // PAL_N
    return ((cx + .5) / PAL_N, 1 - (cy + 1) / PAL_N + (0.12 + 0.76 * min(1, max(0, t))) / PAL_N)
def rgb(h): return tuple(int(h[i:i+2], 16) for i in (0, 2, 4))
def grad(h, t):
    """Hue-shifted vertical gradient: cool/dark at the bottom, warm/light on top."""
    r, g, b = [c / 255 for c in rgb(h)]; hh, l, s = colorsys.rgb_to_hls(r, g, b)
    k = .84 + .22 * t; l = min(.97, l * k); s = min(1, s * (1.08 - .08 * t))
    return tuple(int(round(c * 255)) for c in colorsys.hls_to_rgb(hh, l, s))

def M(color='FFFFFF', metallic=0.0, smooth=0.4, tex=None, normal=None, ns=1.0, tile=1.0, emi=None, alpha=1.0, two=False, detail=0.5, ms=None, cutout=False):
    return dict(baseColor=color, metallic=metallic, smoothness=smooth, baseMap=tex, normalMap=normal, normalScale=ns, metallicSmoothnessMap=ms, tiling=tile,
                emission=emi, alpha=alpha, surface='transparent' if alpha < 1 else ('cutout' if cutout else 'opaque'), doubleSided=two, detail=detail)
def T(tex, color='FFFFFF', smooth=.4, tile=1.0, ns=1.0, metallic=0.0, ms=True, detail=0.0, two=False):
    return M(color, metallic, smooth, f'T_{tex}_A.jpg', f'T_{tex}_N.jpg', ns, tile, detail=detail, ms=f'T_{tex}_MS.png' if ms else None, two=two)
P = 'T_props_palette.png'
MATS = dict(
 # palette atlas, one material per surface class
 mat_pal_plastic=M(tex=P, smooth=.58), mat_pal_gloss=M(tex=P, smooth=.86, detail=.35), mat_pal_matte=M(tex=P, smooth=.22), mat_pal_leaf=M(tex=P, smooth=.4, two=True), mat_pal_metal=M(tex=P, metallic=1.0, smooth=.68, detail=.8),
 # tiling (UV0 in metres x tiling)
 mat_wood_light=T('wood_light', smooth=.45, tile=1.0), mat_wood_mid=T('wood_mid', smooth=.5, tile=1.0), mat_wood_dark=T('wood_dark', smooth=.45, tile=1.0), mat_wood_raw=T('wood_raw', smooth=.25, tile=.8),
 mat_wood_painted=M('EFE7D8', 0, .42, None, 'T_wood_light_N.jpg', .8, 1.0, ms='T_wood_light_MS.png', detail=0), mat_steel=T('steel', smooth=.62, tile=1.0, metallic=1.0), mat_steel_dark=T('steel', '6B7078', smooth=.55, tile=1.0, metallic=1.0),
 mat_rust_metal=T('rust', smooth=.3, tile=.7, metallic=.35), mat_paint_worn=T('paintworn', 'FFFFFF', smooth=.4, tile=.6), mat_paint_worn_green=T('paintworn', '7FA08A', smooth=.4, tile=.6), mat_paint_worn_blue=T('paintworn', '7E9AB8', smooth=.4, tile=.6),
 mat_carton=T('cardboard', smooth=.12, tile=1.2), mat_marble=T('marble', smooth=.8, tile=.6), mat_concrete_block=T('concrete', 'CFCAC0', smooth=.2, tile=.5), mat_rock=T('rock', 'D8D0C4', smooth=.15, tile=.7),
 mat_angel_stone=T('concrete', 'E7DECB', smooth=.3, tile=.8), mat_porcelain=M('F4EEE6', smooth=.88, detail=.4),
 mat_leather_red=T('leather', 'C23B34', smooth=.55, tile=2.0), mat_leather_black=T('leather', '3A3A40', smooth=.5, tile=2.0), mat_leather_tan=T('leather', 'A8693D', smooth=.5, tile=2.0), mat_leather_teal=T('leather', '2F9A93', smooth=.55, tile=2.0),
 mat_denim=T('denim', smooth=.1, tile=2.5), mat_plaid=T('plaid', smooth=.1, tile=2.0),
 **{f'mat_fabric_{n}': T('weave', c, smooth=.1, tile=3.0) for n, c in dict(red='C8362F', navy='2B3C6B', cream='EADCC0', grey='8D9098', mustard='D79E2B', teal='2A938E', pink='E88FAF', black='26262C', green='4C8A55', white='F4F1EA', lilac='A994CF', orange='E0793A').items()},
 **{f'mat_knit_{n}': T('knit', c, smooth=.08, tile=2.5) for n, c in dict(orange='DB6F33', cream='EFE3CB', blue='4A78B0', green='5C8F63').items()},
 **{f'mat_plush_{n}': T('fleece', c, smooth=.04, tile=2.5, ns=1.4) for n, c in dict(yellow='E9AC1F', cream='F3E3C0', brown='7A4E30', blue='4F93D0', pink='EE8FB5', white='F5F1EA', green='6DB866', purple='8A63BF', grey='9A9DA6').items()},
 **{f'mat_drape_{n}': T('velvet', c, smooth=.18, tile=1.2, two=True) for n, c in dict(red='A81E24', blue='24407E', purple='5A2F7A', black='232328').items()},
 mat_foil_strip=M('D9A628', 1.0, .8),
 mat_pane=M('DCEBEF', smooth=.95, alpha=.18, detail=.3), mat_glass_tint=M('2A3B42', smooth=.95, alpha=.45, detail=.3), mat_plastic_clear=M('F2F6F8', smooth=.85, alpha=.28, detail=.5), mat_liquid=M('5A2E16', smooth=.95, alpha=.9),
 mat_prints=M(tex='T_props_prints.png', smooth=.42, detail=.5), mat_prints_gloss=M(tex='T_props_prints.png', smooth=.8, detail=.35), mat_print_paper=M(tex='T_props_prints.png', smooth=.08, two=True, detail=0),
 # emissive; "emission" is linear colour * intensity (HDR). Scale by zone power.
 emi_white=M('F4F6FF', smooth=.5, emi=[3.0, 3.1, 3.3]), emi_warm=M('FFE2B0', smooth=.5, emi=[4.2, 2.7, 1.35]), emi_red=M('FF3A2A', smooth=.6, emi=[4.0, .22, .12]), emi_green=M('4DFF88', smooth=.6, emi=[.25, 3.0, .8]),
 emi_blue=M('58A8FF', smooth=.6, emi=[.3, 1.3, 4.0]), emi_pink=M('FF62B4', smooth=.6, emi=[4.0, .5, 2.0]), emi_yellow=M('FFD23A', smooth=.6, emi=[4.0, 2.4, .25]), emi_candle=M('FFC86A', smooth=.4, emi=[7.0, 3.0, .7]),
 emi_prints=M(tex='T_props_emi.png', smooth=.7, emi=[1.8, 1.8, 1.8], detail=.3), emi_screen=M(tex='T_props_emi.png', smooth=.85, emi=[1.6, 1.6, 1.6], detail=.3),
)
