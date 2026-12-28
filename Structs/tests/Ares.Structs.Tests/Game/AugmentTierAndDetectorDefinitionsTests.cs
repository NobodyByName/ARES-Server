using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class AugmentTierAndDetectorDefinitionsTests
{
    [Fact]
    public void CatalogContainsAllTenAugmentsWithUniqueNames()
    {
        IReadOnlyList<AugmentTierDefinition> augments = AugmentTierAndDetectorDefinitions.Augments;

        Assert.Equal(10, augments.Count);
        Assert.Equal(10, augments.Select(a => a.TechnicalName).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void AllAugmentsShareExtractedBaseMetadata()
    {
        foreach (AugmentTierDefinition augment in AugmentTierAndDetectorDefinitions.Augments)
        {
            Assert.Equal(21, augment.ItemCategory);
            Assert.Equal(10, augment.Purpose);
            Assert.False(augment.CanDrop);
            Assert.Equal("DialogueBucketParameter.Item.Augment", augment.DialogueObjectTag);
            Assert.Equal(["Inventory.ItemType.Augment"], augment.InventoryItemTypeTags);
            Assert.Equal(["Online.Release.Base"], augment.Tags);
            Assert.Equal(2, augment.DevelopmentAvailability);
            Assert.EndsWith("_C", augment.ItemClass, StringComparison.Ordinal);
            Assert.StartsWith("/Game/Pioneer/Items/Augment/", augment.DefaultPickupMesh, StringComparison.Ordinal);
        }
    }

    [Theory]
    [InlineData("DA_Item_Augment_Looting_FreeLoadout", 35d, 1d, false)]
    [InlineData("DA_Item_Augment_Looting_T1", null, 1d, true)]
    [InlineData("DA_Item_Augment_Looting_T2", 60d, 2d, true)]
    [InlineData("DA_Item_Augment_Combat_T1", 45d, 2d, true)]
    [InlineData("DA_Item_Augment_Combat_T2", 55d, 3d, true)]
    [InlineData("DA_Item_Augment_Utility_T1", 40d, 2d, true)]
    [InlineData("DA_Item_Augment_Utility_T2", 45d, 2d, true)]
    [InlineData("DA_Item_Augment_Looting_T3_Cautious", 70d, 3d, true)]
    [InlineData("DA_Item_Augment_Utility_T3_Defensive", 60d, 5d, true)]
    [InlineData("DA_Item_Augment_Utility_T3_Healing", 55d, 4d, true)]
    public void AugmentWeightsAndMaterialOverridePresenceMatchExtractedAssets(
        string technicalName,
        double? expectedMaxWeight,
        double expectedWeight,
        bool hasMaterialOverrides)
    {
        AugmentTierDefinition augment = AugmentTierAndDetectorDefinitions.Augments
            .Single(a => a.TechnicalName == technicalName);

        Assert.Equal(expectedMaxWeight, augment.MaxWeight);
        Assert.Equal(expectedWeight, augment.Weight);
        Assert.Equal(hasMaterialOverrides, augment.MaterialOverrides is not null);
        if (hasMaterialOverrides)
        {
            Assert.Equal(2, augment.MaterialOverrides!.Count);
        }
    }

    [Theory]
    [InlineData(
        "DA_Item_Augment_Looting_T2",
        "DA_CharacterSkill_AntiTickField",
        "/Game/Pioneer/Items/Augment/Looting/Looting_T2/GE_CharacterSkill_AntiTickField.GE_CharacterSkill_AntiTickField_C",
        "CharacterSkillEffect.AutomaticTickDetach")]
    [InlineData(
        "DA_Item_Augment_Looting_T3_Cautious",
        "DA_CharacterSkill_EmergencyADDS",
        "/Game/Pioneer/Items/Augment/Looting/Looting_T3_Cautious/GE_CharacterSkill_EmergencyADDS.GE_CharacterSkill_EmergencyADDS_C",
        "CharacterSkillEffect.ArmorBreakAdrenalineShot")]
    [InlineData(
        "DA_Item_Augment_Utility_T3_Defensive",
        "DA_CharacterSkill_MobileRepair",
        "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Defensive/GE_CharacterSkill_MobileRepair.GE_CharacterSkill_MobileRepair_C",
        "CharacterSkillEffect.MobileRepair")]
    [InlineData(
        "DA_Item_Augment_Utility_T3_Healing",
        "DA_CharacterSkill_RevivalTopUp",
        "/Game/Pioneer/Items/Augment/Utility/Utility_T3_Healing/GE_CharacterSkill_RevivalTopUp.GE_CharacterSkill_RevivalTopUp_C",
        "CharacterSkillEffect.RevivalTopUp")]
    public void DecodedAugmentSkillsMatchExtractedGameplayEffects(
        string technicalName,
        string expectedSkillName,
        string expectedEffectClass,
        string expectedGrantedTag)
    {
        AugmentTierDefinition augment = AugmentTierAndDetectorDefinitions.Augments
            .Single(a => a.TechnicalName == technicalName);

        AugmentSkillEffectDefinition skill = Assert.IsType<AugmentSkillEffectDefinition>(augment.AttachedSkill);
        Assert.Equal(expectedSkillName, skill.SkillName);
        Assert.Equal(3, skill.SkillCategory);
        Assert.Equal(0, skill.BelongsToSkillTreeVersion);
        Assert.Equal(2, skill.SkillDevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], skill.SkillTags);
        Assert.Equal(expectedEffectClass, skill.EffectClass);
        Assert.Equal("Infinite", skill.DurationPolicy);
        Assert.Equal(0, skill.Period);
        Assert.True(skill.ExecutePeriodicOnApplication);
        Assert.Equal(["CharacterSkillEffect"], skill.AssetTags);
        Assert.Equal([expectedGrantedTag], skill.GrantedTags);
    }

    [Theory]
    [InlineData("DA_Item_Augment_Looting_FreeLoadout")]
    [InlineData("DA_Item_Augment_Looting_T1")]
    [InlineData("DA_Item_Augment_Combat_T1")]
    [InlineData("DA_Item_Augment_Combat_T2")]
    [InlineData("DA_Item_Augment_Utility_T1")]
    [InlineData("DA_Item_Augment_Utility_T2")]
    public void AugmentsWithoutDecodedSkillsLeaveSkillMetadataNull(string technicalName)
    {
        AugmentTierDefinition augment = AugmentTierAndDetectorDefinitions.Augments
            .Single(a => a.TechnicalName == technicalName);

        Assert.Null(augment.AttachedSkill);
    }

    [Fact]
    public void IntegratedItemsMatchExtractedValuesAndRemainNullElsewhere()
    {
        AugmentTierDefinition cautious = AugmentTierAndDetectorDefinitions.Augments
            .Single(a => a.TechnicalName == "DA_Item_Augment_Looting_T3_Cautious");
        AugmentIntegratedItemDefinition cautiousItem = Assert.IsType<AugmentIntegratedItemDefinition>(cautious.IntegratedItem);
        Assert.Equal(1, cautiousItem.InitialAmount);
        Assert.Equal(1, cautiousItem.MaxAmount);
        Assert.Equal(0, cautiousItem.RegenerationIntervalSeconds);

        AugmentTierDefinition defensive = AugmentTierAndDetectorDefinitions.Augments
            .Single(a => a.TechnicalName == "DA_Item_Augment_Utility_T3_Defensive");
        AugmentIntegratedItemDefinition defensiveItem = Assert.IsType<AugmentIntegratedItemDefinition>(defensive.IntegratedItem);
        Assert.Equal(0, defensiveItem.InitialAmount);
        Assert.Equal(1, defensiveItem.MaxAmount);
        Assert.Equal(120, defensiveItem.RegenerationIntervalSeconds);

        IEnumerable<AugmentTierDefinition> others = AugmentTierAndDetectorDefinitions.Augments
            .Where(a => a.TechnicalName is not "DA_Item_Augment_Looting_T3_Cautious" and not "DA_Item_Augment_Utility_T3_Defensive");
        Assert.All(others, augment => Assert.Null(augment.IntegratedItem));
    }

    [Fact]
    public void MetalDetector01MatchesExtractedDataAsset()
    {
        MetalDetectorDefinition detector = AugmentTierAndDetectorDefinitions.MetalDetector01;

        Assert.Equal("DA_Item_MetalDetector_01", detector.TechnicalName);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Gadget_MetalDetector_01.BP_Gadget_MetalDetector_01_C", detector.ItemClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/BP_Actor_MetalDetector_01.BP_Actor_MetalDetector_01_C", detector.ItemActorClass);
        Assert.Equal("/Game/Pioneer/Items/Gadgets/MetalDetector_01/SM_MetalDetector_01_A.SM_MetalDetector_01_A", detector.DefaultPickupMesh);
        Assert.Equal(1, detector.Weight);
        Assert.Equal(9, detector.ItemCategory);
        Assert.Equal(1, detector.Purpose);
        Assert.Null(detector.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.DockmastersDetector", detector.DialogueObjectTag);
        Assert.Equal(0.2, detector.UnequipTime);
        Assert.Equal(0.2, detector.UnequipTimeToItems);
        Assert.Equal(0.35, detector.EquipTime);
        Assert.Equal(0.005, detector.DurabilityConsumedOnUse);
        Assert.Equal(0.0025, detector.DurabilityConsumedPerSecondWhileUsed);
        Assert.Equal("Fire", detector.ContextActionName);
        Assert.Equal("ID_INGAMEINTERACTIONS_USE", detector.ContextActionKey);
        Assert.Equal(5, detector.OnUseEffectPositionSource);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], detector.DropTags);
        Assert.Equal(["Inventory.ItemType.Gadget"], detector.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.1.26"], detector.Tags);
        Assert.Equal(2, detector.DevelopmentAvailability);
    }
}
