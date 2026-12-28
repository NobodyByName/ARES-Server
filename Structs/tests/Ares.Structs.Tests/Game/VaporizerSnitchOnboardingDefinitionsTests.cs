using Ares.Structs.Game.Enemies;

namespace Ares.Structs.Tests.Game;

/// <summary>Focused tests verifying Vaporizer (<c>HeavyDrone_Laser</c>) and Snitch Onboarding (<c>SnitchBot_Onboarding</c>) extracted values.</summary>
public sealed class VaporizerSnitchOnboardingDefinitionsTests
{
    [Fact]
    public void Extraction_counts_match_vaporizer_snitch_v2()
    {
        Assert.Equal(92, VaporizerSnitchOnboardingCatalog.TotalExports);
        Assert.Equal(79, VaporizerSnitchOnboardingCatalog.DecodedExports);
    }

    [Fact]
    public void Vaporizer_matches_verified_identity_balancing_scorch_and_group_table()
    {
        Assert.Equal("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneLaser/C_HeavyDrone_Laser.C_HeavyDrone_Laser_C", VaporizerSnitchOnboardingCatalog.Vaporizer.EnemyTypeClass);
        Assert.Equal(1639912088, VaporizerSnitchOnboardingCatalog.Vaporizer.EnemyTypeId);
        Assert.Equal("Enemy.HeavyDrone.Missile", VaporizerSnitchOnboardingCatalog.Vaporizer.EnemyTag);
        Assert.Equal("UserFacing", VaporizerSnitchOnboardingCatalog.Vaporizer.DevelopmentAvailability);
        Assert.Equal(["Online.Release.1.22"], VaporizerSnitchOnboardingCatalog.Vaporizer.Tags);
        Assert.Equal("Online.Enemy.HeavyDrone_Laser", VaporizerSnitchOnboardingCatalog.Vaporizer.PersistenceIdentifier);
        Assert.Equal(1639912088, VaporizerSnitchOnboardingCatalog.Vaporizer.PersistenceAssetId);
        Assert.Equal("ID_ENEMY_LASERROCKETEER_NAME", VaporizerSnitchOnboardingCatalog.Vaporizer.EnemyNameKey);
        Assert.Equal("C_HeavyDrone_Laser", VaporizerSnitchOnboardingCatalog.Vaporizer.BalancingEntryName);
        Assert.Equal("TargetAnchored", VaporizerSnitchOnboardingCatalog.Vaporizer.PullResistance);
        Assert.True(VaporizerSnitchOnboardingCatalog.Vaporizer.MultiplyForceOnDestroyed);

        Assert.Equal(11, VaporizerSnitchOnboardingCatalog.Vaporizer.AttributeData.Length);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Frame", 1500), VaporizerSnitchOnboardingCatalog.Vaporizer.AttributeData[0]);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.Group.Critical", 1340), VaporizerSnitchOnboardingCatalog.Vaporizer.AttributeData[10]);

        EnemyDamageEntry laserDamage = Assert.Single(VaporizerSnitchOnboardingCatalog.Vaporizer.DamageData);
        Assert.Equal("Part.Decorator.ID.Weapon.Laser", laserDamage.QueryName);
        Assert.Equal("Thermal", laserDamage.DamageType);
        Assert.Equal(2, laserDamage.Damage);

        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.Vaporizer.ForceData.Length);
        Assert.Equal(new EnemyForceRow("ForceCollector.BaseMultiplier", 18, 13, 9.5, 7, 5), VaporizerSnitchOnboardingCatalog.Vaporizer.ForceData[0]);
        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.Vaporizer.ForceDataConstants.Length);
        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.Vaporizer.ForceDataGrabs.Length);
        EnemyForceRow destroyedForce = Assert.Single(VaporizerSnitchOnboardingCatalog.Vaporizer.ForceDataDestroyed);
        Assert.Equal("ForceCollector.DestroyedBaseMultiplier", destroyedForce.QueryName);
        Assert.Equal(28, destroyedForce.VerySmall);

        ScorchDamageEffectSpec scorch = VaporizerSnitchOnboardingCatalog.Vaporizer.ScorchDamageEffect;
        Assert.Equal("HasDuration", scorch.DurationPolicy);
        Assert.Equal(1.5, scorch.DurationSeconds);
        Assert.Equal(0.1, scorch.PeriodSeconds);
        Assert.False(scorch.ExecutePeriodicEffectOnApplication);
        Assert.Equal(0.75, scorch.FireDamageOverride);
        Assert.Equal("AggregateByTarget", scorch.StackingType);
        Assert.Equal(1, scorch.StackLimitCount);
        Assert.Equal("NeverReset", scorch.StackPeriodResetPolicy);
        Assert.Equal(["Status.Burning"], scorch.GrantedTags);
        Assert.Equal(["GameplayCue.StatusEffect.Burning"], scorch.GameplayCueTags);

        Assert.Equal(["Ability.Laser.Cooldown"], VaporizerSnitchOnboardingCatalog.Vaporizer.AttackCooldownGrantedTags);
        Assert.Equal("EnemyTable.StaticWorld.MissileHeavyGroup", VaporizerSnitchOnboardingCatalog.Vaporizer.WorldEncounterGroupTable.IdentifierTag);
        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.Vaporizer.WorldEncounterGroupTable.Groups.Length);
        Assert.Equal(3, VaporizerSnitchOnboardingCatalog.Vaporizer.WorldEncounterGroupTable.Groups[0].Kinds.Length);
        Assert.Equal(1, VaporizerSnitchOnboardingCatalog.Vaporizer.WorldEncounterGroupTable.Groups[0].Weight);
    }

    [Fact]
    public void Vaporizer_undecoded_exports_remain_null()
    {
        VaporizerEnemyDefinition vaporizer = VaporizerSnitchOnboardingCatalog.Vaporizer;
        Assert.Null(vaporizer.AiTemplate);
        Assert.Null(vaporizer.MeshStyleConfig);
        Assert.Null(vaporizer.FocusedBeamAbility);
        Assert.Null(vaporizer.TrackingAbility);
        Assert.Null(vaporizer.DeadEyeAbility);
        Assert.Null(vaporizer.AttackCooldownEffect);
        Assert.Null(vaporizer.LaserDamageEffect);
        Assert.Null(vaporizer.DeadEyeDamageEffect);
        Assert.Null(vaporizer.FocusBeamDamageEffect);
        Assert.Null(vaporizer.SalvagePartItem);
    }

    [Fact]
    public void Snitch_onboarding_matches_verified_identity_balancing_perception_and_group_tables()
    {
        Assert.Equal("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/Onboarding_Variants/SnitchBot_Onboarding/C_SnitchBot_Onboarding.C_SnitchBot_Onboarding_C", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.EnemyTypeClass);
        Assert.Equal(-688136541, VaporizerSnitchOnboardingCatalog.SnitchOnboarding.EnemyTypeId);
        Assert.Equal("Enemy.ScoutDrone.SnitchOnboarding", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.EnemyTag);
        Assert.Equal("UserFacing", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.DevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], VaporizerSnitchOnboardingCatalog.SnitchOnboarding.Tags);
        Assert.Equal("Online.Enemy.ScoutDroneOnboarding", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.PersistenceIdentifier);
        Assert.Equal(-688136541, VaporizerSnitchOnboardingCatalog.SnitchOnboarding.PersistenceAssetId);
        Assert.Equal("ID_ENEMY_SNITCHBOT_NAME", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.EnemyNameKey);
        Assert.False(VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ShowInPlayerStats);
        Assert.Equal("C_SnitchBot_Onboarding", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.BalancingEntryName);
        Assert.Equal("Yeeted", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.PullResistance);

        Assert.Equal(5, VaporizerSnitchOnboardingCatalog.SnitchOnboarding.AttributeData.Length);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Frame", 144), VaporizerSnitchOnboardingCatalog.SnitchOnboarding.AttributeData[0]);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Head", 100), VaporizerSnitchOnboardingCatalog.SnitchOnboarding.AttributeData[2]);

        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ForceData.Length);
        Assert.Equal(2, VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ForceDataConstants.Length);
        Assert.Equal(new EnemyForceRow("ForceCollector.BaseMultiplier", 60, 30, 25, 10, 5), Assert.Single(VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ForceDataGrabs));

        SnitchPerceptionSpec perception = VaporizerSnitchOnboardingCatalog.SnitchOnboarding.Perception;
        Assert.Equal(10000, perception.SightRadius);
        Assert.Equal(10500, perception.LoseSightRadius);
        Assert.Equal(28, perception.PeripheralVisionAngleDegrees);
        Assert.Equal(8, perception.MacularVisionAngleDegrees);
        Assert.Equal(0.3, perception.StrengthScalar);
        Assert.Equal(1, perception.VerticalPeripheralFactor);
        Assert.Equal(0.55, perception.VisionFalloff);
        Assert.Equal(3000, perception.AutoSuccessRangeFromLastSeenLocation);
        Assert.Equal(15, perception.SightMaxAgeSeconds);
        Assert.True(perception.DetectNeutrals);
        Assert.Equal(10, perception.DamageMaxAgeSeconds);
        Assert.Equal("Long", perception.HearingInterestRange);
        Assert.Equal(20, perception.HearingMaxAgeSeconds);
        Assert.Equal(15, perception.NetworkMaxAgeSeconds);
        Assert.Equal(10, perception.TouchMaxAgeSeconds);

        Assert.Equal("EnemyTable.StaticWorld.SnitchGroup", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.WorldEncounterGroupTable.IdentifierTag);
        Assert.Equal("EnemyTable.StaticWorld.SnitchReinforcement", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ReinforcementGroupTable.IdentifierTag);
        Assert.Equal("Hunt", VaporizerSnitchOnboardingCatalog.SnitchOnboarding.ReinforcementGroupTable.Groups[0].Kinds[0].Role);
    }

    [Fact]
    public void Snitch_undecoded_exports_remain_null()
    {
        SnitchOnboardingEnemyDefinition snitch = VaporizerSnitchOnboardingCatalog.SnitchOnboarding;
        Assert.Null(snitch.SpawnWaveOnboardingAbility);
        Assert.Null(snitch.SpawnWaveAbility);
        Assert.Null(snitch.AiTemplate);
    }
}
