using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchTwoCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchTwoCatalog.PackageCount);
        Assert.Equal(29, CharactersAssetsBatchTwoCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchTwoVisualPartEntry> entries = CharactersAssetsBatchTwoCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(11, entries.Count(e => e.OutfitFolder == "Angler"));
        Assert.Equal(11, entries.Count(e => e.OutfitFolder == "AntlerShaman"));
        Assert.Equal(3, entries.Count(e => e.OutfitFolder == "ArcCore"));
        Assert.Equal(
            CharactersAssetsBatchTwoCatalog.CompleteExportCount,
            entries.Count + CharactersAssetsBatchTwoCatalog.OffsetBoneModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });

        CharactersAssetsBatchTwoVisualPartEntry morph = Assert.Single(entries, e => e.AssetName == "DA_VP_Angler_JacketOn_MorphTarget");
        Assert.Null(morph.MeshImportIndex);
        Assert.NotNull(morph.MaterialOverrides);
        Assert.NotNull(morph.BroadcastTags);

        CharactersAssetsBatchTwoVisualPartEntry arcGloves = Assert.Single(entries, e => e.AssetName == "DA_VP_ArcCore_Gloves");
        Assert.NotNull(arcGloves.MeshImportIndex);
        Assert.Null(arcGloves.MaterialOverrides);
        Assert.Null(arcGloves.BroadcastTags);
    }

    [Fact]
    public void OffsetBoneModifiers_MatchExtractedExports()
    {
        IReadOnlyList<CharactersAssetsBatchTwoOffsetBoneModifierEntry> entries = CharactersAssetsBatchTwoCatalog.OffsetBoneModifierEntries;
        Assert.Equal(4, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });

        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Angler_Sweater"));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_AntlerShaman_UpperBody"));
    }
}
