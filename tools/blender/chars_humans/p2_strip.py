"""Six frames of a movement with the finished people: python p2_strip.py out.png clip[+clip] [yaw] [w] [spp] [t,t,...]   (p2_moves are solved live, nothing has to be exported). Bodies come from the game folder or from P2_BASE."""
import sys, os, math, bpy, numpy as np, review as rv, view, anim, anims, export as ex, p2_rigs, p2_moves as pm
from mathutils import Matrix, Vector, Quaternion
from PIL import Image
from paths import OUT
BASE = os.environ.get('P2_BASE', '')
AT = {'kneel_hug+kneel_hug_boy': (0, -.81, 180), 'take_his_hand+hand_given': (0, -.34, 180), 'coat_on_him+=Danny': (0, -.34, 180), 'forehead+=Mom': (0, -.374, -105)}
def body(who): b = BASE if BASE and os.path.exists(f'{BASE}/{who}/{who}.fbx') else OUT; return rv.load(who, b)
def pose(arm, who, d):
    "the solved pose on the imported body: rotations against its rest pose"
    p2_rigs.use(who); R, Hp = anim.solve(d); W = {n: Matrix((ex.ROT @ R[n] @ ex.ROT.T).tolist()) for n in anim.NAMES}; I = Matrix.Identity(3); done = {}
    for b in arm.pose.bones:
        b.rotation_mode = 'QUATERNION'; par = b.parent; wp = done.get(par.name, I) if par else I; w = W.get(b.name)
        if w is None and 'Little' in b.name: w = W.get(b.name.replace('Little', 'Ring'))
        w = wp if w is None else w; done[b.name] = w; r = b.bone.matrix_local.to_3x3().normalized(); b.rotation_quaternion = (r.inverted() @ wp.inverted() @ w @ r).to_quaternion()
    h = arm.pose.bones['Hips']; h.location = h.bone.matrix_local.to_3x3().inverted() @ (Vector((ex.ROT @ np.array(Hp)).tolist()) - Vector((ex.ROT @ anim.HEAD['Hips']).tolist()))
def rod(a, b, r, mat): a, b = Vector(a), Vector(b); bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=(b - a).length, location=(a + b) / 2, vertices=16); o = bpy.context.object; o.rotation_euler = (b - a).to_track_quat('Z', 'Y').to_euler(); o.data.materials.append(mat); return o
def glass(y, holder=None):
    m = bpy.data.materials.new('pane'); m.use_nodes = True; nt = m.node_tree; b = nt.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (.7, .85, .82, 1); b.inputs['Alpha'].default_value = .16; b.inputs['Roughness'].default_value = .05; bpy.ops.mesh.primitive_plane_add(size=1, location=(0, y, 1.15), rotation=(math.pi / 2, 0, 0)); o = bpy.context.object; o.scale = (1.0, 2.3, 1); o.data.materials.append(m); f = view.flat('alu', (.45, .46, .47), .35, 1)
    for x in (-.52, .52): rod((x, y, 0), (x, y, 2.3), .03, f)
