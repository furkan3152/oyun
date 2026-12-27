"""Shared material table. mat_* = PBR, emi_* = emissive (emi_em_* belongs to the emergency layer).
M[name] = dict(set, col, tile[m], metal, smooth[multiplier on mask.a], nstr, emi, estr[radiance], layer, light)"""
M = {}
def mat(n, set, col='#ffffff', tile=2., metal=0., smooth=1., nstr=1., **k): M[n] = dict(set=set, col=col, tile=tile, metal=metal, smooth=smooth, nstr=nstr, emi=None, estr=0., layer=None, **k)
def emi(n, col, estr=5., layer='main', set='smooth', light=True, base='#ffffff', tile=1.): M[n] = dict(set=set, col=base, tile=tile, metal=0., smooth=.8, nstr=.3, emi=col, estr=estr, layer=layer, light=light)
# Large surfaces are cream, stone, oxblood, bottle green, smoked wood and brass, used for thirty-four years (00-decisions 16.11).
# Strong colours stay on small things that want to be sold. The sets of surfaces.py carry their wear in roughness and normal.
# --- painted plaster walls, five coats of roller, 3 m
for k, c in dict(cream='#f1e3c4', peach='#eeb48f', teal='#4c6a62', tealdk='#1f5f63', mustard='#a98448', coral='#8c5444', white='#f0ede2', mauve='#a9789a', navy='#263353', purple='#41305f', plum='#4a1f38', sage='#93a786',
                 service='#a9ad97', servlow='#5b7468', grime='#8d8a7a', black='#17171b', burgundy='#6d1a2b', sky='#87948f', pink='#b08a82', police='#c9c6b4', policelow='#58708a', hosp='#dfe8df', hosplow='#8fbfb2', viral='#e9e6ee').items(): mat('mat_wall_' + k, 'paint', c, 3., 0, 1., 1.)
