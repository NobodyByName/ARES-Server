using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack charm definitions in batch 4.</summary>
public sealed class CharactersBackpacksBatchFourCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchFourCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchFourCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchFourCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchFourCatalog.All.Count(static x => x.IsCharm));

        Assert.All(CharactersBackpacksBatchFourCatalog.All, static item =>
        {
            Assert.Equal(-5, item.StaticMeshImport);
            Assert.Null(item.StaticMeshPath);
        });
    }

    [Fact]
    public void NotableVerbatimSpellingsAndFolderMappingsArePreserved()
    {
        Assert.Equal("DA_VP_BackpackCharm_CarFreshner_01_A", CharactersBackpacksBatchFourCatalog.CharmCarFreshner01A.Name);
        Assert.Equal(
            "/Game/Pioneer/Characters/Backpacks/Charms/CarFreshner_01/DA_VP_BackpackCharm_CarFreshner_01_A",
            CharactersBackpacksBatchFourCatalog.CharmCarFreshner01A.DataAssetPackage);

        Assert.Equal("DA_VP_BackpackCharm_Hatchlingchick", CharactersBackpacksBatchFourCatalog.CharmHatchlingchick.Name);
        Assert.Equal(
            "/Game/Pioneer/Characters/Backpacks/Charms/ChickPendant_01/DA_VP_BackpackCharm_Hatchlingchick",
            CharactersBackpacksBatchFourCatalog.CharmHatchlingchick.DataAssetPackage);

        Assert.Equal("DA_VP_BackpackCharm_DepthGauge", CharactersBackpacksBatchFourCatalog.CharmDepthGauge.Name);
        Assert.Equal("DA_VP_BackpackCharm_DivingGoggles", CharactersBackpacksBatchFourCatalog.CharmDivingGoggles.Name);
        Assert.Equal("DA_VP_BackpackCharm_HandheldLamp_01", CharactersBackpacksBatchFourCatalog.CharmHandheldLamp01.Name);
        Assert.Equal("DA_VP_BackpackCharm_Harmonica_01_A", CharactersBackpacksBatchFourCatalog.CharmHarmonica01A.Name);
    }
}
