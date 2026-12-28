using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchSixCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchSixCatalog.PackageCount);
        Assert.Equal(37, CharactersAssetsBatchSixCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchSixVisualPartEntry> entries = CharactersAssetsBatchSixCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Banshee"));
        Assert.Equal(9, entries.Count(e => e.OutfitFolder == "Batter"));
        Assert.Equal(6, entries.Count(e => e.OutfitFolder == "Beekeeper"));
        Assert.Equal(2, entries.Count(e => e.OutfitFolder == "Bells"));
        Assert.Equal(
            CharactersAssetsBatchSixCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchSixCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchSixCatalog.SetVisibilityModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });

        CharactersAssetsBatchSixVisualPartEntry mask = Assert.Single(entries, e => e.AssetName == "DA_VP_Beekeeper_Mask");
        Assert.NotNull(mask.WrapDeformation);
        Assert.True(mask.WrapDeformation!.IsWrapDeformed);
        Assert.True(mask.WrapDeformation!.IsWrapDeformedByHeadComponent);
        Assert.Equal(24, entries.Count(e => e.WrapDeformation is null));
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(10, CharactersAssetsBatchSixCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchSixCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });
        Assert.Equal(4, CharactersAssetsBatchSixCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(6, CharactersAssetsBatchSixCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        Assert.Equal(2, CharactersAssetsBatchSixCatalog.SetVisibilityModifierEntries.Count);
        Assert.All(CharactersAssetsBatchSixCatalog.SetVisibilityModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:1ab80e36abe76901", e.ExportClass);
            Assert.Null(e.PartPath);
        });
    }
}
