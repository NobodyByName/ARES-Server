using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted silencer, shotgun choke, and extended barrel mod definitions and null absent/unresolved fields.</summary>
public sealed class ExtractedSilencersChokesCatalogTests
{
    [Fact]
    public void All_contains_eight_distinct_muzzle_mods_with_shared_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(8, ExtractedSilencersChokesCatalog.All.Length);
        Assert.Equal(8, ExtractedSilencersChokesCatalog.All.Select(mod => mod.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedSilencersChokesCatalog.All.Select(mod => mod.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedSilencersChokesCatalog.All.Select(mod => mod.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedSilencersChokesCatalog.All.Select(mod => mod.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedSilencersChokesCatalog.All, mod =>
        {
            Assert.Equal(8, mod.ItemCategory);
            Assert.Equal(1, mod.Purpose);
            Assert.Equal(2, mod.DevelopmentAvailability);
            Assert.True(mod.HasGeneratedBakedModifiers);
            Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], mod.StaticLootAvoidGroups);
            Assert.False(string.IsNullOrEmpty(mod.DefaultPickupMesh));
            Assert.False(string.IsNullOrEmpty(mod.DialogueObjectTag));
            Assert.NotEmpty(mod.DropTags);
            Assert.NotEmpty(mod.Tags);
            Assert.NotEmpty(mod.InventoryItemTypeTags);
            Assert.Null(mod.PickupEffectsPath);
            Assert.Null(mod.DropEffectsPath);
            Assert.Null(mod.PersistenceDataAssetPath);
            Assert.Null(mod.VisualizedAssetPath);
            Assert.Null(mod.SlotAssetPath);
            Assert.Null(mod.ModSlotAssetPath);
            Assert.Null(mod.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Extended_barrels_match_extracted_properties()
    {
        ExtractedMuzzleModDefinition eb2 = ExtractedSilencersChokesCatalog.MuzzleExtendedBarrel02;
        Assert.Equal(0.5, eb2.Weight);
        Assert.Equal(["Online.Release.1.29"], eb2.Tags);
        Assert.Equal(["Item.Drop.Type.Equipment.Modification.Weapon", "Item.Drop.Tier.Mid"], eb2.DropTags);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], eb2.InventoryItemTypeTags);
        Assert.Equal(8.0, eb2.VisualRangeAdd);
        Assert.Null(eb2.VisualStabilityAdd);
        Assert.Null(eb2.VisualStealthAdd);
        Assert.Equal(1.2, eb2.LaunchSpeedAddMultiply);
        Assert.Equal(0.9, eb2.FalloffDistanceAddMultiply);
        Assert.Null(eb2.VerticalRecoilAddMultiply);
        Assert.Null(eb2.BurnRateAddMultiply);
        Assert.Null(eb2.BaseDispersionAddMultiply);
        Assert.Null(eb2.FiringNoiseAi);
        Assert.Equal(393216, eb2.BitMask);
        Assert.False(eb2.HasSlotAsset);

        ExtractedMuzzleModDefinition eb3 = ExtractedSilencersChokesCatalog.MuzzleExtendedBarrel03;
        Assert.Equal(0.75, eb3.Weight);
        Assert.Equal(["Online.Release.Base"], eb3.Tags);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], eb3.DropTags);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], eb3.InventoryItemTypeTags);
        Assert.Equal(12.0, eb3.VisualRangeAdd);
        Assert.Equal(-4.0, eb3.VisualStabilityAdd);
        Assert.Null(eb3.VisualStealthAdd);
        Assert.Equal(1.3, eb3.LaunchSpeedAddMultiply);
        Assert.Equal(0.85, eb3.FalloffDistanceAddMultiply);
        Assert.Equal(1.15, eb3.VerticalRecoilAddMultiply);
        Assert.Null(eb3.BurnRateAddMultiply);
        Assert.Null(eb3.BaseDispersionAddMultiply);
        Assert.Null(eb3.FiringNoiseAi);
        Assert.Equal(393472, eb3.BitMask);
        Assert.False(eb3.HasSlotAsset);
    }

    [Fact]
    public void Silencers_match_extracted_properties_and_leave_absent_bitmasks_null()
    {
        ExtractedMuzzleModDefinition sil2 = ExtractedSilencersChokesCatalog.MuzzleSilencer02;
        Assert.Equal(0.5, sil2.Weight);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], sil2.InventoryItemTypeTags);
        Assert.Equal(40.0, sil2.VisualStealthAdd);
        Assert.Equal(-20.0, sil2.FiringNoiseAi);
        Assert.Null(sil2.BurnRateAddMultiply);
        Assert.Null(sil2.BitMask);
        Assert.True(sil2.HasSlotAsset);

        ExtractedMuzzleModDefinition sil3 = ExtractedSilencersChokesCatalog.MuzzleSilencer03;
        Assert.Equal(0.75, sil3.Weight);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.Muzzle"], sil3.InventoryItemTypeTags);
        Assert.Equal(50.0, sil3.VisualStealthAdd);
        Assert.Equal(-25.0, sil3.FiringNoiseAi);
        Assert.Equal(1.2, sil3.BurnRateAddMultiply);
        Assert.Equal(64, sil3.BitMask);
        Assert.False(sil3.HasSlotAsset);

        ExtractedMuzzleModDefinition sgSil = ExtractedSilencersChokesCatalog.ShotgunMuzzleSilencer01;
        Assert.Equal(0.5, sgSil.Weight);
        Assert.Equal(["Inventory.ItemType.Modification.Firearm.ShotgunMuzzle"], sgSil.InventoryItemTypeTags);
        Assert.Equal(40.0, sgSil.VisualStealthAdd);
        Assert.Equal(-20.0, sgSil.FiringNoiseAi);
        Assert.Null(sgSil.BurnRateAddMultiply);
        Assert.Null(sgSil.BitMask);
        Assert.True(sgSil.HasSlotAsset);
    }

    [Fact]
    public void Shotgun_chokes_match_extracted_properties()
    {
        ExtractedMuzzleModDefinition choke1 = ExtractedSilencersChokesCatalog.ShotgunMuzzleChoke01;
        Assert.Equal(0.25, choke1.Weight);
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Type.Equipment.Modification.Weapon"], choke1.DropTags);
        Assert.Equal(4.0, choke1.VisualRangeAdd);
        Assert.Equal(0.9, choke1.BaseDispersionAddMultiply);
        Assert.Null(choke1.BurnRateAddMultiply);
        Assert.Equal(16384, choke1.BitMask);

        ExtractedMuzzleModDefinition choke2 = ExtractedSilencersChokesCatalog.ShotgunMuzzleChoke02;
        Assert.Equal(0.5, choke2.Weight);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Modification.Weapon"], choke2.DropTags);
        Assert.Equal(6.0, choke2.VisualRangeAdd);
        Assert.Equal(0.8, choke2.BaseDispersionAddMultiply);
        Assert.Null(choke2.BurnRateAddMultiply);
        Assert.Equal(16384, choke2.BitMask);

        ExtractedMuzzleModDefinition choke3 = ExtractedSilencersChokesCatalog.ShotgunMuzzleChoke03;
        Assert.Equal(0.75, choke3.Weight);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], choke3.DropTags);
        Assert.Equal(8.0, choke3.VisualRangeAdd);
        Assert.Equal(0.7, choke3.BaseDispersionAddMultiply);
        Assert.Equal(1.2, choke3.BurnRateAddMultiply);
        Assert.Equal(16448, choke3.BitMask);

        Assert.All(new[] { choke1, choke2, choke3 }, choke =>
        {
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.ShotgunMuzzle"], choke.InventoryItemTypeTags);
            Assert.False(choke.HasSlotAsset);
            Assert.Null(choke.VisualStabilityAdd);
            Assert.Null(choke.VisualStealthAdd);
            Assert.Null(choke.FiringNoiseAi);
        });
    }
}
