using Ares.Common.GameData;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>A way of walking an ARC learned, with the network that walks it.</summary>
/// <param name="Walk">The way of walking.</param>
/// <param name="Network">Its network.</param>
public sealed record ArcTrainedStep(ArcTrainedWalk Walk, ArcWalkNetwork Network);

/// <summary>
/// The ways of walking one class of ARC learned. They never change, so all ARCs of the class share them.
/// </summary>
public sealed class ArcTrainedGaits
{
    private readonly Dictionary<(ArcTrainedGait Gait, bool Maimed), ArcTrainedStep> _steps;

    private ArcTrainedGaits(ArcWalkerFrame frame, Dictionary<(ArcTrainedGait Gait, bool Maimed), ArcTrainedStep> steps)
    {
        Frame = frame;
        _steps = steps;
        Walks = [.. steps.Values.Select(step => step.Walk)];
    }

    /// <summary>The body they are for.</summary>
    internal ArcWalkerFrame Frame { get; }

    /// <summary>All of them.</summary>
    internal IReadOnlyList<ArcTrainedWalk> Walks { get; }

    /// <summary>The ways of walking of an ARC.</summary>
    /// <param name="walker">How the ARC is built.</param>
    /// <param name="steps">The ways it learned.</param>
    /// <param name="mostSpeed">The fastest it is ever told to go, in cm/s: it only has to know how to sprint where its walk is slower.</param>
    /// <returns>Them, or null when they are not for that body or some way it has to move is missing.</returns>
    public static ArcTrainedGaits? Of(ArcWalker walker, IEnumerable<ArcTrainedStep> steps, double mostSpeed)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArcTrainedStep[] learned = [.. steps];
        if (learned.Length == 0 || ArcWalkerFrame.Of(walker) is not { } frame)
        {
            return null;
        }

        Dictionary<(ArcTrainedGait, bool), ArcTrainedStep> fitting = [];
        foreach (ArcTrainedStep step in learned.Where(step => Fits(step.Walk, frame)))
        {
            fitting.TryAdd((step.Walk.Gait, step.Walk.Maimed), step);
        }

        return fitting.TryGetValue((ArcTrainedGait.Walk, false), out ArcTrainedStep? walk) && fitting.ContainsKey((ArcTrainedGait.Stand, false))
            && (mostSpeed <= FastestOf(walk.Walk) || fitting.ContainsKey((ArcTrainedGait.Sprint, false)))
            ? new ArcTrainedGaits(frame, fitting) : null;
    }

    /// <summary>The fastest an ARC learned to go in a way of walking.</summary>
    /// <param name="walk">The way of walking.</param>
    /// <returns>The speed, in cm/s.</returns>
    internal static double FastestOf(ArcTrainedWalk walk) => walk.Senses.OfType<ArcPaceSense>().Select(pace => pace.MostSpeed).FirstOrDefault(double.PositiveInfinity);

    /// <summary>The way of walking for a moment.</summary>
    /// <param name="gait">How it moves.</param>
    /// <param name="maimed">Whether it lost a part of a leg.</param>
    /// <returns>The way; the one for whole legs when it never learned to walk without them, and its walk when it never learned to sprint.</returns>
    internal ArcTrainedStep Choose(ArcTrainedGait gait, bool maimed) =>
        _steps.GetValueOrDefault((gait, maimed)) ?? _steps.GetValueOrDefault((gait, false)) ?? Choose(ArcTrainedGait.Walk, maimed);

    // Each joint has an action and so may each leg for its friction, and the body two ways to point, by three values each.
    private static bool Fits(ArcTrainedWalk walk, ArcWalkerFrame frame) =>
        walk.Actions == (frame.Limbs.Length * (ArcLimb.Speeds + (walk.Drives.Grip is null ? 0 : 1))) + (walk.Drives.Twist > 0 ? ArcTrainedWalker.TwistActions : 0)
        && ArcWalkSenses.Count(walk, frame.Limbs.Length) == walk.Features;
}
