using System.Numerics;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Maps;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>
/// The gate of the Emperor on Pendola Pass: a door in a level the map places as a whole, which each client has under a package
/// name of its own.
/// </summary>
public sealed class PlacedLevelDoorTests
{
    // How the engine names a client's copy of such a level.
    private const string OwnSuffix = "_LevelInstance_0123456789abcdef_1";

    // Bytes that surely fit in one packet with its headers.
    private const int SafePayloadBytes = 900;

    private static RaidGameData Game
    {
        get
        {
            RaidGameData game = RealMaps.Game(GameNames.Maps.PendolaPass);
            if (game.Map.PlacedLevels.Count == 0)
            {
                Assert.Skip("The game data was extracted before it had the levels a map places");
            }

            return game;
        }
    }

    [Fact]
    public void The_gate_takes_one_conduit_and_opens_for_good()
    {
        MapData map = Game.Map;
        PlacedLevel level = Assert.Single(map.PlacedLevels.Values);
        DoorPlacement gate = Assert.Single(map.Doors, door => door.Cell == level.Package && !door.UnlockItems.IsDefaultOrEmpty);

        Assert.True(gate is { StartAsLocked: true, StartAsPowered: true, StartAsSealed: false, StartAsOpened: false, OpensForGood: true, DataLayer: null });
        Assert.Equal(new DoorUnlockItem("/Game/Pioneer/Items/Salvage/CollectorKey_01/BP_Item_Salvage_CollectorKey_01.BP_Item_Salvage_CollectorKey_01_C", 1, true), Assert.Single(gate.UnlockItems));
        Assert.Equal(level.Package, Assert.Single(map.ExploitPreventionAreas, area => area.Actor == gate.ExploitPreventionArea).Cell);
        Assert.Equal([gate], map.Doors.Where(door => door.OpensForGood));
    }

    [Fact]
    public void A_client_gets_the_gate_by_its_own_name_of_the_level()
    {
        ScriptedPlayer session = Start();
        Door gate = Gate(session.Raid);
        // The longest name that is taken: its exports still fit in a packet.
        string own = gate.Cell + OwnSuffix.PadRight(64, '0');
        Show(session, own);

        ChannelBunch[] exports = [.. session.Sent.Where(bunch => bunch.PackageExports && Names(bunch, own))];
        Dictionary<ulong, ObjectExport> named = exports.SelectMany(Records)
            .DistinctBy(record => record.Guid).ToDictionary(record => record.Guid);
        Assert.All([gate.Unlock!.Value, .. gate.Buttons, gate.Breach, gate.Area!.Value], guid => Assert.StartsWith($"{own}/{session.Raid.GameData.Map.PlacedLevels[gate.Cell].WorldName}/PersistentLevel/", Path(named, guid)));
        Assert.All(exports, bunch => Assert.InRange(bunch.Payload.Length, 1, SafePayloadBytes));
        Assert.Equal(CurrentInteractionState.Idle, session.Raid.DoorStates.Buttons(gate.Index).Unlock);
        Assert.Contains(session.Sent, bunch => bunch.Opened && bunch.Channel == Channel(session.Raid, gate));
        Assert.Empty(session.Channels.TakeUnknownLevels());
    }

    [Fact]
    public void Without_a_conduit_the_gate_stays_shut()
    {
        ScriptedPlayer session = Start();
        Door gate = Gate(session.Raid);
        double at = Show(session, gate.Cell + OwnSuffix);

        session.Input(30, 33, gate.Unlock!.Value);
        session.Service(at + 1);

        Assert.Equal((0, 1), (session.Channels.DoorUnlocks, session.Channels.MissingDoorKeys));
        Assert.Equal((DoorLockState.Locked, DoorOpenState.Closed), States(session.Raid, gate));
    }

