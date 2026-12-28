using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all eight extracted packages from <c>next-batch-weapons-or-ai.json</c> and explicit nulls.</summary>
public sealed class ExtractedAssaultRiflesAndHomingMissileTests
{
    [Fact]
    public void All_contains_eight_distinct_packages_with_complete_primary_exports()
    {
        Assert.Equal(8, ExtractedAssaultRiflesAndHomingMissile.All.Length);
        Assert.Equal(8, ExtractedAssaultRiflesAndHomingMissile.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, ExtractedAssaultRiflesAndHomingMissile.All.Select(item => item.PackagePath).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractedWeaponOrAiItemDefinition item in ExtractedAssaultRiflesAndHomingMissile.All)
        {
            Assert.True(item.PrimaryExportReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.False(string.IsNullOrEmpty(item.PrimaryExportName));
        }
    }

    [Fact]
    public void Homing_missile_blueprint_and_data_asset_match_extracted_properties_and_nulls()
    {
        ExtractedWeaponOrAiItemDefinition bp = ExtractedAssaultRiflesAndHomingMissile.HomingMissileBlueprint;
        Assert.Equal("Default__BP_Item_HomingMissile_C", bp.PrimaryExportName);
        Assert.Equal(-7, bp.ItemDataAssetImport);
        Assert.Null(bp.ItemClass);
        Assert.Null(bp.Weight);
        Assert.Null(bp.ItemCategory);
        Assert.Null(bp.Purpose);
        Assert.Null(bp.CanDrop);
        Assert.Null(bp.MaxStackCount);
        Assert.Empty(bp.Tags);

        ExtractedWeaponOrAiItemDefinition da = ExtractedAssaultRiflesAndHomingMissile.HomingMissileDataAsset;
        Assert.Equal(6, da.ItemCategory);
        Assert.Equal(2, da.DevelopmentAvailability);
        Assert.False(da.CanDrop);
        Assert.Equal(10, da.MaxStackCount);
        Assert.Equal(-7, da.PersistenceDataAssetImport);
        Assert.Equal(["Item.Classification.Heavy"], da.Classifications);
        Assert.Equal(["Online.Release.Base"], da.Tags);
        Assert.Equal(["Inventory.ItemType.Throwable"], da.InventoryItemTypeTags);
        Assert.Null(da.Weight);
        Assert.Null(da.Purpose);
        Assert.Null(da.DialogueObjectTag);
        Assert.Null(da.ItemActorClass);
        Assert.Null(da.DefaultPickupMesh);
    }

    [Fact]
    public void Tempest_and_arpeggio_match_extracted_timings_weights_and_tags()
    {
        ExtractedWeaponOrAiItemDefinition tempest = ExtractedAssaultRiflesAndHomingMissile.AssaultRifleBullpup01;
        Assert.Equal(11, tempest.Weight);
        Assert.Equal(1.2, tempest.EquipTimeSeconds);
        Assert.Equal(0.52, tempest.UnequipTimeSeconds);
        Assert.Equal(0.25, tempest.UnequipTimeToItemsSeconds);
        Assert.Equal("DialogueBucketParameter.Item.Weapon.Tempest", tempest.DialogueObjectTag);
        Assert.Contains("Mod.Visual.Mag.AR.Medium.Bullpup", tempest.Tags);
        Assert.Equal(["Quest.Groups.Items.AllWeapons", "Quest.Groups.Items.MediumAmmoWeapon"], tempest.QuestTags);
        Assert.Null(tempest.IsUpgradedVariation);
        Assert.Null(tempest.BaseQualityLevel);

        ExtractedWeaponOrAiItemDefinition arpeggio = ExtractedAssaultRiflesAndHomingMissile.AssaultRifleBurst01;
        Assert.Equal(6, arpeggio.Weight);
        Assert.Equal(1, arpeggio.EquipTimeSeconds);
        Assert.Equal(0.48, arpeggio.UnequipTimeSeconds);
        Assert.Equal(0.25, arpeggio.UnequipTimeToItemsSeconds);
        Assert.Equal("DialogueBucketParameter.Item.Weapon.Arpeggio", arpeggio.DialogueObjectTag);
        Assert.Contains("mod.visual.mag.ar.medium.burst", arpeggio.Tags);
        Assert.Equal(["Quest.Groups.Items.MediumAmmoWeapon", "Quest.Groups.Items.AllWeapons"], arpeggio.QuestTags);
        Assert.Null(arpeggio.IsUpgradedVariation);
        Assert.Null(arpeggio.BaseQualityLevel);
    }

    [Fact]
    public void Bettina_and_ascended_permutations_match_extracted_properties_and_display_tags()
    {
        ExtractedWeaponOrAiItemDefinition baseGun = ExtractedAssaultRiflesAndHomingMissile.AssaultRifleHeavy01;
        Assert.Null(baseGun.IsUpgradedVariation);
        Assert.Null(baseGun.BaseQualityLevel);
        Assert.Equal(["UI.Crosshair.Firearm.AssaultRifle"], baseGun.DisplayTags);
        Assert.Equal(
            ["Item.Drop.Tier.High", "Item.Drop.Rarity.04Epic", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo"],
            baseGun.DropTags);
        Assert.Equal(["Item.Drop.Type.Equipment.Weapon.Firearm"], baseGun.StaticLootAvoidGroups);

        ExtractedWeaponOrAiItemDefinition[] ascended =
        [
            ExtractedAssaultRiflesAndHomingMissile.AssaultRifleHeavy01BiggerMag,
            ExtractedAssaultRiflesAndHomingMissile.AssaultRifleHeavy01SemiAuto,
            ExtractedAssaultRiflesAndHomingMissile.AssaultRifleHeavy01SemiAutoXRounds,
        ];

        Assert.Equal(["UI.Crosshair.Firearm.AssaultRifle"], ascended[0].DisplayTags);
        Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], ascended[1].DisplayTags);
        Assert.Equal(["UI.Crosshair.Firearm.RifleAndHandCannon"], ascended[2].DisplayTags);

        Assert.All(ascended, item =>
        {
            Assert.Equal(11, item.Weight);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.True(item.IsUpgradedVariation);
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1.2, item.EquipTimeSeconds);
            Assert.Equal(0.52, item.UnequipTimeSeconds);
            Assert.Equal(0.25, item.UnequipTimeToItemsSeconds);
            Assert.Equal("DialogueBucketParameter.Item.Weapon.Bettina", item.DialogueObjectTag);
            Assert.Empty(item.DropTags);
            Assert.Empty(item.StaticLootAvoidGroups);
            Assert.Contains("Online.Release.2.0", item.Tags);
            Assert.Contains("Item.Flag.Upgraded", item.Tags);
            Assert.Null(item.CanDrop);
            Assert.Null(item.MaxStackCount);
            Assert.Null(item.ItemDataAssetImport);
        });
    }
}
