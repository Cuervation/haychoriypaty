#!/usr/bin/env python3
"""Synthesizes the original sounds and the bandoneón of «La última brasa» (specs/features/ultimo-choripan.md).

Pure stdlib and deterministic, like generate_reward_shutter_sounds.py (whose helpers it reuses).
Usage: python3 tools/audio/generate_finale_sounds.py [output_dir]
Default output: Assets/Resources/Audio. Writes mono 16-bit 44.1 kHz WAV files and, when missing,
Unity .meta files (Vorbis, so the long ambiences stay small in the APK) with stable GUIDs once committed.
"""
import math
import os
import random
import sys
import uuid

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from generate_reward_shutter_sounds import (  # noqa: E402
    SR, add, buf, env_exp, finalize, noise, one_pole_hp, one_pole_lp, ping, write_wav)


def band(x, low, high):
    return one_pole_hp(one_pole_lp(x, high), low)


def shaped(x, env):
    return [v * e for v, e in zip(x, env)]


def envelope(n, points):
    """Piecewise-linear envelope from (seconds, gain) points."""
    out = [0.0] * n
    for i in range(n):
        t = i / SR
        if t <= points[0][0]:
            out[i] = points[0][1]
            continue
        for (t0, g0), (t1, g1) in zip(points, points[1:]):
            if t0 <= t <= t1:
                out[i] = g0 + (g1 - g0) * (t - t0) / max(1e-9, t1 - t0)
                break
        else:
            out[i] = points[-1][1]
    return out


def echo(x, delays_gains):
    out = list(x) + [0.0] * int(max(d for d, _ in delays_gains) * SR)
    for d, g in delays_gains:
        add(out, x, d, g)
    return out


def whistle(seconds):
    """Pea whistle: a 3 kHz tone with a fast warble."""
    n = int(seconds * SR)
    out, phase = [0.0] * n, 0.0
    for i in range(n):
        t = i / SR
        freq = 3050 + 160 * math.sin(2 * math.pi * 34 * t)
        phase += 2 * math.pi * freq / SR
        attack = min(1.0, t / .015) * min(1.0, (seconds - t) / .03)
        out[i] = math.sin(phase) * attack
    return out


def crackle(rng, seconds, rate, gain=1.0, bright=6000):
    """Random ember pops: short filtered clicks at a Poisson rate."""
    out = buf(seconds)
    t = rng.expovariate(rate)
    while t < seconds:
        pop = band(noise(.012, rng), 900, bright)
        add(out, shaped(pop, env_exp(len(pop), rng.uniform(.0015, .005))), t, gain * rng.uniform(.25, 1.0))
        t += rng.expovariate(rate)
    return out


def crowd_fade(rng):
    """Final whistle over a stadium roar that fades to silence."""
    seconds = 5.6
    n = int(seconds * SR)
    roar = band(noise(seconds, rng), 260, 2100)
    second = band(noise(seconds, rng), 500, 3200)
    out = [0.0] * n
    for i in range(n):
        t = i / SR
        swell = .75 + .25 * math.sin(2 * math.pi * 1.7 * t) * math.sin(2 * math.pi * .31 * t + 1)
        fade = 1.0 if t < 1.2 else math.exp(-(t - 1.2) / .9)
        out[i] = (roar[i] * .9 + second[i] * .35) * swell * fade
    for start, length in ((.15, .18), (.45, .18), (.75, .95)):
        add(out, whistle(length), start, .32)
    return out


def floodlight_clac(rng):
    """Heavy contactor: a dry clack, a low thump and the hum of the lamps cut off."""
    seconds = .9
    out = buf(seconds)
    click = band(noise(.03, rng), 700, 5200)
    add(out, shaped(click, env_exp(len(click), .006)), 0.0, 1.3)
    n = int(.35 * SR)
    phase = 0.0
    thump = [0.0] * n
    for i in range(n):
        t = i / SR
        phase += 2 * math.pi * (52 + 60 * math.exp(-t / .02)) / SR
        thump[i] = math.sin(phase) * math.exp(-t / .09)
    add(out, thump, 0.0, .9)
    add(out, ping(1180, .3, .05, ((1.0, 1.0), (2.6, .5), (4.9, .25))), .004, .22)
    hum = [math.sin(2 * math.pi * 100 * i / SR) * .4 + math.sin(2 * math.pi * 200 * i / SR) * .2 for i in range(int(.55 * SR))]
    add(out, shaped(hum, env_exp(len(hum), .12)), .01, .35)
    return out


