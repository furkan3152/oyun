"""The plan of the mall in the lower part of the menu's board, scratched into the felt in 1992 and never brought up to date; and a brighter head strip for the board: python menu_plan.py
Same scale and origin as MainMenu.PlanAt (UI/Views/SceneViews.cs)."""
import os, json, random, numpy as np
from PIL import Image, ImageDraw, ImageFilter
R = os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../..'); UI = R + '/game/Assets/Art/UI'
X0, Z0, W, H = -38, -26, 121, 52; K = 9; SS = 3
def plan():
    rooms = json.load(open(R + '/tools/world/layout_next.json'))['rooms']; q = K * SS; im = Image.new('L', (W * q, H * q)); d = ImageDraw.Draw(im); rnd = random.Random(1992)
    def outline(r, v, w):
        x0, z0, x1, z1 = [(a - o) * q for a, o in zip(r, (X0, Z0, X0, Z0))]; d.rectangle((x0, z0, x1, z1), outline=v, width=w)
    shut = [r['rect'] for n, r in rooms.items() if r['storey'] == 'G' and n.startswith('ew_') and n not in ('ew_rear', 'ew_link', 'ew_end')]; open_ = [rooms[n]['rect'] for n in ('concourse_g', 'bellamys', 'toy_kingdom', 'volthouse', 'coffee', 'closed_shop_a', 'closed_shop_b', 'restrooms', 'entrance')]
    for r in shut: outline(r, 74, 4)
    for r in open_: outline(r, 168, 6)
    for x in range(-24, 30, 12): cx, cz = (x + 3 - X0) * q, -Z0 * q; d.ellipse((cx - 14, cz - 14, cx + 14, cz + 14), outline=120, width=4)      # what stood in the middle
    for x in (31.0,): d.rectangle(((x - X0) * q - 6, (-4 - Z0) * q, (x - X0) * q + 6, (4 - Z0) * q), fill=168)      # the shutter of the wing
    a = np.asarray(im.filter(ImageFilter.GaussianBlur(1.1)).resize((W * K, H * K), Image.LANCZOS), np.float32) / 255; g = np.random.default_rng(7); n = np.asarray(Image.fromarray((g.random((H * K // 5, W * K // 5)) * 255).astype(np.uint8)).resize((W * K, H * K), Image.BICUBIC), np.float32) / 255
    a *= .62 + .38 * n; o = np.zeros((H * K, W * K, 4), np.uint8); o[..., :3] = (196, 184, 156); o[..., 3] = np.clip(a * 255, 0, 255).astype(np.uint8); Image.fromarray(o).save(UI + '/menu_plan.png', optimize=True)
def strip():
    p = UI + '/menu_board.jpg'; a = np.asarray(Image.open(p).convert('RGB'), np.float32); y0, y1, x0, x1 = 41, 99, 41, 743; b = a[y0:y1, x0:x1]
    if b.mean() > 22: return print('strip is lit already')
    a[y0:y1, x0:x1] = np.clip(b * (2.7, 2.7, 2.6), 0, 150); Image.fromarray(a.astype(np.uint8)).save(p, quality=94, subsampling=0)
if __name__ == '__main__': plan(); strip()
