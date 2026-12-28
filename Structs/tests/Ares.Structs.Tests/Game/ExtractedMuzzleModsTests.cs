using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all eight extracted weapon mod definitions from <c>next-batch-weapon-mods-3.json</c> and explicit nulls.</summary>
public sealed class ExtractedMuzzleModsTests
{
    [Fact]
    public void All_contains_eight_distinct_mods_with_absent_fields_explicitly_null()
    {
        Assert.Equal(8, ExtractedMuzzleMods.All.Length);
        Assert.Equal(8, ExtractedMuzzleMods.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedMuzzleMods.All.Select(item => item.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedMuzzleMods.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedMuzzleMods.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedMuzzleMods.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedMuzzleMods.All, item =>
        {
            Assert.Equal(8, item.ItemCategory);
            Assert.Equal(1, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.True(item.HasGeneratedBakedModifiers);
            Assert.Null(item.SlotAssetImport);
            Assert.Equal(-19, item.ItemDataAssetImport);
            Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], item.StaticLootAvoidGroups);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.BlueprintCdoReadComplete);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.NotEmpty(item.InventoryItemTypeTags);
            Assert.NotEmpty(item.DropTags);
            Assert.NotEmpty(item.Tags);
        });
    }

    [Fact]
    public void Shotgun_extended_magazine_03_matches_extracted_properties()
    {
        ExtractedMuzzleModDefinition mod = ExtractedMuzzleMods.MagazineShotgunExtended03;

        Assert.Equal(6, mod.ClipSizeAdd);
        Assert.Equal(16, mod.BakedModifiersBitMask);
        Assert.Equal(-31, mod.ModSlotAssetImport);
        Assert.Equal(0.75, mod.Weight);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.MagazineShotgun"], mod.InventoryItemTypeTags);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], mod.DropTags);
        Assert.Equal(["Online.Release.Base"], mod.Tags);
        Assert.Equal(["Mod.Visual.Mag.Shotgun.Auto"], mod.VisualOverrideTags);
        Assert.Null(mod.VisualizedAssetImport);
        Assert.Null(mod.VisualStatStabilityAdd);
        Assert.Null(mod.VisualStatRangeAdd);
        Assert.Null(mod.BurnRateAddMultiply);
        Assert.Null(mod.HorizontalRecoilAddMultiply);
        Assert.Null(mod.VerticalRecoilAddMultiply);
        Assert.Null(mod.FireDispersionMaxAddMultiply);
        Assert.Null(mod.FireDispersionGainAddMultiply);
        Assert.Null(mod.LaunchSpeedAddMultiply);
        Assert.Null(mod.FalloffDistanceAddMultiply);
    }

    [Fact]
    public void Muzzle_brakes_match_extracted_recoil_burn_rate_and_stability_modifiers()
    {
        ExtractedMuzzleModDefinition[] brakes =
        [
            ExtractedMuzzleMods.MuzzleBrake01,
            ExtractedMuzzleMods.MuzzleBrake02,
            ExtractedMuzzleMods.MuzzleBrake03,
        ];

        Assert.Equal([0.25, 0.5, 0.75], brakes.Select(item => item.Weight));
        Assert.Equal([4, 6, 8], brakes.Select(item => item.VisualStatStabilityAdd));
        Assert.Equal([0.85, 0.8, 0.75], brakes.Select(item => item.HorizontalRecoilAddMultiply));
        Assert.Equal([0.85, 0.8, 0.75], brakes.Select(item => item.VerticalRecoilAddMultiply));
        Assert.Equal([null, null, 1.2], brakes.Select(item => item.BurnRateAddMultiply));
        Assert.Equal([384, 384, 448], brakes.Select(item => item.BakedModifiersBitMask));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], brakes.Select(item => item.DropTags[0]));

        Assert.All(brakes, item =>
        {
            Assert.Equal(-30, item.ModSlotAssetImport);
            Assert.Equal(-34, item.VisualizedAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.Empty(item.VisualOverrideTags);
            Assert.Null(item.ClipSizeAdd);
            Assert.Null(item.VisualStatRangeAdd);
            Assert.Null(item.FireDispersionMaxAddMultiply);
            Assert.Null(item.FireDispersionGainAddMultiply);
            Assert.Null(item.LaunchSpeedAddMultiply);
            Assert.Null(item.FalloffDistanceAddMultiply);
        });
    }

    [Fact]
    public void Muzzle_compensators_match_extracted_dispersion_burn_rate_and_stability_modifiers()
    {
        ExtractedMuzzleModDefinition[] compensators =
        [
            ExtractedMuzzleMods.MuzzleCompensator01,
            ExtractedMuzzleMods.MuzzleCompensator02,
            ExtractedMuzzleMods.MuzzleCompensator03,
        ];

        Assert.Equal([0.25, 0.5, 0.75], compensators.Select(item => item.Weight));
        Assert.Equal([4, 6, 8], compensators.Select(item => item.VisualStatStabilityAdd));
        Assert.Equal([0.9, 0.8, 0.7], compensators.Select(item => item.FireDispersionMaxAddMultiply));
        Assert.Equal([0.8, 0.6, 0.39999998], compensators.Select(item => item.FireDispersionGainAddMultiply));
        Assert.Equal([null, null, 1.2], compensators.Select(item => item.BurnRateAddMultiply));
        Assert.Equal([12288, 12288, 12352], compensators.Select(item => item.BakedModifiersBitMask));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], compensators.Select(item => item.DropTags[0]));

        Assert.All(compensators, item =>
        {
            Assert.Equal(-30, item.ModSlotAssetImport);
            Assert.Equal(-34, item.VisualizedAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], item.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.Empty(item.VisualOverrideTags);
            Assert.Null(item.ClipSizeAdd);
            Assert.Null(item.VisualStatRangeAdd);
            Assert.Null(item.HorizontalRecoilAddMultiply);
            Assert.Null(item.VerticalRecoilAddMultiply);
            Assert.Null(item.LaunchSpeedAddMultiply);
            Assert.Null(item.FalloffDistanceAddMultiply);
        });
    }

    [Fact]
    public void Muzzle_extended_barrel_01_matches_extracted_properties_and_release_tag()
    {
        ExtractedMuzzleModDefinition barrel = ExtractedMuzzleMods.MuzzleExtendedBarrel01;

        Assert.Equal(0.25, barrel.Weight);
        Assert.Equal(4, barrel.VisualStatRangeAdd);
        Assert.Null(barrel.VisualStatStabilityAdd);
        Assert.Equal(1.1, barrel.LaunchSpeedAddMultiply);
        Assert.Equal(0.95, barrel.FalloffDistanceAddMultiply);
        Assert.Equal(393216, barrel.BakedModifiersBitMask);
        Assert.Equal(-30, barrel.ModSlotAssetImport);
        Assert.Equal(-34, barrel.VisualizedAssetImport);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], barrel.InventoryItemTypeTags);
        Assert.Equal(["Item.Drop.Type.Equipment.Modification.Weapon", "Item.Drop.Tier.Low"], barrel.DropTags);
        Assert.Equal(["Online.Release.1.29"], barrel.Tags);
        Assert.Empty(barrel.VisualOverrideTags);
        Assert.Null(barrel.ClipSizeAdd);
        Assert.Null(barrel.BurnRateAddMultiply);
        Assert.Null(barrel.HorizontalRecoilAddMultiply);
        Assert.Null(barrel.VerticalRecoilAddMultiply);
        Assert.Null(barrel.FireDispersionMaxAddMultiply);
        Assert.Null(barrel.FireDispersionGainAddMultiply);
    }
}
