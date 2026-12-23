using Ares.Common.Game.Inventory;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The entrance of the Hidden Bunker in a raid without its condition: it has power from the start, and a key opens it.</summary>
public sealed class BunkerEntranceTests
{
    private const string Cell = "/Game/Map/Cell";

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => candidate.Doors.Any(door => door.Bunker is not null)) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void Unlocking_the_main_door_opens_the_whole_entrance_once()
    {
        DoorStates doors = Doors(powered: true);
        Assert.Equal(CurrentInteractionState.Idle, doors.Buttons(1).Unlock);
        Assert.False(doors.Unlock(2));

        Assert.True(doors.Unlock(1));
        Assert.False(doors.Unlock(1));
        doors.Advance(10);
        Assert.All([1, 2, 4], door => Assert.Equal((DoorPowerState.Powered, DoorLockState.Unlocked, DoorOpenState.Opening), State(doors, door)));
        doors.Advance(60);
        doors.Advance(120);
        Assert.All([1, 2, 4], door => Assert.Equal(DoorOpenState.Open, doors.Get(door).State.Open));

        // The door of the same name in another level, and the map's others, are left alone.
        Assert.Equal((DoorPowerState.Unpowered, DoorLockState.Locked, DoorOpenState.Closed), State(doors, 3));
        Assert.Equal(DoorOpenState.Closed, doors.Get(0).State.Open);
    }

    [Fact]
    public void Without_power_the_main_door_takes_no_key()
    {
        DoorStates doors = Doors(powered: false);
        Assert.Equal(CurrentInteractionState.Disabled, doors.Buttons(1).Unlock);
        Assert.False(doors.Unlock(1));
        doors.Advance(10);
        Assert.Equal((DoorPowerState.Unpowered, DoorLockState.Locked, DoorOpenState.Closed), State(doors, 1));
    }

    [Fact]
    public void Without_the_key_the_bunker_stays_shut()
    {
        (ScriptedPlayer session, Door main, uint frame, double at) = AtTheEntrance(withKey: false);
        session.Input(frame, frame + 3, main.Unlock!.Value);
        session.Service(at + 1);
        session.Service(at + 60);

        Assert.Equal((0, 1), (session.Channels.DoorUnlocks, session.Channels.MissingDoorKeys));
        Assert.All(Entrance(session, main), door => Assert.Equal((DoorLockState.Locked, DoorOpenState.Closed), (State(session, door).Lock, State(session, door).Open)));
    }

    [Fact]
    public void The_key_is_taken_once_and_the_bunker_is_open_for_everyone()
    {
        (ScriptedPlayer session, Door main, uint frame, double at) = AtTheEntrance(withKey: true);
        DoorKey key = Assert.Single(main.Keys);
        Assert.True(key.Consume);
        Assert.Equal(1, session.Member.Inventory.Carrying(key.AssetIndexes));

        int sent = session.Sent.Count;
        session.Input(frame, frame + 3, main.Unlock!.Value);
        session.Service(at + 1);
        Assert.Equal((1, 0, 0), (session.Channels.DoorUnlocks, session.Channels.MissingDoorKeys, session.Member.Inventory.Carrying(key.AssetIndexes)));
        session.Service(at + 60);
        session.Service(at + 61);

        int[] entrance = Entrance(session, main);
        Assert.Equal(3, entrance.Length);
        Assert.All(entrance, door =>
        {
            Assert.Equal((DoorPowerState.Powered, DoorLockState.Unlocked, DoorOpenState.Open), State(session, door));
            Assert.Contains(session.Sent.Skip(sent), bunch => bunch.Channel == session.Raid.Channels.Doors.Channel(door));
        });

        // Another player finds the same doors open, and no use for a second key.
        ScriptedPlayer other = new(session, 43);
        other.Possess();
        other.Settle(30, at + 62);
        Assert.All(Entrance(other, main), door => Assert.Equal(DoorOpenState.Open, State(other, door).Open));
        Assert.False(other.Raid.DoorStates.Unlockable(main.Index));
    }

    private static DoorStates Doors(bool powered) => new(
    [
        new DoorPlacement(Cell, "Other"),
        new DoorPlacement(Cell, "Main")
        {
            StartAsLocked = true,
            StartAsPowered = powered,
            UnlockItems = [new DoorUnlockItem("/Game/Key.Key_C", 1, true)],
            Bunker = new BunkerEntrance(60, ["Left", "Right"]),
        },
        new DoorPlacement(Cell, "Left") { StartAsLocked = true, StartAsPowered = false, UnlockItems = [new DoorUnlockItem("/Game/Key.Key_C", 1, true)] },
        new DoorPlacement("/Game/Map/Elsewhere", "Left") { StartAsLocked = true, StartAsPowered = false },
        new DoorPlacement(Cell, "Right") { StartAsLocked = true, StartAsPowered = false },
    ], []);

    private static (DoorPowerState Power, DoorLockState Lock, DoorOpenState Open) State(DoorStates doors, int index)
    {
        DoorState state = doors.Get(index).State;
        return (state.Power, state.Lock, state.Open);
    }

    private static (DoorPowerState Power, DoorLockState Lock, DoorOpenState Open) State(ScriptedPlayer session, int index) => State(session.Raid.DoorStates, index);

    // The doors of the entrance, the main one first.
    private static int[] Entrance(ScriptedPlayer session, Door main) =>
        [main.Index, .. BunkerDoors.All(session.Raid.GameData.Map.Doors).Single(entrance => entrance.Main == main.Index).Secondary];

    // A raider of a regular raid whose client has the entrance's level, with their latest input frame and the time of the latest service.
    private static (ScriptedPlayer Session, Door Main, uint Frame, double At) AtTheEntrance(bool withKey)
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map with the bunker's entrance");
        Door main = MainDoor(new ScriptedPlayer(gameData: s_raid.Value));
        DoorKey key = Assert.Single(main.Keys);
        ItemDefinition item = TestGameData.Data.Items.All.First(candidate => key.AssetIndexes.Contains((ushort)candidate.UsableIndex));
        PlayerLoadout loadout = InventoryTests.StandardLoadout();
        ScriptedPlayer session = new(loadout: withKey ? DoorUnlockTests.WithBackpackItem(loadout, item.AssetId) : loadout, gameData: s_raid.Value);
        session.Possess();
        session.ReportVisible((main.Cell, true, false));
        (uint frame, double at) = session.Settle(30, 100);
        for (int step = 0; step < 20; step++)
        {
            session.Input(frame, frame + 1, position: session.Member.Spawn.Location);
            session.Service(at += 0.5);
            frame++;
        }

        Assert.Contains(session.Sent, bunch => bunch.Opened && bunch.Channel == session.Raid.Channels.Doors.Channel(main.Index));
        return (session, main, frame, at);
    }

    // The main door of the entrance that stands in the raid.
    private static Door MainDoor(ScriptedPlayer session) =>
        session.Raid.Doors.Doors.Single(door => session.Raid.GameData.Map.Doors[door.Index].Bunker is not null && session.Raid.DoorStates.Unlockable(door.Index));
}
