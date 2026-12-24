using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// The call of an ARC that brings others to its side while it fights (<see cref="ArcBackupProfile"/>): once it has fought for
/// a while, and again some time after enough of them were destroyed.
/// </summary>
/// <param name="ability">The capability it calls with.</param>
/// <param name="partId">The part it calls with.</param>
/// <param name="profile">When it calls whom.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcBackup(ArcAbility ability, int partId, ArcBackupProfile profile, ArcCapabilitySequence sequence, ArcFireLog log) : IArcAbility
{
    private readonly ArcAbilityRun _run = new(ability, profile.WindUpSeconds, profile.WindDownSeconds, sequence, log);
    private double? _fightsSince;
    private double? _goneSince;
    private int _sent;

    /// <summary>The ARCs it called that arrived, by index.</summary>
    public List<int> Arrived { get; } = [];

    /// <summary>How many of those it called have yet to arrive.</summary>
    public int Coming { get; set; }

    /// <inheritdoc/>
    public ArcAbilityKind Kind => ArcAbilityKind.Call;

    /// <summary>Never: it keeps count of those it called, even while the ARC sleeps.</summary>
    public bool Idle => false;

    /// <summary>Never: the ARC walks on while it calls.</summary>
    public bool HoldsStill => false;

    /// <inheritdoc/>
    public bool HoldsOthers => false;

    // How many of those it called are left, with those that have yet to arrive.
    private int Left => Arrived.Count + Coming;

    /// <inheritdoc/>
    public void Update(double now, WorldArc arc, ArcSituation situation, IArcSurroundings world)
    {
        for (int index = Arrived.Count - 1; index >= 0; index--)
        {
            if (world.Gone(Arrived[index]))
            {
                Arrived.RemoveAt(index);
            }
        }

        ArcPerception perception = world.Perception(arc);
        Vector3D? target = situation.InCombat ? perception.KnownLocation : null;
        Vector3D place = target ?? situation.Location;
        if (!GoesOut(now, !situation.Dead && situation.Health[partId] > 0, target is null ? 0 : perception.Target, place))
        {
            return;
        }

        world.CallIn(arc, profile.Arrival, profile.RoamRadius, perception.Target, place, now, toItsSide: true);
        (_sent, _goneSince) = (Left, null);
    }

    // Moves the call on, toward its target in combat (0 for none) and where that is; whether it goes out now.
    private bool GoesOut(double now, bool works, ulong target, Vector3D place)
    {
        if (!works)
        {
            _run.Halt(now);
            return false;
        }

        _fightsSince = target == 0 ? null : _fightsSince ?? now;
        if (!_run.Idle)
        {
            bool goesOut = _run.Update(now, over: true);
            _run.Works |= goesOut;
            return goesOut;
        }

        _goneSince = _sent > 0 && Left <= _sent - profile.EnoughDestroyed ? _goneSince ?? now : null;
        double? due = _sent == 0 ? _fightsSince + profile.FirstSeconds : _goneSince + profile.AgainSeconds;
        if (target != 0 && now >= due)
        {
            _run.Start(now, target, place);
        }

        return false;
    }
}
