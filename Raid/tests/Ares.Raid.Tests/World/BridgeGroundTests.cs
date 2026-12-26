using System.Collections.Immutable;
using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.Game.Raids;
using Ares.Common.Maps;
using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Navigation;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>What bridges that move are to whoever stands on them, shoots at them or looks for a way over them.</summary>
public sealed class BridgeGroundTests
{
    private const string Cell = "/Game/Cell";
    private const PlacementFlags Pawn = PlacementFlags.BlocksPawn;

    // What the made-up bridge blocks: raiders and ARCs on the ground.
    private static readonly PlacementFlags s_solid = Pawn | CollisionChannelMask.Of(GameCollisionChannels.Minion);

    private static readonly Vector3D s_left = new(-900, 0, 0);
    private static readonly Vector3D s_right = new(900, 0, 0);

    [Fact]
    public void A_bridge_is_where_it_lies_flat_or_stands_upright_and_nowhere_on_its_way()
    {
        (MapCollision map, BridgeStates bridges) = Gorge();
        CollisionWorld world = new(map) { Doors = new DoorCollision(map, [], new DoorStates([], []), bridges) };
        Assert.Equal((false, true), Stands(world));

        Pull(bridges, 100);
        Assert.Equal((false, false), Stands(world));
        Assert.Equal([1], world.Doors.TakeGone());
        bridges.Advance(112);
        Assert.Equal((true, false), Stands(world));
        Assert.Empty(world.Doors.TakeGone());

        Pull(bridges, 120);
        Assert.Equal((false, false), Stands(world));
        Assert.Equal([0], world.Doors.TakeGone());
        bridges.Advance(132);
        Assert.Equal((false, true), Stands(world));
    }

    /// <summary>A map with bridges can run in a raid that does not know them: they stay as the map places them.</summary>
    [Fact]
    public void An_unknown_bridge_lies_flat()
    {
        (MapCollision map, _) = Gorge();
        CollisionWorld world = new(map) { Doors = new DoorCollision(map, [], new DoorStates([], [])) };
        Assert.Equal((true, false), Stands(world));
    }

    [Fact]
    public void No_way_goes_over_a_bridge_that_does_not_lie_flat()
    {
        (GroundNavigation navigation, BridgeStates bridges) = Ways(detour: false);
        Assert.Empty(navigation.Find(s_left, s_right));

        // As far as the bank, and onto the end of the bridge that is still over it.
        Assert.Equal([new Vector3D(-590, 0, 0)], navigation.Find(s_left, new Vector3D(-590, 0, 0)));
        Assert.Empty(navigation.Find(s_left, new Vector3D(-300, 0, 0)));

        Pull(bridges, 100);
        Assert.Empty(navigation.Find(s_left, s_right));
        bridges.Advance(112);
        Assert.Equal([s_right], navigation.Find(s_left, s_right));
        Assert.Equal([s_left], navigation.Find(s_right, s_left));
    }

    [Fact]
    public void A_way_goes_around_the_bridge_when_there_is_another()
    {
        (GroundNavigation navigation, BridgeStates bridges) = Ways(detour: true);
        IReadOnlyList<Vector3D> around = navigation.Find(s_left, s_right);
        Assert.Equal(s_right, around[^1]);
        Assert.Contains(around, corner => corner.Y >= 1000);

        Pull(bridges, 100);
        bridges.Advance(112);
        Assert.Equal([s_right], navigation.Find(s_left, s_right));
    }

    /// <summary>The ground of the bridge and of the bank behind it can be one piece: from the near bank only its near end is in reach.</summary>
    [Fact]
    public void A_way_goes_around_to_a_bank_that_shares_its_ground_with_the_bridge()
    {
        (GroundNavigation navigation, _) = Ways(detour: true, oneBank: true);
        IReadOnlyList<Vector3D> around = navigation.Find(s_left, s_right);
        Assert.NotEmpty(around);
        Assert.Equal(s_right, around[^1]);
        Assert.Contains(around, corner => corner.Y >= 1000);
    }

    [Fact]
    public void A_living_Tick_falls_when_its_bridge_goes()
    {
        ArcCrawlingProfile tick = (ArcCrawlingProfile)TestGameData.Raid.ArcBuilds[Arcs.Tick].Profile.Movement!;
        (MapCollision map, BridgeStates bridges) = Gorge();
        CollisionWorld world = new(map) { Doors = new DoorCollision(map, [], new DoorStates([], []), bridges) };
        Pull(bridges, 100);
        bridges.Advance(112);
        _ = world.Doors.TakeGone();
        ArcCrawlerBody body = new(tick, world);
        body.Place(new Double3(0, 0, 50), 0);
        Assert.Equal((ArcCrawlerStance.Walking, 0.0), (body.Stance, Math.Round(body.Foot.Z)));
        Assert.False(body.DropFrom([]));

        Pull(bridges, 120);
        Assert.True(body.DropFrom(world.Doors.TakeGone()));
        for (int step = 0; step < 30; step++)
        {
            body.Step(1.0 / 30);
        }

        Assert.Equal(ArcCrawlerStance.Flying, body.Stance);
        Assert.True(body.At.Z < -100, $"at {body.At.Z:F0}");
    }

