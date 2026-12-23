using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The raid's ARCs that let out shockwaves around themselves (<see cref="ArcShockwave"/>) and those that jump
/// (<see cref="ArcJumping"/>). Both reach players and other ARCs as an explosion does (<see cref="BlastLanded"/>).
/// </summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each shockwave of an ARC.</summary>
    public const string ShockwaveEventName = "raid_arc_shockwave";

    /// <summary>Name of the log line of each jump of an ARC, once it landed.</summary>
    public const string JumpEventName = "raid_arc_jump";

    /// <summary>How ARCs let out shockwaves; without, none does.</summary>
    public ArcShockwaveData? Shockwaves { get; init; }

    /// <summary>How ARCs that walk jump; without, none does.</summary>
    public ArcJumpingData? Jumps { get; init; }

    // The shockwaves of a new ARC: those it has a capability and game data for.
    private ArcShockwave[] ShockwavesOf(ArcClass arc, ArcCapabilitySequence sequence, ArcFireLog log)
    {
        if (arc.Shockwaves.Count == 0 || Shockwaves?.Waves.GetValueOrDefault(arc.Class.Class) is not { } set)
        {
            return [];
        }

        IReadOnlyList<ArcShockwaveProfile> profiles = Shockwaves.Profiles.GetValueOrDefault(arc) ?? [];
        return
        [
            .. from ability in arc.Shockwaves
               join wave in set.Explosions on ability.CapabilityId equals wave.CapabilityId
               select new ArcShockwave(wave, ability, profiles.FirstOrDefault(profile => profile.CapabilityId == wave.CapabilityId), sequence, log),
        ];
    }

    // The jumps of a new ARC; none for one that does not walk or has none.
    private ArcJumping? JumpingOf(ArcClass arc, ArcGround? ground, CollisionWorld? collision, ArcCapabilitySequence sequence, ArcFireLog log, int seed) =>
        ground is ArcWalking walking && arc.Jumps.Count > 0 && Jumps?.Profiles.GetValueOrDefault(arc) is { } profile && Jumps.Jumps.GetValueOrDefault(arc.Class.Class) is { } set
            ? new ArcJumping(set.Jumps, arc.Jumps, profile, walking, collision, sequence, log, seed)
            : null;

    // Moves on the shockwaves and jumps of every ARC that has any.
    private void Attack(double now)
    {
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            WorldArc arc = _arcs[index];
            if (arc.Destroyed || motion.Health is not { } health || (motion.Shockwaves.Length == 0 && motion.Jump is null)
                || (motion is { Dormant: true, Jump: null or { Idle: true } } && motion.Shockwaves.All(static wave => wave.Idle)))
            {
                continue;
            }

            ArcPerception perception = Perception(arc);
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            Vector3D at = Pose(arc).Location;
            bool dead = health.Life == ArcLife.Dead;
            double shockwaveAt = double.NegativeInfinity;
            foreach (ArcShockwave wave in motion.Shockwaves)
            {
                // One that runs itself is not held by that: it only matters for one that could start.
                bool held = motion.Jump is { Busy: true } || AnyBusy(motion);
                if (wave.Update(now, new ArcShockwaveSituation(dead, ArcExplosionRules.Works(wave.Wave, health.Health), held, target is null ? 0 : perception.Target, perception.LastKnownTime,
                        target is { } place ? double.Hypot(place.X - at.X, place.Y - at.Y) : double.PositiveInfinity, target ?? at)))
                {
                    LetOut(arc, motion, wave, now);
                }

                shockwaveAt = Math.Max(shockwaveAt, wave.WentOffAt);
            }

            // Its own shockwave may just have destroyed it.
            if (motion.Jump is { } jump)
            {
                Jump(arc, motion, health, jump, perception, target, shockwaveAt, now);
            }
        }
    }

    private void Jump(WorldArc arc, ArcMotion motion, ArcHealth health, ArcJumping jump, ArcPerception perception, Vector3D? target, double shockwaveAt, double now)
    {
        ArcJumpOutcome outcome = jump.Update(now, new ArcJumpSituation(health.Life == ArcLife.Dead, health.Health, AnyBusy(motion),
            perception.Alertness, target is null ? 0 : perception.Target, perception.LastKnownTime, target ?? default, perception.LastSeenVelocity ?? default, shockwaveAt));
        if (outcome.GivesUp)
        {
            motion.Shockwaves.FirstOrDefault(static wave => wave.Destroys)?.Order();
        }

        if (outcome.Landed is not { } landed)
        {
            return;
        }

        Vector3D place = Pose(arc).Location;
        ArcExplosion blast = Impact(landed);
        ArcBlastHits? hits = Reach(arc, blast, place);
        DamageEvents.Add(new ArcDamageLogEntry(JumpEventName, string.Create(CultureInfo.InvariantCulture,
            $"{Describe(arc)} {(landed.Frees ? "jumped to get free" : "jumped at its target")}, reaching {hits?.Players.Count ?? 0} players (clock {now:0.00})")));
        Hurt(arc, blast, place, hits, now, blast.Damage[0].Type);
    }

    // A shockwave goes off: it reaches everyone around, and one that is the ARC's last breaks it.
    private void LetOut(WorldArc arc, ArcMotion motion, ArcShockwave wave, double now)
    {
        if (wave.Destroys)
        {
            Explode(arc, motion, wave.Wave, now);
            return;
        }

        Vector3D origin = Pose(arc).Location;
        ArcBlastHits? hits = Reach(arc, wave.Wave, origin);
        DamageEvents.Add(new ArcDamageLogEntry(ShockwaveEventName, string.Create(CultureInfo.InvariantCulture,
            $"{Describe(arc)} let out a shockwave, reaching {hits?.Players.Count ?? 0} players and {hits?.Arcs.Count ?? 0} ARCs (clock {now:0.00})")));
        Hurt(arc, wave.Wave, origin, hits, now, wave.Wave.Damage[0].Type);
    }

    // What a jump does where it lands, as an explosion.
    private static ArcExplosion Impact(ArcJump jump) => new(jump.CapabilityId, jump.Name, jump.PartIds, jump.RequiredIntactness, false, jump.StateMachineClass, 0, 0, jump.AbilityClass, 0,
        jump.HitEffects[0], jump.Damage, jump.Area, []);

    // Whether one of an ARC's shockwaves runs.
    private static bool AnyBusy(ArcMotion motion) => Array.Exists(motion.Shockwaves, static wave => wave.Busy);
}
