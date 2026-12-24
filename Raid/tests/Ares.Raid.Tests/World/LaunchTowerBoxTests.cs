using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players at the boxes on the launch towers, on the map that has them and through their connections.</summary>
public sealed class LaunchTowerBoxTests
{
    private const string Condition = "TowerDefence";

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => candidate.LaunchTowerBoxes is not null) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_raid_without_the_condition_has_none()
    {
        ScriptedPlayer player = Player(condition: false);
        Assert.Null(player.Raid.TowerBoxes);
        Assert.Equal((0, ""), (player.Raid.Channels.TowerBoxes.Count, player.Channels.TowerBoxes));
    }

    [Fact]
    public void Turning_a_box_on_brings_ARCs_and_then_it_can_be_searched()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        LaunchTowerBoxes design = world.TowerBoxes!.Design;
        At(raid, player, 0, TowerBoxUse.Unlock);

        // It is shut until someone turned it on.
        raid.Press(player, LaunchTowerBoxCatalog.Interaction(0, TowerBoxUse.Search));
        raid.Run(1);
        Assert.Null(player.Member.Inventory.OpenLoot);
        Assert.Equal(0, world.Arcs.WavesPending);

        double pressed = raid.World;
        raid.Press(player, LaunchTowerBoxCatalog.Interaction(0, TowerBoxUse.Unlock));
        raid.RunTo(pressed + design.Unlock.EndsAt(0) + 0.5);
        Assert.Equal("ready=2 started=1 opened=0 cancelled=0 states=PostUnlockingWait,Idle", player.Channels.TowerBoxes);

        // The first wave is on its way, the others wait for their turn.
        Assert.Equal(design.Waves.Count - 1, world.Arcs.WavesPending);
        raid.Run(design.Waves.DelaySeconds * (design.Waves.Count - 1));
        Assert.Equal(0, world.Arcs.WavesPending);

        raid.RunTo(pressed + design.Unlock.EndsAt(0) + design.WaitSeconds + 0.5);
        Assert.Equal(LootActivityState.Unlocked, world.TowerBoxes.Get(0).Loot);
        At(raid, player, 0, TowerBoxUse.Search);
        raid.Press(player, LaunchTowerBoxCatalog.Interaction(0, TowerBoxUse.Search));
        raid.Run(1.5);
        RaidInventory inventory = player.Member.Inventory;
        Assert.NotNull(inventory.OpenLoot);
        Assert.Contains(inventory.LootItems, item => item is not null);
        Assert.Equal("ready=2 started=1 opened=1 cancelled=0 states=LootOpened,Idle", player.Channels.TowerBoxes);
    }

    [Fact]
    public void ARCs_hear_a_box_that_was_turned_on()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LaunchTowerBoxes design = player.Raid.TowerBoxes!.Design;
        Vector3D box = design.Spots[0].Location;
        Assert.NotNull(player.Raid.Arcs.Spawn(Arcs.Wasp, box with { Z = box.Z + 1500 }, default));
        raid.Press(player, At(raid, player, 0, TowerBoxUse.Unlock));
        raid.Run(1);
        Assert.False(Heard());
        raid.Run(design.Unlock.EndsAt(0));
        Assert.True(Heard());
        return;

        bool Heard() => player.Raid.Arcs.AlertnessEvents.Any(entry => entry.Change.Cause.Sense == ArcSense.WorldNoise);
    }

    [Theory]
    [InlineData("moves")]
    [InlineData("downed")]
    [InlineData("stunned")]
    [InlineData("pushed")]
    [InlineData("disconnected")]
    public void Whoever_is_torn_away_from_a_box_leaves_it_to_the_others(string what)
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LaunchTowerBoxStates boxes = player.Raid.TowerBoxes!;
        ScriptedPlayer other = raid.Join(43);
        other.Member.Vanished = true;
        ulong unlock = At(raid, player, 1, TowerBoxUse.Unlock);
        At(raid, other, 1, TowerBoxUse.Unlock);
        raid.Press(player, unlock);
        raid.Run(1);
        Assert.True(boxes.Unlocks(1, player.Member.Id));

        switch (what)
        {
            case "moves":
                raid.Move(player);
                break;
            case "disconnected":
                raid.Disconnect(player);
                break;
            default:
                player.Suffer(what);
                break;
        }

        raid.Run(0.5);
        Assert.Equal((LootActivityState.Idle, null), (boxes.Get(1).Loot, boxes.Get(1).Hold));
        raid.Press(other, unlock);
        raid.Run(boxes.Design.Unlock.EndsAt(0) + 0.5);
        Assert.Equal("ready=2 started=1 opened=0 cancelled=0 states=Idle,PostUnlockingWait", other.Channels.TowerBoxes);
    }

    [Fact]
    public void Who_comes_later_gets_the_boxes_as_they_are()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer first = raid.First;
        raid.Press(first, At(raid, first, 0, TowerBoxUse.Unlock));
        raid.Run(first.Raid.TowerBoxes!.Design.Unlock.EndsAt(0) + 0.5);
        ScriptedPlayer late = raid.Join(43);
        late.Member.Vanished = true;
        raid.Run(1);
        RaidWorld world = first.Raid;
        for (int box = 0; box < world.TowerBoxes!.Count; box++)
        {
            int channel = world.Channels.TowerBoxes.Channel(box);
            TowerBoxShown shown = new(world.TowerBoxes.Get(box));
            Assert.Single(first.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            ChannelBunch open = Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Opened);
            Assert.Equal(world.TowerBoxCatalog!.OpenBunch(box, channel, open.Sequence!.Value, shown).Payload, open.Payload);
            byte[] state = [.. world.TowerBoxCatalog.ComponentBunch(box, channel, shown).Payload];
            Assert.Single(late.Sent, bunch => bunch.Channel == channel && bunch.Payload.ToArray().AsSpan().SequenceEqual(state));
        }
    }

    // A player who has not possessed their character yet, and whom ARCs leave alone.
    private static ScriptedPlayer Player(bool condition = true)
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data was extracted before it held the boxes on the launch towers, or without their map");
        return new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), gameData: s_raid.Value, condition: condition ? RealGameData.Data.MapConditions[Condition] : null)
        {
            Member = { Vanished = true },
        };
    }

    // Puts a player at a box; the interaction there.
    private static ulong At(ScriptedRaiders raid, ScriptedPlayer player, int box, TowerBoxUse use)
    {
        LaunchTowerBoxes design = player.Raid.TowerBoxes!.Design;
        raid.StandAt(player, design.Spots[box].Place(use == TowerBoxUse.Unlock ? design.UnlockLocation : design.Container.Location));
        return LaunchTowerBoxCatalog.Interaction(box, use);
    }
}
