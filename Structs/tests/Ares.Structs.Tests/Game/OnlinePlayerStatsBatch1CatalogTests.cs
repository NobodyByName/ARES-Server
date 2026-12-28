using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlinePlayerStatsBatch1CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(6, OnlinePlayerStatsBatch1Catalog.PackageCount);
        Assert.Equal(9, OnlinePlayerStatsBatch1Catalog.ExportCount);
        Assert.Equal(6, OnlinePlayerStatsBatch1Catalog.CompleteExportCount);
        Assert.Equal(3, OnlinePlayerStatsBatch1Catalog.UndecodedContainerExportCount);
        Assert.Equal(3, OnlinePlayerStatsBatch1Catalog.RaiderTargetEntries.Count);
        Assert.Equal(3, OnlinePlayerStatsBatch1Catalog.MetaDataEntries.Count);
    }

    [Fact]
    public void RaiderTargetEntriesPreserveVerbatimValues()
    {
        Assert.All(OnlinePlayerStatsBatch1Catalog.RaiderTargetEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/PlayerStats/RaiderTargets/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.Equal("ScriptImport:3658b27c8d2315c9", entry.ClassName);
            Assert.StartsWith("Online.PlayerStats.RaiderTargets.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlinePlayerStatsRaiderTargetEntry enemy = OnlinePlayerStatsBatch1Catalog.RaiderTargetEntries
            .Single(e => e.AssetName == "DA_PlayerStatsRaiderTarget_Enemy");
        Assert.Equal(995408715, enemy.AssetId);

        OnlinePlayerStatsRaiderTargetEntry self = OnlinePlayerStatsBatch1Catalog.RaiderTargetEntries
            .Single(e => e.AssetName == "DA_PlayerStatsRaiderTarget_Self");
        Assert.Equal(200993951, self.AssetId);

        OnlinePlayerStatsRaiderTargetEntry squad = OnlinePlayerStatsBatch1Catalog.RaiderTargetEntries
            .Single(e => e.AssetName == "DA_PlayerStatsRaiderTarget_SquadMember");
        Assert.Equal(-12896838, squad.AssetId);
    }

    [Fact]
    public void MetaDataEntriesKeepUnresolvedImportRefsNullAndPreserveStringTableKeys()
    {
        Assert.All(OnlinePlayerStatsBatch1Catalog.MetaDataEntries, entry =>
        {
            Assert.StartsWith("/Game/Pioneer/Online/PlayerStats/RaiderTargets/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal("UIPlayerStatsRaiderTargetMetaDataItem_0", entry.ExportName);
            Assert.Equal("ScriptImport:1eff1109f649cd31", entry.ClassName);
            Assert.Equal(-8, entry.DataAssetImportIndex);
            Assert.Null(entry.ResolvedDataAssetPath);
            Assert.Equal("StringTableEntry", entry.AllegianceHistory);
            Assert.Equal("/Game/Pioneer/UI/Localization/ST_PlayerStats.ST_PlayerStats", entry.AllegianceNamespace);
            Assert.Equal("", entry.AllegianceSource);
            Assert.NotNull(entry.ContainerExportSchemaStatus);
        });

        OnlinePlayerStatsRaiderTargetMetaDataEntry enemy = OnlinePlayerStatsBatch1Catalog.MetaDataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_PlayerStatsRaiderTarget_Enemy");
        Assert.Equal("ID_PLAYERSTATS_ENEMY", enemy.AllegianceKey);

        OnlinePlayerStatsRaiderTargetMetaDataEntry self = OnlinePlayerStatsBatch1Catalog.MetaDataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_PlayerStatsRaiderTarget_Self");
        Assert.Equal("ID_PLAYERSTATS_SELF", self.AllegianceKey);

        OnlinePlayerStatsRaiderTargetMetaDataEntry squad = OnlinePlayerStatsBatch1Catalog.MetaDataEntries
            .Single(e => e.AssetName == "DA_UIMetaData_PlayerStatsRaiderTarget_SquadMember");
        Assert.Equal("ID_PLAYERSTATS_SQUADMEMBER", squad.AllegianceKey);
    }
}
