using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The raid's ARCs that throw shrapnel all around themselves (<see cref="ArcShrapnelBlast"/>). A fragment flies and lands as
/// any bullet of an ARC (<see cref="BulletLanded"/>); the shockwave of a wave reaches players as an explosion does
/// (<see cref="BlastLanded"/>), and other ARCs.
/// </summary>
public sealed partial class WorldArcs
{
    // Name of the log line of each shrapnel blast of an ARC, at its first wave.
    private const string ShrapnelEventName = "raid_arc_shrapnel";

    private readonly List<ArcSensedPlayer> _known = [];

    /// <summary>How ARCs throw shrapnel; without, none does.</summary>
    public ArcShrapnelData? Shrapnels { get; init; }

    // The shrapnel blast of a new ARC; none for one that throws none.
    private ArcShrapnelBlast? ShrapnelOf(ArcClass arc, ArcCapabilitySequence sequence, ArcFireLog log, int seed) =>
        arc.Shrapnel is { } ability && Shrapnels?.Of(arc) is var (shrapnel, profile) ? new ArcShrapnelBlast(shrapnel, ability, profile, sequence, log, seed) : null;

    // Moves on the shrapnel blast of every ARC that has one, and throws the waves that are due.
    private void Shrapnel(double now)
    {
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            WorldArc arc = _arcs[index];
            if (arc.Destroyed || motion is not { Shrapnel: { } blast, Health: { } health } || (motion.Dormant && blast.Idle))
            {
                continue;
            }

            ArcPose pose = Pose(arc);
            ArcPerception perception = Perception(arc);
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            if (blast.Update(now, new ArcShrapnelSituation(health.Life == ArcLife.Dead, ArcExplosionRules.Works(blast.Shockwave, health.Health), perception.Alertness,
                    target is null ? 0 : perception.Target, perception.LastKnownTime, target is { } place ? ArcRoutes.Distance(pose.Location, place) : double.PositiveInfinity,
                    target ?? pose.Location)))
            {
                Throw(arc, blast, pose, perception, now);
            }
        }
    }

    // One wave: its fragments fly off, and its shockwave reaches everyone around.
    private void Throw(WorldArc arc, ArcShrapnelBlast blast, ArcPose pose, ArcPerception perception, double now)
    {
        ArcWeapon weapon = blast.Shrapnel.Weapon;
        string fragment = weapon.Ability.ProjectileClass;
        float gravity = (float)weapon.Ability.GravityScale;
        Vector3D start = ArcGunnery.Muzzle(pose, weapon.Muzzles[0].Transform);
        KnowPlayers(arc, perception);
        for (int number = 0; number < blast.Shrapnel.FragmentsPerWave; number++)
        {
            ArcFragment thrown = blast.Next(pose, start, _known);
            float range = (float)thrown.Range;
            ArcBulletImpact? impact = _collision is not null ? ArcBulletTrace.Trace(_collision, start, thrown.Velocity, range, gravity) : null;
            Launch(new FlyingBullet(arc, weapon, start, now, new ArcBulletFlight(start, thrown.Velocity, range, gravity, impact, blast.Profile.Target)));
            FireLog(arc).Add(new ArcShotMessage(now, start, thrown.Velocity, range, gravity, fragment));
        }

        ArcBlastHits? hits = Reach(arc, blast.Shockwave, pose.Location);
        if (blast.WavesLeft == blast.Shrapnel.Weapon.Pattern.NumberOfActivations - 1)
        {
            DamageEvents.Add(new ArcDamageLogEntry(ShrapnelEventName,
                string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} throws shrapnel at {_known.Count} players it knows of (clock {now:0.00})")));
        }

        Hurt(arc, blast.Shockwave, pose.Location, hits, now, blast.Shrapnel.ShockwaveDamage.Type);
    }

    // The players an ARC can aim at: those it sees. A target it lost sight of may be anywhere by now.
    private void KnowPlayers(WorldArc arc, ArcPerception perception)
    {
        _known.Clear();
        foreach (ArcSensedPlayer player in Players?.Invoke() ?? [])
        {
            bool seen = player.Target == perception.Target ? perception.TargetVisible : _motions[arc.Index].Senses?.PerceptionOf(player.Target).TargetVisible == true;
            if (player.Perceivable && seen)
            {
                _known.Add(player);
            }
        }
    }
}
