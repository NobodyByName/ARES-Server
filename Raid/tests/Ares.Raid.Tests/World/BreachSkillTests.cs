using Ares.Common.Game.Loot;
using Ares.Common.Game.Skills;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Loot;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>The skill that opens security lockers and the one that makes breaches give items.</summary>
public sealed class BreachSkillTests
{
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
        LootContainerClass quiet = TestGameData.Data.Loot.ContainerClasses.First(type => type is { EquipsRaiderTool: false, BreachItems: not null } && LootContainerSupport.IsSupported(type.Container.Class));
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
        session.Input(33, 36);
        session.Service(End + 0.1);

        WorldPickup gift = Assert.Single(session.Raid.Pickups.All.Skip(before));
        BreachItem expected = Assert.Single(TestGameData.Data.Names.DoorBreachItems.Items);
        Assert.Equal((Index(expected.Item), expected.Amount), (gift.Item.AssetIndex, gift.Item.Amount));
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

    // Presses a container and holds until its hold is over; returns when.
    private static double Breach(ScriptedPlayer session, LootContainer container, uint frame, double at)
    {
        session.Input(frame, frame + 3, container.Interaction, container.Interaction, container.Prompt);
        session.Service(at);
        session.Input(frame + 3, frame + 6, focus: container.Interaction, position: container.Prompt);
        double opens = at + container.Class.AlignmentSeconds + container.Class.HoldSeconds + 0.1;
        session.Service(opens);
        return opens;
    }
}
