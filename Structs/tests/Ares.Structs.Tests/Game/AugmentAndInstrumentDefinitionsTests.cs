using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class AugmentAndInstrumentDefinitionsTests
{
    [Fact]
    public void Catalog_contains_the_six_augments_and_five_instruments()
    {
        Assert.Equal(6, AugmentAndInstrumentDefinitions.Augments.Count);
        Assert.Equal(
            [
                "DA_Item_Augment_Combat_T3_Aggressive",
                "DA_Item_Augment_Combat_T3_Flanking",
                "DA_Item_Augment_Looting_T3_DBNO",
                "DA_Item_Augment_Raider_T4_Revival",
                "DA_Item_Augment_Raider_T4_Safekeeper",
                "DA_Item_Augment_Utility_T3_Smoke",
            ],
            AugmentAndInstrumentDefinitions.Augments.Select(a => a.TechnicalName));

        Assert.Equal(5, AugmentAndInstrumentDefinitions.Instruments.Count);
        Assert.Equal(
            ["AcousticGuitar", "Banjo", "Flute", "Harmonica", "Shaker"],
            AugmentAndInstrumentDefinitions.Instruments.Select(i => i.TechnicalName));
    }

    [Fact]
    public void T3_skill_augments_match_extracted_properties()
    {
        AugmentDataAssetDefinition aggressive = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Combat_T3_Aggressive");
        Assert.Equal("/Game/Pioneer/Items/Augment/Combat/Combat_T3_Aggressive/BP_Item_Augment_Combat_T3_Aggressive.BP_Item_Augment_Combat_T3_Aggressive_C", aggressive.ItemClass);
        Assert.Equal(65, aggressive.MaxWeight);
        Assert.Equal(5, aggressive.Weight);
        Assert.Equal(21, aggressive.ItemCategory);
        Assert.Equal(10, aggressive.Purpose);
        Assert.False(aggressive.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Augment", aggressive.DialogueObjectTag);
        Assert.Equal(["Inventory.ItemType.Augment"], aggressive.InventoryItemTypeTags);
        Assert.Equal(["Online.Release.Base"], aggressive.Tags);
        Assert.Equal(2, aggressive.DevelopmentAvailability);
        Assert.Equal("DA_CharacterSkill_HealthRegen2", aggressive.AttachedSkillName);
        Assert.Equal(3, aggressive.AttachedSkillCategory);
        Assert.Equal(0, aggressive.BelongsToSkillTreeVersion);
        Assert.Equal(2, aggressive.SkillDevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], aggressive.SkillTags);
        Assert.Null(aggressive.IntegratedItem);

        AugmentDataAssetDefinition flanking = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Combat_T3_Flanking");
        Assert.Equal("/Game/Pioneer/Items/Augment/Combat/Combat_T3_Flanking/BP_Item_Augment_Combat_T3_Flanking.BP_Item_Augment_Combat_T3_Flanking_C", flanking.ItemClass);
        Assert.Equal(60, flanking.MaxWeight);
        Assert.Equal(3, flanking.Weight);
        Assert.Equal("DA_CharacterSkill_Quickdraw", flanking.AttachedSkillName);
        Assert.Equal(3, flanking.AttachedSkillCategory);
        Assert.Equal(0, flanking.BelongsToSkillTreeVersion);
        Assert.Equal(2, flanking.SkillDevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], flanking.SkillTags);
        Assert.Null(flanking.IntegratedItem);

        AugmentDataAssetDefinition dbno = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Looting_T3_DBNO");
        Assert.Equal("/Game/Pioneer/Items/Augment/Looting/Looting_T3_DBNO/BP_Item_Augment_Looting_T3_DBNO.BP_Item_Augment_Looting_T3_DBNO_C", dbno.ItemClass);
        Assert.Equal(80, dbno.MaxWeight);
        Assert.Equal(4, dbno.Weight);
        Assert.Equal("DA_CharacterSkill_FullBodyTourniquet", dbno.AttachedSkillName);
        Assert.Equal(3, dbno.AttachedSkillCategory);
        Assert.Equal(0, dbno.BelongsToSkillTreeVersion);
        Assert.Equal(2, dbno.SkillDevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], dbno.SkillTags);
        Assert.Null(dbno.IntegratedItem);
    }

    [Fact]
    public void T4_and_smoke_augments_match_extracted_properties_and_leave_absent_fields_null()
    {
        AugmentDataAssetDefinition revival = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Raider_T4_Revival");
        Assert.Equal("/Game/Pioneer/Items/Augment/T4/Raider_T4_Revival/BP_Item_Augment_Raider_T4_Revival.BP_Item_Augment_Raider_T4_Revival_C", revival.ItemClass);
        Assert.Equal(65, revival.MaxWeight);
        Assert.Equal(3, revival.Weight);
        Assert.Equal(["Online.Release.1.13"], revival.Tags);
        Assert.Null(revival.AttachedSkillName);
        Assert.Null(revival.AttachedSkillCategory);
        Assert.Null(revival.BelongsToSkillTreeVersion);
        Assert.Null(revival.SkillDevelopmentAvailability);
        Assert.Null(revival.SkillTags);
        Assert.NotNull(revival.IntegratedItem);
        Assert.Equal(1, revival.IntegratedItem.InitialAmount);
        Assert.Equal(1, revival.IntegratedItem.MaxAmount);
        Assert.Equal(240, revival.IntegratedItem.RegenerationIntervalSeconds);

        AugmentDataAssetDefinition safekeeper = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Raider_T4_Safekeeper");
        Assert.Equal("/Game/Pioneer/Items/Augment/T4/Raider_T4_Safekeeper/BP_Item_Augment_Raider_T4_Safekeeper.BP_Item_Augment_Raider_T4_Safekeeper_C", safekeeper.ItemClass);
        Assert.Equal(65, safekeeper.MaxWeight);
        Assert.Equal(5, safekeeper.Weight);
        Assert.Equal(["Online.Release.1.13"], safekeeper.Tags);
        Assert.Null(safekeeper.AttachedSkillName);
        Assert.Null(safekeeper.IntegratedItem);

        AugmentDataAssetDefinition smoke = AugmentAndInstrumentDefinitions.Augments.Single(a => a.TechnicalName == "DA_Item_Augment_Utility_T3_Smoke");
        Assert.Equal("/Game/Pioneer/Items/Augment/Utility/Utility_T3_Smoke/BP_Item_Augment_Utility_T3_Smoke.BP_Item_Augment_Utility_T3_Smoke_C", smoke.ItemClass);
        Assert.Null(smoke.MaxWeight);
        Assert.Equal(4, smoke.Weight);
        Assert.Equal(["Online.Release.1.26"], smoke.Tags);
        Assert.Null(smoke.AttachedSkillName);
        Assert.Null(smoke.IntegratedItem);
    }

    [Fact]
    public void Instruments_match_extracted_properties_and_leave_absent_fields_null()
    {
        foreach (InstrumentGadgetDefinition instrument in AugmentAndInstrumentDefinitions.Instruments)
        {
            Assert.Equal(9, instrument.ItemCategory);
            Assert.Equal(12, instrument.Purpose);
            Assert.Equal(700, instrument.GameplayEffectMaxDistance);
            Assert.False(instrument.DestroyWhenConsumed);
            Assert.Equal(0.2, instrument.UnequipTime);
            Assert.Equal(0.2, instrument.UnequipTimeToItems);
            Assert.Equal("Fire", instrument.ContextActionName);
            Assert.Equal("ID_INTERACTION_PLAY", instrument.ContextActionKey);
            Assert.Equal(["Inventory.ItemType.Gadget"], instrument.InventoryItemTypeTags);
            Assert.Equal(["Quest.Groups.Items.AllInstruments"], instrument.QuestTags);
            Assert.Equal(2, instrument.DevelopmentAvailability);
        }

        InstrumentGadgetDefinition guitar = AugmentAndInstrumentDefinitions.Instruments.Single(i => i.TechnicalName == "AcousticGuitar");
        Assert.Equal("/Game/Pioneer/Items/Gadgets/Instrument_AcousticGuitar/BP_Item_Gadget_Instrument_AcousticGuitar.BP_Item_Gadget_Instrument_AcousticGuitar_C", guitar.ItemClass);
        Assert.Equal(1, guitar.Weight);
        Assert.Null(guitar.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.AcousticGuitar", guitar.DialogueObjectTag);
        Assert.Equal("AI.Audio.Instrument.AcousticGuitar", guitar.NoiseEventGameplayTag);
        Assert.True(guitar.BlockInteractWhilePrimaryUse);
        Assert.Equal(0.8, guitar.EquipTime);
        Assert.Equal(0.8, guitar.ReEquipTimeFromItem);
        Assert.Equal(0.8, guitar.VolumeMultiplier);
        Assert.Equal(9, guitar.MusicPartCount);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget", "Item.Drop.Rarity.05Legendary"], guitar.DropTags);
        Assert.Null(guitar.StaticLootAvoidGroups);
        Assert.Equal(["Online.Release.1.2"], guitar.Tags);

        InstrumentGadgetDefinition banjo = AugmentAndInstrumentDefinitions.Instruments.Single(i => i.TechnicalName == "Banjo");
        Assert.Equal(1, banjo.Weight);
        Assert.False(banjo.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Banjo", banjo.DialogueObjectTag);
        Assert.Equal("AI.Audio.Instrument.Banjo", banjo.NoiseEventGameplayTag);
        Assert.True(banjo.BlockInteractWhilePrimaryUse);
        Assert.Equal(0.8, banjo.EquipTime);
        Assert.Equal(0.8, banjo.ReEquipTimeFromItem);
        Assert.Equal(0.9, banjo.VolumeMultiplier);
        Assert.Equal(11, banjo.MusicPartCount);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], banjo.DropTags);
        Assert.Null(banjo.StaticLootAvoidGroups);
        Assert.Equal(["Online.Release.2.0"], banjo.Tags);

        InstrumentGadgetDefinition flute = AugmentAndInstrumentDefinitions.Instruments.Single(i => i.TechnicalName == "Flute");
        Assert.Equal(0.2, flute.Weight);
        Assert.Null(flute.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.PlayableFlute", flute.DialogueObjectTag);
        Assert.Equal("AI.Audio.Instrument.Flute", flute.NoiseEventGameplayTag);
        Assert.Null(flute.BlockInteractWhilePrimaryUse);
        Assert.Equal(0.2, flute.EquipTime);
        Assert.Null(flute.ReEquipTimeFromItem);
        Assert.Equal(0.95, flute.VolumeMultiplier);
        Assert.Equal(13, flute.MusicPartCount);
        Assert.Equal(["Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Trinket"], flute.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], flute.StaticLootAvoidGroups);
        Assert.Equal(["Online.Release.Base", "FE.Actors.RaiderDen.Item.Shelf"], flute.Tags);

        InstrumentGadgetDefinition harmonica = AugmentAndInstrumentDefinitions.Instruments.Single(i => i.TechnicalName == "Harmonica");
        Assert.Equal(0.2, harmonica.Weight);
        Assert.Null(harmonica.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Harmonica", harmonica.DialogueObjectTag);
        Assert.Equal("AI.Audio.Instrument.Harmonica", harmonica.NoiseEventGameplayTag);
        Assert.Null(harmonica.BlockInteractWhilePrimaryUse);
        Assert.Equal(0.2, harmonica.EquipTime);
        Assert.Null(harmonica.ReEquipTimeFromItem);
        Assert.Equal(0.9, harmonica.VolumeMultiplier);
        Assert.Equal(7, harmonica.MusicPartCount);
        Assert.Equal(["Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Trinket"], harmonica.DropTags);
        Assert.Equal(["Item.Drop.Type.Salvage.Trinket"], harmonica.StaticLootAvoidGroups);
        Assert.Equal(["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.2.0"], harmonica.Tags);

        InstrumentGadgetDefinition shaker = AugmentAndInstrumentDefinitions.Instruments.Single(i => i.TechnicalName == "Shaker");
        Assert.Equal(0.2, shaker.Weight);
        Assert.False(shaker.CanDrop);
        Assert.Equal("DialogueBucketParameter.Item.Shaker", shaker.DialogueObjectTag);
        Assert.Equal("AI.Audio.Instrument.Shaker", shaker.NoiseEventGameplayTag);
        Assert.Null(shaker.BlockInteractWhilePrimaryUse);
        Assert.Equal(0.2, shaker.EquipTime);
        Assert.Null(shaker.ReEquipTimeFromItem);
        Assert.Equal(0.7, shaker.VolumeMultiplier);
        Assert.Equal(2, shaker.MusicPartCount);
        Assert.Equal(["Item.Drop.Type.Equipment.Gadget"], shaker.DropTags);
        Assert.Null(shaker.StaticLootAvoidGroups);
        Assert.Equal(["Online.Release.1.7"], shaker.Tags);
    }
}
