using Ares.Structs.Game.Experience;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineScoreBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndUniqueIdentifiers()
    {
        IReadOnlyList<OnlineScoreBatchOneEntry> entries = OnlineScoreBatchOneCatalog.Entries;
        Assert.Equal(21, entries.Count);
        Assert.Equal(21, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(21, entries.Select(e => e.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(21, entries.Select(e => e.AssetId).Distinct().Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Online/Score/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal($"{e.PackagePath}.{e.AssetName}", e.ExportPath);
            Assert.Equal("ScriptImport:3a2e3362c240f94b", e.ExportClass);
            Assert.Equal(24, e.SerialSize);
        });
    }

    [Fact]
    public void Entries_PreserveCategoryBreakdown()
    {
        IReadOnlyList<OnlineScoreBatchOneEntry> entries = OnlineScoreBatchOneCatalog.Entries;
        Assert.Equal(10, entries.Count(e => e.IdentifierTag.StartsWith("Online.XP.Combat.", StringComparison.Ordinal)));
        Assert.Equal(4, entries.Count(e => e.IdentifierTag.StartsWith("Online.XP.Exploration.", StringComparison.Ordinal)));
        Assert.Equal(2, entries.Count(e => e.IdentifierTag.StartsWith("Online.XP.Match.", StringComparison.Ordinal)));
        Assert.Equal(5, entries.Count(e => e.IdentifierTag.StartsWith("Online.XP.Teamwork.", StringComparison.Ordinal)));
    }

    [Fact]
    public void Entries_PreserveVerbatimAssetNamesAndTagSpellings()
    {
        IReadOnlyList<OnlineScoreBatchOneEntry> entries = OnlineScoreBatchOneCatalog.Entries;

        OnlineScoreBatchOneEntry baron = Assert.Single(entries, e => e.AssetName == "DA_Persistence_XP_Combat_Baron_Slayer");
        Assert.Equal("Online.XP.Combat.Kill.Wasabi", baron.IdentifierTag);
        Assert.Equal(-2009357967, baron.AssetId);

        OnlineScoreBatchOneEntry queen = Assert.Single(entries, e => e.AssetName == "DA_Persistence_XP_Combat_Queen_Slayer");
        Assert.Equal("Online.XP.Combat.Kill.Catnip", queen.IdentifierTag);
        Assert.Equal(1209006446, queen.AssetId);

        OnlineScoreBatchOneEntry triple = Assert.Single(entries, e => e.AssetName == "DA_Persistence_XP_Combat_TripleKill");
        Assert.Equal("Online.XP.Combat.TrippleKill", triple.IdentifierTag);
        Assert.Equal(-684009575, triple.AssetId);

        OnlineScoreBatchOneEntry savior = Assert.Single(entries, e => e.AssetName == "DA_Persistence_XP_Teamwork_SquadSavior");
        Assert.Equal("Online.XP.Teamwork.SquadSurvivor", savior.IdentifierTag);
        Assert.Equal(1341503804, savior.AssetId);
    }
}
