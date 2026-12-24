using System.Text.Json.Nodes;
using Ares.Common.Game.Content;
using Ares.Common.Game.Experience;
using Ares.Common.Game.Loot;
using Ares.Common.Game.Skills;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Players;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The skill that opens security lockers and the one that makes breaches give items.</summary>
public sealed class BreachSkillTests
{
    private static readonly Lazy<RaidGameData> s_backpack = new(IntoBackpack);

    // Two scrap metal: the only thing a door gives.
    private static BreachItem DoorItem => Assert.Single(TestGameData.Data.Names.DoorBreachItems.Items);

    private static LootContainerClass Locker => TestGameData.Data.Loot.ContainerClasses.First(type => type.RequiredSkill is not null);

    private static SkillRank SecurityBreach => PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.LevelTwoBreach));

    private static SkillRank LittleExtra => PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.BreachGeneratesResources));

    [Fact]
    public void A_security_locker_opens_only_for_a_raider_with_the_skill_even_once_another_breached_it()
    {
        ScriptedPlayer skilled = Session(SecurityBreach);
        ScriptedPlayer other = new(skilled, 43);
        LootContainer locker = Spawn(skilled, Locker);
        (uint frame, double at) = LootTests.Reach(skilled, locker);
        (uint otherFrame, double start) = LootTests.Reach(other, locker, at);

        Breach(other, locker, otherFrame, start);
        Assert.Equal(0, other.Channels.LootSearches);
        Assert.Null(skilled.Raid.LootStates.HoldOf(locker.Index));

        double opened = Breach(skilled, locker, frame, start + 20);
        Assert.NotNull(skilled.Member.Inventory.OpenLoot);
        LootRevealTests.Close(skilled, locker, frame + 6, opened + 1);
        Assert.NotNull(skilled.Raid.LootStates.OpenedAt(locker.Index));

        Breach(other, locker, otherFrame + 6, opened + 2);
        Assert.Equal((0, null), (other.Channels.LootSearches, other.Member.Inventory.OpenLoot));
    }

    [Fact]
    public void A_security_locker_another_raider_breached_opens_for_the_next_one_with_the_skill()
    {
        ScriptedPlayer first = Session(SecurityBreach);
        ScriptedPlayer second = new(first, 43, InventoryTests.StandardLoadout() with { UserId = 43, Skills = [SecurityBreach] });
        LootContainer locker = Spawn(first, Locker);
        (uint frame, double at) = LootTests.Reach(first, locker);
        (uint secondFrame, double start) = LootTests.Reach(second, locker, at);
        double opened = Breach(first, locker, frame, start);
        LootRevealTests.Close(first, locker, frame + 6, opened + 1);

        Breach(second, locker, secondFrame, opened + 2);
        Assert.Equal((1, 1), (first.Channels.LootOpens, second.Channels.LootOpens));
        Assert.NotNull(second.Member.Inventory.OpenLoot);
    }

    [Fact]
    public void A_raider_without_the_skill_sees_another_one_search_a_security_locker()
    {
        ScriptedPlayer skilled = Session(SecurityBreach);
        ScriptedPlayer watcher = new(skilled, 43);
        LootContainer locker = Spawn(skilled, Locker);
        (uint frame, double at) = LootTests.Reach(skilled, locker);
        (uint watcherFrame, double start) = LootTests.Reach(watcher, locker, at);
        watcher.Sent.Clear();

        Press(skilled, locker, frame, start);
        Dictionary<string, object?> search = LootRevealTests.OtherSearch(watcher, locker, start + 0.1);
        Assert.Equal((ulong)CurrentInteractionState.Ongoing, search[PropertyNames.CurrentInteractionState]);

        double opened = Hold(skilled, locker, frame, start);
        Assert.NotNull(skilled.Member.Inventory.OpenLoot);
        LootRevealTests.Close(skilled, locker, frame + 6, opened + 1);
        search = LootRevealTests.OtherSearch(watcher, locker, opened + 1.1);
        Assert.Equal((ulong)CurrentInteractionState.SuccessIdle, search[PropertyNames.CurrentInteractionState]);

        // Open to look at is not open to search.
        Breach(watcher, locker, watcherFrame, opened + 2);
        Assert.Equal((0, null), (watcher.Channels.LootSearches, watcher.Member.Inventory.OpenLoot));
    }

    [Fact]
    public void The_first_breach_of_a_container_gives_a_raider_with_the_skill_one_stack_of_its_list_on_the_ground()
    {
        ScriptedPlayer session = Session(LittleExtra);
        LootContainer container = LootTests.Cabinet(session);
        BreachItemList list = TestGameData.Data.Loot.FindBreachItemList(container.Class.BreachItems!)!;
        (uint frame, double at) = LootTests.Reach(session, container);
        int before = session.Raid.Pickups.All.Count;

        double opened = Breach(session, container, frame, at);
        WorldPickup gift = Assert.Single(session.Raid.Pickups.All.Skip(before));
        Assert.Contains(list.Items, item => (Index(item.Item), item.Amount) == (gift.Item.AssetIndex, gift.Item.Amount));
        Assert.Equal((ItemSource.PickupEnvironmentBreachGift, true, 0L), (gift.Item.Source, gift.FromRaid, gift.DroppedBy));

        // The breach happens once: opening the container again gives nothing.
        LootRevealTests.Close(session, container, frame + 6, opened + 1);
        Breach(session, container, frame + 9, opened + 2);
        Assert.Equal(2, session.Channels.LootOpens);
        Assert.Equal(before + 1, session.Raid.Pickups.All.Count);
    }

    [Fact]
    public void A_breach_without_the_skill_and_a_search_without_a_breach_give_nothing()
    {
        ScriptedPlayer plain = Session();
        LootContainer cabinet = LootTests.Cabinet(plain);
        Gives(plain, cabinet, 0);

        ScriptedPlayer skilled = Session(LittleExtra);
        LootContainerClass quiet = TestGameData.Data.Loot.ContainerClasses.First(type => type is { EquipsRaiderTool: false, BreachItems: not null, Acquisition: LootAcquisitionMethod.LootUi } && LootContainerSupport.IsSupported(type.Container.Class));
        Gives(skilled, Spawn(skilled, quiet), 0);
        return;

        static void Gives(ScriptedPlayer session, LootContainer container, int stacks)
        {
            (uint frame, double at) = LootTests.Reach(session, container);
            int before = session.Raid.Pickups.All.Count;
            Breach(session, container, frame, at);
            Assert.Equal(1, session.Channels.LootOpens);
            Assert.Equal(before + stacks, session.Raid.Pickups.All.Count);
        }
    }

    [Fact]
    public void A_door_breach_gives_a_raider_with_the_skill_the_items_of_doors()
    {
        ScriptedPlayer session = Session(LittleExtra);
        WorldPickup gift = Assert.Single(BreachDoor(session));
        Assert.Equal((Index(DoorItem.Item), DoorItem.Amount), (gift.Item.AssetIndex, gift.Item.Amount));
    }

    [Theory]
    [InlineData("disconnects", true)]
    [InlineData("stunned", true)]
    [InlineData("pushed", true)]
    [InlineData("downed", true)]
    [InlineData("dead", false)]
    public void A_raider_who_is_stopped_as_their_door_breach_finishes_still_gets_what_it_gives(string what, bool earns)
    {
        ScriptedPlayer session = Session(LittleExtra);
        WorldPickup gift = Assert.Single(BreachDoor(session, what), pickup => pickup.Item.Source == ItemSource.PickupEnvironmentBreachGift);
        Assert.Equal((Index(DoorItem.Item), DoorItem.Amount), (gift.Item.AssetIndex, gift.Item.Amount));

        // What the dead earned was final with their death.
        ExperienceData experience = TestGameData.Raid.Experience;
        InteractionExperience breach = experience.Rules.Interactions[GameNames.Interactions.BreachDoor];
        Assert.Equal(earns, session.Member.Experience.Report.Entries.Contains(new ExperienceEntry(experience.CategoryId(breach.Category), breach.Amount)));
    }

    [Theory]
    [InlineData(false, 0, 2, 0)]
    [InlineData(true, 0, 0, 2)]
    [InlineData(true, 1, 1, 1)]
    public void Set_to_the_backpack_a_breach_drops_only_what_does_not_fit(bool full, int room, int carried, int dropped)
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout() with { Skills = [LittleExtra] }, gameData: s_backpack.Value);
        ushort scrap = Index(DoorItem.Item);
        if (room > 0)
        {
            int stack = TestGameData.Items.MaxAmounts[scrap] - room;
            Assert.Equal(stack, session.Member.Inventory.PickUp(new ContainerItem(scrap, Guid.NewGuid(), stack, 1)));
        }

        if (full)
        {
            ushort duck = checked((ushort)TestGameData.Items.Definitions.UsableIndex(TestGameData.RubberDuck.AssetId));
            while (session.Member.Inventory.PickUp(new ContainerItem(duck, Guid.NewGuid(), TestGameData.Items.MaxAmounts[duck], 1)) > 0)
            {
            }
        }

        int before = Carried();
        IReadOnlyList<WorldPickup> gifts = BreachDoor(session);
        Assert.Equal((carried, dropped), (Carried() - before, gifts.Sum(gift => gift.Item.Amount)));
        Assert.All(gifts, gift => Assert.Equal((scrap, ItemSource.PickupEnvironmentBreachGift), (gift.Item.AssetIndex, gift.Item.Source)));
        return;

        int Carried() => session.Member.Inventory.Containers.SelectMany(container => container.Items).OfType<ContainerItem>().Where(item => item.AssetIndex == scrap).Sum(item => item.Amount);
    }

    [Fact]
    public void The_same_raid_seed_gives_the_same_items()
    {
        BreachItemList list = TestGameData.Data.Loot.FindBreachItemList("DA_BreachItemSelection_Technological")!;
        (ushort, int)[] first = Drawn(7);
        Assert.Equal(first, Drawn(7));
        Assert.NotEqual(first, Drawn(8));
        return;

        (ushort, int)[] Drawn(int seed)
        {
            BreachItems items = new(TestGameData.Data, ShippedContent.Value.BreachItems, seed);
            return [.. Enumerable.Range(0, 50).SelectMany(_ => items.Draw(list)).Select(stack => (stack.AssetIndex, stack.Amount))];
        }
    }

    // Breaches a sealed door and returns what it dropped. Something may stop the player once the breach is through, before
    // their next input arrives.
    private static IReadOnlyList<WorldPickup> BreachDoor(ScriptedPlayer session, string? stopped = null)
    {
        Door door = session.Raid.Doors.Doors.First(candidate => TestGameData.Dam.Doors[candidate.Index].StartAsSealed);
        session.Possess();
        session.ReportVisible((door.Cell, true, false));
        foreach (double at in (double[])[100.0, 106.0, 121.0, 121.5, 122.0, 122.5, 123.0])
        {
            session.Service(at);
        }

        int before = session.Raid.Pickups.All.Count;
        session.Input(30, 33, door.Breach);
        session.Service(123.5);
        Assert.Equal(before, session.Raid.Pickups.All.Count);
        const double End = 123.5 + DoorClasses.BreachAlignmentSeconds + DoorClasses.BreachHoldSeconds + 0.1;
        session.Service(End);
        if (stopped == "disconnects")
        {
            session.Channels.Closed();
            return [.. session.Raid.Pickups.All.Skip(before)];
        }

        if (stopped is not null)
        {
            session.Suffer(stopped);
            session.Service(End + 0.05);
        }

        session.Input(33, 36);
        session.Service(End + 0.1);
        return [.. session.Raid.Pickups.All.Skip(before)];
    }

    [Fact]
    public void A_breach_draws_as_many_stacks_as_the_operator_sets_and_the_rarer_items_less_often()
    {
        BreachItemList list = TestGameData.Data.Loot.FindBreachItemList("DA_BreachItemSelection_Technological")!;
        Assert.Empty(new BreachItems(TestGameData.Data, new BreachItemSettings(new LootRange(0, 0), BreachItemPlacement.Ground), 1).Draw(list));

        BreachItems items = new(TestGameData.Data, new BreachItemSettings(new LootRange(2, 2), BreachItemPlacement.Backpack), 1);
        Dictionary<ushort, int> drawn = [];
        for (int breach = 0; breach < 2000; breach++)
        {
            IReadOnlyList<ContainerItem> stacks = items.Draw(list);
            Assert.Equal(2, stacks.Count);
            foreach (ContainerItem stack in stacks)
            {
                drawn[stack.AssetIndex] = drawn.GetValueOrDefault(stack.AssetIndex) + 1;
            }
        }

        double weights = list.Items.Sum(item => item.Weight);
        foreach (IGrouping<string, BreachItem> item in list.Items.GroupBy(item => item.Item))
        {
            Assert.Equal(item.Sum(entry => entry.Weight) / weights, drawn[Index(item.Key)] / 4000.0, 0.03);
        }
    }

    private static ScriptedPlayer Session(params SkillRank[] skills) => new(loadout: InventoryTests.StandardLoadout() with { Skills = skills });

    private static ushort Index(string item) => (ushort)TestGameData.Data.Items.ByTechnicalName[item].UsableIndex;

    // A container of a class, where the cabinet stands.
    private static LootContainer Spawn(ScriptedPlayer session, LootContainerClass type)
    {
        LootContainer cabinet = LootTests.Cabinet(session);
        return session.Raid.Loot.Spawn(type, cabinet.Location with { Z = cabinet.Location.Z + 100 }, cabinet.Rotation) ?? throw new InvalidOperationException("No container was spawned.");
    }

    // The shipped content, but with what breaches give in the backpack.
    private static RaidGameData IntoBackpack()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ares-breach-" + Guid.NewGuid().ToString("N"));
        try
        {
            ShippedContent.CopyTo(directory);
            string path = Path.Combine(directory, AresContent.BreachItemsFile);
            JsonNode document = JsonNode.Parse(File.ReadAllText(path))!;
            document["placement"] = "backpack";
            File.WriteAllText(path, document.ToJsonString());
            return new RaidGameData(TestGameData.Data, TestGameData.Dam, AresContent.Load(directory));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    // Presses a container and holds until its hold is over; returns when.
    private static double Breach(ScriptedPlayer session, LootContainer container, uint frame, double at)
    {
        Press(session, container, frame, at);
        return Hold(session, container, frame, at);
    }

    private static void Press(ScriptedPlayer session, LootContainer container, uint frame, double at)
    {
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
    }

    private static double Hold(ScriptedPlayer session, LootContainer container, uint frame, double at)
    {
        session.Input(frame + 3, frame + 6, focus: container.Interaction, position: container.Prompt);
        double opens = at + container.Class.AlignmentSeconds + container.Class.HoldSeconds + 0.1;
        session.Service(opens);
        return opens;
    }
}
