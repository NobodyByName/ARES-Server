using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack attachment and charm definitions in batch 3.</summary>
public sealed class CharactersBackpacksBatchThreeCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchThreeCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchThreeCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchThreeCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(14, CharactersBackpacksBatchThreeCatalog.All.Count(static x => !x.IsCharm));
        Assert.Equal(11, CharactersBackpacksBatchThreeCatalog.All.Count(static x => x.IsCharm));

        Assert.All(CharactersBackpacksBatchThreeCatalog.All, static item =>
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
    public void SpaceShipEntryPreservesNullMaterialOverrideImport()
    {
        CharactersBackpacksBatch3Definition[] withOverrides = CharactersBackpacksBatchThreeCatalog.All
            .Where(static x => x.MaterialOverrides.HasValue)
            .ToArray();
        CharactersBackpacksBatch3Definition ship = Assert.Single(withOverrides);
        Assert.Equal("DA_VP_SpaceShip_Ship", ship.Name);
        Assert.False(ship.IsCharm);

        CharactersBackpacksBatch3MaterialOverrideDefinition ovr = Assert.Single(ship.MaterialOverrides!.Value);
        Assert.Equal("None", ovr.SlotName);
        Assert.Equal(0, ovr.ImportValue);
        Assert.True(ovr.IsNull);
        Assert.Null(ovr.ResolvedPath);
    }

    [Fact]
    public void EntriesWithoutMaterialOverridesHaveExplicitNull()
    {
        CharactersBackpacksBatch3Definition[] withoutOverrides = CharactersBackpacksBatchThreeCatalog.All
            .Where(static x => !x.MaterialOverrides.HasValue)
            .ToArray();
        Assert.Equal(24, withoutOverrides.Length);
        Assert.All(withoutOverrides, static item => Assert.Null(item.MaterialOverrides));
    }
}