    [Fact]
    public void A_conduit_opens_the_gate_for_everyone_and_is_used_up()
    {
        DoorKey key = Assert.Single(Gate(Start().Raid).Keys);
        ItemDefinition conduit = TestGameData.Data.Items.All.First(item => key.AssetIndexes.Contains((ushort)item.UsableIndex));
        ScriptedPlayer session = Start(DoorUnlockTests.WithBackpackItem(InventoryTests.StandardLoadout(), conduit.AssetId));
        Door gate = Gate(session.Raid);
        double at = Show(session, gate.Cell + OwnSuffix);
        Assert.Equal(1, session.Member.Inventory.Carrying(key.AssetIndexes));

        session.Input(30, 33, gate.Unlock!.Value);
        session.Raid.Tick(at);
        Assert.Equal(1, session.Channels.DoorUnlocks);
        Assert.Equal(0, session.Member.Inventory.Carrying(key.AssetIndexes));
        Assert.Equal((DoorLockState.Unlocked, DoorOpenState.Opening), States(session.Raid, gate));

        // The gate takes its time, and nobody shuts it again.
        double seconds = session.Raid.GameData.Map.Doors[gate.Index].OpeningSeconds!.Value;
        Assert.InRange(seconds, 14, 15);
        session.Raid.Tick(at + seconds + 0.1);
        Assert.Equal((DoorLockState.Unlocked, DoorOpenState.Open), States(session.Raid, gate));
        Assert.Equal(CurrentInteractionState.Disabled, session.Raid.DoorStates.Buttons(gate.Index).OpenClose);
        Assert.False(session.Raid.DoorStates.Press(gate.Index, at + 60));
        session.Raid.Tick(at + 600);
        Assert.Equal(DoorOpenState.Open, session.Raid.DoorStates.Get(gate.Index).State.Open);

        // Who comes later has another copy of the level, and finds the gate open.
        ScriptedPlayer late = new(session, 43);
        late.Possess();
        string own = gate.Cell + "_LevelInstance_fedcba9876543210_1";
        Show(late, own, at + 601);
        DoorCatalog doors = late.Raid.Doors;
        ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Opened && bunch.Channel == Channel(late.Raid, gate));
        Assert.Equal(doors.OpenBunch(gate, open.Channel, open.Sequence!.Value, late.Raid.DoorStates.Buttons(gate.Index), late.Raid.DoorStates.Get(gate.Index).State).Payload, open.Payload);
        Assert.Contains(late.Sent, bunch => bunch.PackageExports && Names(bunch, own));
    }

    [Fact]
    public void A_client_keeps_the_name_it_first_showed_the_level_under()
    {
        ScriptedPlayer session = Start();
        string file = Gate(session.Raid).Cell;
        IPlayerChannelsContext context = session.Channels;
        session.ReportOwnCopy(file, file + OwnSuffix + new string('0', 64));
        session.ReportOwnCopy(file, file + "_LevelInstance_2", visible: false);
        Assert.False(context.LevelVisible(file));
        Assert.Empty(context.PlacedLevelNames);

        session.ReportOwnCopy(file, file + OwnSuffix);
        session.ReportOwnCopy(file, file + "_LevelInstance_2");
        session.ReportOwnCopy(file, file + "_LevelInstance_2", visible: false);
        Assert.True(context.LevelVisible(file));

        session.ReportOwnCopy(file, file + OwnSuffix, visible: false);
        session.ReportOwnCopy(file, file + "_LevelInstance_2");
        Assert.False(context.LevelVisible(file));
        session.ReportOwnCopy(file, file + OwnSuffix);
        Assert.True(context.LevelVisible(file));
        Assert.Equal(file + OwnSuffix, context.PlacedLevelNames[file]);
        Assert.Equal(2, session.Channels.TakeUnknownLevels().Count);
    }

    [Fact]
    public void The_gate_hears_only_a_raider_who_stands_at_it()
    {
        DoorKey key = Assert.Single(Gate(Start().Raid).Keys);
        ItemDefinition conduit = TestGameData.Data.Items.All.First(item => key.AssetIndexes.Contains((ushort)item.UsableIndex));
        ScriptedPlayer session = Start(DoorUnlockTests.WithBackpackItem(InventoryTests.StandardLoadout(), conduit.AssetId));
        Door gate = Gate(session.Raid);
        Vector3D button = session.Raid.Doors.PlaceOf(gate.Unlock!.Value)!.Value;
        double at = Show(session, gate.Cell + OwnSuffix);

        session.Input(30, 33, gate.Unlock!.Value, position: button with { X = button.X + 1500 });
        session.Service(at + 1);
        Assert.Equal(0, session.Channels.DoorUnlocks);

        session.Input(33, 36, position: button with { X = button.X + 100 });
        session.Service(at + 2);
        session.Input(36, 39, gate.Unlock!.Value, position: button with { X = button.X + 100 });
        session.Service(at + 3);
        Assert.Equal(1, session.Channels.DoorUnlocks);
    }

    [Fact]
    public void Only_a_door_that_opens_for_good_opens_when_it_is_unlocked()
    {
        DoorPlacement plain = new("cell", "plain") { StartAsLocked = true, StartAsPowered = true, OpeningSeconds = 4, UnlockItems = [new DoorUnlockItem("key", 1, true)] };
        DoorStates states = new([plain, plain with { Actor = "gate", OpensForGood = true }], []);
        Assert.True(states.Unlock(0));
        Assert.True(states.Unlock(1));
        states.Advance(10);

        Assert.Equal([DoorOpenState.Closed, DoorOpenState.Opening], [states.Get(0).State.Open, states.Get(1).State.Open]);
        Assert.Equal([CurrentInteractionState.Idle, CurrentInteractionState.Disabled], [states.Buttons(0).OpenClose, states.Buttons(1).OpenClose]);
        states.Advance(14.5);
        Assert.Equal(DoorOpenState.Open, states.Get(1).State.Open);
        Assert.False(states.Press(1, 15));
        Assert.True(states.Press(0, 15));
    }

    [Fact]
    public void The_way_through_the_gate_is_blocked_until_it_opens()
    {
        MapData map = Game.Map;
        MapCollision collision = RealMaps.Collision(GameNames.Maps.PendolaPass);
        int gate = Enumerable.Range(0, map.Doors.Length).Single(index => map.Doors[index].OpensForGood);
        DoorStates states = new(map.Doors, []);
        CollisionWorld world = new(RealMaps.Trees(GameNames.Maps.PendolaPass)) { Doors = new DoorCollision(collision, map.Doors, states) };
        DoorButtonPlaces places = map.Doors[gate].ButtonPlaces!;

        Assert.NotNull(Through(world, places));
        Assert.True(states.Unlock(gate));
        states.Advance(0);
        Assert.NotNull(Through(world, places));
        states.Advance(100);
        Assert.True(states.IsOpen(gate));
        Assert.Null(Through(world, places));
    }

    // What stops a raider who walks into the gate. The open hatch stays in front of the doorway, a little to one side: the way is
    // past its other side, then through the opening of the wall behind the doorway into the corridor, up to the snow that lies in it.
    private static CollisionHit? Through(CollisionWorld world, DoorButtonPlaces places)
    {
        const double Radius = 35;
        const double HalfHeight = 90;
        Vector3D button = places.Unlock!.Value;
        Vector3D root = places.Breach!.Value;
        Vector3 way = Vector3.Normalize(new Vector3((float)(root.X - button.X), (float)(root.Y - button.Y), 0));
        Vector3D[] path = [At(-600, 200), At(315, 200), At(315, 75), At(900, 75)];
        return path.Zip(path.Skip(1), (from, to) => world.SweepCapsule(from, to, Radius, HalfHeight, PlacementFlags.BlocksPawn)).FirstOrDefault(hit => hit is not null);

        // The button is at the height of the floor.
        Vector3D At(double ahead, double aside) =>
            new(button.X + (way.X * ahead) - (way.Y * aside), button.Y + (way.Y * ahead) + (way.X * aside), button.Z + HalfHeight + 25);
    }

    private static ScriptedPlayer Start(PlayerLoadout? loadout = null)
    {
        ScriptedPlayer session = new(loadout: loadout ?? InventoryTests.StandardLoadout(), gameData: Game);
        session.Possess();
        return session;
    }

    // Lets a client show its copy of the level and gives it time to get what is in it; returns when that was.
    private static double Show(ScriptedPlayer session, string own, double at = 100)
    {
        session.ReportOwnCopy(Gate(session.Raid).Cell, own);
        for (int step = 0; step < 60; step++)
        {
            session.Service(at += 0.5);
        }

        return at;
    }

    // The one door of the level that takes an item.
    private static Door Gate(RaidWorld raid) => raid.Doors.Doors.Single(door => raid.GameData.Map.PlacedLevels.ContainsKey(door.Cell) && door.Unlock is not null);

    private static int Channel(RaidWorld raid, Door door) => raid.Channels.Doors.Channel(door.Index);

    private static (DoorLockState Lock, DoorOpenState Open) States(RaidWorld raid, Door door) =>
        (raid.DoorStates.Get(door.Index).State.Lock, raid.DoorStates.Get(door.Index).State.Open);

    private static IEnumerable<ObjectExport> Records(ChannelBunch bunch) =>
        ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Values;

    private static bool Names(ChannelBunch bunch, string package) =>
        Records(bunch).Any(record => record is StaticObjectExport { OuterGuid: 0 } root && root.Path == package);

    // The names of an exported object and what it is in, from the package down.
    private static string Path(Dictionary<ulong, ObjectExport> named, ulong guid)
    {
        StaticObjectExport record = Assert.IsType<StaticObjectExport>(named[guid]);
        return record.OuterGuid == 0 ? record.Path : $"{Path(named, record.OuterGuid)}/{record.Path}";
    }
}
