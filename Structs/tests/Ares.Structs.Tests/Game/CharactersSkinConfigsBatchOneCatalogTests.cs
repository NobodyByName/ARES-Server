using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersSkinConfigsBatchOneCatalogTests
{
    [Fact]
    public void Entries_MatchExtractedCountsAndUnresolvedRefsAreNull()
    {
        IReadOnlyList<CharactersSkinConfigsBatchOneEntry> entries = CharactersSkinConfigsBatchOneCatalog.Entries;
        Assert.Equal(6, entries.Count);
        Assert.Equal(6, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(entries, e =>
        {
            Assert.Equal("NPC", e.CategoryFolder);
            Assert.StartsWith("/Game/Pioneer/Characters/SkinConfigs/NPC/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:3f541a2db3bb2571", e.ExportClass);
            Assert.Equal(10 + (e.SkinConfigCount * 4), e.SerialSize);
            Assert.Null(e.SkinConfigPaths);
        });
    }

    [Fact]
    public void Entries_SatisfySubsetCountTotals()
    {
        IReadOnlyList<CharactersSkinConfigsBatchOneEntry> entries = CharactersSkinConfigsBatchOneCatalog.Entries;
        int all = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_All").SkinConfigCount;
        int allNoRaiders = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_AllNoRaiders").SkinConfigCount;
        int civilians = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_Civilians").SkinConfigCount;
        int janitors = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_Janitors").SkinConfigCount;
        int raiders = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_Raiders").SkinConfigCount;
        int recruits = Assert.Single(entries, e => e.AssetName == "DA_SkinConfig_Recruits").SkinConfigCount;

        Assert.Equal(allNoRaiders, civilians + janitors + recruits);
        Assert.Equal(all, allNoRaiders + raiders);
    }
}
