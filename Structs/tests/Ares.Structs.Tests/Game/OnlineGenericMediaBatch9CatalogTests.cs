using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch9CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch9Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch9Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch9Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch9Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch9Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch9PersistenceEntry first = OnlineGenericMediaBatch9Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_Topside_RivenTides_Landscape");
        Assert.Equal("Online.GenericMedia.Image.Codex_Topside_RivenTides_Landscape", first.IdentifierTagName);
        Assert.Equal(493275232, first.AssetId);
    }
}
