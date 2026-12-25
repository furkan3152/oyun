"""Builds PEEKY: mesh, rig, blendshapes, textures (worn + clean 1996). Saves peeky_model.blend (scratch) for the
animation and preview steps. Run: /opt/bl/bin/python build_peeky.py [fast]"""
import sys, pickle
sys.path.insert(0, __file__.rsplit('/', 1)[0])
from peeky_tex import *

FAST = 'fast' in sys.argv
SZ = 1024 if FAST else 2048
TEX = os.path.join(OUT, 'Peeky')
os.makedirs(TEX, exist_ok=True)

GROUP = {}      # part group -> object name


def fur_charts(ob):
    """chart id per face: plush panels"""
    me = ob.data
    C = np.zeros(len(me.polygons) * 3, F)
    me.polygons.foreach_get('center', C)
    P = C.reshape(-1, 3)
    z = P[:, 2]
    ax = np.abs(P[:, 0])
    t = (ax - SH[0]) * AD[0] + (z - SH[2]) * AD[2]
    d = np.sqrt((ax - SH[0] - t * AD[0]) ** 2 + (z - SH[2] - t * AD[2]) ** 2 + (P[:, 1] - SH[1]) ** 2)
    arm = (t > .035) & (d < .15)
    side = (P[:, 0] > 0).astype(int)
    c = np.where(P[:, 1] < .055, 0, 1)                                   # head front / back
    c = np.where(z < 1.625, np.where(P[:, 1] < .05, 2, 3), c)             # torso
    c = np.where((c == 3), 3 + 20 * side, c)
    c = np.where((c == 1), 1 + 20 * side, c)
    leg = (z < .68 + .06 * (ax < .06)) & ~arm
    fr = P[:, 1] < .02
    c = np.where(leg, np.where(fr, 4, 5) + 20 * side, c)
    foot = z < .185
    c = np.where(foot, np.where(z < .040, 7, np.where(P[:, 1] > .03, 5, 6)) + 20 * side, c)
    under = (P[:, 1] < SH[1])
    c = np.where(arm, np.where(under, 8, 9) + 20 * side, c)
    return c


def finish_maps(base, R, col, h, metal, rough, ao, dirt, nstr=1.0, normal=True):
    a = R.dilate(R.image(col))
    save_png(base + '_albedo.png', a)
    if normal:
        save_png(base + '_normal.png', R.normal_from_height(h, nstr))
    m = np.stack([metal, ao, dirt, 1 - rough], 1)
    save_png(base + '_mask.png', R.dilate(R.image(m)))


def split(ob, name, faces):
    """copy of ob keeping only the given faces"""
    import bmesh
    o = ob.copy()
    o.data = ob.data.copy()
    o.name = name
    o.data.name = name
    bpy.context.scene.collection.objects.link(o)
    activate(o)
    sel = np.ones(len(o.data.polygons), bool)
    sel[faces] = False
    o.data.vertices.foreach_set('select', np.zeros(len(o.data.vertices), bool))
    o.data.edges.foreach_set('select', np.zeros(len(o.data.edges), bool))
    o.data.polygons.foreach_set('select', sel)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.context.tool_settings.mesh_select_mode = (False, False, True)
    bpy.ops.mesh.delete(type='FACE')
    bpy.ops.object.mode_set(mode='OBJECT')
    # drop unused materials
    used = np.zeros(len(o.data.polygons), int)
    o.data.polygons.foreach_get('material_index', used)
    bpy.ops.object.material_slot_remove_unused()
    # drop empty shape keys
    if o.data.shape_keys:
        kb = o.data.shape_keys.key_blocks
        co = np.zeros(len(o.data.vertices) * 3, F)
        kb[0].data.foreach_get('co', co)
        for k in list(kb)[1:]:
            c2 = np.zeros_like(co)
            k.data.foreach_get('co', c2)
            if np.abs(c2 - co).max() < 1e-5:
                o.shape_key_remove(k)
    return o


