using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsSalvageBatch21CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsSalvageBatch21Catalog.PackageCount);
        Assert.Equal(36, ItemsSalvageBatch21Catalog.ExportCount);
        Assert.Equal(25, ItemsSalvageBatch21Catalog.CompleteExportCount);
        Assert.Equal(11, ItemsSalvageBatch21Catalog.UndecodedExportCount);

        Assert.Equal(14, ItemsSalvageBatch21Catalog.PersistenceEntries.Count);
        Assert.Equal(11, ItemsSalvageBatch21Catalog.UiMetadataEntries.Count);
        Assert.Equal(11, ItemsSalvageBatch21Catalog.UndecodedExports.Count);

        int completeCount = ItemsSalvageBatch21Catalog.PersistenceEntries.Count
            + ItemsSalvageBatch21Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsSalvageBatch21Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsSalvageBatch21Catalog.ExportCount,
            completeCount + ItemsSalvageBatch21Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(ItemsSalvageBatch21Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Salvage/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsSalvageBatch21PersistenceEntry medicalRecords = ItemsSalvageBatch21Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_Quest_MedicalRecords");
        Assert.Equal("Online.Item.Salvage.Quest_MedicalRecords", medicalRecords.IdentifierTagName);
        Assert.Equal(-1450786023, medicalRecords.AssetId);

        ItemsSalvageBatch21PersistenceEntry rareBooks = ItemsSalvageBatch21Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_Salvage_Quest_RareBooks");
        Assert.Equal("Online.Item.Salvage.Quest_RareBooks", rareBooks.IdentifierTagName);
        Assert.Equal(-1475885807, rareBooks.AssetId);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullsLocalizationAndIcons()
    {
        Assert.All(ItemsSalvageBatch21Catalog.UiMetadataEntries, entry =>
        {
            Assert.Equal("UIGameplayItemMetaDataItem_0", entry.ExportName);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.QualityLevel);
            Assert.NotNull(entry.ItemName);
            Assert.Null(entry.ItemName.Source);
            Assert.NotNull(entry.Description);
            Assert.Null(entry.Description.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.BigIconPath);
        });

        ItemsSalvageBatch21UiMetadataEntry oldReport = ItemsSalvageBatch21Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_Quest_OldReport");
        Assert.NotNull(oldReport.ItemName);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_WorldObjects.ST_WorldObjects", oldReport.ItemName.Namespace);
        Assert.Equal("ID_WORLDOBJECT_BLUEPRINTS_EVERGREEN", oldReport.ItemName.Key);

        ItemsSalvageBatch21UiMetadataEntry preciousCargo = ItemsSalvageBatch21Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_Quest_PreciousCargo");
        Assert.NotNull(preciousCargo.Description);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_ItemNames_QuestItems.ST_ItemNames_QuestItems", preciousCargo.Description.Namespace);
        Assert.Equal("ID_ITEMNAMES_QUESTITEM_PATHOSMODULE_DESC", preciousCargo.Description.Key);
        Assert.Equal("/Game/Pioneer/Items/Salvage/Quest_PreciousCargo/T_UI_Icon_PreciousHardDrive.T_UI_Icon_PreciousHardDrive", preciousCargo.IconPath);

        ItemsSalvageBatch21UiMetadataEntry nomadTech = ItemsSalvageBatch21Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Salvage_Quest_NomadTechItem");
        Assert.Equal("/Game/Pioneer/Core/UI/UI_Elements/Icons/Items/T_UI_Icon-Noicon.T_UI_Icon-Noicon", nomadTech.IconPath);

        Assert.All(ItemsSalvageBatch21Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.Equal(14, entry.SerialSize);
        });
    }
}