    /// <summary>What walks under a bridge does not care where it is.</summary>
    [Fact]
    public void The_ground_under_a_bridge_stays_open()
    {
        (MapCollision map, BridgeStates bridges) = Gorge();
        GroundMesh mesh = new(SyntheticGround.Build([SyntheticGround.Rectangle(-1000, -1000, 1000, 1000, -400)]));
        Assert.Empty(GroundDecks.Of(map, bridges.Devices, new Dictionary<string, GroundMesh> { [SyntheticGround.Agent] = mesh }));
    }

    /// <summary>
    /// Raised, nothing carries a raider over the gap and no ARC looks for a way over it; lowered, both cross. The game made the
    /// ground of the Dam with its bridges upright, so no ARC crosses those.
    /// </summary>
    [Theory]
    [InlineData(GameNames.Maps.StellaMontis, true)]
    [InlineData(GameNames.Maps.Dam, false)]
    public void The_bridges_of_the_game_can_be_crossed_only_while_they_lie_flat(string name, bool arcsCross)
    {
        _ = RealGameData.Require();
        RaidGameData game = RealMaps.Game(name);
        Assert.SkipWhen(game.Map.Bridges.IsEmpty, "the game data is older than the bridges");
        MapCollision map = RealMaps.Collision(name);
        BridgeStates bridges = BridgeStates.Of(game.Map.Bridges, [], new BridgeRules(true, 3))!;
        CollisionWorld world = new(RealMaps.Trees(name)) { Doors = new DoorCollision(map, game.Map.Doors, new DoorStates(game.Map.Doors, []), bridges) };
        IReadOnlyDictionary<string, GroundDecks> decks = GroundDecks.Of(map, bridges.Devices, game.GroundMeshes);
        IGroundPaths ways = game.GroundPaths(decks, bridges.IsFlat)[GroundAgents.ExtraSmall];
        Assert.Equal(arcsCross, decks.ContainsKey(GroundAgents.ExtraSmall));
        List<double> detours = [];
        Assert.All(bridges.Devices.Groups.Index(), entry =>
        {
            Vector3D[] middles = [.. entry.Item.Bridges.Select(bridge => Middle(map, bridge))];
            (Vector3D from, Vector3D to) = Banks(map, entry.Item, ways);
            Assert.All(middles, middle => Assert.False(Carries(world, middle), "raised"));
            double detour = Length(from, ways.Find(from, to));

            int lever = bridges.Devices.Levers.Index().First(placed => placed.Item.Group == entry.Index).Index;
            Assert.True(bridges.Hold(lever, 42, 100));
            bridges.Advance(101);
            Assert.All(middles, middle => Assert.False(Carries(world, middle), "moving"));
            bridges.Advance(113);
            Assert.All(middles, middle => Assert.True(Carries(world, middle), "flat"));
            if (!arcsCross)
            {
                Assert.Equal(detour, Length(from, ways.Find(from, to)));
                return;
            }

            double across = Length(from, ways.Find(from, to));
            double gap = Vector3.Distance(new Vector3((float)from.X, (float)from.Y, (float)from.Z), new Vector3((float)to.X, (float)to.Y, (float)to.Z));
            Assert.InRange(across, gap - 1, 1.2 * gap);
            detours.Add(detour);
            Assert.True(detour > 1.5 * across, $"group {entry.Index}: {detour:F0} cm around, {across:F0} cm across");
        });

        // Two of the three bridges of Stella Montis have a way around.
        Assert.Equal(arcsCross ? 2 : 0, detours.Count(double.IsFinite));
    }

    // Length of a way from a place; endless when there is none.
    private static double Length(Vector3D from, IReadOnlyList<Vector3D> way) => way.Count == 0
        ? double.PositiveInfinity
        : way.Prepend(from).Zip(way, (start, end) => (Double3.From(end) - Double3.From(start)).Length()).Sum();

    private static int FlatPlacement(MapCollision map, MovableBridge bridge) => map.DoorParts
        .Where(part => part.Kind == DoorPartKind.FlatBridge && part.Door == bridge.Actor && map.Cells[map.Placements[part.Placement].CellIndex].PackageName == bridge.Cell)
        .Select(part => part.Placement).MaxBy(placement => (map.LocalBounds(placement).Maximum - map.LocalBounds(placement).Minimum).Length());

    private static Vector3D Middle(MapCollision map, MovableBridge bridge)
    {
        BodyPlacement placement = map.Placements[FlatPlacement(map, bridge)];
        return new Vector3D((placement.WorldMinimum.X + placement.WorldMaximum.X) / 2, (placement.WorldMinimum.Y + placement.WorldMaximum.Y) / 2, placement.WorldMaximum.Z);
    }

