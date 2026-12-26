"""Shared material table. mat_* = PBR, emi_* = emissive (emi_em_* belongs to the emergency layer).
M[name] = dict(set, col, tile[m], metal, smooth[multiplier on mask.a], nstr, emi, estr[radiance], layer, light)"""
M = {}
def mat(n, set, col='#ffffff', tile=2., metal=0., smooth=1., nstr=1., **k): M[n] = dict(set=set, col=col, tile=tile, metal=metal, smooth=smooth, nstr=nstr, emi=None, estr=0., layer=None, **k)
def emi(n, col, estr=5., layer='main', set='smooth', light=True, base='#ffffff', tile=1.): M[n] = dict(set=set, col=base, tile=tile, metal=0., smooth=.8, nstr=.3, emi=col, estr=estr, layer=layer, light=light)
# --- painted plaster walls (2 m tile = 512 px/m)
for k, c in dict(cream='#f1e3c4', peach='#eeb48f', teal='#2f8a88', tealdk='#1f5f63', mustard='#e6a624', coral='#dc5f48', white='#f0ede2', mauve='#a9789a', navy='#26365e', purple='#4b2f7a', plum='#4a1f38', sage='#93a786',
                 service='#a9ad97', servlow='#5b7468', grime='#8d8a7a', black='#17171b', burgundy='#6d1a2b', sky='#7fb7cf', pink='#e88ca2', police='#c9c6b4', policelow='#58708a', hosp='#dfe8df', hosplow='#8fbfb2', viral='#e9e6ee').items(): mat('mat_wall_' + k, 'plaster', c, 2., 0, .9, .7)
