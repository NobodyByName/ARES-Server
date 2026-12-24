using Ares.Common.Game.Enemies;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies;

/// <summary>What happens at each spawner of the raid when it is looked at: it becomes active or inactive, or respawns its dead.</summary>
public sealed partial class ArcPopulation
{
    // Room between the members of a group that spawns together, as times what they keep around themselves in flight.
    private const double GroupSpread = 2;

    private void Look(ArcSpawnerState spawner, double now, IReadOnlyList<ArcSpawnObserver> observers)
    {
        if (spawner.Profile.RestockSeconds is { } restock && spawner.AllOutSince is { } since && double.IsFinite(since) && since + restock <= now)
        {
            // The new group comes like a first one, once a player is near enough and none too near.
            Deactivate(spawner);
            spawner.Draw();
        }

        double along = spawner.SpawnPoint(now, _settings.Activation.RouteSpeed);
        if (!spawner.Active)
        {
            if (now >= spawner.WaitsUntil && spawner.Members.Count > 0 && Approached(spawner, spawner.PointAt(along), now, observers))
            {
                Activate(spawner, along, now);
            }
        }
        else if (!Near(spawner.PointAt(along), spawner.Profile.DespawnDistance, observers))
        {
            Deactivate(spawner);
            Cancel(spawner, now);
        }
        else if (now >= spawner.WaitsUntil)
        {
            Respawn(spawner, now, observers);
        }
    }

    // Whether a player is near enough to a spawn point for its spawner to become active. One too near makes it wait.
    private bool Approached(ArcSpawnerState spawner, Vector3D point, double now, IReadOnlyList<ArcSpawnObserver> observers)
    {
        bool near = false;
        foreach (ArcSpawnObserver observer in observers)
        {
            if (ArcRoutes.Distance(point, observer.Location) < spawner.Profile.MinDistanceToPlayer)
            {
                spawner.Wait(now + _settings.Activation.TooCloseRetrySeconds);
                return false;
            }

            near |= FromAbove(point, observer.Location) <= spawner.Profile.SpawnDistance * Stretch(observer, point);
        }

        // One that wanders may start nearer to a player than its spawner is.
        if (!near || spawner.Route is not null || spawner.Members.All(member => Nearest(_arcs.StartOf(member.Kind.Class, point), observers) >= spawner.Profile.MinDistanceToPlayer))
        {
            return near;
        }

        spawner.Wait(now + _settings.Activation.TooCloseRetrySeconds);
        return false;
    }

    // How much farther ahead of a player a spawner becomes active: more the straighter a fast player heads for it.
    private double Stretch(ArcSpawnObserver observer, Vector3D point)
    {
        Vector3D velocity = observer.Velocity;
        double speed = FromAbove(velocity, default);
        double distance = FromAbove(point, observer.Location);
        if (speed < _settings.Activation.FastPlayerSpeed || !(speed * distance > 0))
        {
            return 1;
        }

        double ahead = ((velocity.X * (point.X - observer.Location.X)) + (velocity.Y * (point.Y - observer.Location.Y))) / (speed * distance);
        return 1 + (_settings.Activation.FastPlayerStretch * Math.Max(0, ahead));
    }

    // Makes a spawner active. The first time its group spawns around its spawn point, unless it arrives as a respawned one;
    // when it does not fit the budget the spawner stays inactive and tries again later.
    private void Activate(ArcSpawnerState spawner, double along, double now)
    {
        if (spawner.Fresh)
        {
            List<ArcGroupMember> coming = Coming(spawner);
            spawner.Refused = !Fits(coming);
            if (spawner.Refused)
            {
                spawner.Wait(now + _settings.Budget.RetrySeconds);
                return;
            }

            ArcRouteStart[] places = Places(spawner, coming, along);
            for (int index = 0; index < coming.Count; index++)
            {
                Queue(spawner, coming[index], places[index], now);
            }

            LeaveRestOut(spawner, now);
        }

        spawner.Active = true;
        ActiveSpawners++;
        spawner.Wait(now + ActivationRestSeconds);
    }

