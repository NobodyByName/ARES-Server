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

/// <summary>One knockback level: the animations of a strength.</summary>
/// <param name="Strength">The strength the level is for.</param>
/// <param name="Duration">Seconds after which the character moves on its own again, out of every animation but the downward one.</param>
/// <param name="Clips">The animations, one per <see cref="KnockbackSide"/>; null for a side without one.</param>
public sealed record KnockbackLevel(ForceMagnitude Strength, double Duration, IReadOnlyList<RootMotionClip?> Clips);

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

    /// <summary>Highest speed of a <see cref="ForceMagnitude.Custom"/> push the node holds, in centimetres per second.</summary>
    public const double CustomSpeedMaximum = 2500;

    /// <summary>Bits of the speed of a <see cref="ForceMagnitude.Custom"/> push.</summary>
    public const int CustomSpeedBits = 12;

    /// <summary>
    /// Ticks at the start of a <see cref="ForceMagnitude.Custom"/> push in which it still launches the character off the ground
    /// it stands on (0.1 s).
    /// </summary>
    public const int LaunchTicks = 3;

    /// <summary>Ticks (0.2 s) a <see cref="ForceMagnitude.Custom"/> push has to last longer than for the ground to end it.</summary>
    public const int LeastThrownTicks = 6;

    /// <summary>Ticks (1 s) after which a <see cref="ForceMagnitude.Custom"/> push ends on the next one, though the character is still in the air.</summary>
    public const int MostThrownTicks = 30;
}