mat('mat_ceil_white', 'plaster', '#f6f0e2', 2., 0, .7, .5); mat('mat_ceil_tile', 'ceiltile', '#fbf6ea', 2.4, 0, .5, 1.); mat('mat_ceil_black', 'plaster', '#0e0e12', 2., 0, .5, .8); mat('mat_ceil_concrete', 'concrete', '#8b877c', 3., 0, .5, 1.)
# --- terrazzo + floors
mat('mat_terrazzo_cream', 'terrazzo', '#fff3dd', 2.0, 0, 1.05, .5)
for k, c in dict(teal='#2f9a96', coral='#e2694e', mustard='#eab13a', charcoal='#4a4a52', mauve='#a97fa6', sage='#8fb08e').items(): mat('mat_terrazzo_' + k, 'terrazzotint', c, 2.0, 0, 1.05, .5)
mat('mat_parquet', 'parquet', '#ffffff', 2., 0, 1., 1.); mat('mat_parquet_dark', 'parquet', '#9c6a48', 2., 0, 1., 1.); mat('mat_planks', 'planks', '#ffffff', 2., 0, 1., 1.); mat('mat_planks_old', 'oldplanks', '#cfc0ae', 2., 0, .8, 1.); mat('mat_stage_black', 'planks', '#3a3230', 2., 0, .7, 1.)
mat('mat_checker', 'checker', '#ffffff', 1.6, 0, 1., 1.); mat('mat_checker_bw', 'checker_bw', '#ffffff', 1.6, 0, 1., 1., nset='checker'); mat('mat_lino', 'lino', '#ffffff', 2., 0, 1., 1.); mat('mat_lino_hosp', 'terrazzotint', '#b9cfc4', 2., 0, .9, .3)
mat('mat_carpet_cinema', 'carpet_cinema', '#ffffff', 2., 0, .3, 1.); mat('mat_carpet_arcade', 'carpet_arcade', '#ffffff', 2.4, 0, .3, 1.); mat('mat_playmat', 'mats_play', '#ffffff', 2., 0, .9, 1.)
for k, c in dict(taupe='#b59b84', navy='#33446e', grey='#7d7a78', teal='#3a7f80', red='#8f2434', green='#4e6b46').items(): mat('mat_carpet_' + k, 'carpet', c, 1.5, 0, .3, 1.)
mat('mat_concrete', 'concrete', '#a8a498', 3., 0, .6, 1.); mat('mat_concrete_floor', 'concretefloor', '#d8d2c4', 3., 0, .8, 1.); mat('mat_concrete_dark', 'concrete', '#5f5c57', 3., 0, .6, 1.); mat('mat_epoxy_red', 'concretefloor', '#c46a55', 3., 0, 1., .8); mat('mat_epoxy_green', 'concretefloor', '#8fae95', 3., 0, 1., .8)
mat('mat_brick_paint', 'brick', '#c9c3ae', 1.6, 0, .8, 1.); mat('mat_brick_red', 'brick', '#a4573f', 1.6, 0, .6, 1.); mat('mat_brick_dark', 'brick', '#5a5048', 1.6, 0, .7, 1.)
mat('mat_stone', 'stone', '#e6d8c2', 2., 0, .7, 1.2); mat('mat_adobe', 'adobe', '#eadcc4', 2.2, 0, .6, 1.4); mat('mat_terracotta', 'terracotta', '#ffffff', 1.8, 0, .8, 1.); mat('mat_soil', 'soil', '#c8b49c', 1.2, 0, .5, 1.); mat('mat_osb', 'osb', '#ffffff', 1.5, 0, .7, 1.); mat('mat_cardboard', 'cardboard', '#ffffff', 1., 0, .6, 1.); mat('mat_foam', 'foam', '#4c4a50', .8, 0, .4, 1.3)
mat('mat_travertine', 'travertine', '#ffffff', 2., 0, 1., .5); mat('mat_marble_black', 'marbleblk', '#ffffff', 2., 0, 1.05, .4)
# --- tiles
for k, c in dict(teal='#2c8f8d', coral='#df6a50', mustard='#ecb03a', white='#f4f1e8', navy='#2d3f70', pink='#ea9aa8', sage='#a9c0a4').items(): mat('mat_mosaic_' + k, 'tilesmall', c, 1.0, 0, 1., 1.)
mat('mat_tile_white', 'tile', '#f6f3ea', 1.2, 0, 1., 1.); mat('mat_tile_mint', 'tile', '#b5d6c8', 1.2, 0, 1., 1.); mat('mat_tile_grime', 'tilegrime', '#e8e6da', 1.2, 0, 1., 1.); mat('mat_tile_dark', 'tile', '#4d4a52', 1.2, 0, 1., 1.)
# --- wood, metal, fabric
for k, c in dict(oak='#d9a066', cherry='#a4552f', walnut='#6a4028', white='#ece6da', teal='#3a8683').items(): mat('mat_wood_' + k, 'veneer', c, 1.5, 0, 1.1, .8)
mat('mat_brass', 'brushed', '#e8b04a', 1., .92, 1.0, .5); mat('mat_steel', 'brushed', '#c9cbcc', 1., .92, .95, .5); mat('mat_darkmetal', 'brushed', '#4d4f55', 1., .85, .85, .6); mat('mat_chrome', 'smooth', '#e4e6ea', 1., 1., 1.25, .2)
mat('mat_duct', 'brushed', '#a5a9a8', 1.5, .8, .8, 1.); mat('mat_corrugated', 'corrugated', '#aeb0ab', 1.5, .7, .9, 1.); mat('mat_rust', 'rust', '#ffffff', 1.5, .35, .8, 1.); mat('mat_diamond', 'diamond', '#6f7276', 1., .8, .9, 1.)
for k, c in dict(yellow='#f2b51d', red='#d2372c', teal='#1f9a95', white='#f3f0e8', black='#1b1b1f', blue='#2f62c4', green='#3f9a4c', orange='#ee7a22', pink='#ef6f9c', cream='#efdfbd', purple='#6a45b8', grey='#8b8d90', navy='#22335f', mint='#a5dcc6', brown='#5d3a28', charcoal='#3a3b41').items():
    mat('mat_plastic_' + k, 'smooth', c, 1., 0, 1., .5)
