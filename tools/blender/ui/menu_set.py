"""The picture behind the main menu: Bellamy's window at night, seen from the street of the mall, with the building's own surfaces.
/opt/bl/bin/python menu_set.py OUT [--w 3360] [--spp 48] [--set a|b|c|d] [--crop x0,x1,y0,y1] [--thr 2] [--look]
Picture space ("P"): 2520 x 1080, the 16:9 screen shows 300..2220. The camera stands at x = 0 and looks straight at the wall, the picture is shifted to the right:
the front stays flat, so everything the menu lays over it is a rectangle.
Light comes out in layers that add up: base (what always burns), far (the lamp at the end of the passage), odd and even (the lamps over the plinths). menu_pack.py makes the files of the game.
Sets: a = seven look at the empty eighth, b = the same seven look at you, c = the others sit and number seven is gone, d.. = what stands on eight.
In the floor somebody stands on eight. Only there."""
import sys, os, json, math, random, argparse
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.normpath(HERE + '/../../..')
ap = argparse.ArgumentParser(); ap.add_argument('out'); ap.add_argument('--w', type=int, default=3360); ap.add_argument('--spp', type=int, default=48); ap.add_argument('--set', default='a'); ap.add_argument('--crop'); ap.add_argument('--thr', type=int, default=2); ap.add_argument('--look', action='store_true'); ap.add_argument('--ghost', type=int, default=0); ap.add_argument('--name')
if __name__ == '__main__': A_ = ap.parse_args(); os.makedirs(A_.out, exist_ok=True)
D, H, F, PX, HY = 6.2, 1.5, 180., 1075., 470.        # distance to the glass, eye, pixels of P per metre at the glass, the point straight ahead
XS = [1.06, 1.63, 2.25, 2.80, 3.42, 3.97, 4.60, 5.22]; HS = [.19, .31, .15, .25, .18, .33, .22, .26]; ZS = [-.62, -.80, -.58, -.86, -.64, -.82, -.60, -.70]; SILL = .35      # nobody measured this
def plan():
    q = dict(version=1, wall_thickness=.24, storeys={'G': 0}, blocks=[], holes=[], ramps=[], columns=[], anchors={}, hide={}, pose={}, props=[], open=[('x', 'x')],
             rooms=dict(m_street=dict(storey='G', rect=[-9, 0, 12, 11], style='concourse', y=0., h=4.4), m_pass=dict(storey='G', rect=[-2.0, -23, .48, 0], style='service', y=0., h=3.3), m_shop=dict(storey='G', rect=[.48, -8, 6.1, 0], style='fashion', y=0., h=4.0)),
             doors=dict(m_way=dict(storey='G', pos=[-.76, 0., 0], axis='x', w=2.2, h=3.0, kind='open'), m_end=dict(storey='G', pos=[-.76, 0., -23], axis='x', w=1.7, h=2.4, kind='exit'), m_grille=dict(storey='G', pos=[8.7, 0., 0], axis='x', w=4.4, h=3.2, kind='shutter')),
             windows=dict(w_menu=dict(storey='G', rect=[.74, 0, 5.62, 0], y0=SILL, y1=3.2)))
    return q