    // The ground at both ends of a group's bridges, a little further than they reach.
    private static (Vector3D From, Vector3D To) Banks(MapCollision map, BridgeGroup group, IGroundPaths ways)
    {
        Double3[] ends = [.. group.Bridges.SelectMany(bridge => Ends(map, FlatPlacement(map, bridge)))];
        (Double3 one, Double3 other) = (from first in ends from second in ends select (first, second)).MaxBy(pair => (pair.first - pair.second).LengthSquared());
        Double3 out1 = (one - other).Normalized() * 150;
        return (Assert.NotNull(ways.Nearest((one + out1).ToVector3D(), 300)), Assert.NotNull(ways.Nearest((other - out1).ToVector3D(), 300)));
    }

    private static IEnumerable<Double3> Ends(MapCollision map, int placement)
    {
        (Vector3 low, Vector3 high) = map.LocalBounds(placement);
        Vector3 middle = (low + high) / 2;
        bool along = high.X - low.X > high.Y - low.Y;
        BodyPlacement placed = map.Placements[placement];
        return ((Vector3[])[along ? middle with { X = low.X } : middle with { Y = low.Y }, along ? middle with { X = high.X } : middle with { Y = high.Y }])
            .Select(end => Double3.From(end).Rotate(placed.Rotation) + Double3.From(placed.Translation));
    }

    // Whether something small that falls onto the middle of a bridge comes to rest there.
    private static bool Carries(CollisionWorld world, Vector3D top) => world.SweepSphere(top with { Z = top.Z + 50 }, top with { Z = top.Z - 200 }, 5, Pawn) is not null;

    // A bridge from bank to bank, 12 m long and 2 m wide, that starts upright on its left end.
    private static (MapCollision Map, BridgeStates Bridges) Gorge()
    {
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell(Cell, []);
        int deck = builder.AddBody(SyntheticMaps.Body("deck", hulls: [SyntheticMaps.BoxHull(new Vector3(0, -100, -20), new Vector3(1200, 100, 0))]));
        builder.AddPlacement(deck, cell, SyntheticMaps.At(-600, 0, 0), s_solid);
        builder.MakeDoorPart("Bridge", DoorPartKind.FlatBridge);
        builder.AddPlacement(deck, cell, SyntheticMaps.At(-600, 0, 0, SyntheticMaps.Rotation(-90, 0, 1, 0)), s_solid);
        builder.MakeDoorPart("Bridge", DoorPartKind.RaisedBridge);
        ImmutableArray<BridgeGroup> groups =
        [
            new(null, true, 12, [new MovableBridge(Cell, "Bridge")],
                [new PowerSwitchPlacement(Cell, "Lever", default, new BunkerInteraction(StandardInteractionType.Hold, 0, 0.5, null), [])]),
        ];
        return (builder.Build(), BridgeStates.Of(groups, [], new BridgeRules(true, 3))!);
    }

    // The ground around that bridge, with or without a solid way beside it.
    private static (GroundNavigation Navigation, BridgeStates Bridges) Ways(bool detour, bool oneBank = false)
    {
        (MapCollision map, BridgeStates bridges) = Gorge();
        List<Vector3[]> ground =
        [
            SyntheticGround.Rectangle(-1000, -50, -600, 50),
            .. oneBank
                ? (Vector3[][])[[new Vector3(-600, -50, 0), new Vector3(-600, 50, 0), new Vector3(600, 50, 0), new Vector3(1000, 50, 0), new Vector3(1000, -50, 0)]]
                : [SyntheticGround.Rectangle(-600, -50, 600, 50), SyntheticGround.Rectangle(600, -50, 1000, 50)],
        ];
        if (detour)
        {
            ground.AddRange(
            [
                SyntheticGround.Rectangle(-1000, 50, -600, 1000), SyntheticGround.Rectangle(-1000, 1000, -600, 1100), SyntheticGround.Rectangle(-600, 1000, 600, 1100),
                SyntheticGround.Rectangle(600, 1000, 1000, 1100), SyntheticGround.Rectangle(600, 50, 1000, 1000),
            ]);
        }

        GroundMesh mesh = new(SyntheticGround.Build(ground));
        GroundDecks decks = Assert.Single(GroundDecks.Of(map, bridges.Devices, new Dictionary<string, GroundMesh> { [SyntheticGround.Agent] = mesh })).Value;
        return (new GroundNavigation(mesh) { Bridges = (decks, bridges.IsFlat) }, bridges);
    }

    private static void Pull(BridgeStates bridges, double at)
    {
        Assert.True(bridges.Hold(0, 42, at - 0.5));
        bridges.Advance(at);
    }

    // Whether the bridge is there flat, and upright.
    private static (bool Flat, bool Upright) Stands(CollisionWorld world) =>
        (Carries(world, new Vector3D(0, 0, 0)), world.SweepSphere(new Vector3D(-900, 0, 600), new Vector3D(-300, 0, 600), 5, Pawn) is not null);
}