for k, c in dict(green='#5f8f70', grey='#8e9490', yellow='#e0a81e', red='#a92f26', blue='#35588a', cream='#d8cfb4', black='#26272b').items(): mat('mat_metalpaint_' + k, 'smooth', c, 1.2, .15, .8, 1.)
for k, c in dict(red='#8e1424', plum='#5b1c40', teal='#1f6a6c', gold='#c98a24', blue='#2a3f86', black='#17151a', cream='#dccdb0', white='#ece9e2').items(): mat('mat_velvet_' + k, 'velvet', c, 1., 0, .4, 1.)
for k, c in dict(red='#a8262a', teal='#2a8784', mustard='#dd9a28', black='#232226').items(): mat('mat_vinyl_' + k, 'leather', c, .8, 0, 1., 1.)
mat('mat_rubber', 'rubber', '#26262a', 1., 0, .7, 1.); mat('mat_leaf', 'smooth', '#3f8a3e', 1., 0, .9, .5); mat('mat_leaf_dark', 'smooth', '#23603a', 1., 0, .9, .5); mat('mat_leaf_light', 'smooth', '#7fb04a', 1., 0, .9, .5); mat('mat_wax', 'smooth', '#efe6cf', 1., 0, .6, .5)
mat('mat_wallpaint_blue', 'wallpaint', '#4f6f95', 2., 0, .7, 1.); mat('mat_wallpaint_cream', 'wallpaint', '#ecdfc2', 2., 0, .7, 1.); mat('mat_wallpaper_mom', 'wallpaper_mom', '#ffffff', 1.2, 0, .6, 1.); mat('mat_asphalt', 'concretefloor', '#4a4a50', 3., 0, .7, 1.)
# --- atlases (uv given explicitly in 0..1)
mat('mat_posters', 'posters', '#ffffff', 1., 0, 1., .3, nset='smooth', mset='smooth'); emi('emi_posters', '#ffffff', 2.2, set='posters', light=True); emi('emi_screens', '#ffffff', 2.4, set='screens', light=True)
M['emi_posters']['etex'] = 'posters'; M['emi_screens']['etex'] = 'screens'
# --- emissives. light=False: the lamp geometry only glows, energy comes from hidden area lights in the bake
emi('emi_screen_cinema', '#cfdcf2', 2.0, light=False); emi('emi_panel_warm', '#ffe3b3', 5., light=False); emi('emi_cove', '#ffd08a', 4.5, light=False); emi('emi_tube_cool', '#dff0e6', 6., light=False); emi('emi_tungsten', '#ffc173', 14., light=False); emi('emi_bulb', '#ffcf7d', 9., light=False); emi('emi_skylight_glow', '#ffdca0', 3., light=False)
for k, c, e in (('red', '#ff3a26', 5.), ('teal', '#1fe0cf', 4.5), ('yellow', '#ffbe26', 6.), ('white', '#fff1d6', 5.5), ('pink', '#ff4f9a', 5.), ('blue', '#3c7bff', 5.5), ('orange', '#ff7a22', 5.5), ('green', '#46e070', 4.5), ('purple', '#9a55ff', 5.5)): emi('emi_sign_' + k, c, e)
emi('emi_em_exit', '#22ff77', 2.2, 'emer'); emi('emi_em_lamp', '#e9f2ff', 12., 'emer', light=False); emi('emi_em_strip', '#bcd4ff', 1.0, 'emer'); emi('emi_em_red', '#ff2314', 4., 'emer'); emi('emi_em_candle', '#ffb14a', 10., 'emer', light=False)
def tile(n): return M[n]['tile']

emi('emi_sky', '#6f8fd8', .7, 'emer', light=False); emi('emi_door_gap', '#ffb468', 6., light=False); emi('emi_led_blue', '#4a7dff', 5., light=False)
for k, c in dict(navy='#26324f', cream='#e2d6bd', red='#9c2f2c', teal='#2f7f80', mustard='#d99a2c', black='#1d1d22', plaid='#7d3b3b', white='#e9e5da', grey='#6e7076').items(): mat('mat_cloth_' + k, 'velvet', c, .8, 0, .2, 1.)
mat('mat_paper', 'smooth', '#f4f0e4', 1., 0, .4, .3); mat('mat_paper_yellow', 'smooth', '#f3dc6a', 1., 0, .4, .3); mat('mat_wrap', 'smooth', '#cfd8dc', 1., 0, 1.2, .3)
M['mat_wrap']['alpha'] = .25; mat('mat_glass', 'smooth', '#bfe0d8', 1., 0, 1.25, 0.); M['mat_glass']['alpha'] = .08
# names that the prop library also uses: my versions are exported under another name
ALIAS = {k: k + '_env' for k in ('mat_cardboard', 'mat_steel', 'mat_velvet_black', 'mat_velvet_red', 'mat_wood_white')}
for k, v in ALIAS.items(): M[v] = M[k]
emi('emi_monitor', '#9fbcff', 1.6, light=False)
