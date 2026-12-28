using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Ascended/upgraded firearm definitions in batch 5 and explicit nulls for absent fields.</summary>
public sealed class AscendedFirearmsBatch5CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_firearms_with_absent_fields_null()
    {
        Assert.Equal(10, AscendedFirearmsBatch5Catalog.All.Length);
        Assert.Equal(10, AscendedFirearmsBatch5Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch5Catalog.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch5Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(AscendedFirearmsBatch5Catalog.All, item =>
        {
            Assert.True(item.IsUpgradedVariation);
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.Rarity);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], item.InventoryItemTypeTags);
            Assert.Contains("Item.Flag.Upgraded", item.Tags);
            Assert.Contains("Online.Release.2.0", item.Tags);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.SkinSlotPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Hairpin_and_IlToro_preserve_null_CanDrop_and_extracted_timings()
    {
        AscendedFirearmBatch5Definition[] hairpins =
        [
            AscendedFirearmsBatch5Catalog.PistolSilenced01IncendiaryRounds,
            AscendedFirearmsBatch5Catalog.PistolSilenced01SemiAuto,
            AscendedFirearmsBatch5Catalog.PistolSilenced01SemiAutoSprintShooting,
        ];

        Assert.All(hairpins, item =>
        {
            Assert.Equal(3.0, item.Weight);
            Assert.Null(item.CanDrop);
            Assert.Equal(0.55, item.EquipTime);
            Assert.Equal(0.35, item.UnequipTime);
            Assert.Equal(0.25, item.UnequipTimeToItems);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Hairpin", item.DialogueObjectTag);
            Assert.Equal(["UI.Crosshair.Firearm.Pistol"], item.DisplayTags);
            Assert.Contains("ItemSkin.SkinnableItem.PistolSilenced01", item.Tags);
            Assert.Contains("Quest.Groups.Items.SpecificWeapon.Hairpin", item.QuestTags);
            Assert.Equal(-10, item.SkinSlotImport);
        });

        AscendedFirearmBatch5Definition ilToro = AscendedFirearmsBatch5Catalog.ShotgunPumpAction01Ascended;
        Assert.Equal(8.0, ilToro.Weight);
        Assert.Null(ilToro.CanDrop);
        Assert.Equal(0.85, ilToro.EquipTime);
        Assert.Equal(0.5, ilToro.UnequipTime);
        Assert.Equal(0.25, ilToro.UnequipTimeToItems);
        Assert.Equal("DialogueBucketParameter.Item.Weapon.IlToro", ilToro.DialogueObjectTag);
        Assert.Equal(["UI.Crosshair.Firearm.Shotgun"], ilToro.DisplayTags);
        Assert.Contains("ItemSkin.SkinnableItem.ShotgunPumpAction01", ilToro.Tags);
        Assert.Contains("Quest.Groups.Items.Shotguns", ilToro.QuestTags);
        Assert.Equal(-10, ilToro.SkinSlotImport);
    }

    [Fact]
    public void Canto_variants_distinguish_carbine_imports_crosshair_and_null_SkinSlot()
    {
        AscendedFirearmBatch5Definition[] cantos =
        [
            .. AscendedFirearmsBatch5Catalog.All
                .Where(item => string.Equals(item.DialogueObjectTag, "DialogueBucketParameter.Item.Weapon.Canto", StringComparison.Ordinal)),
        ];

        Assert.Equal(6, cantos.Length);
        Assert.All(cantos, item =>
        {
            Assert.Equal(4.0, item.Weight);
            Assert.False(item.CanDrop);
            Assert.Equal(0.6, item.EquipTime);
            Assert.Equal(0.45, item.UnequipTime);
            Assert.Null(item.UnequipTimeToItems);
            Assert.Contains("Quest.Groups.Items.SpecificWeapon.Canto", item.QuestTags);
        });

        AscendedFirearmBatch5Definition[] carbines =
        [
            AscendedFirearmsBatch5Catalog.SmgMedium01Carbine,
            AscendedFirearmsBatch5Catalog.SmgMedium01IncendiaryRoundsCarbine,
        ];

        Assert.All(carbines, item =>
        {
            Assert.Equal(["UI.Crosshair.Firearm.AssaultRifle"], item.DisplayTags);
            Assert.Null(item.SkinSlotImport);
            Assert.Equal(-6, item.PickupEffectsImport);
            Assert.Equal(-5, item.DropEffectsImport);
            Assert.Equal(-18, item.ItemAnimationContainerImport);
            Assert.Equal(-15, item.PersistenceDataAssetImport);
            Assert.DoesNotContain("ItemSkin.ItemType.SkinnableItem", item.Tags);
        });

        AscendedFirearmBatch5Definition[] nonCarbines =
        [
            .. cantos
                .Where(item => !item.Name.Contains("Carbine", StringComparison.Ordinal)),
        ];

        Assert.Equal(4, nonCarbines.Length);
        Assert.All(nonCarbines, item =>
        {
            Assert.Equal(["UI.Crosshair.Firearm.SMG"], item.DisplayTags);
            Assert.Equal(-10, item.SkinSlotImport);
            Assert.Equal(-7, item.PickupEffectsImport);
            Assert.Equal(-6, item.DropEffectsImport);
            Assert.Equal(-22, item.ItemAnimationContainerImport);
            Assert.Equal(-19, item.PersistenceDataAssetImport);
            Assert.Contains("ItemSkin.SkinnableItem.SMGMedium01", item.Tags);
        });
    }
}
