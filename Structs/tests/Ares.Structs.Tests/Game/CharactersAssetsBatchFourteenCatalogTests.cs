using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchFourteenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchFourteenCatalog.PackageCount);
        Assert.Equal(39, CharactersAssetsBatchFourteenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchFourteenVisualPartEntry> entries = CharactersAssetsBatchFourteenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(10, entries.Count(e => e.OutfitFolder == "GrandRacer"));
        Assert.Equal(7, entries.Count(e => e.OutfitFolder == "Greenhorn"));
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Gsuit"));
        Assert.Equal(
            CharactersAssetsBatchFourteenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchFourteenCatalog.SetMaterialModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(11, CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Equal(17, e.BoneTransforms.Count);
        });
        Assert.Equal(4, CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(1, CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 15));
        Assert.Equal(6, CharactersAssetsBatchFourteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        IReadOnlyList<CharactersAssetsBatchFourteenSetMaterialModifierEntry> matMods = CharactersAssetsBatchFourteenCatalog.SetMaterialModifierEntries;
        Assert.Equal(3, matMods.Count);
        Assert.All(matMods, e =>
        {
            Assert.Equal("ScriptImport:3133562cf09a8e65", e.ExportClass);
            Assert.Equal(false, e.SetInGameMaterial);
            Assert.Equal(true, e.SetFrontEndMaterial);
            Assert.Null(e.MaterialPath);
            Assert.NotNull(e.FrontEndMaterialPath);
        });
        Assert.Equal(2, matMods.Count(e => e.MaterialSlot is null));
        Assert.Equal(1, matMods.Count(e => e.MaterialSlot == 1));
    }
}
