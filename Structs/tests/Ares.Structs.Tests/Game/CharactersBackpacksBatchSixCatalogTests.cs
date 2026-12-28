using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 25 extracted backpack charm definitions in batch 6.</summary>
public sealed class CharactersBackpacksBatchSixCatalogTests
{
    [Fact]
    public void CatalogCountsAndUniquenessMatchExtractedBatch()
    {
        Assert.Equal(25, CharactersBackpacksBatchSixCatalog.All.Length);
        Assert.Equal(25, CharactersBackpacksBatchSixCatalog.All.Select(static x => x.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchSixCatalog.All.Select(static x => x.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, CharactersBackpacksBatchSixCatalog.All.Count(static x => x.IsCharm));

        Assert.All(CharactersBackpacksBatchSixCatalog.All, static item =>
        {
            Assert.Equal(-5, item.StaticMeshImport);
            Assert.Null(item.StaticMeshPath);
        });
    }

    [Fact]
    public void CanBeMergedFalseIsPreservedOnlyOnSnowGlobeAndChatteringTeeth()
    {
        CharactersBackpacksBatch6Definition[] withFlag = CharactersBackpacksBatchSixCatalog.All
            .Where(static x => x.CanBeMerged.HasValue)
            .ToArray();
        Assert.Equal(2, withFlag.Length);
        Assert.All(withFlag, static item => Assert.False(item.CanBeMerged));
        Assert.Contains(CharactersBackpacksBatchSixCatalog.CharmSnowGlobe01A, withFlag);
        Assert.Contains(CharactersBackpacksBatchSixCatalog.CharmChatteringTeeth, withFlag);

        CharactersBackpacksBatch6Definition[] withoutFlag = CharactersBackpacksBatchSixCatalog.All
            .Where(static x => !x.CanBeMerged.HasValue)
            .ToArray();
        Assert.Equal(23, withoutFlag.Length);
        Assert.All(withoutFlag, static item => Assert.Null(item.CanBeMerged));
    }

    [Fact]
    public void NotableVerbatimSpellingsAndFolderMappingsArePreserved()
    {
        Assert.Equal("DA_VP_BackpackCharm_CasettePlayer_01_A", CharactersBackpacksBatchSixCatalog.CharmCasettePlayer01A.Name);
        Assert.Equal(
            "/Game/Pioneer/Characters/Backpacks/Charms/Walkman_01/DA_VP_BackpackCharm_CasettePlayer_01_A",
            CharactersBackpacksBatchSixCatalog.CharmCasettePlayer01A.DataAssetPackage);

        Assert.Equal("DA_VP_BackpackCharm_SpaceBlaster", CharactersBackpacksBatchSixCatalog.CharmSpaceBlaster.Name);
        Assert.Equal(
            "/Game/Pioneer/Characters/Backpacks/Charms/SpaceGun_01/DA_VP_BackpackCharm_SpaceBlaster",
            CharactersBackpacksBatchSixCatalog.CharmSpaceBlaster.DataAssetPackage);

        Assert.Equal("DA_VP_BackpackCharm_ChatteringTeeth", CharactersBackpacksBatchSixCatalog.CharmChatteringTeeth.Name);
        Assert.Equal(
            "/Game/Pioneer/Characters/Backpacks/Charms/TalkingTeeth_01/DA_VP_BackpackCharm_ChatteringTeeth",
            CharactersBackpacksBatchSixCatalog.CharmChatteringTeeth.DataAssetPackage);

        Assert.Equal("DA_VP_BackpackCharm_Sundial", CharactersBackpacksBatchSixCatalog.CharmSundial.Name);
    }
}
