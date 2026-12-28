using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all eight extracted weapon mod definitions from <c>next-batch-weapon-mods-5.json</c> and explicit nulls.</summary>
public sealed class ExtractedStockGripModsTests
{
    [Fact]
    public void All_contains_eight_distinct_mods_with_absent_fields_explicitly_null()
    {
        Assert.Equal(8, ExtractedStockGripMods.All.Length);
        Assert.Equal(8, ExtractedStockGripMods.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedStockGripMods.All.Select(item => item.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedStockGripMods.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedStockGripMods.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedStockGripMods.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedStockGripMods.All, item =>
        {
            Assert.Equal(8, item.ItemCategory);
            Assert.Equal(1, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.True(item.HasGeneratedBakedModifiers);
            Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], item.StaticLootAvoidGroups);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.BlueprintCdoReadComplete);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.NotEmpty(item.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void Lightweight_and_padded_stocks_match_extracted_modifiers()
    {
        ExtractedStockGripModDefinition lightweight = ExtractedStockGripMods.StockLightweight01;
        Assert.Equal(0.25, lightweight.Weight);
        Assert.Equal(-10, lightweight.VisualStatStabilityAdd);
        Assert.Equal(10, lightweight.VisualStatAgilityAdd);
        Assert.Null(lightweight.HorizontalRecoilAddMultiply);
        Assert.Equal(1.5, lightweight.VerticalRecoilAddMultiply);
        Assert.Equal(1.5, lightweight.RecoilRecoveryTimeAddMultiply);
        Assert.Null(lightweight.DispersionRecoverySpeedAddMultiply);
        Assert.Null(lightweight.FireDispersionGainAddMultiply);
        Assert.Equal(3, lightweight.ZoomSpeedAddMultiply);
        Assert.Equal(0.7, lightweight.EquipTimeAddMultiply);
        Assert.Equal(0.7, lightweight.UnequipTimeAddMultiply);
        Assert.Equal(1639168, lightweight.BakedModifiersBitMask);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], lightweight.DropTags);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Stock"], lightweight.InventoryItemTypeTags);
        Assert.Null(lightweight.CanDrop);

        ExtractedStockGripModDefinition padded = ExtractedStockGripMods.StockPadded01;
        Assert.Equal(0.5, padded.Weight);
        Assert.Equal(10, padded.VisualStatStabilityAdd);
        Assert.Equal(-10, padded.VisualStatAgilityAdd);
        Assert.Equal(0.85, padded.HorizontalRecoilAddMultiply);
        Assert.Equal(0.85, padded.VerticalRecoilAddMultiply);
        Assert.Null(padded.RecoilRecoveryTimeAddMultiply);
        Assert.Null(padded.DispersionRecoverySpeedAddMultiply);
        Assert.Equal(0.8, padded.FireDispersionGainAddMultiply);
        Assert.Equal(0.7, padded.ZoomSpeedAddMultiply);
        Assert.Equal(1.2, padded.EquipTimeAddMultiply);
        Assert.Equal(1.2, padded.UnequipTimeAddMultiply);
        Assert.Equal(1646976, padded.BakedModifiersBitMask);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], padded.DropTags);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Stock"], padded.InventoryItemTypeTags);
        Assert.Null(padded.CanDrop);
    }

    [Fact]
    public void Stable_stocks_match_extracted_recovery_and_agility_modifiers()
    {
        ExtractedStockGripModDefinition[] stocks =
        [
            ExtractedStockGripMods.StockStable01,
            ExtractedStockGripMods.StockStable02,
            ExtractedStockGripMods.StockStable03,
        ];

        Assert.Equal([0.25, 0.5, 0.75], stocks.Select(item => item.Weight));
        Assert.Equal([4, 6, 9], stocks.Select(item => item.VisualStatAgilityAdd));
        Assert.Equal([0.8, 0.65, 0.5], stocks.Select(item => item.RecoilRecoveryTimeAddMultiply));
        Assert.Equal([0.8, 0.65, 0.5], stocks.Select(item => item.DispersionRecoverySpeedAddMultiply));
        Assert.Equal([null, null, 1.2], stocks.Select(item => item.EquipTimeAddMultiply));
        Assert.Equal([null, null, 1.2], stocks.Select(item => item.UnequipTimeAddMultiply));
        Assert.Equal([2560, 2560, 1575424], stocks.Select(item => item.BakedModifiersBitMask));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], stocks.Select(item => item.DropTags[0]));

        Assert.All(stocks, item =>
        {
            Assert.Equal(-34, item.VisualizedAssetImport);
            Assert.Equal(-30, item.ModSlotAssetImport);
            Assert.Null(item.SlotAssetImport);
            Assert.Equal(-19, item.ItemDataAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.Stock"], item.InventoryItemTypeTags);
            Assert.Null(item.CanDrop);
            Assert.Null(item.ProjectilesPerShot);
            Assert.Empty(item.MultiShotDispersion);
            Assert.Null(item.VisualStatStabilityAdd);
            Assert.Null(item.HorizontalRecoilAddMultiply);
            Assert.Null(item.VerticalRecoilAddMultiply);
            Assert.Null(item.FireDispersionGainAddMultiply);
            Assert.Null(item.ZoomSpeedAddMultiply);
        });
    }

    [Fact]
    public void Tech_projectile_splitter_matches_extracted_properties_and_explicit_nulls()
    {
        ExtractedStockGripModDefinition splitter = ExtractedStockGripMods.TechProjectileSplitter;

        Assert.Equal(0.5, splitter.Weight);
        Assert.False(splitter.CanDrop);
        Assert.Equal(3, splitter.ProjectilesPerShot);
        Assert.Equal(
        [
            new MultiShotDispersionEntry(0.9, 0.8, false, 3),
            new MultiShotDispersionEntry(0, 0, false, 1),
        ],
        splitter.MultiShotDispersion);
        Assert.Equal(-31, splitter.VisualizedAssetImport);
        Assert.Equal(-28, splitter.SlotAssetImport);
        Assert.Equal(-18, splitter.ModSlotAssetImport);
        Assert.Equal(-16, splitter.ItemDataAssetImport);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Tech.HandCannon"], splitter.InventoryItemTypeTags);
        Assert.Empty(splitter.DropTags);
        Assert.Null(splitter.VisualStatStabilityAdd);
        Assert.Null(splitter.VisualStatAgilityAdd);
        Assert.Null(splitter.BakedModifiersBitMask);
        Assert.Null(splitter.HorizontalRecoilAddMultiply);
        Assert.Null(splitter.VerticalRecoilAddMultiply);
        Assert.Null(splitter.RecoilRecoveryTimeAddMultiply);
        Assert.Null(splitter.DispersionRecoverySpeedAddMultiply);
        Assert.Null(splitter.FireDispersionGainAddMultiply);
        Assert.Null(splitter.ZoomSpeedAddMultiply);
        Assert.Null(splitter.EquipTimeAddMultiply);
        Assert.Null(splitter.UnequipTimeAddMultiply);
    }

    [Fact]
    public void Angled_grips_match_extracted_recoil_and_stability_modifiers()
    {
        ExtractedStockGripModDefinition[] grips =
        [
            ExtractedStockGripMods.UnderBarrelAngledGrip01,
            ExtractedStockGripMods.UnderBarrelAngledGrip02,
        ];

        Assert.Equal([0.25, 0.5], grips.Select(item => item.Weight));
        Assert.Equal([4, 6], grips.Select(item => item.VisualStatStabilityAdd));
        Assert.Equal([0.8, 0.7], grips.Select(item => item.HorizontalRecoilAddMultiply));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid"], grips.Select(item => item.DropTags[0]));

        Assert.All(grips, item =>
        {
            Assert.Equal(128, item.BakedModifiersBitMask);
            Assert.Equal(-26, item.VisualizedAssetImport);
            Assert.Null(item.ModSlotAssetImport);
            Assert.Null(item.SlotAssetImport);
            Assert.Null(item.ItemDataAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.UnderBarrel"], item.InventoryItemTypeTags);
            Assert.Null(item.CanDrop);
            Assert.Null(item.ProjectilesPerShot);
            Assert.Empty(item.MultiShotDispersion);
            Assert.Null(item.VisualStatAgilityAdd);
            Assert.Null(item.VerticalRecoilAddMultiply);
            Assert.Null(item.RecoilRecoveryTimeAddMultiply);
            Assert.Null(item.DispersionRecoverySpeedAddMultiply);
            Assert.Null(item.FireDispersionGainAddMultiply);
            Assert.Null(item.ZoomSpeedAddMultiply);
            Assert.Null(item.EquipTimeAddMultiply);
            Assert.Null(item.UnequipTimeAddMultiply);
        });
    }
}
