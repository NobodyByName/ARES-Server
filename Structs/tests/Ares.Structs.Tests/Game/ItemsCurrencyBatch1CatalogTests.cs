using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsCurrencyBatch1CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedItemsCurrencyBatch1PackagesAndExports()
    {
        Assert.Equal(38, ItemsCurrencyBatch1Catalog.TotalPackageCount);
        Assert.Equal(57, ItemsCurrencyBatch1Catalog.TotalExportCount);
        Assert.Equal(ItemsCurrencyBatch1Catalog.TotalExportCount, ItemsCurrencyBatch1Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveExplicitNullsAndVerbatimSourceTags()
    {
        int completeCount = 0;
        int unknownUiMetaCount = 0;
        int persistenceCount = 0;
        bool sawFlickeringFlamesTypo = false;
        bool sawFrozenTrailTypo = false;
        bool sawLiveEventShortTag = false;

        foreach (ItemsCurrencyBatch1Export export in ItemsCurrencyBatch1Catalog.Exports)
        {
            Assert.Null(export.PersistenceDataAssetPath);

            if (string.Equals(export.SchemaStatus, "complete", StringComparison.Ordinal))
            {
                completeCount++;
            }
            else
            {
                unknownUiMetaCount++;
                Assert.Equal("error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", export.SchemaStatus);
                Assert.Null(export.IdentifierTag);
                Assert.Null(export.AssetId);
                Assert.Null(export.PersistenceDataAssetRef);
                Assert.Null(export.ItemNameKey);
                Assert.Null(export.DescriptionKey);
                Assert.True(export.DisplayTags.IsEmpty);
                Assert.Null(export.TinyIconPath);
                Assert.Null(export.IconPath);
                Assert.Null(export.BigIconPath);
            }

            if (export.ExportName.StartsWith("DA_Persistence_Currency_", StringComparison.Ordinal))
            {
                persistenceCount++;
                Assert.NotNull(export.IdentifierTag);
                Assert.NotNull(export.AssetId);

                if (string.Equals(export.AssetName, "DA_Persistence_Currency_FlickeringFlamesRewardPassPoints", StringComparison.Ordinal))
                {
                    Assert.Equal("Online.Item.CraftingPart.Currency.FlickeringFlameslRewarPassPoints", export.IdentifierTag);
                    sawFlickeringFlamesTypo = true;
                }

                if (string.Equals(export.AssetName, "DA_Persistence_Currency_FrozenTrailRewardPassPoints", StringComparison.Ordinal))
                {
                    Assert.Equal("Online.Item.CraftingPart.Currency.FrozenTrailRewarPassPoints", export.IdentifierTag);
                    sawFrozenTrailTypo = true;
                }

                if (string.Equals(export.AssetName, "DA_Persistence_Currency_LiveEventCurrency", StringComparison.Ordinal))
                {
                    Assert.Equal("Online.Item.CraftingPart.Currency.LiveEvent", export.IdentifierTag);
                    sawLiveEventShortTag = true;
                }
            }
        }

        Assert.Equal(38, completeCount);
        Assert.Equal(19, unknownUiMetaCount);
        Assert.Equal(19, persistenceCount);
        Assert.True(sawFlickeringFlamesTypo);
        Assert.True(sawFrozenTrailTypo);
        Assert.True(sawLiveEventShortTag);
    }
}
