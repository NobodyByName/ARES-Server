using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-augment-1.json</c> and explicit nulls.</summary>
public sealed class ItemsAugmentBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_across_four_groups()
    {
        int total =
            ItemsAugmentBatch1Catalog.AugmentPersistenceEntries.Length +
            ItemsAugmentBatch1Catalog.SkillPersistenceEntries.Length +
            ItemsAugmentBatch1Catalog.AugmentUiMetaDataEntries.Length +
            ItemsAugmentBatch1Catalog.SkillUiMetaDataEntries.Length;

        Assert.Equal(25, total);
        Assert.Equal(9, ItemsAugmentBatch1Catalog.AugmentPersistenceEntries.Length);
        Assert.Equal(4, ItemsAugmentBatch1Catalog.SkillPersistenceEntries.Length);
        Assert.Equal(8, ItemsAugmentBatch1Catalog.AugmentUiMetaDataEntries.Length);
        Assert.Equal(4, ItemsAugmentBatch1Catalog.SkillUiMetaDataEntries.Length);
    }

    [Fact]
    public void Persistence_entries_preserve_exact_tags_and_asset_ids()
    {
        Assert.Equal(13,
            ItemsAugmentBatch1Catalog.AugmentPersistenceEntries
                .Concat(ItemsAugmentBatch1Catalog.SkillPersistenceEntries)
                .Select(e => e.AssetId)
                .Distinct()
                .Count());

        ItemsAugmentBatch1PersistenceDefinition antiTick = ItemsAugmentBatch1Catalog.SkillPersistenceEntries
            .Single(e => e.Name == "DA_Persistence_CharacterSkill_AntiTickField");
        Assert.Equal("Online.Skills.AutomaticTickDetach", antiTick.IdentifierTag);
        Assert.Equal(888005088, antiTick.AssetId);
    }

    [Fact]
    public void Ui_metadata_leaves_undecoded_exports_unresolved_refs_absent_modifiers_and_empty_sources_null()
    {
        Assert.All(ItemsAugmentBatch1Catalog.AugmentUiMetaDataEntries, meta =>
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Equal("UIGameplayItemMetaDataItem_0", meta.SubExportName);
            Assert.Equal(-10, meta.PersistenceDataAssetImport);
            Assert.Null(meta.PersistenceDataAssetPath);
            Assert.Null(meta.ItemNameSource);
            Assert.Null(meta.DescriptionSource);
            Assert.Equal(["UI.ItemClassification.Category.Augment"], meta.DisplayTags);
        });

        foreach (ItemsAugmentBatch1SkillUiMetaDataDefinition meta in ItemsAugmentBatch1Catalog.SkillUiMetaDataEntries)
        {
            Assert.Null(meta.UndecodedPrimaryMetaData);
            Assert.Equal("UICharacterSkillMetaDataItem_0", meta.SubExportName);
            Assert.Equal(-9, meta.PersistenceDataAssetImport);
            Assert.Null(meta.PersistenceDataAssetPath);
            Assert.Null(meta.DisplayNameSource);
            Assert.Null(meta.DescriptionSource);
        }

        ItemsAugmentBatch1SkillUiMetaDataDefinition regen = ItemsAugmentBatch1Catalog.SkillUiMetaDataEntries
            .Single(m => m.Name == "DA_UIMetaData_CharacterSkill_HealthRegen2");
        Assert.Equal(2, regen.FirstModifierValue);
        Assert.Equal(5, regen.SecondModifierValue);
        Assert.Equal(30, regen.ThirdModifierValue);

        ItemsAugmentBatch1SkillUiMetaDataDefinition adds = ItemsAugmentBatch1Catalog.SkillUiMetaDataEntries
            .Single(m => m.Name == "DA_UIMetaData_CharacterSkill_EmergencyADDS");
        Assert.Null(adds.FirstModifierValue);
        Assert.Null(adds.SecondModifierValue);
        Assert.Null(adds.ThirdModifierValue);
    }
}
