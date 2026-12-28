using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 packages / 30 exports from <c>next-batch-items-deployables-2.json</c> and explicit nulls.</summary>
public sealed class ItemsDeployablesBatchTwoCatalogTests
{
    [Fact]
    public void All_exports_match_package_and_schema_counts_with_explicit_nulls()
    {
        Assert.Equal(30, ItemsDeployablesBatchTwoCatalog.AllExports.Length);
        string[] packages = ItemsDeployablesBatchTwoCatalog.AllExports
            .Select(e => e.PackagePath)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(25, packages.Length);

        DeployablesBatchTwoExportRecord[] complete = ItemsDeployablesBatchTwoCatalog.AllExports
            .Where(e => e.DataAssetReadComplete)
            .ToArray();
        DeployablesBatchTwoExportRecord[] undecoded = ItemsDeployablesBatchTwoCatalog.AllExports
            .Where(e => !e.DataAssetReadComplete)
            .ToArray();

        Assert.Equal(25, complete.Length);
        Assert.Equal(5, undecoded.Length);
        Assert.All(complete, e => Assert.Null(e.SchemaError));
        Assert.All(undecoded, e =>
        {
            Assert.Equal("No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", e.SchemaError);
            Assert.Null(e.TrailingUnverifiedPayload);
        });
        Assert.All(ItemsDeployablesBatchTwoCatalog.AllExports, e => Assert.Null(e.TrailingUnverifiedPayload));

        Assert.Equal(5, packages.Count(p => p.Contains("/DA_Persistence_", StringComparison.Ordinal)));
        Assert.Equal(5, packages.Count(p => p.Contains("/DA_UIMetaData_", StringComparison.Ordinal)));
        Assert.Equal(3, packages.Count(p => p.Contains("/DA_PingInfo_", StringComparison.Ordinal)));
        Assert.Equal(5, packages.Count(p => p.Contains("/DA_Animation_", StringComparison.Ordinal)));
        Assert.Equal(7, packages.Count(p => p.Contains("/DA_Effect_", StringComparison.Ordinal)));
    }

    [Fact]
    public void Persistence_items_preserve_exact_identifiers_and_asset_ids()
    {
        Assert.Equal(5, ItemsDeployablesBatchTwoCatalog.PersistenceItems.Length);
        Assert.Equal(5, ItemsDeployablesBatchTwoCatalog.PersistenceItems.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, ItemsDeployablesBatchTwoCatalog.PersistenceItems.Select(p => p.AssetId).Distinct().Count());

        DeployablesBatchTwoPersistenceRecord timedMine = ItemsDeployablesBatchTwoCatalog.PersistenceItems
            .Single(p => p.ExportName == "DA_Persistence_TimedMine_Explosive");
        Assert.Equal("Online.Item.Gadget.Deployable.PlantedTimedExplosive_01", timedMine.IdentifierTag);
        Assert.Equal(409593267, timedMine.AssetId);

        DeployablesBatchTwoPersistenceRecord transmitter = ItemsDeployablesBatchTwoCatalog.PersistenceItems
            .Single(p => p.ExportName == "DA_Persistence_Transmitter");
        Assert.Equal("Online.Item.Gadget.Deployable.Transmitter", transmitter.IdentifierTag);
        Assert.Equal(19040794, transmitter.AssetId);

        Assert.All(ItemsDeployablesBatchTwoCatalog.PersistenceItems, p =>
        {
            Assert.Equal(24, p.SerialSize);
            Assert.True(p.DataAssetReadComplete);
            Assert.Null(p.TrailingUnverifiedPayload);
        });
    }

    [Fact]
    public void UI_metadata_and_ping_info_preserve_exact_keys_and_explicit_nulls()
    {
        Assert.Equal(5, ItemsDeployablesBatchTwoCatalog.UIMetaDataItems.Length);
        Assert.All(ItemsDeployablesBatchTwoCatalog.UIMetaDataItems, item =>
        {
            Assert.True(item.DataAssetReadComplete);
            Assert.Null(item.ResolvedPersistenceDataAssetPath);
            Assert.Null(item.OuterUIMetaDataPayload);
            Assert.Null(item.ItemName.Source);
            Assert.Null(item.Description.Source);
            Assert.All(item.ItemEffectData, ef =>
            {
                Assert.Null(ef.StaticTitle.Source);
                Assert.Null(ef.TextFormat.Source);
            });
        });

        DeployablesBatchTwoUIMetaDataRecord transmitterUi = ItemsDeployablesBatchTwoCatalog.UIMetaDataItems
            .Single(i => i.PackagePath.EndsWith("/DA_UIMetaData_Redirection_Transmitter", StringComparison.Ordinal));
        Assert.Equal("ID_ITEMNAMES_SALVAGE_CALIBRATED_TRANSMITTER", transmitterUi.ItemName.Key);
        Assert.Equal(4, transmitterUi.QualityLevel);
        Assert.Empty(transmitterUi.ItemEffectData);

        Assert.Equal(3, ItemsDeployablesBatchTwoCatalog.PingInfos.Length);
        DeployablesBatchTwoPingInfoRecord whiteFlagPing = ItemsDeployablesBatchTwoCatalog.PingInfos
            .Single(p => p.ExportName == "DA_PingInfo_WhiteFlag");
        Assert.Null(whiteFlagPing.IconPath);
        Assert.Null(whiteFlagPing.Title.Source);
        Assert.Equal("DialogueBucketParameter.Item.WhiteFlag", whiteFlagPing.DialogueTag);
    }
}