def px(x, y, z=0.): k = F * D / (D - z); return PX + x * k, HY + (H - y) * k       # layout -> P
def build():
    p = os.path.join(A_.out, 'menu_plan.json'); json.dump(plan(), open(p, 'w')); os.environ['ENV_LAYOUT'] = p; os.environ['ENV_CACHE'] = A_.out; sys.argv = sys.argv[:1]
    sys.path[:0] = [ROOT + '/tools/blender/env']; import bpy
    from lib import blend, mats, arch, font; mats.mat('mat_velvet_bottle', 'velvet', '#26382e', 1., 0, .4, 1.); mats.mat('mat_felt', 'velvet', '#141413', 1., 0, .3, .6); mats.mat('mat_brass_old', 'brasswork', '#8a6c3e', 1., .85, .75, .8); from lib.arch import Zone, sbox, T, RX, RY, rrect, circle, LineString, affinity, unary_union; from zones.concourse import front
    blend.reset(); S = bpy.context.scene; lights = []
    def put(z): d = z.pack(z.arrays(mats.tile), 512, 2); r = blend.to_objects(d, z.rid, z.mats, None, z.objs); return r
    def zone(n): z = Zone(n); z.glass, z.rail_glass, z.sky_glass, z.extra = [], [], [], {}; return z
    G = 'mat_terrazzo_'
    # ---- the street
    z = zone('m_street'); band = [(sbox(-9, 2.0, 12, 2.55), G + 'oxblood'), (sbox(-9, 2.67, 12, 2.78), G + 'charcoal'), (sbox(-9, .12, 12, .62), G + 'bottle'), (sbox(-9, .74, 12, .85), G + 'charcoal')]
    z.floor('mat_terrazzo_cream', z.worn([[(-9, 4), (12, 4)], [(-.7, 4), (-.7, 0)]]) + band); z.walls([(0, 4.4, 'mat_wall_stone'), (0, 1.2, 'mat_glaze_oxblood'), (1.2, 1.3, 'mat_glaze_bottle')], casing='mat_wood_smoked', reveal='mat_travertine', skip='swe'); z.skirting('mat_travertine', .16, .025)
    tr = [(-6.5, 1.5, 10.5, 3.7)]; [z.cove(*t, 4.4, 0) for t in tr]; z.ceil('mat_ceil_white', [rrect(*t, .35, 5) for t in tr], shapes=[(rrect(*t, .35, 5).buffer(.3), 'mat_wall_smoke') for t in tr])
    front(z, 'n', .48, 6.1, 'mat_wood_black', bulk='mat_marble_black', pil='mat_travertine', lamps=False)
    with z.at(T(3.2, 3.5, .29)): z.letters("Bellamy's", .5, 'mat_enamel_cream', 'mat_brass', .1, font_='serif', bevel=.01)
    with z.at(T(8.7, 0, -.05)):
        for i in range(32): z.box(-2.2, i * .1, 0, 2.2, i * .1 + .088, .03, 'mat_metalpaint_grey', b=.012)
        z.box(-2.2, 0, 0, 2.2, .06, .06, 'mat_darkmetal', b=.01)
    z.column(-2.72, 2.5, .45, tile_='mat_glaze_bottle', field='mat_glaze_cream', line='mat_glaze_oxblood', glow=False)
    board(z, sbox, T); street = put(z)
    # ---- the way beside the shop, and what is still on at its end
    z = zone('m_pass'); z.floor('mat_terrazzo_cream', [(sbox(-2, -23, -1.62, 0), G + 'oxblood'), (sbox(-.02, -23, .48, 0), G + 'oxblood')]); z.walls([(0, 3.3, 'mat_wall_stone'), (0, 1.2, 'mat_glaze_bottle'), (1.2, 1.3, 'mat_glaze_oxblood')], casing='mat_metalpaint_oxblood'); z.skirting('mat_travertine', .14); z.ceil('mat_ceil_tile', shapes=z.stains(3))
    z.troffer(-.76, -19.2, 1.2, .6, power=0, louver=True); z.exit_sign(-.76, 2.72, -22.6, 0, hang=.4, power=0)
    with z.at(T(-.76, 0, -22.95)): z.box(-.84, 0, 0, -.01, 2.38, .05, 'mat_metalpaint_bottle', b=.006); z.box(.01, 0, 0, .84, 2.38, .05, 'mat_metalpaint_bottle', b=.006); [z.box(s * .1 - .3 * (s < 0), 1., .05, s * .1 + .3 * (s > 0), 1.05, .1, 'mat_steel', b=.01) for s in (-1, 1)]
    for v in (-4.2, -9.4, -14.6): z.vent('w', v, 2.6)
    ways = put(z)
    # ---- the shop: window floor, plinths, a curtain that nobody has drawn all the way, the shop behind it and a tube left on in the stock room
    z = zone('m_shop'); z.floor('mat_carpet_taupe', []); z.walls([(0, 4.0, 'mat_wall_bone'), (0, .9, 'mat_wood_smoked')], casing='mat_wood_smoked'); z.ceil('mat_ceil_black')
    z.box(.6, 0, -1.55, 5.98, SILL, -.13, 'mat_wood_smoked', b=.012, skip='-y'); z.box(.6, 3.24, -.5, 5.98, 3.98, -.13, 'mat_wood_black', b=.01)
    z.tube([(.7, 3.06, -.27), (5.9, 3.06, -.27)], .014, 'mat_darkmetal', 8)
    for i in range(8):                                                                    # a can on the rail for each of them
        with z.at(T(XS[i], 3.0, -.27), RX(24)): z.lathe([(.0, .10), (.040, .10), (.046, .09), (.046, -.07), (.052, -.075), (.052, -.085), (.044, -.085), (.040, -.02), (0, -.02)][::-1], 'mat_metalpaint_black', 20, crease=30)
    r = random.Random(8)
    for i in range(8):
        with z.at(T(XS[i], SILL, ZS[i]), RY(r.uniform(-6, 6))):
            a = .235; h = HS[i]; z.box(-a, 0, -a, a, h, a, 'mat_enamel_stone', b=.006); z.box(-a - .008, h - .03, -a - .008, a + .008, h, a + .008, 'mat_enamel_stone', b=.004); z.box(-.045, h - .13, a, .045, h - .065, a + .006, 'mat_brass', b=.002)
            with z.at(T(0, h - .118, a + .006)): z.letters(str(i + 1), .042, 'mat_plastic_black', 'mat_plastic_black', .002, font_='serif', bevel=0)
    with z.at(T(5.72, 0, -1.6), RY(-62)): z.curtain(-.42, .42, SILL, 3.95, 'mat_velvet_bottle', folds=6, amp=.05, two=True)
    z.tube_lamp(3.3, -6.7, 1.3, y=3.0, power=0, drop=0); z.box(5.93, 0, -7.9, 5.98, .9, -1.6, 'mat_wood_smoked')
    for x, zz, w in ((4.55, -5.2, 1.5), (3.0, -4.6, 1.1)):                                   # rails with what nobody has bought
        z.tube([(x - w / 2, 0, zz), (x - w / 2, 1.42, zz), (x + w / 2, 1.42, zz), (x + w / 2, 0, zz)], .014, 'mat_darkmetal', 7); rr = random.Random(x)
        for k in range(int(w / .055)): u = x - w / 2 + .05 + k * .055; h = rr.uniform(.72, 1.02); z.extrude(rrect(zz - .2, 1.40 - h, zz + .2, 1.38, .06), 0, .022, 'mat_cloth_' + rr.choice(['navy', 'cream', 'black', 'grey', 'plaid', 'black'])) if 0 else z.box(u - .012, 1.40 - h, zz - .2 - rr.uniform(0, .04), u + .012, 1.36, zz + .2 + rr.uniform(0, .04), 'mat_cloth_' + rr.choice(['navy', 'cream', 'black', 'grey', 'plaid', 'black']), b=.01)
    # back wall with a door ajar
    z.box(3.02, 0, -7.86, 3.86, 2.1, -7.80, 'mat_metalpaint_cream', b=.004)
    shop = put(z)
    def lamp(kind, loc, to, power, col, group, size=.03, angle=40, blend_=.5, size_y=None):
        l = bpy.data.lights.new(group, kind); l.energy = power; l.color = blend.lin(col)
        if kind == 'SPOT': l.spot_size = math.radians(angle); l.spot_blend = blend_; l.shadow_soft_size = size
        elif kind == 'AREA': l.shape = 'RECTANGLE'; l.size = size; l.size_y = size_y or size
        else: l.shadow_soft_size = size
        o = bpy.data.objects.new(group, l); S.collection.objects.link(o); from mathutils import Vector; a, b = [Vector((v[0], -v[2], v[1])) for v in (loc, to)]; o.location = a; o.rotation_euler = (b - a).to_track_quat('-Z', 'Y').to_euler(); o.lightgroup = group; return o
    lights_(lamp)
    return bpy, S, blend