    private void Deactivate(ArcSpawnerState spawner)
    {
        if (!spawner.Active)
        {
            return;
        }

        spawner.Active = false;
        ActiveSpawners--;
    }

    // Brings back what is due at an active spawner: its whole group when all of it has been out long enough, else (or when
    // there is no place for that) the member that has been out longest.
    private void Respawn(ArcSpawnerState spawner, double now, IReadOnlyList<ArcSpawnObserver> observers)
    {
        bool noPlace = false;
        if (spawner.Profile.AirStrike is { } strike && spawner.AllOutSince is { } last && last + strike.Seconds <= now)
        {
            if (ArriveTogether(spawner, strike, now, observers))
            {
                return;
            }

            noPlace = true;
        }

        if (spawner.Profile.Sneak is { } sneak && spawner.FirstOut(now - sneak.Seconds) is { } member && (!Tight || Present(spawner) < Half(spawner.Members.Count)))
        {
            ArriveAlone(spawner, member, sneak, now, observers);
        }
        else if (noPlace)
        {
            spawner.Wait(now + FailedRespawnSeconds);
        }
    }

    // Queues a whole group that drops in near where it died, away from the players and one member after the other. Players
    // may see it come; false when one is too near.
    private bool ArriveTogether(ArcSpawnerState spawner, ArcAirStrikeRespawn strike, double now, IReadOnlyList<ArcSpawnObserver> observers)
    {
        List<ArcGroupMember> coming = Coming(spawner);
        if (!Fits(coming))
        {
            spawner.Wait(now + _settings.Budget.RetrySeconds);
            return true;
        }

        ArcRouteStart[] places = Landings(spawner, coming, Pushed(spawner, spawner.Nearest(spawner.MeanDeath), strike.Distance, observers));
        if (Array.Exists(places, place => Nearest(place.Location, observers) < spawner.Profile.MinDistanceToPlayer))
        {
            return false;
        }

        double due = now;
        for (int index = 0; index < coming.Count; index++)
        {
            Queue(spawner, coming[index], places[index], due, drops: true);
            due += strike.MemberMinSeconds + (spawner.Random.NextDouble() * (strike.MemberMaxSeconds - strike.MemberMinSeconds));
        }

        LeaveRestOut(spawner, now);
        return true;
    }

    // Queues one member at a random point of its route, when no player is near it or sees it.
    private void ArriveAlone(ArcSpawnerState spawner, ArcGroupMember member, ArcSneakRespawn sneak, double now, IReadOnlyList<ArcSpawnObserver> observers)
    {
        ArcRouteStart place = Place(spawner, member, spawner.AnyPoint());
        bool near = observers.Any(observer => ArcRoutes.Distance(place.Location, observer.Location) < sneak.MinDistanceToPlayer);

        if (near || Seen(place.Location, sneak.SightDistance, observers))
        {
            spawner.Wait(now + sneak.RetrySeconds);
        }
        else if (!Fits([member]))
        {
            spawner.Wait(now + _settings.Budget.RetrySeconds);
        }
        else
        {
            Queue(spawner, member, place, now);
        }
    }

    // Whether little of the spawn budget is left.
    private bool Tight => BudgetUsed >= _settings.Budget.TightShare * Budget;

    private bool Fits(List<ArcGroupMember> members) => BudgetUsed + members.Sum(static member => member.Kind.Cost) <= Budget;

    // The members of a group that come together: all, or half of them while the budget is tight, without those of the kinds
    // the raid has most of.
    private List<ArcGroupMember> Coming(ArcSpawnerState spawner)
    {
        IReadOnlyList<ArcGroupMember> members = spawner.Members;
        return !Tight ? [.. members]
            : [.. members.OrderBy(member => _living.Count(living => living.Class == member.Kind.Class)).Take(Half(members.Count))];
    }

    private static int Half(int members) => (members + 1) / 2;

    private static int Present(ArcSpawnerState spawner) => spawner.Members.Count(static member => member.State != ArcMemberState.Out);

