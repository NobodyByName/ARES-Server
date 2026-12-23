using System.Globalization;
using Ares.Common.Game.Players;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>How a character stands while its attack hits.</summary>
/// <param name="Feet">Where its feet are, in world centimetres.</param>
/// <param name="Low">Whether it crouches or slides.</param>
/// <param name="Yaw">The heading of its aim, in radians.</param>
/// <param name="Pitch">The pitch of its aim, in radians, positive up.</param>
public readonly record struct MeleePose(Vector3D Feet, bool Low, double Yaw, double Pitch);

/// <summary>
/// The hits of the players' melee attacks. Clients report none, so the raid moves the sphere that hits along the attack
/// itself: each ARC and each other player it touches takes the attack's damage once per attack, unless the world stands
/// between them and the attacker.
/// </summary>
/// <param name="raid">The raid.</param>
public sealed class MeleeHits(RaidWorld raid)
{
    // What each player's latest attack has hit so far.
    private readonly Dictionary<long, (long StartedAt, HashSet<(int? Arc, ulong Player)> Struck)> _attacks = [];

    /// <summary>One tick of a player's attack hits what it touches.</summary>
    /// <param name="player">The attacker.</param>
    /// <param name="stroke">The tick of the attack.</param>
    /// <param name="pose">How they stand.</param>
    public void Land(RaidPlayer player, MeleeStroke stroke, MeleePose pose)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (!_attacks.TryGetValue(player.Id, out (long StartedAt, HashSet<(int? Arc, ulong Player)> Struck) attack) || attack.StartedAt != stroke.StartedAt)
        {
            _attacks[player.Id] = attack = (stroke.StartedAt, []);
        }

        // The attack follows the aim as far up and down as it allows.
        MeleeAttackDefinition definition = stroke.Attack;
        Rotator aim = new(Math.Clamp(double.RadiansToDegrees(pose.Pitch), definition.MinimumPitch, definition.MaximumPitch), double.RadiansToDegrees(pose.Yaw), 0);
        Double3 pivot = new(0, 0, MeleeAttackDefaults.PivotHeight);
        Double3 centre = Double3.From(pose.Feet) + pivot;
        Vector3D from = (centre + Double3.From(aim.Rotate((Double3.From(stroke.From) - pivot).ToVector3D()))).ToVector3D();
        Vector3D to = (centre + Double3.From(aim.Rotate((Double3.From(stroke.To) - pivot).ToVector3D()))).ToVector3D();

        PlayerStartCapsule standing = PlayerStartCapsule.Group;
        Double3 eye = Double3.From(pose.Feet) + new Double3(0, 0, pose.Low ? GroundContactParameters.CrouchedHalfHeight : standing.HalfHeight);
        WorldPlayer? world = raid.State.FindPlayer(player.Id);
        RoundShooter attacker = new(player.Id, checked((uint)(world?.Pawn ?? 0)), world?.AiTarget ?? 0, pose.Feet, player.Vanished);
        foreach (ArcBlastBody body in raid.Arcs.Bodies.ToArray())
        {
            if (Touch(body.Centre, body.Radius, body.Radius) is { } touch && attack.Struck.Add((body.Index, 0)))
            {
                raid.Arcs.Strike(body.Index, definition.Damage, player.Skills, touch.Impact, attacker, raid.Clock());
            }
        }

        foreach (ArcSensedPlayer target in raid.SensedPlayers())
        {
            double halfHeight = ArcBlast.HalfHeight(standing, target);
            if (target.Target != attacker.Target && target.Status is PlayerStateStatus.Alive or PlayerStateStatus.Dbno
                && Touch(target.Location with { Z = target.Location.Z + halfHeight }, standing.Radius, halfHeight) is { } touch
                && attack.Struck.Add((null, target.Target)))
            {
                Hurt(attacker, definition, target.Target, touch, (touch.Impact.Z - target.Location.Z) / (2 * halfHeight));
            }
        }

        return;

        // Where the sphere meets an upright capsule the attacker can see; null when it does not.
        (Vector3D Impact, Vector3D Normal)? Touch(Vector3D middle, double radius, double halfHeight)
        {
            if (ArcGunnery.CapsuleEntry(from, to, middle, radius + definition.DamageRadius, halfHeight + definition.DamageRadius) is not { } entry)
            {
                return null;
            }

            double axis = Math.Max(halfHeight - radius, 0);
            Double3 inside = Double3.From(middle) with { Z = Math.Clamp(entry.Point.Z, middle.Z - axis, middle.Z + axis) };
            Double3 impact = inside + (Double3.From(entry.Normal) * Math.Min(radius, (Double3.From(entry.Point) - inside).Length()));
            Double3 sight = impact - eye;
            double length = sight.Length();
            bool seen = !(length > 0) || raid.Collision?.Raycast(eye.ToVector3D(), sight.Normalized().ToVector3(), length, MeleeAttackDefaults.SightTraceChannel,
                CollisionComplexity.Simple) is null;
            return seen ? (impact.ToVector3D(), entry.Normal) : null;
        }
    }

    // Deals the attack's damage to another player through the player damage rules.
    private void Hurt(RoundShooter attacker, MeleeAttackDefinition attack, ulong target, (Vector3D Impact, Vector3D Normal) touch, double heightFraction)
    {
        RaidPlayer? victim = raid.Players.FirstOrDefault(candidate => raid.State.FindPlayer(candidate.Id)?.AiTarget == target);
        if (victim is null)
        {
            return;
        }

        PlayerHit hit = raid.GameData.PlayerHitZones.CapsuleHit(ArcDamageType.Melee, attack.Damage, Math.Clamp(heightFraction, 0, 1));
        PlayerHitSource shown = new(attacker.Pawn, null, null, attacker.Location, touch.Impact, touch.Normal, raid.GameData.Data.Names.MeleeDamageTag);
        raid.PlayerDamage.Apply(victim, hit, string.Create(CultureInfo.InvariantCulture, $"player {attacker.Id} ({attack.Tag})"), shown, attacker: attacker.Id);
    }
}
