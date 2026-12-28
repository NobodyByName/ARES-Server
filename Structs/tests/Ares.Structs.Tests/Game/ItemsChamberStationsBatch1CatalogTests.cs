using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsChamberStationsBatch1CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedItemsChamberStationsBatch1PackagesAndExports()
    {
        Assert.Equal(25, ItemsChamberStationsBatch1Catalog.TotalPackageCount);
        Assert.Equal(43, ItemsChamberStationsBatch1Catalog.TotalExportCount);
        Assert.Equal(ItemsChamberStationsBatch1Catalog.TotalExportCount, ItemsChamberStationsBatch1Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveExplicitNullsSchemaCountsAndVerbatimNames()
    {
        int completeCount = 0;
        int unknownUiMetaCount = 0;
        int persistenceCount = 0;
        int uiGameplayCount = 0;
        int uiGeneratorCount = 0;
        int uiUnlockCount = 0;

        foreach (ItemsChamberStationsBatch1Export export in ItemsChamberStationsBatch1Catalog.Exports)
        {
            Assert.Null(export.PersistenceDataAssetPath);
            Assert.Null(export.ItemNameSource);
            Assert.Null(export.DescriptionSource);
            Assert.Null(export.UnlockDescriptionSource);

            if (string.Equals(export.SchemaStatus, "complete", StringComparison.Ordinal))
            {
                completeCount++;
                Assert.False(export.DecodedPropertyNames.IsEmpty);
            }
            else
            {
                unknownUiMetaCount++;
                Assert.Contains("UIMetaDataAsset", export.SchemaStatus, StringComparison.Ordinal);
                Assert.True(export.DecodedPropertyNames.IsEmpty);
                Assert.Null(export.IdentifierTag);
                Assert.Null(export.AssetId);
                Assert.Null(export.ItemNameKey);
                Assert.Null(export.UnlockDescriptionKey);
                Assert.Null(export.UpgradeLevel);
            }

            if (export.ExportName.StartsWith("DA_Persistence_", StringComparison.Ordinal))
            {
                persistenceCount++;
                Assert.NotNull(export.IdentifierTag);
                Assert.NotNull(export.AssetId);
            }
            else if (export.ExportName.StartsWith("UIGameplayItemMetaDataItem_", StringComparison.Ordinal))
            {
                uiGameplayCount++;
                Assert.NotNull(export.ItemNameKey);
                Assert.NotNull(export.UpgradeLevel);
                Assert.NotNull(export.PersistenceDataAssetRef);
            }
            else if (export.ExportName.StartsWith("UIGeneratorItemMetaDataItem_", StringComparison.Ordinal))
            {
                uiGeneratorCount++;
                Assert.NotNull(export.PersistenceDataAssetRef);
            }
            else if (export.ExportName.StartsWith("UIUnlockMetaDataItem_", StringComparison.Ordinal))
            {
                uiUnlockCount++;
                Assert.NotNull(export.UnlockDescriptionKey);
                Assert.NotNull(export.PersistenceDataAssetRef);
            }
        }

        Assert.Equal(31, completeCount);
        Assert.Equal(12, unknownUiMetaCount);
        Assert.Equal(13, persistenceCount);
        Assert.Equal(6, uiGameplayCount);
        Assert.Equal(6, uiGeneratorCount);
        Assert.Equal(6, uiUnlockCount);

        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.Chemlab01" && e.AssetId == 1849762610);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.ChemLab_02" && e.AssetId == 1769786604);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.ChemLab_03" && e.AssetId == 1119610462);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.ArmorBench01" && e.AssetId == 1415022693);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.ArmorBench_02" && e.AssetId == -92567848);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.AssemblyStation01" && e.AssetId == -935249204);
        Assert.Contains(ItemsChamberStationsBatch1Catalog.Exports, e => e.IdentifierTag == "Online.Item.ChamberStation.AssemblyStation_02" && e.AssetId == 1517102401);
    }
}
