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
        VaporizerEnemyDefinition vaporizer = VaporizerSnitchOnboardingCatalog.Vaporizer;
        Assert.Equal("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneLaser/C_HeavyDrone_Laser.C_HeavyDrone_Laser_C", vaporizer.EnemyTypeClass);
        Assert.Equal(1639912088, vaporizer.EnemyTypeId);
        Assert.Equal("Enemy.HeavyDrone.Missile", vaporizer.EnemyTag);
        Assert.Equal("UserFacing", vaporizer.DevelopmentAvailability);
        Assert.Equal(["Online.Release.1.22"], vaporizer.Tags);
        Assert.Equal("Online.Enemy.HeavyDrone_Laser", vaporizer.PersistenceIdentifier);
        Assert.Equal(1639912088, vaporizer.PersistenceAssetId);
        Assert.Equal("ID_ENEMY_LASERROCKETEER_NAME", vaporizer.EnemyNameKey);
        Assert.Equal("C_HeavyDrone_Laser", vaporizer.BalancingEntryName);
        Assert.Equal("TargetAnchored", vaporizer.PullResistance);
        Assert.True(vaporizer.MultiplyForceOnDestroyed);

        Assert.Equal(11, vaporizer.AttributeData.Length);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Frame", 1500), vaporizer.AttributeData[0]);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.Group.Critical", 1340), vaporizer.AttributeData[10]);

        EnemyDamageEntry laserDamage = Assert.Single(vaporizer.DamageData);
        Assert.Equal("Part.Decorator.ID.Weapon.Laser", laserDamage.QueryName);
        Assert.Equal("Thermal", laserDamage.DamageType);
        Assert.Equal(2, laserDamage.Damage);

        Assert.Equal(2, vaporizer.ForceData.Length);
        Assert.Equal(new EnemyForceRow("ForceCollector.BaseMultiplier", 18, 13, 9.5, 7, 5), vaporizer.ForceData[0]);
        Assert.Equal(2, vaporizer.ForceDataConstants.Length);
        Assert.Equal(2, vaporizer.ForceDataGrabs.Length);
        EnemyForceRow destroyedForce = Assert.Single(vaporizer.ForceDataDestroyed);
        Assert.Equal("ForceCollector.DestroyedBaseMultiplier", destroyedForce.QueryName);
        Assert.Equal(28, destroyedForce.VerySmall);

        ScorchDamageEffectSpec scorch = vaporizer.ScorchDamageEffect;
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

        Assert.Equal(["Ability.Laser.Cooldown"], vaporizer.AttackCooldownGrantedTags);
        Assert.Equal("EnemyTable.StaticWorld.MissileHeavyGroup", vaporizer.WorldEncounterGroupTable.IdentifierTag);
        Assert.Equal(2, vaporizer.WorldEncounterGroupTable.Groups.Length);
        Assert.Equal(3, vaporizer.WorldEncounterGroupTable.Groups[0].Kinds.Length);
        Assert.Equal(1, vaporizer.WorldEncounterGroupTable.Groups[0].Weight);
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
        SnitchOnboardingEnemyDefinition snitch = VaporizerSnitchOnboardingCatalog.SnitchOnboarding;
        Assert.Equal("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/Onboarding_Variants/SnitchBot_Onboarding/C_SnitchBot_Onboarding.C_SnitchBot_Onboarding_C", snitch.EnemyTypeClass);
        Assert.Equal(-688136541, snitch.EnemyTypeId);
        Assert.Equal("Enemy.ScoutDrone.SnitchOnboarding", snitch.EnemyTag);
        Assert.Equal("UserFacing", snitch.DevelopmentAvailability);
        Assert.Equal(["Online.Release.Base"], snitch.Tags);
        Assert.Equal("Online.Enemy.ScoutDroneOnboarding", snitch.PersistenceIdentifier);
        Assert.Equal(-688136541, snitch.PersistenceAssetId);
        Assert.Equal("ID_ENEMY_SNITCHBOT_NAME", snitch.EnemyNameKey);
        Assert.False(snitch.ShowInPlayerStats);
        Assert.Equal("C_SnitchBot_Onboarding", snitch.BalancingEntryName);
        Assert.Equal("Yeeted", snitch.PullResistance);

        Assert.Equal(5, snitch.AttributeData.Length);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Frame", 144), snitch.AttributeData[0]);
        Assert.Equal(new EnemyPartHealthEntry("Part.Decorator.ID.Head", 100), snitch.AttributeData[2]);

        Assert.Equal(2, snitch.ForceData.Length);
        Assert.Equal(2, snitch.ForceDataConstants.Length);
        Assert.Equal(new EnemyForceRow("ForceCollector.BaseMultiplier", 60, 30, 25, 10, 5), Assert.Single(snitch.ForceDataGrabs));

        SnitchPerceptionSpec perception = snitch.Perception;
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

        Assert.Equal("EnemyTable.StaticWorld.SnitchGroup", snitch.WorldEncounterGroupTable.IdentifierTag);
        Assert.Equal("EnemyTable.StaticWorld.SnitchReinforcement", snitch.ReinforcementGroupTable.IdentifierTag);
        Assert.Equal("Hunt", snitch.ReinforcementGroupTable.Groups[0].Kinds[0].Role);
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
