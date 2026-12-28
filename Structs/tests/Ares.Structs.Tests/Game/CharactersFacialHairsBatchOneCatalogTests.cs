using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersFacialHairsBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndCategories()
    {
        IReadOnlyList<CharactersFacialHairsBatchOneVisualPartEntry> visualParts = CharactersFacialHairsBatchOneCatalog.VisualPartEntries;
        IReadOnlyList<CharactersFacialHairsBatchOneSetMeshModifierEntry> meshMods = CharactersFacialHairsBatchOneCatalog.SetMeshModifierEntries;
        IReadOnlyList<CharactersFacialHairsBatchOneSetVisibilityModifierEntry> visMods = CharactersFacialHairsBatchOneCatalog.SetVisibilityModifierEntries;

        Assert.Equal(12, visualParts.Count);
        Assert.Equal(12, visualParts.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(5, meshMods.Count);
        Assert.Equal(8, visMods.Count);
        Assert.Equal(25, visualParts.Count + meshMods.Count + visMods.Count);

        Assert.All(visualParts, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Characters/FacialHairs/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });

        Assert.Equal(5, visualParts.Count(e => e.CategoryFolder == "Materials"));
        Assert.Equal(7, visualParts.Count(e => e.CategoryFolder != "Materials"));
        Assert.All(meshMods, m =>
        {
            Assert.Equal("DA_VP_BeardFull", m.OwnerAssetName);
            Assert.Equal("ScriptImport:3ece484f0fa14ea7", m.ExportClass);
            Assert.Equal(26, m.SerialSize);
            Assert.StartsWith("/Game/Pioneer/Characters/FacialHairs/BeardFull/SK_BeardFull_", m.SkeletalMeshPackageName, StringComparison.Ordinal);
        });
        Assert.All(visMods, v =>
        {
            Assert.Equal("ScriptImport:1ab80e36abe76901", v.ExportClass);
            Assert.Equal(6, v.SerialSize);
            Assert.Null(v.PartPath);
        });
    }

    [Fact]
    public void Entries_PreserveKeyMetadataAndNullUnresolvedRefs()
    {
        IReadOnlyList<CharactersFacialHairsBatchOneVisualPartEntry> visualParts = CharactersFacialHairsBatchOneCatalog.VisualPartEntries;

        CharactersFacialHairsBatchOneVisualPartEntry beardFull = Assert.Single(visualParts, e => e.AssetName == "DA_VP_BeardFull");
        Assert.Equal(-15, beardFull.MeshImportIndex);
        Assert.Equal(2177, beardFull.SerialSize);
        Assert.NotNull(beardFull.TagOverrides);
        Assert.Equal(7, beardFull.TagOverrides.Count);
        Assert.NotNull(beardFull.WrapDeformation);
        Assert.True(beardFull.WrapDeformation.IsWrapDeformed);
        Assert.True(beardFull.WrapDeformation.IsWrapDeformedByHeadComponent);

        CharactersFacialHairsBatchOneVisualPartEntry stubbleShort = Assert.Single(visualParts, e => e.AssetName == "DA_VP_StubbleShort");
        Assert.Null(stubbleShort.MeshImportIndex);
        Assert.NotNull(stubbleShort.TagOverrides);
        Assert.Contains("Character.Headgear.CoversHead", stubbleShort.TagOverrides[0].TagDictionary);

        CharactersFacialHairsBatchOneVisualPartEntry sideBurns = Assert.Single(visualParts, e => e.AssetName == "DA_VP_SideBurns");
        Assert.Null(sideBurns.MaterialParameterOverrides);
        Assert.Equal(-11, sideBurns.MeshImportIndex);

        CharactersFacialHairsBatchOneVisualPartEntry blonde = Assert.Single(visualParts, e => e.AssetName == "DA_VP_FacialColorBlonde");
        Assert.Null(blonde.MeshImportIndex);
        Assert.Null(blonde.TagOverrides);
        Assert.NotNull(blonde.MaterialParameterOverrides);
        Assert.Equal(2, blonde.MaterialParameterOverrides.Count);
    }
}
