using UnityEngine;

/// <summary>Normalizes the encounter cast's existing sprite assets at runtime.</summary>
public static class NeoForestCast
{
    public static void Apply(NeoForestStoryDirector director)
    {
        if (director == null || director.encounter == null) return;
        var rival = director.encounter.rivalCreature;
        if (rival == null || rival.visual == null) return;

        // Junquin's 32px frames are imported at 32 PPU; the forest cast uses
        // 16 PPU. Keep the actor and collider untouched and only size its art.
        var scale = rival.visual.localScale;
        scale.x = scale.x < 0 ? -2f : 2f;
        scale.y = 2f;
        rival.visual.localScale = scale;

        // The scene's serialized still is Pluvi, but this animator plays Junquin.
        // Sample the existing idle clip so the first frame matches its walk cycle.
        var animator = rival.visual.GetComponent<Animator>();
        if (animator == null || animator.runtimeAnimatorController == null) return;
        foreach (var clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip != null && clip.name == "PsyduckIdleFront")
            {
                clip.SampleAnimation(rival.visual.gameObject, 0f);
                break;
            }
        }
    }
}
