using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// One shockwave of an ARC. It starts for a target near enough, or when the ARC orders it. The ARC stops while it winds up,
/// which is the warning; then the wave goes off and reaches everyone around at once, and it winds down.
/// </summary>
/// <param name="wave">What it does (game data).</param>
/// <param name="ability">Its capability.</param>
/// <param name="profile">When it starts for a target; null when only the ARC orders it.</param>
/// <param name="sequence">The ARC's sequence.</param>
/// <param name="log">The ARC's log.</param>
internal sealed class ArcShockwave(ArcExplosion wave, ArcAbility ability, ArcShockwaveProfile? profile, ArcCapabilitySequence sequence, ArcFireLog log)
{
    private readonly ArcAbilityRun _run = new(ability, wave.WindUpSeconds, wave.WindDownSeconds, sequence, log, wave.ReadySeconds);
    private bool _ordered;

    /// <summary>What it does.</summary>
    public ArcExplosion Wave => wave;

    /// <summary>Whether it blows the ARC itself up.</summary>
    public bool Destroys => wave.DestroyedPartIds.Count > 0;

    /// <summary>Whether it starts only while a player stands on top of the ARC.</summary>
    public bool ShakeOff => profile?.ShakeOff == true;

    /// <summary>Farthest level distance from the ARC at which a shake-off starts, in centimetres.</summary>
    public double MaxDistance => profile?.MaxDistance ?? 0;

    /// <summary>Whether it runs and is not winding down: the ARC keeps its place and does nothing else.</summary>
    public bool Busy => _run.Busy;

    /// <summary>Whether it neither runs nor winds down.</summary>
    public bool Idle => _run.Idle && !_ordered;

    /// <summary>Raid clock at which it last went off, in seconds.</summary>
    public double WentOffAt { get; private set; } = double.NegativeInfinity;

    /// <summary>Whether enough time has passed since it last went off for it to start again.</summary>
    public bool Cooled(double now) => profile is null || now - WentOffAt >= profile.AgainSeconds;

    /// <summary>Has it start as soon as it can, whether there is a target or not.</summary>
    public void Order() => _ordered = true;

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <returns>Whether it goes off now.</returns>
    public bool Update(double now, ArcSituation situation)
    {
        if (situation.Dead || !ArcExplosionRules.Works(wave, situation.Health))
        {
            _ordered = false;
            _run.Halt(now);
            return false;
        }

        if (_run.Idle)
        {
            bool near = profile is { ShakeOff: false } && situation.Target != 0 && situation.LevelDistance <= profile.MaxDistance && now - situation.SensedAt <= profile.SensedSeconds
                && now - WentOffAt >= profile.AgainSeconds;
            if (situation.Held || (!_ordered && !near))
            {
                return false;
            }

            _ordered = false;
            _run.Start(now, situation.Target, situation.TargetLocation ?? situation.Location);
            return false;
        }

        if (!_run.Update(now, over: true))
        {
            return false;
        }

        (_run.Works, WentOffAt) = (true, now);
        return true;
    }
}
