"""Speech model wrapper: low-memory loading, packed weights and batched generation with one seed per take.

The stock package loads at a 14 GB peak, keeps an 8192-slot attention cache it scans in full at every step, and speaks one line at a time.
This wrapper runs the same network and the same sampler, but builds it in bfloat16 (about 5.5 GB; 3.7 GB with VOICE_LIGHT=1, the default, which keeps the two language parts in 8 bits), attends only to filled slots, stores the
weights in the layout the CPU wants, and lets several lines share every pass over the weights. A take depends only on its text, reference,
settings and seed (up to rounding), not on what else is in the batch.
"""
import contextlib, io, os, re, time, warnings
os.environ.setdefault("TOKENIZERS_PARALLELISM", "false"); os.environ.setdefault("OMP_WAIT_POLICY", "PASSIVE")
warnings.filterwarnings("ignore")
import torch
BF = torch.bfloat16; FPS = 6.25; SLOTS = 512

class Packed(torch.nn.Module):
    """nn.Linear with the weight stored once in oneDNN's blocked layout. Bit-identical results."""
    def __init__(self, lin, rows):
        super().__init__(); self.w = torch.ops.mkldnn._reorder_linear_weight(lin.weight.data, rows); self.b = None if lin.bias is None else lin.bias.data
    def forward(self, x): return torch.ops.mkldnn._linear_pointwise(x.contiguous(), self.w, self.b, "none", [], "")

class Light(torch.nn.Module):
    """The same layer in 8-bit weights, one scale per output (activations stay as they are): half the memory. Used for the two language parts only."""
    def __init__(self, w, b):
        super().__init__(); w = w.float(); s = w.abs().amax(1).clamp_min(1e-8) / 127; self.q = torch.round(w / s[:, None]).clamp(-127, 127).to(torch.int8); self.s = s.to(BF); self.b = b
    def forward(self, x): y = torch._weight_int8pack_mm(x.reshape(-1, x.shape[-1]).contiguous(), self.q, self.s).reshape(*x.shape[:-1], -1); return y if self.b is None else y + self.b

def load(repo="openbmb/VoxCPM2", threads=2, rows=4, light=os.environ.get("VOICE_LIGHT", "1") == "1"):
    torch.set_num_threads(threads)
    from huggingface_hub import snapshot_download
    from safetensors import safe_open
    from voxcpm.model import voxcpm2 as v2
    path = snapshot_download(repo, allow_patterns=["*.json", "*.safetensors", "audiovae.pth"]) if not os.path.isdir(os.path.expanduser(f"~/.cache/huggingface/hub/models--{repo.replace('/', '--')}")) else snapshot_download(repo, local_files_only=True)
    config = v2.VoxCPMConfig.model_validate_json(open(os.path.join(path, "config.json")).read()); config.max_length = 8
    vae = v2.AudioVAEV2(config=config.audio_vae_config); sd = torch.load(os.path.join(path, "audiovae.pth"), map_location="cpu", weights_only=True, mmap=True); sd = sd.get("state_dict", sd)
    miss = list(vae.load_state_dict(sd, strict=False).missing_keys); vae = vae.float()
    keep = torch.nn.Linear.reset_parameters, torch.nn.Embedding.reset_parameters
    torch.nn.Linear.reset_parameters = torch.nn.Embedding.reset_parameters = lambda self: None; torch.set_default_dtype(BF)
    try:
        with contextlib.redirect_stderr(io.StringIO()): m = v2.VoxCPM2Model(config, v2.LlamaTokenizerFast.from_pretrained(path), vae, None, device="cpu")
    finally: torch.set_default_dtype(torch.float32); torch.nn.Linear.reset_parameters, torch.nn.Embedding.reset_parameters = keep
    own = {**dict(m.named_parameters()), **dict(m.named_buffers())}; done = set(); mods = dict(m.named_modules())
    with torch.no_grad(), safe_open(os.path.join(path, "model.safetensors"), "pt") as f:
        for k in f.keys():
            at, _, leaf = k.rpartition(".")
            if light and leaf == "weight" and at.startswith(("base_lm.layers.", "residual_lm.layers.")) and type(mods.get(at)) is torch.nn.Linear: # never holds the full weights of these parts
                b = at + ".bias"; up, _, name = at.rpartition("."); setattr(mods[up], name, Light(f.get_tensor(k), f.get_tensor(b).to(BF) if b in own else None)); done.update((k, b)); own.pop(k, 0); own.pop(b, 0); mods.pop(at)
            elif k in own: own[k].copy_(f.get_tensor(k)); done.add(k)
    miss += [k for k, _ in m.named_parameters() if k not in done and not k.startswith("audio_vae.")]
    if miss: raise RuntimeError(f"weights missing: {miss[:5]}")
    del own, sd, mods # nothing else may hold the plain weights, or they stay beside the packed ones and loading peaks at twice the size
    for r in m.modules(): # rotary tables are computed in float32 and then rounded, as the stock loader does
        if hasattr(r, "_set_cos_sin_cache"):
            r.inv_freq = 1.0 / (r.base ** (torch.arange(0, r.dim, 2).float() / r.dim)); r._set_cos_sin_cache(seq_len=r.max_position_embeddings, device="cpu", dtype=torch.float32)
            r.cos_cached, r.sin_cached = r.cos_cached.to(BF), r.sin_cached.to(BF)
    m.eval()
    for part, n in ((m.base_lm, rows), (m.residual_lm, rows), (m.feat_encoder, 5 * rows), (m.feat_decoder, 18 * rows)):
        for p in part.modules():
            for name, c in list(p.named_children()):
                if type(c) is torch.nn.Linear and c.weight.dtype == BF: setattr(p, name, Packed(c, n)); c.weight = None
    tidy(); return m
