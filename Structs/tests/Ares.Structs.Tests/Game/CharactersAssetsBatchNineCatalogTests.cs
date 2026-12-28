using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchNineCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchNineCatalog.PackageCount);
        Assert.Equal(33, CharactersAssetsBatchNineCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchNineVisualPartEntry> entries = CharactersAssetsBatchNineCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(5, entries.Count(e => e.OutfitFolder == "CasualPilot"));
        Assert.Equal(7, entries.Count(e => e.OutfitFolder == "Cosmonaut"));
        Assert.Equal(10, entries.Count(e => e.OutfitFolder == "Dashwood"));
        Assert.Equal(3, entries.Count(e => e.OutfitFolder == "Deep_Sea_Diver"));
        Assert.Equal(
            CharactersAssetsBatchNineCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchNineCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchNineCatalog.SetMaterialModifierEntries.Count
                + CharactersAssetsBatchNineCatalog.SetMeshModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(5, CharactersAssetsBatchNineCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchNineCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Null(e.BonePriority);
            Assert.Equal(17, e.BoneTransforms.Count);
        });

        Assert.Equal(2, CharactersAssetsBatchNineCatalog.SetMaterialModifierEntries.Count);
        Assert.All(CharactersAssetsBatchNineCatalog.SetMaterialModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:3133562cf09a8e65", e.ExportClass);
            Assert.False(e.SetInGameMaterial);
            Assert.Null(e.MaterialPath);
            Assert.True(e.SetFrontEndMaterial);
            Assert.Equal(1, e.MaterialSlot);
            Assert.Equal(
                "/Game/Pioneer/Characters/Assets/Cosmonaut/Helmet/MI_Helmet_Helmet_Glass_FrontEnd.MI_Helmet_Helmet_Glass_FrontEnd",
                e.FrontEndMaterialPath);
        });

        CharactersAssetsBatchNineSetMeshModifierEntry meshMod = Assert.Single(CharactersAssetsBatchNineCatalog.SetMeshModifierEntries);
        Assert.Equal("DA_VP_Dashwood_Scarf", meshMod.OwnerAssetName);
        Assert.Equal("ScriptImport:3ece484f0fa14ea7", meshMod.ExportClass);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Dashwood/Scarf/SK_Dashwood_Scarf.SK_Dashwood_Scarf",
            meshMod.SkeletalMeshPath);
    }
}
