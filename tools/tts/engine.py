"""Speech model wrapper: low-memory loading, seeding, cached references.

The stock loader builds the network in float32 and converts it, which peaks near 14 GB. This one builds it in bfloat16
and copies the weights in one tensor at a time (peak about 6 GB), then rebuilds the rotary tables in float32 first,
exactly as the stock path does, so the output is the same.
"""
import contextlib, io, json, os, re, sys, time, warnings
os.environ.setdefault("TOKENIZERS_PARALLELISM", "false"); os.environ.setdefault("TQDM_DISABLE", "1")
warnings.filterwarnings("ignore")
import numpy as np, torch

def load(repo="openbmb/VoxCPM2", threads=2):
    torch.set_num_threads(threads)
    from huggingface_hub import snapshot_download
    from safetensors import safe_open
    from voxcpm import VoxCPM
    from voxcpm.model import voxcpm2 as v2
    def from_local(cls, path, **_):
        config = v2.VoxCPMConfig.model_validate_json(open(os.path.join(path, "config.json")).read())
        tok = v2.LlamaTokenizerFast.from_pretrained(path)
        vae = v2.AudioVAEV2(config=config.audio_vae_config)
        sd = torch.load(os.path.join(path, "audiovae.pth"), map_location="cpu", weights_only=True, mmap=True)
        sd = sd.get("state_dict", sd); miss = vae.load_state_dict(sd, strict=False).missing_keys; vae = vae.float()
        init = torch.nn.Linear.reset_parameters; emb = torch.nn.Embedding.reset_parameters
        torch.nn.Linear.reset_parameters = torch.nn.Embedding.reset_parameters = lambda self: None
        torch.set_default_dtype(torch.bfloat16)
        try: m = cls(config, tok, vae, None, device="cpu")
        finally: torch.set_default_dtype(torch.float32); torch.nn.Linear.reset_parameters = init; torch.nn.Embedding.reset_parameters = emb
        own = dict(m.named_parameters()); own.update(m.named_buffers()); done = set()
        with torch.no_grad(), safe_open(os.path.join(path, "model.safetensors"), "pt") as f:
            for k in f.keys():
                if k in own: own[k].copy_(f.get_tensor(k)); done.add(k)
            for r in m.modules():
                if hasattr(r, "_set_cos_sin_cache"):
                    r.inv_freq = 1.0 / (r.base ** (torch.arange(0, r.dim, 2).float() / r.dim))
                    r._set_cos_sin_cache(seq_len=r.max_position_embeddings, device="cpu", dtype=torch.float32)
                    r.inv_freq, r.cos_cached, r.sin_cached = (x.to(torch.bfloat16) for x in (r.inv_freq, r.cos_cached, r.sin_cached))
        left = [k for k, _ in m.named_parameters() if k not in done and not k.startswith("audio_vae.")] + list(miss)
        if left: raise RuntimeError(f"weights missing: {left[:5]}")
        return m.eval().optimize(disable=True)
    v2.VoxCPM2Model.from_local = classmethod(from_local)
    with contextlib.redirect_stderr(io.StringIO()):
        return VoxCPM(snapshot_download(repo, local_files_only=os.path.isdir(os.path.expanduser(f"~/.cache/huggingface/hub/models--{repo.replace('/', '--')}"))), None, False, False)

_cache = {}
def speak(m, text, seed, ref=None, ref_text=None, cfg=2.0, steps=10, max_seconds=30):
    """One take. ref alone: identity only, acting comes from the (direction). ref + ref_text: continuation, copies the delivery too."""
    text = re.sub(r"\s+", " ", text).strip(); key = (ref, ref_text, os.path.getmtime(ref) if ref else 0)
    with contextlib.redirect_stderr(io.StringIO()):
        if ref and key not in _cache:
            _cache[key] = m.tts_model.build_prompt_cache(prompt_text=ref_text, prompt_wav_path=ref if ref_text else None, reference_wav_path=ref)
        torch.manual_seed(seed)
        gen = m.tts_model._generate_with_prompt_cache(target_text=text, prompt_cache=_cache.get(key), min_len=2, max_len=int(max_seconds * 6.25),
            inference_timesteps=steps, cfg_value=cfg, retry_badcase=True, retry_badcase_max_times=2, retry_badcase_ratio_threshold=6.0, streaming=False)
        wav = next(gen)[0]; gen.close()
    return wav.squeeze(0).float().numpy(), m.tts_model.sample_rate
