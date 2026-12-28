using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineItemsBatch19CatalogTests
{
    [Fact]
    public void CatalogEntries_MatchExtractedBatch19CountsSpellingsAndNulls()
    {
        Assert.Equal(9, OnlineItemsBatch19Catalog.ObjectEntries.Length);
        Assert.Equal(8, OnlineItemsBatch19Catalog.PersistenceEntries.Length);
        Assert.Equal(8, OnlineItemsBatch19Catalog.MetaDataEntries.Length);

        Assert.Equal(9, OnlineItemsBatch19Catalog.ObjectEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch19ObjectDefinition entry in OnlineItemsBatch19Catalog.ObjectEntries)
        {
            Assert.Equal(2, entry.DevelopmentAvailability);
            Assert.Equal(4, entry.Tags.Length);
            Assert.Null(entry.PersistenceDataAssetPath);
        }

        Assert.Equal(8, OnlineItemsBatch19Catalog.PersistenceEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch19Catalog.PersistenceEntries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(8, OnlineItemsBatch19Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());

        Assert.Equal(8, OnlineItemsBatch19Catalog.MetaDataEntries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        foreach (OnlineItemBatch19MetaDataDefinition entry in OnlineItemsBatch19Catalog.MetaDataEntries)
        {
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory", entry.UnlockDescriptionNamespace);
            Assert.Equal("ID_INVENTORY_MISSING_FURNITUREBLUEPRINT", entry.UnlockDescriptionKey);
            Assert.Null(entry.PersistenceDataAssetPath);
            Assert.Null(entry.OuterMetaDataProperties);
        }

        Assert.Equal(-448446271, OnlineItemsBatch19Catalog.PersistenceResDrawerMedical01A.AssetId);
        Assert.Equal(1462501760, OnlineItemsBatch19Catalog.PersistenceResDrawer01A.AssetId);
        Assert.Equal(-2027493320, OnlineItemsBatch19Catalog.PersistenceResPiano01A.AssetId);
        Assert.Equal(-1493748755, OnlineItemsBatch19Catalog.PersistenceResSofa01Y150APatternsGreenGrometry.AssetId);
        Assert.Contains("Green_Grometry", OnlineItemsBatch19Catalog.PersistenceResSofa01Y150APatternsGreenGrometry.IdentifierTag);
        Assert.Equal(-518266963, OnlineItemsBatch19Catalog.PersistenceResSofa01Y150AResearchCompanyBc.AssetId);
        Assert.Contains("ResearchCompany_BC", OnlineItemsBatch19Catalog.UiResSofa01Y150AResearchCompanyBc.DataAssetPackage);
    }
}
