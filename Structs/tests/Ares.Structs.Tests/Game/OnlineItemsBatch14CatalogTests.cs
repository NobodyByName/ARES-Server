using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch14CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedBatch14CountsAndNulls()
    {
        Assert.Equal(8, OnlineItemsBatch14Catalog.PersistenceEntries.Length);
        Assert.Equal(8, OnlineItemsBatch14Catalog.ObjectEntries.Length);
        Assert.Equal(9, OnlineItemsBatch14Catalog.MetaDataEntries.Length);

        Assert.Equal(8, OnlineItemsBatch14Catalog.PersistenceEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch14Catalog.PersistenceEntries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch14Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());

        Assert.Equal(8, OnlineItemsBatch14Catalog.ObjectEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch14ObjectDefinition entry in OnlineItemsBatch14Catalog.ObjectEntries)
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.NotEmpty(entry.Tags);
            Assert.Null(entry.PersistenceDataAssetPath);
        }

        Assert.Equal(9, OnlineItemsBatch14Catalog.MetaDataEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch14MetaDataDefinition entry in OnlineItemsBatch14Catalog.MetaDataEntries)
        {
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
        }

        Assert.Equal(-904901659, OnlineItemsBatch14Catalog.PersistenceUnlockPracticeRangeRounds.AssetId);
        Assert.Equal(-821544679, OnlineItemsBatch14Catalog.PersistenceUnlockPendolaPassRounds.AssetId);
        Assert.Equal(1733057701, OnlineItemsBatch14Catalog.PersistenceUnlockOutpostExpansionTier01.AssetId);
        Assert.Equal(1497580838, OnlineItemsBatch14Catalog.PersistenceUnlockOutpostExpansionTier04.AssetId);
        Assert.Equal(-1678592007, OnlineItemsBatch14Catalog.PersistenceUnlockLevel7.AssetId);
        Assert.Equal(1836847602, OnlineItemsBatch14Catalog.PersistenceUnlockLevel20.AssetId);

        Assert.Equal(7, OnlineItemsBatch14Catalog.OiUnlockLevel7.RequiredLevel);
        Assert.Equal(20, OnlineItemsBatch14Catalog.OiUnlockLevel20.RequiredLevel);
        Assert.Null(OnlineItemsBatch14Catalog.OiUnlockPracticeRangeRounds.RequiredLevel);

        Assert.True(OnlineItemsBatch14Catalog.UiUnlockPendolaPassRounds.ShouldCelebrateUnlock);
        Assert.Null(OnlineItemsBatch14Catalog.UiUnlockPracticeRangeRounds.ShouldCelebrateUnlock);
        Assert.Null(OnlineItemsBatch14Catalog.UiUnlockLevel12.ShouldCelebrateUnlock);
    }
}