BOARD = (392, 922, 188, 1022, 3.9)                       # P of the outer edge, and where it stands
def board(z, sbox, T):
    """the plan of the house: black felt in grooves, white letters that one can push in and pull out. Whoever has shut has left the dust round his name"""
    a, b, c, d, at = BOARD; k = F * D / (D - at); x0, x1, y1, y0 = (a - PX) / k, (b - PX) / k, H + (HY - c) / k, H + (HY - d) / k; w = .034; O = 'mat_wood_smoked'
    for q in ((x0, y0, x0 + w, y1), (x1 - w, y0, x1, y1), (x0 + w, y1 - w, x1 - w, y1), (x0 + w, y0, x1 - w, y0 + w)): z.box(q[0], q[1], at - .06, q[2], q[3], at, O, b=.006)
    e = .006
    for q in ((x0 + w, y0 + w, x0 + w + e, y1 - w), (x1 - w - e, y0 + w, x1 - w, y1 - w), (x0 + w, y1 - w - e, x1 - w, y1 - w), (x0 + w, y0 + w, x1 - w, y0 + w + e)): z.box(q[0], q[1], at - .04, q[2], q[3], at - .004, 'mat_brass', b=.0015)
    z.box(x0 + w, y0 + w, at - .05, x1 - w, y1 - w, at - .034, 'mat_felt'); n = int((y1 - y0 - 2 * w) / .0125)
    for i in range(n): y = y0 + w + i * .0125; z.box(x0 + w, y, at - .036, x1 - w, y + .0095, at - .0305, 'mat_felt', b=.0012, skip='-z')
    z.box(x0 + w + .012, y1 - w - .118, at - .031, x1 - w - .012, y1 - w - .014, at - .024, 'mat_brass_old', b=.003)
    with z.at(T((x0 + x1) / 2, y1 - w - .082, at - .024)): z.letters('Merryfield Mall', .046, 'mat_plastic_black', 'mat_plastic_black', .0015, font_='serif', bevel=0)
    with z.at(T((x0 + x1) / 2, y0 - .5, at - .03)): [z.tube([(s * .42, -.4, 0), (s * .42, .5, 0)], .018, 'mat_darkmetal', 10) for s in (-1, 1)]
