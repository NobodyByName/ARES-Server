using System.Collections.Immutable;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Raids;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>What happens at a pod of a MultiProbe capsule.</summary>
public enum MultiProbePodPhase
{
    /// <summary>Its door is closed and nobody has used it.</summary>
    Closed,

    /// <summary>A player lines up with the closed pod.</summary>
    Aligning,

    /// <summary>A player holds to get into the closed pod.</summary>
    Holding,

    /// <summary>A player is in it and may not get out yet.</summary>
    Boarding,

    /// <summary>A player is in it and may get out.</summary>
    Inside,

    /// <summary>A player gets out of it.</summary>
    Exiting,

    /// <summary>A player got out and its door opens: nobody may get in yet.</summary>
    Opening,

    /// <summary>It is empty and its door stands open.</summary>
    Open,

    /// <summary>A player gets into the open pod.</summary>
    Reentering,
}

/// <summary>A pod of a MultiProbe capsule.</summary>
/// <param name="Phase">What happens at it.</param>
/// <param name="Since">
/// Server world time, in seconds, of the press while a player gets in or out; otherwise of the latest player being in or out.
/// </param>
/// <param name="Player">User id of the player in it or getting in or out, or null.</param>
/// <param name="Door">What its door plays.</param>
public readonly record struct MultiProbePod(MultiProbePodPhase Phase, double Since, long? Player, MultiProbeDoorAnimation Door)
{
    /// <summary>Whether a player is in it: also while they get out, until they are.</summary>
    public bool Occupied => Phase is MultiProbePodPhase.Boarding or MultiProbePodPhase.Inside or MultiProbePodPhase.Exiting;

    /// <summary>Whether a player gets in or out.</summary>
    public bool InUse => Phase is MultiProbePodPhase.Aligning or MultiProbePodPhase.Holding or MultiProbePodPhase.Exiting or MultiProbePodPhase.Reentering;
}

/// <summary>A capsule a console called. Every change makes a new one, so a client's copy is current while it is the same object.</summary>
/// <param name="Number">Its number among the raid's capsules, from 0.</param>
/// <param name="Point">Index of the console that called it.</param>
/// <param name="Spot">Where it lands.</param>
/// <param name="State">Its replicated state.</param>
/// <param name="Timestamp">
/// Server world time, in seconds, at which the arrival or departure animation of <paramref name="State"/> ends; of the
/// warning itself for the warning.
/// </param>
/// <param name="Usable">Whether it stands on the ground with its pods usable.</param>
/// <param name="Pods">Its pods.</param>
public sealed record MultiProbeCapsule(
    int Number,
    int Point,
    MultiProbeLandingSpot Spot,
    MultiProbeCapsuleState State,
    double Timestamp,
    bool Usable,
    ImmutableArray<MultiProbePod> Pods)
{
    /// <summary>Number of pods with a player in them.</summary>
    public int Engaged => Pods.Count(pod => pod.Occupied);

    /// <summary>
    /// What ARCs hear of it: it is loud while it comes down and for a while after its lift-off, and carries as far as an
    /// elevator. Guess 12 (docs/content-files/extraction-capsules.md).
    /// </summary>
    /// <param name="rules">The operator's rules: whether they hear it at all, and how long they hear it leave.</param>
    /// <param name="model">What the points share: the length of its departure.</param>
    /// <param name="at">Server world time, in seconds.</param>
    /// <returns>The noise, or null while it is quiet.</returns>
    public ArcWorldNoise? Noise(ExtractionCapsuleRules rules, MultiProbeModel model, double at)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(model);
        if (!rules.Noise || Usable)
        {
            return null;
        }

        if (State != MultiProbeCapsuleState.Departing)
        {
            return ArcWorldNoise.ElevatorCall;
        }

        double liftedOffAt = Timestamp - model.DepartureSeconds;
        return at < liftedOffAt + rules.DepartureNoiseSeconds ? ArcWorldNoise.ElevatorDeparture : null;
    }

    /// <summary>State of the interaction that gets a player into a closed pod.</summary>
    /// <param name="pod">Pod index.</param>
    /// <returns>Usable until a player got in; never again after that, since the door then stands open whenever the pod is empty.</returns>
    public CurrentInteractionState Enter(int pod) => Pods[pod].Phase switch
    {
        MultiProbePodPhase.Closed => Usable ? CurrentInteractionState.Idle : CurrentInteractionState.Disabled,
        MultiProbePodPhase.Aligning or MultiProbePodPhase.Holding => CurrentInteractionState.Ongoing,
        _ => CurrentInteractionState.SuccessDisabled,
    };

    /// <summary>State of the interaction that gets a player out of their pod.</summary>
    /// <param name="pod">Pod index.</param>
    /// <returns>Usable while a player who may get out is in it.</returns>
    public CurrentInteractionState Abort(int pod) => (Usable, Pods[pod].Phase) switch
    {
        (true, MultiProbePodPhase.Inside) => CurrentInteractionState.Idle,
        (true, MultiProbePodPhase.Exiting) => CurrentInteractionState.Ongoing,
        _ => CurrentInteractionState.Disabled,
    };

    /// <summary>State of the interaction that gets a player into an open pod.</summary>
    /// <param name="pod">Pod index.</param>
    /// <returns>Usable while the pod is empty with its door open.</returns>
    public CurrentInteractionState Reenter(int pod) => (Usable, Pods[pod].Phase) switch
    {
        (true, MultiProbePodPhase.Open) => CurrentInteractionState.Idle,
        (true, MultiProbePodPhase.Reentering) => CurrentInteractionState.Ongoing,
        _ => CurrentInteractionState.Disabled,
    };
}

