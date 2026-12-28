using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Ascended assault rifle definitions from <c>next-batch-ascended-1.json</c> and explicit nulls.</summary>
public sealed class AscendedFirearmsBatch1CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_ascended_rifles_with_shared_metadata_and_explicit_nulls()
    {
        Assert.Equal(10, AscendedFirearmsBatch1Catalog.All.Length);
        Assert.Equal(10, AscendedFirearmsBatch1Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch1Catalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch1Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(AscendedFirearmsBatch1Catalog.All, item =>
        {
            Assert.True(item.IsUpgradedVariation);
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.Equal(0.25, item.UnequipTimeToItems);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Equal(["UI.Crosshair.Firearm.AssaultRifle"], item.DisplayTags);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], item.InventoryItemTypeTags);
            Assert.Null(item.CanDrop);
            Assert.Null(item.DropTags);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Skinnable_variants_keep_skin_slot_and_shared_imports()
    {
        AscendedFirearmBatch1Definition[] skinnable =
        [
            AscendedFirearmsBatch1Catalog.AssaultRifleHeavy01Ascended,
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01Ascended,
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01IncendiaryRounds,
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01MoreReload,
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01MoreReloadIncendiaryRounds,
            AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01Ascended,
            AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01AntiShield,
            AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01AntiShieldFullAuto,
        ];

        foreach (AscendedFirearmBatch1Definition item in skinnable)
        {
            Assert.Equal(-7, item.PickupEffectsImport);
            Assert.Equal(-6, item.DropEffectsImport);
            Assert.Equal(-22, item.ItemAnimationContainerImport);
            Assert.Equal(-10, item.SkinSlotImport);
            Assert.Equal(-19, item.PersistenceDataAssetImport);
            Assert.Contains("ItemSkin.ItemType.SkinnableItem", item.Tags);
        }
    }

    [Fact]
    public void Drum_mag_variants_omit_skin_slot_and_use_drum_mag_visuals()
    {
        AscendedFirearmBatch1Definition[] drumMag =
        [
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01MoreReloadDrumMag,
            AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01MoreReloadDrumMagIncendiaryRounds,
        ];

        Assert.All(drumMag, item =>
        {
            Assert.Null(item.SkinSlotImport);
            Assert.Equal(-6, item.PickupEffectsImport);
            Assert.Equal(-5, item.DropEffectsImport);
            Assert.Equal(-18, item.ItemAnimationContainerImport);
            Assert.Equal(-15, item.PersistenceDataAssetImport);
            Assert.Equal(["Item.Flag.Upgraded", "Online.Release.2.0"], item.Tags);
            Assert.EndsWith("DA_WeaponVisuals_AssaultRifle_LowTier_01_Ascended_DrumMag_A", item.WeaponVisualsOverride, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void Families_match_extracted_weights_timings_and_ammo_quest_tags()
    {
        Assert.Equal(11, AscendedFirearmsBatch1Catalog.AssaultRifleHeavy01Ascended.Weight);
        Assert.Equal(1.2, AscendedFirearmsBatch1Catalog.AssaultRifleHeavy01Ascended.EquipTime);
        Assert.Equal(0.52, AscendedFirearmsBatch1Catalog.AssaultRifleHeavy01Ascended.UnequipTime);
        Assert.Contains("Quest.Groups.Items.HeavyAmmoWeapon", AscendedFirearmsBatch1Catalog.AssaultRifleHeavy01Ascended.QuestTags);

        Assert.Equal(6, AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01Ascended.Weight);
        Assert.Equal(1, AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01Ascended.EquipTime);
        Assert.Equal(0.44, AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01Ascended.UnequipTime);
        Assert.Contains("Quest.Groups.Items.MediumAmmoWeapon", AscendedFirearmsBatch1Catalog.AssaultRifleLowTier01Ascended.QuestTags);

        Assert.Equal(7, AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01Ascended.Weight);
        Assert.Equal(1, AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01Ascended.EquipTime);
        Assert.Equal(0.4, AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01Ascended.UnequipTime);
        Assert.Contains("Quest.Groups.Items.LightAmmoWeapon", AscendedFirearmsBatch1Catalog.AssaultRiflePneumatic01Ascended.QuestTags);
    }
}
