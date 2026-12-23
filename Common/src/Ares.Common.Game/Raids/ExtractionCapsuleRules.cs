using Ares.Structs.Game.World;

namespace Ares.Common.Game.Raids;

/// <summary>
/// The operator's choices for the capsules of MultiProbe extraction points (<c>extraction-capsules.json</c>). The game files
/// hold a capsule's times, but not the server's rules that use them.
/// </summary>
/// <param name="PodProtection">Whether nothing hurts a player in a pod.</param>
/// <param name="Noise">Whether ARCs hear a capsule come down and leave.</param>
/// <param name="DepartureNoiseSeconds">Seconds from its lift-off during which they hear it leave.</param>
public sealed record ExtractionCapsuleRules(bool PodProtection, bool Noise, double DepartureNoiseSeconds)
{
    /// <summary>Seconds a landed capsule stays when nobody gets in, or null for the game's own time.</summary>
    public double? OpenSeconds { get; init; }

    /// <summary>Seconds it still stays once the first player is in a pod, or null for the game's own time.</summary>
    public double? FirstPlayerSeconds { get; init; }

    /// <summary>Seconds its departure waits after the latest use of a pod, or null for the game's own time.</summary>
    public double? GraceSeconds { get; init; }

    /// <summary>Most seconds the uses of the pods put its departure off, or null for the game's own time.</summary>
    public double? GreatestGraceSeconds { get; init; }

    /// <summary>Puts the operator's departure times in place of the game's.</summary>
    /// <param name="model">What the points of a map share, or null on a map without any.</param>
    /// <returns>The same with the operator's times.</returns>
    public MultiProbeModel? Timed(MultiProbeModel? model) => model is null ? null : model with
    {
        OpenSeconds = OpenSeconds ?? model.OpenSeconds,
        EarlyDepartureSeconds = FirstPlayerSeconds ?? model.EarlyDepartureSeconds,
        GraceSeconds = GraceSeconds ?? model.GraceSeconds,
        MaxGraceSeconds = GreatestGraceSeconds ?? model.MaxGraceSeconds,
    };
}
