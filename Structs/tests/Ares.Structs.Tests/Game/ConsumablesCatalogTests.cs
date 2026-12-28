using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ConsumablesCatalogTests
{
    [Fact]
    public void All_contains_the_six_unique_extracted_consumables()
    {
        Assert.Equal(6, ConsumablesCatalog.All.Count);
        Assert.Equal(6, ConsumablesCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ConsumablesCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());
        foreach (ConsumableCatalogEntry entry in ConsumablesCatalog.All)
        {
            Assert.StartsWith("/Game/Pioneer/Items/", entry.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", entry.ItemClass, StringComparison.Ordinal);
            Assert.EndsWith("_C", entry.ItemActorClass, StringComparison.Ordinal);
            Assert.NotNull(entry.ReleaseTag);
            Assert.NotNull(entry.DropTags);
            Assert.NotNull(entry.DisplayTags);
            Assert.NotNull(entry.UndecodedEffectPaths);
        }
    }

    [Fact]
    public void AdrenalinShot_matches_extracted_values()
    {
        ConsumableCatalogEntry item = ConsumablesCatalog.AdrenalinShot;
        Assert.Equal("AdrenalinShot", item.AssetKey);
        Assert.Equal(0.2, item.Weight);
        Assert.Equal(5, item.MaxStackCount);
        Assert.Equal(0.2, item.EquipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeSeconds);
        Assert.Equal(0.2, item.UnequipTimeToItemsSeconds);
        Assert.Equal(1.0, item.HoldDurationSeconds);
        Assert.Null(item.DurabilityConsumedPerSecond);
        Assert.Null(item.CanDrop);
        Assert.True(item.ConsumedOnUse);
        Assert.True(item.ConsumedOnUseSecondary);
        Assert.Null(item.DestroyWhenConsumed);
        Assert.Null(item.NonTransferable);
        Assert.False(item.StopWhenAtMax);
        Assert.True(item.BlockUseWhileStaminaRegenBlocked);
        Assert.Equal("Online.Release.Base", item.ReleaseTag);
        Assert.Contains("Item.Drop.Type.Consumable.Healing.Stamina", item.DropTags);
        Assert.Empty(item.UndecodedEffectPaths);

        Assert.NotNull(item.Effects);
        Assert.Equal(2, item.Effects.Count);
        ConsumableEffectDefinition initial = item.Effects[0];
        Assert.EndsWith("GE_AdrenalinShot_InitialRegen_C", initial.EffectClass, StringComparison.Ordinal);
        Assert.Equal("Instant", initial.DurationPolicy);
        Assert.Null(initial.DurationSeconds);
        Assert.Equal(0.1, initial.PeriodSeconds);
        Assert.True(initial.ExecutePeriodicOnApplication);
        Assert.Equal("Stamina", initial.Attribute);
        Assert.Equal("AddBase", initial.Operation);
        Assert.Equal(150.0, initial.Coefficient);

        ConsumableEffectDefinition regen = item.Effects[1];
        Assert.EndsWith("GE_AdrenalinShot_C", regen.EffectClass, StringComparison.Ordinal);
        Assert.Equal("HasDuration", regen.DurationPolicy);
        Assert.Equal(10.0, regen.DurationSeconds);
        Assert.Equal(0.1, regen.PeriodSeconds);
        Assert.True(regen.ExecutePeriodicOnApplication);
        Assert.Equal("Stamina", regen.Attribute);
        Assert.Equal("AddBase", regen.Operation);
        Assert.Equal(0.5, regen.Coefficient);
    }

    [Fact]
    public void AgaveJuice_and_FruitMix_keep_undecoded_effects_explicitly_null()
    {
        ConsumableCatalogEntry agave = ConsumablesCatalog.AgaveJuice;
        Assert.Equal("AgaveJuice", agave.AssetKey);
        Assert.Equal(0.2, agave.Weight);
        Assert.Equal(5, agave.MaxStackCount);
        Assert.Null(agave.HoldDurationSeconds);
        Assert.False(agave.CanDrop);
        Assert.True(agave.BlockUseWhileStaminaRegenBlocked);
        Assert.NotNull(agave.Effects);
        ConsumableEffectDefinition agaveStamina = Assert.Single(agave.Effects);
        Assert.Equal(12.5, agaveStamina.DurationSeconds);
        Assert.Equal(0.2, agaveStamina.PeriodSeconds);
        Assert.Equal(0.8, agaveStamina.Coefficient);
        Assert.Equal(["/Game/Pioneer/Items/Consumables/AgaveJuice/GE_Consumable_AgaveJuice"], agave.UndecodedEffectPaths);

        ConsumableCatalogEntry fruit = ConsumablesCatalog.FruitMix;
        Assert.Equal("FruitMix", fruit.AssetKey);
        Assert.Equal(0.3, fruit.Weight);
        Assert.Equal(5, fruit.MaxStackCount);
        Assert.Null(fruit.HoldDurationSeconds);
        Assert.False(fruit.CanDrop);
        Assert.Null(fruit.Effects);
        Assert.Equal(["/Game/Pioneer/Items/Consumables/FruitMix/GE_Consumable_FruitMix"], fruit.UndecodedEffectPaths);
    }

    [Fact]
    public void VitaSpray_Defibrillator_and_IntegratedDefibrillator_match_extracted_values()
    {
        ConsumableCatalogEntry spray = ConsumablesCatalog.VitaSpray;
        Assert.Equal("VitaSpray_01", spray.AssetKey);
        Assert.Equal(1.0, spray.Weight);
        Assert.Null(spray.MaxStackCount);
        Assert.Equal(0.066, spray.DurabilityConsumedPerSecond);
        Assert.False(spray.DestroyWhenConsumed);
        Assert.Contains("UI.HUD.Durability", spray.DisplayTags);
        Assert.Null(spray.Effects);

        ConsumableCatalogEntry defib = ConsumablesCatalog.Defibrillator;
        Assert.Equal("Defib", defib.AssetKey);
        Assert.Equal(0.75, defib.Weight);
        Assert.Equal(3, defib.MaxStackCount);
        Assert.Equal(1.5, defib.HoldDurationSeconds);
        Assert.True(defib.ConsumedOnUse);
        Assert.True(defib.ConsumedOnUseSecondary);
        Assert.Null(defib.Effects);

        ConsumableCatalogEntry integrated = ConsumablesCatalog.IntegratedDefibrillator;
        Assert.Equal("IntegratedDefibrilator", integrated.AssetKey);
        Assert.Null(integrated.Weight);
        Assert.Null(integrated.MaxStackCount);
        Assert.Equal(1.5, integrated.HoldDurationSeconds);
        Assert.False(integrated.CanDrop);
        Assert.True(integrated.NonTransferable);
        Assert.Equal("Online.Release.1.13", integrated.ReleaseTag);
        Assert.Null(integrated.Effects);
    }
}
