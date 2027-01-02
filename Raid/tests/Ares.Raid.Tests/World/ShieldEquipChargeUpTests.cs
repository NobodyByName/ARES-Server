using System.Globalization;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Healing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>Mid-raid shield equip charge-up rules (issue #976).</summary>
public sealed class ShieldEquipChargeUpTests
{
    private const double Precision = 1e-6;
    private const double FrameRate = 60.0;
    private const string LightShieldClass = "/Game/Pioneer/Items/Armor/LightBody/BP_Item_Armor_LightBody.BP_Item_Armor_LightBody_C";

    private static readonly ShieldChargeUp s_chargeUp = new(ArmorPerSecond: 4.0, ReceivePeriod: 0.25, InitialExtraDelay: 0.5);

    private static readonly ShieldDefinition s_lightShield = new(
        LightShieldClass,
        40,
        0.4,
        0.2,
        [ArmorZone.Body, ArmorZone.Head, ArmorZone.Legs],
        s_chargeUp,
        1.0,
        1.0);

    private static (RaidInventory Inventory, PlayerVitals Vitals, PlayerHealing Healing, int BackpackSlot, ShieldChargeUp Config, HealingItemDefinition Recharger) Setup(bool startEquipped)
    {
        GameDataSet data = TestGameData.Data;
        RaidItems items = TestGameData.Items;
        ItemDefinition shieldDef = data.Items.ByTechnicalName[GameNames.Items.LightShield];
        ShieldChargeUp config = data.Items.ShieldsByClass[shieldDef.ItemClass].EquipChargeUp;
        HealingItemDefinition recharger = data.Items.HealingItems.First(item => item is { Kind: HealingEffectKind.Shield, OverTime: false });
        RaidInventory inventory;
        int backpackSlot = 0;

        if (startEquipped)
        {
            PlayerLoadout loadout = BuildLoadoutWithShield(items, shieldDef.AssetId);
            inventory = new RaidInventory(items, loadout);
        }
        else
        {
            inventory = new RaidInventory(items, new PlayerLoadout(43, 0, []));
            ContainerItem shield = new(checked((ushort)shieldDef.UsableIndex), Guid.NewGuid(), 1, 1.0);
            Assert.Equal(1, inventory.PickUp(shield));
            IReadOnlyList<ContainerItem?> backpack = inventory.Containers[inventory.Backpack].Items;
            backpackSlot = Enumerable.Range(0, backpack.Count).First(i => backpack[i]?.Id == shield.Id);
        }

        PlayerVitals vitals = new(
            new PlayerBaseVitals(100, 100),
            new PlayerDamageRules(Lethal: true, HealthFloor: 0, DamageMultiplier: 1, HeadTop: 0.2, LegsBottom: 0.3),
            inventory);
        PlayerHealingLog log = new();
        PlayerHealing healing = new(43, vitals, data.Items, log);
        return (inventory, vitals, healing, backpackSlot, config, recharger);
    }

    private static PlayerLoadout BuildLoadoutWithShield(RaidItems items, long shieldAssetId)
    {
        IReadOnlyDictionary<long, ItemDescription> definitions = items.Definitions.ByAsset;
        List<InventoryItem> list = [];
        int seq = 1;

        Create(items.Definitions.FrameSlotAssetId);
        InventoryItem shieldBranch = list.Single(item => items.Definitions.StandardBranch(item.GameAssetId) == items.LoadoutBranches.Shield);
        int slotIdx = list.FindIndex(item => item.InstanceId == shieldBranch.Slots[0]);
        string shieldId = Guid.NewGuid().ToString("D");
        list[slotIdx] = list[slotIdx] with { Slots = [shieldId] };
        list.Add(new InventoryItem(shieldId, shieldAssetId, 1, [], 100, 100, "", "shield", 0));
        return new PlayerLoadout(43, 0, [.. list]);

        string Create(long asset)
        {
            string id = (seq++).ToString("x8", CultureInfo.InvariantCulture) + "-0000-0000-0000-000000000000";
            IReadOnlyList<string> children = definitions[asset].SlotConfig switch
            {
                SingleItemSlot { DefaultSlotAssetId: not 0 } single => [Create(asset == items.Definitions.FrameSlotAssetId ? items.Definitions.FrameAssetId(null) : single.DefaultSlotAssetId)],
                StructuralItemSlots structure => [.. structure.SlotAssetIds.Select(Create)],
                ItemSlotArray array => [.. Enumerable.Range(0, (int)array.NumberOfSlots).Select(_ => Create(array.SlotAssetId))],
                _ => [],
            };
            list.Add(new InventoryItem(id, asset, 1, children, 0, 0, "", "v1", 0));
            return id;
        }
    }

    private static uint Frames(double seconds) => (uint)Math.Ceiling(seconds * FrameRate);

    [Fact]
    public void StartShieldChargeUp_targets_stored_charge_not_full_capacity()
    {
        ShieldRepair partial = HealingRules.StartShieldChargeUp(s_lightShield, 0, 12);
        Assert.Equal(12, partial.TargetValue, Precision);
        Assert.Equal(12, partial.Steps);
        Assert.Equal(12, partial.Total, Precision);

        ShieldRepair full = HealingRules.StartShieldChargeUp(s_lightShield, 0, 40);
        Assert.Equal(40, full.TargetValue, Precision);
        Assert.Equal(40, full.Steps);
        Assert.Equal(40, full.Total, Precision);

        ShieldRepair none = HealingRules.StartShieldChargeUp(s_lightShield, 12, 12);
        Assert.Equal(0, none.Steps);
        Assert.Equal(0, none.Total, Precision);
    }

    [Fact]
    public void WorldState_encodes_EquipChargeUpState_start_and_end()
    {
        DateTime startedAt = new(2027, 1, 2, 12, 0, 0, DateTimeKind.Utc);
        ShieldRepairShown shown = new(12.0, startedAt, 1_000_006, 0.0, 40.0);

        Dictionary<string, object?> start = WorldState.HealingHealthValues(
            healOverTimeTarget: null,
            repair: null,
            before: null,
            repairEnded: false,
            chargeUp: shown,
            chargeUpBefore: null,
            chargeUpEnded: false);

        Assert.Equal(true, start[$"{PropertyNames.EquipChargeUpState}.{PropertyNames.IsActive}"]);
        Assert.Equal(12.0, (double)start[$"{PropertyNames.EquipChargeUpState}.{PropertyNames.ArmorHealTargetValue}"]!, Precision);
        Assert.Equal(startedAt, start[$"{PropertyNames.EquipChargeUpState}.{PropertyNames.StartDateTime}"]);

        Dictionary<string, object?> end = WorldState.HealingHealthValues(
            healOverTimeTarget: null,
            repair: null,
            before: null,
            repairEnded: false,
            chargeUp: null,
            chargeUpBefore: shown,
            chargeUpEnded: true);

        Assert.Equal(false, end[$"{PropertyNames.EquipChargeUpState}.{PropertyNames.IsActive}"]);
    }

    [RealDataFact]
    public void Shield_worn_at_raid_start_is_full_from_the_first_moment()
    {
        (_, PlayerVitals vitals, PlayerHealing healing, _, _, _) = Setup(startEquipped: true);

        Assert.Equal(40, vitals.Shield.Health, Precision);
        Assert.Equal(40, vitals.StoredShieldHealth, Precision);

        healing.Advance(1);
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(40, vitals.Shield.Health, Precision);
    }

    [RealDataFact]
    public void Full_shield_equipped_mid_raid_starts_at_zero_and_climbs_to_max()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, int slot, ShieldChargeUp config, _) = Setup(startEquipped: false);
        healing.Advance(1);

        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, slot, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        Assert.Equal(0, vitals.Shield.Health, Precision);
        Assert.Equal(40, vitals.StoredShieldHealth, Precision);

        healing.Advance(2);
        Assert.NotNull(healing.EquipChargeUp);
        Assert.Equal(40, healing.EquipChargeUp!.ChargeUp.TargetValue, Precision);

        // Halfway through: active charge is between 0 and 40, stored charge remains 40.
        double halfTime = 20.0 / config.ArmorPerSecond;
        healing.Advance(2 + Frames(config.InitialExtraDelay + halfTime));
        Assert.InRange(vitals.Shield.Health, 15, 25);
        Assert.Equal(40, vitals.StoredShieldHealth, Precision);

        // After full duration: active charge reaches 40 and charge-up ends.
        double fullTime = 40.0 / config.ArmorPerSecond;
        healing.Advance(2 + Frames(config.InitialExtraDelay + fullTime + 1.0));
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(40, vitals.Shield.Health, Precision);
    }

    [RealDataFact]
    public void Partial_shield_taken_off_at_12_and_re_equipped_starts_at_zero_and_stops_at_12()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, _, ShieldChargeUp config, _) = Setup(startEquipped: true);
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);

        // Take off to backpack slot 0.
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 0)));
        healing.Advance(2);
        Assert.Null(vitals.ShieldItem);

        // Put back on: active charge starts at 0, stored charge is 12.
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, 0, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        Assert.Equal(0, vitals.Shield.Health, Precision);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);

        healing.Advance(3);
        Assert.NotNull(healing.EquipChargeUp);
        Assert.Equal(12, healing.EquipChargeUp!.ChargeUp.TargetValue, Precision);

        // Advance well past full-shield charge time: must stop at 12, never 40.
        double fullTime = 40.0 / config.ArmorPerSecond;
        healing.Advance(3 + Frames(config.InitialExtraDelay + fullTime + 2.0));
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(12, vitals.Shield.Health, Precision);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);
    }

    [RealDataFact]
    public void Unequipping_halfway_through_charge_up_preserves_stored_charge()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, _, ShieldChargeUp config, _) = Setup(startEquipped: true);
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);

        // Unequip and re-equip to start charging from 0 -> 12.
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 0)));
        healing.Advance(2);
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, 0, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        healing.Advance(3);

        // Charge halfway (~6) then unequip.
        uint mid = 3 + Frames(config.InitialExtraDelay + (6.0 / config.ArmorPerSecond));
        healing.Advance(mid);
        Assert.InRange(vitals.Shield.Health, 4, 8);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);

        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 0)));
        healing.Advance(mid + 1);
        Assert.Null(healing.EquipChargeUp);

        // Re-equip again: must start at 0 and still climb all the way to 12.
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, 0, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        Assert.Equal(0, vitals.Shield.Health, Precision);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);

        healing.Advance(mid + 2);
        healing.Advance(mid + 2 + Frames(config.InitialExtraDelay + (12.0 / config.ArmorPerSecond) + 1.0));
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(12, vitals.Shield.Health, Precision);
    }

    [RealDataFact]
    public void Hit_during_charge_up_sets_stored_to_remaining_and_recharger_adds_to_both()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, int slot, ShieldChargeUp config, HealingItemDefinition recharger) = Setup(startEquipped: false);
        healing.Advance(1);

        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, slot, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        healing.Advance(2);

        // Climb to ~12 active (stored still 40).
        uint at12 = 2 + Frames(config.InitialExtraDelay + (12.0 / config.ArmorPerSecond));
        healing.Advance(at12);
        double activeBeforeHit = vitals.Shield.Health;
        Assert.InRange(activeBeforeHit, 10, 14);
        Assert.Equal(40, vitals.StoredShieldHealth, Precision);

        // Take a hit that drains 5 from active charge -> stored charge drops to remaining active charge.
        double remaining = activeBeforeHit - 5;
        Assert.True(vitals.SetShieldHealth(remaining));
        Assert.Equal(remaining, vitals.Shield.Health, Precision);
        Assert.Equal(remaining, vitals.StoredShieldHealth, Precision);

        // Applying an instant shield recharger adds to both active and stored charge.
        double expected = Math.Min(40, remaining + recharger.Amount);
        healing.Receive(recharger, 43, 0, DateTime.UtcNow);
        Assert.Equal(expected, vitals.Shield.Health, Precision);
        Assert.Equal(expected, vitals.StoredShieldHealth, Precision);
    }
}