for k, c in dict(stone='#cdbf9f', bone='#ddd3bd', oxblood='#5b332b', bottle='#2f4338', smoke='#6f6656', olive='#5d5f49', ochre='#9a7c4b', rust='#7a4a38', slate='#4a5257', dusk='#7d8784').items(): mat('mat_wall_' + k, 'paint', c, 3., 0, 1.15 if k in ('oxblood', 'bottle', 'slate') else 1., 1.)
mat('mat_ceil_white', 'paint_ceil', '#e6dcc8', 4.5, 0, .6, .8, nset='paint'); mat('mat_ceil_tile', 'ceilgrid', '#ffffff', 4.8, 0, 1., 1.); mat('mat_ceil_stain', 'ceilstain', '#ffffff', 4.8, 0, 1., 1., nset='ceilgrid'); mat('mat_ceil_black', 'paint_ceil', '#121113', 3., 0, .5, .8, nset='paint'); mat('mat_ceil_concrete', 'concrete', '#8b877c', 3., 0, .5, 1.)
# --- terrazzo + floors
# panels of 1.2 m between zinc strips. Old names stay for the zone files: teal = bottle green, coral = oxblood, mustard = ochre, mauve = rose, sage = bottle
for k, t in dict(cream='cream', bottle='bottle', oxblood='oxblood', ochre='ochre', charcoal='char', rose='rose', teal='bottle', coral='oxblood', mustard='ochre', mauve='rose', sage='bottle').items(): mat('mat_terrazzo_' + k, 'terra_' + t, '#ffffff', 2.4, 0, 1., 1., nset='terra', mset='terra')
for k, c, m in (('hi', '#ffffff', 1.12), ('lo', '#f0ead9', .74)): mat('mat_terrazzo_cream_' + k, 'terra_cream', c, 2.4, 0, m, 1., nset='terra', mset='terra')     # panels people walk on, panels nobody has crossed for years
mat('mat_parquet', 'parquet', '#ffffff', 2., 0, 1., 1.); mat('mat_parquet_dark', 'parquet', '#9c6a48', 2., 0, 1., 1.); mat('mat_planks', 'planks', '#ffffff', 2., 0, 1., 1.); mat('mat_planks_old', 'oldplanks', '#cfc0ae', 2., 0, .8, 1.); mat('mat_stage_black', 'planks', '#3a3230', 2., 0, .7, 1.)
mat('mat_checker', 'vct', '#ffffff', 2.4, 0, 1., 1.); mat('mat_checker_bw', 'vct_bw', '#ffffff', 2.4, 0, 1., 1., nset='vct'); mat('mat_lino', 'lino', '#ffffff', 2., 0, 1., 1.); mat('mat_lino_hosp', 'terrazzotint', '#b9cfc4', 2., 0, .9, .3)
mat('mat_carpet_cinema', 'carpet_cinema', '#ffffff', 2., 0, .3, 1.); mat('mat_carpet_arcade', 'carpet_arcade', '#ffffff', 2.4, 0, .3, 1.); mat('mat_playmat', 'mats_play', '#ffffff', 2., 0, .9, 1.)
for k, c in dict(taupe='#b59b84', navy='#33446e', grey='#7d7a78', teal='#47645f', red='#8f2434', green='#4e6b46').items(): mat('mat_carpet_' + k, 'carpet', c, 1.5, 0, .3, 1.)
mat('mat_concrete', 'concrete', '#a8a498', 3., 0, .6, 1.); mat('mat_concrete_floor', 'concretefloor', '#d8d2c4', 3., 0, .8, 1.); mat('mat_concrete_dark', 'concrete', '#5f5c57', 3., 0, .6, 1.); mat('mat_epoxy_red', 'concretefloor', '#8a5546', 3., 0, 1., .8); mat('mat_epoxy_green', 'concretefloor', '#74866f', 3., 0, 1., .8)
mat('mat_brick_paint', 'block', '#c9c1aa', 2.4, 0, 1., 1.); mat('mat_block_bottle', 'block', '#44574b', 2.4, 0, 1.1, 1.); mat('mat_block_oxblood', 'block', '#6a4238', 2.4, 0, 1.1, 1.); mat('mat_block_stone', 'block', '#a99d84', 2.4, 0, 1., 1.); mat('mat_block_slate', 'block', '#4a5558', 2.4, 0, 1.1, 1.); mat('mat_block_ochre', 'block', '#94763f', 2.4, 0, 1.1, 1.); mat('mat_block_olive', 'block', '#5d5c42', 2.4, 0, 1.1, 1.); mat('mat_vct_stone', 'vct_plain', '#cbbfa4', 2.4, 0, 1., 1., nset='vct'); mat('mat_vct_olive', 'vct_plain', '#77755a', 2.4, 0, 1., 1., nset='vct'); mat('mat_wall_straw', 'paint', '#b29c6c', 3., 0, .9, 1.); mat('mat_wall_setcoral', 'paint', '#dc5f48', 3., 0, .8, 1.); mat('mat_wall_setmustard', 'paint', '#e6a624', 3., 0, .8, 1.); mat('mat_brick_red', 'brick', '#a4573f', 1.6, 0, .6, 1.); mat('mat_brick_dark', 'brick', '#5a5048', 1.6, 0, .7, 1.)
mat('mat_stone', 'stone', '#e6d8c2', 2., 0, .7, 1.2); mat('mat_adobe', 'adobe', '#eadcc4', 2.2, 0, .6, 1.4); mat('mat_terracotta', 'terracotta', '#ffffff', 1.8, 0, .8, 1.); mat('mat_soil', 'soil', '#c8b49c', 1.2, 0, .5, 1.); mat('mat_osb', 'osb', '#ffffff', 1.5, 0, .7, 1.); mat('mat_cardboard', 'cardboard', '#ffffff', 1., 0, .6, 1.); mat('mat_foam', 'foam', '#4c4a50', .8, 0, .4, 1.3); mat('mat_wool', 'foam', '#8f8878', 1.6, 0, .3, .8); mat('mat_brick_boiler', 'brick', '#8b7063', 1.6, 0, .7, 1.); mat('mat_concrete_wet', 'concretefloor', '#8f8a80', 3., 0, 1.25, .9)
mat('mat_travertine', 'travertine', '#ffffff', 2., 0, 1., .5); mat('mat_marble_black', 'marbleblk', '#ffffff', 2., 0, 1.05, .4)
# --- tiles
# glazed wall tile, 10 cm squares on 1.6 m. New names are the plain ones; the mosaic names stay for the zone files
GZ = dict(nset='glaze', mset='glaze')
for k, t, c in (('cream', 'cream', '#ffffff'), ('oxblood', 'oxblood', '#ffffff'), ('bottle', 'bottle', '#ffffff'), ('bone', 'bone', '#ffffff'), ('honey', 'cream', '#ab8456'), ('slate', 'bone', '#4b5560'), ('black', 'bone', '#2e2b2a')): mat('mat_glaze_' + k, 'glaze_' + t, c, 1.6, 0, 1., 1., **GZ)
for k, t, c in (('teal', 'bottle', '#ffffff'), ('coral', 'oxblood', '#ffffff'), ('mustard', 'cream', '#ab8456'), ('white', 'bone', '#ffffff'), ('navy', 'bone', '#4b5560'), ('pink', 'bone', '#c7a294'), ('sage', 'bone', '#a4ab90')): mat('mat_mosaic_' + k, 'glaze_' + t, c, 1.6, 0, 1., 1., **GZ)
mat('mat_tile_white', 'glaze_bone', '#ffffff', 1.6, 0, 1., 1., **GZ); mat('mat_tile_mint', 'glaze_bone', '#aebfae', 1.6, 0, 1., 1., **GZ); mat('mat_tile_grime', 'glaze_bone', '#cfc6b0', 2.4, 0, .85, 1.2, **GZ); mat('mat_tile_dark', 'glaze_bone', '#423f40', 2.4, 0, .9, 1., **GZ)
# --- wood, metal, fabric
for k, c in dict(oak='#d9a066', cherry='#a4552f', walnut='#6a4028', white='#ece6da', teal='#3f625c').items(): mat('mat_wood_' + k, 'veneer', c, 1.5, 0, 1., .8, nset='oak', mset='oak')
mat('mat_wood_smoked', 'oak', '#ffffff', 1.5, 0, 1., 1.); mat('mat_wood_black', 'oak', '#6a5a50', 1.5, 0, 1., 1.)
mat('mat_brass', 'brasswork', '#bd9558', 1., .92, 1., .8); mat('mat_steel', 'steelwork', '#bcbcba', 1., .92, .95, .8, nset='brasswork', mset='brasswork'); mat('mat_darkmetal', 'brushed', '#4d4f55', 1., .85, .85, .6, nset='brasswork', mset='brasswork'); mat('mat_chrome', 'smooth', '#e4e6ea', 1., 1., 1.25, .2)
mat('mat_duct', 'brushed', '#a5a9a8', 1.5, .8, .8, 1.); mat('mat_corrugated', 'corrugated', '#aeb0ab', 1.5, .7, .9, 1.); mat('mat_rust', 'rust', '#a58d80', 1.5, .35, .8, 1.); mat('mat_diamond', 'diamond', '#6f7276', 1., .8, .9, 1.)
for k, c in dict(yellow='#f2b51d', red='#d2372c', teal='#1f9a95', white='#f3f0e8', black='#1b1b1f', blue='#2f62c4', green='#3f9a4c', orange='#ee7a22', pink='#ef6f9c', cream='#efdfbd', purple='#6a45b8', grey='#8b8d90', navy='#22335f', mint='#a5dcc6', brown='#5d3a28', charcoal='#3a3b41').items():
    mat('mat_plastic_' + k, 'smooth', c, 1., 0, 1., .5)
