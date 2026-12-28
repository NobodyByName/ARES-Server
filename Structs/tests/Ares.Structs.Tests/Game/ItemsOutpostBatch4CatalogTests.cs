using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsOutpostBatch4CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, ItemsOutpostBatch4Catalog.PackageCount);
        Assert.Equal(37, ItemsOutpostBatch4Catalog.ExportCount);
        Assert.Equal(25, ItemsOutpostBatch4Catalog.CompleteExportCount);
        Assert.Equal(12, ItemsOutpostBatch4Catalog.UndecodedExportCount);

        Assert.Equal(7, ItemsOutpostBatch4Catalog.PersistenceEntries.Count);
        Assert.Equal(6, ItemsOutpostBatch4Catalog.FurnitureEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch4Catalog.UiMetadataEntries.Count);
        Assert.Equal(12, ItemsOutpostBatch4Catalog.UndecodedExports.Count);

        int completeCount = ItemsOutpostBatch4Catalog.PersistenceEntries.Count
            + ItemsOutpostBatch4Catalog.FurnitureEntries.Count
            + ItemsOutpostBatch4Catalog.UiMetadataEntries.Count;
        Assert.Equal(ItemsOutpostBatch4Catalog.CompleteExportCount, completeCount);
        Assert.Equal(
            ItemsOutpostBatch4Catalog.ExportCount,
            completeCount + ItemsOutpostBatch4Catalog.UndecodedExports.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimIds()
    {
        ItemsOutpostBatch4PersistenceEntry resTable01 = ItemsOutpostBatch4Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_Res_Table_01_A_Persistence");
        Assert.Equal("Online.Outpost.Furniture.Res_Table_01_A", resTable01.IdentifierTagName);
        Assert.Equal(1692859528, resTable01.AssetId);

        ItemsOutpostBatch4PersistenceEntry wrhChair = ItemsOutpostBatch4Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_Wrh_Chair_01_A_Persistence");
        Assert.Equal("Online.Outpost.Furniture.Wrh_Chair_01_A", wrhChair.IdentifierTagName);
        Assert.Equal(-580815802, wrhChair.AssetId);
    }

    [Fact]
    public void FurnitureEntriesPreserveDecodedFieldsAndNullUnresolvedRefs()
    {
        Assert.All(ItemsOutpostBatch4Catalog.FurnitureEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Outpost.ItemType.Furniture.Floor", entry.Tags);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            if (entry.Slots is not null)
            {
                Assert.All(entry.Slots, slot => Assert.Null(slot.SlotDataAsset));
            }
        });

        ItemsOutpostBatch4FurnitureEntry wrhChair = ItemsOutpostBatch4Catalog.FurnitureEntries
            .Single(e => e.AssetName == "DA_Outpost_Furniture_Wrh_Chair_01_A");
        Assert.Equal(1, wrhChair.ItemType);
        Assert.Null(wrhChair.MeshPath);
        Assert.NotNull(wrhChair.ActorClassPath);
        Assert.Equal(false, wrhChair.AutomaticallyCalculateSizeTags);
        Assert.NotNull(wrhChair.OffsetTransform);
        Assert.NotNull(wrhChair.AnimationOffset);
        Assert.NotNull(wrhChair.CharacterAnimationsPath);

        Assert.Equal(22, ItemsOutpostBatch4Catalog.FurnitureEntries.Sum(e => e.Slots?.Count ?? 0));
    }

    [Fact]
    public void UiMetadataEntriesPreserveQualityLevelsAndNullSources()
    {
        Assert.All(ItemsOutpostBatch4Catalog.UiMetadataEntries, entry =>
        {
            Assert.Null(entry.PersistenceDataAsset);
            Assert.NotNull(entry.DisplayName);
            Assert.Null(entry.DisplayName.Source);
        });

        ItemsOutpostBatch4UiMetadataEntry armchair = ItemsOutpostBatch4Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Outpost_Furniture_Res_Armchair_01_A");
        Assert.Equal(5, armchair.QualityLevel);
        Assert.Equal("ID_OUTPOST_FURNITURE_RES_ARMCHAIR_01_A", armchair.DisplayName?.Key);

        ItemsOutpostBatch4UiMetadataEntry cmrTable = ItemsOutpostBatch4Catalog.UiMetadataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_Outpost_Furniture_Cmr_Table_02_A");
        Assert.Equal(4, cmrTable.QualityLevel);
    }

    [Fact]
    public void UndecodedOuterExportsRemainExplicitlyNull()
    {
        Assert.All(ItemsOutpostBatch4Catalog.UndecodedExports, entry =>
        {
            Assert.Null(entry.Properties);
            Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", entry.SchemaStatus);
        });
    }
}
