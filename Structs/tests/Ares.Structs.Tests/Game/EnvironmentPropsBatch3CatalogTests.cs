using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch3Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch3CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsFifteenEntriesWithExactOverridesAndNullRefs()
    {
        ImmutableArray<EnvironmentPropsBatch3LootContainerDefinition> entries = EnvironmentPropsBatch3Catalog.AllLootContainers;

        Assert.Equal(15, entries.Length);
        Assert.Equal(15, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(15, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch3LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch3MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }

        Assert.Equal(7, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(1, entries.Single(e => e.Name == "DA_LootContainer_TimeStamp_03_A").MaxContainersPerGroup);
        Assert.Equal(3, entries.Single(e => e.Name == "DA_LootContainer_ArcPayload_01").MaxContainersPerGroup);
        Assert.Equal(3, entries.Single(e => e.Name == "DA_LootContainer_Gvt_Generator_M_02_A").MaterialOverrideContainerClasses.Length);
        Assert.Equal(7, entries.Single(e => e.Name == "DA_LootContainer_Gvt_Server_01_x400z250_Door").MaterialOverrideContainerClasses.Length);
    }

    [Fact]
    public void AllEffects_ContainsNineEntriesIncludingStartButtonEfffect()
    {
        ImmutableArray<EnvironmentPropsBatch3EffectDefinition> effects = EnvironmentPropsBatch3Catalog.AllEffects;

        Assert.Equal(9, effects.Length);
        Assert.Equal(9, effects.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Contains(effects, e => e.Name == "DA_DeforesterStartButtonEfffect");

        EnvironmentPropsBatch3EffectDefinition venting = effects.Single(e => e.Name == "DA_DeforesterVentingEffect");
        Assert.Equal(-40d, venting.AudioNormalOffset);
        Assert.Equal(1.5d, venting.AudioFadeOutTime);
        Assert.True(venting.ForceFeedbackLooping);

        EnvironmentPropsBatch3EffectDefinition broken = effects.Single(e => e.Name == "DA_FX_ExtractionBroken");
        Assert.True(broken.AudioAttachToComponent);
        Assert.Equal(0, broken.AudioAttachmentRule);
        Assert.Equal(170d, broken.AudioNormalOffset);

        EnvironmentPropsBatch3EffectDefinition rocket = effects.Single(e => e.Name == "DA_Extractor_IndividualRocket_Launch");
        Assert.True(rocket.NiagaraAttachToComponent);
        Assert.Equal(2, rocket.NiagaraAttachmentRule);
        Assert.False(rocket.NiagaraCanBePredicted);
        Assert.True(rocket.NiagaraForceDestroyOnStop);
        Assert.Null(rocket.DefaultSound);
        Assert.Null(rocket.ForceFeedbackLooping);
    }

    [Fact]
    public void LandedProbeSettings_MatchesEmptyCookedAsset()
    {
        EnvironmentPropsBatch3EmptySettingsDefinition settings = EnvironmentPropsBatch3Catalog.LandedProbeSettings;

        Assert.Equal("DA_LandedProbeSettings", settings.Name);
        Assert.Equal("/Game/Pioneer/Environment/Props/Interactables/Probe_01/DA_LandedProbeSettings", settings.DataAssetPackage);
        Assert.Equal(6, settings.SerialSize);
    }
}
