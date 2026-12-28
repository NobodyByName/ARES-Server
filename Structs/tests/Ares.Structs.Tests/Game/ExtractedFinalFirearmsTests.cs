using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies the final five extracted base firearm definitions from <c>next-batch-firearms-4.json</c> and explicit nulls.</summary>
public sealed class ExtractedFinalFirearmsTests
{
    [Fact]
    public void All_contains_five_distinct_firearms_with_absent_fields_explicitly_null()
    {
        Assert.Equal(5, ExtractedFinalFirearms.All.Length);
        Assert.Equal(5, ExtractedFinalFirearms.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalFirearms.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalFirearms.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalFirearms.All.Select(item => item.ItemActorClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedFinalFirearms.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedFinalFirearms.All, item =>
        {
            Assert.Equal(1, item.ItemCategory);
            Assert.Equal(8, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.True(item.EnablesZoom);
            Assert.True(item.EnablesPrediction);
            Assert.Equal(0.25, item.UnequipTimeToItems);
            Assert.Equal(["Item.Classification.Rifle"], item.Classifications);
            Assert.Equal(["Inventory.ItemType.Weapon.Firearm"], item.InventoryItemTypeTags);
            Assert.Equal(["Item.Drop.Type.Equipment.Weapon.Firearm"], item.StaticLootAvoidGroups);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.Null(item.ItemAnimationContainerPath);
            Assert.Null(item.SkinSlotPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.TrailingUnverifiedPayload);
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.False(string.IsNullOrEmpty(item.WeaponVisualsOverride));
            Assert.False(string.IsNullOrEmpty(item.WeaponQualityVisual));
        });
    }

    [Fact]
    public void Shotguns_and_sniper_rifle_match_extracted_timings_and_tags()
    {
        ExtractedFinalFirearmDefinition ilToro = ExtractedFinalFirearms.ShotgunPumpAction01;
        Assert.Equal(8, ilToro.Weight);
        Assert.Equal((0.85, 0.5), (ilToro.EquipTime, ilToro.UnequipTime));
        Assert.Equal(["UI.Crosshair.Firearm.Shotgun"], ilToro.DisplayTags);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.ShotgunAmmo", "Item.Drop.Rarity.02Uncommon"], ilToro.DropTags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.IlToro", ilToro.QuestTags);
        Assert.Null(ilToro.CanDrop);
        Assert.Equal(-10, ilToro.SkinSlotImport);

        ExtractedFinalFirearmDefinition vulcano = ExtractedFinalFirearms.ShotgunSemiAuto01;
        Assert.Equal(8, vulcano.Weight);
        Assert.Equal((1.05, 0.45), (vulcano.EquipTime, vulcano.UnequipTime));
        Assert.Equal(["UI.Crosshair.Firearm.Shotgun"], vulcano.DisplayTags);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.ShotgunAmmo", "Item.Drop.Rarity.04Epic"], vulcano.DropTags);
        Assert.Contains("Mod.Visual.Mag.Shotgun.Auto", vulcano.Tags);
        Assert.DoesNotContain(vulcano.QuestTags, tag => tag.Contains("SpecificWeapon", StringComparison.Ordinal));
        Assert.Null(vulcano.CanDrop);
        Assert.Equal(-10, vulcano.SkinSlotImport);

        ExtractedFinalFirearmDefinition osprey = ExtractedFinalFirearms.SniperRifleBoltActionMedium01;
        Assert.Equal(7, osprey.Weight);
        Assert.Equal((1.1, 0.6), (osprey.EquipTime, osprey.UnequipTime));
        Assert.Equal(["UI.Crosshair.Scope.Sniper"], osprey.DisplayTags);
        Assert.Equal(["Item.Drop.Tier.Mid", "Item.Drop.Type.Equipment.Weapon.Firearm.MediumAmmo", "Item.Drop.Rarity.03Rare"], osprey.DropTags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.Osprey", osprey.QuestTags);
        Assert.Null(osprey.CanDrop);
        Assert.Equal(-10, osprey.SkinSlotImport);
    }

    [Fact]
    public void Legendary_special_firearms_match_extracted_properties_and_null_skin_slot()
    {
        ExtractedFinalFirearmDefinition equalizer = ExtractedFinalFirearms.SpecialBeamRifle01;
        Assert.Equal(14, equalizer.Weight);
        Assert.False(equalizer.CanDrop);
        Assert.Equal((1.3, 0.7), (equalizer.EquipTime, equalizer.UnequipTime));
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.EnergyAmmo", "Item.Drop.Rarity.05Legendary"], equalizer.DropTags);
        Assert.Equal(["UI.Crosshair.Firearm.SMG"], equalizer.DisplayTags);
        Assert.Equal(["Online.Release.Base"], equalizer.Tags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.Equalizer", equalizer.QuestTags);
        Assert.Null(equalizer.SkinSlotImport);
        Assert.Equal((-6, -5, -18, -15), (equalizer.PickupEffectsImport, equalizer.DropEffectsImport, equalizer.ItemAnimationContainerImport, equalizer.PersistenceDataAssetImport));

        ExtractedFinalFirearmDefinition jupiter = ExtractedFinalFirearms.SpecialRailgun01;
        Assert.Equal(9, jupiter.Weight);
        Assert.False(jupiter.CanDrop);
        Assert.Equal((1.05, 0.75), (jupiter.EquipTime, jupiter.UnequipTime));
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Weapon.Firearm.HeavyAmmo", "Item.Drop.Rarity.05Legendary"], jupiter.DropTags);
        Assert.Equal(["UI.Crosshair.Firearm.SMG"], jupiter.DisplayTags);
        Assert.Equal(["Online.Release.Base"], jupiter.Tags);
        Assert.Contains("Quest.Groups.Items.EnergyAmmoWeapon", jupiter.QuestTags);
        Assert.Contains("Quest.Groups.Items.SpecificWeapon.Jupiter", jupiter.QuestTags);
        Assert.Null(jupiter.SkinSlotImport);
        Assert.Equal((-6, -5, -18, -15), (jupiter.PickupEffectsImport, jupiter.DropEffectsImport, jupiter.ItemAnimationContainerImport, jupiter.PersistenceDataAssetImport));
    }
}