for k, c in dict(green='#55705e', grey='#8b8d86', yellow='#a07c38', red='#83342a', blue='#43556a', cream='#cfc4a6', ochre='#94763f', black='#26262a', bottle='#2c3f35', oxblood='#54302a').items(): mat('mat_metalpaint_' + k, 'laminate', c, 1.2, .15, .95, 1.)
for k, c in dict(oxblood='#6b3a30', bottle='#36503f', cream='#d2c5a5', ochre='#a07f48', slate='#5a676f', brown='#5a4231', stone='#b7aa8e', smoke='#4c463d', rust='#87533b').items(): mat('mat_enamel_' + k, 'laminate', c, 1.2, 0, 1.15, 1.)
for k, c in dict(red='#8e1424', plum='#5b1c40', teal='#2d5250', gold='#a87a30', blue='#2c3a5c', black='#17151a', cream='#dccdb0', white='#ece9e2').items(): mat('mat_velvet_' + k, 'velvet', c, 1., 0, .4, 1.)
for k, c in dict(red='#a8262a', teal='#2a8784', mustard='#a9803c', black='#232226', bottle='#33503f', oxblood='#64322a').items(): mat('mat_vinyl_' + k, 'leather', c, .8, 0, 1., 1.)
mat('mat_rubber', 'rubber', '#26262a', 1., 0, .7, 1.); mat('mat_leaf', 'smooth', '#3d5f38', 1., 0, .72, .5); mat('mat_leaf_dark', 'smooth', '#2b4632', 1., 0, .72, .5); mat('mat_leaf_light', 'smooth', '#6d7d49', 1., 0, .7, .5); mat('mat_wax', 'smooth', '#efe6cf', 1., 0, .6, .5)
mat('mat_wallpaint_blue', 'wallpaint', '#4f6f95', 2., 0, .7, 1.); mat('mat_wallpaint_cream', 'wallpaint', '#ecdfc2', 2., 0, .7, 1.); mat('mat_wallpaper_mom', 'wallpaper_mom', '#ffffff', 1.2, 0, .6, 1.); mat('mat_asphalt', 'concretefloor', '#4a4a50', 3., 0, .7, 1.)
# --- atlases (uv given explicitly in 0..1)
mat('mat_posters', 'posters', '#ffffff', 1., 0, 1., .3, nset='smooth', mset='smooth'); emi('emi_posters', '#ffffff', 2.2, set='posters', light=True); emi('emi_screens', '#ffffff', 2.4, set='screens', light=True)
M['emi_posters']['etex'] = 'posters'; M['emi_screens']['etex'] = 'screens'
# --- emissives. light=False: the lamp geometry only glows, energy comes from hidden area lights in the bake
emi('emi_screen_cinema', '#cfdcf2', 2.0, light=False); emi('emi_panel_warm', '#ffe3b3', 5., light=False); emi('emi_cove', '#ffd08a', 4.5, light=False); emi('emi_tube_cool', '#dff0e6', 6., light=False); emi('emi_tungsten', '#ffc173', 14., light=False); emi('emi_bulb', '#ffcf7d', 9., light=False); emi('emi_skylight_glow', '#ffdca0', 3., light=False)
for k, c, e in (('red', '#ff3a26', 5.), ('teal', '#1fe0cf', 4.5), ('yellow', '#ffbe26', 6.), ('white', '#fff1d6', 5.5), ('pink', '#ff4f9a', 5.), ('blue', '#3c7bff', 5.5), ('orange', '#ff7a22', 5.5), ('green', '#46e070', 4.5), ('purple', '#9a55ff', 5.5)): emi('emi_sign_' + k, c, e)
emi('emi_em_exit', '#22ff77', 2.2, 'emer'); emi('emi_em_lamp', '#e9f2ff', .02, 'emer', light=False); M['emi_em_lamp']['head'] = 8.; emi('emi_em_strip', '#c9d3a4', .10, 'emer', light=False, base='#8f927c'); emi('emi_em_red', '#ff2314', 4., 'emer'); emi('emi_em_candle', '#ffb14a', 10., 'emer', light=False)
def tile(n): return M[n]['tile']

