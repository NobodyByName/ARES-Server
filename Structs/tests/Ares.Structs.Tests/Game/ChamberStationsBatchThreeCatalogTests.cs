using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

public sealed class ChamberStationsBatchThreeCatalogTests
{
    [Fact]
    public void All_contains_the_twelve_unique_final_chamber_stations()
    {
        Assert.Equal(12, ChamberStationsBatchThreeCatalog.All.Count);
        Assert.Equal(12, ChamberStationsBatchThreeCatalog.All.Select(e => e.AssetKey).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, ChamberStationsBatchThreeCatalog.All.Select(e => e.DataAssetPath).Distinct(StringComparer.Ordinal).Count());

        Assert.All(ChamberStationsBatchThreeCatalog.All, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", e.DataAssetPath, StringComparison.Ordinal);
            Assert.EndsWith("_C", e.ItemClass, StringComparison.Ordinal);
            Assert.Null(e.ItemActorClass);
            Assert.False(e.CanDrop);
            Assert.Equal(16, e.ItemCategory);
            Assert.Null(e.Purpose);
            Assert.Null(e.Weight);
            Assert.Null(e.MaxStackCount);
            Assert.Equal(2, e.DevelopmentAvailability);
            Assert.NotEmpty(e.Tags);
            Assert.Null(e.InventoryItemTypeTags);
        });
    }

    [Fact]
    public void Workbenches_have_chamber_station_and_workbench_tags()
    {
        ChamberStationBatchThreeEntry[] workbenches =
        [
            ChamberStationsBatchThreeCatalog.ResearchStation03,
            ChamberStationsBatchThreeCatalog.ResearchStation04,
            ChamberStationsBatchThreeCatalog.Smelter01,
            ChamberStationsBatchThreeCatalog.WeaponBench01,
            ChamberStationsBatchThreeCatalog.WeaponBench02,
            ChamberStationsBatchThreeCatalog.WeaponBench03,
            ChamberStationsBatchThreeCatalog.WeaponBench04
        ];

        Assert.All(workbenches, w =>
        {
            Assert.Contains("Online.Item.ChamberStation", w.Tags);
            Assert.Contains("Outpost.ItemType.Workbench", w.Tags);
        });

        Assert.Contains("Online.Release.2.0", ChamberStationsBatchThreeCatalog.ResearchStation03.Tags);
        Assert.Contains("Online.Release.2.0", ChamberStationsBatchThreeCatalog.ResearchStation04.Tags);
        Assert.Contains("Online.Release.2.0", ChamberStationsBatchThreeCatalog.WeaponBench04.Tags);
        Assert.Contains("Online.Release.Base", ChamberStationsBatchThreeCatalog.Smelter01.Tags);
        Assert.Contains("Online.Release.Base", ChamberStationsBatchThreeCatalog.WeaponBench01.Tags);
        Assert.Contains("Online.Release.Base", ChamberStationsBatchThreeCatalog.WeaponBench02.Tags);
        Assert.Contains("Online.Release.Base", ChamberStationsBatchThreeCatalog.WeaponBench03.Tags);
    }

    [Fact]
    public void ResourceGenerators_have_floor_furniture_and_50x50_size_tags()
    {
        ChamberStationBatchThreeEntry[] generators =
        [
            ChamberStationsBatchThreeCatalog.ResourceGenerator01,
            ChamberStationsBatchThreeCatalog.ResourceGenerator02,
            ChamberStationsBatchThreeCatalog.ResourceGenerator03,
            ChamberStationsBatchThreeCatalog.ResourceGenerator04,
            ChamberStationsBatchThreeCatalog.ResourceGenerator05
        ];

        Assert.All(generators, g =>
        {
            Assert.Equal(["Online.Release.Base", "Outpost.ItemType.Furniture.Floor", "Outpost.ItemSize.X.50", "Outpost.ItemSize.Y.50"], g.Tags);
        });
    }
}
