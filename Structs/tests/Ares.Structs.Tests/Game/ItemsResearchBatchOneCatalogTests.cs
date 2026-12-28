using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsResearchBatchOneCatalogTests
{
    [Fact]
    public void Persistence_assets_match_all_fifteen_extracted_packages()
    {
        Assert.Equal(15, ItemsResearchBatchOneCatalog.PersistenceAssets.Length);
        foreach (ResearchBatchOnePersistenceDefinition asset in ItemsResearchBatchOneCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Research/Ascended_", asset.PackagePath);
            Assert.StartsWith("Online.Item.Research.Ascended_", asset.IdentifierTag);
            Assert.NotEqual(0, asset.AssetId);
        }
    }

    [Fact]
    public void Ui_metadata_assets_keep_outer_exports_unresolved_refs_and_empty_strings_null()
    {
        Assert.Equal(15, ItemsResearchBatchOneCatalog.UiMetaDataAssets.Length);
        foreach (ResearchBatchOneUiMetaDataDefinition asset in ItemsResearchBatchOneCatalog.UiMetaDataAssets)
        {
            Assert.StartsWith("/Game/Pioneer/Items/Research/Ascended_", asset.PackagePath);
            Assert.Equal("ScriptImport:2b79c39079edd6b7", asset.OuterClassImport);
            Assert.Null(asset.OuterProperties);
            Assert.Null(asset.PersistenceDataAssetPath);
            Assert.NotNull(asset.ItemNameKey);
            Assert.Null(asset.ItemNameSource);
            Assert.NotNull(asset.DescriptionKey);
            Assert.Null(asset.DescriptionSource);
            Assert.Contains("UI.ItemClassification.Category.Research", asset.DisplayTags);
            Assert.NotNull(asset.TinyIconPath);
        }
    }

    [Fact]
    public void Traits_preserve_verbatim_keys_and_modifier_values()
    {
        ResearchBatchOneUiMetaDataDefinition antiShield = Assert.Single(
            ItemsResearchBatchOneCatalog.UiMetaDataAssets,
            a => a.Name == "DA_UIMetaData_Research_Ascended_AntiShield");
        ResearchBatchOneTraitDefinition trait = Assert.Single(antiShield.Traits);
        Assert.Equal(1, trait.DisplayType);
        Assert.Null(trait.HeaderTextKey);
        Assert.Equal("ST_ITEMNAME_ACSENDEDUPGRADE_ANTISHIELD", trait.DescriptionTextKey);
    }
}
