using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch24CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedBatch24CountsSpellingsAndNulls()
    {
        Assert.Equal(9, OnlineItemsBatch24Catalog.ObjectEntries.Length);
        Assert.Equal(8, OnlineItemsBatch24Catalog.PersistenceEntries.Length);
        Assert.Equal(8, OnlineItemsBatch24Catalog.MetaDataEntries.Length);

        Assert.Equal(9, OnlineItemsBatch24Catalog.ObjectEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch24ObjectDefinition entry in OnlineItemsBatch24Catalog.ObjectEntries)
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Equal(3, entry.Tags.Length);
            Assert.Null(entry.PersistenceDataAssetPath);
        }
        Assert.Contains("Online.Release.1.26", OnlineItemsBatch24Catalog.OiCraftUtilityAugmentT3Smoke.Tags);
        Assert.Contains("Online.Release.Base", OnlineItemsBatch24Catalog.OiCraftTaggingGrenade.Tags);

        Assert.Equal(8, OnlineItemsBatch24Catalog.PersistenceEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch24Catalog.PersistenceEntries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch24Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());

        Assert.Equal(8, OnlineItemsBatch24Catalog.MetaDataEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch24MetaDataDefinition entry in OnlineItemsBatch24Catalog.MetaDataEntries)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", entry.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_RECIPE", entry.UnlockDescriptionKey);
            Assert.Null(entry.UnlockDescriptionSource);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
        }

        Assert.Equal(1302277907, OnlineItemsBatch24Catalog.PersistenceCraftUtilityAgumentT3Healing.AssetId);
        Assert.Contains("Agument", OnlineItemsBatch24Catalog.PersistenceCraftUtilityAgumentT3Healing.IdentifierTag);
        Assert.Equal(-1640506554, OnlineItemsBatch24Catalog.PersistenceCraftUtilityAgumentT3Defensive.AssetId);
        Assert.Contains("Agument", OnlineItemsBatch24Catalog.PersistenceCraftUtilityAgumentT3Defensive.IdentifierTag);
        Assert.Equal(-915275875, OnlineItemsBatch24Catalog.PersistenceCraftTriggerNade.AssetId);
        Assert.Equal(-1713082013, OnlineItemsBatch24Catalog.PersistenceCraftTrailBlazer.AssetId);
        Assert.Equal(-55292130, OnlineItemsBatch24Catalog.PersistenceCraftTorrente.AssetId);
        Assert.Equal(638715068, OnlineItemsBatch24Catalog.PersistenceCraftTimedMine.AssetId);
        Assert.Equal(-1981166839, OnlineItemsBatch24Catalog.PersistenceCraftTempest.AssetId);
        Assert.Equal(-1190614673, OnlineItemsBatch24Catalog.PersistenceCraftTaggingGrenade.AssetId);
    }
}
