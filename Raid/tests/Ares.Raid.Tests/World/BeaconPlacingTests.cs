using System.Numerics;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Session;
using Slab = Ares.Raid.Tests.World.DeployPlacementTests.Slab;

namespace Ares.Raid.Tests.World;

/// <summary>How a raider sets an Emperor Beacon down, and what clients see of it until its drop is down.</summary>
public sealed class BeaconPlacingTests
{
    private const ulong Ferro = 30;
    private const ulong Unarmed = 34;
    private const ulong Held = 36;
    private const ulong Allowed = 1UL << WeaponProtocol.AllowPrimaryBit;
    private const ulong Hold = Allowed | (1UL << WeaponProtocol.FireDownBit);
    private const ulong Press = Hold | (1UL << WeaponProtocol.FirePressedBit);

    // The beacon is drawn by this frame; the use starts on it.
    private const uint Start = 90;
    private const double World = 12.5;

    private static readonly BeaconClearance s_clearance = new(4000, 30200, 500, 250);

    [Fact]
    public void The_beacon_stands_where_the_raider_aimed_and_leaves_the_stack()
    {
        Ready ready = Prepare();
        MinePlacing placing = Looking();
        ready.Apply(Start, Press, placing);
        MineBeingPlaced begun = Assert.NotNull(ready.Weapons.UseState!.Value.Placing);
        Assert.True(ready.Weapons.UseState!.Value is { BeingUsed: true, PutsDown: true });

        uint end = Start + (uint)Math.Round(ready.Beacon.HoldDuration / PawnBlackboard.TickSeconds);
        for (uint frame = Start + 1; frame <= end + 1 && ready.Left == 2; frame++)
        {
            Assert.Empty(ready.Weapons.TakePlacedBeacons());
            ready.Apply(frame, Hold, placing);
        }

        PlacedBeacon placed = Assert.Single(ready.Weapons.TakePlacedBeacons());
        Assert.Equal((ready.Beacon, begun.Place), (placed.Beacon, placed.Place));
        Assert.InRange(placed.Frame, end - 1, end + 1);
        Assert.Equal(1, ready.Left);
        Assert.Empty(ready.Weapons.TakePlacedMines());
        Assert.Equal(new ItemUseState(ready.Id, false, ItemEndUseReason.Finished) { PutsDown = true }, ready.Weapons.UseState);
    }

