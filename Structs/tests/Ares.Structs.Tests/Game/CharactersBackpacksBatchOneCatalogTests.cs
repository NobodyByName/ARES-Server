using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack container and attachment definitions in batch 1.</summary>
public sealed class CharactersBackpacksBatchOneCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchOneCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchOneCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchOneCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(1, CharactersBackpacksBatchOneCatalog.All.Count(static x => x.IsContainer));
        Assert.Equal(24, CharactersBackpacksBatchOneCatalog.All.Count(static x => !x.IsContainer));

        Assert.All(CharactersBackpacksBatchOneCatalog.All, static item =>
        {
            Assert.Null(item.MeshPath);
            Assert.Null(item.StaticMeshPath);
            if (item.MaterialOverrides.HasValue)
            {
                Assert.All(item.MaterialOverrides.Value, static ovr => Assert.Null(ovr.ResolvedPath));
            }
        });
    }

    [Fact]
    public void ContainerClosedAlphaBasePreservesOverrideAndMaterialImport()
    {
        CharactersBackpacksBatch1Definition container = CharactersBackpacksBatchOneCatalog.ContainerClosedAlphaBase;
        Assert.Equal("DA_CP_BackpackContainer_ClosedAlpha_Base", container.Name);
        Assert.True(container.IsContainer);
        Assert.Equal(-7, container.MeshImport);
        Assert.Null(container.StaticMeshImport);
        Assert.True(container.OverrideAttachment);
        Assert.NotNull(container.MaterialOverrides);

        CharactersBackpacksBatch1MaterialOverrideDefinition ovr = Assert.Single(container.MaterialOverrides.Value);
        Assert.Equal("Backpack", ovr.SlotName);
        Assert.Equal(-3, ovr.ImportValue);
        Assert.False(ovr.IsNull);
        Assert.Null(ovr.ResolvedPath);
    }

    [Fact]
    public void AttachmentEntriesPreserveStaticMeshMaterialOverridesAndExplicitNulls()
    {
        CharactersBackpacksBatch1Definition[] withOverrides = CharactersBackpacksBatchOneCatalog.All
            .Where(static x => !x.IsContainer && x.MaterialOverrides.HasValue)
            .ToArray();
        Assert.Equal(3, withOverrides.Length);

        Assert.All(withOverrides, static item =>
        {
            Assert.Null(item.MeshImport);
            Assert.Equal(-5, item.StaticMeshImport);
            Assert.Null(item.OverrideAttachment);
            CharactersBackpacksBatch1MaterialOverrideDefinition ovr = Assert.Single(item.MaterialOverrides!.Value);
            Assert.Equal("None", ovr.SlotName);
            Assert.Equal(0, ovr.ImportValue);
            Assert.True(ovr.IsNull);
            Assert.Null(ovr.ResolvedPath);
        });

        Assert.Equal("DA_VP_Antenna", withOverrides[0].Name);
        Assert.Equal("DA_VP_Drum", withOverrides[1].Name);
        Assert.Equal("DA_VP_BackpackAttachment_FirstAidKit", withOverrides[2].Name);

        CharactersBackpacksBatch1Definition[] withoutOverrides = CharactersBackpacksBatchOneCatalog.All
            .Where(static x => !x.IsContainer && !x.MaterialOverrides.HasValue)
            .ToArray();
        Assert.Equal(21, withoutOverrides.Length);
        Assert.All(withoutOverrides, static item =>
        {
            Assert.Null(item.MeshImport);
            Assert.Equal(-5, item.StaticMeshImport);
            Assert.Null(item.MaterialOverrides);
            Assert.Null(item.OverrideAttachment);
        });
    }
}
