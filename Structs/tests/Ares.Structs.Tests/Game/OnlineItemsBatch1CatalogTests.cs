using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch1CatalogTests
{
    [Fact]
    public void Items_ContainsThirteenDistinctBattlePassEntriesWithExplicitNulls()
    {
        IReadOnlyList<OnlineItemBatch1Entry> items = OnlineItemsBatch1Catalog.Items;

        Assert.Equal(13, items.Count);
        Assert.Equal(13, items.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch1Entry entry in items)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/Battlepass/", entry.AssetPath, StringComparison.Ordinal);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Contains("Item.Flag.Unique", entry.Tags);
        }
    }

    [Fact]
    public void MaxStackCountAndReleaseTags_MatchExtractedData()
    {
        IReadOnlyList<OnlineItemBatch1Entry> items = OnlineItemsBatch1Catalog.Items;

        Assert.Equal(12, items.Count(entry => entry.MaxStackCount is null));
        Assert.Equal(2, OnlineItemsBatch1Catalog.BattlePassFrozenTrailPremium.MaxStackCount);
        Assert.Null(OnlineItemsBatch1Catalog.BattlePassFrozenTrailFree.MaxStackCount);
        Assert.Equal(7, items.Count(entry => entry.Tags.Contains("Online.Release.Base")));
        Assert.Equal(2, items.Count(entry => entry.Tags.Contains("Online.Release.2.0")));
        Assert.Equal(2, items.Count(entry => entry.Tags.Contains("Online.Release.2.9")));
        Assert.Equal(1, items.Count(entry => entry.Tags.Contains("Online.Release.1.7")));
        Assert.Equal(1, items.Count(entry => entry.Tags.Contains("Online.Release.1.17")));
    }

    [Fact]
    public void PersistenceEntries_ContainsTwelveDistinctAssetIds()
    {
        IReadOnlyList<OnlineItemPersistenceBatch1Entry> persistence = OnlineItemsBatch1Catalog.PersistenceEntries;

        Assert.Equal(12, persistence.Count);
        Assert.Equal(12, persistence.Select(entry => entry.PackageName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, persistence.Select(entry => entry.AssetId).Distinct().Count());
        foreach (OnlineItemPersistenceBatch1Entry entry in persistence)
        {
            Assert.StartsWith("/Game/Pioneer/Online/Items/Battlepass/", entry.AssetPath, StringComparison.Ordinal);
            Assert.NotEmpty(entry.IdentifierTag);
        }
        Assert.Equal(1959680150, OnlineItemsBatch1Catalog.PersistenceBackAlleyMarket02.AssetId);
        Assert.Equal(-706981308, OnlineItemsBatch1Catalog.PersistenceDefault.AssetId);
        Assert.Equal(369131630, OnlineItemsBatch1Catalog.PersistenceFrozenTrailFree1.AssetId);
    }
}
