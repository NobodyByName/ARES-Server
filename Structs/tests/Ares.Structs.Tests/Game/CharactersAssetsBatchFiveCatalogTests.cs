using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchFiveCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchFiveCatalog.PackageCount);
        Assert.Equal(37, CharactersAssetsBatchFiveCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchFiveVisualPartEntry> entries = CharactersAssetsBatchFiveCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(3, entries.Count(e => e.OutfitFolder == "Aviator"));
        Assert.Equal(19, entries.Count(e => e.OutfitFolder == "Bandit"));
        Assert.Equal(3, entries.Count(e => e.OutfitFolder == "Banshee"));
        Assert.Equal(
            CharactersAssetsBatchFiveCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchFiveCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchFiveCatalog.SetMeshModifierEntries.Count
                + CharactersAssetsBatchFiveCatalog.SetVisibilityModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(8, CharactersAssetsBatchFiveCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchFiveCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.NotEmpty(e.BoneTransforms);
        });

        Assert.Equal(2, CharactersAssetsBatchFiveCatalog.SetMeshModifierEntries.Count);
        CharactersAssetsBatchFiveSetMeshModifierEntry glovesMesh = Assert.Single(
            CharactersAssetsBatchFiveCatalog.SetMeshModifierEntries,
            e => e.OwnerAssetName == "DA_VP_Bandit_Gloves");
        Assert.Equal("/Game/Pioneer/Characters/Assets/Bandit/Gloves/SK_Bandit_GlovesNoBrace.SK_Bandit_GlovesNoBrace", glovesMesh.SkeletalMeshPath);

        CharactersAssetsBatchFiveSetMeshModifierEntry upperMesh = Assert.Single(
            CharactersAssetsBatchFiveCatalog.SetMeshModifierEntries,
            e => e.OwnerAssetName == "DA_VP_Bandit_Upperbody");
        Assert.Equal("/Game/Pioneer/Characters/Assets/Bandit/Upperbody/SK_Bandit_UpperbodyNoSleeves.SK_Bandit_UpperbodyNoSleeves", upperMesh.SkeletalMeshPath);

        Assert.Equal(2, CharactersAssetsBatchFiveCatalog.SetVisibilityModifierEntries.Count);
        Assert.All(CharactersAssetsBatchFiveCatalog.SetVisibilityModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:1ab80e36abe76901", e.ExportClass);
            Assert.Null(e.PartPath);
        });
    }
}
