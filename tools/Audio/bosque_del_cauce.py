"""Background theme for Bosque del Cauce: a calm GBA-style forest loop in D major.

Form (32 bars at 92 BPM, ~83 s): A (theme, ends open on A) - A' (theme answered, ends on D)
- B (softer, minor colour, lower register) - A' again, which lands on D and loops to bar 1.
The G chord carries a C# (Lydian colour) in A' bar 6, the only "magic" note of the piece.

    python tools/Audio/bosque_del_cauce.py
writes Assets/_Project/Audio/Music/BosqueDelCauce.wav and docs/audio/BosqueDelCauce.mid
"""
import os
import sys

import numpy as np

sys.path.insert(0, os.path.dirname(__file__))
import chiptune as ct  # noqa: E402

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..'))
WAV = os.path.join(ROOT, 'Assets', '_Project', 'Audio', 'Music', 'BosqueDelCauce.wav')
MID = os.path.join(ROOT, 'docs', 'audio', 'BosqueDelCauce.mid')

CHORDS = {
    'D': ['D', 'F#', 'A'], 'Bm': ['B', 'D', 'F#'], 'G': ['G', 'B', 'D'], 'A': ['A', 'C#', 'E'],
    'F#m': ['F#', 'A', 'C#'], 'Em': ['E', 'G', 'B'],
}
PROGRESSION = {
    'A': ['D', 'Bm', 'G', 'A', 'D', 'F#m', 'Em', 'A'],
    "A'": ['D', 'Bm', 'G', 'A', 'Bm', 'G', 'A', 'D'],
    'B': ['Em', 'F#m', 'G', 'A', 'Em', 'F#m', 'G', 'A'],
}
FORM = ['A', "A'", 'B', "A'"]

# Melody per section, one line per bar (4 beats each).
MELODY = {
    'A': [
        [('F#4', 1), ('A4', 1), ('D5', 1.5), ('C#5', .5)],
        [('B4', 2), ('A4', 1), ('F#4', 1)],
        [('G4', 1), ('B4', 1), ('D5', 1), ('E5', 1)],
        [('E5', 1.5), ('D5', .5), ('C#5', 2)],
        [('F#4', 1), ('A4', 1), ('D5', 1), ('F#5', 1)],
        [('C#5', 1.5), ('B4', .5), ('A4', 2)],
        [('B4', 1), ('C#5', 1), ('D5', 1), ('E5', 1)],
        [('C#5', 3), ('r', 1)],
    ],
    "A'": [
        [('F#4', 1), ('A4', 1), ('D5', 1.5), ('C#5', .5)],
        [('B4', 2), ('D5', 1), ('F#5', 1)],
        [('G5', 1.5), ('F#5', .5), ('E5', 1), ('D5', 1)],
        [('E5', 3), ('r', 1)],
        [('D5', 1), ('C#5', 1), ('B4', 1), ('F#4', 1)],
        [('G4', 1), ('B4', 1), ('C#5', 1), ('D5', 1)],
        [('E5', 1.5), ('F#5', .5), ('E5', 1), ('C#5', 1)],
        [('D5', 3), ('r', 1)],
    ],
    'B': [
        [('B4', 2), ('G4', 1), ('E4', 1)],
        [('A4', 2), ('F#4', 1), ('C#5', 1)],
        [('B4', 1.5), ('A4', .5), ('G4', 1), ('D5', 1)],
        [('C#5', 3), ('r', 1)],
        [('E5', 2), ('D5', 1), ('B4', 1)],
        [('C#5', 2), ('A4', 1), ('F#4', 1)],
        [('G4', 1), ('A4', 1), ('B4', 1), ('D5', 1)],
        [('E5', 2), ('C#5', 1), ('A4', 1)],
    ],
}


def voiced(chord, octave):
    """Close triad from the root upwards, wrapping notes below the root into the next octave."""
    names = CHORDS[chord]
    root = ct.midi(names[0] + str(octave))
    out = []
    for name in names:
        m = ct.midi(name + str(octave))
        out.append(name + str(octave + (m < root)))
    return out


def melody():
    # The B section is sung a little softer so the return of the theme lifts.
    return [(n, beats, .75 if section == 'B' else 1.0) for section in FORM for bar in MELODY[section] for n, beats in bar]


def arpeggio():
    events = []
    for section in FORM:
        for chord in PROGRESSION[section]:
            a, b, c = voiced(chord, 4)
            if section == 'B':  # held, quieter dyads: the B section breathes
                events += [([a, c], 2, .4), ([b, c], 2, .3)]
            else:
                pattern = [a, b, c, b, a, b, c, b]
                events += [(n, .5, .9 if i % 2 == 0 else .6) for i, n in enumerate(pattern)]
    return events


def bass():
    events = []
    for section in FORM:
        for chord in PROGRESSION[section]:
            root, _, fifth = voiced(chord, 2)
            octave = root[:-1] + '3'
            if section == 'B':
                events += [(root, 2, .8), (fifth, 2, .7)]
            else:
                events += [(root, 1.5), (root, .5, .7), (fifth, 1), (octave, 1, .8)]
    return events


def drums():
    events = []
    for section in FORM:
        for _ in PROGRESSION[section]:
            if section == 'B':
                events += [('kick', 2, .7), ('shaker', 1, .6), ('shaker', 1, .4)]
            else:
                events += [('kick', .5), ('shaker', .5, .5), ('hat', .5, .6), ('kick', .5, .6),
                           ('snare', .5, .45), ('shaker', .5, .5), ('hat', .5, .6), ('shaker', .5, .4)]
    return events


SONG = {
    'bpm': 92,
    'beats': 32 * 4,
    'tracks': [
        {'name': 'Melodia', 'events': melody(), 'volume': .30, 'pan': .1, 'echo': (.75, .35, .35), 'program': 80,
         'instrument': {'wave': 'pulse', 'duty': .25, 'attack': .01, 'decay': .25, 'sustain': .55, 'release': .12,
                        'vibrato': (.006, 5.5, .18), 'lowpass': 6000}},
        {'name': 'Arpegio', 'events': arpeggio(), 'volume': .11, 'pan': -.35, 'program': 81,
         'instrument': {'wave': 'pulse', 'duty': .125, 'attack': .003, 'decay': .12, 'sustain': .35, 'release': .06,
                        'lowpass': 4500}},
        {'name': 'Bajo', 'events': bass(), 'volume': .30, 'program': 33,
         'instrument': {'wave': 'triangle', 'attack': .004, 'decay': .2, 'sustain': .8, 'release': .05, 'gate': .85}},
        {'name': 'Percusion', 'events': drums(), 'volume': .16, 'pan': .2,
         'instrument': {'wave': 'drum', 'lowpass': 9000}},
    ],
}


def check(song):
    for track in song['tracks']:
        total = sum(e[1] for e in track['events'])
        assert abs(total - song['beats']) < 1e-6, (track['name'], total)


if __name__ == '__main__':
    check(SONG)
    out = ct.master(ct.render(SONG))
    os.makedirs(os.path.dirname(WAV), exist_ok=True)
    os.makedirs(os.path.dirname(MID), exist_ok=True)
    ct.write_wav(WAV, out)
    ct.write_midi(MID, SONG)
    rms = 20 * np.log10(np.sqrt((out ** 2).mean()))
    print(f'{len(out) / ct.RATE:.1f} s, peak {20 * np.log10(np.abs(out).max()):.1f} dBFS, rms {rms:.1f} dBFS')
