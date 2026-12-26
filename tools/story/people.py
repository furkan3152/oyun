"""People for tools/story/simulate.py. EVERYTHING IN THIS FILE IS AN ASSUMPTION, nobody has been measured.

What the game offers comes from the design files. How often somebody takes the offer stands here, in one place, so that
it can be argued about and replaced by numbers from playtests. The part SWEEP of simulate.py shows which results survive when these are wrong.
"""
from math import exp, log

# How likely somebody is to WANT something, 0..1.
#   talk    answers Mom, listens to the end          nerve   does it while something is moving
#   film    films what is worth filming              refuse  does not do as told
#   care    goes back for what has fallen            notice  sees small things
#   look    stares at Peeky                          hide    hides (0: runs)
#   probe   opens what need not be opened            skill   survives, hits the right key in time
#   pace    1 = the minutes of the beat sheet        away    leaves the controls now and then
T = ('talk', 'nerve', 'film', 'refuse', 'care', 'notice', 'look', 'hide', 'probe', 'skill', 'pace', 'away')
PEOPLE = {k: dict(zip(T, v)) for k, v in {
    #                   talk nerve film refus care notic look hide prob skill pace away
    'careful':         (.55, .30, .15, .20, .45, .75, .20, .85, .50, .75, 1.15, .02),
    'reckless':        (.30, .70, .35, .75, .30, .40, .65, .15, .35, .55, .85, .02),
    'completionist':   (.85, .55, .70, .35, .70, .92, .45, .50, .95, .70, 1.35, .03),
    'streamer':        (.60, .60, .85, .55, .40, .50, .75, .35, .50, .55, 1.10, .03),
    'first-time gamer': (.50, .20, .25, .30, .50, .40, .50, .55, .30, .20, 1.30, .04),
    'speedrunner':     (.15, .30, .08, .50, .07, .50, .15, .10, .08, .92, .60, .00),
    'pacifist':        (.65, .40, .15, .45, .88, .70, .25, .70, .55, .50, 1.10, .02),
    'camera addict':   (.40, .50, .92, .40, .35, .65, .80, .40, .55, .55, 1.05, .02),
    'cares for Mom':   (.95, .60, .20, .35, .60, .60, .30, .60, .40, .45, 1.05, .02),
    'sceptic':         (.20, .50, .30, .80, .25, .70, .50, .35, .60, .70, .95, .02),
    'takes breaks':    (.50, .35, .30, .40, .45, .50, .40, .50, .40, .50, 1.10, .35),
    'tries to break it': (.50, .80, .50, .90, .50, .80, .80, .30, .90, .60, 1.20, .05),
}.items()}
# Kind and bad at games: the two people the warm endings must not be taken from.
CLUMSY = {'kind but clumsy': dict(PEOPLE['pacifist'], skill=.10, notice=.45, nerve=.20), 'loves Mom, clumsy': dict(PEOPLE['cares for Mom'], skill=.10, notice=.40, nerve=.15)}
MASHER = {k: .5 for k in T[:9]} | {'skill': .3, 'pace': 1.0, 'away': 0.0}      # presses whatever is there, half the time

# An ordinary first run: half pure types with these weights, half mixtures of two or three types.
WEIGHT = {'careful': 16, 'reckless': 12, 'completionist': 8, 'streamer': 7, 'first-time gamer': 13, 'speedrunner': 3, 'pacifist': 8,
          'camera addict': 7, 'cares for Mom': 10, 'sceptic': 8, 'takes breaks': 6, 'tries to break it': 2}
SPREAD = .55        # how different two people of one type are (logits)

lg = lambda p: log(max(.004, min(.996, p)) / (1 - max(.004, min(.996, p))))
sg = lambda x: 1 / (1 + exp(-x))
def push(p, d): return sg(lg(p) + d)

# ---- what each opportunity of the ending counters asks of a person: how strongly it invites (logits), and how likely it goes wrong
ANSWER = {'c1.07': (2.2, 0), 'c2.01': (.7, 0), 'c2.07': (0, 1), 'c2.09': (.7, 0), 'c3.01': (.9, 1), 'c3.07': (0, 1), 'c3.11': (.8, 0), 'c4.01': (1.2, 0), 'c4.06': (0, 1),
          'c4.08': (.8, 0), 'c4.09': (.8, 0)}                                  # (invitation, 1 = at a bad moment)
