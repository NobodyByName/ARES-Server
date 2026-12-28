using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch5CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch5Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch5Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch5Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch5Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch5Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch5PersistenceEntry first = OnlineGenericMediaBatch5Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_History_CategoryTile");
        Assert.Equal("Online.GenericMedia.Image.Codex_History_CategoryTile", first.IdentifierTagName);
        Assert.Equal(210908777, first.AssetId);
    }
}
