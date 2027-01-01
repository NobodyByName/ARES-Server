using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The missiles that throwables of raiders send.</content>
public sealed partial class RaidWorld
{
    // An explosion goes off this far off what the missile hit, so that the surface does not shield from it, in centimetres.
    private const double MissileClearance = 5;

    /// <summary>The missiles that throwables of raiders send. Used on the game loop only.</summary>
    public ThrownMissiles ThrownMissiles => field ??= new ThrownMissiles(Arcs, Collision, PlayerStartCapsule.Group, SensedPlayers, GameData.ThrownMissiles.Lifetime, Explode);

    /// <summary>What clients are sent about the missiles.</summary>
    public ThrownMissileBunches ThrownMissileBunches => field ??= new ThrownMissileBunches(State.Replication, State, GameData.Data.Items.Throwables);

    // Moves on what raiders threw, and the missiles that came out of it.
    private void AdvanceThrown(double now)
    {
        Grenades.Tick(WorldSeconds(now));
        ThrownMissiles.Advance(now);
    }

    // The ARCs that reach within a distance of a place, by index.
    private IEnumerable<int> ArcsNear(Vector3D place, double distance) =>
        Arcs.Bodies.Where(body => ArcRoutes.Distance(body.Centre, place) <= distance + body.Radius).Select(body => body.Index);

    // Has a throwable send its missiles.
    private void Launch(RaidGrenade grenade)
    {
        if (grenade.Definition.Missiles is { Flight: { } flight })
        {
            LaunchSeeker(grenade, flight);
        }
    }

    // A Seeker Grenade's missile goes for the nearest ARC of those that ever came near it. When all of them are destroyed by then it has no target.
    private void LaunchSeeker(RaidGrenade grenade, MissileFlight flight)
    {
        int[] found = [.. grenade.Found.Where(index => Arcs.Body(index) is not null)];
        ThrownMissileTarget? target = found.Length == 0
            ? null
            : new ThrownMissileTarget(found.MinBy(index => ArcRoutes.Distance(Arcs.Body(index)!.Value.Centre, grenade.Location)), null);
        _ = ThrownMissiles.Launch(grenade, new ThrownMissileLaunch(default, flight.MaxSpeed, target, GameData.ThrownMissiles.SeekerAimsAfter), Clock());
    }

    // What a missile does where it hit.
    private void Explode(ThrownMissile missile, ThrownHit? met)
    {
        RaidGrenade grenade = missile.Grenade;
        RoundShooter owner = grenade.Owner;
        Vector3D place = new(missile.Location.X + (missile.HitNormal.X * MissileClearance), missile.Location.Y + (missile.HitNormal.Y * MissileClearance),
            missile.Location.Z + (missile.HitNormal.Z * MissileClearance));

        // Heard first: an ARC that it hits looks for who threw it instead.
        Hear(missile.Missiles.Noise, place);
        CreditHit(owner, grenade.Item, met);
        if (missile.Missiles.Blast is { Damage: { } damage } blast)
        {
            Hurt(owner, grenade.Item, place, blast.Area, damage, blast.HurtsOwner, struck: met is { Arc: { } arc, PartId: { } part } ? (arc, part) : null);
        }

        if (missile.Missiles.Push is { } push)
        {
            Shove(owner.Id, place, push, throughWalls: !missile.Missiles.Blast.Area.Occluded);
        }
    }
}
