using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;
using static Ares.Raid.Tests.World.MultiplayerTests;
using static Ares.Raid.Tests.World.ShownInteractNode;

namespace Ares.Raid.Tests.World;

/// <summary>Players at the doors and lockers of a made-up Harvester, through their connections.</summary>
public sealed class HarvesterSessionTests
{
    [Fact]
    public void A_player_goes_through_a_door_and_empties_a_locker()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        Door door = AtDoor(raid, player);
        raid.Press(player, door.Buttons[0]);
        raid.Run(player.Raid.DoorStates.Held(door.Index)!.Exterior.EndsAt(0) + 0.5);
        Assert.Equal((1, DoorOpenState.Opening), (player.Channels.DoorsHeldOpen, player.Raid.DoorStates.Get(door.Index).State.Open));

        HarvesterLockerStates lockers = player.Raid.Lockers!;
        BunkerInteraction breach = lockers.Design(0).Breach;
        raid.Run(PlayerChannels.BreachEndingSeconds);
        raid.StandAt(player, lockers.Design(0).SearchLocation);
        raid.Press(player, player.Raid.LockerCatalog!.Interaction(0, LockerUse.Breach));
        raid.Run(breach.AlignmentSeconds + breach.HoldSeconds + 0.3 + PlayerChannels.BreachEndingSeconds);
        Assert.Equal((true, false), (lockers.Get(0).Breached, lockers.Get(1).Breached));

        raid.Press(player, player.Raid.LockerCatalog.Interaction(0, LockerUse.Search));
        raid.Run(1);
        Assert.NotNull(player.Member.Inventory.OpenLoot);
        Assert.Contains(player.Member.Inventory.LootItems, item => item is not null);
        Assert.Equal(LootActivityState.LootOpened, lockers.Get(0).Loot);
    }

    /// <summary>The client repeats the press each frame the button is down; only a new one starts another hold.</summary>
    [Fact]
    public void A_button_still_down_after_a_move_does_not_hold_the_door_again()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        DoorStates doors = player.Raid.DoorStates;
        Door door = AtDoor(raid, player);
        raid.KeepPressing(player, door.Buttons[0], ticks: 5);
        Assert.True(doors.Holding(door.Index));
        raid.KeepPressing(player, door.Buttons[0], ticks: 1, walking: true);
        raid.KeepPressing(player, door.Buttons[0], ticks: 5);
        Assert.False(doors.Holding(door.Index));

        raid.LetGo(player);
        raid.Press(player, door.Buttons[0]);
        raid.Run(1);
        Assert.True(doors.Holding(door.Index));
    }

    /// <summary>The character pries a hatch above its head or below its knees open in another way than one in front of it.</summary>
    [Theory]
    [InlineData(0, null)]
    [InlineData(1, InteractionValidation.AboveHead)]
    [InlineData(2, InteractionValidation.BelowCharacterKneeHeight)]
    public void Others_see_a_locker_pried_open_at_the_height_of_its_hatch(int locker, InteractionValidation? height)
    {
        ScriptedPlayer watcher = Player();
        ScriptedPlayer breacher = new(watcher, 43);
        ulong hatch = breacher.Raid.LockerCatalog!.Interaction(locker, LockerUse.Breach);
        HarvesterLocker design = breacher.Raid.Lockers!.Design(locker);
        watcher.Possess();
        breacher.Possess();
        breacher.ReportVisible((SyntheticHarvester.Cell, true, false));
        (_, double at) = watcher.Settle(30, 101);
        (uint frame, at) = breacher.Settle(30, at, design.BreachLocation);
        (int channel, Dictionary<int, PendulumSlot> seen) = Watch(watcher, breacher, ref frame, ref at, design.BreachLocation);
        breacher.Input(frame, frame + 1, hatch, hatch, design.BreachLocation);
        breacher.Input(frame, frame + 2, focus: hatch, position: design.BreachLocation);
        frame += 2;
        HashSet<ulong> clips = [];
        for (int step = 0; step < 40; step++)
        {
            breacher.Service(at += 0.1);
            breacher.Input(frame, frame + 3, focus: hatch, position: design.BreachLocation);
            frame += 3;
            seen = WatchedFrame(watcher, channel, at, seen) ?? seen;
            clips.UnionWith(ShownNode(seen).Clips);
        }

        InteractNodeSource source = InteractNodeSource.Of(TestGameData.Data, design.Breach.AnimationContainer, null, 0, 0, 0, restages: false)!;
        InteractNodeAnimation loop = Assert.Single(clips.Select(clip => source.Container.Animations[(int)(clip - source.FirstClip)]),
            animation => animation.Type == InteractionAnimationType.Loop);
        InteractionValidation[] expected = height is { } asked ? [asked] : [];
        Assert.Equal(expected, loop.Validations);
    }

    // A player who has not possessed their character yet, and whom ARCs leave alone.
    private static ScriptedPlayer Player()
    {
        ScriptedPlayer player = new(loadout: InventoryTests.StandardLoadout(), gameData: SyntheticHarvester.Raid);
        player.Member.Vanished = true;
        return player;
    }

    // Puts a player at the outer button of the Harvester's door, with its level.
    private static Door AtDoor(ScriptedRaiders raid, ScriptedPlayer player)
    {
        Door door = player.Raid.Doors.Doors.First(candidate => player.Raid.DoorStates.Held(candidate.Index) is not null);
        Vector3D button = Assert.NotNull(player.Raid.Doors.PlaceOf(door.Buttons[0]));
        raid.StandAt(player, button);
        player.ReportVisible((SyntheticHarvester.Cell, true, false));
        raid.Run(1);
        return door;
    }
}
