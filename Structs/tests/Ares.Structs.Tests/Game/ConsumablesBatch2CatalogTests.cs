using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ConsumablesBatch2CatalogTests
{
    [Fact]
    public void All_contains_the_ten_unique_extracted_consumables()
    {
        Assert.Equal(10, ConsumablesBatch2Catalog.All.Length);
        Assert.Equal(10, ConsumablesBatch2Catalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, ConsumablesBatch2Catalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        foreach (ConsumableBatch2Entry e in ConsumablesBatch2Catalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemActorClass, StringComparison.Ordinal);
            Assert.Equal(2, e.ItemCategory);
            Assert.True(e.ConsumedOnUse);
            Assert.True(e.ConsumedOnUseSecondary);
            Assert.Contains("Online.Release.Base", e.Tags);
            Assert.NotEmpty(e.DropTags);
        }
    }

    [Fact]
    public void Bandages_and_health_pack_match_extracted_values()
    {
        ConsumableBatch2Entry small = ConsumablesBatch2Catalog.BandageSmall;
        Assert.Equal("Bandage_01", small.AssetKey);
        Assert.Equal(0.1, small.Weight);
        Assert.Equal(5, small.MaxStackCount);
        Assert.Equal(3, small.Purpose);
        Assert.Equal(0.2, small.EquipTimeSeconds);
        Assert.Equal(0.2, small.UnequipTimeSeconds);
        Assert.Equal(0.2, small.UnequipTimeToItemsSeconds);
        Assert.Equal(20.0, small.Healing);
        Assert.True(small.OverTime);
        Assert.Equal(10.0, small.DurationSeconds);
        Assert.Equal(1.5, small.HoldDurationSeconds);
        Assert.True(small.StabilizeOnDbno);
        Assert.Equal(15.0, small.DbnoEffectDurationSeconds);
        Assert.True(small.WalkOnPrimaryUse);
        Assert.True(small.BlockUseWhenBeingHealedOverTime);
        Assert.Null(small.ArmorToRepair);
        Assert.Empty(small.UndecodedEffectPaths);

        ConsumableBatch2Entry medium = ConsumablesBatch2Catalog.SterilizedBandageMedium;
        Assert.Equal("SterilizedBandage_01", medium.AssetKey);
        Assert.Equal(0.2, medium.Weight);
        Assert.Equal(3, medium.MaxStackCount);
        Assert.Equal(50.0, medium.Healing);
        Assert.True(medium.OverTime);
        Assert.Equal(10.0, medium.DurationSeconds);
        Assert.Equal(1.5, medium.HoldDurationSeconds);
        Assert.Equal(35.0, medium.DbnoEffectDurationSeconds);
        Assert.Empty(medium.UndecodedEffectPaths);

        ConsumableBatch2Entry improvised = ConsumablesBatch2Catalog.ImprovisedBandage;
        Assert.Equal("HealingHoT_Improvised", improvised.AssetKey);
        Assert.Equal(0.15, improvised.Weight);
        Assert.Equal(5, improvised.MaxStackCount);
        Assert.Equal(35.0, improvised.Healing);
        Assert.True(improvised.OverTime);
        Assert.Equal(10.0, improvised.DurationSeconds);
        Assert.Equal(1.5, improvised.HoldDurationSeconds);
        Assert.Equal(20.0, improvised.DbnoEffectDurationSeconds);
        Assert.Contains("UI.HUD.Throwable", improvised.DisplayTags);
        Assert.Empty(improvised.UndecodedEffectPaths);

        ConsumableBatch2Entry healthPack = ConsumablesBatch2Catalog.HealthPack;
        Assert.Equal("HealthPack_01", healthPack.AssetKey);
        Assert.Equal(0.4, healthPack.Weight);
        Assert.Equal(3, healthPack.MaxStackCount);
        Assert.Equal(50.0, healthPack.Healing);
        Assert.Null(healthPack.OverTime);
        Assert.Null(healthPack.DurationSeconds);
        Assert.Equal(4.0, healthPack.HoldDurationSeconds);
        Assert.True(healthPack.StabilizeOnDbno);
        Assert.Equal(35.0, healthPack.DbnoEffectDurationSeconds);
        Assert.True(healthPack.WalkOnPrimaryUse);
        Assert.Null(healthPack.BlockUseWhenBeingHealedOverTime);
        Assert.Empty(healthPack.UndecodedEffectPaths);
    }

    [Fact]
    public void Shield_packs_match_extracted_values()
    {
        ConsumableBatch2Entry armorPack = ConsumablesBatch2Catalog.ArmorPack;
        Assert.Equal("ArmorPack", armorPack.AssetKey);
        Assert.Equal(0.2, armorPack.Weight);
        Assert.Equal(5, armorPack.MaxStackCount);
        Assert.Equal(4, armorPack.Purpose);
        Assert.Null(armorPack.ArmorToRepair);
        Assert.Null(armorPack.RepairOverTime);
        Assert.Null(armorPack.RepairOverTimeConfig);
        Assert.Null(armorPack.HoldDurationSeconds);
        Assert.False(armorPack.StopWhenAtMax);
        Assert.Empty(armorPack.UndecodedEffectPaths);

        ConsumableBatch2Entry shieldHot = ConsumablesBatch2Catalog.ShieldOverTimePack;
        Assert.Equal("ShieldOverTimePack", shieldHot.AssetKey);
        Assert.Equal(0.15, shieldHot.Weight);
        Assert.Equal(5, shieldHot.MaxStackCount);
        Assert.Equal(4, shieldHot.Purpose);
        Assert.Equal(40.0, shieldHot.ArmorToRepair);
        Assert.True(shieldHot.RepairOverTime);
        Assert.NotNull(shieldHot.RepairOverTimeConfig);
        Assert.Equal(4.0, shieldHot.RepairOverTimeConfig.ArmorPerSecond);
        Assert.Equal(0.0, shieldHot.RepairOverTimeConfig.InitialExtraDelaySeconds);
        Assert.Equal(2.0, shieldHot.HoldDurationSeconds);
        Assert.False(shieldHot.StopWhenAtMax);
        Assert.Empty(shieldHot.UndecodedEffectPaths);
    }

    [Fact]
    public void Food_consumables_keep_undecoded_effects_explicitly_null_and_tracked()
    {
        ConsumableBatch2Entry[] foods =
        [
            ConsumablesBatch2Catalog.Apricot,
            ConsumablesBatch2Catalog.Lemon,
            ConsumablesBatch2Catalog.Olives,
            ConsumablesBatch2Catalog.PricklyPear,
        ];

        Assert.All(foods, food =>
        {
            Assert.Equal(0.2, food.Weight);
            Assert.Equal(10, food.MaxStackCount);
            Assert.Null(food.Purpose);
            Assert.Null(food.EquipTimeSeconds);
            Assert.Null(food.UnequipTimeSeconds);
            Assert.Null(food.UnequipTimeToItemsSeconds);
            Assert.Null(food.Healing);
            Assert.Null(food.ArmorToRepair);
            Assert.Equal(1.0, food.HoldDurationSeconds);
            Assert.True(food.BlockUseWhileStaminaRegenBlocked);
            Assert.Contains("UI.HUD.Throwable", food.DisplayTags);
            string undecoded = Assert.Single(food.UndecodedEffectPaths);
            Assert.Contains("/GE_Consumable_", undecoded, StringComparison.Ordinal);
        });
    }
}
