using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch8CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch8Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch8Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch8Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch8Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch8Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch8PersistenceEntry first = OnlineGenericMediaBatch8Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_Toledo_TheRaiders_Landscape");
        Assert.Equal("Online.GenericMedia.Image.Codex_Toledo_TheRaiders_Landscape", first.IdentifierTagName);
        Assert.Equal(-386506445, first.AssetId);
    }
}
