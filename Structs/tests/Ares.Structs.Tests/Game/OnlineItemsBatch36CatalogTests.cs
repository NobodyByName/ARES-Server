using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch36CatalogTests
{
    [Fact]
    public void Catalog_ContainsAllExtractedOnlineItemsBatch36PackagesAndExports()
    {
        Assert.Equal(25, OnlineItemsBatch36Catalog.TotalPackageCount);
        Assert.Equal(34, OnlineItemsBatch36Catalog.TotalExportCount);
        Assert.Equal(OnlineItemsBatch36Catalog.TotalExportCount, OnlineItemsBatch36Catalog.Exports.Length);
    }

    [Fact]
    public void Exports_PreserveExplicitNullsAndVerbatimSourceValues()
    {
        int completeCount = 0;
        int unknownUiMetaCount = 0;
        int cantoRelease122Count = 0;
        int baseReleaseCount = 0;
        int combatAgumentCount = 0;

        foreach (OnlineItemBatch36Export export in OnlineItemsBatch36Catalog.Exports)
        {
            Assert.Null(export.PersistenceDataAssetPath);
            Assert.Null(export.UnlockDescriptionSource);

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
                Assert.Null(export.DevelopmentAvailability);
                Assert.Null(export.PersistenceDataAssetRef);
                Assert.True(export.Tags.IsEmpty);
                Assert.Null(export.UnlockDescriptionKey);
            }

            if (export.Tags.Contains("Online.Release.1.22"))
            {
                cantoRelease122Count++;
                Assert.Equal("DA_OI_Unlock_CraftCanto", export.AssetName);
            }

            if (export.Tags.Contains("Online.Release.Base"))
            {
                baseReleaseCount++;
            }

            if (export.AssetName.Contains("CraftCombatAgumentT3", StringComparison.Ordinal)
                && export.ExportName.StartsWith("DA_Persistence_", StringComparison.Ordinal))
            {
                combatAgumentCount++;
                Assert.Contains("CraftCombatAgumentT3", export.IdentifierTag, StringComparison.Ordinal);
            }
        }

        Assert.Equal(25, completeCount);
        Assert.Equal(9, unknownUiMetaCount);
        Assert.Equal(1, cantoRelease122Count);
        Assert.Equal(7, baseReleaseCount);
        Assert.Equal(2, combatAgumentCount);
    }
}
