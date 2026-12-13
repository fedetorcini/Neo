using UnityEngine;

/// <summary>Procedural, scene-scoped sound for the Visual32 river forest story.</summary>
public sealed class NeoForestAudio : MonoBehaviour
{
    const int SampleRate = 22050;
    static NeoForestAudio instance;

    AudioSource effects;
    AudioClip[] effectClips;

    enum Cue { Impact, Push, Rescue, Pendant, Ending }

    public static void Begin(NeoForestStoryDirector director)
    {
        if (director == null) return;
        var current = director.GetComponent<NeoForestAudio>();
        if (current == null) current = director.gameObject.AddComponent<NeoForestAudio>();
        instance = current;
        current.Initialize();
    }

    public static void Impact() => Play(Cue.Impact);
    public static void Push() => Play(Cue.Push);
    public static void Rescue() => Play(Cue.Rescue);
    public static void Pendant() => Play(Cue.Pendant);
    public static void Ending() => Play(Cue.Ending);

    static void Play(Cue cue)
    {
        if (instance == null || instance.effects == null || instance.effectClips == null) return;
        instance.effects.PlayOneShot(instance.effectClips[(int)cue]);
    }

    void Initialize()
    {
        if (effects != null) return;
        effectClips = new[] { BuildImpact(), BuildPush(), BuildRescue(), BuildPendant(), BuildEnding() };

        effects = gameObject.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.65f;
        effects.ignoreListenerPause = false;
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
        if (effectClips == null) return;
        foreach (var clip in effectClips) if (clip != null) Destroy(clip);
    }

    static AudioClip BuildImpact()
    {
        return Make("Neo Forest - Earth Tremor", 0.72f, (t, d, noise) =>
        {
            float body = Mathf.Sin(2f * Mathf.PI * (58f - 25f * t) * t);
            return (body * 0.75f + noise * 0.25f) * Mathf.Exp(-5.5f * t) * (0.75f + 0.25f * Mathf.Sin(t * 40f));
        });
    }

    static AudioClip BuildPush()
    {
        return Make("Neo Forest - Push", 0.38f, (t, d, noise) =>
        {
            float sweep = Mathf.Sin(2f * Mathf.PI * (110f - 55f * t / d) * t);
            return (sweep * 0.55f + noise * 0.45f) * Mathf.Sin(Mathf.PI * t / d) * 0.8f;
        });
    }

    static AudioClip BuildRescue()
    {
        return Notes("Neo Forest - Rescue", new[] { 523.25f, 659.25f, 783.99f }, 0.24f, 0.36f);
    }

    static AudioClip BuildPendant()
    {
        return Notes("Neo Forest - Pendant", new[] { 1046.5f, 1318.51f, 1567.98f }, 0.13f, 0.52f);
    }

    static AudioClip BuildEnding()
    {
        return Notes("Neo Forest - Ending", new[] { 392f, 493.88f, 587.33f, 783.99f }, 0.34f, 0.72f);
    }

    static AudioClip Notes(string name, float[] frequencies, float noteLength, float gap)
    {
        float duration = (frequencies.Length - 1) * gap + noteLength;
        return Make(name, duration, (t, d, noise) =>
        {
            int note = Mathf.Min(frequencies.Length - 1, (int)(t / gap));
            float local = t - note * gap;
            if (local > noteLength) return 0f;
            float fade = Mathf.Min(1f, local / 0.008f) * Mathf.Min(1f, (noteLength - local) / 0.03f);
            float f = frequencies[note];
            float phase = 2f * Mathf.PI * f * local;
            return (Mathf.Sin(phase) * 0.72f + Mathf.Sin(phase * 2f) * 0.16f + Mathf.Sin(phase * 3f) * 0.06f) * fade;
        });
    }

    delegate float Synth(float time, float duration, float noise);

    static AudioClip Make(string name, float duration, Synth synth)
    {
        int count = Mathf.CeilToInt(duration * SampleRate);
        var samples = new float[count];
        uint state = 0x9E3779B9u;
        for (int i = 0; i < count; i++)
        {
            state ^= state << 13; state ^= state >> 17; state ^= state << 5;
            float noise = ((state & 0xFFFF) / 32767.5f) - 1f;
            float t = (float)i / SampleRate;
            float fadeIn = Mathf.Min(1f, t / 0.005f);
            float fadeOut = Mathf.Min(1f, (duration - t) / 0.005f);
            samples[i] = synth(t, duration, noise) * fadeIn * fadeOut * 0.55f;
        }
        return CreateClip(name, samples);
    }

    static AudioClip CreateClip(string name, float[] samples)
    {
        var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
