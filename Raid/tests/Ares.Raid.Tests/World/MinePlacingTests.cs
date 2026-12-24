using Ares.Common.Game.Inventory;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>How a raider puts a mine down with the item in hand.</summary>
public sealed class MinePlacingTests
{
    private const ulong Ferro = 30;
    private const ulong Unarmed = 34;
    private const ulong Held = 36;
    private const ulong Allowed = 1UL << WeaponProtocol.AllowPrimaryBit;
    private const ulong Hold = Allowed | (1UL << WeaponProtocol.FireDownBit);
    private const ulong Press = Hold | (1UL << WeaponProtocol.FirePressedBit);

    // The mine is drawn by this frame; the use starts on it.
    private const uint Start = 90;
    private const double World = 12.5;

    [Fact]
    public void Every_mine_is_held_and_drawn_from_the_belt()
    {
        Assert.SkipWhen(TestGameData.Data.Items.JumpMines.IsEmpty, "The game data has no mines.");
        foreach (JumpMineDefinition mine in TestGameData.Data.Items.JumpMines)
        {
            ItemDefinition definition = TestGameData.Data.Items.ByTechnicalName[mine.TechnicalName];
            ItemTraits traits = TestGameData.Items.Traits.Of(definition.UsableIndex);
            Assert.Equal(mine, traits.Mine);
            Assert.Equal(mine.ItemClass, traits.HeldClass);
            Assert.Equal(mine.ItemClass, TestGameData.Items.HeldItemClasses[checked((ushort)definition.UsableIndex)]);
        }
    }

    /// <summary>The raid can carry out only a burst that hurts, stuns or pushes, so no other mine leaves the stack for nothing.</summary>
    [Fact]
    public void Every_kind_of_mine_can_be_put_down_but_not_one_that_leaves_something_unknown()
    {
        Assert.SkipWhen(TestGameData.Data.Items.JumpMines.IsEmpty, "The game data has no mines.");
        Assert.All(TestGameData.Data.Items.JumpMines, mine =>
        {
            ItemTraits traits = TestGameData.Items.Traits.Of(TestGameData.Data.Items.ByTechnicalName[mine.TechnicalName].UsableIndex);
            Assert.Equal(mine, HandItemUse.Of(traits)?.Mine);
        });
        JumpMineDefinition leaving = TestGameData.Data.Items.JumpMines[0] with { Burst = new JumpMineBurst(null, null, "/Game/Unknown.Unknown_C") };
        Assert.Null(HandItemUse.Of(TestGameData.Items.Traits.Of(TestGameData.Data.Items.ByTechnicalName[leaving.TechnicalName].UsableIndex) with { Mine = leaving }));
        Assert.Contains(TestGameData.Data.Items.JumpMines, mine => mine.Burst.Blast?.Damage is not null);
    }

    [Fact]
    public void A_mine_is_down_where_the_raider_aimed_as_the_hold_began_and_leaves_the_stack()
    {
        Ready ready = Prepare();
        uint end = Start + Frames(ready.Mine.HoldDuration);
        ready.Apply(Start, Press, Looking());

        MineBeingPlaced placing = Assert.NotNull(ready.Weapons.UseState!.Value.Placing);
        Assert.Equal(World, placing.StartedAt);
        Assert.InRange(placing.Place.Location.X, 159, 161);
        Assert.True(ready.Weapons.UseState!.Value is { BeingUsed: true, PutsDown: true, EndReason: null });

        // The raider may look elsewhere meanwhile.
        ready.Run(Start + 1, end - 1, Hold, Looking(yaw: 90));
        Assert.Empty(ready.Weapons.TakePlacedMines());
        ready.Apply(end, Hold, Looking(yaw: 90));

        Assert.Equal([new PlacedMine(ready.Mine, placing.Place, end)], ready.Weapons.TakePlacedMines());
        Assert.Empty(ready.Weapons.TakePlacedMines());
        Assert.Empty(ready.Weapons.TakeCompletedUses());
        Assert.Equal(1, ready.Left);
        Assert.Equal(new ItemUseState(ready.Id, false, ItemEndUseReason.Finished) { PutsDown = true }, ready.Weapons.UseState);
    }

