using Ares.Common.Game.Loot;
using Ares.Raid.World;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>Containers without a loot screen, whose contents go into the backpack: snow piles and candleberry bushes. And bird nests, which have one.</summary>
public sealed class CollectedLootTests
{
    private const string Snowpile = "/BP_SalvageContainer_Snowpile.";
    private const string StormSnowpile = "/BP_SalvageContainer_Snowpile_Blizzard.";
    private const string Candleberries = "/BP_SocketContainer_CandleBerries.";
    private const string CandleberriesTag = "Socket.LootContainer.Nature.Candleberries";
    private const string BirdNest = "Socket.LootContainer.Nature.BirdNest.A";

    [Theory]
    [InlineData(Snowpile)]
    [InlineData(StormSnowpile)]
    [InlineData(Candleberries)]
    public void The_end_of_the_hold_puts_everything_into_the_backpack_and_nobody_can_use_it_again(string type)
    {
        ScriptedPlayer session = new();
        LootContainer container = Spawn(session, type);
        ContainerItem[] held = [.. session.Raid.LootStates.Items(container.Index).OfType<ContainerItem>()];
        Assert.NotEmpty(held);
        int[] before = [.. held.Select(item => Carried(session, item))];
        (uint frame, double at) = LootTests.Reach(session, container);

        (frame, at) = Hold(session, container, frame, at);
        Assert.Equal((1, 1, 0), (session.Channels.LootSearches, session.Channels.LootOpens, session.Channels.CancelledSearches));
        Assert.Null(session.Member.Inventory.OpenLoot);
        Assert.Equal(held.Select((item, index) => before[index] + item.Amount), held.Select(item => Carried(session, item)));
        Assert.All(session.Raid.LootStates.Items(container.Index), Assert.Null);
        Assert.True(session.Raid.LootStates.IsSpent(container.Index));

        Assert.Equal((ulong)CurrentInteractionState.SuccessDisabled, LastState(session, container));

        // Another press starts nothing.
        session.Service(at += 2);
        Hold(session, container, frame, at);
        Assert.Equal(1, session.Channels.LootSearches);
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));
    }

    [Fact]
    public void What_does_not_fit_stays_for_a_next_search()
    {
        ScriptedPlayer session = new();
        LootContainer container = Spawn(session, Candleberries);
        ContainerItem berries = Assert.Single(session.Raid.LootStates.Items(container.Index).OfType<ContainerItem>());
        int maximum = TestGameData.Items.MaxAmount(berries.AssetIndex);
        session.Raid.LootStates.Store(container.Index, [berries with { Amount = 3 }]);
        (uint frame, double at) = LootTests.Reach(session, container);

        // A backpack of full stacks takes nothing.
        ContainerItem full = berries with { Amount = maximum };
        while (session.Member.Inventory.PickUp(full with { Id = Guid.NewGuid() }) == maximum)
        {
        }

        (frame, at) = Hold(session, container, frame, at);
        Assert.Equal((1, 0, 1), (session.Channels.LootSearches, session.Channels.LootOpens, session.Channels.CancelledSearches));
        Assert.Null(session.Raid.LootStates.OpenedAt(container.Index));
        Assert.Null(session.Raid.LootStates.HoldOf(container.Index));
        Assert.Equal(3, Assert.Single(session.Raid.LootStates.Items(container.Index).OfType<ContainerItem>()).Amount);

        // With room for one, two stay.
        Assert.True(session.Member.Inventory.Take(new HashSet<ushort> { berries.AssetIndex }, 1));
        session.Service(at += 2);
        Hold(session, container, frame, at);
        Assert.Equal((2, 1), (session.Channels.LootSearches, session.Channels.LootOpens));
        Assert.Equal(2, Assert.Single(session.Raid.LootStates.Items(container.Index).OfType<ContainerItem>()).Amount);
        Assert.False(session.Raid.LootStates.IsSpent(container.Index));
        Assert.Equal((ulong)CurrentInteractionState.SuccessIdle, LastState(session, container));
    }

    [Fact]
    public void Moving_before_the_end_of_the_hold_gives_nothing()
    {
        ScriptedPlayer session = new();
        LootContainer container = Spawn(session, Snowpile);
        (uint frame, double at) = LootTests.Reach(session, container);
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
        session.Input(frame + 3, frame + 6, focus: container.Interaction, position: container.Prompt, forward: 1);
        session.Service(at + container.Class.AlignmentSeconds + container.Class.HoldSeconds + 1);
        Assert.Equal((1, 0, 1), (session.Channels.LootSearches, session.Channels.LootOpens, session.Channels.CancelledSearches));
        Assert.False(session.Raid.LootStates.IsSpent(container.Index));
    }

    [Fact]
    public void Cold_snap_brings_snow_piles_and_candleberries()
    {
        RoundConfiguration coldSnap = TestGameData.Data.MapConditions["Frostbite"];
        RaidGameData data = TestGameData.Raid;
        LootSpawnRules rules = LootSpawnRules.Of(data.Map, data.LootSpawn.Under(coldSnap));
        LootCatalog regular = new ScriptedPlayer(lootRules: rules).Raid.Loot;
        Assert.DoesNotContain(regular.Containers, container => Is(container.Class, Snowpile) || Is(container.Class, Candleberries));

        LootCatalog snowy = new ScriptedPlayer(lootRules: rules, condition: coldSnap).Raid.Loot;
        LootContainer[] piles = [.. snowy.Containers.Where(container => Is(container.Class, Snowpile))];
        Assert.Equal(data.Map.PlacedLoot.Count(placed => placed.Class.Contains(Snowpile, StringComparison.Ordinal)), piles.Length);
        Assert.All(piles, pile => Assert.InRange(pile.Contents.Stacks.Count, 2, 3));

        LootContainer[] bushes = [.. snowy.Containers.Where(container => Is(container.Class, Candleberries))];
        Assert.NotEmpty(bushes);
        Assert.All(bushes, bush =>
        {
            LootStack berries = Assert.Single(bush.Contents.Stacks);
            Assert.Equal("DA_Item_Salvage_Event_Item_Candleberries", berries.Item.TechnicalName);
            Assert.InRange(berries.Amount, 1, 3);
        });
    }

    [Fact]
    public void Bird_city_has_more_nests_and_leaves_the_other_chances_alone()
    {
        LootSpawnSettings regular = TestGameData.Raid.LootSpawn;
        LootSpawnSettings birds = regular.Under(TestGameData.Data.MapConditions["BirdCity"]);
        Assert.True(birds.Chance(BirdNest) > regular.Chance(BirdNest));
        Assert.Equal(regular.Chance(CandleberriesTag), birds.Chance(CandleberriesTag));
        Assert.Same(regular, regular.Under(null));
        Assert.Same(regular, regular.Under(TestGameData.Data.MapConditions["Frostbite"]));
    }

    [Fact]
    public void A_bird_nest_holds_trinkets_of_nests_and_opens_its_loot_screen()
    {
        ScriptedPlayer session = new();
        LootContainer nest = Spawn(session, "/BP_SocketContainer_BirdNest_A.");
        Assert.Equal(BirdNest, nest.Tag);
        Assert.InRange(nest.Contents.Stacks.Count, 1, 3);
        Assert.All(nest.Contents.Stacks, stack => Assert.Contains("Item.Drop.Type.Salvage.Trinket.Birdnest", stack.Item.DropTags));
        (uint frame, double at) = LootTests.Reach(session, nest);
        Hold(session, nest, frame, at);
        Assert.NotNull(session.Member.Inventory.OpenLoot);
        Assert.False(session.Raid.LootStates.IsSpent(nest.Index));
    }

    private static bool Is(LootContainerClass type, string name) => type.Container.Class.Contains(name, StringComparison.Ordinal);

    // A container of a class, where the cabinet stands.
    private static LootContainer Spawn(ScriptedPlayer session, string name)
    {
        LootContainerClass type = TestGameData.Data.Loot.ContainerClasses.Single(candidate => Is(candidate, name));
        LootContainer cabinet = LootTests.Cabinet(session);
        return Assert.IsType<LootContainer>(session.Raid.Loot.Spawn(type, cabinet.Location with { Z = cabinet.Location.Z + 100 }, cabinet.Rotation));
    }

    private static int Carried(ScriptedPlayer session, ContainerItem item) => session.Member.Inventory.Carrying(new HashSet<ushort> { item.AssetIndex });

    // Presses a container, stays until its hold is over and lets the button go, or the next press counts as held; returns the
    // next frame and the time.
    private static (uint Frame, double At) Hold(ScriptedPlayer session, LootContainer container, uint frame, double at)
    {
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
        session.Input(frame + 3, frame + 6, focus: container.Interaction, position: container.Prompt);
        double ends = at + container.Class.AlignmentSeconds + container.Class.HoldSeconds + 0.1;
        session.Service(ends);
        session.Input(frame + 6, frame + 9, 0, container.Interaction, container.Prompt, request: PendulumInput.LastInteractionSuccessfulFlag);
        return (frame + 9, ends);
    }

    // The state of the container's interaction in the last bunch that shows it.
    private static object? LastState(ScriptedPlayer session, LootContainer container)
    {
        int channel = session.Sent.Last(bunch => LootTests.OpensLoot(session, bunch, container)).Channel;
        ChannelBunch last = session.Sent.Last(bunch => bunch.Channel == channel && bunch is { Opened: false, CloseReason: null });
        return LootTests.Search(container, last)[PropertyNames.CurrentInteractionState];
    }
}
