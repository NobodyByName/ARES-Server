using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all five extracted underbarrel grip weapon mod definitions from <c>next-batch-weapon-mods-6.json</c> and explicit nulls.</summary>
public sealed class ExtractedUnderBarrelGripModsTests
{
    [Fact]
    public void All_contains_five_distinct_underbarrel_grips_with_shared_metadata_and_explicit_nulls()
    {
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Length);
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Select(item => item.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Select(item => item.BlueprintPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Select(item => item.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Select(item => item.ItemClass).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ExtractedUnderBarrelGripMods.All.Select(item => item.DialogueObjectTag).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ExtractedUnderBarrelGripMods.All, item =>
        {
            Assert.Equal(8, item.ItemCategory);
            Assert.Equal(1, item.Purpose);
            Assert.Equal(2, item.DevelopmentAvailability);
            Assert.True(item.HasGeneratedBakedModifiers);
            Assert.Equal(-26, item.VisualizedAssetImport);
            Assert.Equal(["Inventory.ItemType.Modification.Firearm.UnderBarrel"], item.InventoryItemTypeTags);
            Assert.Equal(["Item.Drop.Type.Equipment", "Item.Drop.Type.Consumable"], item.StaticLootAvoidGroups);
            Assert.Equal(["Online.Release.Base"], item.Tags);
            Assert.False(string.IsNullOrEmpty(item.DefaultPickupMesh));
            Assert.Null(item.ItemDataAssetPath);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.PickupEffectsPath);
            Assert.Null(item.DropEffectsPath);
            Assert.True(item.BlueprintCdoReadComplete);
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void Angled_grip_03_matches_extracted_modifiers()
    {
        ExtractedUnderBarrelGripModDefinition grip = ExtractedUnderBarrelGripMods.UnderBarrelAngledGrip03;

        Assert.Equal("UnderBarrel_AngledGrip_03", grip.Name);
        Assert.Equal(
            "/Game/Pioneer/Items/WeaponMod/UnderBarrel_AngledGrip_03/SM_UnderBarrel_AngledGrip_03.SM_UnderBarrel_AngledGrip_03",
            grip.DefaultPickupMesh);
        Assert.Equal(0.75, grip.Weight);
        Assert.Equal("DialogueBucketParameter.Item.Mod.AngledGripIII", grip.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], grip.DropTags);
        Assert.Equal(8, grip.VisualStatStabilityAdd);
        Assert.Equal(-4, grip.VisualStatAgilityAdd);
        Assert.Equal(0.6, grip.HorizontalRecoilAddMultiply);
        Assert.Null(grip.VerticalRecoilAddMultiply);
        Assert.Equal(0.7, grip.ZoomSpeedAddMultiply);
        Assert.Equal(65664, grip.BakedModifiersBitMask);
    }

    [Fact]
    public void Horizontal_grip_01_uses_foldable_grip_package_and_matches_extracted_modifiers()
    {
        ExtractedUnderBarrelGripModDefinition grip = ExtractedUnderBarrelGripMods.UnderBarrelHorizontalGrip01;

        Assert.Equal("UnderBarrel_HorizontalGrip_01", grip.Name);
        Assert.Equal(
            "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01",
            grip.BlueprintPackage);
        Assert.Equal(
            "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/DA_Item_WeaponMod_UnderBarrel_HorizontalGrip_01",
            grip.DataAssetPackage);
        Assert.Equal(
            "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01.BP_Item_WeaponMod_UnderBarrel_HorizontalGrip_01_C",
            grip.ItemClass);
        Assert.Equal(
            "/Game/Pioneer/Items/WeaponMod/UnderBarrel_FoldableGrip_01/SM_UnderBarrel_HorizontalGrip_01_A.SM_UnderBarrel_HorizontalGrip_01_A",
            grip.DefaultPickupMesh);
        Assert.Equal(0.5, grip.Weight);
        Assert.Equal("DialogueBucketParameter.Item.Mod.HorizontalGrip", grip.DialogueObjectTag);
        Assert.Equal(["Item.Drop.Tier.High", "Item.Drop.Type.Equipment.Modification.Weapon"], grip.DropTags);
        Assert.Equal(10, grip.VisualStatStabilityAdd);
        Assert.Equal(-4, grip.VisualStatAgilityAdd);
        Assert.Equal(0.7, grip.HorizontalRecoilAddMultiply);
        Assert.Equal(0.7, grip.VerticalRecoilAddMultiply);
        Assert.Equal(0.7, grip.ZoomSpeedAddMultiply);
        Assert.Equal(65920, grip.BakedModifiersBitMask);
    }

    [Fact]
    public void Vertical_grips_match_extracted_modifiers_and_leave_absent_fields_null()
    {
        ExtractedUnderBarrelGripModDefinition[] grips =
        [
            ExtractedUnderBarrelGripMods.UnderBarrelVerticalGrip01,
            ExtractedUnderBarrelGripMods.UnderBarrelVerticalGrip02,
            ExtractedUnderBarrelGripMods.UnderBarrelVerticalGrip03,
        ];

        Assert.Equal([0.25, 0.5, 0.75], grips.Select(item => item.Weight));
        Assert.Equal([4, 6, 8], grips.Select(item => item.VisualStatStabilityAdd));
        Assert.Equal([null, null, -4], grips.Select(item => item.VisualStatAgilityAdd));
        Assert.Equal([0.8, 0.7, 0.6], grips.Select(item => item.VerticalRecoilAddMultiply));
        Assert.Equal([null, null, 0.7], grips.Select(item => item.ZoomSpeedAddMultiply));
        Assert.Equal([256, 256, 65792], grips.Select(item => item.BakedModifiersBitMask));
        Assert.Equal(["Item.Drop.Tier.Low", "Item.Drop.Tier.Mid", "Item.Drop.Tier.High"], grips.Select(item => item.DropTags[0]));

        Assert.All(grips, item =>
        {
            Assert.Null(item.HorizontalRecoilAddMultiply);
        });
    }
}
