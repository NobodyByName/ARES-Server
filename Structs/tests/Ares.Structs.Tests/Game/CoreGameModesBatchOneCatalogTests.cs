using Ares.Structs.Game.Core;

namespace Ares.Structs.Tests.Game;

public sealed class CoreGameModesBatchOneCatalogTests
{
    [Fact]
    public void Catalog_MatchesExtractedCountsAndNullUnresolvedRefs()
    {
        IReadOnlyList<CoreGameModeStartingItemListEntry> startingLists = CoreGameModesBatchOneCatalog.StartingItemLists;
        IReadOnlyList<CoreGameModeRequiredItemTableEntry> tables = CoreGameModesBatchOneCatalog.RequiredItemTables;

        Assert.Single(startingLists);
        Assert.Equal(6, tables.Count);
        Assert.Equal(7, startingLists.Count + tables.Count);

        CoreGameModeStartingItemListEntry onboarding = startingLists[0];
        Assert.Equal("DA_OnboadringStartingItemList", onboarding.AssetName);
        Assert.Equal("ScriptImport:3a24f875b9187fd5", onboarding.ExportClass);
        Assert.Equal(67, onboarding.SerialSize);
        Assert.Equal(3, onboarding.Items.Count);
        Assert.All(onboarding.Items, item => Assert.Null(item.ItemDataAssetTargetPath));

        Assert.Equal(26, tables.Sum(t => t.Entries.Count));
        Assert.All(tables, t =>
        {
            Assert.StartsWith("/Game/Pioneer/Core/GameModes/Scavenge/", t.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3ea32b20039e0cc0", t.ExportClass);
            Assert.All(t.Entries, e => Assert.Null(e.RequiredItemTargetPath));
        });
    }

    [Fact]
    public void Catalog_PreservesExactValuesAndRanges()
    {
        CoreGameModeStartingItem firstStart = CoreGameModesBatchOneCatalog.StartingItemLists[0].Items[0];
        Assert.Equal(-4, firstStart.ItemDataAssetImportIndex);
        Assert.Equal(1, firstStart.Amount);
        Assert.Equal(0.99d, firstStart.Durability);
        Assert.Equal(0, firstStart.QualityLevel);

        CoreGameModeRequiredItemTableEntry repairB = Assert.Single(
            CoreGameModesBatchOneCatalog.RequiredItemTables,
            t => t.AssetName == "DA_RequiredItemTable_RepairExtraction_B");
        Assert.Equal(202, repairB.SerialSize);
        Assert.Equal(8, repairB.Entries.Count);

        CoreGameModeRequiredItemTableEntry repairC = Assert.Single(
            CoreGameModesBatchOneCatalog.RequiredItemTables,
            t => t.AssetName == "DA_RequiredItemTable_RepairExtraction_C");
        Assert.Equal(154, repairC.SerialSize);
        Assert.Equal(6, repairC.Entries.Count);
        Assert.Equal(1, repairC.Entries[0].RequiredAmountMin);
        Assert.Equal(1, repairC.Entries[0].RequiredAmountMax);
    }
}
