using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsGadgetsBatch3CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedItemsGadgetsBatch3PackagesAndExports()
    {
        Assert.Equal(26, ItemsGadgetsBatch3Catalog.TotalPackageCount);
        Assert.Equal(32, ItemsGadgetsBatch3Catalog.TotalExportCount);
        Assert.Equal(ItemsGadgetsBatch3Catalog.TotalExportCount, ItemsGadgetsBatch3Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveExplicitNullsAndSchemaStatusCounts()
    {
        int completeCount = 0;
        int unknownUiMetaCount = 0;
        int bwaBlendErrorCount = 0;
        int persistenceCount = 0;
        int uiMetaInnerCount = 0;

        foreach (ItemsGadgetsBatch3Export export in ItemsGadgetsBatch3Catalog.Exports)
        {
            Assert.Null(export.PersistenceDataAssetPath);

            if (string.Equals(export.SchemaStatus, "complete", StringComparison.Ordinal))
            {
                completeCount++;
                Assert.False(export.DecodedPropertyNames.IsEmpty);
            }
            else if (export.SchemaStatus.Contains("UIMetaDataAsset", StringComparison.Ordinal))
            {
                unknownUiMetaCount++;
                Assert.True(export.DecodedPropertyNames.IsEmpty);
                Assert.Null(export.IdentifierTag);
                Assert.Null(export.AssetId);
                Assert.Null(export.ItemNameKey);
            }
            else
            {
                bwaBlendErrorCount++;
                Assert.Equal("DA_Animation_Container_Gadget_Instrument_AcousticGuitar", export.AssetName);
                Assert.Contains("BWABlendSettings", export.SchemaStatus, StringComparison.Ordinal);
                Assert.True(export.DecodedPropertyNames.IsEmpty);
                Assert.Null(export.AnimationTag);
            }

            if (export.ExportName.StartsWith("DA_Persistence_", StringComparison.Ordinal))
            {
                persistenceCount++;
                Assert.NotNull(export.IdentifierTag);
                Assert.NotNull(export.AssetId);
            }

            if (export.ExportName.StartsWith("UIGameplayItemMetaDataItem_", StringComparison.Ordinal))
            {
                uiMetaInnerCount++;
                Assert.NotNull(export.ItemNameKey);
                Assert.NotNull(export.PersistenceDataAssetRef);
            }
        }

        Assert.Equal(25, completeCount);
        Assert.Equal(6, unknownUiMetaCount);
        Assert.Equal(1, bwaBlendErrorCount);
        Assert.Equal(6, persistenceCount);
        Assert.Equal(6, uiMetaInnerCount);
    }
}
