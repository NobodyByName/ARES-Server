using System.Collections.Immutable;
using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="ItemsChamberStationsBatch4Catalog"/>.
/// </summary>
public sealed class ItemsChamberStationsBatch4CatalogTests
{
    [Fact]
    public void AllPersistence_ContainsTwelveEntriesWithUniqueIdsAndVerbatimTags()
    {
        ImmutableArray<ItemsChamberStationsBatch4PersistenceDefinition> entries = ItemsChamberStationsBatch4Catalog.AllPersistence;

        Assert.Equal(12, entries.Length);
        Assert.Equal(12, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(12, entries.Select(e => e.AssetId).Distinct().Count());

        foreach (ItemsChamberStationsBatch4PersistenceDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.StartsWith("Online.Item.ChamberStation.", entry.IdentifierTag, StringComparison.Ordinal);
        }

        ItemsChamberStationsBatch4PersistenceDefinition repair01 = entries.Single(e => e.Name == "DA_Persistence_RepairStation_01");
        Assert.Equal("Online.Item.ChamberStation.RepairStation01", repair01.IdentifierTag);
        Assert.Equal(-1219661902, repair01.AssetId);

        ItemsChamberStationsBatch4PersistenceDefinition recycle01 = entries.Single(e => e.Name == "DA_Persistence_RecycleStation_01");
        Assert.Equal("Online.Item.ChamberStation.RecycleStation01", recycle01.IdentifierTag);
        Assert.Equal(-1312166725, recycle01.AssetId);

        ItemsChamberStationsBatch4PersistenceDefinition resourceGen02 = entries.Single(e => e.Name == "DA_Persistence_ResourceGenerator_02");
        Assert.Equal("Online.Item.ChamberStation.ResourceGenerator_02", resourceGen02.IdentifierTag);
        Assert.Equal(2041317243, resourceGen02.AssetId);

        ItemsChamberStationsBatch4PersistenceDefinition potion05 = entries.Single(e => e.Name == "DA_Persistence_ChamberStation_PotionStation_05");
        Assert.Equal("Online.Item.ChamberStation.PotionStation_05", potion05.IdentifierTag);
        Assert.Equal(1700343893, potion05.AssetId);
    }

    [Fact]
    public void AllStationUi_ContainsNineEntriesWithExactFlagsLevelsAndExplicitNulls()
    {
        ImmutableArray<ItemsChamberStationsBatch4StationUiDefinition> entries = ItemsChamberStationsBatch4Catalog.AllStationUi;

        Assert.Equal(9, entries.Length);
        Assert.Equal(9, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(9, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (ItemsChamberStationsBatch4StationUiDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterUiMetaDataAsset);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.ItemNameSource);
            Assert.Null(entry.DescriptionSource);
            Assert.Single(entry.DisplayTags);
            Assert.Equal("UI.ItemClassification.Category.Generator", entry.DisplayTags[0]);
            Assert.False(string.IsNullOrEmpty(entry.IconPath));
            Assert.False(string.IsNullOrEmpty(entry.BigIconPath));
        }

        ItemsChamberStationsBatch4StationUiDefinition resourceGen01 = entries.Single(e => e.Name == "DA_UIMetaData_ResourceGenerator_01");
        Assert.Equal(1, resourceGen01.UpgradeLevel);
        Assert.Equal("ID_CHAMBERS_RESOURCE_GEN_TITLE", resourceGen01.ItemNameKey);
        Assert.Equal("ID_CHAMBERS_RESOURCE_GEN_UPGRADE_DESCRIPTION_BASICHAUL", resourceGen01.DescriptionKey);
        Assert.Null(resourceGen01.Flags);

        ItemsChamberStationsBatch4StationUiDefinition research04 = entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_ResearchStation_04");
        Assert.Equal(4, research04.UpgradeLevel);
        Assert.Null(research04.DescriptionNamespace);
        Assert.Null(research04.DescriptionKey);
        Assert.Equal(8, research04.Flags);

        ItemsChamberStationsBatch4StationUiDefinition research01 = entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_ResearchStation_01");
        Assert.Equal(1, research01.UpgradeLevel);
        Assert.Equal("ID_ITEMDESC_RESEARCHSTATION", research01.DescriptionKey);
        Assert.Equal(8, research01.Flags);

        ItemsChamberStationsBatch4StationUiDefinition recycle03 = entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_RecycleStation_03");
        Assert.Equal(3, recycle03.UpgradeLevel);
        Assert.Null(recycle03.TinyIconPath);
        Assert.Equal(1, recycle03.Flags);

        ItemsChamberStationsBatch4StationUiDefinition potion03 = entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_PotionStation_03");
        Assert.Equal(3, potion03.UpgradeLevel);
        Assert.Equal("ID_CHAMBERSTATIONS_MED_STATION", potion03.ItemNameKey);
        Assert.Equal("ID_ITEMDESC_MEDSTATION", potion03.DescriptionKey);
        Assert.Null(potion03.Flags);
    }

    [Fact]
    public void AllUnlockUi_ContainsFourEntriesWithExplicitNulls()
    {
        ImmutableArray<ItemsChamberStationsBatch4UnlockUiDefinition> entries = ItemsChamberStationsBatch4Catalog.AllUnlockUi;

        Assert.Equal(4, entries.Length);
        Assert.Equal(4, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());

        foreach (ItemsChamberStationsBatch4UnlockUiDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Items/ChamberStations/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.OuterUiMetaDataAsset);
            Assert.Null(entry.PersistenceDataAsset);
            Assert.Null(entry.UnlockDescriptionSource);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_ChamberStations.ST_ChamberStations", entry.UnlockDescriptionNamespace);
        }

        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESLEVEL3", entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_Unlock_RecycleStation_03").UnlockDescriptionKey);
        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESLEVEL2", entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_Unlock_RecycleStation_02").UnlockDescriptionKey);
        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESRECYCLESTATION", entries.Single(e => e.Name == "DA_UIMetaData_Unlock_RecycleStation_01").UnlockDescriptionKey);
        Assert.Equal("ID_CHAMBERSTATIONS_REQUIRESLEVEL3", entries.Single(e => e.Name == "DA_UIMetaData_ChamberStation_Unlock_PotionStation_03").UnlockDescriptionKey);
    }
}
