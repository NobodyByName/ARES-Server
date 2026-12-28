using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch6CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch6Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch6Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch6Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch6Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch6Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch6PersistenceEntry first = OnlineGenericMediaBatch6Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_People_NomadicEnvoys_EntryTile");
        Assert.Equal("Online.GenericMedia.Image.Codex_People_NomadicEnvoys_EntryTile", first.IdentifierTagName);
        Assert.Equal(419941409, first.AssetId);
    }
}
