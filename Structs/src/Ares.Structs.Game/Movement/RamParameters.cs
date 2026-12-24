namespace Ares.Structs.Game.Movement;

/// <summary>What a ram plays once it hits something, in the order the graph makes their clip nodes.</summary>
public enum RamReaction : byte
{
    /// <summary>It hit someone.</summary>
    Success,

    /// <summary>It ran into a wall.</summary>
    FailSmall,

    /// <summary>It ran into a wall and took the last of the character's stamina.</summary>
    FailBig,
}

/// <summary>The ram's metrics and animations (<c>URamSequenceData</c>).</summary>
/// <param name="Distance">Distance the ram covers, in world units; scales its animation's root motion.</param>
/// <param name="AuthoredDistance">Root distance its animation was authored for.</param>
/// <param name="ReactionBlendSeconds">Seconds a reaction takes over from the ram's animation in.</param>
/// <param name="Clip">The ram's own animation.</param>
/// <param name="Reactions">The animations that end it, one per <see cref="RamReaction"/>.</param>
public sealed record RamSequence(double Distance, double AuthoredDistance, double ReactionBlendSeconds, RootMotionClip Clip, IReadOnlyList<RootMotionClip> Reactions)
{
    /// <summary>What the root motion of <see cref="Clip"/> is multiplied by.</summary>
    public double Scale => AuthoredDistance > 0 ? Distance / AuthoredDistance : 1;
}

/// <summary>
/// The ram node (<c>UPendulumRamNodeData</c>), the move of the Bull Rush skill: a sprinting character with empty hands rushes
/// straight on, and pushes the first player or ARC it runs into.
/// </summary>
public static class RamParameters
{
    /// <summary>Animations a ram can end with, one for each <see cref="RamReaction"/>.</summary>
    public const int Reactions = 3;

    /// <summary>The shortest blend into a reaction, in seconds.</summary>
    public const double LeastReactionBlendSeconds = 0.02;

    /// <summary>Horizontal speed from which a sprinting character can ram.</summary>
    public const double LeastSpeed = 325;

    /// <summary>Stamina a ram costs. A character with less left rams as well, and ends up exhausted.</summary>
    public const double StaminaCost = 40;

    /// <summary>Radius of the sphere that looks for something to hit.</summary>
    public const double SweepRadius = 55;

    /// <summary>How far ahead of the character's centre the sphere starts, which also counts as its own reach.</summary>
    public const double SweepOffset = 30;

    /// <summary>How far ahead the sphere looks, in seconds at the character's speed.</summary>
    public const double SweepSeconds = 0.12;

    /// <summary>What the sphere finds counts as hit from this far on.</summary>
    public const double HitDistance = 40;

    /// <summary>What the sphere finds counts as hit once this many ticks of the ram reach it, when that is further than <see cref="HitDistance"/>.</summary>
    public const double HitTicks = 2;

    /// <summary>How much the push goes away from the point that was hit instead of along the ram.</summary>
    public const double ImpactShare = 0.5;

    /// <summary>Ticks the transition from a ram back to ground movement lasts and blends over, its first tick included (0.1 s).</summary>
    public const int ExitTicks = 3;
}
