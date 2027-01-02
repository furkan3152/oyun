"""UI, phone, camcorder, flashlight. Mostly synthesised so that nothing sounds like a real product."""
from mat import *
G = "UI, phone, camera, flashlight"
def U(name, **k): k.setdefault("cls", "ui"); k.setdefault("dim", "2D"); k.setdefault("dist", 0); k.setdefault("group", G); return sfx(name, **k)

# ---------------------------------------------------------------- UI: camcorder plastics + 90s mall chime palette (D pentatonic)
D = 293.66
@U("ui_hover", n=3, desc="menu rollover, tiny plastic tick")
def _(r, i): return mix((tick(r, 3100 + 260 * i, .0022, 620), 0, 0), (fm(.09, D * [6, 6.75, 8][i], 2, .5, .018), .001, -11))
@U("ui_click", n=2, desc="menu press")
def _(r, i): return mix((click2(r, 1900, .016, 330), 0, 0), (pluck(.22, D * 3 * (1 + .125 * i), r, .4, .06), .006, -9))
@U("ui_confirm", desc="confirm / start: two warm bars")
def _(r, i): return room(mix((pluck(.6, D * 2, r, .5, .16), 0, 0), (pluck(.7, D * 3, r, .5, .22), .085, 0), (tick(r, 1900), 0, -8)), "small", .3, .3, st=True)
@U("ui_back", desc="back / cancel: same bars falling")
def _(r, i): return room(mix((pluck(.4, D * 2.25, r, .35, .1), 0, 0), (pluck(.5, D * 1.5, r, .3, .15), .07, 0), (tick(r, 1500), 0, -9)), "small", .25, .25, st=True)
@U("ui_deny", desc="not possible: dull double knock, no buzzer")
def _(r, i): return mix((pluck(.2, 196, r, .15, .05), 0, 0), (pluck(.25, 185, r, .15, .06), .1, 1), (tick(r, 700, .004, 210), 0, -5), (tick(r, 700, .004, 210), .1, -5))
@U("ui_open", desc="panel / phone page slides in")
def _(r, i):
    t = t_(.24); e = np.sin(np.pi * np.minimum(1, t / .22)) ** 1.5; return mix((svf(r.standard_normal(len(t)), 500 + 3800 * t / .24, .9, "bp") * e, 0, 0), (tick(r, 2400), .19, 0))
@U("ui_close", desc="panel slides out")
def _(r, i):
    t = t_(.2); e = np.sin(np.pi * np.minimum(1, t / .2)) ** 1.5; return mix((svf(r.standard_normal(len(t)), 4000 - 3300 * t / .2, .9, "bp") * e, 0, 0), (tick(r, 1500), .15, 0))
@U("ui_slider", desc="slider step, volume notch")
def _(r, i): return tick(r, 3600, .0016, 900)
@U("ui_type", n=4, desc="subtitle / title typewriter tick")
def _(r, i): return tick(r, r.uniform(1500, 2100), .002, 480)
@U("ui_objective", desc="new task: pencil-soft three note motif")
def _(r, i): return room(mix((pluck(1, D * 2, r, .35, .3), 0, -2), (pluck(1, D * 2.25, r, .35, .3), .13, -2), (pluck(1.4, D * 3, r, .4, .45), .26, 0)), "shop", .4, .7, st=True)
@U("ui_objective_done", desc="task ticked: chalk tick + resolved fifth")
def _(r, i):
    t = t_(.16); sc = svf(r.standard_normal(len(t)), 3500 + 2000 * np.abs(t - .06) / .1, 1.5, "bp") * (.3 + .7 * (t > .065)) * np.exp(-((t - .09) / .05) ** 2)
    return room(mix((norm(sc), 0, -8), (pluck(1.2, D * 3, r, .4, .4), .12, 0), (pluck(1.4, D * 4, r, .4, .5), .2, 0)), "shop", .4, .7, st=True)
@U("ui_objective_night", desc="new task after closing: a soft pencil writes, one low note under it, no tune")
def _(r, i):
    t = t_(.5); st_ = sum(np.exp(-((t - c) / w) ** 2) for c, w in ((.05, .022), (.15, .035), (.27, .028))); z = svf(r.standard_normal(len(t)), 2100 + 700 * np.sin(t * 31), 1.1, "bp") * st_
    return room(mix((norm(z), 0, -3), (lp(pluck(1.1, D / 2, r, .1, .3), 700), .27, -5)), "small", .35, .5, st=True)
