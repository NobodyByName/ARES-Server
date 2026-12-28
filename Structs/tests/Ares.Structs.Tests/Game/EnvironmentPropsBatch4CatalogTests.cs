using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>
/// Focused tests verifying cooked values and explicit <c>null</c> placeholders in <see cref="EnvironmentPropsBatch4Catalog"/>.
/// </summary>
public sealed class EnvironmentPropsBatch4CatalogTests
{
    [Fact]
    public void AllLootContainers_ContainsTwentyTwoEntriesWithVerbatimCasingAndNullRefs()
    {
        ImmutableArray<EnvironmentPropsBatch4LootContainerDefinition> entries = EnvironmentPropsBatch4Catalog.AllLootContainers;

        Assert.Equal(22, entries.Length);
        Assert.Equal(22, entries.Select(e => e.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(22, entries.Select(e => e.DataAssetPackage).Distinct(StringComparer.Ordinal).Count());

        foreach (EnvironmentPropsBatch4LootContainerDefinition entry in entries)
        {
            Assert.StartsWith("/Game/Pioneer/Environment/Props/", entry.DataAssetPackage, StringComparison.Ordinal);
            Assert.Null(entry.ContainerClasses);
            Assert.Equal(2, entry.DevelopmentAvailability);
            foreach (EnvironmentPropsBatch4MaterialOverride mat in entry.MaterialOverrideContainerClasses)
            {
                Assert.Null(mat.ContainerClasses);
            }
        }

        EnvironmentPropsBatch4LootContainerDefinition cartDrawer1 = entries.Single(e => e.Name == "DA_LootContainer_Rsr_CartShelf_M_01_Drawer_01");
        Assert.Equal("Socket.LootCOntainer.Medical.RsrCartShelf.Drawer01", cartDrawer1.LootContainerTag);
        Assert.Equal(1, cartDrawer1.MaxContainersPerGroup);
        Assert.Equal(2, cartDrawer1.MaterialOverrideContainerClasses.Length);

        EnvironmentPropsBatch4LootContainerDefinition commode = entries.Single(e => e.Name == "DA_LootContainer_Lux_Commode_Drawer_01_A");
        Assert.Equal(4, commode.ContainerClassesRefCount);
        Assert.Equal(4, commode.MaxContainersPerGroup);

        Assert.Equal(2, entries.Count(e => e.IgnoreMaterialOverrides == true));
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Rsr_Cabinet_M_01").MaterialOverrideContainerClasses.Length);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Rsr_Cabinet_S_01").MaterialOverrideContainerClasses.Length);
        Assert.Equal(4, entries.Single(e => e.Name == "DA_LootContainer_Rsr_Cabinet_S_02").MaterialOverrideContainerClasses.Length);
        Assert.Equal(5, entries.Single(e => e.Name == "DA_LootContainer_Rsr_Lockers_01").MaterialOverrideContainerClasses.Length);
    }

    [Fact]
    public void ExtractorLaserBeacon_MatchesCookedSettings()
    {
        EnvironmentPropsBatch4LaserBeaconDefinition beacon = EnvironmentPropsBatch4Catalog.ExtractorLaserBeacon;

        Assert.Equal("DA_Extractor_Laserbeacon", beacon.Name);
        Assert.True(beacon.NiagaraAttachToComponent);
        Assert.Equal(2, beacon.NiagaraAttachmentRule);
        Assert.False(beacon.NiagaraCanBePredicted);
        Assert.True(beacon.NiagaraForceDestroyOnStop);
        Assert.True(beacon.AudioAttachToComponent);
        Assert.Equal("/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/Extractor/NS_Extractor_Beam.NS_Extractor_Beam", beacon.NiagaraSystem);
        Assert.Equal("/Game/Pioneer/Audio/Interactables/Extractor/Extractor_LaserBeacon.Extractor_LaserBeacon", beacon.DefaultSound);
    }

    [Fact]
    public void ProbeRocketTakeOff_MatchesCurvesAndNullUnresolvedRefs()
    {
        EnvironmentPropsBatch4RocketTakeOffDefinition rocket = EnvironmentPropsBatch4Catalog.ProbeRocketTakeOff;

        Assert.Equal("DA_Probe_02_IndividualRocketTakeOff", rocket.Name);
        Assert.Null(rocket.TrajectoryCurve);
        Assert.Null(rocket.ThrusterEffects);
        Assert.Null(rocket.TakeOffSound);
        Assert.Null(rocket.PrepareLaunchEffect);
        Assert.Null(rocket.DownwashEffectData);
        Assert.Null(rocket.LaserBeaconEffect);
        Assert.Null(rocket.LaunchEffect);
        Assert.Equal(new EnvironmentPropsBatch4Vector3(3d, 3d, 1d), rocket.ShakeMaximumMagnitude);
        Assert.Equal(3, rocket.NormalizedShakeAmountKeys.Length);
        Assert.Equal(3, rocket.NormalizedActorScaleKeys.Length);
        Assert.Equal(0.130819d, rocket.NormalizedShakeAmountKeys[1].Time);
        Assert.Equal(0.787998d, rocket.NormalizedShakeAmountKeys[1].Value);
        Assert.Equal(0.9d, rocket.NormalizedActorScaleKeys[1].Time);
        Assert.Equal(1d, rocket.NormalizedActorScaleKeys[1].Value);
    }

    [Fact]
    public void TimedMinePreExplosion_MatchesCookedFieldsAndNullUnresolvedRefs()
    {
        EnvironmentPropsBatch4TimedMinePreExplosionDefinition mine = EnvironmentPropsBatch4Catalog.TimedMinePreExplosion;

        Assert.Equal("DA_Effect_TimedMine_NoExplosion_PreExplosion", mine.Name);
        Assert.True(mine.NiagaraAttachToComponent);
        Assert.True(mine.AudioAttachToComponent);
        Assert.Equal(30d, mine.AudioNormalOffset);
        Assert.Equal(0.1d, mine.AudioFadeOutTime);
        Assert.Equal(5000d, mine.AudioMixerMinDistance);
        Assert.Equal(15000d, mine.AudioMixerMaxDistance);
        Assert.Equal(new EnvironmentPropsBatch4Vector3(4d, 16d, 16d), mine.DecalRadius);
        Assert.Equal(2d, mine.DecalRandomScaleFactor);
        Assert.Single(mine.SurfaceTypeMappings);
        Assert.Equal("SurfaceType9", mine.SurfaceTypeMappings[0].SurfaceType);
        Assert.Null(mine.SurfaceTypeMappings[0].Settings);
        Assert.Null(mine.CameraShakeClass);
        Assert.Equal(5000d, mine.CameraShakeInnerRadius);
        Assert.Equal(20000d, mine.CameraShakeOuterRadius);
    }
}
