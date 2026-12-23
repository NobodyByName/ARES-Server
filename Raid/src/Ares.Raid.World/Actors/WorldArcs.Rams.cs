using System.Globalization;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>An ARC's charge that hits a player.</summary>
/// <param name="Arc">The ARC.</param>
/// <param name="Target">The player's target component (see <see cref="ArcSensedPlayer"/>).</param>
/// <param name="Origin">Where the ARC is, in world centimetres.</param>
/// <param name="Impact">Where it hits them.</param>
/// <param name="Hit">What they take.</param>
public sealed record ArcRamLanding(WorldArc Arc, ulong Target, Vector3D Origin, Vector3D Impact, PlayerHit Hit)
{
    /// <summary>How the charge pushes them.</summary>
    public Push Push { get; init; } = Push.None;
}

/// <summary>The raid's ARCs that charge at their target (<see cref="ArcRamming"/>); whom one runs into is reported (<see cref="RamLanded"/>).</summary>
public sealed partial class WorldArcs
{
    /// <summary>Name of the log line of each charge of an ARC, once it is over.</summary>
    public const string RamEventName = "raid_arc_ram";

    private readonly List<(ulong Target, Vector3D Middle)> _rammed = [];

    /// <summary>Called for each player an ARC's charge hits.</summary>
    public Action<ArcRamLanding>? RamLanded { get; init; }

    // The ram of a new ARC; none for one that does not charge.
    private ArcRamming? RammingOf(ArcClass arc, ArcGround? ground, ArcCapabilitySequence sequence, ArcFireLog log) =>
        ground is ArcRolling rolling && arc.Ram is { } ability && _builds[arc] is { Ram: { } ram, Profile.Ram: { } profile }
            ? new ArcRamming(ram, ability, profile, rolling, sequence, log)
            : null;

    // Moves on the ram of every ARC that has one, and hits whom a charge runs into.
    private void Ram(double now)
    {
        IReadOnlyList<ArcSensedPlayer>? players = null;
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            WorldArc arc = _arcs[index];
            if (arc.Destroyed || motion is not { Ram: { } ramming, Health: { } health } || (motion.Dormant && ramming.Idle))
            {
                continue;
            }

            ArcPerception perception = Perception(arc);
            Vector3D? target = perception.Alertness == ArcAiState.Combat ? perception.TargetLocation ?? perception.LastKnownLocation : null;
            bool charged = ramming.Charging;
            ramming.Update(now, new ArcRamSituation(health.Life == ArcLife.Dead, motion.SelfDestruct is not { HoldsStill: true } && Works(ramming.Ram, health.Health), perception.Alertness,
                target is null ? 0 : perception.Target, perception.TargetVisible, target ?? default));
            int hit = ramming.Hits ? RunInto(arc, ramming, players ??= Players?.Invoke() ?? []) : 0;
            if (charged && !ramming.Charging)
            {
                DamageEvents.Add(new ArcDamageLogEntry(RamEventName, string.Create(CultureInfo.InvariantCulture, $"{Describe(arc)} charged, hitting {hit} players (clock {now:0.00})")));
            }
        }
    }

    // Hits every player a charge runs into, which ends it; how many those are.
    private int RunInto(WorldArc arc, ArcRamming ramming, IReadOnlyList<ArcSensedPlayer> players)
    {
        if (Blast is null)
        {
            return 0;
        }

        ArcPose pose = Pose(arc);
        double ahead = ramming.Ram.LookAheadSeconds;
        Vector3D to = new(pose.Location.X + (pose.Velocity.X * ahead), pose.Location.Y + (pose.Velocity.Y * ahead), pose.Location.Z + (pose.Velocity.Z * ahead));
        _rammed.Clear();
        Blast.Ram(pose.Location, to, ramming.Ram.Reach, players, _rammed);
        if (_rammed.Count == 0)
        {
            return 0;
        }

        double share = ramming.Share;
        ramming.End();
        foreach ((ulong target, Vector3D middle) in _rammed)
        {
            PlayerHit hit = new([.. ramming.Ram.Damage.Select(damage => new PlayerDamagePart(damage.Type, damage.Amount * share))], Zone: null);
            RamLanded?.Invoke(new ArcRamLanding(arc, target, pose.Location, middle, hit) { Push = new Push(ramming.Ram.Force, PushedAlong(pose, middle)) });
        }

        return _rammed.Count;
    }

    // Which way a charge pushes whom it runs into: halfway between the way it goes and straight away from it.
    private static Vector3D PushedAlong(ArcPose pose, Vector3D middle)
    {
        Double3 along = Double3.From(pose.Velocity).Normalized();
        Double3 away = (Double3.From(middle) - Double3.From(pose.Location)).Normalized();
        return (along + away).ToVector3D();
    }

    // Whether enough of the parts of a ram are unbroken for it to work.
    private static bool Works(ArcRam ram, IReadOnlyList<double> health) =>
        ArcCapabilityRules.Works(ram.PartIds, ram.RequiredIntactness, health);
}