@U("ui_objective_done_night", desc="task ticked after closing: two strokes of chalk, a low note, and the fifth stays away")
def _(r, i):
    t = t_(.24); z = svf(r.standard_normal(len(t)), 2500 + 1500 * np.abs(t - .09) / .15, 1.3, "bp") * (np.exp(-((t - .045) / .022) ** 2) * .6 + np.exp(-((t - .15) / .045) ** 2))
    return room(mix((norm(z), 0, -3), (lp(pluck(1.3, D / 2, r, .1, .35), 800), .15, -4)), "small", .35, .5, st=True)
@U("ui_save", desc="checkpoint: tape-reel tick and soft low bell")
def _(r, i): return room(mix((click2(r, 1200, .05, 260), 0, -6), (bellt(1.8, D, r, .8, .5), .06, 0)), "small", .3, .4, st=True)
@U("ui_note", desc="note / paper picked up", src=["cc0_1|sfx100", "rpg80|book_01"])
def _(r, i): return hp(S("rpg80", "book_01"), 150)
@U("ui_pedestal", cls="prop", desc="main menu: a pedestal gets its mannequin (ending unlocked)")
def _(r, i): return room(mix((porc_hit(r, 1.7, .6, .9, .6), .02, 0), (porc_hit(r, 1.2, .7), .055, -6), (thump(r, 60, .1, .4), .02, -2), (bellt(2.4, D / 2, r, 1.1, .4), .12, -9)), "chapel", .5, 2.2, st=True)
@U("ui_thumbnail", cls="impact", desc="death screen: clickbait thumbnail stamp - shutter, whoosh, boom", src=["camerath|photo"])
def _(r, i):
    t = t_(.35); w = svf(r.standard_normal(len(t)), 300 + 5000 * (t / .35) ** 2, 1, "bp") * (t / .35) ** 3
    return room(mix((norm(w), 0, -7), (norm(trim(S("camerath", "photo"))), .33, -1), (thump(r, 52, .22, .9, 1.2), .345, 0), (norm(clap(r)), .345, -5)), "shop", .3, .5, st=True)
@U("ui_viewer_up", n=3, desc="live counter ticks up")
def _(r, i): return mix((fm(.16, D * [4, 4.5, 6][i], 1, .4, .04), 0, 0), (tick(r, 2600), 0, -8))
@U("ui_viewer_down", desc="live counter drops")
def _(r, i): return fm(.3, D * 2 * (1 - .12 * t_(.3) / .3), 1, .5, .07)
@U("ui_viewer_one", cls="foley", desc="the counter reaches '1 watching': single glassy partial that will not resolve")
def _(r, i):
    s = 3.0; return room(mix((fm(s, 1760, 1.0007, .1, 1.1) + .35 * fm(s, 1853, 2.01, .2, .6), .02, 0), (tick(r, 2600), 0, -10)), "chapel", .5, 1.5, st=True)
@U("ui_chat", n=4, desc="live chat message pop (very soft, random pitch in code)")
def _(r, i): f = D * [4, 4.5, 5.0, 6][i]; t = t_(.07); return tone(.07, f * (1 + .35 * np.exp(-t / .008))) * np.exp(-t / .013)
@U("ui_countdown", desc="speedrun / vote countdown tick")
def _(r, i): return mix((pluck(.3, D * 3, r, .8, .05), 0, 0), (tick(r, 3000), 0, -6))
@U("ui_go", desc="speedrun start")
def _(r, i): return mix((pluck(.9, D * 6, r, .8, .2), 0, 0), (pluck(.9, D * 4, r, .6, .2), 0, -3), (tick(r, 3000), 0, -6))

# ---------------------------------------------------------------- phone
def buzz(r, sec, ramp=.035, table=0.0):
    """linear resonant actuator ~172 Hz against a hand, optional table rattle"""
    t = t_(sec); e = (1 - np.exp(-t / ramp)) * np.minimum(1, np.maximum(0, sec - t) / .05) ** .7; f = 172 * (1 + .012 * np.sin(TAU * 7 * t) * 0) ; p = TAU * f * t
    x = np.sin(p) + .42 * np.sin(2 * p + .4) + .22 * np.sin(3 * p + 1.1) + .16 * np.sin(5 * p) + .1 * np.sin(8 * p + 2)
    ch = r.standard_normal(len(t)) * np.maximum(0, np.sin(p)) ** 14; x = x * .8 + .8 * bp(ch, 900, 5200, 1)
    if table: k = np.maximum(0, np.sin(p + .6)) ** 30 * (.6 + .4 * smooth_rand(sec, r, 20)); x = x + table * modal(k * .06, [240, 410, 690, 1130, 1810], [.02, .015, .012, .008, .006], [1, .9, .7, .5, .4])
    return x * e
