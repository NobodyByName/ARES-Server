using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>How ARCs let out shockwaves around themselves.</summary>
/// <param name="Profiles">When each ARC that does so starts them.</param>
/// <param name="Waves">The explosions of each ARC that has any, by its class path (game data).</param>
public sealed record ArcShockwaveData(IReadOnlyDictionary<ArcClass, IReadOnlyList<ArcShockwaveProfile>> Profiles, IReadOnlyDictionary<string, ArcExplosionSet> Waves);

/// <summary>What an ARC's shockwave knows of the ARC and its target at an update.</summary>
/// <param name="Dead">Whether the ARC is a wreck.</param>
/// <param name="Works">Whether the parts of the shockwave work.</param>
/// <param name="Held">Whether something else the ARC does is in its way.</param>
/// <param name="Target">Its target's component in combat, 0 for none.</param>
/// <param name="SensedAt">Raid clock at which it last sensed its target, in seconds.</param>
/// <param name="Distance">How far its target is as seen from above, in centimetres.</param>
/// <param name="TargetLocation">Where it takes its target to be, in world centimetres.</param>
internal readonly record struct ArcShockwaveSituation(bool Dead, bool Works, bool Held, ulong Target, double SensedAt, double Distance, Vector3D TargetLocation);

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

    /// <summary>Whether it runs and is not winding down: the ARC keeps its place and does nothing else.</summary>
    public bool Busy => _run.Busy;

    /// <summary>Whether it neither runs nor winds down.</summary>
    public bool Idle => _run.Idle && !_ordered;

    /// <summary>Raid clock at which it last went off, in seconds.</summary>
    public double WentOffAt { get; private set; } = double.NegativeInfinity;

    /// <summary>Has it start as soon as it can, whether there is a target or not.</summary>
    public void Order() => _ordered = true;

    /// <summary>Moves it on to a time.</summary>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="situation">The ARC and its target now.</param>
    /// <returns>Whether it goes off now.</returns>
    public bool Update(double now, ArcShockwaveSituation situation)
    {
        if (situation.Dead || !situation.Works)
        {
            _ordered = false;
            _run.Halt(now);
            return false;
        }

        if (_run.Idle)
        {
            bool near = profile is not null && situation.Target != 0 && situation.Distance <= profile.MaxDistance && now - situation.SensedAt <= profile.SensedSeconds;
            if (situation.Held || (!_ordered && !near))
            {
                return false;
            }

            _ordered = false;
            _run.Start(now, situation.Target, situation.TargetLocation);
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
