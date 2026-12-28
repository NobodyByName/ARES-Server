using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack attachment definitions in batch 2.</summary>
public sealed class CharactersBackpacksBatchTwoCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchTwoCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchTwoCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchTwoCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        Assert.All(CharactersBackpacksBatchTwoCatalog.All, static item =>
        {
            Assert.Equal(-5, item.StaticMeshImport);
            Assert.Null(item.StaticMeshPath);
            if (item.MaterialOverrides.HasValue)
            {
                Assert.All(item.MaterialOverrides.Value, static ovr => Assert.Null(ovr.ResolvedPath));
            }
        });
    }

    [Fact]
    public void AttachmentsWithMaterialOverridesPreserveExactNullImportEntries()
    {
        CharactersBackpacksBatch2Definition[] withOverrides = CharactersBackpacksBatchTwoCatalog.All
            .Where(static x => x.MaterialOverrides.HasValue)
            .ToArray();
        Assert.Equal(2, withOverrides.Length);

        Assert.Equal("DA_VP_Hookah_Hookah", withOverrides[0].Name);
        Assert.Equal("DA_VP_Mine_Mine", withOverrides[1].Name);

        Assert.All(withOverrides, static item =>
        {
            CharactersBackpacksBatch2MaterialOverrideDefinition ovr = Assert.Single(item.MaterialOverrides!.Value);
            Assert.Equal("None", ovr.SlotName);
            Assert.Equal(0, ovr.ImportValue);
            Assert.True(ovr.IsNull);
            Assert.Null(ovr.ResolvedPath);
        });
    }

    [Fact]
    public void AttachmentsWithoutMaterialOverridesHaveExplicitNull()
    {
        CharactersBackpacksBatch2Definition[] withoutOverrides = CharactersBackpacksBatchTwoCatalog.All
            .Where(static x => !x.MaterialOverrides.HasValue)
            .ToArray();
        Assert.Equal(23, withoutOverrides.Length);
        Assert.All(withoutOverrides, static item => Assert.Null(item.MaterialOverrides));
    }
}
