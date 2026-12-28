using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted batch-3 base firearm definitions and explicit null handling for absent/unresolved fields.</summary>
public sealed class ExtractedFirearmsBatch3CatalogTests
{
    [Fact]
    public void All_contains_eight_distinct_firearms_with_shared_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Length);
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Select(w => w.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Select(w => w.DisplayName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Select(w => w.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Select(w => w.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedFirearmsBatch3Catalog.All.Select(w => w.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedFirearmsBatch3Catalog.All, w =>
        {
            Assert.Equal(1, w.ItemCategory);
            Assert.Equal(8, w.Purpose);
            Assert.Equal(2, w.DevelopmentAvailability);
            Assert.Equal(["Item.Classification.Rifle"], w.Classifications);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], w.InventoryItemTypeTags);
            Assert.True(w.PartialReload);
            Assert.NotEmpty(w.DisplayTags);
            Assert.NotEmpty(w.Tags);
            Assert.NotEmpty(w.QuestTags);
            Assert.Null(w.PickupEffectsPath);
            Assert.Null(w.DropEffectsPath);
            Assert.Null(w.PersistenceDataAssetPath);
            Assert.Null(w.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Canto_and_dolabra_leave_absent_drop_tags_and_avoid_groups_null()
    {
        ExtractedFirearmBatch3Definition canto = ExtractedFirearmsBatch3Catalog.SmgMedium01;
        Assert.Equal("Canto", canto.DisplayName);
        Assert.Null(canto.DropTags);
        Assert.Null(canto.StaticLootAvoidGroups);
        Assert.False(canto.CanDrop);
        Assert.Null(canto.UnequipTimeToItems);
        Assert.Null(canto.BaseCameraZoomTime);
        Assert.Equal(4, canto.ModSlotCount);

        ExtractedFirearmBatch3Definition dolabra = ExtractedFirearmsBatch3Catalog.ShotgunEnergyAdjustable01;
        Assert.Equal("Dolabra", dolabra.DisplayName);
        Assert.Null(dolabra.DropTags);
        Assert.Null(dolabra.StaticLootAvoidGroups);
        Assert.Null(dolabra.CanDrop);
        Assert.True(dolabra.OneAmmoReloadsFullClip);
        Assert.Equal(0, dolabra.ModSlotCount);
        Assert.Equal(25.0, dolabra.BasePhysicalDamage);
        Assert.Equal(50.0, dolabra.BaseVisualStats.Damage);
    }

    [Fact]
    public void Core_ballistics_and_weights_match_extracted_assets()
    {
        ExtractedFirearmBatch3Definition torrente = ExtractedFirearmsBatch3Catalog.LmgMedium01;
        Assert.Equal("Torrente", torrente.DisplayName);
        Assert.Equal(12.0, torrente.Weight);
        Assert.Equal(70, torrente.BaseClipSize);
        Assert.Equal(800.0, torrente.BaseFireRate);
        Assert.Null(torrente.BaseFirePower);
        Assert.True(torrente.WalkOnPrimaryUse);
        Assert.Equal(3, torrente.ModSlotCount);

        ExtractedFirearmBatch3Definition burletta = ExtractedFirearmsBatch3Catalog.Pistol01;
        Assert.Equal("Burletta", burletta.DisplayName);
        Assert.Equal(4.0, burletta.Weight);
        Assert.Equal(12, burletta.BaseClipSize);
        Assert.Equal(45000.0, burletta.BaseFirePower);
        Assert.Null(burletta.EquipTime);
        Assert.Null(burletta.UnequipTime);

        ExtractedFirearmBatch3Definition venator = ExtractedFirearmsBatch3Catalog.PistolHighPower01;
        Assert.Equal("Venator", venator.DisplayName);
        Assert.Equal(5.0, venator.Weight);
        Assert.Equal(10, venator.BaseClipSize);
        Assert.Null(venator.BaseFirePower);
        Assert.Null(venator.CriticalDamageMultiplier);

        ExtractedFirearmBatch3Definition hairpin = ExtractedFirearmsBatch3Catalog.PistolSilenced01;
        Assert.Equal("Hairpin", hairpin.DisplayName);
        Assert.Equal(3.0, hairpin.Weight);
        Assert.Equal(20.0, hairpin.BasePhysicalDamage);
        Assert.Null(hairpin.BaseReloadTime);
        Assert.Equal(70.0, hairpin.BaseVisualStats.Stealth);

        ExtractedFirearmBatch3Definition bobcat = ExtractedFirearmsBatch3Catalog.Smg01;
        Assert.Equal("Bobcat", bobcat.DisplayName);
        Assert.Equal(7.0, bobcat.Weight);
        Assert.Equal(1000.0, bobcat.BaseFireRate);
        Assert.Null(bobcat.CriticalDamageMultiplier);

        ExtractedFirearmBatch3Definition stitcher = ExtractedFirearmsBatch3Catalog.SmgLowTier01;
        Assert.Equal("Stitcher", stitcher.DisplayName);
        Assert.Equal(5.0, stitcher.Weight);
        Assert.Equal(680.0, stitcher.BaseFireRate);
        Assert.Null(stitcher.BaseReloadTime);
    }
}
