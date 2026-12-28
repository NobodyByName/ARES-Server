using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 cooked assets (37 exports) from <c>next-batch-items-salvage-7.json</c> and explicit nulls.</summary>
public sealed class ItemsSalvageBatch7CatalogTests
{
    [Fact]
    public void Catalog_contains_all_twenty_five_assets_and_expected_group_counts()
    {
        Assert.Equal(11, ItemsSalvageBatch7Catalog.PersistenceEntries.Length);
        Assert.Equal(12, ItemsSalvageBatch7Catalog.UiMetaDataAssets.Length);
        Assert.Equal(2, ItemsSalvageBatch7Catalog.ExplosionAssets.Length);
        Assert.Equal(25, ItemsSalvageBatch7Catalog.PersistenceEntries.Length + ItemsSalvageBatch7Catalog.UiMetaDataAssets.Length + ItemsSalvageBatch7Catalog.ExplosionAssets.Length);
        Assert.Equal(12, ItemsSalvageBatch7Catalog.UiMetaDataAssets.Sum(static a => a.Items.Length));
        Assert.Equal(11, ItemsSalvageBatch7Catalog.PersistenceEntries.Select(static e => e.AssetId).Distinct().Count());
    }

    [Fact]
    public void Verbatim_keys_ids_and_explicit_nulls_match_extracted_json()
    {
        Assert.Equal(-1547707894, ItemsSalvageBatch7Catalog.PersistenceEntries[0].AssetId);
        Assert.Equal(-1322084093, ItemsSalvageBatch7Catalog.PersistenceEntries[^1].AssetId);

        Assert.All(ItemsSalvageBatch7Catalog.UiMetaDataAssets, static asset =>
        {
            Assert.Null(asset.UndecodedPrimaryMetaData);
            Assert.All(asset.Items, static item =>
            {
                Assert.Null(item.PersistenceDataAssetPath);
                Assert.Null(item.ItemNameSource);
                Assert.Null(item.DescriptionSource);
            });
        });

        ItemsSalvageBatch7UiMetaDataItem securityCode = ItemsSalvageBatch7Catalog.UiMetaDataAssets
            .Single(static a => a.Name == "DA_UIMetaData_Salvage_ExpiredSecurityCode")
            .Items[0];
        Assert.Null(securityCode.QualityLevel);
        Assert.Equal("ID_ITEMNAMES_EXPIRED_SECURITY_CODE", securityCode.ItemNameKey);

        ItemsSalvageBatch7PersistenceDefinition fireball = ItemsSalvageBatch7Catalog.PersistenceEntries
            .Single(static e => e.Name == "DA_Persistence_Salvage_FireballPart");
        Assert.Equal("Online.Item.Salvage.Mat_RollBot_Part", fireball.IdentifierTag);
        Assert.Equal(-1426003438, fireball.AssetId);

        Assert.All(ItemsSalvageBatch7Catalog.ExplosionAssets, static exp =>
        {
            Assert.False(string.IsNullOrEmpty(exp.PropertiesJson));
        });
    }
}
