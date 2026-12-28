using Ares.Structs.Game.Inventory;

namespace Ares.Structs.Tests.Game;

/// <summary>Verifies all 42 cooked <c>/Game/Pioneer/Enemies/Shared/</c> assets from <c>next-batch-enemies-shared.json</c> and explicit nulls.</summary>
public sealed class EnemiesSharedCatalogTests
{
    [Fact]
    public void Catalog_contains_all_forty_two_extracted_enemies_shared_assets()
    {
        int total =
            EnemiesSharedCatalog.AimAssistParts.Length +
            EnemiesSharedCatalog.Effects.Length +
            EnemiesSharedCatalog.PersistenceEntries.Length +
            1 + // BasicBotBalancing
            1 + // SnitchPingerThrowOffUtility
            1 + // EmptyPartScavengeSetup
            EnemiesSharedCatalog.DismembermentSetups.Length +
            1 + // LeggedBossGaitSetting
            EnemiesSharedCatalog.GroundPhysicsMovements.Length +
            1 + // LeggedBossLegStyleSetup
            EnemiesSharedCatalog.HoverSettings.Length +
            EnemiesSharedCatalog.SpawnOrchestrations.Length +
            EnemiesSharedCatalog.ThrusterMotionParams.Length;

        Assert.Equal(42, total);
        Assert.Equal(6, EnemiesSharedCatalog.AimAssistParts.Length);
        Assert.Equal(16, EnemiesSharedCatalog.Effects.Length);
        Assert.Equal(3, EnemiesSharedCatalog.PersistenceEntries.Length);
        Assert.Equal(2, EnemiesSharedCatalog.DismembermentSetups.Length);
        Assert.Equal(2, EnemiesSharedCatalog.GroundPhysicsMovements.Length);
        Assert.Equal(3, EnemiesSharedCatalog.HoverSettings.Length);
        Assert.Equal(2, EnemiesSharedCatalog.SpawnOrchestrations.Length);
        Assert.Equal(3, EnemiesSharedCatalog.ThrusterMotionParams.Length);
    }

    [Fact]
    public void Aim_assist_persistence_and_balancing_match_extracted_values()
    {
        Assert.Equal(1.25, EnemiesSharedCatalog.AimAssistParts[0].AcquisitionLostCapsuleRadiusMultiplier);
        Assert.Equal(1.25, EnemiesSharedCatalog.AimAssistParts[0].AcquisitionLostCapsuleHalfHeightMultiplier);
        Assert.All(EnemiesSharedCatalog.AimAssistParts.Skip(1), part =>
        {
            Assert.Null(part.AcquisitionCapsuleRadiusMultiplier);
            Assert.Null(part.AcquisitionCapsuleHalfHeightMultiplier);
            Assert.Equal(1.5, part.AcquisitionLostCapsuleRadiusMultiplier);
            Assert.Null(part.AcquisitionLostCapsuleHalfHeightMultiplier);
        });

        Assert.Equal(1304063152, EnemiesSharedCatalog.PersistenceEntries[0].AssetId);
        Assert.Equal(900527783, EnemiesSharedCatalog.PersistenceEntries[1].AssetId);
        Assert.Equal(1180461632, EnemiesSharedCatalog.PersistenceEntries[2].AssetId);

        Assert.Equal("C_BasicBot", EnemiesSharedCatalog.BasicBotBalancing.EntryName);
        Assert.Equal(100.0, EnemiesSharedCatalog.BasicBotBalancing.AttributeData[0].Health);
        Assert.Equal(50.0, EnemiesSharedCatalog.BasicBotBalancing.AttributeData[1].Health);
        Assert.Equal(6.0, EnemiesSharedCatalog.BasicBotBalancing.ForceDataGrabs[1].VeryHeavy);
    }