def lights_(lamp):
    for i in range(8): lamp('SPOT', (XS[i], 2.895, -.317), (XS[i], SILL + HS[i] + .9, ZS[i] - .03), 170, '#ffb766', 'even' if i % 2 else 'odd', .022, 52, .6)
    lamp('AREA', (-.76, 3.22, -19.2), (-.76, 0, -19.2), 60, '#e6e2c4', 'far', 1.1, size_y=.5); lamp('AREA', (-.76, 2.70, -22.5), (-.76, 1.2, -21.4), 1.2, '#35ff86', 'base', .4, size_y=.16)
    lamp('AREA', (3.3, 2.88, -6.7), (3.6, 0, -6.2), 70, '#d5dccb', 'base', 1.2, size_y=.12)     # a tube somebody has left on
    lamp('AREA', (0, 4.3, 7), (1.5, 0, 0), 1.1, '#8fa0b8', 'base', 5.)                           # what is left in the street: a trace of cold

def people(bpy, S, which):
    """seven who won and have never left. Heads: "a" looks along the glass at the place that is still free, "b" at whoever stands outside"""
    sys.path[:0] = [ROOT + '/tools/blender/chars_mannequins']; import numpy as np, assemble, poses, copy, danny_rig; from mathutils import Vector, Matrix; out = {}
    P = ['arms_crossed', 'present', 'hand_on_hip', 'clap_open', 'check_watch', 'shush', 'wave_low']; YAW = [6, 14, -4, 10, 2, 12, 8]; M = ROOT + '/game/Assets/Art/Chars/Monsters/Mannequins/Contestant_%d.fbx'; deg = math.degrees
    for i in range(7):
        if which == 'c' and i == 6: continue
        obs, arm, B = assemble.load(M % (i + 1)); q = copy.deepcopy(poses.ALL['sit' if which == 'c' else P[i]]); x, y0, z = XS[i], SILL + HS[i], ZS[i]; yaw = YAW[i]
        if which == 'c': yaw = [18, 6, -8, 12, 4, 16][i]
        # where the head turns, in degrees from straight out of the window; plus is towards the viewer's right
        t = deg(math.atan2(XS[7] - x, .55)) if which != 'b' else deg(math.atan2(-x, D - z)); t = min(t, 78 - i * 2) if which != 'b' else t; down = (deg(math.atan2(.9, XS[7] - x + .4)) * .8 if which == 'a' else deg(math.atan2(y0 + 1.68 - H, D)) * .9)
        q['NeckRot'] = np.array((down * .3, HEAD * (t - yaw) * .38, (-1) ** i * 2.)); q['HeadRot'] = np.array((down * .7, HEAD * (t - yaw) * .62, (-1) ** i * 3.5)); q['SpineRot'] = q['SpineRot'] + np.array((0, HEAD * (6 if which == 'a' else -3), 0))
        assemble.strike(arm, B, q, (x, -z, y0), yaw); out[i] = obs
    return out
