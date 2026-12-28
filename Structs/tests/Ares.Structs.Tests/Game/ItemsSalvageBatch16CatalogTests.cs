using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch16CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch16Catalog.PackageCount);
        Assert.Equal(28, ItemsSalvageBatch16Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch16Catalog.CompleteExportCount);
        Assert.Equal(3, ItemsSalvageBatch16Catalog.UndecodedExportCount);
        Assert.Equal(22, ItemsSalvageBatch16Catalog.PersistenceEntries.Count);
        Assert.Equal(3, ItemsSalvageBatch16Catalog.UiMetadataEntries.Count);
        Assert.Equal(3, ItemsSalvageBatch16Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntries_HaveUniqueNamesAndExactSampleValues()
    {
        Assert.Equal(
            ItemsSalvageBatch16Catalog.PersistenceEntries.Count,
            ItemsSalvageBatch16Catalog.PersistenceEntries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());

        ItemsSalvageBatch16PersistenceEntry apollo = Assert.Single(
            ItemsSalvageBatch16Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_Salvage_Meta_Item_Apollo01");
        Assert.Equal("Online.Item.Salvage.Meta_Item_Apollo01", apollo.IdentifierTagName);
        Assert.Equal(1364087612, apollo.AssetId);

        ItemsSalvageBatch16PersistenceEntry shani03 = Assert.Single(
            ItemsSalvageBatch16Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_Salvage_Meta_Item_Shani03");
        Assert.Equal("Online.Item.Salvage.Meta_Item_Shani03", shani03.IdentifierTagName);
        Assert.Equal(-2127209349, shani03.AssetId);

        ItemsSalvageBatch16PersistenceEntry mod = Assert.Single(
            ItemsSalvageBatch16Catalog.PersistenceEntries,
            e => e.AssetName == "DA_Persistence_Salvage_ModComponents");
        Assert.Equal("Online.Item.Salvage.ModComponents", mod.IdentifierTagName);
        Assert.Equal(464233263, mod.AssetId);
    }

    [Fact]
    public void UiMetadataEntries_PreserveNullUnresolvedFieldsAndVerbatimIcons()
    {
        foreach (ItemsSalvageBatch16UiMetadataEntry entry in ItemsSalvageBatch16Catalog.UiMetadataEntries)
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.Equal("StringTableEntry", entry.ItemName.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", entry.ItemName.Namespace);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.Equal("StringTableEntry", entry.Description.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", entry.Description.Namespace);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.Equal(entry.IconPath, entry.BigIconPath);
        }

        ItemsSalvageBatch16UiMetadataEntry brackets = Assert.Single(
            ItemsSalvageBatch16Catalog.UiMetadataEntries,
            e => e.AssetName == "DA_UIMetaData_Salvage_MetalBrackets");
        Assert.Equal(2, brackets.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_METAL_BRACKETS", brackets.ItemName?.Key);
        Assert.Equal("ID_ITEMDESC_RECYCLINGSCRAP", brackets.Description?.Key);
    }

    [Fact]
    public void UndecodedExports_PreserveNullProperties()
    {
        foreach (ItemsSalvageBatch16UndecodedExportEntry entry in ItemsSalvageBatch16Catalog.UndecodedExports)
        {
            Assert.Equal(14, entry.SerialSize);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
        }
    }
}
