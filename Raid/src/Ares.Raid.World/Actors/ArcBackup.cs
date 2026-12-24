using Ares.Common.Game.Enemies;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The call of an ARC that brings others to its side while it fights (<see cref="ArcBackupProfile"/>): once it has fought for
/// a while, and again some time after enough of them were destroyed.
/// </summary>
/// <param name="ability">The capability it calls with.</param>
/// <param name="profile">When it calls whom.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcBackup(ArcAbility ability, ArcBackupProfile profile, ArcCapabilitySequence sequence, ArcFireLog log)
{
    private readonly ArcAbilityRun _run = new(ability, profile.WindUpSeconds, profile.WindDownSeconds, sequence, log);
    private double? _fightsSince;
    private double? _goneSince;
    private int _sent;

    /// <summary>When it calls whom.</summary>
    public ArcBackupProfile Profile => profile;

    /// <summary>The ARCs it called that arrived, by index.</summary>
    public List<int> Arrived { get; } = [];

    /// <summary>How many of those it called have yet to arrive.</summary>
    public int Coming { get; set; }

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="works">Whether the ARC lives and the part it calls with is unbroken.</param>
    /// <param name="target">Its target's component in combat, 0 for none.</param>
    /// <param name="place">Where it takes its target to be, in world centimetres.</param>
    /// <param name="left">How many of those it called are left, with those that have yet to arrive.</param>
    /// <returns>Whether its call goes out now.</returns>
    public bool Update(double now, bool works, ulong target, Vector3D place, int left)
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

        _goneSince = _sent > 0 && left <= _sent - profile.EnoughDestroyed ? _goneSince ?? now : null;
        double? due = _sent == 0 ? _fightsSince + profile.FirstSeconds : _goneSince + profile.AgainSeconds;
        if (target != 0 && now >= due)
        {
            _run.Start(now, target, place);
        }

        return false;
    }

    /// <summary>Takes note of a call that went out.</summary>
    /// <param name="left">How many ARCs it has now, with those that have yet to arrive.</param>
    public void Sent(int left) => (_sent, _goneSince) = (left, null);
}
