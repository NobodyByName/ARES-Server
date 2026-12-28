using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

public sealed class OnlineGenericMediaBatchOneCatalogTests
{
    [Fact]
    public void BatchCountsAndUniquenessMatchExtractedData()
    {
        Assert.Equal(25, OnlineGenericMediaBatchOneCatalog.PackageCount);
        Assert.Equal(25, OnlineGenericMediaBatchOneCatalog.TotalExportCount);
        Assert.Equal(25, OnlineGenericMediaBatchOneCatalog.CompleteExportCount);
        Assert.Equal(226, OnlineGenericMediaBatchOneCatalog.RemainingUnextractedCount);

        ImmutableArray<GenericMediaBatchOnePersistenceDefinition> items = OnlineGenericMediaBatchOneCatalog.PersistenceItems;
        Assert.Equal(25, items.Length);
        Assert.Equal(items.Length, items.Select(i => i.AssetName).Distinct().Count());
        Assert.Equal(items.Length, items.Select(i => i.IdentifierTagName).Distinct().Count());
        Assert.Equal(items.Length, items.Select(i => i.AssetId).Distinct().Count());
        Assert.All(items, item =>
        {
            Assert.StartsWith("/Game/Pioneer/Online/GenericMedia/DA_Persistence_GenericMedia_", item.PackagePath, StringComparison.Ordinal);
            Assert.StartsWith("Online.GenericMedia.Image.", item.IdentifierTagName, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void RepresentativeEntriesPreserveExactVerbatimValues()
    {
        ImmutableArray<GenericMediaBatchOnePersistenceDefinition> items = OnlineGenericMediaBatchOneCatalog.PersistenceItems;

        GenericMediaBatchOnePersistenceDefinition first = Assert.Single(items, i => i.AssetName == "DA_Persistence_GenericMedia_ARC_Bombardier_EntryTile");
        Assert.Equal("Online.GenericMedia.Image.ARC_Bombardier_EntryTile", first.IdentifierTagName);
        Assert.Equal(-1918890564, first.AssetId);

        GenericMediaBatchOnePersistenceDefinition celeste = Assert.Single(items, i => i.AssetName == "DA_Persistence_GenericMedia_Celeste_Square");
        Assert.Equal("Online.GenericMedia.Image.Celeste_Square", celeste.IdentifierTagName);
        Assert.Equal(-1301807680, celeste.AssetId);

        GenericMediaBatchOnePersistenceDefinition last = Assert.Single(items, i => i.AssetName == "DA_Persistence_GenericMedia_Codex_Apollo_Alt");
        Assert.Equal("Online.GenericMedia.Image.Codex_Apollo_Alt", last.IdentifierTagName);
        Assert.Equal(-2106962698, last.AssetId);
    }
}
