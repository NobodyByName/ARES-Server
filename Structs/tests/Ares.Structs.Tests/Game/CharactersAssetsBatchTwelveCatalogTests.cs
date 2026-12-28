using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersAssetsBatchTwelveCatalogTests
{
    [Fact]
    public void VisualPartEntries_MatchExtractedBatchCountsAndOutfits()
    {
        Assert.Equal(25, CharactersAssetsBatchTwelveCatalog.PackageCount);
        Assert.Equal(35, CharactersAssetsBatchTwelveCatalog.CompleteExportCount);

        IReadOnlyList<CharactersAssetsBatchTwelveVisualPartEntry> entries = CharactersAssetsBatchTwelveCatalog.VisualPartEntries;
        Assert.Equal(25, entries.Count);
        Assert.Equal(13, entries.Count(e => e.OutfitFolder == "Ghillie"));
        Assert.Equal(2, entries.Count(e => e.OutfitFolder == "Glitch"));
        Assert.Equal(10, entries.Count(e => e.OutfitFolder == "GWRanger"));
        Assert.Equal(
            CharactersAssetsBatchTwelveCatalog.CompleteExportCount,
            entries.Count
                + CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries.Count
                + CharactersAssetsBatchTwelveCatalog.SetMeshModifierEntries.Count);

        Assert.All(entries, e =>
        {
            Assert.Equal("ScriptImport:2640106fd9d5ddad", e.ExportClass);
            Assert.Null(e.MeshTargetPath);
        });
    }

    [Fact]
    public void ModifierEntries_MatchExtractedValuesAndNulls()
    {
        Assert.Equal(8, CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries.Count);
        Assert.All(CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries, e =>
        {
            Assert.Equal("ScriptImport:2dbd119ebef0a1ba", e.ExportClass);
            Assert.Equal(17, e.BoneTransforms.Count);
        });
        Assert.Equal(2, CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 30));
        Assert.Equal(2, CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority == 20));
        Assert.Equal(4, CharactersAssetsBatchTwelveCatalog.OffsetBoneModifierEntries.Count(e => e.BonePriority is null));

        IReadOnlyList<CharactersAssetsBatchTwelveSetMeshModifierEntry> meshMods = CharactersAssetsBatchTwelveCatalog.SetMeshModifierEntries;
        Assert.Equal(2, meshMods.Count);
        Assert.All(meshMods, e => Assert.Equal("ScriptImport:3ece484f0fa14ea7", e.ExportClass));
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Ghillie/Cable/SK_Ghillie_Cable.SK_Ghillie_Cable",
            meshMods[0].SkeletalMeshPath);
        Assert.Equal(
            "/Game/Pioneer/Characters/Assets/Ghillie/Radio/SK_Ghillie_Radio.SK_Ghillie_Radio",
            meshMods[1].SkeletalMeshPath);
    }
}
