using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies extracted Light, Medium, and Heavy shield definitions and that absent/unresolved fields remain null.</summary>
public sealed class ExtractedShieldsCatalogTests
{
    [Fact]
    public void All_contains_three_distinct_shields_with_shared_armor_metadata_and_null_unresolved_refs()
    {
        Assert.Equal(3, ExtractedShieldsCatalog.All.Length);
        Assert.Equal(3, ExtractedShieldsCatalog.All.Select(shield => shield.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(3, ExtractedShieldsCatalog.All.Select(shield => shield.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(3, ExtractedShieldsCatalog.All.Select(shield => shield.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(3, ExtractedShieldsCatalog.All.Select(shield => shield.ItemClass).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedShieldsCatalog.All, shield =>
        {
            Assert.Equal(10, shield.ItemCategory);
            Assert.Equal(11, shield.Purpose);
            Assert.Equal(2, shield.DevelopmentAvailability);
            Assert.True(shield.AllowMobileRepair);
            Assert.Equal(["EArmorZone::Body", "EArmorZone::Head", "EArmorZone::Legs"], shield.ArmorZones);
            Assert.Equal(["Online.Release.Base"], shield.Tags);
            Assert.Equal(["Quest.Groups.Items.AllArmor"], shield.QuestTags);
            Assert.False(string.IsNullOrEmpty(shield.DefaultPickupMesh));
            Assert.False(string.IsNullOrEmpty(shield.PartPath));
            Assert.False(string.IsNullOrEmpty(shield.DialogueObjectTag));
            Assert.Null(shield.PickupEffectsPath);
            Assert.Null(shield.DropEffectsPath);
            Assert.Null(shield.PersistenceDataAssetPath);
            Assert.Null(shield.ArmorQualitySetPath);
            Assert.Null(shield.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Light_body_matches_extracted_properties()
    {
        ExtractedShieldDefinition light = ExtractedShieldsCatalog.LightBody;
        Assert.Equal("LightBody", light.Name);
        Assert.Equal("/Game/Pioneer/Items/Armor/LightBody/DA_Item_Armor_LightBody", light.DataAssetPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/LightBody/BP_Item_Armor_LightBody", light.BlueprintPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/LightBody/BP_Item_Armor_LightBody.BP_Item_Armor_LightBody_C", light.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Armor/LightBody/SM_Armor_01_Default_Light_Pickup.SM_Armor_01_Default_Light_Pickup", light.DefaultPickupMesh);
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_LightArmor.DA_CP_Backpack_Alpha_LightArmor", light.PartPath);
        Assert.Equal(5.0, light.Weight);
        Assert.Equal(1, light.VisualArmorType);
        Assert.Equal(40.0, light.MaxArmorHealth);
        Assert.Equal(0.4, light.DamageMitigationPerPlate);
        Assert.Null(light.DurabilityLossFromArmorDamage);
        Assert.Equal("DialogueBucketParameter.Item.LightArmor", light.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.Low"], light.DropTags);
        Assert.Null(light.DisplayTags);
        Assert.Equal(["Inventory.ItemType.Armor.Light"], light.InventoryItemTypeTags);
    }

    [Fact]
    public void Medium_body_matches_extracted_properties()
    {
        ExtractedShieldDefinition medium = ExtractedShieldsCatalog.MediumBody;
        Assert.Equal("MediumBody", medium.Name);
        Assert.Equal("/Game/Pioneer/Items/Armor/MediumBody/DA_Item_Armor_MediumBody", medium.DataAssetPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/MediumBody/BP_Item_Armor_MediumBody", medium.BlueprintPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/MediumBody/BP_Item_Armor_MediumBody.BP_Item_Armor_MediumBody_C", medium.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Armor/MediumBody/SM_Armor_01_Default_Medium_Pickup.SM_Armor_01_Default_Medium_Pickup", medium.DefaultPickupMesh);
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_Base_MediumArmor.DA_CP_Backpack_Alpha_Base_MediumArmor", medium.PartPath);
        Assert.Equal(7.0, medium.Weight);
        Assert.Equal(2, medium.VisualArmorType);
        Assert.Equal(70.0, medium.MaxArmorHealth);
        Assert.Equal(0.425, medium.DamageMitigationPerPlate);
        Assert.Null(medium.DurabilityLossFromArmorDamage);
        Assert.Equal("DialogueBucketParameter.Item.MediumArmor", medium.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.Mid"], medium.DropTags);
        Assert.NotNull(medium.DisplayTags);
        Assert.Equal(["UI.ItemClassification.Category.Armor"], medium.DisplayTags.Value);
        Assert.Equal(["Inventory.ItemType.Armor.Medium"], medium.InventoryItemTypeTags);
    }

    [Fact]
    public void Heavy_body_matches_extracted_properties()
    {
        ExtractedShieldDefinition heavy = ExtractedShieldsCatalog.HeavyBody;
        Assert.Equal("HeavyBody", heavy.Name);
        Assert.Equal("/Game/Pioneer/Items/Armor/HeavyBody/DA_Item_Armor_HeavyBody", heavy.DataAssetPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/HeavyBody/BP_Item_Armor_HeavyBody", heavy.BlueprintPackage);
        Assert.Equal("/Game/Pioneer/Items/Armor/HeavyBody/BP_Item_Armor_HeavyBody.BP_Item_Armor_HeavyBody_C", heavy.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Armor/HeavyBody/SM_Armor_01_Default_Heavy_Pickup.SM_Armor_01_Default_Heavy_Pickup", heavy.DefaultPickupMesh);
        Assert.Equal("/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_HeavyArmor.DA_CP_Backpack_Alpha_HeavyArmor", heavy.PartPath);
        Assert.Equal(9.0, heavy.Weight);
        Assert.Equal(3, heavy.VisualArmorType);
        Assert.Equal(90.0, heavy.MaxArmorHealth);
        Assert.Equal(0.525, heavy.DamageMitigationPerPlate);
        Assert.Equal(0.15, heavy.DurabilityLossFromArmorDamage);
        Assert.Equal("DialogueBucketParameter.Item.HeavyArmor", heavy.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.High"], heavy.DropTags);
        Assert.Null(heavy.DisplayTags);
        Assert.Equal(["Inventory.ItemType.Armor.Heavy"], heavy.InventoryItemTypeTags);
    }
}