/// <summary>State of a MultiProbe console in one raid.</summary>
/// <param name="State">Closed, arriving, ready, closing or disabled.</param>
/// <param name="ChangedAt">Server world time the state started, in seconds.</param>
/// <param name="PressedAt">Server world time of the press that calls the capsule, while it runs; otherwise null.</param>
/// <param name="Capsule">Number of the capsule it called, from the call until that one took its players; otherwise null.</param>
/// <param name="Direction">Compass direction of the latest capsule's landing spot.</param>
/// <param name="ReadyAt">Server world time the latest capsule's pods become usable.</param>
/// <param name="DepartsAt">Server world time it is due to leave; the use of a pod can still put it off.</param>
public readonly record struct MultiProbeConsoleState(
    ExtractionState State,
    double ChangedAt,
    double? PressedAt = null,
    int? Capsule = null,
    DialogueLocation Direction = DialogueLocation.None,
    double ReadyAt = 0,
    double DepartsAt = 0)
{
    /// <summary>Whether players can leave now.</summary>
    public bool CanExtract => State == ExtractionState.Ready;

    /// <summary>The time the capsule stays, as clients count it down, or null before the first one landed.</summary>
    public ExtractionTimer? Timer => DepartsAt > ReadyAt ? new ExtractionTimer(ReadyAt, DepartsAt - ReadyAt) : null;

    /// <summary>State of the interaction that calls the capsule: usable while the console is closed.</summary>
    public CurrentInteractionState Summon => (State, PressedAt) switch
    {
        (ExtractionState.Closed, null) => CurrentInteractionState.Idle,
        (ExtractionState.Closed, _) => CurrentInteractionState.Ongoing,
        (ExtractionState.Disabled, _) => CurrentInteractionState.Disabled,
        _ => CurrentInteractionState.SuccessDisabled,
    };
}

/// <summary>A player who left the raid with a MultiProbe capsule.</summary>
/// <param name="Point">Index of the console that called it.</param>
/// <param name="At">Server world time the player was extracted, in seconds.</param>
public readonly record struct MultiProbeDeparture(int Point, double At);
