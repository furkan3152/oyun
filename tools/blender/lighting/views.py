"""The key frames: where the camera stands, which rooms it needs, who stands in them, and which beats are developed from it."""
F_A, F_B, M_A = 'Monsters/Mannequins/Mannequin_F_A', 'Monsters/Mannequins/Mannequin_F_A', 'Monsters/Mannequins/Mannequin_F_A'
PEEKY, DANNY = 'Monsters/Peeky/Peeky', 'Humans/Danny/Danny'
def hand(eye, look, side=.22, down=.28):
    """a lamp held in the right hand of whoever looks through this camera"""
    import math
    d = [b - a for a, b in zip(eye, look)]; n = math.hypot(*d); d = [v / n for v in d]; r = (-d[2], 0, d[0]); p = [eye[0] + r[0] * side + d[0] * .2, eye[1] - down, eye[2] + r[2] * side + d[2] * .2]; q = [b - a for a, b in zip(p, look)]; m = math.hypot(*q); return dict(pos=p, dir=[v / m for v in q])
V = {}
def view(n, eye, look, **k): V[n] = dict(eye=eye, look=look, **k); V[n].setdefault('move', {}); [V[n]['move'].setdefault(i, hand(eye, k.get('torch_at', look))) for i in ('torch', 'phone_torch')]
view('street', (-9.6, 1.65, 1.9), (-22, 1.95, -6.4), lens=19, far=38, zones=['concourse_g', 'concourse_f', 'bellamys'], develop=['c1.02', 'c1.09', 'c2.01', 'c2.06', 'c4.01', 'c5.21', 'c5.03'], lit={'vending_1': 'vend_g'}, torch_at=(-19, .6, -4.6))
import math, random
rnd = random.Random(61)
view('under', (9.5, 1.62, -1.4), (22.1, 1.75, -4.5), lens=36, far=32, zones=['concourse_g', 'concourse_f'], people=[(PEEKY, (22.7, 0, -4.7), 90)], develop=['c2.06', 'c2.06+dead'], variants={'dead': {'last_lamp': 0}}, without={'c2.06': ['torch']}, lit={'vending_1': 'vend_g'})
view('rail', (3.6, 6.85, 6.3), (-17., 1.0, -8.6), lens=17, far=36, zones=['concourse_f', 'concourse_g', 'bellamys', 'arcade', 'playhouse'], develop=['c2.23', 'state:closed_night', 'state:cut'], extra={'c2.23': {'cab_b': 1, 'cab_h': 1, 'cab_e': 1, 'win_bell_l': 1}, 'closed_night': dict(moon_roof=1, win_bell_l=1, win_bell_r=1, win_toys=1, play_night=1, starlite=1, vend_g=1), 'cut': dict(moon_roof=1, vend_g=1)}, lit={'vending_1': 'vend_g', 'vending_2': 'vend_f', 'nowshowing': 'starlite'})
view('shelf', (.4, 1.6, -19.2), (6.9, 1.2, -14.7), lens=25, far=16, zones=['toy_kingdom', 'concourse_g'], crowd=[('Monsters/Mannequins/Contestant_3', [(4.3, 0, -15.3, 5)])], develop=['c2.04', 'c2.04+alone'], variants={'alone': {'torch': 0}})
view('stall', (15.36, .15, 18.98), (15.66, .36, 15.0), lens=19, far=10, zones=[], stand=['wc_g_women', 'restrooms'], people=[(PEEKY, (15.8, 0, 16.9), 172)], develop=['c2.22', 'c2.22+dark'], variants={'dark': dict(wc_in=0, wc_stalls=0, wc_lobby=0, **{'main:wc_g_women': 0, 'main:restrooms': 0})}, room='wc_g_women')
view('bulb', (-29.6, -3.42, .35), (-17., -3.4, -.05), lens=26, far=24, zones=['svc_west', 'svc_w'], crowd=[('Monsters/Mannequins/Contestant_1', [(-18.6, -5, .15, 90)])], develop=['c3.01', 'c3.01+off'], variants={'off': {'bulb': 0}}, without={'c3.01': ['torch']})
R61 = [(x + rnd.uniform(-.25, .25), -5, z + rnd.uniform(-.25, .25), rnd.gauss(0, 14) + math.degrees(math.atan2(-(-20.5 - x), -(-4.4 - z)))) for z in (-8.1, -10.2, -13.2, -15.2) for x in (-23.8, -22.4, -21.3, -18.2, -17.1, -15.9, -14.2, -12.9)]
view('store', (-19.6, -3.4, -4.1), (-18.4, -3.75, -13.5), lens=20, far=20, zones=['mannequin_storage'], crowd=[('Monsters/Mannequins/Mannequin_F_A', R61[::2]), ('Monsters/Mannequins/Mannequin_M_A', R61[1::2])], develop=['c3.02', 'c3.02+next'], variants={'next': dict(cord_2=0, cord_3=1, cord_4=1)}, torch_at=(-20.6, -4.9, -7.2))
view('chapel', (1.1, -3.4, 6.1), (-.7, -3.05, -6), lens=20, far=16, zones=['chapel'], develop=['c3.05', 'c5.04'])
view('studio', (1.5, -3.4, -11.7), (-.4, -3.0, -23), lens=21, far=16, zones=['studio_1996'], people=[(PEEKY, (1.2, -5, -18.6), 190)], develop=['c0.01', 'c3.09'])
ENG = [(23.6, -5, -5.2, 150), (18.4, -5, -6.1, 200), (25.6, -5, -9.6, 120), (17.4, -5, -10.8, 215), (28.3, -5, -7.4, 110), (15., -5, -8.6, 225), (24.4, -5, -13.4, 130), (27.8, -5, -12.6, 115), (15.6, -5, -14.9, 205), (19.6, -5, -4.5, 175), (22.6, -5, -18.4, 150), (14.1, -5, -5.4, 235)]
view('engine', (12.7, -3.42, -2.9), (24.5, -3.5, -14.5), lens=19, far=26, zones=['generator'], crowd=[('Monsters/Mannequins/Mannequin_F_A', ENG[::3]), ('Monsters/Mannequins/Mannequin_M_A', ENG[1::3]), ('Monsters/Mannequins/Contestant_5', ENG[2::3])], develop=['c3.08'])
view('engine0', (12.7, -3.42, -2.9), (24.5, -3.5, -14.5), lens=19, far=26, zones=['generator'], develop=['c3.07'], torch_at=(20, -4.1, -10))
view('home', (-14.35, 6.6, -33.5), (-17.3, 6.0, -37.6), lens=18, far=26, zones=[], stand=['home_floor'], people=[(PEEKY, (-16.35, 5, -36.85), 35)], develop=['c4.21', 'c4.21+out'], variants={'out': {'lamp_home_14': 0}}, without={'c4.21': ['torch']}, room='home_floor')
view('park', (50.6, -3.42, 2.4), (62, -3.95, 5.2), lens=18, far=34, zones=[], stand=['car_park'], people=[(PEEKY, (65.4, -5, .2), 75)], develop=['c4.24', 'c4.24+alone', 'c4.24+none'], variants={'alone': dict(bay_other=0, bay_other_2=0), 'none': dict(bay_player=0, bay_other=0, bay_other_2=0)}, room='car_park')
def salon_paper(S, L):
    m = S.paper()
    for w in ('w_salon_l', 'w_salon_r'): q = L['windows'][w]; a, b = q['rect'][0], q['rect'][2]; S.quad(w, [(a, q['y0'], -4.0), (b, q['y0'], -4.0), (b, q['y1'], -4.0), (a, q['y1'], -4.0)], m)
