using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch11CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch11Catalog.PackageCount);
        Assert.Equal(33, ItemsOutpostBatch11Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch11Catalog.CompleteExportCount);
        Assert.Equal(8, ItemsOutpostBatch11Catalog.UndecodedExportCount);

        Assert.Equal(8, ItemsOutpostBatch11Catalog.PersistenceEntries.Count);
        Assert.Equal(9, ItemsOutpostBatch11Catalog.FurnitureEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch11Catalog.UiMetadataEntries.Count);
        Assert.Equal(8, ItemsOutpostBatch11Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch11Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch11Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch11Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch11Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch11Catalog.ExportCount,
            completeCount + ItemsOutpostBatch11Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimTagsAndAssetIds()
    {
        Assert.All(ItemsOutpostBatch11Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Items/Outpost/", entry.PackagePath, StringComparison.Ordinal);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
        });

        ItemsOutpostBatch11PersistenceEntry shelvesA = ItemsOutpostBatch11Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Shelves_02_A");
        Assert.Equal("Online.Item.OutpostFurniture.Shelves_02_A", shelvesA.IdentifierTagName);
        Assert.Equal(-137346285, shelvesA.AssetId);

        ItemsOutpostBatch11PersistenceEntry bush = ItemsOutpostBatch11Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_South_Forest_Bush_Holly_01_C");
        Assert.Equal("Online.Item.OutpostFurniture.South_Forest_Bush_Holly_01_C", bush.IdentifierTagName);
        Assert.Equal(441667500, bush.AssetId);

        ItemsOutpostBatch11PersistenceEntry stashD = ItemsOutpostBatch11Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_OutpostFurniture_Stash_01_D");
        Assert.Equal("Online.Item.OutpostFurniture.Stash_01_D", stashD.IdentifierTagName);
        Assert.Equal(498674386, stashD.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveSlotsActorClassesAndNullAbsentFields()
    {
        Assert.All(ItemsOutpostBatch11Catalog.FurnitureEntries, entry =>
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
        });

        ItemsOutpostBatch11FurnitureEntry shelvesB = ItemsOutpostBatch11Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_Shelves_02_B");
        Assert.Equal(24, shelvesB.Slots.Count);
        Assert.NotNull(shelvesB.MeshPath);
        Assert.Null(shelvesB.ActorClassPath);

        ItemsOutpostBatch11FurnitureEntry bush = ItemsOutpostBatch11Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_South_Forest_Bush_Holly_01_C");
        Assert.Equal(1, bush.ItemType);
        Assert.False(bush.AutomaticallyCalculateSizeTags);
        Assert.Null(bush.MeshPath);
        Assert.NotNull(bush.ActorClassPath);
        Assert.EndsWith(".BP_South_Forest_Bush_Holly_01_C_C", bush.ActorClassPath, StringComparison.Ordinal);
        Assert.Empty(bush.Slots);

        ItemsOutpostBatch11FurnitureEntry dresser = ItemsOutpostBatch11Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_OutpostFurniture_VenetianDresser_01_A");
        Assert.Equal(1, dresser.ItemType);
        Assert.Null(dresser.MeshPath);
        Assert.NotNull(dresser.ActorClassPath);
        Assert.EndsWith(".BP_VenetianDresser_01_A_Outpost_C", dresser.ActorClassPath, StringComparison.Ordinal);
        Assert.Equal(3, dresser.Slots.Count);
    }

    [Fact]
    public void UiMetadataAndUndecodedExportsPreserveNullFields()
    {
        Assert.All(ItemsOutpostBatch11Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.IconPath);
            Assert.NotNull(entry.DisplayName);
            Assert.Equal("StringTableEntry", entry.DisplayName.History);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Outpost_Furniture.ST_Outpost_Furniture", entry.DisplayName.Namespace);
            Assert.False(string.IsNullOrWhiteSpace(entry.DisplayName.Key));
            Assert.Null(entry.DisplayName.Source);
            Assert.NotEmpty(entry.DisplayTags);
            Assert.NotNull(entry.QualityLevel);
        });

        ItemsOutpostBatch11UiMetadataEntry sofa = ItemsOutpostBatch11Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_Sofa_01_A");
        Assert.Contains("UI.ItemClassification.Category.Furniture.Seating", sofa.DisplayTags);
        Assert.Equal(4, sofa.QualityLevel);

        ItemsOutpostBatch11UiMetadataEntry bush = ItemsOutpostBatch11Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_OutpostFurniture_South_Forest_Bush_Holly_01_C");
        Assert.Contains("UI.ItemClassification.Category.Furniture.Decoration", bush.DisplayTags);
        Assert.Equal(4, bush.QualityLevel);

        Assert.All(ItemsOutpostBatch11Catalog.UndecodedExports, entry =>
        {
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
            Assert.Null(entry.Properties);
            Assert.True(entry.SerialSize > 0);
        });
    }
}
