using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack charm definitions in batch 5.</summary>
public sealed class CharactersBackpacksBatchFiveCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchFiveCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchFiveCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchFiveCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        Assert.All(
            CharactersBackpacksBatchFiveCatalog.All,
            static item =>
            {
                Assert.Null(item.StaticMeshRef);
                Assert.Null(item.StaticMeshPath);
                if (item.MaterialOverrides.HasValue)
                {
                    Assert.All(
                        item.MaterialOverrides.Value,
                        static ovr =>
                        {
                            Assert.Null(ovr.MaterialRef);
                            Assert.Null(ovr.ResolvedPath);
                        });
                }
            });
    }

    [Fact]
    public void KarabinerPreservesExactMaterialOverrideSlotName()
    {
        CharactersBackpacksBatch5Definition karabiner = CharactersBackpacksBatchFiveCatalog.All
            .Single(static x => x.Name == "DA_VP_BackpackCharm_Karabiner");

        Assert.Null(karabiner.CanBeMerged);
        Assert.True(karabiner.MaterialOverrides.HasValue);

        CharactersBackpacksBatch5MaterialOverrideDefinition ovr = Assert.Single(karabiner.MaterialOverrides.Value);
        Assert.Equal("Karabiner", ovr.SlotName);
        Assert.Null(ovr.MaterialRef);
        Assert.Null(ovr.ResolvedPath);

        Assert.Equal(24, CharactersBackpacksBatchFiveCatalog.All.Count(static x => !x.MaterialOverrides.HasValue));
    }

    [Fact]
    public void PocketRadarPreservesCanBeMergedFalseAndOthersAreNull()
    {
        CharactersBackpacksBatch5Definition pocketRadar = CharactersBackpacksBatchFiveCatalog.All
            .Single(static x => x.Name == "DA_VP_BackpackCharm_PocketRadar");

        Assert.False(pocketRadar.CanBeMerged);
        Assert.Null(pocketRadar.MaterialOverrides);

        Assert.Equal(24, CharactersBackpacksBatchFiveCatalog.All.Count(static x => !x.CanBeMerged.HasValue));
    }
}