HEAD = 1
def eighth(bpy, S, how):
    """the one on eight. how: 'floor' = only the floor sees him; 'hand0'.. = he stands there; 'back' = he has his back to the glass"""
    import danny_rig as R; from mathutils import Vector, Matrix
    rig, new = R.load({} if how == 'back' else dict(brow_up=.15), without=('Headphones',) if how.startswith('hand') else ()); R.stand(rig); x, y, z = XS[7], SILL + HS[7], ZS[7]
    if how.startswith('hand'):
        k = int(how[4:])
        if k == 1: R.aim(rig, 'RightUpperArm', (-.18, -.30, -.9)); R.aim(rig, 'RightLowerArm', (.10, -.72, .62)); R.aim(rig, 'RightHand', (.05, -.25, .95))
        if k == 2: R.aim(rig, 'RightUpperArm', (-.22, -.72, -.3)); R.aim(rig, 'RightLowerArm', (.05, -.62, .78)); R.aim(rig, 'RightHand', (.0, .12, 1))
        R.spin(rig, 'Head', 'X', 5); R.spin(rig, 'Head', 'Z', -math.degrees(math.atan2(x, D - z)) * .9)
    top = [o for o in new if o.parent is None]; e = bpy.data.objects.new('eighth', None); S.collection.objects.link(e)
    for o in top: o.parent = e
    e.location = (x, -z, y); e.rotation_euler = (0, 0, math.radians({'back': 176, 'floor': -8}.get(how, -10)))
    if how == 'floor':
        for o in new:
            if o.type == 'MESH': o.visible_camera = o.visible_shadow = o.visible_diffuse = o.visible_transmission = False
    return new
def camera(bpy, S, w):
    c = bpy.data.cameras.new('cam'); o = bpy.data.objects.new('cam', c); S.collection.objects.link(o); S.camera = o; o.location = (0, -D, H); o.rotation_euler = (math.pi / 2, 0, 0); c.sensor_fit = 'HORIZONTAL'; c.sensor_width = 36; c.lens = F * D / 2520 * 36; c.shift_x = (1260 - PX) / 2520; c.shift_y = (HY - 540) / 2520
    S.render.resolution_x, S.render.resolution_y = w, round(w * 1080 / 2520); S.render.resolution_percentage = 100
def cycles(bpy, S, spp, thr):
    s = S; s.render.engine = 'CYCLES'; c = s.cycles; c.device = 'CPU'; c.samples = spp; c.use_adaptive_sampling = True; c.adaptive_threshold = .02; c.max_bounces = 5; c.diffuse_bounces = 3; c.glossy_bounces = 3; c.transparent_max_bounces = 10; c.sample_clamp_indirect = 2; c.sample_clamp_direct = 0; c.caustics_reflective = c.caustics_refractive = False; c.use_light_tree = True
    s.render.threads_mode = 'FIXED'; s.render.threads = thr; w = bpy.data.worlds.new('W'); s.world = w; w.use_nodes = True; w.node_tree.nodes['Background'].inputs[0].default_value = (.45, .55, .7, 1); w.node_tree.nodes['Background'].inputs[1].default_value = .0012; s.view_settings.view_transform = 'AgX'; s.view_settings.look = 'AgX - Medium High Contrast'
if __name__ == '__main__':
    bpy, S, blend = build(); people(bpy, S, A_.set[0]); eighth(bpy, S, 'floor'); camera(bpy, S, A_.w); cycles(bpy, S, A_.spp, A_.thr); f = f"{A_.out}/{A_.name or 'set_' + A_.set}"
    if A_.look:
        for o in bpy.data.objects:                                      # one lamp, as the menu shows it
            if o.type == 'LIGHT' and o.name.split('.')[0] in ('odd', 'even'): o.hide_render = abs(o.location.x - XS[int(os.environ.get('LAMP', 1))]) > .1
        S.cycles.use_denoising = True; S.view_settings.exposure = float(os.environ.get('EXP', 0)); S.render.filepath = f + '.png'; bpy.ops.render.render(write_still=True); print('LOOK', f)
