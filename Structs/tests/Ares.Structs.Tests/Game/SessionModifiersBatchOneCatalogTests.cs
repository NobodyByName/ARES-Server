using System.Collections.Immutable;
using Ares.Structs.Game.SessionModifiers;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values in <see cref="SessionModifiersBatchOneCatalog"/>.
/// </summary>
public sealed class SessionModifiersBatchOneCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveDistinctPersistenceDefinitions()
    {
        ImmutableArray<SessionModifiersBatchOneDefinition> all = SessionModifiersBatchOneCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(s => s.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.IdentifierTag).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(s => s.AssetId).Distinct().Count());

        foreach (SessionModifiersBatchOneDefinition modifier in all)
        {
            Assert.StartsWith("/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_", modifier.DataAssetPackage, StringComparison.Ordinal);
            Assert.EndsWith(modifier.Name, modifier.DataAssetPackage, StringComparison.Ordinal);
            Assert.StartsWith("Online.SessionMod.", modifier.IdentifierTag, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void NonStandardTagMappings_ArePreservedVerbatim()
    {
        Assert.Equal("Online.SessionMod.Loot.Ceasefire", SessionModifiersBatchOneCatalog.CeasefireLoot.IdentifierTag);
        Assert.Equal(-1043806019, SessionModifiersBatchOneCatalog.CeasefireLoot.AssetId);

        Assert.Equal("Online.SessionMod.Loot.ModValue050", SessionModifiersBatchOneCatalog.LootValue050.IdentifierTag);
        Assert.Equal(-495957097, SessionModifiersBatchOneCatalog.LootValue050.AssetId);

        Assert.Equal("Online.SessionMod.Weather.frigate.BuriedCity", SessionModifiersBatchOneCatalog.WeatherBuriedCityFrigateOvercast.IdentifierTag);
        Assert.Equal(1058991542, SessionModifiersBatchOneCatalog.WeatherBuriedCityFrigateOvercast.AssetId);
    }

    [Fact]
    public void CategoryCounts_MatchExtractedValues()
    {
        ImmutableArray<SessionModifiersBatchOneDefinition> all = SessionModifiersBatchOneCatalog.All;

        Assert.Equal(3, all.Count(s => s.IdentifierTag.StartsWith("Online.SessionMod.BleedOutRate", StringComparison.Ordinal)));
        Assert.Equal(6, all.Count(s => s.IdentifierTag.StartsWith("Online.SessionMod.LootDropAmount", StringComparison.Ordinal)));
        Assert.Equal(3, all.Count(s => s.IdentifierTag.StartsWith("Online.SessionMod.Weather.", StringComparison.Ordinal)));
    }
}
