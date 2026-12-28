using System.Collections.Immutable;
using Ares.Structs.Game.SessionModifiers;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SessionModifiersBatchFiveCatalog"/>.
/// </summary>
public sealed class SessionModifiersBatchFiveCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFiveExtractedModifiersWithNullUnresolvedImports()
    {
        ImmutableArray<SessionModifiersBatchFiveDefinition> all = SessionModifiersBatchFiveCatalog.All;

        Assert.Equal(25, all.Length);
        Assert.Equal(25, all.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(25, all.Select(m => m.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (SessionModifiersBatchFiveDefinition mod in all)
        {
            Assert.StartsWith("/Game/Pioneer/SessionModifiers/", mod.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(mod.PersistenceDataAssetPath);
            Assert.Null(mod.GameplayEffectTypePath);
        }
    }

    [Fact]
    public void PersistenceModifiers_PreserveExactIdentifierTagsAndAssetIds()
    {
        ImmutableArray<SessionModifiersBatchFiveDefinition> persistence =
        [
            .. SessionModifiersBatchFiveCatalog.All
                .Where(m => m.IdentifierTag is not null),
        ];

        Assert.Equal(7, persistence.Length);
        Assert.Equal(7, persistence.Select(m => m.AssetId).Distinct().Count());
        Assert.All(persistence, m =>
        {
            Assert.NotNull(m.AssetId);
            Assert.Null(m.TargetType);
            Assert.Null(m.ModifierTypeExportIndex);
        });

        Assert.Equal("Online.SessionMod.Loot.RarityLegendary", SessionModifiersBatchFiveCatalog.LootRarityLegendary.IdentifierTag);
        Assert.Equal(-1068363778, SessionModifiersBatchFiveCatalog.LootRarityLegendary.AssetId);
        Assert.Equal("Online.SessionMod.Loot.Boost020", SessionModifiersBatchFiveCatalog.LootBoost020.IdentifierTag);
        Assert.Equal(830585599, SessionModifiersBatchFiveCatalog.LootBoost020.AssetId);
    }

    [Fact]
    public void WeatherModifiers_ShareTargetTypeAndPreserveNullPersistenceFields()
    {
        ImmutableArray<SessionModifiersBatchFiveDefinition> weather =
        [
            .. SessionModifiersBatchFiveCatalog.All
                .Where(m => m.Name.StartsWith("DA_SessionMod_Weather_", StringComparison.Ordinal)),
        ];

        Assert.Equal(18, weather.Length);
        Assert.All(weather, m =>
        {
            Assert.Null(m.IdentifierTag);
            Assert.Null(m.AssetId);
            Assert.Equal(3, m.TargetType);
            Assert.Equal(1, m.ModifierTypeExportIndex);
        });
    }
}
