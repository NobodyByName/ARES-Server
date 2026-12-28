using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsFirearmsBatchNineCatalogTests
{
    [Fact]
    public void CatalogCountsAndNullUndecodedExportsMatchExtractedBatch()
    {
        Assert.Equal(11, ItemsFirearmsBatchNineCatalog.PersistenceAssets.Length);
        Assert.Equal(4, ItemsFirearmsBatchNineCatalog.Redirectors.Length);
        Assert.Equal(10, ItemsFirearmsBatchNineCatalog.UiMetaDataItems.Length);
        Assert.Equal(2, ItemsFirearmsBatchNineCatalog.FloatingPointStats.Length);
        Assert.Equal(3, ItemsFirearmsBatchNineCatalog.ProgressBarStats.Length);
        Assert.Equal(2, ItemsFirearmsBatchNineCatalog.SkinSlots.Length);
        Assert.Equal(2, ItemsFirearmsBatchNineCatalog.RecoilProfiles.Length);
        Assert.Single(ItemsFirearmsBatchNineCatalog.WeaponAnimations);
        Assert.Equal(6, ItemsFirearmsBatchNineCatalog.UndecodedExports.Length);

        Assert.All(ItemsFirearmsBatchNineCatalog.UndecodedExports, static item => Assert.Null(item.DecodedPayload));
        Assert.All(ItemsFirearmsBatchNineCatalog.Redirectors, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ActualItem);
        });
        Assert.All(ItemsFirearmsBatchNineCatalog.UiMetaDataItems, static item =>
        {
            Assert.Null(item.OuterPayload);
            Assert.Null(item.PersistenceDataAsset);
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
        });
        Assert.All(ItemsFirearmsBatchNineCatalog.SkinSlots, static item =>
        {
            Assert.Null(item.PersistenceDataAsset);
            Assert.Equal(2, item.DevelopmentAvailability);
        });
    }

    [Fact]
    public void VerbatimIdsStatsAndErroredExportsMatchExtractedValues()
    {
        Assert.Equal(
            ItemsFirearmsBatchNineCatalog.PersistenceAssets.Length,
            ItemsFirearmsBatchNineCatalog.PersistenceAssets.Select(static item => item.AssetId).Distinct().Count());

        FirearmBatchNinePersistenceDefinition leverAction = Assert.Single(
            ItemsFirearmsBatchNineCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_BattleRifle_LeverAction_01");
        Assert.Equal("Online.Item.Weapon.Rifle.BattleRifle_01", leverAction.IdentifierTag);
        Assert.Equal(1503794034, leverAction.AssetId);

        FirearmBatchNinePersistenceDefinition semiAuto = Assert.Single(
            ItemsFirearmsBatchNineCatalog.PersistenceAssets,
            static item => item.AssetName == "DA_Persistence_BattleRifle_SemiAuto_Light_01");
        Assert.Equal("Online.Item.Weapon.Firearm.BattleRifle.SemiAuto_Light_01", semiAuto.IdentifierTag);
        Assert.Equal(1937104159, semiAuto.AssetId);

        FirearmBatchNineFloatingPointStatDefinition rpm = Assert.Single(
            ItemsFirearmsBatchNineCatalog.FloatingPointStats,
            static item => item.ExportName == "UIFloatingPointStat_2");
        Assert.Equal(1000, rpm.StatValue);
        Assert.Null(rpm.CompareMode);
        Assert.Equal(1553116747, rpm.PropertyHash);

        FirearmBatchNineProgressBarStatDefinition handling = Assert.Single(
            ItemsFirearmsBatchNineCatalog.ProgressBarStats,
            static item => item.ExportName == "UIProgressBarStat_2");
        Assert.Equal("ID_STATS_HANDLING", handling.StatNameKey);
        Assert.Equal(5, handling.StatMaximum);

        FirearmBatchNineUndecodedExportDefinition animContainer = Assert.Single(
            ItemsFirearmsBatchNineCatalog.UndecodedExports,
            static item => item.ExportName == "DA_ItemAnimationContainer_BattleRifle_SemiAuto_Light_01");
        Assert.Contains("BWABlendSettings", animContainer.SchemaError);
        Assert.Null(animContainer.DecodedPayload);
    }
}
