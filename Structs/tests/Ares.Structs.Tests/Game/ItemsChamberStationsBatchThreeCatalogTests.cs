using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="ItemsChamberStationsBatchThreeCatalog"/>.
/// </summary>
public sealed class ItemsChamberStationsBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedPackageBreakdown()
    {
        ImmutableArray<ItemChamberStationPersistenceDefinition> persistence = ItemsChamberStationsBatchThreeCatalog.PersistenceAssets;
        ImmutableArray<ItemChamberStationUiMetaDataDefinition> uiMetaData = ItemsChamberStationsBatchThreeCatalog.UiMetaDataAssets;
        ImmutableArray<ItemChamberStationUnlockUiMetaDataDefinition> unlocks = ItemsChamberStationsBatchThreeCatalog.UnlockUiMetaDataAssets;

        Assert.Equal(13, persistence.Length);
        Assert.Equal(6, uiMetaData.Length);
        Assert.Equal(6, unlocks.Length);
        Assert.Equal(25, persistence.Length + uiMetaData.Length + unlocks.Length);
        Assert.Equal(13, persistence.Select(p => p.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(13, persistence.Select(p => p.AssetId).Distinct().Count());
        Assert.All(uiMetaData, u => Assert.Null(u.OuterPayload));
        Assert.All(uiMetaData, u => Assert.Null(u.PersistenceDataAsset));
        Assert.All(uiMetaData, u => Assert.Null(u.ItemNameSource));
        Assert.All(uiMetaData, u => Assert.Null(u.DescriptionSource));
        Assert.All(unlocks, u => Assert.Null(u.OuterPayload));
        Assert.All(unlocks, u => Assert.Null(u.PersistenceDataAsset));
        Assert.All(unlocks, u => Assert.Null(u.UnlockDescriptionSource));
    }

    [Fact]
    public void RepresentativeAssets_PreserveVerbatimUnderscoreDifferencesAndIds()
    {
        ItemChamberStationPersistenceDefinition itemBench01 = ItemsChamberStationsBatchThreeCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_ItemBench_01");
        ItemChamberStationPersistenceDefinition itemBench05 = ItemsChamberStationsBatchThreeCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_ChamberStation_ItemBench_05");
        ItemChamberStationPersistenceDefinition modBench01 = ItemsChamberStationsBatchThreeCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_ModBench_01");
        ItemChamberStationPersistenceDefinition explosive02 = ItemsChamberStationsBatchThreeCatalog.PersistenceAssets
            .Single(p => p.AssetName == "DA_Persistence_ChamberStation_ExplosiveBench_02");
        ItemChamberStationUnlockUiMetaDataDefinition itemBenchUnlock01 = ItemsChamberStationsBatchThreeCatalog.UnlockUiMetaDataAssets
            .Single(u => u.AssetName == "DA_UIMetaData_Unlock_ItemBench_01");

        Assert.Equal("Online.Item.ChamberStation.ItemBench01", itemBench01.IdentifierTag);
        Assert.Equal(1140794731, itemBench01.AssetId);
        Assert.Equal("Online.Item.ChamberStation.ItemBench_05", itemBench05.IdentifierTag);
        Assert.Equal(-835085895, itemBench05.AssetId);
        Assert.Equal("Online.Item.ChamberStation.ModBench01", modBench01.IdentifierTag);
        Assert.Equal("Online.Item.ChamberStation.ExplosiveBench_02", explosive02.IdentifierTag);
        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESUTILITYBENCH", itemBenchUnlock01.UnlockDescriptionKey);
    }
}
