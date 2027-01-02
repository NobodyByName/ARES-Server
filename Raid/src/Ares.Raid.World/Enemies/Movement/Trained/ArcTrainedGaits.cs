using Ares.Common.Game.Content;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>A way of walking an ARC learned, with the network that walks it.</summary>
/// <param name="Walk">The way of walking.</param>
/// <param name="Network">Its network.</param>
public sealed record ArcTrainedStep(ArcTrainedWalk Walk, ArcWalkNetwork Network)
{
    /// <summary>The fastest it can be told to go, in centimetres per second.</summary>
    public double Fastest { get; init; } = double.PositiveInfinity;

    /// <summary>The network that takes over on rough ground, or null when the same one walks there. It reads the same and moves the joints the same way.</summary>
    public ArcWalkNetwork? Rough { get; init; }

    /// <summary>What it does instead once it is on rough ground, for one whose network can't decide together with the one for that; null otherwise.</summary>
    public ArcTrainedStep? OnRough { get; init; }
}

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
        Walks = [.. steps.Values.Select(step => step.Walk), .. steps.Values.Select(step => step.OnRough?.Walk).OfType<ArcTrainedWalk>()];
        WalkSpeed = Choose(ArcTrainedGait.Walk, maimed: false).Walk.Senses.OfType<ArcPaceSense>().Select(pace => pace.MostSpeed).FirstOrDefault(double.PositiveInfinity);
        MostSpeed = steps.TryGetValue((ArcTrainedGait.Sprint, false), out ArcTrainedStep? sprint) ? sprint.Fastest : WalkSpeed;
    }

    /// <summary>The body they are for.</summary>
    internal ArcWalkerFrame Frame { get; }

    /// <summary>All of them.</summary>
    internal IReadOnlyList<ArcTrainedWalk> Walks { get; }

    /// <summary>What is rough ground for it, or null when it has no network of its own for that.</summary>
    internal ArcRoughGround? RoughGround { get; private init; }

    /// <summary>What it uses for what, when it learned with ARES's own training; null when it walks as the game's own ARC learned to.</summary>
    public IReadOnlyDictionary<ArcWalkUse, ArcWalkUse>? Own { get; private init; }

    /// <summary>The fastest it learned to go at its walk, in centimetres per second; faster, it sprints.</summary>
    internal double WalkSpeed { get; }

    /// <summary>The fastest it can be told to go, in centimetres per second: the speed of its walk for one that never learned to sprint.</summary>
    internal double MostSpeed { get; }

    /// <summary>The ways of walking of an ARC.</summary>
    /// <param name="walker">How the ARC is built.</param>
    /// <param name="steps">The ways it learned.</param>
    /// <returns>Them, or null when they are not for that body or it never learned to walk or to stand.</returns>
    public static ArcTrainedGaits? Of(ArcWalker walker, IEnumerable<ArcTrainedStep> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        ArcTrainedStep[] learned = [.. steps];
        return learned.Length == 0 || ArcWalkerFrame.Of(walker) is not { } frame ? null : Of(frame, learned, null, null);
    }

    /// <summary>
    /// The ways of walking of an ARC that learned them with ARES's own training. Without one for even ground it uses the one for rough ground
    /// everywhere, without one for standing it stands as it walks, without one for lost legs it goes on as with all of them, and without a run
    /// it gets no faster than it walks.
    /// </summary>
    /// <param name="walker">How the ARC is built.</param>
    /// <param name="walks">The walks, each for something else.</param>
    /// <param name="ground">What is rough ground for it.</param>
    /// <returns>Them, or null when they are not for that body or there is none to walk with.</returns>
    /// <exception cref="ArgumentException">A file with the numbers of a network doesn't fit it.</exception>
    public static ArcTrainedGaits? OfOwn(ArcWalker walker, IEnumerable<ArcOwnWalk> walks, ArcRoughGround ground)
    {
        Dictionary<ArcWalkUse, ArcOwnWalk> own = walks.ToDictionary(static one => one.Use);
        if (ArcWalkerFrame.Of(walker) is not { } frame || (own.GetValueOrDefault(ArcWalkUse.Walk) ?? own.GetValueOrDefault(ArcWalkUse.Rough)) is not { } walk)
        {
            return null;
        }

        Dictionary<ArcOwnWalk, ArcWalkNetwork> networks = [];
        ArcOwnWalk? rough = walk.Use == ArcWalkUse.Walk ? own.GetValueOrDefault(ArcWalkUse.Rough) : null;
        ArcOwnWalk stand = own.GetValueOrDefault(ArcWalkUse.Stand) ?? walk;
        List<ArcTrainedStep> steps = [Everywhere(walk, ArcTrainedGait.Walk), Everywhere(stand, ArcTrainedGait.Stand)];
        Dictionary<ArcWalkUse, ArcWalkUse> uses = new() { [ArcWalkUse.Walk] = walk.Use, [ArcWalkUse.Rough] = rough is null ? walk.Use : ArcWalkUse.Rough, [ArcWalkUse.Stand] = stand.Use };
        if (own.TryGetValue(ArcWalkUse.Run, out ArcOwnWalk? run))
        {
            steps.Add(Step(run, ArcTrainedGait.Sprint));
            uses[ArcWalkUse.Run] = ArcWalkUse.Run;
        }

        foreach (ArcOwnWalk maimed in own.Values.Where(static one => one.Use == ArcWalkUse.LostLeg))
        {
            steps.AddRange(from gait in new[] { ArcTrainedGait.Walk, ArcTrainedGait.Stand, ArcTrainedGait.Sprint }
                           let step = Step(maimed, gait)
                           select step with { Walk = step.Walk with { Maimed = true } });
            uses[ArcWalkUse.LostLeg] = ArcWalkUse.LostLeg;
        }

        return Of(frame, steps, rough is null ? null : ground, uses);

        // One that turns on the spot is also told what to face, so it reads more than one that crosses rough ground.
        ArcTrainedStep Everywhere(ArcOwnWalk learned, ArcTrainedGait gait) =>
            rough is null ? Step(learned, gait)
            : learned.Lesson.GoesWith(rough.Lesson) ? Step(learned, gait) with { Rough = Step(rough, gait).Network }
            : Step(learned, gait) with { OnRough = Step(rough, gait) };

        ArcTrainedStep Step(ArcOwnWalk learned, ArcTrainedGait gait)
        {
            ArcTrainedWalk way = learned.Lesson.Walk(learned.Arc, frame.Limbs.Length, gait);
            if (!networks.TryGetValue(learned, out ArcWalkNetwork? network))
            {
                networks[learned] = network = new ArcWalkNetwork(way, ArcWalkLesson.ReadWeights(way, learned.WeightsFile));
            }

            return new ArcTrainedStep(way, network) { Fastest = learned.Lesson.Fastest };
        }
    }

    private static ArcTrainedGaits? Of(ArcWalkerFrame frame, IEnumerable<ArcTrainedStep> steps, ArcRoughGround? ground, Dictionary<ArcWalkUse, ArcWalkUse>? own)
    {
        Dictionary<(ArcTrainedGait, bool), ArcTrainedStep> fitting = [];
        foreach (ArcTrainedStep step in steps.Where(step => Fits(step.Walk, frame)))
        {
            fitting.TryAdd((step.Walk.Gait, step.Walk.Maimed), step);
        }

        return fitting.ContainsKey((ArcTrainedGait.Walk, false)) && fitting.ContainsKey((ArcTrainedGait.Stand, false))
            ? new ArcTrainedGaits(frame, fitting) { RoughGround = ground, Own = own }
            : null;
    }

    /// <summary>The way of walking for a moment.</summary>
    /// <param name="gait">How it moves: one it learned.</param>
    /// <param name="maimed">Whether it lost a part of a leg.</param>
    /// <returns>The way; the one for whole legs when it never learned to walk without them.</returns>
    internal ArcTrainedStep Choose(ArcTrainedGait gait, bool maimed) => _steps.GetValueOrDefault((gait, maimed)) ?? _steps[(gait, false)];

    // Each joint has an action and so may each leg for its friction, and the body two ways to point, by three values each.
    private static bool Fits(ArcTrainedWalk walk, ArcWalkerFrame frame) =>
        walk.Actions == (frame.Limbs.Length * (ArcLimb.Speeds + (walk.Drives.Grip is null ? 0 : 1))) + (walk.Drives.Twist > 0 ? ArcTrainedWalker.TwistActions : 0)
        && walk.FeaturesFor(frame.Limbs.Length) == walk.Features;
}
