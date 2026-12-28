using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

public sealed class CharactersNpcsBatchOneCatalogTests
{
    [Fact]
    public void VisimeMapping_MatchesExtractedPhonemesAndCurves()
    {
        CharactersNpcsVisimeMappingEntry mapping = CharactersNpcsBatchOneCatalog.VisimeMapping;
        Assert.Equal("DA_Trader_VisimeMapping", mapping.AssetName);
        Assert.Equal("ScriptImport:acd74307d40f42c", mapping.ExportClass);
        Assert.Equal(629, mapping.SerialSize);
        Assert.Equal(7, mapping.MappedVisimes.Count);
        Assert.Equal(39, mapping.MappedVisimes.Sum(v => v.MatchingPhonemes.Count));

        NpcVisimeEntry closed = Assert.Single(mapping.MappedVisimes, v => v.Description == "Closed");
        Assert.Empty(closed.MatchingPhonemes);
        Assert.Equal(0.2f, closed.CurveValue);

        NpcVisimeEntry narrowClosed = Assert.Single(mapping.MappedVisimes, v => v.Description == "NarrowClosed");
        Assert.Equal(5, narrowClosed.MatchingPhonemes.Count);
        Assert.Equal(0.6f, narrowClosed.CurveValue);
    }

    [Fact]
    public void TraderAnimations_MatchExtractedAssetsAndUnresolvedRefsAreNull()
    {
        IReadOnlyList<CharactersNpcsTraderAnimationEntry> entries = CharactersNpcsBatchOneCatalog.TraderAnimations;
        Assert.Equal(6, entries.Count);
        Assert.Equal(6, entries.Select(e => e.AssetName).Distinct(StringComparer.Ordinal).Count());
        Assert.All(entries, e =>
        {
            Assert.StartsWith("/Game/Pioneer/Characters/NPCs/", e.PackagePath, StringComparison.Ordinal);
            Assert.Equal("ScriptImport:25acb189af84d407", e.ExportClass);
            Assert.Null(e.VisimeMappingPath);
            Assert.Null(e.BaseIdleAnimationPath);
        });

        CharactersNpcsTraderAnimationEntry celeste = Assert.Single(entries, e => e.FolderName == "Celeste");
        Assert.Equal(400, celeste.SerialSize);
        Assert.Equal(3, celeste.IdleVariationTransitionDurations.Count);
        Assert.Equal(2, celeste.StillTalkingVariationTransitionDurations.Count);
        Assert.Equal(6, celeste.TraderAnimations.Count);

        CharactersNpcsTraderAnimationEntry juanito = Assert.Single(entries, e => e.FolderName == "Juanito");
        Assert.Equal("MysteriousTrader", juanito.AnimationSetName);
        Assert.Equal(8, juanito.TraderAnimations.Count);
    }
}
