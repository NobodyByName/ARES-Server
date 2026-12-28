using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch7CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch7Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch7Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch7Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch7Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch7Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch7PersistenceEntry first = OnlineGenericMediaBatch7Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_Toledo_CategoryTile_EntryTile");
        Assert.Equal("Online.GenericMedia.Image.Codex_Toledo_CategoryTile_EntryTile", first.IdentifierTagName);
        Assert.Equal(377808103, first.AssetId);
    }
}