emi('emi_sky', '#6f8fd8', .7, 'emer', light=False); emi('emi_door_gap', '#ffb468', 6., light=False); emi('emi_led_blue', '#4a7dff', 5., light=False)
for k, c in dict(navy='#26324f', cream='#e2d6bd', red='#9c2f2c', teal='#2f7f80', mustard='#d99a2c', black='#1d1d22', plaid='#7d3b3b', white='#e9e5da', grey='#6e7076').items(): mat('mat_cloth_' + k, 'velvet', c, .8, 0, .2, 1.)
mat('mat_paper', 'smooth', '#f4f0e4', 1., 0, .4, .3); mat('mat_paper_yellow', 'smooth', '#f3dc6a', 1., 0, .4, .3); mat('mat_wrap', 'smooth', '#cfd8dc', 1., 0, 1.2, .3)
M['mat_wrap']['alpha'] = .25; mat('mat_glass', 'smooth', '#bfe0d8', 1., 0, 1.25, 0.); M['mat_glass']['alpha'] = .08
# names that the prop library also uses: my versions are exported under another name
ALIAS = {k: k + '_env' for k in ('mat_cardboard', 'mat_steel', 'mat_velvet_black', 'mat_velvet_red', 'mat_wood_white')}
for k, v in ALIAS.items(): M[v] = M[k]
emi('emi_monitor', '#9fbcff', 1.6, light=False)
