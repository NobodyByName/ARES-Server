using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the extracted weapon, shield, and weapon mod definitions and that undecoded fields remain null.</summary>
public sealed class ExtractedWeaponsAndModsTests
{
    [Fact]
    public void All_contains_six_distinct_entries_with_incomplete_trailing_reads_explicitly_null()
    {
        Assert.Equal(6, ExtractedWeaponsAndMods.All.Length);
        Assert.Equal(6, ExtractedWeaponsAndMods.All.Select(item => item.Package).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(6, ExtractedWeaponsAndMods.All.Select(item => item.AssetId).Distinct().Count());
        Assert.Equal(6, ExtractedWeaponsAndMods.All.Select(item => item.PersistenceIdentifier).Distinct(StringComparer.Ordinal).Count());

        foreach (ExtractedWeaponOrModDefinition item in ExtractedWeaponsAndMods.All)
        {
            Assert.False(item.ItemDataReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.Equal("/Game/Pioneer/Effects/DataAssets/Items/DA_DropItem.DA_DropItem", item.DropEffectsPath);
            Assert.False(string.IsNullOrEmpty(item.PersistenceDataAssetPath));
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.False(string.IsNullOrEmpty(item.DialogueObjectTag));
            Assert.False(string.IsNullOrEmpty(item.PickupEffectsPath));
            Assert.NotEmpty(item.Tags);
        }
    }

    [Fact]
    public void Hairpin_tracker_rounds_matches_extracted_properties_and_complete_animation()
    {
        ExtractedWeaponOrModDefinition item = ExtractedWeaponsAndMods.HairpinTrackerRounds;
        Assert.Equal(2024651392, item.AssetId);
        Assert.Equal("Online.Item.Weapon.Firearm.Pistol.Silenced_01.Ascended.TrackerRounds", item.PersistenceIdentifier);
        Assert.Equal(3.0, item.Weight);
        Assert.Equal(1, item.ItemCategory);
        Assert.Equal(8, item.Purpose);
        Assert.True(item.IsUpgradedVariation);
        Assert.Equal(3, item.BaseQualityLevel);
        Assert.True(item.EnablesZoom);
        Assert.True(item.EnablesPrediction);
        Assert.Equal(0.55, item.EquipTimeSeconds);
        Assert.Equal(0.35, item.UnequipTimeSeconds);
        Assert.Equal(0.25, item.UnequipTimeToItemsSeconds);
        Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
        Assert.Equal(["UI.Crosshair.Firearm.Pistol"], item.DisplayTags);
        Assert.Equal(3, item.QuestTags.Length);
        Assert.Equal("/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/BP_WeaponActor_Pistol_Silenced_01.BP_WeaponActor_Pistol_Silenced_01_C", item.ItemActorClass);
        Assert.NotNull(item.SkinSlotPath);
        Assert.NotNull(item.WeaponVisualsOverridePath);
        Assert.NotNull(item.WeaponQualityVisualPath);
        Assert.True(item.AnimationReadComplete);
        Assert.Equal("Animation.Item.Weapon.Firearm.Pistol.Silenced", item.AnimationTag);
        Assert.True(item.HasFiringAction);
        Assert.Equal(0.1, item.FiringActionDelaySeconds);
        Assert.Equal(1.0, item.FiringAnimationAlpha);
    }

    [Fact]
    public void Osprey_tracker_rounds_variants_match_extracted_properties_and_partial_animation_gaps()
    {
        ExtractedWeaponOrModDefinition standard = ExtractedWeaponsAndMods.OspreyTrackerRounds;
        ExtractedWeaponOrModDefinition straightBolt = ExtractedWeaponsAndMods.OspreyTrackerRoundsStraightBolt;

        Assert.Equal(1482804312, standard.AssetId);
        Assert.Equal(-1127816138, straightBolt.AssetId);
        Assert.NotEqual(standard.ItemAnimationContainerPath, straightBolt.ItemAnimationContainerPath);
        Assert.Equal(standard.ItemActorClass, straightBolt.ItemActorClass);

        foreach (ExtractedWeaponOrModDefinition item in new[] { standard, straightBolt })
        {
            Assert.Equal(7.0, item.Weight);
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.True(item.IsUpgradedVariation);
            Assert.Equal(3, item.BaseQualityLevel);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(1.1, item.EquipTimeSeconds);
            Assert.Equal(0.6, item.UnequipTimeSeconds);
            Assert.Equal(0.25, item.UnequipTimeToItemsSeconds);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Equal(["UI.Crosshair.Scope.Sniper"], item.DisplayTags);
            Assert.Equal(3, item.QuestTags.Length);
            Assert.False(item.AnimationReadComplete);
            Assert.Null(item.AnimationTag);
            Assert.Null(item.HasFiringAction);
            Assert.Null(item.FiringActionDelaySeconds);
            Assert.Null(item.FiringAnimationAlpha);
        }
    }

    [Fact]
    public void Heavy_shield_kinetic_converter_and_silencer_i_match_extracted_properties()
    {
        ExtractedWeaponOrModDefinition shield = ExtractedWeaponsAndMods.HeavyShield;
        Assert.Equal(103801093, shield.AssetId);
        Assert.Equal("Online.Item.Armor.HeavyBody", shield.PersistenceIdentifier);
        Assert.Equal(9.0, shield.Weight);
        Assert.Equal(10, shield.ItemCategory);
        Assert.Equal(11, shield.Purpose);
        Assert.Equal(["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.High"], shield.DropTags);
        Assert.Equal(["Quest.Groups.Items.AllArmor"], shield.QuestTags);
        Assert.Empty(shield.StaticLootAvoidGroups);
        Assert.Null(shield.ItemActorClass);
        Assert.Null(shield.EquipTimeSeconds);
        Assert.Null(shield.AnimationReadComplete);

        ExtractedWeaponOrModDefinition stock = ExtractedWeaponsAndMods.KineticConverter;
        Assert.Equal(668021707, stock.AssetId);
        Assert.Equal("Online.Item.WeaponMod.Stock_ActiveStabilizer_01", stock.PersistenceIdentifier);
        Assert.Equal(0.75, stock.Weight);
        Assert.Equal(8, stock.ItemCategory);
        Assert.Equal(1, stock.Purpose);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], stock.DropTags);
        Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], stock.StaticLootAvoidGroups);
        Assert.Null(stock.ItemActorClass);
        Assert.Null(stock.AnimationReadComplete);

        ExtractedWeaponOrModDefinition silencer = ExtractedWeaponsAndMods.SilencerI;
        Assert.Equal(-409081322, silencer.AssetId);
        Assert.Equal("Online.Item.WeaponMod.Muzzle_Silencer_01", silencer.PersistenceIdentifier);
        Assert.Equal(0.25, silencer.Weight);
        Assert.Equal(8, silencer.ItemCategory);
        Assert.Equal(1, silencer.Purpose);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Modification.Weapon"], silencer.DropTags);
        Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], silencer.StaticLootAvoidGroups);
        Assert.Null(silencer.ItemActorClass);
        Assert.Null(silencer.AnimationReadComplete);
    }
}
