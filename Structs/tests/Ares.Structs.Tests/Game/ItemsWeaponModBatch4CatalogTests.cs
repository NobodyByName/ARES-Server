using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsWeaponModBatch4CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedItemsWeaponModBatch4PackagesAndExports()
    {
        Assert.Equal(25, ItemsWeaponModBatch4Catalog.TotalPackageCount);
        Assert.Equal(33, ItemsWeaponModBatch4Catalog.TotalExportCount);
        Assert.Equal(ItemsWeaponModBatch4Catalog.TotalExportCount, ItemsWeaponModBatch4Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveExplicitNullsSchemaCountsAndVerbatimTags()
    {
        int completeCount = 0;
        int unknownUiMetaCount = 0;
        int visualCount = 0;
        int persistenceCount = 0;
        int uiMetaInnerCount = 0;
        int dropTierNullOnUiCount = 0;

        foreach (ItemsWeaponModBatch4Export export in ItemsWeaponModBatch4Catalog.Exports)
        {
            Assert.Null(export.PersistenceDataAssetPath);
            Assert.Null(export.ItemNameSource);
            Assert.Null(export.DescriptionSource);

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
                Assert.Null(export.DropTierTag);
            }

            if (export.ExportName.StartsWith("DA_Visual_WeaponMod_", StringComparison.Ordinal))
            {
                visualCount++;
                Assert.True(export.IsVisualPart);
            }
            else if (export.ExportName.StartsWith("DA_Persistence_WeaponMod_", StringComparison.Ordinal))
            {
                persistenceCount++;
                Assert.NotNull(export.IdentifierTag);
                Assert.NotNull(export.AssetId);
            }
            else if (export.ExportName.StartsWith("UIGameplayItemMetaDataItem_", StringComparison.Ordinal))
            {
                uiMetaInnerCount++;
                Assert.NotNull(export.ItemNameKey);
                Assert.NotNull(export.QualityLevel);
                Assert.NotNull(export.PersistenceDataAssetRef);
                if (export.DropTierTag is null)
                {
                    dropTierNullOnUiCount++;
                }
            }
        }

        Assert.Equal(25, completeCount);
        Assert.Equal(8, unknownUiMetaCount);
        Assert.Equal(9, visualCount);
        Assert.Equal(8, persistenceCount);
        Assert.Equal(8, uiMetaInnerCount);
        Assert.Equal(2, dropTierNullOnUiCount);

        Assert.Contains(
            ItemsWeaponModBatch4Catalog.Exports,
            e => e.AssetName == "DA_Persistence_WeaponMod_Muzzle_ExtendedBarrel_03"
                && e.IdentifierTag == "Online.Item.WeaponMod.Muzzle_BarrelExtender_01"
                && e.AssetId == 1407760402);
    }
}
