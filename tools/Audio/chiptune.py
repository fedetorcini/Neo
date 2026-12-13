"""Small GBA-style chiptune synth: pulse, triangle and noise voices rendered from a score.

A song is a dict of tracks; each track is a list of (note, beats) events plus an instrument.
Notes are names like 'F#4', or 'r' for a rest; a list of names sounds together; an optional
third value is the velocity (0..1).
render() returns a float stereo buffer that loops seamlessly (release and echo tails are
wrapped onto the start). write_midi() exports the same score so it can be re-orchestrated.
"""
import struct

import numpy as np
from scipy.io import wavfile

RATE = 44100
NAMES = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}


def midi(note):
    name, octave = note[:-1], int(note[-1])
    return 12 * (octave + 1) + NAMES[name[0]] + name.count('#') - name.count('b')


def freq(m):
    return 440.0 * 2 ** ((m - 69) / 12)


# --- oscillators -------------------------------------------------------------------------

def pulse(f, n, duty, vibrato=None):
    t = np.arange(n) / RATE
    phase = f * t
    if vibrato:
        depth, speed, delay = vibrato
        ramp = np.clip((t - delay) / 0.25, 0, 1)
        phase = np.cumsum(f * (1 + depth * ramp * np.sin(2 * np.pi * speed * t))) / RATE
    return np.where(phase % 1 < duty, 1.0, -1.0)


def triangle(f, n):
    phase = (f * np.arange(n) / RATE) % 1
    tri = 4 * np.abs(phase - 0.5) - 1
    return np.round(tri * 7.5) / 7.5  # 4-bit wave channel steps, like the GBA


def noise(n, seed, short=False):
    # 15-bit (or 7-bit "metallic") LFSR, clocked at a fixed rate like the hardware.
    rng_state, out, clock = seed | 1, np.empty(n), 12000
    step = RATE / clock
    value, acc = 1.0, 0.0
    for i in range(n):
        acc += 1
        if acc >= step:
            acc -= step
            bit = (rng_state ^ (rng_state >> 1)) & 1
            rng_state = (rng_state >> 1) | (bit << 14)
            if short:
                rng_state = (rng_state & ~(1 << 6)) | (bit << 6)
            value = 1.0 if rng_state & 1 else -1.0
        out[i] = value
    return out


def envelope(n, attack, decay, sustain, release_n):
    env = np.full(n + release_n, sustain)
    a, d = int(attack * RATE), int(decay * RATE)
    a = min(a, n)
    env[:a] = np.linspace(0, 1, a, endpoint=False) if a else env[:a]
    d = min(d, n - a)
    env[a:a + d] = np.linspace(1, sustain, d, endpoint=False)
    level = env[n - 1] if n else sustain
    env[n:] = np.linspace(level, 0, release_n)
    return env


def lowpass(x, cutoff):
    k = 1 - np.exp(-2 * np.pi * cutoff / RATE)
    from scipy.signal import lfilter
    return lfilter([k], [1, k - 1], x)


# --- instruments ---------------------------------------------------------------------------

def tone(inst, m, n):
    release = int(inst.get('release', 0.08) * RATE)
    env = envelope(n, inst.get('attack', 0.005), inst.get('decay', 0.15), inst.get('sustain', 0.6), release)
    total = n + release
    f = freq(m)
    if inst['wave'] == 'pulse':
        wave = pulse(f, total, inst.get('duty', 0.25), inst.get('vibrato'))
    else:
        wave = triangle(f, total)
    return wave * env


def drum(kind, seed):
    if kind == 'kick':
        n = int(0.16 * RATE)
        t = np.arange(n) / RATE
        f = 55 + 110 * np.exp(-t * 35)
        body = np.sin(2 * np.pi * np.cumsum(f) / RATE) * np.exp(-t * 18)
        return body + 0.15 * noise(n, seed) * np.exp(-t * 90)
    if kind == 'hat':
        n = int(0.05 * RATE)
        return noise(n, seed, short=True) * np.exp(-np.arange(n) / RATE * 70) * 0.5
    if kind == 'shaker':
        n = int(0.09 * RATE)
        t = np.arange(n) / RATE
        return lowpass(noise(n, seed), 7000) * np.minimum(t / 0.02, 1) * np.exp(-t * 40) * 0.6
    if kind == 'snare':
        n = int(0.18 * RATE)
        t = np.arange(n) / RATE
        return noise(n, seed) * np.exp(-t * 22) * 0.7 + np.sin(2 * np.pi * 180 * t) * np.exp(-t * 30) * 0.3
    raise ValueError(kind)