@sfx("phone_buzz", n=2, cls="device", dim="2D", dist=0, group=G, desc="phone vibrates once in the hand (1 = short, 2 = double)")
def _(r, i): return buzz(r, .42) if i == 0 else mix((buzz(r, .24), 0, 0), (buzz(r, .28), .36, 0))
@sfx("phone_buzz_far", n=2, cls="device", dist=16, group=G, desc="3D: a phone vibrating on a hard shelf - also what Peeky imitates")
def _(r, i): return room(mix((buzz(r, .7, table=1.6), 0, 0), (buzz(r, .7, table=1.8), 1.05, 0)), "shop", .3, .5)
@loop("phone_buzz_loop", cls="device", dim="2D", dist=0, group=G, desc="incoming call vibration, 2 s cycle")
def _(r, i): return fit(buzz(r, 1.05), n_(2.0))
@sfx("phone_notify", cls="device", dim="2D", dist=0, group=G, desc="message from Mom / DM: two soft glass notes")
def _(r, i): return speaker(mix((fm(.8, 1318.5, 2.0, .7, .2), 0, 0), (fm(1.0, 1975.5, 2.0, .6, .26), .11, 0)))
@sfx("phone_notify_live", n=3, cls="device", dim="2D", dist=0, group=G, desc="livestream notification blip")
def _(r, i): return speaker(mix((fm(.25, [1568, 1760, 2093][i], 3, .5, .05), 0, 0), (fm(.3, [2093, 2349, 2637][i], 3, .4, .06), .055, -2)))
@sfx("phone_message_in", cls="device", dim="2D", dist=0, group=G, desc="chat bubble arrives while the thread is open")
def _(r, i): t = t_(.14); return speaker(tone(.14, 720 * (1 + .9 * t / .14)) * np.sin(np.pi * t / .14) ** .7 * np.exp(-t / .06))
@sfx("phone_message_out", cls="device", dim="2D", dist=0, group=G, desc="message sent: airy upward swish")
def _(r, i): t = t_(.3); return speaker(mix((svf(r.standard_normal(len(t)), 900 + 5200 * (t / .3) ** 1.6, 2.2, "bp") * np.sin(np.pi * t / .3) ** 2, 0, 0), (tone(.3, 900 + 900 * t / .3) * np.sin(np.pi * t / .3) ** 2, 0, -9)))
@sfx("phone_type", n=8, cls="ui", dim="2D", dist=0, group=G, desc="touch keyboard tap: fingertip on glass + click")
def _(r, i): return mix((tick(r, 1850 * r.uniform(.94, 1.07), .0028, 520), .004, 0), (lp(porc_hit(r, 1.5, .1, 3, .06, 1.0), 900), 0, -7))
@sfx("phone_type_delete", cls="ui", dim="2D", dist=0, group=G, desc="backspace")
def _(r, i): return mix((tick(r, 1250, .003, 420), 0, 0))
@sfx("phone_unlock", cls="device", dim="2D", dist=0, group=G, desc="screen on")
def _(r, i): return mix((tick(r, 2900, .002, 700), 0, 0), (tick(r, 2300, .002, 600), .045, 2), (speaker(fm(.2, 1175, 2, .3, .05)), .05, -12))
@sfx("phone_lock", cls="device", dim="2D", dist=0, group=G, desc="screen off")
def _(r, i): return mix((tick(r, 2100, .003, 500), 0, 2), (tick(r, 1500, .003, 380), .05, 0))
RING = [(0, 76), (.18, 79), (.36, 83), (.72, 81), (.9, 79), (1.26, 74), (1.62, 76), (1.8, 79), (1.98, 81), (2.34, 79), (2.7, 71), (2.88, 74), (3.24, 76)]
@loop("phone_ringtone_loop", cls="device", dim="2D", dist=0, group=G, desc="Danny's ringtone (Mom calling): 'Smile at Merryfield' on a kalimba, phone speaker, 5.76 s loop")
def _(r, i):
    v = lambda f, d: pluck(1.3, f, r, .7, .28) + .35 * pluck(1.3, f / 2, r, .3, .3); return speaker(tune(SMILE, .62, v, 5.76))
