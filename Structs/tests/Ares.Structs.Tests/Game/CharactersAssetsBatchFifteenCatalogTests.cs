using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchFifteenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchFifteenCatalog.PackageCount);
        Assert.Equal(35, CharactersAssetsBatchFifteenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchFifteenVisualPartEntry> entries = CharactersAssetsBatchFifteenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(16, entries.Count(e => e.OutfitFolder == "Hazard"));
        Assert.Equal(9, entries.Count(e => e.OutfitFolder == "Helix"));
        Assert.Equal(
            CharactersAssetsBatchFifteenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchFifteenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchFifteenCatalog.SetMaterialModifierEntries.Count
                + CharactersAssetsBatchFifteenCatalog.SetVisibilityModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(6, CharactersAssetsBatchFifteenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchFifteenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Equal(17, e.BoneTransforms.Count);
        });
        Assert.Equal(2, CharactersAssetsBatchFifteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(4, CharactersAssetsBatchFifteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        CharactersAssetsBatchFifteenSetMaterialModifierEntry matMod = Assert.Single(CharactersAssetsBatchFifteenCatalog.SetMaterialModifierEntries);
        Assert.Equal("DA_VP_Hazard_Visor", matMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetMaterialModifier_0", matMod.ExportName);
        Assert.Equal("ScriptImport:3133562cf09a8e65", matMod.ExportClass);
        Assert.Equal(false, matMod.SetInGameMaterial);
        Assert.Equal(true, matMod.SetFrontEndMaterial);
        Assert.Equal(1, matMod.MaterialSlot);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/AgileAstronaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd",
            matMod.MaterialPath);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Hazard/Visor/MI_Hazard_Visor_Glass_FrontEnd.MI_Hazard_Visor_Glass_FrontEnd",
            matMod.FrontEndMaterialPath);

        IReadOnlyList<CharactersAssetsBatchFifteenSetVisibilityModifierEntry> visMods = CharactersAssetsBatchFifteenCatalog.SetVisibilityModifierEntries;
        Assert.Equal(3, visMods.Count);
        Assert.All(visMods, e =>
        {
            Assert.Equal("ScriptImport:1ab80e36abe76901", e.ExportClass);
            Assert.NotNull(e.PartPath);
        });
    }
}
