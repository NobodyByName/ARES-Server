using System.Collections.Immutable;
using Ares.Structs.Game.Characters;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="CharactersHeroesBatch1Catalog"/>.
/// </summary>
public sealed class CharactersHeroesBatch1CatalogTests
{
    [Fact]
    public void CatalogCounts_MatchExtractedFivePackagesAndZeroRemaining()
    {
        Assert.Equal(CharactersHeroesBatch1Catalog.PackageCount, CharactersHeroesBatch1Catalog.CharacterXpAssets.Length);
        Assert.Equal(5, CharactersHeroesBatch1Catalog.PackageCount);
        Assert.Equal(5, CharactersHeroesBatch1Catalog.ExportCount);
        Assert.Equal(5, CharactersHeroesBatch1Catalog.CompleteExportCount);
        Assert.Equal(0, CharactersHeroesBatch1Catalog.ErrorExportCount);
        Assert.Equal(0, CharactersHeroesBatch1Catalog.RemainingUnextractedCount);
    }

    [Fact]
    public void CharacterXpAssets_PreserveUniqueAssetIdsAndTags()
    {
        ImmutableArray<CharactersHeroesBatch1Entry> assets = CharactersHeroesBatch1Catalog.CharacterXpAssets;
        Assert.Equal(5, assets.Select(a => a.AssetId).Distinct().Count());
        Assert.Equal(5, assets.Select(a => a.IdentifierTagName).Distinct().Count());
        Assert.All(assets, a =>
        {
            Assert.Equal(24, a.SerialSize);
            Assert.StartsWith("Online.Bucket.CharacterXP.", a.IdentifierTagName, StringComparison.Ordinal);
        });
    }

    [Fact]
    public void CharacterXpAssets_MatchExpectedHeroEntries()
    {
        ImmutableArray<CharactersHeroesBatch1Entry> assets = CharactersHeroesBatch1Catalog.CharacterXpAssets;
        Assert.Equal(1111130253, assets.Single(a => a.HeroFolder == "Bilguun").AssetId);
        Assert.Equal(-1911953327, assets.Single(a => a.HeroFolder == "Celeste").AssetId);
        Assert.Equal(799551165, assets.Single(a => a.HeroFolder == "Kalika").AssetId);
        Assert.Equal(-702564018, assets.Single(a => a.HeroFolder == "Lance").AssetId);
        Assert.Equal(1365594489, assets.Single(a => a.HeroFolder == "Tian").AssetId);
    }
}
