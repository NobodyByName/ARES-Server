using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class InventoryStashBatchThreeCatalogTests
{
    [Fact]
    public void All_eighteen_final_stash_persistence_assets_have_unique_tags_and_ids()
    {
        Assert.Equal(18, InventoryStashBatchThreeCatalog.PersistenceAssets.Length);
        Assert.Equal(18, InventoryStashBatchThreeCatalog.PersistenceAssets.Select(a => a.Name).Distinct().Count());
        Assert.Equal(18, InventoryStashBatchThreeCatalog.PersistenceAssets.Select(a => a.IdentifierTagName).Distinct().Count());
        Assert.Equal(18, InventoryStashBatchThreeCatalog.PersistenceAssets.Select(a => a.AssetId).Distinct().Count());
        foreach (InventoryStashBatchThreePersistenceDefinition asset in InventoryStashBatchThreeCatalog.PersistenceAssets)
        {
            Assert.StartsWith("/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_", asset.PackagePath);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", asset.ClassImport);
            Assert.Equal(24L, asset.SerialSize);
            Assert.StartsWith("Online.Item.Inventory.", asset.IdentifierTagName);
        }
    }

    [Fact]
    public void Stash_container_tags_preserve_no_leading_zero_and_exact_asset_ids()
    {
        InventoryStashBatchThreePersistenceDefinition t01 = Assert.Single(
            InventoryStashBatchThreeCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_StashContainer_T01");
        Assert.Equal("Online.Item.Inventory.StashContainer.T1", t01.IdentifierTagName);
        Assert.Equal(-848973549, t01.AssetId);

        InventoryStashBatchThreePersistenceDefinition t09 = Assert.Single(
            InventoryStashBatchThreeCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_StashContainer_T09");
        Assert.Equal("Online.Item.Inventory.StashContainer.T9", t09.IdentifierTagName);
        Assert.Equal(-47408010, t09.AssetId);

        InventoryStashBatchThreePersistenceDefinition t12 = Assert.Single(
            InventoryStashBatchThreeCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_StashContainer_T12");
        Assert.Equal("Online.Item.Inventory.StashContainer.T12", t12.IdentifierTagName);
        Assert.Equal(1615602760, t12.AssetId);

        InventoryStashBatchThreePersistenceDefinition secretT4 = Assert.Single(
            InventoryStashBatchThreeCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_SecretStashContainer_T4");
        Assert.Equal("Online.Item.Inventory.SecretStashContainer.T4", secretT4.IdentifierTagName);
        Assert.Equal(1768491383, secretT4.AssetId);

        InventoryStashBatchThreePersistenceDefinition secretT9 = Assert.Single(
            InventoryStashBatchThreeCatalog.PersistenceAssets,
            a => a.Name == "DA_Persistence_SecretStashContainer_T9");
        Assert.Equal("Online.Item.Inventory.SecretStashContainer.T9", secretT9.IdentifierTagName);
        Assert.Equal(1943868668, secretT9.AssetId);
    }
}