HEARD = {'c1.07', 'c3.01', 'c4.01'}                                            # calls and voicemails: no prompt to miss
CLIP = {'N01': .2, 'N02': -.3, 'N03': -.2, 'N04': -.3, 'N05': 0, 'N06': 0, 'N07': .3, 'N08': .4, 'N09': .1, 'N10': -.2}
REFUSE = {'c0.01': (1, 0, .3, .15), 'c1.08': (1, 0, -1.8, .03), 'c3.03': (1, 0, -.2, 0), 'c3.04': (.5, .5, .9, 0), 'c3.10': (.5, .5, -.3, 0), 'c4.07': (1, 0, -.1, .30), 'pose': (1, 0, -1.8, .05)}
#                                                                              (weight of refuse, of care, invitation, slip: a clumsy hand does it by mistake)
RETURN = {'c1.02': (.3, 0, .90), 'c3.05': (1.5, .6, .97), 'c3.08': (1.6, -.3, .97), 'c3.10': (.5, .3, .70), 'c4.90': (None, -.5, .90)}   # (seen, wanted, brought to its end); c4.90 is found by exploring
def doll(p): return push(.35 + .5 * p['care'] + .1 * p['probe'], .9)
def doll_again(p): return push(.10 + .7 * p['care'] + .2 * p['notice'], .2)      # c4.03, after tape 6: she sits at the stock-room door. They have left her once already
# The roof: up to three questions he never answered have come in under "Mom". Does somebody rest on them long enough to find the prompt, and answer?
def reads_thread(p): return push(.5 * p['notice'] + .3 * p['talk'] + .2 * p['care'], .5)
def roof_answer(p): return push(p['talk'], .8)                                 # they know now who it is
def hand(p): return push(.25 + .6 * p['care'] + .1 * p['probe'], .4)
def stays_on_plinth(p, z): return 4 * exp(2.6 * (1 - p['refuse'])) * exp(.8 * z)   # seconds until somebody steps down although nothing told them to

# ---- habits: chances that belong to no ending counter (the others follow the act itself)
def leans(p, habit, extra=0):
    """chance that one opening is taken as + ; the rest is - or nothing"""
    return {'LOOK': p['look'], 'SHOW': push(p['film'], extra), 'TALK': push(p['talk'], extra), 'HIDE': p['hide'], 'PROBE': push(p['probe'], extra), 'CARE': p['care'], 'OBEY': 1 - p['refuse']}[habit]
READ = {'LOOK': .75, 'SHOW': .9, 'TALK': .9, 'HIDE': .7, 'PROBE': .85, 'CARE': .8, 'OBEY': .9}   # how often a chance gives an entry at all

# ---- danger: mean deaths of an average player (skill .5) per beat on Creator
DEATHS = {'c2.07': .8, 'c2.08': .35, 'c2.10': .25, 'c3.01': .3, 'c3.02': .5, 'c3.21': .2, 'c3.04': .25, 'c3.07': .8, 'c3.09': .7, 'c4.02': .3, 'c4.03': .6, 'c4.06': .7, 'c4.21': .7, 'c4.07': .7, 'c4.23': .3, 'c4.24': .5}
CATCHES = {'c5.02': .8, 'c5.05': .6}
# ---- how much of a beat is under threat, for the pacing model: (seconds between encounters, seconds each lasts, how close it gets 0..1)
THREAT = {'c2.05': (55, 14, .45), 'c2.06': (30, 45, .6), 'c2.22': (60, 60, .5), 'c2.07': (32, 26, .75), 'c2.08': (25, 35, .7), 'c2.10': (40, 20, .5), 'c3.01': (30, 25, .55), 'c3.02': (45, 25, .65), 'c3.21': (60, 25, .6), 'c3.04': (60, 20, .55),
          'c3.06': (20, 45, .55), 'c3.07': (30, 28, .75), 'c3.09': (45, 40, .85), 'c4.02': (35, 28, .6), 'c4.03': (22, 28, .75), 'c4.05': (45, 15, .45), 'c4.06': (22, 32, .8), 'c4.21': (30, 35, .7), 'c4.07': (70, 40, .9), 'c4.23': (90, 50, .7), 'c4.24': (50, 40, .75),
          'c5.01': (40, 25, .9), 'c5.02': (6, 90, 1), 'c5.03': (5, 40, .9), 'c5.05': (30, 45, .8), 'c5.07': (30, 45, .4)}
