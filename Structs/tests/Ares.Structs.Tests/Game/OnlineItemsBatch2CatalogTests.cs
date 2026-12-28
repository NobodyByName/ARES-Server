using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch2CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedBatch2CountsAndNulls()
    {
        Assert.Equal(8, OnlineItemsBatch2Catalog.PersistenceEntries.Length);
        Assert.Equal(8, OnlineItemsBatch2Catalog.ObjectEntries.Length);
        Assert.Equal(9, OnlineItemsBatch2Catalog.MetaDataEntries.Length);

        Assert.Equal(8, OnlineItemsBatch2Catalog.PersistenceEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch2Catalog.PersistenceEntries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch2Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());

        Assert.Equal(8, OnlineItemsBatch2Catalog.ObjectEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch2ObjectDefinition entry in OnlineItemsBatch2Catalog.ObjectEntries)
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.NotEmpty(entry.Tags);
            Assert.Null(entry.PersistenceDataAssetPath);
        }

        Assert.Equal(9, OnlineItemsBatch2Catalog.MetaDataEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch2MetaDataDefinition entry in OnlineItemsBatch2Catalog.MetaDataEntries)
        {
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
        }

        Assert.Equal(-1637494236, OnlineItemsBatch2Catalog.PersistenceUnlockRaiderProjectTrophyDisplayRounds.AssetId);
        Assert.Equal("Online.Item.Unlock.RaiderProjects.TrophyDisplay", OnlineItemsBatch2Catalog.PersistenceUnlockRaiderProjectTrophyDisplayRounds.IdentifierTag);
        Assert.Equal(1055676609, OnlineItemsBatch2Catalog.PersistenceUnlockRaiderProjectOutpostLevel.AssetId);
        Assert.Equal(492330381, OnlineItemsBatch2Catalog.PersistenceUnlockUnlockOffersTier3Level.AssetId);

        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockRaiderProjectOutpostLevel.UnlockTitleNamespace);
        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockRaiderProjectOutpostLevel.UnlockTitleKey);
        Assert.True(OnlineItemsBatch2Catalog.UiUnlockRaiderProjectOutpostLevel.ShouldCelebrateUnlock);

        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier3Level.UnlockTitleNamespace);
        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier3Level.UnlockTitleKey);
        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier3Level.ShouldCelebrateUnlock);

        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier2Level.UnlockTitleNamespace);
        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier2Level.UnlockTitleKey);
        Assert.Null(OnlineItemsBatch2Catalog.UiUnlockOffersTier2Level.ShouldCelebrateUnlock);
    }
}