@sfx("phone_ring_far", cls="device", dist=22, group=G, desc="3D ring of the same phone in another room (one phrase)")
def _(r, i): x = REG["phone_ringtone_loop"]["fn"](r, 0); return room(lp(x, 4200, 1), "corridor", .55, 1.2)
@loop("phone_call_tone_loop", cls="device", dim="2D", dist=0, group=G, desc="outgoing call ringback (440+480 Hz, 2 s on / 4 s off)")
def _(r, i):
    x = np.zeros(n_(6)); t = t_(2.0); x[:len(t)] = (np.sin(TAU * 440 * t) + np.sin(TAU * 480 * t)) * np.minimum(1, np.minimum(t / .01, (2 - t) / .02)); return speaker(x) + 0
@sfx("phone_hangup", cls="device", dim="2D", dist=0, group=G, desc="call ended: three line pips")
def _(r, i): return speaker(mix(*[(tone(.13, 480) * adsr(.13, .004, .01, 1, .01) + tone(.13, 620) * adsr(.13, .004, .01, 1, .01), k * .26, 0) for k in range(3)]))
@sfx("phone_line_noise", cls="device", dim="2D", dist=0, group=G, desc="bad line crackle over a call, 2.5 s")
def _(r, i): return speaker(mix((dust(r, 2.5, 60, (900, 3400), .003, lambda t: .3 + .7 * (np.sin(5 * t) > .2)), 0, 0), (bp(r.standard_normal(n_(2.5)), 600, 3200) * smooth_rand(2.5, r, 5) ** 2, 0, -8)))
@sfx("phone_photo", cls="device", dim="2D", dist=0, group=G, desc="phone camera shutter", src=["camerath|photo"])
def _(r, i): return speaker(trim(S("camerath", "photo")))
@sfx("phone_record_on", cls="device", dim="2D", dist=0, group=G, desc="phone starts filming (the bait mechanic)")
def _(r, i): return speaker(mix((fm(.16, 1046, 1, .5, .05), 0, 0), (fm(.3, 1568, 1, .5, .08), .09, 0)))
@sfx("phone_record_off", cls="device", dim="2D", dist=0, group=G, desc="phone stops filming")
def _(r, i): return speaker(mix((fm(.16, 1568, 1, .5, .05), 0, 0), (fm(.3, 1046, 1, .5, .08), .09, 0)))
@sfx("phone_battery_low", cls="device", dim="2D", dist=0, group=G, desc="low battery warning")
def _(r, i): return speaker(mix((fm(.3, 659, 1, .8, .09), 0, 0), (fm(.5, 494, 1, .8, .14), .17, 0)))
@sfx("phone_charge", cls="device", dim="2D", dist=0, group=G, desc="battery refilled by viewers")
def _(r, i): return speaker(mix(*[(fm(.5, f, 2, .4, .12), k * .06, -1 * (3 - k)) for k, f in enumerate((784, 988, 1175, 1568))]))

# ---------------------------------------------------------------- camcorder (chapter 1) and Peeky's REC eye use the same beep on purpose
def beep(f, sec, r): return speaker((tone(sec, f) + .28 * tone(sec, 3 * f) + .1 * tone(sec, 5 * f)) * adsr(sec, .002, .01, .9, .008), "cam")
@sfx("cam_rec_on", cls="device", dim="2D", dist=0, group=G, desc="REC pressed: rubber button, one beep, head drum spins up")
def _(r, i):
    m = motor(trapz(.9, .5, .1, 60, 620), r, 9, 7, .5) * seg(.9, [(0, 0), (.1, .4), (.6, .5), (.9, 0)]); return mix((click2(r, 1500, .03, 260), 0, 2), (beep(2093, .13, r), .07, -4), (m, .12, -17))
@sfx("cam_rec_off", cls="device", dim="2D", dist=0, group=G, desc="REC stopped: button, two beeps, drum down")
def _(r, i):
    f = trapz(.7, .02, .6, 60, 620); m = motor(f, r, 9, 7, .5) * seg(.7, [(0, .5), (.7, 0)]); return mix((click2(r, 1500, .03, 260), 0, 2), (beep(2093, .08, r), .07, -4), (beep(2093, .08, r), .2, -4), (m, .05, -17))
