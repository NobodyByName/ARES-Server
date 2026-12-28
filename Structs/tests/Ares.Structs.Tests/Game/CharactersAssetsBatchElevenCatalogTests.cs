using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchElevenCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchElevenCatalog.PackageCount);
        Assert.Equal(35, CharactersAssetsBatchElevenCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchElevenVisualPartEntry> entries = CharactersAssetsBatchElevenCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Dweller"));
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Enforcer"));
        Assert.Equal(8, entries.Count(e => e.OutfitFolder == "Fencer"));
        Assert.Equal(1, entries.Count(e => e.OutfitFolder == "GWRanger"));
        Assert.Equal(
            CharactersAssetsBatchElevenCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchElevenCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchElevenCatalog.SetMaterialModifierEntries.Count
                + CharactersAssetsBatchElevenCatalog.SetMeshModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(8, CharactersAssetsBatchElevenCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchElevenCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });
        Assert.Equal(2, CharactersAssetsBatchElevenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(6, CharactersAssetsBatchElevenCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        CharactersAssetsBatchElevenSetMaterialModifierEntry matMod = Assert.Single(CharactersAssetsBatchElevenCatalog.SetMaterialModifierEntries);
        Assert.Equal("DA_VP_Fencer_Glasses", matMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetMaterialModifier_5", matMod.ExportName);
        Assert.Equal("ScriptImport:3133562cf09a8e65", matMod.ExportClass);
        Assert.False(matMod.SetInGameMaterial);
        Assert.True(matMod.SetFrontEndMaterial);
        Assert.Equal(1, matMod.MaterialSlot);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Fencer/Visor/MI_Visor_Visor_Glass_FrontEnd.MI_Visor_Visor_Glass_FrontEnd",
            matMod.MaterialPath);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Fencer/Glasses/MI_Glasses_Glasses_Glass_FrontEnd.MI_Glasses_Glasses_Glass_FrontEnd",
            matMod.FrontEndMaterialPath);

        CharactersAssetsBatchElevenSetMeshModifierEntry meshMod = Assert.Single(CharactersAssetsBatchElevenCatalog.SetMeshModifierEntries);
        Assert.Equal("DA_VP_Dweller_RobotArm", meshMod.OwnerAssetName);
        Assert.Equal("CustomizationVisualPartSetMeshModifier_1", meshMod.ExportName);
        Assert.Equal("ScriptImport:3ece484f0fa14ea7", meshMod.ExportClass);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Dweller/RobotArm/SK_Dweller_RobotArmGlovesOn.SK_Dweller_RobotArmGlovesOn",
            meshMod.SkeletalMeshPath);
    }
}
