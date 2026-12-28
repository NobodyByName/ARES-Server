using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (38 exports) from <c>next-batch-items-salvage-9.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch9CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(12, ItemsSalvageBatch9Catalog.PersistenceEntries.Length);
        Assert.Equal(13, ItemsSalvageBatch9Catalog.UiMetaDataAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch9Catalog.PersistenceEntries.Length + ItemsSalvageBatch9Catalog.UiMetaDataAssets.Length);
        Assert.Equal(13, ItemsSalvageBatch9Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(12, ItemsSalvageBatch9Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(-605737193, ItemsSalvageBatch9Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-1423582397, ItemsSalvageBatch9Catalog.PersistenceEntries[^1].AssetId);

        ItemsSalvageBatch9PersistenceDefinition obsKey = ItemsSalvageBatch9Catalog.PersistenceEntries
            .Single(static e => e.Name == "DA_Persistence_Salvage_FrozenTrailObservatoryKey_01");
        Assert.Equal("Online.Item.Salvage.FrozenTrailObservatoryKey", obsKey.IdentifierTag);

        ItemsSalvageBatch9PersistenceDefinition railKey = ItemsSalvageBatch9Catalog.PersistenceEntries
            .Single(static e => e.Name == "DA_Persistence_Salvage_FrozenTrailRailYardKey_01");
        Assert.Equal("Online.Item.Salvage.FrozenTrailRailYardKey", railKey.IdentifierTag);

        ItemsSalvageBatch9PersistenceDefinition stnKey = ItemsSalvageBatch9Catalog.PersistenceEntries
            .Single(static e => e.Name == "DA_Persistence_Salvage_FrozenTrailStationKey_01");
        Assert.Equal("Online.Item.Salvage.FrozenTrailStationKey", stnKey.IdentifierTag);

        Assert.All(ItemsSalvageBatch9Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch9UiMetaDataItem fryingPan = ItemsSalvageBatch9Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_FryingPan")
            .Items[0];
        Assert.Equal(3, fryingPan.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_FRYING_PAN", fryingPan.ItemNameKey);
    }
}
