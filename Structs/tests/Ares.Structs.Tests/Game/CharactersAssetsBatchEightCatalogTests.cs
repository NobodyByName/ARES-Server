using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchEightCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchEightCatalog.PackageCount);
        Assert.Equal(27, CharactersAssetsBatchEightCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchEightVisualPartEntry> entries = CharactersAssetsBatchEightCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(24, entries.Count(e => e.OutfitFolder == "Buttero"));
        Assert.Equal(1, entries.Count(e => e.OutfitFolder == "CasualPilot"));
        Assert.Equal(1, entries.Count(e => e.MeshImportIndex is null));
        Assert.Equal(
            CharactersAssetsBatchEightCatalog.CompleteExportCount,
            entries.Count + CharactersAssetsBatchEightCatalog.OffsetBoneModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });

        Assert.Equal(6, entries.Count(e => e.WrapDeformation is not null));
        Assert.All(entries.Where(e => e.WrapDeformation is not null), e =>
        {
            Assert.True(e.WrapDeformation!.IsWrapDeformed);
            Assert.NotNull(e.WrapDeformation!.OptionalWrapDeformerMeshImportIndex);
            Assert.Null(e.WrapDeformation!.OptionalWrapDeformerMeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(2, CharactersAssetsBatchEightCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchEightCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("DA_VP_Buttero_Shirt", e.OwnerAssetName);
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Null(e.BonePriority);
            Assert.Equal(17, e.BoneTransforms.Count);
        });
    }
}
