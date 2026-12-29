using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Enemies.Abilities;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>
/// What the players' sprays heal: the raider who holds one, and with its secondary use every other raider its shape reaches, whatever
/// their squad. Walls do not stop it, and who is down gets nothing.
/// </summary>
/// <param name="raid">The raid.</param>
public sealed class HealingSprays(RaidWorld raid)
{
    // A spray heals many times a second; a raider's journey and quests hear of it once per this many seconds.
    private const double NoteSeconds = 1;

    // What each raider got from another's (or their own) spray and is not noted yet, and since when.
    private readonly Dictionary<(long Healed, long By, string Item), (double Since, double Amount)> _given = [];

    /// <summary>One application of a player's spray.</summary>
    /// <param name="player">The player who sprays.</param>
    /// <param name="application">The application.</param>
    /// <param name="pose">How they stand and where they aim; null while that is not known, when it reaches only themselves.</param>
    /// <param name="now">Raid clock.</param>
    public void Apply(RaidPlayer player, SprayApplication application, MeleePose? pose, double now)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (application.OnSelf)
        {
            Heal(player, player, application.Spray, now);
        }

        if (!application.Ahead || pose is not { } held)
        {
            return;
        }

        (Double3 Centre, double Radius)[] balls = Balls(application.Spray.Reach, held);
        foreach (ArcSensedPlayer target in raid.SensedPlayers().Where(target => target.Status == PlayerStateStatus.Alive && balls.Any(ball => Touches(ball, target))))
        {
            if (raid.PlayerOf(target.Target) is { } healed && healed != player)
            {
                Heal(healed, player, application.Spray, now);
            }
        }
    }

    /// <summary>Notes the healing of sprays that is not noted yet, once a second of it is over.</summary>
    /// <param name="now">Raid clock.</param>
    internal void NoteHeals(double now)
    {
        foreach (((long healed, long by, string item) key, (double since, double amount)) in _given.Where(given => now - given.Value.Since >= NoteSeconds).ToArray())
        {
            _given.Remove(key);
            if (raid.Player(key.healed) is { } player)
            {
                raid.NoteHeal(player, key.by, key.item, amount);
            }
        }
    }

    // The shape lies in front of the raider along their aim. The game's files have it upright and do not say how it is turned: its
    // narrow end is taken to be the one at the raider, where the spray comes from.
    private static (Double3 Centre, double Radius)[] Balls(SprayReach reach, MeleePose pose)
    {
        Rotator aim = new(double.RadiansToDegrees(pose.Pitch), double.RadiansToDegrees(pose.Yaw), 0);
        Double3 origin = Double3.From(pose.Middle) + new Double3(0, 0, reach.UpwardsOffset) + Double3.From(aim.Rotate(new Vector3D(reach.ForwardsOffset, 0, 0)));
        return [.. reach.Balls.Select(ball => (origin + (Double3.From(aim.Rotate(new Vector3D(-ball.Centre.Z, ball.Centre.Y, ball.Centre.X))) * reach.Scale), ball.Radius * reach.Scale))];
    }

    // Whether a ball reaches into a raider's upright capsule.
    private static bool Touches((Double3 Centre, double Radius) ball, ArcSensedPlayer target)
    {
        PlayerStartCapsule standing = PlayerStartCapsule.Group;
        double halfHeight = ArcBlast.HalfHeight(standing, target);
        double half = Math.Max(halfHeight - standing.Radius, 0);
        double middle = target.Location.Z + halfHeight;
        Double3 nearest = Double3.From(target.Location) with { Z = Math.Clamp(ball.Centre.Z, middle - half, middle + half) };
        return (ball.Centre - nearest).Length() < ball.Radius + standing.Radius;
    }

    private void Heal(RaidPlayer healed, RaidPlayer by, HealthSprayDefinition spray, double now)
    {
        double amount = healed.Vitals.Heal(spray.HealthPerApplication);
        if (amount <= 0)
        {
            return;
        }

        (long, long, string) key = (healed.Id, by.Id, spray.TechnicalName);
        (double since, double before) = _given.GetValueOrDefault(key, (now, 0));
        _given[key] = (since, before + amount);
    }
}
