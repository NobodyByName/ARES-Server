using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World.Healing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Replication;

namespace Ares.Raid.Tests.World;

/// <summary>Mid-raid shield equip charge-up rules (issue #976).</summary>
public sealed class ShieldEquipChargeUpTests
{
    private const double Precision = 1e-6;
    private const int BackpackSlot = 5;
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

    // A raider with a Light Shield, worn from the start or in the backpack at BackpackSlot; worn, that slot is free.
    private static (RaidInventory Inventory, PlayerVitals Vitals, PlayerHealing Healing, ShieldChargeUp Config, HealingItemDefinition Recharger) Setup(bool startEquipped)
    {
        GameDataSet data = TestGameData.Data;
        HealingItemDefinition recharger = data.Items.HealingItems.First(item => item is { Kind: HealingEffectKind.Shield, OverTime: false });
        RaidInventory inventory = new(TestGameData.Items, ShieldTests.WithShield(inBackpack: !startEquipped));
        PlayerVitals vitals = new(
            new PlayerBaseVitals(100, 100),
            new PlayerDamageRules(Lethal: true, HealthFloor: 0, DamageMultiplier: 1, HeadTop: 0.2, LegsBottom: 0.3),
            inventory);
        PlayerHealing healing = new(43, vitals, data.Items, new PlayerHealingLog());
        return (inventory, vitals, healing, data.Items.ShieldsByClass[LightShieldClass].EquipChargeUp, recharger);
    }

    private static void TakeOff(RaidInventory inventory) =>
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, BackpackSlot)));

    private static void PutOn(RaidInventory inventory) =>
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, BackpackSlot, inventory.Loadout, InventoryBlackboard.ArmorSlot)));

    private static uint Frames(double seconds) => (uint)Math.Ceiling(seconds / PawnBlackboard.TickSeconds);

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
        ShieldRepairShown shown = new(12.0, startedAt, 0, 0, 0);

        Dictionary<string, object?> start = WorldState.HealingHealthValues(
            healOverTimeTarget: null,
            repair: null,
            before: null,
            repairEnded: false,
            chargeUp: shown,
            chargeUpBefore: null,
            chargeUpEnded: false);

        Assert.Equal(3, start.Count);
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
        (_, PlayerVitals vitals, PlayerHealing healing, _, _) = Setup(startEquipped: true);

        Assert.Equal(40, vitals.Shield.Health, Precision);
        Assert.Equal(40, vitals.StoredShieldHealth, Precision);

        healing.Advance(1);
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(40, vitals.Shield.Health, Precision);
    }

    [RealDataFact]
    public void Full_shield_equipped_mid_raid_starts_at_zero_and_climbs_to_max()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, _) = Setup(startEquipped: false);
        healing.Advance(1);

        PutOn(inventory);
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
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, _) = Setup(startEquipped: true);
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);

        TakeOff(inventory);
        healing.Advance(2);
        Assert.Null(vitals.ShieldItem);

        // Put back on: active charge starts at 0, stored charge is 12.
        PutOn(inventory);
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
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, _) = Setup(startEquipped: true);
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);

        // Unequip and re-equip to start charging from 0 -> 12.
        TakeOff(inventory);
        healing.Advance(2);
        PutOn(inventory);
        healing.Advance(3);

        // Charge halfway (~6) then unequip.
        uint mid = 3 + Frames(config.InitialExtraDelay + (6.0 / config.ArmorPerSecond));
        healing.Advance(mid);
        Assert.InRange(vitals.Shield.Health, 4, 8);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);

        TakeOff(inventory);
        healing.Advance(mid + 1);
        Assert.Null(healing.EquipChargeUp);

        // Re-equip again: must start at 0 and still climb all the way to 12.
        PutOn(inventory);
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
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, HealingItemDefinition recharger) = Setup(startEquipped: false);
        healing.Advance(1);

        PutOn(inventory);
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

    [RealDataFact]
    public void Recharger_over_time_used_during_charge_up_adds_to_both_and_the_climb_goes_on()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, _) = Setup(startEquipped: true);
        HealingItemDefinition shipped = TestGameData.Data.Items.HealingItems
            .First(item => item is { Kind: HealingEffectKind.Shield, OverTime: true, RepairOverTime: not null });
        HealingItemDefinition recharger = shipped with { Amount = 10 };
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);
        TakeOff(inventory);
        healing.Advance(2);
        PutOn(inventory);
        healing.Advance(3);

        healing.Receive(recharger, 43, 3, DateTime.UtcNow);
        Assert.NotNull(healing.ShieldRepair);
        Assert.NotNull(healing.EquipChargeUp);

        // Both give everything they have: 12 from the climb and 10 from the recharger.
        healing.Advance(3 + Frames(config.InitialExtraDelay + (40.0 / config.ArmorPerSecond)));
        Assert.Null(healing.ShieldRepair);
        Assert.Null(healing.EquipChargeUp);
        Assert.Equal(22, vitals.Shield.Health, Precision);
        Assert.Equal(22, vitals.StoredShieldHealth, Precision);
    }

    [RealDataFact]
    public void Shield_taken_off_and_put_on_again_at_once_ends_the_recharger_and_climbs()
    {
        (RaidInventory inventory, PlayerVitals vitals, PlayerHealing healing, ShieldChargeUp config, _) = Setup(startEquipped: true);
        HealingItemDefinition recharger = TestGameData.Data.Items.HealingItems
            .First(item => item is { Kind: HealingEffectKind.Shield, OverTime: true, RepairOverTime: not null });
        Assert.True(vitals.SetShieldHealth(12));
        healing.Advance(1);
        healing.Receive(recharger, 43, 1, DateTime.UtcNow);
        Assert.NotNull(healing.ShieldRepair);

        TakeOff(inventory);
        PutOn(inventory);
        healing.Advance(2);
        Assert.Null(healing.ShieldRepair);
        Assert.NotNull(healing.EquipChargeUp);

        healing.Advance(2 + Frames(config.InitialExtraDelay + (40.0 / config.ArmorPerSecond)));
        Assert.Equal(12, vitals.Shield.Health, Precision);
        Assert.Equal(12, vitals.StoredShieldHealth, Precision);
    }
}