def tidy():
    """Gives freed memory back to the machine; the allocator would keep a gigabyte or two for itself."""
    import ctypes, gc; gc.collect(); ctypes.CDLL("libc.so.6").malloc_trim(0)

def _attend(att, h, rope, pos, K, V):
    """One new token per row; rows may be at different positions."""
    from voxcpm.modules.minicpm4.model import apply_rotary_pos_emb
    b, d, g = h.size(0), att.head_dim, att.num_key_value_heads; n = att.num_heads // g; top = int(pos.max()) + 1; row = torch.arange(b)
    q = att.q_proj(h).view(b, 1, att.num_heads, d).transpose(1, 2); k, v = (f(h).view(b, 1, g, d).transpose(1, 2) for f in (att.k_proj, att.v_proj))
    if rope is not None: q, k = apply_rotary_pos_emb(q, k, *rope)
    K[row, :, pos] = k[:, :, 0].float(); V[row, :, pos] = v[:, :, 0].float()
    s = q.float().reshape(b, g, n, d) @ K[:, :, :top].transpose(-1, -2) / d ** .5
    s = s.masked_fill(torch.arange(top)[None, None, None] > pos[:, None, None, None], float("-inf")); return att.o_proj((s.softmax(-1) @ V[:, :, :top]).reshape(b, -1).to(h.dtype))

def _step(lm, h, pos, K, V):
    rope = None if lm.rope_emb is None else tuple(x[:, None, None, :] for x in lm.rope_emb(pos))
    for i, l in enumerate(lm.layers):
        k = l.scale_depth / l.num_hidden_layers ** .5 if l.use_mup else 1.0
        h = h + k * _attend(l.self_attn, l.input_layernorm(h), rope, pos, K[i], V[i]); h = h + k * l.mlp(l.post_attention_layernorm(h))
    return lm.norm(h)

_refs = {}
def _reference(m, path):
    key = (path, os.path.getmtime(path))
    if key not in _refs: _refs[key] = m._encode_wav(path, padding_mode="right")
    return _refs[key]

