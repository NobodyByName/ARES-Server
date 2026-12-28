using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (33 exports) from <c>next-batch-items-outpost-1.json</c> and explicit nulls.</summary>
public sealed class ItemsOutpostBatch1CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(9, ItemsOutpostBatch1Catalog.Furniture.Length);
        Assert.Equal(8, ItemsOutpostBatch1Catalog.PersistenceEntries.Length);
        Assert.Equal(8, ItemsOutpostBatch1Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsOutpostBatch1Catalog.Furniture.Length + ItemsOutpostBatch1Catalog.PersistenceEntries.Length + ItemsOutpostBatch1Catalog.UiMetaDataAssets.Length);
        Assert.Equal(8, ItemsOutpostBatch1Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
        Assert.Equal(8, ItemsOutpostBatch1Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.All(ItemsOutpostBatch1Catalog.Furniture, f => Assert.Null(f.PersistenceDataAssetPath));

        Assert.Equal(991302970, ItemsOutpostBatch1Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-452108960, ItemsOutpostBatch1Catalog.PersistenceEntries.Single(e => e.Name == "DA_Persistence_OutpostFurniture_BirdCageProject_Table_01_A").AssetId);
        Assert.Equal(634832190, ItemsOutpostBatch1Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsOutpostBatch1Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.DisplayNameSource);
            });
        });

        ItemsOutpostBatch1UiMetaDataItem sofa = ItemsOutpostBatch1Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_OutpostFurniture_AntiqueItalianSofa_01_A")
            .Items[0];
        Assert.Equal("ID_OUTPOST_FURNITURE_ORNATECOTTAGESOFA", sofa.DisplayNameKey);
        Assert.Null(sofa.DisplayTags);

        ItemsOutpostBatch1UiMetaDataItem stove = ItemsOutpostBatch1Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_OutpostFurniture_CastIronStove")
            .Items[0];
        Assert.Equal("ID_OUTPOST_FURNITURE_FLICKERINGFLAMESP2REWARD_CASTIRONSTOVE", stove.DisplayNameKey);
        Assert.Null(stove.DisplayTags);
        Assert.Equal(5, stove.QualityLevel);
    }
}
