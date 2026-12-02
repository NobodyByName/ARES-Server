namespace Ares.Common.Game.Enemies;

/// <summary>How a procedural activation pattern splits its activations into bursts.</summary>
public enum ProceduralBurstType
{
    /// <summary>Medium-length patterns of bursts from 15% to 70% of the activations.</summary>
    Mixed,

    /// <summary>Shorter patterns of bursts from 15% to 35% of the activations.</summary>
    Short,

    /// <summary>Longer patterns of bursts from 20% to 80% of the activations.</summary>
    Long,
}

/// <summary>
/// A capability's procedural activation settings (its state machine's activation pattern data), the inputs of
/// <see cref="ProceduralPattern.Generate"/>. Times are in seconds.
/// </summary>
/// <param name="TimeBetweenActivations">Delay between two activations inside a burst.</param>
/// <param name="TimeBetweenActivationsRandomness">Each delay inside a burst is drawn this much either side of <paramref name="TimeBetweenActivations"/> (0 for none).</param>
/// <param name="DesiredPatternDuration">Length the number of activations is planned from, before the burst type's scale.</param>
/// <param name="AddImmediateInitialBurst">Whether the first activation comes at once, adding one activation to the pattern.</param>
/// <param name="BurstType">How the activations are split into bursts.</param>
public sealed record ProceduralPatternSettings(
    double TimeBetweenActivations,
    double TimeBetweenActivationsRandomness,
    double DesiredPatternDuration,
    bool AddImmediateInitialBurst,
    ProceduralBurstType BurstType);
