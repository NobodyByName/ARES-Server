using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch28CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedBatch28CountsIdsAndNulls()
    {
        Assert.Equal(8, OnlineItemsBatch28Catalog.ObjectEntries.Length);
        Assert.Equal(8, OnlineItemsBatch28Catalog.PersistenceEntries.Length);
        Assert.Equal(9, OnlineItemsBatch28Catalog.MetaDataEntries.Length);

        Assert.Equal(8, OnlineItemsBatch28Catalog.ObjectEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OnlineItemsBatch28Catalog.ObjectEntries, entry =>
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Equal(4, entry.Tags.Length);
            Assert.Contains("Item.Flag.Unlock", entry.Tags);
            Assert.Contains("Item.Flag.Persistent", entry.Tags);
            Assert.Contains("Outpost.ItemType.Unlock", entry.Tags);
            Assert.Contains("Online.Release.2.0", entry.Tags);
            Assert.Null(entry.PersistenceDataAssetPath);
        });

        Assert.Equal(8, OnlineItemsBatch28Catalog.PersistenceEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch28Catalog.PersistenceEntries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch28Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());

        Assert.Equal(9, OnlineItemsBatch28Catalog.MetaDataEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(OnlineItemsBatch28Catalog.MetaDataEntries, entry =>
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", entry.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", entry.UnlockDescriptionKey);
            Assert.Null(entry.UnlockDescriptionSource);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
        });

        Assert.DoesNotContain(OnlineItemsBatch28Catalog.ObjectEntries, e => e.Name.Contains("Wardrobe_01_C", StringComparison.Ordinal));
        Assert.DoesNotContain(OnlineItemsBatch28Catalog.PersistenceEntries, e => e.Name.Contains("Wardrobe_01_C", StringComparison.Ordinal));
        Assert.Equal("DA_UIMetaData_OutpostFurnitureRecipeUnlock_Wardrobe_01_C", OnlineItemsBatch28Catalog.UiWardrobe01C.Name);

        Assert.Equal(1396883569, OnlineItemsBatch28Catalog.PersistenceWardrobe01D.AssetId);
        Assert.Equal(-673273289, OnlineItemsBatch28Catalog.PersistenceWeaponDisplay01A.AssetId);
        Assert.Equal(2134591143, OnlineItemsBatch28Catalog.PersistenceWeaponDisplay01B.AssetId);
        Assert.Equal(802445451, OnlineItemsBatch28Catalog.PersistenceWeaponDisplay01C.AssetId);
        Assert.Equal(1538576457, OnlineItemsBatch28Catalog.PersistenceWeatherMonitor01Chair.AssetId);
        Assert.Equal(1542355723, OnlineItemsBatch28Catalog.PersistenceWeatherMonitor01Table.AssetId);
        Assert.Equal(1902134266, OnlineItemsBatch28Catalog.PersistenceWrhChair01A.AssetId);
        Assert.Equal(-1179669386, OnlineItemsBatch28Catalog.PersistenceWrhDrawers01A.AssetId);
    }
}
