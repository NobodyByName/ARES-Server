using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ItemsChamberStationsBatchFiveCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedFinalBatch()
    {
        Assert.Equal(7, ItemsChamberStationsBatchFiveCatalog.AllPersistence.Length);
        Assert.Equal(2, ItemsChamberStationsBatchFiveCatalog.AllStationMetaData.Length);
        Assert.Equal(2, ItemsChamberStationsBatchFiveCatalog.AllUnlockMetaData.Length);

        HashSet<int> persistenceIds = ItemsChamberStationsBatchFiveCatalog.AllPersistence
            .Select(static x => x.AssetId)
            .ToHashSet();
        Assert.Equal(7, persistenceIds.Count);

        HashSet<string> allPackages = ItemsChamberStationsBatchFiveCatalog.AllPersistence.Select(static x => x.DataAssetPackage)
            .Concat(ItemsChamberStationsBatchFiveCatalog.AllStationMetaData.Select(static x => x.DataAssetPackage))
            .Concat(ItemsChamberStationsBatchFiveCatalog.AllUnlockMetaData.Select(static x => x.DataAssetPackage))
            .ToHashSet();
        Assert.Equal(11, allPackages.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveExactUnderscoreVariantsAndAssetIds()
    {
        Assert.Equal("Online.Item.ChamberStation.ModBench02", ItemsChamberStationsBatchFiveCatalog.PersistenceModBench02.IdentifierTag);
        Assert.Equal(-1803248853, ItemsChamberStationsBatchFiveCatalog.PersistenceModBench02.AssetId);

        Assert.Equal("Online.Item.ChamberStation.ModBench03", ItemsChamberStationsBatchFiveCatalog.PersistenceModBench03.IdentifierTag);
        Assert.Equal(-1307439125, ItemsChamberStationsBatchFiveCatalog.PersistenceModBench03.AssetId);

        Assert.Equal("Online.Item.ChamberStation.ModBench_04", ItemsChamberStationsBatchFiveCatalog.PersistenceModBench04.IdentifierTag);
        Assert.Equal(1542511922, ItemsChamberStationsBatchFiveCatalog.PersistenceModBench04.AssetId);

        Assert.Equal("Online.Item.ChamberStation.ModBench_05", ItemsChamberStationsBatchFiveCatalog.PersistenceModBench05.IdentifierTag);
        Assert.Equal(-1943704329, ItemsChamberStationsBatchFiveCatalog.PersistenceModBench05.AssetId);

        Assert.Equal("Online.Item.ChamberStation.PotionStation01", ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation01.IdentifierTag);
        Assert.Equal(-1840090314, ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation01.AssetId);

        Assert.Equal("Online.Item.ChamberStation.PotionStation_02", ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation02.IdentifierTag);
        Assert.Equal(-1409422086, ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation02.AssetId);

        Assert.Equal("Online.Item.ChamberStation.PotionStation_03", ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation03.IdentifierTag);
        Assert.Equal(1157010858, ItemsChamberStationsBatchFiveCatalog.PersistencePotionStation03.AssetId);
    }

    [Fact]
    public void MetaDataEntriesPreserveExactKeysUpgradeLevelsIconsAndExplicitNulls()
    {
        Assert.All(ItemsChamberStationsBatchFiveCatalog.AllStationMetaData, static item =>
        {
            Assert.Null(item.ItemNameSource);
            Assert.Null(item.DescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.GeneratorPersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
        });

        Assert.All(ItemsChamberStationsBatchFiveCatalog.AllUnlockMetaData, static item =>
        {
            Assert.Null(item.UnlockDescriptionSource);
            Assert.Null(item.PersistenceDataAssetPath);
            Assert.Null(item.OuterMetaDataProperties);
        });

        ItemsChamberStationsBatch5StationMetaDataDefinition ps1 = ItemsChamberStationsBatchFiveCatalog.UiPotionStation01;
        Assert.Equal(1, ps1.UpgradeLevel);
        Assert.Equal("ID_CHAMBERSTATIONS_MED_STATION", ps1.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_MEDSTATION", ps1.DescriptionKey);
        Assert.Contains("UI.ItemClassification.Category.Generator", ps1.DisplayTags);

        ItemsChamberStationsBatch5StationMetaDataDefinition ps2 = ItemsChamberStationsBatchFiveCatalog.UiPotionStation02;
        Assert.Equal(2, ps2.UpgradeLevel);

        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESMEDSTATION", ItemsChamberStationsBatchFiveCatalog.UiUnlockPotionStation01.UnlockDescriptionKey);
        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESLEVEL2", ItemsChamberStationsBatchFiveCatalog.UiUnlockPotionStation02.UnlockDescriptionKey);
    }
}