view('salon', (42.3, 1.6, 2.7), (37.4, 1.45, -4.2), lens=20, far=20, zones=[], stand=['ew_street', 'ew_salon'], people=[(PEEKY, (39.75, 0, -5.3), 180)], develop=['c4.23'], without={'c4.23': ['torch']}, build=salon_paper, room='ew_street')
def slats(gap):
    def shutter(S, L):
        y = gap
        while y < 3.0: S.box('slat', (-2.5, y, 23.62), (2.5, min(y + .092, 3.02), 23.66), 'mat_steel', 'set'); y += .1
        S.box('ground', (-9, -.12, 24.1), (9, -.02, 60), 'mat_concrete', 'set')
    return shutter
view('crank', (-1.7, 1.45, 17.2), (.5, .55, 24), lens=22, far=16, zones=['entrance'], develop=['c4.01', 'c5.01'], build=slats(.13), glows=[('gap_doors', [(-3, -.02, 25.4), (3, -.02, 25.4), (3, .9, 25.4), (-3, .9, 25.4)], '#86aef0', 1.1)], room='entrance', without={'c4.01': ['torch']})
view('door', (-1.7, 1.45, 17.2), (.5, 1.05, 24), lens=22, far=16, zones=['entrance'], develop=['c5.07'], people=[(DANNY, (.35, 0, 22.3), 180, dict(pose='STAND'))], build=slats(1.9), glows=[('gap_doors_2', [(-14, -1, 58), (14, -1, 58), (14, 9, 58), (-14, 9, 58)], '#a9c4ee', 1.3)], room='entrance')
view('arcade', (17.4, 6.6, -14.9), (25.4, 5.95, -20.9), lens=20, far=22, zones=['arcade'], crowd=[('Monsters/Mannequins/Contestant_2', [(21.9, 5, -17.9, 150)]), ('Monsters/Mannequins/Contestant_6', [(26.4, 5, -19.6, 70)])], develop=['c2.07', 'c2.07+two', 'c2.07+one'], variants={'two': dict(cab_a=1, cab_e=1, cab_b=0, cab_c=0, cab_d=0, cab_f=0, cab_g=0, cab_h=0), 'one': dict(cab_a=0, cab_e=0, cab_b=0, cab_c=0, cab_d=1, cab_f=0, cab_g=0, cab_h=0)}, without={'c2.07': ['torch']}, lit={'arcade_cabinet': 'cab_a', 'arcade_arcade_1_3': 'cab_b', 'arcade_arcade_2_3': 'cab_c', 'arcade_arcade_1_6': 'cab_d', 'arcade_arcade_1_8': 'cab_e', 'arcade_arcade_3_1': 'cab_f', 'arcade_arcade_2_7': 'cab_g'})
SEATS = [(x + .15, 4.52, z, 90 + rnd.gauss(0, 3)) for x in (-24.1, -22.7, -21.4, -20., -18.6, -17.3, -15.9) for z in (-22.4, -21.6, -20.8, -19.2, -18.4, -17.7) if rnd.random() < .82]
view('film', (-12.9, 6.75, -19.4), (-30.8, 6.95, -20.1), lens=23, far=22, zones=['cinema'], crowd=[('Monsters/Mannequins/Mannequin_F_A', SEATS[::2]), ('Monsters/Mannequins/Mannequin_M_A', SEATS[1::2])], develop=['c4.06', 'c4.06+dark'], variants={'dark': dict(beam=.3, screen=.3)}, glows=[('screen', [(-30.55, 5.9, -17.2), (-30.55, 5.9, -22.8), (-30.55, 8.7, -22.8), (-30.55, 8.7, -17.2)], '#f4f0e4', .75)])
def panes():
    """the glass roof from above: bars between panes, brighter where a street lamp burns under them"""
    out = []
    for i in range(9):
        for j in range(5):
            x, z = -9 + i * 2, -5 + j * 2; k = max(.10, .62 * math.exp(-((x + 5) ** 2 + (z - 3) ** 2) / 34) + .42 * math.exp(-((x - 7) ** 2 + (z + 4) ** 2) / 22)); out.append(('roof_glass', [(x + .06, 13.12, z + .06), (x + 1.94, 13.12, z + .06), (x + 1.94, 13.12, z + 1.94), (x + .06, 13.12, z + 1.94)], '#e9e2c2', round(k, 3)))
    return out
def sky():
    """half an hour before the first blue: paler over the parapet, slate above"""
    H = [(8, 15, '#7f95b4', .42), (15, 21, '#6d84a8', .37), (21, 28, '#5b729a', .33), (28, 37, '#4b618a', .29), (37, 50, '#3c5079', .26), (50, 70, '#2f4166', .23), (70, 130, '#253455', .2)]; out = []
    for a, b, h, k in H: out += [('sky_edge', [(-130, a, -90), (60, a, -90), (60, b, -90), (-130, b, -90)], h, k), ('sky_edge', [(-90, a, 90), (-90, a, -130), (-90, b, -130), (-90, b, 90)], h, k)]
    return out
view('roof', (15.6, 14.05, 9.0), (-1.5, 13.95, -2.2), lens=20, far=40, zones=[], stand=['roof'], people=[(DANNY, (11.2, 13, 4.2), 128, dict(pose='PHONE'))], develop=['c4.10'], glows=panes() + sky(), room='roof')
V['roof']['move']['phone_mom'] = dict(pos=[10.86, 14.2, 4.5])
