using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch2CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch2Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch2Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch2Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch2Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch2Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch2PersistenceEntry first = OnlineGenericMediaBatch2Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_Apollo_Media_FreeForm");
        Assert.Equal("Online.GenericMedia.Image.Codex_Apollo_Media_FreeForm", first.IdentifierTagName);
        Assert.Equal(-928599955, first.AssetId);
    }
}
