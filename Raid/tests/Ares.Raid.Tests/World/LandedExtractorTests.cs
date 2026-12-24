using Ares.Common.Testing;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Players at an extractor of Close Scrutiny, on a map that has them and through their connections.</summary>
public sealed class LandedExtractorTests
{
    private const string Condition = "Extractor";
    private const string ExtractorPart = "DA_Item_Salvage_Extractor_Part";

    private static readonly Lazy<RaidGameData?> s_raid = new(() => RealGameData.Data.Maps.FirstOrDefault(candidate => !candidate.LandedExtractors.IsDefaultOrEmpty) is { } map
        ? new RaidGameData(RealGameData.Data, map, ShippedContent.Value)
        : null, LazyThreadSafetyMode.ExecutionAndPublication);

    [Fact]
    public void A_raid_without_the_condition_has_none()
    {
        ScriptedPlayer player = Player(condition: false);
        Assert.Null(player.Raid.Extractors);
        Assert.Equal((0, ""), (player.Raid.Channels.Extractors.Count, player.Channels.Extractors));
    }

    [Fact]
    public void A_breach_opens_the_hatch_for_everyone_and_brings_ARCs()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        LandedExtractorStates extractors = world.Extractors!;
        ExtractorTarget hatch = AtOpenHatch(raid, player);
        Assert.StartsWith("landed=1 ready=1 breached=0 cancelled=0", player.Channels.Extractors, StringComparison.Ordinal);
        ulong interaction = LandedExtractorCatalog.Interaction(hatch);
        int arcs = world.Arcs.All.Count;

        raid.Press(player, interaction);
        raid.Run(0.5);
        Assert.Equal(LandedExtractorState.Breaching, extractors.Get(0).State);
        raid.Run(BreachSeconds(extractors, hatch) + 0.5);
        Assert.NotNull(extractors.Get(0).Hatches[hatch.Hatch].OpenedAt);
        Assert.True(extractors.Get(0).Disabled[hatch.Hatch]);
        RaidInventory inventory = player.Member.Inventory;
        Assert.NotNull(inventory.OpenLoot);
        Assert.Contains(inventory.LootItems, item => item is not null);

        // They come a few seconds after the breach started.
        raid.Run(world.GameData.LandedExtractors.Waves.MaxDelaySeconds + 1);
        WorldArc[] came = [.. world.Arcs.All.Skip(arcs)];
        Assert.NotEmpty(came);
        Assert.All(came, arc => Assert.InRange(Across(arc.Location, extractors.Get(0).Location), 0, 5000));

        // Nobody else can use the hatch while it is open, and anyone can search it after that, without a hold.
        ScriptedPlayer other = raid.Join(43);
        other.Member.Vanished = true;
        raid.StandAt(other, extractors.Get(0).Place(extractors.Design.Hatches[hatch.Hatch].Location));
        raid.Press(other, interaction);
        raid.Run(1);
        Assert.Null(other.Member.Inventory.OpenLoot);
        raid.CloseMenu(player);
        raid.Run(0.5);
        Assert.Null(inventory.OpenLoot);
        Assert.Equal(CurrentInteractionState.SuccessIdle, extractors.Get(0).Hatches[hatch.Hatch].State);
        raid.Press(other, interaction);
        raid.Run(2);
        Assert.NotNull(other.Member.Inventory.OpenLoot);
        Assert.StartsWith("landed=1 ready=1 breached=1 cancelled=0", player.Channels.Extractors, StringComparison.Ordinal);
        Assert.StartsWith("landed=1 ready=1 breached=0 cancelled=0", other.Channels.Extractors, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Who_disconnects_or_dies_at_an_open_hatch_leaves_only_what_they_did_not_take(bool disconnects)
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LandedExtractorStates extractors = player.Raid.Extractors!;
        ExtractorTarget hatch = AtOpenHatch(raid, player);
        raid.Press(player, LandedExtractorCatalog.Interaction(hatch));
        raid.Run(BreachSeconds(extractors, hatch) + 15);
        RaidInventory inventory = player.Member.Inventory;
        ContainerItem?[] items = [.. inventory.LootItems];
        int taken = Array.FindIndex(items, item => item is not null);
        int free = inventory.Containers[inventory.Backpack].Items.Index().First(slot => slot.Item is null).Index;
        Assert.True(inventory.Apply(RaidEndTests.Move(inventory.OpenLoot!.Value, (ushort)taken, inventory.Backpack, (ushort)free), out string? rejection), rejection);

        if (disconnects)
        {
            raid.Disconnect(player);
        }
        else
        {
            player.Suffer("dead");
            raid.Run(1);
        }

        Assert.True(extractors.Free(hatch));
        Assert.Null(inventory.OpenLoot);
        Assert.Equal(items.Select((item, slot) => slot == taken ? null : item?.Id), extractors.Items(hatch).Select(item => item?.Id));
    }

