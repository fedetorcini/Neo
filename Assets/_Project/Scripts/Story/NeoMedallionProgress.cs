using System;
using UnityEngine;

/// <summary>One shared quest state, owned and saved by DemoBootstrap.</summary>
[Serializable]
public sealed class NeoMedallionProgress
{
    [SerializeField] private bool accepted;
    [SerializeField] private bool collected;
    [SerializeField] private bool returned;

    public bool Accepted => accepted;
    public bool Collected => collected;
    public bool Returned => returned;
    public bool HasMedallion => collected && !returned;
    public bool IsValid => !returned || (accepted && collected);

    public void Accept() => accepted = true;

    public bool TryCollect()
    {
        if (collected) return false;
        collected = true;
        return true;
    }

    public bool TryReturn()
    {
        if (!HasMedallion) return false;
        accepted = true;
        returned = true;
        return true;
    }
}