# --- rendering ------------------------------------------------------------------------------

def render(song):
    beat = 60 / song['bpm']
    length = int(round(song['beats'] * beat * RATE))
    tail = int(3 * RATE)
    mix = np.zeros((length + tail, 2))
    for track in song['tracks']:
        inst = track['instrument']
        buf = np.zeros(length + tail)
        pos = 0.0
        hit = 0
        for event in track['events']:
            note, beats, vel = (event + (1.0,))[:3]
            start = int(round(pos * beat * RATE))
            n = int(round(beats * beat * RATE * inst.get('gate', 0.92)))
            pos += beats
            if note == 'r':
                continue
            if inst['wave'] == 'drum':
                sound = drum(note, 0x1234 + hit * 77)
                hit += 1
            else:
                sound = sum(tone(inst, midi(x), n) for x in (note if isinstance(note, list) else [note]))
            end = min(start + len(sound), len(buf))
            buf[start:end] += sound[:end - start] * vel
        if inst.get('lowpass'):
            buf = lowpass(buf, inst['lowpass'])
        buf *= track['volume']
        if track.get('echo'):
            delay_beats, feedback, wet = track['echo']
            d = int(round(delay_beats * beat * RATE))
            wet_buf = np.zeros_like(buf)
            for i in range(1, 6):
                shifted = np.zeros_like(buf)
                shifted[d * i:] = buf[:len(buf) - d * i]
                wet_buf += shifted * feedback ** (i - 1)
            buf = buf + lowpass(wet_buf, 3500) * wet
        pan = track.get('pan', 0.0)
        mix[:, 0] += buf * np.sqrt((1 - pan) / 2) * np.sqrt(2)
        mix[:, 1] += buf * np.sqrt((1 + pan) / 2) * np.sqrt(2)
    # Wrap the tails (releases, echoes) onto the start so the loop has no seam.
    out = mix[:length].copy()
    out[:tail] += mix[length:length + tail]
    return out


def master(out, peak_db=-1.5):
    out = out - out.mean(axis=0)
    out = np.tanh(out / np.abs(out).max() * 1.2) / np.tanh(1.2)  # gentle soft clip
    return out * 10 ** (peak_db / 20)


def write_wav(path, out):
    wavfile.write(path, RATE, (np.clip(out, -1, 1) * 32767).astype(np.int16))


def write_midi(path, song):
    ppq = 480

    def varlen(v):
        data = [v & 0x7F]
        while v > 0x7F:
            v >>= 7
            data.insert(0, (v & 0x7F) | 0x80)
        return bytes(data)

    drum_map = {'kick': 36, 'snare': 38, 'hat': 42, 'shaker': 70}
    chunks = []
    tempo = int(60_000_000 / song['bpm'])
    chunks.append(b'\x00\xff\x51\x03' + tempo.to_bytes(3, 'big') + b'\x00\xff\x2f\x00')
    for ch, track in enumerate(song['tracks']):
        drums = track['instrument']['wave'] == 'drum'
        channel = 9 if drums else ch
        events, pos = [], 0
        for event in track['events']:
            note, beats, vel = (event + (1.0,))[:3]
            ticks = int(round(beats * ppq))
            if note != 'r':
                notes = [drum_map[note]] if drums else [midi(x) for x in (note if isinstance(note, list) else [note])]
                off = pos + (ticks // 2 if drums else int(ticks * 0.92))
                for m in notes:
                    events.append((pos, 1, bytes([0x90 | channel, m, int(100 * vel)])))
                    events.append((off, 0, bytes([0x80 | channel, m, 0])))
            pos += ticks
        events.sort(key=lambda e: (e[0], e[1]))
        data, last = bytearray(), 0
        name = track['name'].encode()
        data += b'\x00\xff\x03' + varlen(len(name)) + name
        if not drums:
            data += b'\x00' + bytes([0xC0 | channel, track.get('program', 80)])
        for t, _, msg in events:
            data += varlen(t - last) + msg
            last = t
        data += b'\x00\xff\x2f\x00'
        chunks.append(bytes(data))
    with open(path, 'wb') as f:
        f.write(b'MThd' + struct.pack('>IHHH', 6, 1, len(chunks), ppq))
        for c in chunks:
            f.write(b'MTrk' + struct.pack('>I', len(c)) + c)