    [Fact]
    public void Letting_go_early_puts_no_mine_down()
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, Looking());
        ready.Run(Start + 1, Start + 5, Hold, Looking());
        ready.Run(Start + 6, Start + 6 + Frames(ready.Mine.HoldDuration), Allowed, Looking());

        ready.AssertNone(ItemEndUseReason.Cancelled);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Where_a_mine_cannot_go_the_use_ends_as_it_begins(bool looksUp)
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, looksUp ? Looking(pitch: 60) : null);
        ready.AssertNone(ItemEndUseReason.Cancelled);

        // The press is spent: holding on starts nothing once there is a place.
        ready.Run(Start + 1, Start + 1 + (2 * Frames(ready.Mine.HoldDuration)), Hold, Looking());
        ready.AssertNone(ItemEndUseReason.Cancelled);
    }

    [Theory]
    [InlineData(0, 160, false)]
    [InlineData(-1000, 0, false)]
    [InlineData(-50, 1000, true)]
    public void At_the_end_of_the_hold_the_place_must_be_in_reach_with_nobody_on_it(double raider, double somebody, bool placed)
    {
        Ready ready = Prepare();
        uint end = Start + Frames(ready.Mine.HoldDuration);
        ready.Apply(Start, Press, Looking());
        ready.Run(Start + 1, end - 1, Hold, Looking());
        ready.Apply(end, Hold, Looking(from: raider, characters: new Vector3D(somebody, 0, 92)));

        if (placed)
        {
            Assert.Single(ready.Weapons.TakePlacedMines());
            Assert.Equal(1, ready.Left);
        }
        else
        {
            ready.AssertNone(ItemEndUseReason.Cancelled);
        }
    }

    [Fact]
    public void Clients_see_where_a_mine_goes_while_the_button_is_held()
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, Looking());
        ItemUseState running = ready.Weapons.UseState!.Value;
        ScriptedPlayer session = new();
        session.Possess();

        IReadOnlyDictionary<string, object?> shown = Read(running);
        Assert.Equal(World, shown[PropertyNames.StartDeploymentTimestamp]);
        Assert.Equal(running.Placing!.Value.Place.Location, shown[PropertyNames.DeploymentRelativeLocation]);

        IReadOnlyDictionary<string, object?> ended = Read(running with { BeingUsed = false, Placing = null, EndReason = ItemEndUseReason.Cancelled });
        Assert.Equal(JumpMineDefaults.NotPlacing, ended[PropertyNames.StartDeploymentTimestamp]);
        Assert.Equal(default(Vector3D), ended[PropertyNames.DeploymentRelativeLocation]);
        return;

        IReadOnlyDictionary<string, object?> Read(ItemUseState state)
        {
            WorldState world = session.Raid.State;
            DynamicSubobjectContent content = world.ItemBeingUsedContent(session.Player, Held, 1, state);
            return new PropertyCodec(new ValueCodec(GameReplication.Catalog, [], new Dictionary<ulong, string>()))
                .Decode(new PropertyLayout(GameReplication.Catalog, ClassPaths.DeployableItem), content.Content);
        }
    }

    // A raider with two mines on the belt who has one in hand.
    private static Ready Prepare()
    {
        Assert.SkipWhen(TestGameData.Data.Items.JumpMines.IsEmpty, "The game data has no mines.");
        JumpMineDefinition mine = TestGameData.Data.Items.JumpMines.First(mine => mine is { HoldDuration: > 0, ConsumedOnUse: true, Burst.Blast.Damage: not null });
        RaidInventory inventory = new(TestGameData.Items,
            HealingItemUseTests.AddBeltItem(WeaponTests.WithWeapons(), 0, TestGameData.Data.Items.ByTechnicalName[mine.TechnicalName].AssetId, 2));
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Guid id = inventory.Containers[inventory.Belt].Items[0]!.Id;
        Ready ready = new(mine, inventory, new RaidWeapons(inventory, TestGameData.Data), id, new Dictionary<Guid, ulong>
        {
            [slots[InventoryBlackboard.Firearm1Slot]!.Id] = Ferro,
            [slots[InventoryBlackboard.UnarmedSlot]!.Id] = Unarmed,
            [id] = Held,
        });
        for (uint frame = 30; frame < Start; frame++)
        {
            bool asked = frame >= 40;
            ready.Weapons.Apply(new WeaponInput(frame, Allowed, asked ? Held : 0, asked ? (byte)1 : (byte)0), ready.Objects);
        }

        return ready;
    }

    // Eyes 160 cm above a floor, which look 45 degrees down unless told otherwise.
    private static MinePlacing Looking(double pitch = -45, double yaw = 0, double from = 0, params Vector3D[] characters) =>
        new(DeployPlacementTests.World(DeployPlacementTests.Ground()), new CameraView(new Vector3D(from, 0, 160), new Rotator(pitch, yaw, 0)), () => characters, World);

    private static uint Frames(double seconds) => (uint)Math.Ceiling(Math.Round(seconds * PawnBlackboard.TimePerTick / PawnBlackboard.TickSeconds) / PawnBlackboard.TimePerTick);

    private sealed record Ready(JumpMineDefinition Mine, RaidInventory Inventory, RaidWeapons Weapons, Guid Id, Dictionary<Guid, ulong> Objects)
    {
        internal long Left => Inventory.Containers[Inventory.Belt].Items.FirstOrDefault(item => item?.Id == Id)?.Amount ?? 0;

        internal void Apply(uint frame, ulong flags, MinePlacing? placing) => Weapons.Apply(new WeaponInput(frame, flags, Held, 1), Objects, placing: placing);

        internal void Run(uint from, uint to, ulong flags, MinePlacing? placing)
        {
            for (uint frame = from; frame <= to; frame++)
            {
                Apply(frame, flags, placing);
            }
        }

        // No mine was put down: the stack is whole and the use ended for a reason.
        internal void AssertNone(ItemEndUseReason reason)
        {
            Assert.Empty(Weapons.TakePlacedMines());
            Assert.Equal(2, Left);
            Assert.Equal(new ItemUseState(Id, false, reason) { PutsDown = true }, Weapons.UseState);
        }
    }
}
