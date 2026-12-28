using Ares.Structs.Game.Online;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatch10CatalogTests
{
    [Fact]
    public void CatalogCountsMatchExtractedBatch()
    {
        Assert.Equal(26, OnlineGenericMediaBatch10Catalog.PackageCount);
        Assert.Equal(26, OnlineGenericMediaBatch10Catalog.ExportCount);
        Assert.Equal(26, OnlineGenericMediaBatch10Catalog.CompleteExportCount);
        Assert.Equal(26, OnlineGenericMediaBatch10Catalog.PersistenceEntries.Count);
    }

    [Fact]
    public void PersistenceEntriesPreserveVerbatimNamesTagsAndAssetIds()
    {
        Assert.All(OnlineGenericMediaBatch10Catalog.PersistenceEntries, entry =>
        {
            Assert.False(string.IsNullOrWhiteSpace(entry.AssetName));
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/", entry.PackagePath, StringComparison.Ordinal);
            Assert.Equal(entry.AssetName, entry.ExportName);
            Assert.False(string.IsNullOrWhiteSpace(entry.IdentifierTagName));
            Assert.StartsWith("Online.GenericMedia.", entry.IdentifierTagName, StringComparison.Ordinal);
        });

        OnlineGenericMediaBatch10PersistenceEntry first = OnlineGenericMediaBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_Mastery2_2");
        Assert.Equal("Online.GenericMedia.Image.Mastery2_2", first.IdentifierTagName);
        Assert.Equal(-615982829, first.AssetId);

        OnlineGenericMediaBatch10PersistenceEntry last = OnlineGenericMediaBatch10Catalog.PersistenceEntries
            .Single(e => e.AssetName == "DA_Persistence_GenericMedia_TheRaiders_Square");
        Assert.Equal("Online.GenericMedia.Image.TheRaiders_Square", last.IdentifierTagName);
        Assert.Equal(1174102475, last.AssetId);
    }
}