    // Queues a member to spawn, or to start dropping in, once it is due.
    private void Queue(ArcSpawnerState spawner, ArcGroupMember member, ArcRouteStart place, double due, bool drops = false)
    {
        member.State = ArcMemberState.Queued;
        BudgetUsed += member.Kind.Cost;
        _queue.Add(new QueuedArc(spawner, member, place, due, drops, null));
    }

    // The members that did not come with their group respawn as if they had died now.
    private static void LeaveRestOut(ArcSpawnerState spawner, double now)
    {
        foreach (ArcGroupMember member in spawner.Members)
        {
            if (member.State == ArcMemberState.Out)
            {
                member.LeaveOut(now);
            }
        }
    }

    // Places for the members of a group around a point of their route: apart along it, by turns ahead of and behind the point.
    private ArcRouteStart[] Places(ArcSpawnerState spawner, List<ArcGroupMember> members, double along)
    {
        double gap = GroupSpread * 2 * members.Max(static member => member.Kind.Movement.Contact.Clearance);
        return [.. members.Select((member, index) => Place(spawner, member, along + (Turn(index) * gap)))];

        // 0, 1, -1, 2, -2 and so on.
        static int Turn(int index) => (index + 1) / 2 * (index % 2 == 0 ? -1 : 1);
    }

    // Places on the ground for the members of a group that drops in below a point of their route: side by side in rows.
    private ArcRouteStart[] Landings(ArcSpawnerState spawner, List<ArcGroupMember> members, double along)
    {
        along = spawner.OnRoute(along);
        Vector3D point = spawner.PointAt(along);
        ArcSpawnArrival arrival = _settings.Arrival;
        double gap = Math.Max(arrival.Spacing, 2 * members.Max(static member => member.Kind.Movement.Contact.Radius));
        int row = (int)Math.Ceiling(Math.Sqrt(members.Count));
        return [.. members.Select((member, index) =>
        {
            (int back, int aside) = Math.DivRem(index, row);
            Vector3D above = point with { X = point.X - (back * gap), Y = point.Y - (aside * gap) };
            return new ArcRouteStart(WorldArcs.LandingPlace(member.Kind.Movement, above, arrival.Height, _collision), along);
        })];
    }

    private ArcRouteStart Place(ArcSpawnerState spawner, ArcGroupMember member, double along)
    {
        if (spawner.Post is { } post)
        {
            return new ArcRouteStart(post.Location, 0) { Post = post };
        }

        along = spawner.OnRoute(along);
        return new ArcRouteStart(WorldArcs.StartPlace(member.Kind.Movement, spawner.PointAt(along), _collision), along);
    }

    // A point of a route moved along it by a distance, the way that takes it farther from the nearest player, or nearer to
    // them for a negative distance.
    private static double Pushed(ArcSpawnerState spawner, double along, double distance, IReadOnlyList<ArcSpawnObserver> observers)
    {
        (double back, double on) = (along - Math.Abs(distance), along + Math.Abs(distance));
        bool onIsFarther = Nearest(spawner.PointAt(on), observers) >= Nearest(spawner.PointAt(back), observers);
        return onIsFarther == distance >= 0 ? on : back;
    }

    // The distance of the player nearest a place.
    private static double Nearest(Vector3D place, IReadOnlyList<ArcSpawnObserver> observers) =>
        observers.Select(observer => ArcRoutes.Distance(place, observer.Location)).DefaultIfEmpty(double.PositiveInfinity).Min();

    // Whether a player is within a distance of a point, seen from above.
    private static bool Near(Vector3D point, double distance, IReadOnlyList<ArcSpawnObserver> observers) =>
        observers.Any(observer => FromAbove(point, observer.Location) <= distance);

    // Whether a player within a distance of a place sees it.
    private bool Seen(Vector3D place, double distance, IReadOnlyList<ArcSpawnObserver> observers) =>
        observers.Any(observer => ArcRoutes.Distance(place, observer.Location) <= distance && _sees(place, observer.Location));

    private static double FromAbove(Vector3D a, Vector3D b) => Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));
}