def footstep(rng):
    step = one_pole_lp(noise(.07, rng), 900)
    scuff = band(noise(.05, rng), 1500, 5000)
    out = shaped(step, env_exp(len(step), .018))
    add(out, shaped(scuff, env_exp(len(scuff), .012)), .01, .25)
    return out


def broom(rng, seconds):
    stroke = band(noise(seconds, rng), 1800, 7500)
    n = len(stroke)
    return shaped(stroke, [math.sin(math.pi * i / n) ** 1.5 for i in range(n)])


def horn(seconds):
    n = int(seconds * SR)
    out = [0.0] * n
    for i in range(n):
        t = i / SR
        s = 0.0
        for f in (415.0, 523.0):
            for k in (1, 2, 3, 5):
                s += math.sin(2 * math.pi * f * k * t) / k
        out[i] = s * min(1.0, t / .02) * min(1.0, (seconds - t) / .04)
    return one_pole_lp(out, 1400)


def street_night(rng):
    """Footsteps walking away, the sweeper's broom and a distant car horn."""
    seconds = 8.0
    out = one_pole_lp(noise(seconds, rng), 260)
    out = [v * .25 for v in out]
    t, gain = .1, 1.0
    while t < 6.2:
        add(out, footstep(rng), t + rng.uniform(-.02, .02), gain)
        add(out, footstep(rng), t + .22 + rng.uniform(-.02, .02), gain * .7)
        t += .52
        gain *= .84
    t = 1.6
    while t < 7.6:
        length = rng.uniform(.45, .6)
        add(out, broom(rng, length), t, .55 * math.sin(math.pi * min(1.0, (t - 1.2) / 6.6)))
        t += length + rng.uniform(.25, .4)
    add(out, echo(horn(.34), ((.42, .35), (.9, .15))), 4.4, .18)
    add(out, echo(horn(.5), ((.42, .35), (.9, .15))), 4.9, .16)
    return out


def bill_flick(rng):
    flick = band(noise(.05, rng), 1800, 7000)
    return shaped(flick, env_exp(len(flick), rng.uniform(.01, .02)))


def pen_line(rng, seconds):
    """A ballpoint writing a line: scratchy noise in short strokes."""
    out = buf(seconds)
    t = 0.0
    while t < seconds - .06:
        stroke = rng.uniform(.05, .13)
        scratch = band(noise(stroke, rng), 1400, 4200)
        n = len(scratch)
        add(out, shaped(scratch, [math.sin(math.pi * i / n) for i in range(n)]), t, rng.uniform(.5, 1.0))
        t += stroke + rng.uniform(.01, .05)
    return out


def caja(rng):
    """Counting bills, then four handwritten lines (numbers appear at 1.5, 3.0, 4.5 and 6.0 s)."""
    seconds = 8.0
    out = buf(seconds)
    t = .15
    while t < 1.35:
        add(out, bill_flick(rng), t, rng.uniform(.5, .9))
        t += rng.uniform(.14, .2)
    for start in (1.5, 3.0, 4.5, 6.0):
        add(out, pen_line(rng, .95), start, .5)
        add(out, bill_flick(rng), start + 1.05, .35)
    add(out, ping(2300, .3, .05, ((1.0, 1.0), (1.5, .4))), 7.3, .12)  # a coin dropped in the tin
    return out


def embers(rng):
    """Steady crackle with a soft hiss; a sizzle when the chorizo is lifted (≈4.5 s)."""
    seconds = 8.0
    hiss = band(noise(seconds, rng), 2500, 9000)
    rumble = one_pole_lp(noise(seconds, rng), 180)
    out = [h * .10 + r * .5 for h, r in zip(hiss, rumble)]
    add(out, crackle(rng, seconds, 16, .9), 0.0)
    sizzle = band(noise(1.4, rng), 3000, 10000)
    n = len(sizzle)
    add(out, shaped(sizzle, [math.sin(math.pi * i / n) for i in range(n)]), 4.4, .35)
    return out


# ---- Bandoneón for the photos shot: octave-paired free reeds read from an additive wavetable, with a bellows envelope.
TABLE = 2048


def reed_table():
    """Free-reed spectrum: strong low harmonics, slow rolloff, a little odd-harmonic emphasis."""
    table = [0.0] * TABLE
    for k in range(1, 28):
        amp = 1.0 / (k ** .85) * (1.15 if k % 2 else .85)
        phase = (k * 0.7) % (2 * math.pi)
        for i in range(TABLE):
            table[i] += amp * math.sin(2 * math.pi * k * i / TABLE + phase)
    top = max(abs(v) for v in table)
    return [v / top for v in table]


