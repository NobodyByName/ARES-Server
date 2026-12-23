using Ares.Structs.Game.Physics;

namespace Ares.Common.GameData;

/// <summary>How hard a blast pushes the characters it reaches, by how far they are from it.</summary>
/// <param name="Radius">The distance the steps are shares of, in centimetres.</param>
/// <param name="Steps">The strengths, nearest first; beyond the last one it pushes no one.</param>
public sealed record BlastPush(double Radius, IReadOnlyList<BlastPushStep> Steps)
{
    /// <summary>Whether the distance is taken on the level, whatever the difference in height.</summary>
    public bool Level { get; init; }

    /// <summary>The strength at a distance.</summary>
    /// <param name="distance">The distance, in centimetres.</param>
    /// <returns>The strength; <see cref="ForceMagnitude.None"/> beyond the last step.</returns>
    public ForceMagnitude At(double distance)
    {
        double share = distance / Math.Max(Radius, 1);
        return Steps.FirstOrDefault(step => share <= step.UpTo) is { } reached ? reached.Strength : ForceMagnitude.None;
    }

    /// <summary>A push that gets weaker class by class, each over an equal share of the distance.</summary>
    /// <param name="radius">Where it ends, in centimetres.</param>
    /// <param name="hardest">The strength at the blast.</param>
    /// <param name="weakest">The strength where it ends.</param>
    /// <returns>The push.</returns>
    public static BlastPush Even(double radius, ForceMagnitude hardest, ForceMagnitude weakest)
    {
        int classes = Math.Max(hardest - weakest, 0) + 1;
        return new BlastPush(radius, [.. Enumerable.Range(0, classes).Select(step => new BlastPushStep((step + 1) / (double)classes, hardest - step))]);
    }
}

/// <summary>One strength of a <see cref="BlastPush"/>.</summary>
/// <param name="UpTo">The share of the radius up to which it holds.</param>
/// <param name="Strength">The strength.</param>
public sealed record BlastPushStep(double UpTo, ForceMagnitude Strength);
