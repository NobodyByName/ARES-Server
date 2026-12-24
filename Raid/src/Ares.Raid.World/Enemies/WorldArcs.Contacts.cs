using Ares.Common.Game.Enemies;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Enemies;

/// <summary>
/// The raid's ARCs among each other (<see cref="ArcContactProfile"/>): those that steer give way to the ARCs in their way
/// (<see cref="ArcAvoidance"/>), and those that touch push each other apart by their masses (<see cref="ArcContacts"/>),
/// whatever each is doing: flying its idle movement, reacting to hits, engaged, hanging where it was placed or lying as a
/// wreck. An idle ARC pushed hard leaves its idle movement for a hit reaction, as after a bullet. An ARC in combat or
/// already hit takes the damage of the collision by its class; an idle one takes none.
/// </summary>
public sealed partial class WorldArcs
{
    // Another collision with an ARC within this time (seconds) of the last one only damages it when it is this many times harder.
    private const double CollisionPause = 0.3;
    private const double HarderCollision = 1.5;

    // Where a new ARC looks for room beside the ARCs at its place: rings of these many points, this many wide, at its
    // height and then this many levels up.
    private const int RingPoints = 8;
    private const int Rings = 3;
    private const int Levels = 8;

    private readonly ArcContacts _contacts = new();
    private readonly List<ArcContactBody> _bodies = [];
    private double? _contactsAt;

    // Reads where every ARC is and tells those that steer whom they could meet, before any of them moves.
    private void LookOut()
    {
        ReadBodies();
        _contacts.LookOut(_bodies);
    }

    // Pushes apart the ARCs that met on their way to this time, and deals the damage of their collisions.
    private void Collide(double now)
    {
        if (now <= _contactsAt)
        {
            return;
        }

        _contactsAt = now;
        ReadBodies();
        _contacts.Resolve(_bodies, Knock);
        foreach (ArcContactBody body in _bodies.Where(static body => body.Touched))
        {
            Collided(_arcs[body.Index], _motions[body.Index], body, now);
        }
    }

    // The bodies of the ARCs that exist and have one (a movement profile), by index.
    private void ReadBodies()
    {
        _bodies.Clear();
        for (int index = 0; index < _arcs.Count; index++)
        {
            ArcMotion motion = _motions[index];
            if (_arcs[index].Destroyed || motion.Contact is not { } body || LiftOf(_arcs[index]) is not null)
            {
                continue;
            }

            IArcPushable? mover = motion.Ground is { } ground ? ground.Body : (IArcPushable?)motion.Hit ?? motion.Flight;
            bool idle = motion.Hit is null && motion.Flight is not null;
            body.Read(mover, Double3.From(motion.Ground is null ? _arcs[index].Location : Pose(_arcs[index]).Location), idle || motion.Engaged is not null || (motion.Ground is { Body: not null } && !IsWreck(_arcs[index])), idle);
            _bodies.Add(body);
        }
    }

    // Starts the hit reaction of an ARC that another one knocks off its idle movement or its place.
    private void Knock(ArcContactBody body)
    {
        ArcMotion motion = _motions[body.Index];
        if (HitFlight(_arcs[body.Index], motion) is { } hit)
        {
            body.Become(hit);
        }
    }

    // What follows an ARC's contacts of a tick: a wreck's piece follows it, and one that is not idle takes the damage of its
    // hardest collision, by the change of its own velocity.
    private void Collided(WorldArc arc, ArcMotion motion, ArcContactBody body, double now)
    {
        if (motion.Health is not { } health)
        {
            return;
        }

        ArcDamageProfile profile = _builds[arc.Class].Profile.Damage;
        if (health.Life == ArcLife.Dead)
        {
            PlaceWreck(arc, health);
            return;
        }

        bool idle = motion.Engaged is null && motion.Hit is not { Hits: > 0 } && health.Life == ArcLife.Alive;
        (double time, double speed) = motion.LastCollision;
        if (idle || body.Bump <= 0 || (now - time < CollisionPause && body.Bump < speed * HarderCollision))
        {
            return;
        }

        motion.LastCollision = (now, body.Bump);
        Double3 point = body.At - (body.BumpNormal * body.Profile.Radius);
        TakeCollision(arc, motion, health, profile,
            new ArcImpact(now, point.ToVector3D(), body.BumpNormal.ToVector3D(), body.Bump, Describe(_arcs[body.BumpedBy])));
    }

    // A place for a new ARC: the one asked for, or when another ARC is there the nearest free one around or above it that
    // the way to is clear. Without any it keeps its place, and the two push each other apart.
    private Vector3D Beside(IArcMovement? profile, Vector3D location, CollisionWorld? collision)
    {
        if (profile is null || Free(profile, location))
        {
            return location;
        }

        double spacing = 2 * profile.Contact.Clearance;
        for (int level = 0; level < (profile.GroundHeight is null ? Levels : 1); level++)
        {
            for (int ring = level == 0 ? 1 : 0; ring <= Rings; ring++)
            {
                for (int point = 0; point < (ring == 0 ? 1 : RingPoints); point++)
                {
                    double angle = 2 * Math.PI * point / RingPoints;
                    Vector3D place = new(location.X + (ring * spacing * Math.Cos(angle)), location.Y + (ring * spacing * Math.Sin(angle)), location.Z + (level * spacing));
                    if (Free(profile, place)
                        && collision?.SweepSphere(location, place, profile.PassRadius, GameCollisionChannels.Minion, CollisionComplexity.Simple) is null)
                    {
                        return place;
                    }
                }
            }
        }

        return location;
    }

    // Whether no ARC's body touches that of an ARC at a place.
    private bool Free(IArcMovement profile, Vector3D place)
    {
        for (int index = 0; index < _arcs.Count; index++)
        {
            if (!_arcs[index].Destroyed && _motions[index].Movement is { } other
                && ArcRoutes.Distance(Pose(_arcs[index]).Location, place) < profile.Contact.Radius + other.Contact.Radius)
            {
                return false;
            }
        }

        return true;
    }
}