    [Fact]
    public void Letting_go_early_keeps_the_beacon()
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, Looking());
        ready.Apply(Start + 1, Hold, Looking());
        ready.Apply(Start + 2, Allowed, Looking());
        ready.AssertKept();
    }

    [Fact]
    public void A_beacon_that_stands_too_near_ends_the_use_as_it_begins()
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, Looking(new Vector3D(3000, 0, 0)));
        ready.AssertKept();
    }

    [Fact]
    public void One_set_down_near_the_place_meanwhile_ends_the_use_at_the_end_of_the_hold()
    {
        Ready ready = Prepare();
        ready.Apply(Start, Press, Looking());
        for (uint frame = Start + 1; ready.Weapons.UseState!.Value.BeingUsed; frame++)
        {
            Assert.True(frame < Start + 400);
            ready.Apply(frame, Hold, Looking(new Vector3D(3000, 0, 0)));
        }

        ready.AssertKept();
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(200, false)]
    [InlineData(5000, false)]
    [InlineData(40000, true)]
    public void It_needs_open_sky(double roof, bool allowed)
    {
        Slab[] slabs = roof == 0 ? [DeployPlacementTests.Ground()] : [DeployPlacementTests.Ground(), new Slab(new Vector3D(0, 0, roof), new Vector3(600, 600, 20), 0)];
        Assert.Equal(allowed, BeaconSite.Allows(DeployPlacementTests.World(slabs), default, s_clearance, []));
    }

    [Theory]
    [InlineData(450, 400, true)]
    [InlineData(300, 400, false)]
    [InlineData(150, 100, true)]
    [InlineData(50, 100, false)]
    [InlineData(50, 5, true)]
    public void Things_beside_it_may_be_as_high_as_they_are_far_away(double away, double top, bool allowed)
    {
        // A box whose near side is that far away.
        Slab box = new(new Vector3D(away + 50, 0, top / 2), new Vector3(50, 50, (float)(top / 2)), 0);
        bool allows = BeaconSite.Allows(DeployPlacementTests.World(DeployPlacementTests.Ground(), box), default, s_clearance, []);
        Assert.Equal(allowed, allows);
    }

    [Theory]
    [InlineData(3999, 0, false)]
    [InlineData(4001, 0, true)]
    [InlineData(0, 100000, false)]
    public void Another_beacon_counts_by_its_level_distance(double away, double higher, bool allowed) =>
        Assert.Equal(allowed, BeaconSite.Allows(DeployPlacementTests.World(DeployPlacementTests.Ground()), default, s_clearance, [new Vector3D(away, 0, higher)]));

    [Fact]
    public void A_beacon_calls_its_drop_and_is_gone_once_that_is_down()
    {
        EmperorBeaconDefinition definition = Definition();
        WorldBeacons beacons = new();
        RaidBeacon beacon = beacons.Place(42, new PlacedBeacon(definition, new DeployPlacement(new Vector3D(1, 2, 3), default), 1), 100);
        Assert.Equal((EmperorBeaconState.Ready, EmperorBeaconState.Ready), (beacon.StateAt(100), beacon.StateAt(102.9)));
        Assert.Equal((EmperorBeaconState.DropIncoming, EmperorBeaconState.DropIncoming), (beacon.StateAt(103), beacon.StateAt(106.9)));
        Assert.Equal((EmperorBeaconState.Used, 122.0), (beacon.StateAt(107), beacon.LandsAt));
        Assert.Equal([new Vector3D(1, 2, 3)], beacons.Standing(121.9));
        Assert.Empty(beacons.Standing(122));
    }

    [Fact]
    public void Every_client_sees_it_from_afar_until_its_drop_is_down()
    {
        EmperorBeaconDefinition definition = Definition();
        ScriptedRaiders raid = new(new ScriptedPlayer());
        ScriptedPlayer first = raid.First;
        raid.Run(1);
        Vector3D place = first.Member.Spawn.Location with { X = first.Member.Spawn.Location.X + 100000 };
        RaidBeacon beacon = first.Raid.Beacons.Place(42, new PlacedBeacon(definition, new DeployPlacement(place, default), 1), raid.World);
        raid.Run(1);
        ScriptedPlayer late = raid.Join(43);
        raid.Run(1);
        int channel = first.Raid.Channels.Beacons.First;
        ScriptedPlayer[] players = [first, late];
        Assert.All(players, player => Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.Opened));

        raid.RunTo(beacon.LandsAt - 0.5);
        ChannelBunch used = first.Raid.BeaconBunches.UpdateBunch(0, channel, new BeaconView(EmperorBeaconState.DropIncoming), new BeaconView(EmperorBeaconState.Used));
        Assert.All(players, player =>
        {
            Assert.All(player.Sent.Where(bunch => bunch.Channel == channel), sent => Assert.Null(sent.CloseReason));
            Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.PayloadBits == used.PayloadBits && bunch.Payload.AsSpan(0, used.Payload.Length).SequenceEqual(used.Payload));
        });
        raid.RunTo(beacon.LandsAt + 0.5);
        Assert.All(players, player => Assert.Single(player.Sent, bunch => bunch.Channel == channel && bunch.CloseReason == Bunches.Destroyed));
    }

    private static EmperorBeaconDefinition Definition()
    {
        Assert.SkipWhen(TestGameData.Data.Items.EmperorBeacons.IsEmpty, "The game data has no Emperor Beacons.");
        return TestGameData.Data.Items.EmperorBeacons[0];
    }

    // A raider with two beacons on the belt who has one in hand.
    private static Ready Prepare()
    {
        EmperorBeaconDefinition beacon = Definition();
        RaidInventory inventory = new(TestGameData.Items,
            HealingItemUseTests.AddBeltItem(WeaponTests.WithWeapons(), 0, TestGameData.Data.Items.ByTechnicalName[beacon.TechnicalName].AssetId, 2));
        ContainerItem?[] slots = [.. inventory.Containers[inventory.Loadout].Items];
        Guid id = inventory.Containers[inventory.Belt].Items[0]!.Id;
        Ready ready = new(beacon, inventory, new RaidWeapons(inventory, TestGameData.Data), id, new Dictionary<Guid, ulong>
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

    // Eyes 160 cm above an open floor, which look 45 degrees down.
    private static MinePlacing Looking(params Vector3D[] beacons)
    {
        CollisionWorld open = DeployPlacementTests.World(DeployPlacementTests.Ground());
        return new MinePlacing(open, new CameraView(new Vector3D(0, 0, 160), new Rotator(-45, 0, 0)), () => [], World, beacons);
    }

    private sealed record Ready(EmperorBeaconDefinition Beacon, RaidInventory Inventory, RaidWeapons Weapons, Guid Id, Dictionary<Guid, ulong> Objects)
    {
        internal long Left => Inventory.Containers[Inventory.Belt].Items.FirstOrDefault(item => item?.Id == Id)?.Amount ?? 0;

        internal void Apply(uint frame, ulong flags, MinePlacing? placing) => Weapons.Apply(new WeaponInput(frame, flags, Held, 1), Objects, placing: placing);

        // No beacon was set down: the stack is whole and the use was cancelled.
        internal void AssertKept()
        {
            Assert.Empty(Weapons.TakePlacedBeacons());
            Assert.Equal(2, Left);
            Assert.Equal(new ItemUseState(Id, false, ItemEndUseReason.Cancelled) { PutsDown = true }, Weapons.UseState);
        }
    }
}
