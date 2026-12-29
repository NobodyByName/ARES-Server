using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Collision;

/// <summary>The bodies aboard the real Frigate that come and go on their own.</summary>
public sealed class FrigateBodiesTests
{
    [RealDataFact]
    public void Everything_with_a_state_has_its_bodies()
    {
        FrigateDevices devices = Devices();
        HashSet<(string, DoorPartKind)> parts = [.. Ship().DoorParts.Select(part => (part.Door, part.Kind))];
        (string Actor, DoorPartKind Kind)[] expected =
        [
            .. devices.Shields.SelectMany(shield => new[] { (shield.Actor, DoorPartKind.Breakable), (shield.Actor, DoorPartKind.ClosedLeaf) }),
            .. devices.Shields.Where(shield => shield.Breach is not null).Select(shield => (shield.Actor, DoorPartKind.OpenLeaf)),
            .. devices.Hatches.Select(hatch => (hatch.Actor, DoorPartKind.ClosedLeaf)),
            .. Enumerable.Range(0, FrigateDeviceMembers.RelayPairs).Select(pair => (FrigateDeviceMembers.RelayPart(devices.Relay!.Actor, pair), DoorPartKind.ClosedLeaf)),
            .. devices.Doors.Select(door => (door.Actor, DoorPartKind.ClosedLeaf)),
        ];
        (string, DoorPartKind)[] missing = [.. expected.Except(parts)];
        Assert.Empty(missing);

        // Nothing else is a part: nobody would say whether it is there.
        string[] unknown = [.. parts.Select(part => part.Item1).Except(expected.Select(part => part.Actor))];
        Assert.Empty(unknown);
    }

    /// <summary>The place a shield is hit at is that of its bodies, and nothing of it is left once it is destroyed.</summary>
    [RealDataFact]
    public void Each_cylinder_is_where_its_shield_says()
    {
        FrigateArrival frigate = RealGameData.Data.MapConditions["Frigate"].Frigate!;
        FrigateDeviceStates states = new(Devices(), [], place => place);
        CollisionWorld world = new(new CollisionTrees(ArrivalCollisionTests.Ground(), Ship()), arrivals: [new Arrival(frigate.Level, default, new Rotator(0, 0, 0), () => true) { Parts = [states] }]);
        IArrivalParts parts = states;
        states.Advance(0);
        for (int shield = 0; shield < states.Design.Shields.Count; shield++)
        {
            IReadOnlyList<int> cylinder = world.PartsOf(states, shield, DoorPartKind.Breakable);
            Assert.True(world.Touches(cylinder, states.Cylinders[shield], states.Cylinders[shield], 50));
            Assert.True(parts.Stands(shield, DoorPartKind.Breakable));
            Assert.True(states.Hurt(shield, states.Design.Shields[shield].Health, 0));
            Assert.False(parts.Stands(shield, DoorPartKind.Breakable));
        }
    }

    private static FrigateDevices Devices()
    {
        FrigateDevices? devices = RealGameData.Data.MapConditions["Frigate"].Frigate!.Devices;
        Assert.SkipWhen(devices is null, "The game data was extracted before it had the power cores of the Frigate");
        return devices;
    }

    private static MapCollision Ship() => MapCollisionLoader.LoadArrivals(RealGameData.Directory!, out string? problem) ?? throw new InvalidOperationException(problem);
}
