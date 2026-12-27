"""Pictures of an exported person: python p2_look.py Name folder out.png shot[,shot] [w] [spp] [shape=value ...] [clip:time]
shots: front side back dim face face34 profile feet hands sleeve chest. dim = a dark corridor, one lamp hanging behind and above, the way they are seen in the game"""
import sys, os, math, bpy, numpy as np, review as rv, view
from mathutils import Vector
from PIL import Image
def scene(dim):
    view.reset(); view.corridor(k=1.0); s = bpy.context.scene; s.cycles.max_bounces = 3; s.cycles.adaptive_threshold = .06
    if dim:
        view.world((.35, .45, .6), .004)
        for o in list(bpy.data.objects):
            if o.type == 'LIGHT': bpy.data.objects.remove(o)
        for m in bpy.data.materials:
            if m.use_nodes:
                for n in m.node_tree.nodes:
                    if n.type == 'BSDF_PRINCIPLED' and n.inputs['Emission Strength'].default_value > .2: n.inputs['Emission Strength'].default_value = 0
                    if n.type == 'EMISSION': n.inputs[1].default_value = 0
        bpy.ops.mesh.primitive_uv_sphere_add(radius=.05, location=(-.75, 1.0, 2.55)); b = bpy.context.object; b.data.materials.append(view.flat('bulb', (1, .85, .62), emi=30)); bpy.ops.mesh.primitive_cylinder_add(radius=.006, depth=1.05, location=(-.75, 1.0, 3.12)); bpy.context.object.data.materials.append(view.flat('cord', (.03, .03, .03)))
        l = view.light('POINT', (-.75, 1.0, 2.45), (0, 0, 0), 85, .06, (1, .80, .56))
    else: view.world((.55, .62, .75), .06)
def main(a):
    name, base, out, shots = a[0], a[1], a[2], a[3].split(','); num = [x for x in a[4:] if x.isdigit()]; w = int(num[0]) if num else 420; spp = int(num[1]) if len(num) > 1 else 12; keys = {k: float(v) for k, v in (x.split('=') for x in a[4:] if '=' in x)}; clip = next((x for x in a[4:] if ':' in x), None); ims = []
    for sh in shots:
        scene(sh == 'dim'); arm, objs = rv.load(name, base); hide = os.environ.get('HIDE', '').split(','); [setattr(o, 'hide_render', True) for o in objs if any(h and h in o.name for h in hide)]
        if clip:
            import p2_moves as pm; n, t = clip.split(':')
            if n in pm.MOVES: import p2_strip, p2_rigs; p2_rigs.use(name); p2_strip.pose(arm, name, pm.MOVES[n]['f'](float(t), pm.MOVES[n]['T']))
            else: import preview; preview.freeze(arm, n, float(t))
        else: rv.rest(arm)
        rv.key(objs, **keys); h = rv.headpos(arm).z; L = lambda p, t, e, s, c=(1, .92, .82): view.light('AREA', p, t, e, s, c); yaw = dict(front=12, side=90, back=190, dim=28, face=8, face34=38, profile=88, feet=30, hands=10, sleeve=-40, chest=5)[sh]; arm.rotation_euler.z += math.radians(yaw); bpy.context.view_layer.update(); H = 1.25
        if sh in ('front', 'side', 'back'): L((-1.6, -2.6, 2.6), (0, 0, 1), 80, 1.4); view.camera((0, -3.9, 1.15), (0, 0, .87), 58); H = 1.9
        elif sh == 'dim': view.camera((.25, -3.6, 1.45), (0, 0, .95), 50); H = 1.9; bpy.context.scene.view_settings.exposure = .3
        elif sh in ('face', 'face34', 'profile'): L((-1.1, -1.5, h + .75), (0, 0, h + .08), 9, .7, (1, .90, .78)); L((1.3, .5, h + .5), (0, 0, h + .05), 7, .5, (.72, .84, 1)); view.camera((.05, -1.05, h + .10), (0, 0, h + .07), 85, fstop=11); H = 1.12
        else:
            p = dict(feet=Vector((0, -.02, .10)), chest=Vector((0, 0, h - .22)), hands=(arm.matrix_world @ arm.pose.bones['LeftHand'].matrix).translation, sleeve=(arm.matrix_world @ arm.pose.bones['LeftLowerArm'].matrix).translation)[sh]; L(p + Vector((-.9, -1.3, .9)), p, 16, .7); view.camera(p + Vector((.05, -1.3, .32 if sh != 'chest' else .05)), p, 78 if sh != 'chest' else 70)
        view.render(out + '.tmp.png', w, int(w * H), spp, bpy.context.scene.view_settings.exposure); ims.append(Image.open(out + '.tmp.png').convert('RGB').copy())
    hh = max(i.size[1] for i in ims); S = Image.new('RGB', (sum(i.size[0] for i in ims), hh)); x = 0
    for i in ims: S.paste(i, (x, 0)); x += i.size[0]
    S.save(out); os.remove(out + '.tmp.png'); print('LOOK', out)
main(sys.argv[1:])