    [Fact]
    public void Undecoded_behavior_export_and_unresolved_paths_remain_explicitly_null()
    {
        Assert.Equal(6, EnemiesSharedCatalog.SnitchPingerThrowOffUtility.SpecificSense);
        Assert.Equal(2, EnemiesSharedCatalog.SnitchPingerThrowOffUtility.TimeSinceSensedKeyCount);
        Assert.Null(EnemiesSharedCatalog.SnitchPingerThrowOffUtility.UndecodedUtilityCalculationData);

        Assert.Equal(0, EnemiesSharedCatalog.EmptyPartScavengeSetup.DecodedPropertyCount);
        Assert.Null(EnemiesSharedCatalog.LeggedBossGaitSetting.BodyMotionPath);
        Assert.Null(EnemiesSharedCatalog.LeggedBossGaitSetting.BodyMotionVelocityAdjustmentPath);

        Assert.All(EnemiesSharedCatalog.SpawnOrchestrations, entry =>
            Assert.Null(entry.OrchestratorClassPath));
        Assert.All(EnemiesSharedCatalog.ThrusterMotionParams, entry =>
            Assert.Null(entry.BaseAlertnessThrusterOffsetPath));
        Assert.Null(EnemiesSharedCatalog.ThrusterMotionParams[2].ForceInterpolationAlpha);
    }

    [Fact]
    public void Effects_dismemberment_gait_and_movement_definitions_match_source_json()
    {
        SharedEnemyEffectDefinition missileDetonation = EnemiesSharedCatalog.Effects.Single(e => e.Name == "DA_FX_Shared_MissileDetonation");
        Assert.Equal(100, missileDetonation.AudioNormalOffset);
        Assert.Equal(-2, missileDetonation.CameraShakeClassImport);
        Assert.Null(missileDetonation.CameraShakeClassPath);
        Assert.Equal(-4, missileDetonation.HapticEffectImport);
        Assert.Null(missileDetonation.HapticEffectPath);

        SharedEnemyEffectDefinition stunEffect = EnemiesSharedCatalog.Effects.Single(e => e.Name == "DA_StunEffectDataAsset");
        Assert.Equal(36, stunEffect.AudioSurfaceTypeMappingCount);

        Assert.Equal(4, EnemiesSharedCatalog.DismembermentSetups[0].Definitions.Length);
        Assert.Null(EnemiesSharedCatalog.DismembermentSetups[0].DefaultTimeRangeUpperBound);
        Assert.Equal(5, EnemiesSharedCatalog.DismembermentSetups[1].Definitions.Length);
        Assert.Equal(3.0, EnemiesSharedCatalog.DismembermentSetups[1].DefaultTimeRangeUpperBound);

        Assert.Equal(1.6, EnemiesSharedCatalog.LeggedBossGaitSetting.StandardGaitPhaseTime);
        Assert.Equal(900.0, EnemiesSharedCatalog.LeggedBossGaitSetting.MaxSpeedDefinition);
        Assert.Equal(800.0, EnemiesSharedCatalog.LeggedBossLegStyleSetup.BodyPlatformStandardLegRestHeightCalculationBasis);
        Assert.Equal(3, EnemiesSharedCatalog.LeggedBossLegStyleSetup.IgnoreSubstrings.Length);
        Assert.Equal("GameplayCue.Explosion.Stomp.Heavy", EnemiesSharedCatalog.LeggedBossLegStyleSetup.SpecialFootplantEffectCueTag);

        Assert.Equal(1460.0, EnemiesSharedCatalog.GroundPhysicsMovements[0].MaxReachableHeight);
        Assert.Equal(120.0, EnemiesSharedCatalog.GroundPhysicsMovements[1].StabilityDistance);
        Assert.True(EnemiesSharedCatalog.GroundPhysicsMovements[1].AlwaysBalanceRoll);
        Assert.Equal(200.0, EnemiesSharedCatalog.SpawnOrchestrations[0].SpawnHeightAboveGround);
        Assert.Equal(110.0, EnemiesSharedCatalog.SpawnOrchestrations[1].SpawnHeightAboveGround);
    }
}
