using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>One ARC that another called to its side, from the call until it is gone.</summary>
/// <param name="threat">How dangerous it is (<see cref="ArcThreat"/>).</param>
/// <param name="call">The name of the call that brought it.</param>
internal sealed class ArcCompanion(int threat, string call)
{
    /// <summary>How dangerous it is.</summary>
    public int Threat => threat;

    /// <summary>The name of the call that brought it.</summary>
    public string Call => call;

    /// <summary>Its index once it arrived; null while it is on its way.</summary>
    public int? Index { get; set; }

    /// <summary>Whether it does not come after all.</summary>
    public bool Lost { get; set; }
}

/// <summary>
/// The calls of an ARC that brings others to its side while it fights (<see cref="ArcBackupProfile"/>), one at a time: a call
/// goes out once the ARC has fought for a while, and only while those it called before that are left are not too dangerous
/// together. Of several calls it takes the one it has not used for the longest time.
/// </summary>
/// <param name="abilities">The capabilities it calls with, by the name of the call, in the order it prefers them.</param>
/// <param name="partId">The part it calls with.</param>
/// <param name="profile">When it calls whom.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcBackup(IReadOnlyList<(string Name, ArcAbility Ability)> abilities, int partId, ArcBackupProfile profile, ArcCapabilitySequence sequence, ArcFireLog log)
    : IArcAbility
{
    private readonly Call[] _calls =
    [
        .. from ability in abilities
           join call in profile.Calls on ability.Name equals call.Name
           select new Call(call, new ArcAbilityRun(ability.Ability, profile.WindUpSeconds, profile.WindDownSeconds, sequence, log)),
    ];

    private readonly List<ArcCompanion> _companions = [];
    private Call? _current;
    private double? _fightsSince;
    private double _pauseEnds = double.NegativeInfinity;

    /// <inheritdoc/>
    public ArcAbilityKind Kind => ArcAbilityKind.Call;

    /// <summary>Never: it keeps count of those it called, even while the ARC sleeps.</summary>
    public bool Idle => false;

    /// <summary>Never: the ARC walks on while it calls.</summary>
    public bool HoldsStill => false;

    /// <inheritdoc/>
    public bool HoldsOthers => false;

    /// <summary>Counts an ARC that the call that just went out brings.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>It, to be told when it arrives.</returns>
    public ArcCompanion Expect(ArcClass arc)
    {
        ArcCompanion companion = new(ArcThreat.Of(arc), _current?.Profile.Name ?? string.Empty);
        _companions.Add(companion);
        return companion;
    }

    /// <inheritdoc/>
    public void Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        _companions.RemoveAll(companion => companion.Lost || (companion.Index is { } index && world.Gone(index)));
        if (situation.Dead || situation.Health[partId] <= 0)
        {
            _current?.Run.Halt(now);
            return;
        }

        ArcPerception perception = world.Perception(arc);
        Vector3D? target = situation.InCombat ? perception.KnownLocation : null;
        Vector3D place = target ?? situation.Location;
        _fightsSince = target is null || perception.Target == 0 ? null : _fightsSince ?? now;
        CountThreats(now);
        if (_current is { Run.Idle: false } current)
        {
            // A call that brings them toward the target needs one until it is out.
            if (_fightsSince is null && current.Run.Prepares && profile.Arrival.TowardTarget > 0)
            {
                current.Run.Halt(now);
                return;
            }

            if (!current.Run.Update(now, over: true))
            {
                return;
            }

            current.Run.Works = true;
            Send(current, now, arc, (perception.Target, place), world);
            return;
        }

        _current = Next(now);
        _current?.Run.Start(now, perception.Target, place);
    }

    // Since when so few of those it called are left that each call may go out again.
    private void CountThreats(double now)
    {
        int all = _companions.Sum(companion => companion.Threat);
        foreach (Call call in _calls)
        {
            int own = _companions.Sum(companion => companion.Call == call.Profile.Name ? companion.Threat : 0);
            call.OwnFreeSince = own <= call.Profile.MostOwnThreat ? call.OwnFreeSince ?? now : null;
            call.FreeSince = all <= profile.MostThreat && call.OwnFreeSince is not null ? call.FreeSince ?? now : null;
        }
    }

    // The call that is due and was not used for the longest time; null when none is.
    private Call? Next(double now)
    {
        Call? next = null;
        foreach (Call call in _calls)
        {
            if (IsDue(call, now) && (next is null || call.SentAt < next.SentAt))
            {
                next = call;
            }
        }

        return next;
    }

    private bool IsDue(Call call, double now)
    {
        if (now < _pauseEnds || call is not { FreeSince: { } free, OwnFreeSince: { } ownFree } || !(now >= _fightsSince + call.Profile.FirstSeconds))
        {
            return false;
        }

        bool sentAny = !double.IsNegativeInfinity(_pauseEnds);
        bool sentThis = !double.IsNegativeInfinity(call.SentAt);
        return (!sentAny || now >= free + call.Profile.AgainSeconds) && (!sentThis || now >= ownFree + call.Profile.AgainSeconds + call.Profile.SameAgainSeconds);
    }

    private void Send(Call call, double now, WorldArc arc, (ulong Id, Vector3D Place) target, IArcSurroundings world)
    {
        (call.SentAt, call.OwnFreeSince, _pauseEnds) = (now, null, now + call.Profile.PauseSeconds);
        Array.ForEach(_calls, any => any.FreeSince = null);
        bool far = call.Profile.FarGroups.Count > 0 && ArcRoutes.Distance(world.Pose(arc).Location, target.Place) >= profile.FarDistance;
        ArcArrivalProfile arrival = profile.Arrival with { Groups = far ? call.Profile.FarGroups : call.Profile.Groups };
        world.CallIn(arc, arrival, profile.RoamRadius, target.Id, target.Place, now, toItsSide: true);
    }

    // One of its calls.
    private sealed class Call(ArcBackupCall profile, ArcAbilityRun run)
    {
        public ArcBackupCall Profile => profile;

        public ArcAbilityRun Run => run;

        // When it last went out.
        public double SentAt { get; set; } = double.NegativeInfinity;

        // Since when those left of all the ARC called, and of those this call brought, are few enough for it; null while they are not.
        public double? FreeSince { get; set; }

        // The same for those this call brought alone.
        public double? OwnFreeSince { get; set; }
    }
}