REED = reed_table()


def note_freq(name):
    names = {"C": -9, "D": -7, "E": -5, "F": -4, "G": -2, "A": 0, "B": 2}
    octave = int(name[-1])
    semis = names[name[0]] + (1 if "#" in name else 0) + (octave - 4) * 12
    return 440.0 * 2 ** (semis / 12)


def bellows_note(rng, f, seconds, attack=.07, release=.12, swell=0.0, gain=1.0, cutoff=2600):
    n = int((seconds + release) * SR)
    out = [0.0] * n
    phases = [rng.random(), rng.random()]
    ratios = (1.0, 2.0)  # octave pair of reeds
    mixes = (1.0, .38)
    detune = (1.0, 1.0 + rng.uniform(.0008, .0016))  # reeds are never perfectly in tune
    for i in range(n):
        t = i / SR
        if t < attack:
            env = (t / attack) ** 1.5
        elif t < seconds:
            env = 1.0 + swell * math.sin(math.pi * (t - attack) / max(.01, seconds - attack))
        else:
            env = (1.0 + 0.0) * max(0.0, 1 - (t - seconds) / release)
        pressure = env * (1 + .02 * math.sin(2 * math.pi * 5.2 * t))  # slight bellows shake
        s = 0.0
        for r in range(2):
            phases[r] = (phases[r] + f * ratios[r] * detune[r] / SR) % 1.0
            x = phases[r] * TABLE
            j = int(x)
            frac = x - j
            s += mixes[r] * (REED[j] * (1 - frac) + REED[(j + 1) % TABLE] * frac)
        out[i] = s * pressure * gain
    # Brighter with pressure is approximated by a fixed reed-chamber low-pass plus a soft body resonance.
    out = one_pole_lp(out, cutoff)
    return out


def bandoneon(rng):
    """A lone bandoneón: an original slow tango phrase in A minor, melody legato over a tango marcato (10 s)."""
    seconds = 10.0
    out = buf(seconds + 1.5)
    bar = 2.4
    # Right hand: an original, slow phrase (note, start beat in seconds within the bar, duration, swell).
    melody = [
        [("E5", 0.0, 1.05, .25), ("D5", 1.1, .3, 0), ("C5", 1.42, .3, 0), ("B4", 1.74, .3, 0), ("C5", 2.06, .5, .1)],
        [("A4", 0.0, .75, .1), ("F5", .8, .75, .3), ("E5", 1.6, .38, 0), ("D5", 2.0, .5, .1)],
        [("G#4", 0.0, .6, .1), ("B4", .62, .36, 0), ("D5", 1.0, .4, 0), ("F5", 1.42, .5, .2), ("E5", 1.95, .6, .1)],
        [("C5", 0.0, .55, .1), ("B4", .58, .3, 0), ("A4", .92, 1.9, .25)],
    ]
    # Left hand: tango marcato in four, accents on 1 and 3.
    chords = [["A3", "C4", "E4"], ["D3", "F3", "A3"], ["E3", "G#3", "D4"], ["A3", "C4", "E4"]]
    basses = ["A2", "D2", "E2", "A2"]
    start = .2
    for b in range(4):
        t0 = start + b * bar
        for note_name, at, dur, swell in melody[b]:
            add(out, bellows_note(rng, note_freq(note_name), dur, .06, .1, swell, .55, 3000), t0 + at + rng.uniform(-.01, .015))
        beats = 4 if b < 3 else 2
        for beat in range(beats):
            accent = 1.0 if beat % 2 == 0 else .7
            tb = t0 + beat * bar / 4
            add(out, bellows_note(rng, note_freq(basses[b]), .22, .02, .08, 0, .30 * accent, 1500), tb)
            for c in chords[b]:
                add(out, bellows_note(rng, note_freq(c), .2, .02, .08, 0, .14 * accent, 1800), tb + .01)
    # A small, slightly dark room.
    room = list(out)
    for d, g in ((.023, .22), (.041, .17), (.067, .12), (.11, .09), (.17, .06)):
        add(room, out, d, g)
    room = room[: int(seconds * SR)]
    n = len(room)
    fade = int(1.0 * SR)
    for i in range(fade):
        room[n - 1 - i] *= i / fade
    return room


