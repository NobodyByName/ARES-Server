using System.Collections.Immutable;
using Ares.Structs.Game.SessionModifiers;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="SessionModifiersBatchEightFinalCatalog"/>.
/// </summary>
public sealed class SessionModifiersBatchEightFinalCatalogTests
{
    [Fact]
    public void All_ContainsAllTwentyFinalWeatherModifiersWithNullUnresolvedImports()
    {
        ImmutableArray<SessionModifiersBatchEightFinalDefinition> all = SessionModifiersBatchEightFinalCatalog.All;

        Assert.Equal(20, all.Length);
        Assert.Equal(20, all.Select(m => m.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(20, all.Select(m => m.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (SessionModifiersBatchEightFinalDefinition mod in all)
        {
            Assert.StartsWith("/Game/Pioneer/SessionModifiers/DA_SessionMod_Weather_", mod.DataAssetPackage, StringComparison.Ordinal);
            Assert.Equal(3, mod.TargetType);
            Assert.Equal(1, mod.ModifierTypeExportIndex);
            Assert.Null(mod.PersistenceDataAssetPath);
            Assert.Null(mod.GameplayEffectTypePath);
        }
    }

    [Fact]
    public void RepresentativeWeatherModifiers_MatchCookedAssetNamesAndCasing()
    {
        Assert.Equal("DA_SessionMod_Weather_TheBlueGate_ColdDay", SessionModifiersBatchEightFinalCatalog.WeatherTheBlueGateColdDay.Name);
        Assert.Equal("DA_SessionMod_Weather_Riventides_Frigate_Overcast", SessionModifiersBatchEightFinalCatalog.WeatherRiventidesFrigateOvercast.Name);
        Assert.Equal("DA_SessionMod_Weather_RivenTides_BuriedDay", SessionModifiersBatchEightFinalCatalog.WeatherRivenTidesBuriedDay.Name);
        Assert.Equal("DA_SessionMod_Weather_Night", SessionModifiersBatchEightFinalCatalog.WeatherNight.Name);
    }
}