def main(a):
    out, clip = a[0], a[1]; num = [x for x in a[2:] if x.lstrip('-').isdigit()]; yaw = float(num[0]) if num else 30; w = int(num[1]) if len(num) > 1 else 300; spp = int(num[2]) if len(num) > 2 else 10; ts = next((x for x in a[2:] if ',' in x), None); A, _, Bn = clip.partition('+'); m = pm.MOVES[A]; T = min(m['T'], 5.2); ts = [float(x) for x in ts.split(',')] if ts else [T * i / (6 if m['loop'] else 5) for i in range(6)]
    view.reset(); view.corridor(k=.8); view.world((.55, .62, .75), .06); s = bpy.context.scene; s.cycles.max_bounces = 3; s.cycles.adaptive_threshold = .07; root = bpy.data.objects.new('stage', None); s.collection.objects.link(root); steel = view.flat('steel', (.30, .30, .32), .35, 1); red = view.flat('red', (.5, .05, .04), .4)
    arm, _ = body(m['who']); arm.parent = root; other = None
    if Bn: who2 = Bn[1:] if Bn[0] == '=' else pm.MOVES[Bn]['who']; other, _ = body(who2); x, y, r = AT[clip]; base = other.matrix_world.copy(); other.parent = root; other.matrix_basis = Matrix.Translation((x, y, 0)) @ Matrix.Rotation(math.radians(r), 4, 'Z') @ base
    now = set(bpy.data.objects)
    if A == 'pound_glass': glass(-.52)
    if A == 'swing_down': glass(-.72); rod((-.02, -.70, 1.05), (.10, -.62, .93), .012, steel)
    if A in ('slide_down_wall', 'give_left_hand', 'pulled_up'): glass(.36)
    if A == 'cut_chain': rod((-.4, -.83, 1.05), (.4, -.83, 1.05), .012, steel)
    for o in set(bpy.data.objects) - now: o.parent = root
    root.rotation_euler.z = math.radians(yaw); SHIFT = 0 if not Bn else (Matrix.Rotation(math.radians(yaw), 3, 'Z') @ Vector((AT[clip][0], AT[clip][1], 0))).x / 2; low = A in ('slide_down_wall', 'give_left_hand', 'lie_side_wall'); view.light('AREA', (-1.6, -2.6, 2.6), (0, 0, 1), 70, 1.4, (1, .90, .78)); view.light('AREA', (1.8, 1.6, 2.4), (0, 0, 1), 30, .8, (.72, .84, 1)); view.camera((SHIFT, -4.1, 1.3 if not low else 1.1), (SHIFT, 0, .92 if not low else .75), 63 if not Bn else 56); ims = []
    for t in ts:
        tmp = []; p2_rigs.use(m['who']); pose(arm, m['who'], m['f'](min(t, m['T']), m['T']))
        if other: q = pm.MOVES.get(Bn); p2_rigs.use(who2); pose(other, who2, q['f'](min(t, q['T']), q['T']) if q else pm.stand(who2))
        bpy.context.view_layer.update(); hd = lambda s_: root.matrix_world.inverted() @ arm.matrix_world @ arm.pose.bones[s_ + 'Hand'].matrix; M = {s_: hd(s_) for s_ in ('Left', 'Right')}
        if A == 'swing_down': p2_rigs.use('Mom'); d = m['f'](t, m['T']); f, n = (np.array(v) for v in d['rhr']); f, n = f / np.linalg.norm(f), n / np.linalg.norm(n); b_ = np.cross(f, n); c = np.array(M['Right'].translation) + f * .075 + n * .03; tmp.append(rod(c - b_ * .10, c + b_ * .38, .011, steel))
        if A == 'cut_chain' and t < 1.9:
            c = np.array([0, -.83, 1.05])
            for s_ in ('Left', 'Right'): h_ = np.array(M[s_].translation) + [0, -.03, -.07]; e = h_ + (np.array([.0, -.62, 1.05]) - h_) * 1.; tmp.append(rod(h_ + (h_ - e) * .12, e, .013, red)); tmp.append(rod(e, c + [(.02 if s_ == 'Left' else -.02), 0, 0], .014, steel))
        for o in tmp: o.parent = root
        bpy.context.view_layer.update(); view.render(out + '.tmp.png', w, int(w * 1.32), spp, .1); ims.append(Image.open(out + '.tmp.png').convert('RGB').copy()); [bpy.data.objects.remove(o) for o in tmp]
    S = Image.new('RGB', (w * len(ims), ims[0].size[1])); [S.paste(i, (w * k, 0)) for k, i in enumerate(ims)]; S.save(out); os.remove(out + '.tmp.png'); print('STRIP', out)
if __name__ == '__main__': main(sys.argv[1:])