@torch.inference_mode()
def speak_many(m, jobs, slots=4, clock=None):
    """jobs: iterable of dicts with text, seed, and optionally ref (wav path: whose voice), cfg, max_seconds. Yields (job, samples, info) as takes finish."""
    jobs = iter(jobs); B = slots; mk = lambda lm: [torch.zeros(len(lm.layers), B, 2, SLOTS, 128) for _ in "kv"]
    (K1, V1), (K2, V2) = mk(m.base_lm), mk(m.residual_lm); pos = torch.zeros(B, dtype=torch.long); live = [None] * B
    lm_h = torch.zeros(B, 2048, dtype=BF); re_h = torch.zeros(B, 2048, dtype=BF); cond = torch.zeros(B, m.patch_size, m.feat_dim, dtype=BF)
    def admit(s, job):
        text = re.sub(r"\s+", " ", job["text"]).strip(); tok = torch.cat([torch.LongTensor(m.text_tokenizer(text)), torch.tensor([m.audio_start_token])]); n = len(tok)
        feat = torch.zeros(n, m.patch_size, m.feat_dim); tm = torch.ones(n); am = torch.zeros(n)
        if job.get("ref"):
            rt, rf, rtm, ram = m._make_ref_prefix(_reference(m, job["ref"]), tok.device); tok = torch.cat([rt, tok]); feat = torch.cat([rf, feat]); tm = torch.cat([rtm.float(), tm]); am = torch.cat([ram.float(), am])
        feat = feat[None].to(BF); tm = tm[None, :, None].to(BF); am = am[None, :, None].to(BF); e = m.enc_to_lm_proj(m.feat_encoder(feat)); scale = m.config.lm_config.scale_emb if m.config.lm_config.use_mup else 1.0
        x = tm * (m.base_lm.embed_tokens(tok[None]) * scale) + am * e; o, kv = m.base_lm(inputs_embeds=x, is_causal=True); o = m.fsq_layer(o) * am + o * tm
        r, kv2 = m.residual_lm(inputs_embeds=m.fusion_concat_proj(torch.cat((o, am * e), -1)), is_causal=True); L = len(tok); assert L < SLOTS - 200, "reference too long"
        for K, V, c in ((K1, V1, kv), (K2, V2, kv2)):
            for i, (k, v) in enumerate(c): K[i, s, :, :L] = k[0].float(); V[i, s, :, :L] = v[0].float()
        pos[s] = L; lm_h[s] = o[0, -1]; re_h[s] = r[0, -1]; cond[s] = feat[0, -1]
        live[s] = {"job": job, "out": [], "rng": torch.Generator().manual_seed(int(job["seed"])), "cap": min(SLOTS - L - 2, int(job.get("max_seconds", 20) * FPS)), "t": time.time()}
    def refill():
        for s in range(B):
            if live[s] is None:
                j = next(jobs, None)
                if j is None: return
                admit(s, j)
    refill()
    while any(live):
        a = torch.tensor([s for s in range(B) if live[s]]); n = len(a)
        mu = torch.cat((m.lm_to_dit_proj(lm_h[a]), m.res_to_dit_proj(re_h[a])), -1); z = torch.stack([torch.randn(m.feat_dim, m.patch_size, generator=live[s]["rng"], dtype=BF) for s in a.tolist()])
        steps = max(live[s]["job"].get("steps", 10) for s in a.tolist()); t = torch.linspace(1, 0, steps + 1, dtype=BF); t = t + (torch.cos(torch.pi / 2 * t) - 1 + t)
        cfg = torch.tensor([live[s]["job"].get("cfg", 2.0) for s in a.tolist()], dtype=BF)[:, None, None]
        f = m.feat_decoder.solve_euler(x=z, t_span=t, mu=mu, cond=cond[a].transpose(1, 2).contiguous(), cfg_value=cfg).transpose(1, 2); cond[a] = f
        stop = m.stop_head(m.stop_actn(m.stop_proj(lm_h[a]))).argmax(-1).tolist(); going = []; ended = []
        for r, s in enumerate(a.tolist()):
            L = live[s]; L["out"].append(f[r]); done = stop[r] == 1 and len(L["out"]) > 3
            if done or len(L["out"]) >= L["cap"]: ended.append((L, not done)); live[s] = None
            else: going.append(r)
        if going:
            g = torch.tensor(going); i = a[g]; e = m.enc_to_lm_proj(m.feat_encoder(f[g].unsqueeze(1)))[:, 0]; full = len(i) == B
            k1, v1, k2, v2 = (x if full else x[:, i] for x in (K1, V1, K2, V2)); h = m.fsq_layer(_step(m.base_lm, e, pos[i], k1, v1)); r = _step(m.residual_lm, m.fusion_concat_proj(torch.cat((h, e), -1)), pos[i], k2, v2)
            if not full: row = torch.arange(len(i)); [X.__setitem__((slice(None), i, slice(None), pos[i]), x[:, row, :, pos[i]]) for X, x in ((K1, k1), (V1, v1), (K2, k2), (V2, v2))]
            lm_h[i] = h; re_h[i] = r; pos[i] += 1
        refill() if ended else None
        for L, ran in ended:
            w = m.audio_vae.decode(torch.cat(L["out"]).T[None].float()).squeeze().numpy(); tidy(); yield L["job"], w, {"runaway": ran, "wall": round(time.time() - L["t"], 1)}
RATE = 48000
