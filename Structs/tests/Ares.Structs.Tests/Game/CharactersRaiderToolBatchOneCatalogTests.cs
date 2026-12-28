using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersRaiderToolBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndNullUnresolvedImports()
    {
        IReadOnlyList<CharactersRaiderToolBatchOneEntry> entries = CharactersRaiderToolBatchOneCatalog.Entries;
        Assert.Equal(17, entries.Count);
        Assert.Equal(17, entries.Select(e => e.ToolFolder).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(17, entries.Select(e => e.PackagePath).Distinct(StringComparer.Ordinal).Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Characters/RaiderTool/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3ca98ff305216ba7", e.ExportClass);
            Assert.Null(e.BasePartStaticMeshTargetPath);
            Assert.Null(e.BasePartSkeletalMeshTargetPath);
            Assert.Null(e.SkeletalMeshAnimClassTargetPath);
            CharactersRaiderToolBatchOneWeaponPart part = Assert.Single(e.WeaponParts);
            Assert.Null(part.MeshTargetPath);
            Assert.Null(part.SkeletalMeshTargetPath);
            Assert.Null(part.SkeletalMeshAnimClassTargetPath);
        });
    }

    [Fact]
    public void Entries_PreserveVerbatimFolderAndAssetNameQuirks()
    {
        IReadOnlyList<CharactersRaiderToolBatchOneEntry> entries = CharactersRaiderToolBatchOneCatalog.Entries;

        CharactersRaiderToolBatchOneEntry arc = Assert.Single(entries, e => e.ToolFolder == "ArcTool_01");
        Assert.Equal("DA_WeaponVisuals_AnthropologistStaffTool_01", arc.AssetName);

        Assert.Equal(2, entries.Count(e => e.AssetName == "DA_WeaponVisuals_AnthropologistStaffTool_01"));

        CharactersRaiderToolBatchOneEntry relaxed = Assert.Single(entries, e => e.ToolFolder == "RelaxedAustronautTool_01");
        Assert.Equal("DA_WeaponVisuals_RelaxedAustronautTool_01", relaxed.AssetName);
    }
}
