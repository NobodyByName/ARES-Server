using Ares.Structs.Game.Physics;

namespace Ares.Structs.Game.Movement;

/// <summary>Which of a knockback level's animations plays, in the order the graph makes their clip nodes.</summary>
public enum KnockbackSide : byte
{
    /// <summary>The push goes straight down.</summary>
    Downward,

    /// <summary>The push goes against the character's heading.</summary>
    Backward,

    /// <summary>The push goes along the character's heading.</summary>
    Forward,

    /// <summary>The push goes to the character's left.</summary>
    Left,

    /// <summary>The push goes to the character's right.</summary>
    Right,
}

/// <summary>One knockback animation.</summary>
/// <param name="Name">Animation name.</param>
/// <param name="SampleRate">Root frames per animation second.</param>
/// <param name="Length">Play length in seconds.</param>
/// <param name="Root">Horizontal root position at each frame; empty when the animation does not move the character.</param>
public sealed record KnockbackClip(string Name, double SampleRate, double Length, IReadOnlyList<HeavyLandingRootPoint> Root);

/// <summary>One knockback level: the animations of a strength.</summary>
/// <param name="Strength">The strength the level is for.</param>
/// <param name="Duration">Seconds after which the character moves on its own again, out of every animation but the downward one.</param>
/// <param name="Clips">The animations, one per <see cref="KnockbackSide"/>; null for a side without one.</param>
public sealed record KnockbackLevel(ForceMagnitude Strength, double Duration, IReadOnlyList<KnockbackClip?> Clips);

/// <summary>
/// The knockback node (<c>UPendulumKnockBackNodeData</c>): a push plays one animation, which moves the character along a fixed
/// heading while its movement input is ignored.
/// </summary>
public static class KnockbackParameters
{
    /// <summary>Animations per level, one for each <see cref="KnockbackSide"/>.</summary>
    public const int ClipsPerLevel = 5;

    /// <summary>Seconds after which the character moves on its own again out of a downward animation.</summary>
    public const double DownwardDuration = 6;

    /// <summary>Vertical part of a push's direction below which it goes straight down.</summary>
    public const double DownwardDirectionZ = -0.99;

    /// <summary>Degrees between the character's heading and the push from which it goes backward.</summary>
    public const double BackwardDegrees = 135;

    /// <summary>Degrees between the character's heading and the push above which it goes to a side.</summary>
    public const double SideDegrees = 45;

    /// <summary>Ticks the transition into a knockback lasts and blends over, its first tick included (0.1 s).</summary>
    public const int EntryTicks = 3;

    /// <summary>Ticks the transition from a knockback back to ground movement lasts and blends over, its first tick included (0.1 s).</summary>
    public const int ExitTicks = 3;
}