    [Fact]
    public void Items_dropped_on_an_extractor_stay_on_it()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LandedExtractorStates extractors = player.Raid.Extractors!;
        while (extractors.Count == 0)
        {
            raid.Run(1);
        }

        LandedExtractor coming = extractors.Get(0);
        Assert.True(coming.Descending);
        Assert.False(extractors.Near(coming.Location, 1000));

        ExtractorTarget hatch = AtOpenHatch(raid, player);
        Vector3D feet = extractors.Get(0).Place(extractors.Design.Hatches[hatch.Hatch].Location);
        Assert.True(player.Raid.Release(player.Member, feet, 0).OnRaidActor);
        Assert.False(extractors.Near(feet with { Z = feet.Z + 5000 }, 1000));
    }

    [Fact]
    public void A_client_that_refuses_the_descent_gets_the_extractor_again_once_it_is_down()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        RaidWorld world = player.Raid;
        LandedExtractorStates extractors = world.Extractors!;
        int channel = world.Channels.Extractors.Channel(0);
        int descent = world.Channels.Extractors.Channel(1);
        double latest = raid.World + 300;
        while (player.Sent.All(bunch => bunch.Channel != descent))
        {
            Assert.True(raid.World < latest);
            raid.Run(0.5);
        }

        player.Channels.ActorChannelFailed(descent);
        raid.Run(1);
        Assert.True(extractors.Get(0).Descending);
        Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened);

        while (player.Sent.Count(bunch => bunch.Channel == channel && bunch.Opened) < 2)
        {
            Assert.True(raid.World < latest);
            raid.Run(0.1);
        }

        LandedExtractor landed = extractors.Get(0);
        Assert.False(landed.Descending);
        ChannelBunch again = player.Sent.Last(bunch => bunch.Channel == channel && bunch.Opened);
        Assert.Equal(world.ExtractorCatalog!.OpenBunch(landed, channel, again.Sequence!.Value).Payload, again.Payload);
        Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.CloseReason == Bunches.Relevancy);
        Assert.Single(player.Sent, bunch => bunch.Channel == descent);

        ExtractorTarget hatch = AtOpenHatch(raid, player);
        raid.Press(player, LandedExtractorCatalog.Interaction(hatch));
        raid.Run(BreachSeconds(extractors, hatch) + 0.5);
        Assert.StartsWith("landed=1 ready=1 breached=1 cancelled=0 refusedDescents=1", player.Channels.Extractors, StringComparison.Ordinal);
    }

    [Fact]
    public void A_player_who_moves_goes_on_with_the_breach_later()
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LandedExtractorStates extractors = player.Raid.Extractors!;
        ExtractorTarget hatch = AtOpenHatch(raid, player);
        double breach = BreachSeconds(extractors, hatch);
        raid.Press(player, LandedExtractorCatalog.Interaction(hatch));
        raid.Run(breach / 2);
        raid.Move(player);
        raid.Run(0.3);
        double kept = extractors.Get(0).Hatches[hatch.Hatch].KeptSeconds;
        Assert.InRange(kept, breach / 4, breach * 0.75);
        Assert.Equal(LandedExtractorState.Exposed, extractors.Get(0).State);
        Assert.Contains("breached=0 cancelled=1", player.Channels.Extractors, StringComparison.Ordinal);

        raid.Run(PlayerChannels.BreachEndingSeconds);
        raid.Press(player, LandedExtractorCatalog.Interaction(hatch));
        raid.Run(breach - kept + 0.5);
        Assert.NotNull(player.Member.Inventory.OpenLoot);
    }

    [Theory]
    [InlineData("downed")]
    [InlineData("stunned")]
    [InlineData("pushed")]
    public void A_downed_stunned_or_pushed_player_lets_go_of_the_hatch_and_the_breach_is_kept(string what)
    {
        ScriptedRaiders raid = new(Player());
        ScriptedPlayer player = raid.First;
        LandedExtractorStates extractors = player.Raid.Extractors!;
        ExtractorTarget hatch = AtOpenHatch(raid, player);
        raid.Press(player, LandedExtractorCatalog.Interaction(hatch));
        raid.Run(BreachSeconds(extractors, hatch) / 2);
        Assert.False(extractors.Free(hatch));
        player.Suffer(what);
        raid.Run(0.3);
        Assert.True(extractors.Free(hatch));
        Assert.True(extractors.Get(0).Hatches[hatch.Hatch].KeptSeconds > 0);
        Assert.Equal(LandedExtractorState.Exposed, extractors.Get(0).State);
    }

    [Fact]
    public void Behind_every_hatch_is_what_its_pool_gives()
    {
        ScriptedRaiders raid = new(Player());
        LandedExtractorStates extractors = raid.First.Raid.Extractors!;
        RunUntilOpen(raid);
        ushort part = checked((ushort)RealGameData.Data.Items.ByTechnicalName[ExtractorPart].UsableIndex);
        ContainerItem[] items = [.. Enumerable.Range(0, extractors.Design.Hatches.Length).SelectMany(hatch => extractors.Items(new ExtractorTarget(0, hatch))).OfType<ContainerItem>()];
        Assert.InRange(items.Length, 3 * extractors.Design.Hatches.Length, 4 * extractors.Design.Hatches.Length);
        Assert.Contains(items, item => item.AssetIndex == part);
    }

    [Fact]
    public void It_is_in_the_way_once_it_has_landed()
    {
        ScriptedRaiders raid = new(Player(solid: true));
        RaidWorld world = raid.First.Raid;
        LandedExtractorStates extractors = world.Extractors!;
        double latest = raid.World + 300;
        while (extractors.Count == 0)
        {
            Assert.True(raid.World < latest);
            raid.Run(0.5);
        }

        Vector3D within = extractors.Get(0).Place(new Vector3D(100, 0, 20));
        Assert.True(extractors.Get(0).Descending);
        Assert.False(ArrivalCollisionTests.Blocked(world.Collision!, within));
        while (extractors.Get(0).Descending)
        {
            Assert.True(raid.World < latest);
            raid.Run(0.5);
        }

        raid.Run(0.5);
        Assert.True(ArrivalCollisionTests.Blocked(world.Collision!, within));
    }

    // A player who has not possessed their character yet, and whom ARCs leave alone. A solid extractor is on a map without anything else to collide with.
    private static ScriptedPlayer Player(bool condition = true, bool solid = false)
    {
        RealGameData.Require();
        Assert.SkipWhen(s_raid.Value is null, "the game data has no map extractors land on");
        return new ScriptedPlayer(loadout: InventoryTests.StandardLoadout(), gameData: s_raid.Value, condition: condition ? RealGameData.Data.MapConditions[Condition] : null,
            collision: solid ? ArrivalCollisionTests.Ground() : null, arrivals: solid ? ArrivalCollisionTests.Shapes(ExtractorClasses.ExtractorPackage) : null)
        {
            Member = { Vanished = true },
        };
    }

    // Seconds from the press until a hatch nobody breached before is open.
    private static double BreachSeconds(LandedExtractorStates extractors, ExtractorTarget hatch)
    {
        ExtractorHatch design = extractors.Design.Hatches[hatch.Hatch];
        return design.AlignmentSeconds + design.HoldSeconds;
    }

    // Lets the raid go on until the first extractor opens a hatch; which one.
    private static ExtractorTarget RunUntilOpen(ScriptedRaiders raid)
    {
        LandedExtractorStates extractors = raid.First.Raid.Extractors!;
        double latest = raid.World + 300;
        while (extractors.Count == 0 || extractors.Get(0).State != LandedExtractorState.Exposed)
        {
            Assert.True(raid.World < latest);
            raid.Run(0.5);
        }

        return new ExtractorTarget(0, extractors.Get(0).Exposed.Index().First(hatch => hatch.Item).Index);
    }

    // Puts a player at the first hatch the first extractor opens.
    private static ExtractorTarget AtOpenHatch(ScriptedRaiders raid, ScriptedPlayer player)
    {
        ExtractorTarget hatch = RunUntilOpen(raid);
        LandedExtractorStates extractors = player.Raid.Extractors!;
        raid.StandAt(player, extractors.Get(0).Place(extractors.Design.Hatches[hatch.Hatch].Location));
        return hatch;
    }

    private static double Across(Vector3D a, Vector3D b) => Math.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y)));
}