def main():
    reset()
    import addon_utils
    addon_utils.enable('io_scene_fbx')
    print('geometry')
    fur = fur_body()
    hs, joints = hands_geo()
    ef = eye_frames()
    rig = skeleton(joints, ef)
    th, gums = teeth()
    groups = [('Peeky_Trim', [lips()] + pull_threads() + bowtie() + patch_geo() + zipper() + cuffs() + seam_threads()),
              ('Peeky_Hands', hs),
              ('Peeky_Mouth', lip_stitches() + [mouth_bag(), tongue()] + th + gums),
              ('Peeky_SmilePanel', [smile_panel()]),
              ('Peeky_Eyes', eyes())]
    M = {'fur': flat_material('mat_peeky_fur', (.85, .6, .1), .95), 'parts': flat_material('mat_peeky_parts', (.5, .5, .5)),
         'glass': glass_material('mat_peeky_glass'), 'rec': flat_material('emi_rec', (1, .0, .0), .4, emis=6)}
    mm = {'fur': M['fur'], 'glass': M['glass'], 'emi_rec': M['rec']}
    for _, ps in groups:
        for p in ps:
            mm.setdefault(p.mat, M['parts'])
    fo, fa = build_object('Peeky_Fur', [fur], mm)
    allp = [p for _, ps in groups for p in ps]
    gid = np.concatenate([[g] * len(ps) for g, (_, ps) in enumerate(groups)]).astype(int)
    po, pa = build_object('parts', allp, mm)
    fix_normals(po)
    fix_normals(fo)
    print('uv')
    unwrap(fo, fchart=fur_charts(fo), margin=.003)
    dens = {'tooth': 1.0, 'porcelain': 1.05, 'joint': .5, 'thread': .8, 'cord': .9, 'button': 1.3, 'barrel': 2.3, 'patch': 2.2, 'bow': 1.3, 'void': .1, 'throat': .45,
            'glass': .1, 'emi_rec': .15, 'lens_inner': .8, 'blade': 1.0, 'metal': .8, 'gum': 1.0, 'tongue': .8, 'smilefelt': 1.0, 'cuff': 1.0, 'felt_lip': 1.0, 'ziptape': .9}
    fs = np.array([dens[p.mat] for p in allp])[pa['fpid']]
    unwrap(po, angle=58, margin=.0012, fscale=fs)
    print('raster')
    Rf = Raster(fo.data, SZ)
    Rp = Raster(po.data, SZ)
    # hide the friendly panel while baking the occlusion of the mouth
    print('ao')
    hid = split(po, 'noPanel', np.nonzero(gid[pa['fpid']] != 3)[0])
    po.hide_render = True
    aof = bake_ao(fo, 1024, 24 if FAST else 48, .30)
    aop_ = bake_ao(hid, 1024, 24 if FAST else 48, .12)
    po.hide_render = False
    bpy.data.objects.remove(hid)
    from scipy.ndimage import gaussian_filter
    aof = gaussian_filter(aof, .8)
    aop_ = gaussian_filter(aop_, .6)

    def texel_uv(R):
        ij = np.argwhere(R.mask)
        return (ij[:, 1] + .5) / SZ, (ij[:, 0] + .5) / SZ
    af = np.clip(sample(aof, *texel_uv(Rf)) * 1.12, 0, 1)
    ap = np.clip(sample(aop_, *texel_uv(Rp)) * 1.15, 0, 1)
    print('paint fur')
    nf = vnormals(fo.data)
    P, N = Rf.attr(fa['P']), Rf.attr(nf)

    def big(fn, n):
        """evaluate in slices to keep memory low"""
        rs = [fn(slice(i, i + 500000)) for i in range(0, n, 500000)]
        return [np.concatenate([r[k] for r in rs]) for k in range(len(rs[0]))]
    pc = Rp.attr(pa['P'])
    pl, pu, pn = Rp.attr(pa['L']), Rp.attr(pa['U']), Rp.attr(vnormals(po.data))
    pid = Rp.face(pa['fpid'])
    tags = [p.mat for p in allp]
    for clean, sfx in ((False, ''), (True, '1996')):
        col, h, met, ro, L, dirt = big(lambda s: (lambda r: (r[0], r[1], r[2], r[3], r[5], r[4]['dirt'] * (0 if clean else 1)))(paint_fur(P[s], N[s], af[s], clean)), len(P))
        finish_maps(os.path.join(TEX, 'peeky_fur' + ('_' + sfx if sfx else '')), Rf, col, h, met, ro, af, dirt, .8)
        col, h, met, ro, dirt = big(lambda s: paint_parts(tags, pid[s], pc[s], pn[s], pl[s], pu[s], ap[s], clean), len(pc))
        finish_maps(os.path.join(TEX, 'peeky_parts' + ('_' + sfx if sfx else '')), Rp, col, h, met, ro, ap, dirt, 1.0)
    # vertex colours: R fur length, G AO, B dirt/matting
    def vert_ao(ob, img):
        uv = get_uv(ob.data)
        li = np.zeros(len(ob.data.loops), int)
        ob.data.loops.foreach_get('vertex_index', li)
        v = sample(img, uv[:, 0], uv[:, 1])
        s = np.bincount(li, v, len(ob.data.vertices)) / np.maximum(np.bincount(li, minlength=len(ob.data.vertices)), 1)
        return np.clip(s * 1.12, 0, 1)
    ff = fur_fields(fa['P'], nf)
    Lf = fur_length(ff, fa['P'])
    va = vert_ao(fo, aof)
    set_colors(fo, np.stack([Lf, va, np.clip(ff['dirt'] * .7 + ff['mat'] * .5, 0, 1), np.ones(len(Lf))], 1))
    vp = vert_ao(po, aop_)
    set_colors(po, np.stack([0 * vp, vp, 0 * vp, 0 * vp + 1], 1))
    print('split, bind')
    ro_ = rig.build()
    obs = [fo]
    for g, (nm, _) in enumerate(groups):
        obs.append(split(po, nm, np.nonzero(gid[pa['fpid']] == g)[0]))
    bpy.data.objects.remove(po)
    for o in obs:
        rig.bind(o)
        a = o.data.attributes.get('uv_seam')
        if a:
            o.data.attributes.remove(a)
        o.data.calc_loop_triangles()
        print('  ', o.name, 'tris', len(o.data.loop_triangles), 'keys', [k.name for k in o.data.shape_keys.key_blocks][1:] if o.data.shape_keys else [],
              'mats', [m.name for m in o.data.materials])
    pickle.dump(rig_state(rig), open(TMP + '/peeky_rig.pkl', 'wb'))
    bpy.ops.wm.save_as_mainfile(filepath=TMP + '/peeky_model.blend', compress=False)
    print('saved')


def rig_state(rig):
    return dict(name=rig.name, bones=rig.bones, parent=rig.parent, head=rig.head, tail=rig.tail, up=rig.up, R=rig.R)


if __name__ == '__main__':
    main()
