using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchThirteenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchThirteenCatalog.PackageCount);
        Assert.Equal(34, CharactersAssetsBatchThirteenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchThirteenVisualPartEntry> entries = CharactersAssetsBatchThirteenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(11, entries.Count(e => e.OutfitFolder == "Glitch"));
        Assert.Equal(12, entries.Count(e => e.OutfitFolder == "Goalie"));
        Assert.Equal(2, entries.Count(e => e.OutfitFolder == "GrandRacer"));
        Assert.Equal(
            CharactersAssetsBatchThirteenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchThirteenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchThirteenCatalog.SetMaterialModifierEntries.Count
                + CharactersAssetsBatchThirteenCatalog.SetMeshModifierEntries.Count
                + CharactersAssetsBatchThirteenCatalog.SetVisibilityModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(6, CharactersAssetsBatchThirteenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchThirteenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Equal(17, e.BoneTransforms.Count);
        });
        Assert.Equal(2, CharactersAssetsBatchThirteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(4, CharactersAssetsBatchThirteenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        CharactersAssetsBatchThirteenSetMaterialModifierEntry matMod = Assert.Single(CharactersAssetsBatchThirteenCatalog.SetMaterialModifierEntries);
        Assert.Equal("DA_VP_Goalie_Visor", matMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetMaterialModifier_0", matMod.ExportName);
        Assert.Equal("ScriptImport:3133562cf09a8e65", matMod.ExportClass);
        Assert.Null(matMod.SetInGameMaterial);
        Assert.Null(matMod.SetFrontEndMaterial);
        Assert.Null(matMod.FrontEndMaterialPath);
        Assert.Equal(1, matMod.MaterialSlot);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/MI_Goalie_Visor_Glass.MI_Goalie_Visor_Glass",
            matMod.MaterialPath);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/DA_VP_Goalie_Visor.DA_VP_Goalie_Visor",
            matMod.PartPath);

        CharactersAssetsBatchThirteenSetMeshModifierEntry meshMod = Assert.Single(CharactersAssetsBatchThirteenCatalog.SetMeshModifierEntries);
        Assert.Equal("DA_VP_Goalie_Shirt", meshMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetMeshModifier_0", meshMod.ExportName);
        Assert.Equal("ScriptImport:3ece484f0fa14ea7", meshMod.ExportClass);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Goalie/Shirt/SK_Goalie_Shirt.SK_Goalie_Shirt",
            meshMod.SkeletalMeshPath);

        CharactersAssetsBatchThirteenSetVisibilityModifierEntry visMod = Assert.Single(CharactersAssetsBatchThirteenCatalog.SetVisibilityModifierEntries);
        Assert.Equal("DA_VP_Goalie_Visor", visMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetVisibilityModifier_0", visMod.ExportName);
        Assert.Equal("ScriptImport:1ab80e36abe76901", visMod.ExportClass);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Goalie/Visor/DA_VP_Goalie_Visor.DA_VP_Goalie_Visor",
            visMod.PartPath);
    }
}
