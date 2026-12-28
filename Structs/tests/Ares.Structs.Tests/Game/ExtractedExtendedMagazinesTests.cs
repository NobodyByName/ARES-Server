using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all eight extracted extended magazine weapon mod definitions and explicit nulls.</summary>
public sealed class ExtractedExtendedMagazinesTests
{
    [Fact]
    public void All_contains_eight_distinct_extended_magazines_with_absent_fields_null()
    {
        Assert.Equal(8, ExtractedExtendedMagazines.All.Length);
        Assert.Equal(8, ExtractedExtendedMagazines.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedExtendedMagazines.All.Select(item => item.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedExtendedMagazines.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedExtendedMagazines.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedExtendedMagazines.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedExtendedMagazines.All, item =>
        {
            Assert.Equal(8, item.ItemCategory);
            Assert.Equal(1, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(16, item.BakedModifiersBitMask);
            Assert.True(item.HasGeneratedBakedModifiers);
            Assert.Null(item.SlotAssetImport);
            Assert.Equal(-19, item.ItemDataAssetImport);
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
            Assert.NotEmpty(item.DropTags);
            Assert.NotEmpty(item.VisualOverrideTags);
        });
    }

    [Fact]
    public void Light_extended_magazines_match_extracted_clip_sizes_weights_and_tags()
    {
        ExtractedExtendedMagazineDefinition[] light =
        [
            ExtractedExtendedMagazines.MagazineLightExtended01,
            ExtractedExtendedMagazines.MagazineLightExtended02,
            ExtractedExtendedMagazines.MagazineLightExtended03,
        ];

        Assert.Equal([5, 10, 15], light.Select(item => item.ClipSizeAdd));
        Assert.Equal([0.25, 0.5, 0.75], light.Select(item => item.Weight));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], light.Select(item => item.DropTags[0]));
        Assert.All(light, item =>
        {
            Assert.Equal(-32, item.ModSlotAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.MagazineLight"], item.InventoryItemTypeTags);
            Assert.Equal(["Mod.Visual.Mag.Pistol.Light", "Mod.Visual.Mag.SMG.Light"], item.VisualOverrideTags);
        });
    }

    [Fact]
    public void Medium_extended_magazines_match_extracted_clip_sizes_weights_and_tags()
    {
        ExtractedExtendedMagazineDefinition[] medium =
        [
            ExtractedExtendedMagazines.MagazineMediumExtended01,
            ExtractedExtendedMagazines.MagazineMediumExtended02,
            ExtractedExtendedMagazines.MagazineMediumExtended03,
        ];

        Assert.Equal([4, 8, 12], medium.Select(item => item.ClipSizeAdd));
        Assert.Equal([0.25, 0.5, 0.75], medium.Select(item => item.Weight));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], medium.Select(item => item.DropTags[0]));
        Assert.All(medium, item =>
        {
            Assert.Equal(-34, item.ModSlotAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.MagazineMedium"], item.InventoryItemTypeTags);
            Assert.Equal(
                [
                    "Mod.Visual.Mag.AR.Medium.Bullpup",
                    "mod.visual.mag.ar.medium.burst",
                    "Mod.Visual.Mag.Pistol.Medium",
                    "Mod.Visual.Mag.SMG.Medium",
                ],
                item.VisualOverrideTags);
        });
    }

    [Fact]
    public void Shotgun_extended_magazines_match_extracted_clip_sizes_weights_and_tags()
    {
        ExtractedExtendedMagazineDefinition[] shotgun =
        [
            ExtractedExtendedMagazines.MagazineShotgunExtended01,
            ExtractedExtendedMagazines.MagazineShotgunExtended02,
        ];

        Assert.Equal([2, 4], shotgun.Select(item => item.ClipSizeAdd));
        Assert.Equal([0.25, 0.5], shotgun.Select(item => item.Weight));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid"], shotgun.Select(item => item.DropTags[0]));
        Assert.All(shotgun, item =>
        {
            Assert.Equal(-31, item.ModSlotAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.MagazineShotgun"], item.InventoryItemTypeTags);
            Assert.Equal(["Mod.Visual.Mag.Shotgun.Auto"], item.VisualOverrideTags);
        });
    }
}
