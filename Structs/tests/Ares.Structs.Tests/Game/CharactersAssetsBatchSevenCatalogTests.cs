using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchSevenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchSevenCatalog.PackageCount);
        Assert.Equal(35, CharactersAssetsBatchSevenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchSevenVisualPartEntry> entries = CharactersAssetsBatchSevenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(16, entries.Count(e => e.OutfitFolder == "Bells"));
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Bomber"));
        Assert.Equal(1, entries.Count(e => e.OutfitFolder == "Buttero"));
        Assert.Equal(2, entries.Count(e => e.MeshImportIndex is null));
        Assert.Equal(
            CharactersAssetsBatchSevenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchSevenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchSevenCatalog.SetMaterialModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(8, CharactersAssetsBatchSevenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchSevenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });
        Assert.Equal(4, CharactersAssetsBatchSevenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 30));
        Assert.Equal(4, CharactersAssetsBatchSevenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        Assert.Equal(2, CharactersAssetsBatchSevenCatalog.SetMaterialModifierEntries.Count);
        Assert.All(CharactersAssetsBatchSevenCatalog.SetMaterialModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:3133562cf09a8e65", e.ExportClass);
            Assert.False(e.SetInGameMaterial);
            Assert.True(e.SetFrontEndMaterial);
            Assert.Equal(1, e.MaterialSlot);
            Assert.Equal(
                "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
                e.MaterialPath);
            Assert.Equal(
                "/Game/Pioneer/Characters/Assets/Bells/Mask/MI_Bells_Mask_Glass_FrontEnd.MI_Bells_Mask_Glass_FrontEnd",
                e.FrontEndMaterialPath);
        });
    }
}
