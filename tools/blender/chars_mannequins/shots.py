"""python shots.py <shot> [...]     final review pictures of the exported files, in rooms of the mall (960 x 540). MQ_SPP = samples"""
import os, sys
import numpy as np
from mq import *
import assemble
from preview import place

SPP = int(os.environ.get('MQ_SPP', '64'))
E = os.path.join(OUT, 'Echo')


def done(name, cam, target, lens, spp=None, dof=None, w=960, h=540, fstop=2.8):
    setup_cycles(spp or SPP, w, h)
    if dof is not None:                                            # a point -> its distance along the view axis
        c, f = np.array(cam, float), np.array(target, float) - np.array(cam, float)
        dof = float((np.array(dof) - c) @ f / np.linalg.norm(f))
    camera(cam, target, lens, dof=dof, fstop=fstop)
    render(os.path.join(PREV, f'v2_mannequins_{name}.png'))


def base_at(x, y, yaw=0.):
    obs, _, _ = assemble.load(os.path.join(OUT, 'Mannequins', 'DisplayBase.fbx'))
    for o in obs:
        o.matrix_world = mathutils.Matrix.Translation((x, y, 0)) @ mathutils.Matrix.Rotation(np.radians(yaw), 4, 'Z') @ o.matrix_world


def shop():
    """four figures that have just stopped talking"""
    reset()
    stage('shop')
    place('Mannequin_F_B', 'hand_on_hip', (-.62, .25), 16)
    place('Mannequin_F_A', 'talking', (.62, .05), -22)
    place('Mannequin_M_B', 'lean_listen', (-1.45, .75), 34)
    place('Mannequin_M_A', 'arms_crossed', (1.62, .75), -30)
    place('Mannequin_Child', 'look_up', (-.02, -.22), 24)
    done('shop', (.15, -4.1, 1.42), (.05, .2, 1.02), 40)


def face():
    reset()
    stage('shop')
    place('Mannequin_F_A', 'head_turn', (0, 0), 14)
    place('Mannequin_M_B', 'talking', (-.72, .75), 20)
    done('face', (-.05, -1.20, 1.66), (-.03, 0, 1.655), 70, dof=(0, -.09, 1.66), fstop=4.)


def approach():
    """the same three, three blinks later"""
    reset()
    stage('night')
    place('Mannequin_F_A', 'step_l', (.30, -.45), -4)
    place('Mannequin_M_B', 'step_r', (-.75, .55), 8)
    place('Mannequin_Child', 'reach_low', (-.28, .05), 6)
    place('Mannequin_F_B', 'look_over_shoulder', (1.35, 1.30), 150)
    place('Mannequin_M_A', 'step_l', (-1.75, 1.35), 22)
    done('approach', (.42, -3.6, 1.45), (-.12, 0, 1.12), 38)


def damaged():
    reset()
    stage('night')
    place('DamagedMannequin', 'talking', (0, 0), 24)
    done('damaged', (.30, -1.85, 1.55), (.04, 0, 1.40), 39)


def damaged_full():
    reset()
    stage('shop')
    place('DamagedMannequin', 'reach', (0, 0), 20)
    done('damaged_full', (.6, -3.2, 1.35), (0, 0, .98), 32)


def _plinths(ids, name, cam, tgt, lens):
    reset()
    stage('shop')
    cl = principled('curtain', rough=.85, color=(.23, .06, .07), sheen=.5)
    x = np.linspace(-4, 3.5, 460)
    y = 2.05 + .055 * np.sin(x * 17 + 1.3 * np.sin(x * 2.1)) + .02 * np.sin(x * 41)
    V = [(a, b, z) for a, b in zip(x, y) for z in (0., 3.5)]
    F = [(2 * i, 2 * i + 2, 2 * i + 3, 2 * i + 1) for i in range(len(x) - 1)]
    mesh_object('curtain', V, F, mats=[cl])
    wood = principled('plinth', rough=.38, color=(.62, .58, .50))
    for n, i in enumerate(ids):
        px = (n - 1.5) * .92
        import json
        j = json.load(open(os.path.join(OUT, 'Mannequins', f'Contestant_{i}.json')))
        pose = list(j['facts']['poses'].values())[0]
        py = .15 + .10 * (n % 2)
        tube('plinth', [(px, py, 0), (px, py, .30)], .36, wood, 48)
        tube('lip', [(px, py, .285), (px, py, .30)], .372, wood, 48)
        place(f'Contestant_{i}', pose, (px, py), (1.5 - n) * -7, .30)
    done(name, cam, tgt, lens)


def contestants_a():
    _plinths((1, 2, 3, 4), 'contestants_1_4', (0, -4.0, 1.75), (0, .2, 1.22), 41)


def contestants_b():
    _plinths((5, 6, 7, 8), 'contestants_5_8', (0, -4.0, 1.75), (0, .2, 1.22), 41)


def nell():
    reset()
    stage('shop')
    place('Contestant_7', 'wave_low', (0, 0), 12)
    done('contestant_7_nell', (.12, -1.75, 1.60), (.0, 0, 1.47), 52)


