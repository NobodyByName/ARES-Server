using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchFourCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchFourCatalog.PackageCount);
        Assert.Equal(29, CharactersAssetsBatchFourCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchFourVisualPartEntry> entries = CharactersAssetsBatchFourCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(12, entries.Count(e => e.OutfitFolder == "Aries"));
        Assert.Equal(9, entries.Count(e => e.OutfitFolder == "Astronaut"));
        Assert.Equal(4, entries.Count(e => e.OutfitFolder == "Aviator"));
        Assert.Equal(
            CharactersAssetsBatchFourCatalog.CompleteExportCount,
            entries.Count + CharactersAssetsBatchFourCatalog.OffsetBoneModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void OffsetBoneModifiers_MatchExtractedExports()
    {
        IReadOnlyList<CharactersAssetsBatchFourOffsetBoneModifierEntry> entries = CharactersAssetsBatchFourCatalog.OffsetBoneModifierEntries;
        Assert.Equal(4, entries.Count);
        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });

        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Aries_Shirt"));
        Assert.Equal(2, entries.Count(e => e.OwnerAssetName == "DA_VP_Astronaut_OverallTop"));
    }
}
