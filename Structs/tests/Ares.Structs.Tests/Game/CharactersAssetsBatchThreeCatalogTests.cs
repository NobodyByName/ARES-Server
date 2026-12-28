using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchThreeCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchThreeCatalog.PackageCount);
        Assert.Equal(29, CharactersAssetsBatchThreeCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchThreeVisualPartEntry> entries = CharactersAssetsBatchThreeCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "ArcCore"));
        Assert.Equal(17, entries.Count(e => e.OutfitFolder == "Aries"));
        Assert.Equal(
            CharactersAssetsBatchThreeCatalog.CompleteExportCount,
            entries.Count + CharactersAssetsBatchThreeCatalog.OffsetBoneModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void OffsetBoneModifiers_MatchExtractedExports()
    {
        IReadOnlyList<CharactersAssetsBatchThreeOffsetBoneModifierEntry> entries = CharactersAssetsBatchThreeCatalog.OffsetBoneModifierEntries;
        Assert.Equal(4, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });

        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_ArcCore_Torso"));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Aries_Hood"));
    }
}
