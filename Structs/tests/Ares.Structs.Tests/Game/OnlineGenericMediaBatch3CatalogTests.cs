using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch3CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(25, OnlineGenericMediaBatch3Catalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatch3Catalog.ExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch3Catalog.CompleteExportCount);
        Assert.Equal(25, OnlineGenericMediaBatch3Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch3Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch3PersistenceEntry first = OnlineGenericMediaBatch3Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Codex_ARC_Landscape");
        Assert.Equal("Online.GenericMedia.Image.Codex_ARC_Landscape", first.IdentifierTagName);
        Assert.Equal(1199304116, first.AssetId);
    }
}
