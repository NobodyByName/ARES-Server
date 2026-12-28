using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch 3 ascended firearm definitions and explicit nulls for absent/unresolved fields.</summary>
public sealed class AscendedFirearmsBatch3CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_firearms_with_shared_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(10, AscendedFirearmsBatch3Catalog.All.Length);
        Assert.Equal(10, AscendedFirearmsBatch3Catalog.All.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch3Catalog.All.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch3Catalog.All.Select(e => e.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(AscendedFirearmsBatch3Catalog.All, entry =>
        {
            Assert.Equal(1, entry.ItemCategory);
            Assert.Equal(8, entry.Purpose);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.True(entry.IsUpgradedVariation);
            Assert.True(entry.EnablesPrediction);
            Assert.True(entry.EnablesZoom);
            Assert.Equal(0.25, entry.UnequipTimeToItems);
            Assert.Equal(["Item.Classification.Rifle"], entry.Classifications);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], entry.InventoryItemTypeTags);
            Assert.Null(entry.DropTags);
            Assert.Null(entry.MaxStackCount);
            Assert.Null(entry.PickupEffectsPath);
            Assert.Null(entry.DropEffectsPath);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.ItemAnimationContainerPath);
            Assert.Null(entry.SkinSlotPath);
        });
    }

    [Fact]
    public void Aphelion_variants_match_extracted_properties()
    {
        AscendedFirearmsBatch3Entry[] aphelion =
        [
            AscendedFirearmsBatch3Catalog.AphelionChargedBurstIncendiaryRounds,
            AscendedFirearmsBatch3Catalog.AphelionChargedBurstIncreasedBurst,
            AscendedFirearmsBatch3Catalog.AphelionChargedBurstIncreasedBurstIncendiaryRounds,
            AscendedFirearmsBatch3Catalog.AphelionIncendiaryRounds,
        ];

        Assert.All(aphelion, entry =>
        {
            Assert.Equal(10, entry.Weight);
            Assert.Equal(1.1, entry.EquipTime);
            Assert.Equal(0.6, entry.UnequipTime);
            Assert.Null(entry.BaseQualityLevel);
            Assert.False(entry.CanDrop);
            Assert.Equal(-10, entry.SkinSlotImportIndex);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Aphelion", entry.DialogueObjectTag);
            Assert.Equal(["Item.Flag.Upgraded", "Online.Release.2.0", "ItemSkin.ItemType.SkinnableItem", "ItemSkin.SkinnableItem.BattleRifleEnergyBurst01"], entry.Tags);
        });

        Assert.Equal(303, AscendedFirearmsBatch3Catalog.AphelionIncendiaryRounds.SerialSize);
        Assert.Equal(3, AscendedFirearmsBatch3Catalog.AphelionIncendiaryRounds.QuestTags.Length);
        Assert.Equal(4, AscendedFirearmsBatch3Catalog.AphelionChargedBurstIncendiaryRounds.QuestTags.Length);
    }

    [Fact]
    public void Renegade_and_anvil_variants_match_extracted_properties()
    {
        AscendedFirearmsBatch3Entry renegade = AscendedFirearmsBatch3Catalog.RenegadeAscended;
        Assert.Equal(10, renegade.Weight);
        Assert.Equal(3, renegade.BaseQualityLevel);
        Assert.Null(renegade.CanDrop);
        Assert.Equal(-10, renegade.SkinSlotImportIndex);
        Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], renegade.DisplayTags);

        AscendedFirearmsBatch3Entry scoped = AscendedFirearmsBatch3Catalog.RenegadeScoped;
        Assert.Equal(282, scoped.SerialSize);
        Assert.Null(scoped.CanDrop);
        Assert.Null(scoped.SkinSlotImportIndex);
        Assert.Equal(-6, scoped.PickupEffectsImportIndex);
        Assert.Equal(-5, scoped.DropEffectsImportIndex);
        Assert.Equal(-15, scoped.PersistenceDataAssetImportIndex);
        Assert.Equal(-18, scoped.ItemAnimationContainerImportIndex);
        Assert.Equal(["UI.Crosshair.Scope.Sniper.Renegade"], scoped.DisplayTags);
        Assert.Equal(["Item.Flag.Upgraded", "Online.Release.2.0"], scoped.Tags);
        Assert.Null(AscendedFirearmsBatch3Catalog.RenegadeMoreReloadScoped.SkinSlotImportIndex);

        AscendedFirearmsBatch3Entry anvil = AscendedFirearmsBatch3Catalog.AnvilAscended;
        Assert.Equal(5, anvil.Weight);
        Assert.Equal(0.65, anvil.EquipTime);
        Assert.Equal(0.4, anvil.UnequipTime);
        Assert.Equal(3, anvil.BaseQualityLevel);
        Assert.Null(anvil.CanDrop);
        Assert.Equal(-10, anvil.SkinSlotImportIndex);
        Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], anvil.DisplayTags);
        Assert.Equal(["UI.Crosshair.Firearm.SMG"], AscendedFirearmsBatch3Catalog.AnvilProjectileSplitter.DisplayTags);
    }
}
