namespace Ares.Structs.Game.World;

/// <summary>Lifecycle state of an unstable loot container (<c>EUnstableLootContainerState</c>).</summary>
public enum UnstableLootContainerState
{
    /// <summary>Undisturbed and waiting to be triggered.</summary>
    Armed = 0,

    /// <summary>Countdown has started; raiders can still search it.</summary>
    Ticking = 1,

    /// <summary>Final fuse before detonation.</summary>
    Fusing = 2,

    /// <summary>Detonated and no longer searchable.</summary>
    Detonated = 3,
}