@sfx("cam_beep", cls="device", dim="2D", dist=0, group=G, desc="single camcorder beep")
def _(r, i): return beep(2093, .11, r)
@sfx("cam_battery_low", cls="device", dim="2D", dist=0, group=G, desc="camcorder low battery: four quick beeps")
def _(r, i): return mix(*[(beep(2093, .06, r), k * .11, 0) for k in range(4)])
@sfx("cam_battery_die", cls="device", dim="2D", dist=0, group=G, desc="chapter 1 finale: beep sags, drum motor winds down, flyback whine dies, relay clack, silence")
def _(r, i):
    s = 2.6; t = t_(s); f = 620 * np.maximum(.03, (1 - t / 2.2)) ** 1.3; m = motor(np.maximum(f, 14), r, 9, 9, .6) * np.minimum(1, t / .03) * np.clip(1 - t / 2.3, 0, 1) ** .5
    b = speaker(tone(1.1, 2093 * (1 - .55 * (t_(1.1) / 1.1) ** 2)) * seg(1.1, [(0, 0), (.004, 1), (.6, .8), (1.1, 0)]), "cam"); w = tone(s, 15734 * (1 - .25 * np.minimum(1, t / 1.6) ** 2)) * np.exp(-t / .7)
    cr = dust(r, .5, 160, (1200, 8000), .001, lambda q: 1 - q / .5)
    return mix((beep(2093, .09, r), 0, -5), (b, .2, -4), (m, .15, -7), (w, .1, -30), (cr, 1.5, -14), (click2(r, 900, .035, 180, .006), 2.28, 4), (thump(r, 85, .03, .12), 2.3, -6))
@sfx("cam_focus", n=3, cls="ui", dim="2D", dist=0, group=G, desc="camcorder autofocus hunt")
def _(r, i): s = .5; return motor(np.abs(np.sin(np.pi * t_(s) / s * (2 + i))) * 380 + 90, r, 7, 6, .5) * seg(s, [(0, 0), (.04, 1), (s - .05, 1), (s, 0)])
@sfx("cam_glitch", n=4, cls="device", dim="2D", dist=0, group=G, desc="tracking tear / signal glitch used with the picture break-up")
def _(r, i):
    s = r.uniform(.18, .5); n = n_(s); g = np.repeat(r.random(int(s * 60) + 1) > .4, SR // 60)[:n]; x = r.standard_normal(n) * .6 + sg.square(TAU * 60 * t_(s)) * .5 + tone(s, 15734 / 4 * np.repeat(r.uniform(.4, 1.2, int(s * 60) + 1), SR // 60)[:n]) * .4
    return speaker(fades(lp(x, 7000) * np.pad(g, (0, n - len(g))), .001, .004), "tv")

# ---------------------------------------------------------------- flashlight
@sfx("flash_on", n=2, cls="device", dim="2D", dist=0, group=G, desc="flashlight on: heavy rubber push-switch", src=["clicks10|click.1", "kenney_ui|switch"])
def _(r, i): return mix((hp(trim(S("kenney_ui", "switch2" if i else "switch10")), 90), 0, 0), (click2(r, 1700, .022, 210, .005), .002, -4), (thump(r, 140, .012, .06), 0, -9))
@sfx("flash_off", n=2, cls="device", dim="2D", dist=0, group=G, desc="flashlight off", src=["kenney_ui|switch"])
def _(r, i): return mix((hp(trim(S("kenney_ui", "switch3" if i else "switch11")), 90), 0, 0), (click2(r, 1350, .015, 180, .005), .002, -4))
@sfx("flash_flicker", n=4, cls="ui", dim="2D", dist=0, group=G, desc="contact flicker: arcing ticks, one per light dropout")
def _(r, i): return mix((dust(r, r.uniform(.15, .45), 45, (1600, 7000), .0015), 0, 0), (tick(r, 2300, .002, 400), .01, 0))
@sfx("flash_slap", n=3, cls="foley", dim="2D", dist=0, group=G, desc="Danny slaps the flashlight back to life", src=["plastic"])
def _(r, i): return mix((clap(r, dict(f=520, q=1.2, tau=.01, flat=.3)), 0, 0), (modal(strike(.18, r, .5, .3), [410, 980, 1710, 2600], [.02, .014, .01, .007], [1, .8, .5, .3]), .001, -5), (dust(r, .12, 90, (1800, 5000), .002), .015, -8))
@sfx("flash_die", cls="device", dim="2D", dist=0, group=G, desc="flashlight battery gives up: stuttering contact and a falling filament note")
def _(r, i): t = t_(1.1); return mix((dust(r, .9, 60, (1500, 6500), .0015, lambda q: 1 - q), 0, 0), (tone(1.1, 2400 * np.exp(-t / .8)) * np.exp(-t / .35), .05, -20), (tick(r, 1400, .003, 260), .95, 0))
