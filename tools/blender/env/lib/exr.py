"""Minimal OpenEXR half RGB scanline ZIP reader/writer (numpy)."""
import struct, zlib
import numpy as np
def write(path, rgb, bits=6):
    """rgb float32 HxWx3, top row first. mantissa rounded to `bits` bits so ZIP bites"""
    h, w, _ = rgb.shape; x = np.clip(rgb, 0, 6e4).astype(np.float16).view(np.uint16).astype(np.uint32); d = 10 - bits
    if d: x = np.minimum(((x + (1 << (d - 1))) >> d) << d, 0x7bff)
    x = x.astype('<u2'); s = lambda v: v.encode() + b'\0'
    ch = b''.join(s(c) + struct.pack('<iB3xii', 1, 0, 1, 1) for c in 'BGR') + b'\0'
    at = lambda n, t, v: s(n) + s(t) + struct.pack('<i', len(v)) + v
    box = struct.pack('<4i', 0, 0, w - 1, h - 1)
    hd = struct.pack('<ii', 20000630, 2) + at('channels', 'chlist', ch) + at('compression', 'compression', b'\3') + at('dataWindow', 'box2i', box) + at('displayWindow', 'box2i', box) + at('lineOrder', 'lineOrder', b'\0') + at('pixelAspectRatio', 'float', struct.pack('<f', 1)) + at('screenWindowCenter', 'v2f', struct.pack('<ff', 0, 0)) + at('screenWindowWidth', 'float', struct.pack('<f', 1)) + b'\0'
    n = (h + 15) // 16; blocks = []
    for i in range(n):
        b = x[i * 16:(i + 1) * 16]; raw = np.ascontiguousarray(b[:, :, ::-1].transpose(0, 2, 1)).tobytes(); a = np.frombuffer(raw, np.uint8); a = np.concatenate([a[0::2], a[1::2]]).astype(np.int16); p = a.copy(); p[1:] = (a[1:] - a[:-1] + 128 + 256) & 255
        z = zlib.compress(p.astype(np.uint8).tobytes(), 9); z = z if len(z) < len(raw) else raw; blocks.append(struct.pack('<ii', i * 16, len(z)) + z)
    o = len(hd) + 8 * n; off = []
    for b in blocks: off.append(o); o += len(b)
    open(path, 'wb').write(hd + struct.pack(f'<{n}Q', *off) + b''.join(blocks))