def chirp_train(rng, seconds, freq, period, offset):
    out = buf(seconds)
    t = offset
    while t < seconds - .1:
        for k in range(3):
            add(out, ping(freq, .02, .006), t + k * .032, 1.0)
        t += period * rng.uniform(.92, 1.08)
    return out


def bark(rng):
    out = buf(.3)
    n = int(.18 * SR)
    phase = 0.0
    for i in range(n):
        t = i / SR
        phase += 2 * math.pi * (520 - 700 * t) / SR
        out[i] = (math.sin(phase) + .5 * math.sin(2 * phase)) * math.exp(-t / .05) * min(1.0, t / .006)
    grit = band(noise(.12, rng), 600, 2400)
    add(out, shaped(grit, env_exp(len(grit), .03)), 0.0, .5)
    return one_pole_lp(out, 1200)


def night_ambience(rng):
    """Night street: soft wind, two crickets and a distant dog."""
    seconds = 8.0
    n = int(seconds * SR)
    wind = one_pole_lp(noise(seconds, rng), 320)
    out = [w * (.5 + .3 * math.sin(2 * math.pi * .13 * i / SR)) for i, w in enumerate(wind)]
    add(out, chirp_train(rng, seconds, 4400, .55, .2), 0.0, .05)
    add(out, chirp_train(rng, seconds, 4950, .8, .45), 0.0, .035)
    add(out, echo(bark(rng), ((.38, .3), (.8, .12))), 3.6, .16)
    add(out, echo(bark(rng), ((.38, .3), (.8, .12))), 3.95, .13)
    return out[:n]


def ember_blow(rng):
    """A long soft blow, then the ember catches again with a rush of crackle."""
    seconds = 2.2
    n = int(seconds * SR)
    breath = band(noise(seconds, rng), 350, 2600)
    out = shaped(breath, envelope(n, ((0, 0), (.18, .8), (.85, .65), (1.15, 0))))
    whoosh = one_pole_lp(noise(seconds, rng), 380)
    add(out, shaped(whoosh, envelope(n, ((0, 0), (.6, 0), (1.1, 1.0), (2.2, 0)))), 0.0, .9)
    pops = crackle(rng, seconds, 26, 1.0, 7500)
    add(out, shaped(pops, envelope(n, ((0, 0), (.7, 0), (1.05, 1.0), (2.2, .2)))), 0.0, .9)
    return out


def spark(rng):
    """The «?» lights up: a quick burst of bright sparks and a short hiss."""
    seconds = .9
    out = buf(seconds)
    for k in range(9):
        pop = band(noise(.01, rng), 2500, 11000)
        add(out, shaped(pop, env_exp(len(pop), .002)), .01 + k * .028 + rng.uniform(0, .012), rng.uniform(.6, 1.0))
    hiss = band(noise(.7, rng), 3500, 11000)
    add(out, shaped(hiss, env_exp(len(hiss), .16)), .03, .25)
    add(out, ping(1760, .45, .12, ((1.0, 1.0), (2.0, .3), (3.0, .1))), .05, .12)
    return out


META = """fileFormatVersion: 2
guid: {guid}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 7
  defaultSettings:
    loadType: 0
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: 0.7
    conversionMode: 0
  platformSettingOverrides: {{}}
  forceToMono: 1
  normalize: 0
  preloadAudioData: 1
  loadInBackground: 0
  ambisonic: 0
  3D: 0
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def main():
    out_dir = sys.argv[1] if len(sys.argv) > 1 else os.path.join("Assets", "Resources", "Audio")
    os.makedirs(out_dir, exist_ok=True)
    clips = {
        "finale-crowd-fade": crowd_fade(random.Random(41)),
        "finale-floodlight-clac": floodlight_clac(random.Random(42)),
        "finale-street-night": street_night(random.Random(43)),
        "finale-caja": caja(random.Random(44)),
        "finale-embers": embers(random.Random(45)),
        "finale-bandoneon": bandoneon(random.Random(51)),
        "finale-night-ambience": night_ambience(random.Random(47)),
        "finale-ember-blow": ember_blow(random.Random(48)),
        "finale-spark": spark(random.Random(49)),
    }
    for name, samples in clips.items():
        path = os.path.join(out_dir, name + ".wav")
        write_wav(path, finalize(samples, fade_ms=120 if len(samples) > SR else 6))
        meta = path + ".meta"
        if not os.path.exists(meta):
            with open(meta, "w") as f:
                f.write(META.format(guid=uuid.uuid4().hex))
        print("%s  %.2fs" % (path, len(samples) / SR))


if __name__ == "__main__":
    main()
