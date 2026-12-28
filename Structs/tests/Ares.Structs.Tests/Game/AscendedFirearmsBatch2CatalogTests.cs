using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all ten extracted Ascended firearm definitions from <c>next-batch-ascended-2.json</c> and explicit nulls.</summary>
public sealed class AscendedFirearmsBatch2CatalogTests
{
    [Fact]
    public void All_contains_ten_distinct_firearms_with_shared_metadata_and_explicit_nulls()
    {
        Assert.Equal(10, AscendedFirearmsBatch2Catalog.All.Length);
        Assert.Equal(10, AscendedFirearmsBatch2Catalog.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch2Catalog.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(10, AscendedFirearmsBatch2Catalog.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(AscendedFirearmsBatch2Catalog.All, item =>
        {
            Assert.True(item.IsUpgradedVariation);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.Equal(0.25, item.UnequipTimeToItems);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], item.InventoryItemTypeTags);
            Assert.Null(item.DropTags);
            Assert.Equal(-7, item.PickupEffectsImport);
            Assert.Equal(-6, item.DropEffectsImport);
            Assert.Equal(-22, item.ItemAnimationContainerImport);
            Assert.Equal(-10, item.SkinSlotImport);
            Assert.Equal(-19, item.PersistenceDataAssetImport);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Kettle_variants_leave_can_drop_null_and_preserve_base_quality_level()
    {
        AscendedFirearmBatch2Definition[] kettle =
        [
            AscendedFirearmsBatch2Catalog.AssaultRiflePneumatic01FullAuto,
            AscendedFirearmsBatch2Catalog.AssaultRiflePneumatic01XRounds,
        ];

        Assert.All(kettle, item =>
        {
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.Null(item.CanDrop);
            Assert.Equal(7, item.Weight);
            Assert.Equal(1, item.EquipTime);
            Assert.Equal(0.4, item.UnequipTime);
            Assert.Equal(["UI.Crosshair.Firearm.AssaultRifle"], item.DisplayTags);
            Assert.Contains("Quest.Groups.Items.LightAmmoWeapon", item.QuestTags);
        });
    }

    [Fact]
    public void Aphelion_variants_leave_base_quality_level_null_and_distinguish_charged_burst_actors()
    {
        AscendedFirearmBatch2Definition[] baseActorAphelions =
        [
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01Ascended,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMag,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMagIncendiaryRounds,
        ];

        Assert.All(baseActorAphelions, item =>
        {
            Assert.Null(item.BaseQualityLevel);
            Assert.False(item.CanDrop);
            Assert.Equal(10, item.Weight);
            Assert.Equal(1.1, item.EquipTime);
            Assert.Equal(0.6, item.UnequipTime);
            Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], item.DisplayTags);
            Assert.EndsWith("BP_WeaponActor_BattleRifle_EnergyBurst_01_C", item.ItemActorClass, StringComparison.Ordinal);
            Assert.DoesNotContain("Quest.Groups.Items.WeaponBurstResearch", item.QuestTags);
        });

        AscendedFirearmBatch2Definition[] chargedBurstAphelions =
        [
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMagChargedBurst,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMagChargedBurstIncendiaryRounds,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurst,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01BiggerMagChargedBurstIncreasedBurstIncendiaryRounds,
            AscendedFirearmsBatch2Catalog.BattleRifleEnergyBurst01ChargedBurst,
        ];

        Assert.All(chargedBurstAphelions, item =>
        {
            Assert.Null(item.BaseQualityLevel);
            Assert.False(item.CanDrop);
            Assert.EndsWith("BP_WeaponActor_BattleRifle_EnergyBurst_01_ChargedBurst_C", item.ItemActorClass, StringComparison.Ordinal);
            Assert.Contains("Quest.Groups.Items.WeaponBurstResearch", item.QuestTags);
        });
    }
}
