using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch4CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch4Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch4Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch4Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch4Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch4Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch4PersistenceEntry first = OnlineGenericMediaBatch4Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_ARC_Survevor_EntryTile");
        Assert.Equal("Online.GenericMedia.Image.Codex_ARC_Survevor_EntryTile", first.IdentifierTagName);
        Assert.Equal(-605509253, first.AssetId);
    }
}