def danny():
    reset()
    stage('night')
    place('Contestant_8', 'copy_film', (0, 0), 16)
    done('contestant_8_danny', (.12, -1.85, 1.60), (0, 0, 1.45), 48)


def base():
    reset()
    stage('shop')
    place('Mannequin_F_A', 'stand', (0, 0), 0)
    base_at(0, 0)
    done('base_tag', (-.55, -1.15, .55), (0, .02, .20), 42)


def _shelf(toys=False):
    """a shelf of the toy shop, real sizes"""
    wood = env_mat('wood_light', 1.) if os.path.exists(os.path.join(REPO, 'game/Assets/Art/Props')) and False else principled('shelfwood', rough=.42, color=(.34, .20, .12))
    back = env_mat('wallpaint', .5, tint=(.80, .68, .54))
    box('shelf', (-.9, -.20, -.022), (.9, .22, 0), wood, .003)
    box('shelf2', (-.9, -.20, .68), (.9, .22, .702), wood, .003)
    box('back', (-.9, .22, -.5), (.9, .24, 1.2), back)
    box('upright', (-.62, -.20, -.5), (-.60, .22, 1.2), wood, .002)
    strip = principled('strip', rough=.35, color=(.62, .57, .47))
    box('price', (-.9, -.2035, -.030), (.9, -.200, .004), strip)
    box('floor', (-4, -6, -1.1), (4, .2, -1.05), env_mat('terrazzo', 1., rough=.2))
    world((.02, .018, .016))
    rng = np.random.default_rng(3)
    if toys:
        obs, _, _ = assemble.load(os.path.join(E, 'PeekyPlush.fbx'))
        for x, y, a in ((.21, -.02, -14), (.47, .03, 9)):
            G = mathutils.Matrix.Translation((x, y, 0)) @ mathutils.Matrix.Rotation(np.radians(a), 4, 'Z')
            for o in obs:
                c = o if x < .3 else o.copy()
                if c is not o:
                    bpy.context.scene.collection.objects.link(c)
                    c.matrix_world = G @ m0
                else:
                    m0 = o.matrix_world.copy()
                    o.matrix_world = G @ m0
    x = -.86 if toys else .27
    for i, (w, h, c) in enumerate(((.15, .20, (.30, .16, .13)), (.12, .29, (.20, .24, .27)), (.16, .17, (.36, .30, .20)))):
        box('carton', (x, .02 + rng.uniform(-.02, .02), 0), (x + w, .19, h), principled('carton%d' % i, rough=.7, color=c), .002)
        box('label', (x + w * .14, .0, h * .30), (x + w * .86, .19, h * .72), principled('label%d' % i, rough=.5, color=(.62, .54, .40)), .001)
        x += w + .012
    light('AREA', (-.55, -.95, 1.15), (0, 0, .2), 13., .28, (1., .86, .70))
    light('SPOT', (.9, -1.0, 1.0), (0, 0, .25), 9, .05, (.78, .88, 1.), 40, .8)
    light('AREA', (0, -.05, .675), (0, 0, 0), 1.6, .5, (1., .86, .70))


def echo():
    reset()
    _shelf(True)
    obs, arm, _ = assemble.load(os.path.join(E, 'LittleEcho.fbx'))
    pose_bones(arm, {'EyelidL': ('x', 24), 'Head': ('z', 5)}, (-.08, -.03, 0), -8)
    done('little_echo', (.10, -1.10, .36), (.06, 0, .222), 43, dof=(-.08, -.06, .36), fstop=5.6)


def echo_face():
    reset()
    _shelf()
    obs, arm, _ = assemble.load(os.path.join(E, 'LittleEcho.fbx'))
    pose_bones(arm, {'EyelidL': ('x', 24), 'Head': ('x', 3)}, (0, -.03, 0), 10)
    done('little_echo_face', (.06, -.52, .405), (.015, 0, .366), 58, dof=(0, -.075, .38), fstop=5.6)


def pose_bones(arm, P, at, yaw):
    """small helper for the doll: rotations about character axes, degrees"""
    G = mathutils.Matrix.Translation(at) @ mathutils.Matrix.Rotation(np.radians(yaw), 4, 'Z')
    M0 = arm.matrix_world.copy()
    for n, (a, d) in P.items():
        b = arm.data.bones[n]
        R = np.array((M0 @ b.matrix_local).to_3x3().normalized())
        arm.pose.bones[n].rotation_mode = 'QUATERNION'
        arm.pose.bones[n].rotation_quaternion = mathutils.Matrix((R.T @ rot(a, d) @ R).tolist()).to_quaternion()
    arm.matrix_world = G @ M0


def plush():
    reset()
    _shelf()
    obs, _, _ = assemble.load(os.path.join(E, 'PeekyPlush.fbx'))
    G = mathutils.Matrix.Translation((-.05, -.05, 0)) @ mathutils.Matrix.Rotation(np.radians(12), 4, 'Z')
    for o in obs:
        o.matrix_world = G @ o.matrix_world
    done('peeky_plush', (.14, -.78, .27), (.01, 0, .128), 50, dof=(-.05, -.1, .15), fstop=5.6)


if __name__ == '__main__':
    for a in sys.argv[1:]:
        globals()[a]()
        print('shot', a, flush=True)
