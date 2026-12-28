using System.Collections.Immutable;
using Ares.Structs.Game.Ui;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="UiConfigurationBatch1Catalog"/>.
/// </summary>
public sealed class UiConfigurationBatch1CatalogTests
{
    [Fact]
    public void Packages_CoversAllTwentyOneAssetsWithExactExportCounts()
    {
        ImmutableArray<UiConfigurationBatch1PackageEntry> packages = UiConfigurationBatch1Catalog.Packages;

        Assert.Equal(UiConfigurationBatch1Catalog.PackageCount, packages.Length);
        Assert.Equal(21, packages.Length);
        Assert.Equal(21, packages.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(UiConfigurationBatch1Catalog.ExportCount, packages.Sum(p => p.ExportCount));
        Assert.Equal(UiConfigurationBatch1Catalog.CompleteExportCount, packages.Sum(p => p.CompleteExportCount));
        Assert.Equal(UiConfigurationBatch1Catalog.ErrorExportCount, packages.Sum(p => p.ErrorExportCount));
        Assert.Equal(0, UiConfigurationBatch1Catalog.RemainingUnextractedCount);

        foreach (UiConfigurationBatch1PackageEntry pkg in packages)
        {
            Assert.StartsWith("/Game/Pioneer/UI/Configuration/", pkg.DataAssetPackage, StringComparison.Ordinal);
            Assert.Equal(pkg.ExportCount, pkg.CompleteExportCount + pkg.ErrorExportCount);
            if (pkg.ErrorExportCount > 0)
            {
                Assert.NotNull(pkg.SchemaError);
            }
            else
            {
                Assert.Null(pkg.SchemaError);
            }
        }
    }

    [Fact]
    public void DecodedConfigurationTables_PreserveExpectedCountsAndNullRefs()
    {
        Assert.Equal(32, UiConfigurationBatch1Catalog.Colors.Length);
        Assert.Equal(9, UiConfigurationBatch1Catalog.Opacities.Length);
        Assert.Equal(12, UiConfigurationBatch1Catalog.ActionNavigation.Length);
        Assert.Equal(130, UiConfigurationBatch1Catalog.Sounds.Length);
        Assert.Equal(3, UiConfigurationBatch1Catalog.OnboardingTriggers.Length);
        Assert.Equal(5, UiConfigurationBatch1Catalog.InputAxisNames.Length);
        Assert.Equal(41, UiConfigurationBatch1Catalog.InputActionNames.Length);
        Assert.Single(UiConfigurationBatch1Catalog.AlwaysGameplayActions);
        Assert.Equal(13, UiConfigurationBatch1Catalog.PermanentActions.Length);
        Assert.Equal(12, UiConfigurationBatch1Catalog.PlatformIconSlotCount);
        Assert.Equal(2, UiConfigurationBatch1Catalog.FirstPartyStoreProductKeys.Length);
        Assert.Equal(23, UiConfigurationBatch1Catalog.GenericPioneerHintCount);
        Assert.Equal(1, UiConfigurationBatch1Catalog.NpxGenericHintCount);

        Assert.All(UiConfigurationBatch1Catalog.Sounds, s => Assert.Null(s.SoundAssetRef));
        Assert.All(UiConfigurationBatch1Catalog.OnboardingTriggers, t => Assert.Null(t.ItemDataAssetRef));
        Assert.All(UiConfigurationBatch1Catalog.ActionNavigation, a => Assert.Null(a.DisplayText.Source));
    }

    [Fact]
    public void HudSettingsAndNpxHintConditions_PreserveVerbatimValues()
    {
        Assert.Equal(30f, UiConfigurationBatch1Catalog.DistanceScaling.InMin);
        Assert.Equal(200f, UiConfigurationBatch1Catalog.DistanceScaling.InMax);
        Assert.Equal(1f, UiConfigurationBatch1Catalog.DistanceScaling.OutMin);
        Assert.Equal(0.6f, UiConfigurationBatch1Catalog.DistanceScaling.OutMax);

        Assert.Equal(5f, UiConfigurationBatch1Catalog.ParallaxTransparency.InMin);
        Assert.Equal(25f, UiConfigurationBatch1Catalog.ParallaxTransparency.InMax);
        Assert.Equal(1f, UiConfigurationBatch1Catalog.ParallaxTransparency.OutMin);
        Assert.Equal(0f, UiConfigurationBatch1Catalog.ParallaxTransparency.OutMax);

        Assert.Equal(30f, UiConfigurationBatch1Catalog.DistanceTextTransparency.InMin);
        Assert.Equal(35f, UiConfigurationBatch1Catalog.DistanceTextTransparency.InMax);
        Assert.Null(UiConfigurationBatch1Catalog.DistanceTextTransparency.OutMin);
        Assert.Null(UiConfigurationBatch1Catalog.DistanceTextTransparency.OutMax);

        Assert.Equal(5, UiConfigurationBatch1Catalog.NpxHintConditions.Length);
        Assert.Equal(78, UiConfigurationBatch1Catalog.NpxHintConditions.Sum(c => c.ExportCount));

        UiConfigurationBatch1NpxHintConditionSet map =
            UiConfigurationBatch1Catalog.NpxHintConditions.Single(c => c.Name == "DA_NPX_Hint_Conditions_Map");
        Assert.Equal(9, map.ExportCount);
        Assert.Contains("UI.NPX.OpenMap", map.TagNames);
        Assert.Contains("GameMode.OnboardingArray", map.TagNames);
        Assert.Contains("UI.Nav.InGame.Map", map.TagNames);
        Assert.Contains(8, map.Durations);
        Assert.Contains(1, map.RoundCounts);
        Assert.Contains(3, map.TimesSeenCounts);
    }
}
