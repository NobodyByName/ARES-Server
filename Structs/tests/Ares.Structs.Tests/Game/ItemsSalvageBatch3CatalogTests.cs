using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-salvage-3.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch3CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(13, ItemsSalvageBatch3Catalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsSalvageBatch3Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch3Catalog.PersistenceEntries.Length + ItemsSalvageBatch3Catalog.UiMetaDataAssets.Length);
        Assert.Equal(12, ItemsSalvageBatch3Catalog.UiMetaDataAssets.Sum(a => a.Items.Length));
        Assert.Equal(13, ItemsSalvageBatch3Catalog.PersistenceEntries.Select(e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_tags_ids_and_explicit_nulls_match_extracted_json()
    {
        ItemsSalvageBatch3PersistenceDefinition scanner = ItemsSalvageBatch3Catalog.PersistenceEntries
            .Single(e => e.Name == "DA_Persistence_Salvage_Scanner_01");
        Assert.Equal("Online.Item.Salvage.BrokenDefibrillator", scanner.IdentifierTag);
        Assert.Equal(524538760, scanner.AssetId);

        Assert.Equal(-113802073, ItemsSalvageBatch3Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-668588724, ItemsSalvageBatch3Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch3Catalog.UiMetaDataAssets, asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch3UiMetaDataItem blueGate = ItemsSalvageBatch3Catalog.UiMetaDataAssets
            .Single(a => a.Name == "DA_UIMetaData_Salvage_BlueGateUtilityKey4")
            .Items[0];
        Assert.Equal("ID_ITEMNAMES_BLUE_GATE_CELLAR_KEY", blueGate.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_BLUEGATEKEY5", blueGate.DescriptionKey);
    }
}
