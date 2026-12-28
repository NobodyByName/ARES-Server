using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchTenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchTenCatalog.PackageCount);
        Assert.Equal(34, CharactersAssetsBatchTenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchTenVisualPartEntry> entries = CharactersAssetsBatchTenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(1, entries.Count(e => e.OutfitFolder == "Deep_Sea_Diver"));
        Assert.Equal(6, entries.Count(e => e.OutfitFolder == "Drafty"));
        Assert.Equal(11, entries.Count(e => e.OutfitFolder == "Driftcoat"));
        Assert.Equal(7, entries.Count(e => e.OutfitFolder == "Dweller"));
        Assert.Equal(
            CharactersAssetsBatchTenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchTenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchTenCatalog.SetMaterialModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(7, CharactersAssetsBatchTenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchTenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });
        Assert.Equal(3, CharactersAssetsBatchTenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(4, CharactersAssetsBatchTenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        Assert.Equal(2, CharactersAssetsBatchTenCatalog.SetMaterialModifierEntries.Count);
        Assert.All(CharactersAssetsBatchTenCatalog.SetMaterialModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:3133562cf09a8e65", e.ExportClass);
            Assert.False(e.SetInGameMaterial);
            Assert.True(e.SetFrontEndMaterial);
            Assert.Equal(1, e.MaterialSlot);
            Assert.Equal(
                "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
                e.MaterialPath);
            Assert.Equal(
                "/Game/Pioneer/Characters/Assets/Driftcoat/Visor/MI_Driftcoat_Visor_Glass_FrontEnd.MI_Driftcoat_Visor_Glass_FrontEnd",
                e.FrontEndMaterialPath);
        });
    }
}
