using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted Courier, Monolith, and Turret/Rose enemy definitions.</summary>
public sealed class CourierMonolithRoseTests
{
    [Fact]
    public void Catalog_contains_only_courier_monolith_and_rose()
    {
        Assert.Equal(3, CourierMonolithRoseCatalog.All.Count);
        Assert.True(CourierMonolithRoseCatalog.TryGet("C_Courier", out ExtractedEnemyDefinition? courier));
        Assert.True(CourierMonolithRoseCatalog.TryGet("C_Monolith", out ExtractedEnemyDefinition? monolith));
        Assert.True(CourierMonolithRoseCatalog.TryGet("C_Rose", out ExtractedEnemyDefinition? rose));
        Assert.False(CourierMonolithRoseCatalog.TryGet("C_Unknown", out _));

        Assert.NotNull(courier);
        Assert.NotNull(monolith);
        Assert.NotNull(rose);
    }

    [Fact]
    public void Courier_matches_extracted_properties_and_leaves_undecoded_fields_null()
    {
        ExtractedEnemyDefinition def = CourierMonolithRoseCatalog.Courier;
        Assert.Equal("C_Courier", def.EntryName);
        Assert.Equal("/Game/Pioneer/Enemies/Courier/C_Courier.C_Courier_C", def.EnemyTypeClass);
        Assert.Equal(-1056665933, def.EnemyTypeId);
        Assert.Equal("Enemy.Courier.Taxi", def.EnemyTag);
        Assert.Equal("Online.Release.2.0", def.ReleaseTag);
        Assert.Equal(2, def.DevelopmentAvailability);
        Assert.Equal(3, def.ExcludeActorSpawnFlags);
        Assert.Equal(10, def.SpawnBudgetCost);
        Assert.Equal(1, def.ThreatLevel);
        Assert.Null(def.CanFly);
        Assert.Equal(300, def.NavAgentRadius);
        Assert.Equal("Loot.Enemy.Courier", def.LootType);
        Assert.Equal(3, def.PullResistance);
        Assert.Null(def.PerceptionRange);
        Assert.Null(def.BarrageCount);
        Assert.Null(def.CooldownSeconds);

        Assert.Equal(3, def.PartHealth.Count);
        Assert.Equal("Part.Decorator.ID.Frame", def.PartHealth[0].Identifier);
        Assert.Equal(830, def.PartHealth[0].Health);
        Assert.Equal(350, def.PartHealth[1].Health);
        Assert.Equal(10000, def.PartHealth[2].Health);
        Assert.Empty(def.DamageData);

        Assert.NotNull(def.FloatingMovement);
        Assert.Equal(1000, def.FloatingMovement.HorizontalSpeed);
        Assert.Equal(2500, def.FloatingMovement.VerticalSpeed);
        Assert.Equal(400, def.FloatingMovement.OvershootRadius);
        Assert.Equal(2, def.FloatingMovement.VelocityInterpSpeed);
        Assert.Equal(2000, def.FloatingMovement.MaxAcceleration);
        Assert.Equal(300, def.FloatingMovement.AgentRadius);
        Assert.True(def.FloatingMovement.IsAvoidanceEnabled);
        Assert.Equal(1000, def.FloatingMovement.MaxObstacleAvoidanceRadius);
        Assert.Equal(500, def.FloatingMovement.LandingDescentSpeed);
        Assert.Equal(100, def.FloatingMovement.LandingGroundOffset);

        Assert.NotNull(def.CourierDocking);
        Assert.Equal(1.5, def.CourierDocking.DockApproachTime);
        Assert.Equal(800, def.CourierDocking.DockApproachMaxSpeed);

        Assert.NotNull(def.CourierScanner);
        Assert.Equal(3500, def.CourierScanner.ScanDistance);
        Assert.Equal(30, def.CourierScanner.ScanAngle);
        Assert.Equal(10, def.CourierScanner.TargetAngle);
        Assert.Equal(1500, def.CourierScanner.LengthChangeSpeed);
        Assert.Equal(1200, def.CourierScanner.OverrideTargetDistance);

        Assert.NotNull(def.CourierAlert);
        Assert.Equal(10000, def.CourierAlert.NetworkAlertRange);
        Assert.Equal(1, def.CourierAlert.AlliesRequiredForFullUtility);
        Assert.True(def.CourierAlert.OnlySendNetworkForMostRelevantTarget);

        Assert.NotNull(def.CourierBreachedEffect);
        Assert.Equal("HasDuration", def.CourierBreachedEffect.DurationPolicy);
        Assert.Equal(20, def.CourierBreachedEffect.DurationSeconds);
        Assert.Equal(["Ability.TakeOff.Emergency"], def.CourierBreachedEffect.GrantedTags);
        Assert.False(def.CourierBreachedEffect.IsPeriodic);

        Assert.Null(def.MonolithSpiralMine);
        Assert.Null(def.MonolithScatterAttack);
    }

    [Fact]
    public void Monolith_matches_extracted_properties_and_leaves_undecoded_fields_null()
    {
        ExtractedEnemyDefinition def = CourierMonolithRoseCatalog.Monolith;
        Assert.Equal("C_Monolith", def.EntryName);
        Assert.Equal("/Game/Pioneer/Enemies/Monolith/Monolith/C_Monolith.C_Monolith_C", def.EnemyTypeClass);
        Assert.Equal(-400146311, def.EnemyTypeId);
        Assert.Equal("Enemy.Monolith.Monolith", def.EnemyTag);
        Assert.Equal("Online.Release.1.26", def.ReleaseTag);
        Assert.Equal(2, def.DevelopmentAvailability);
        Assert.Equal(3, def.ExcludeActorSpawnFlags);
        Assert.Equal(25, def.SpawnBudgetCost);
        Assert.Equal(30, def.ThreatLevel);
        Assert.False(def.CanFly);
        Assert.Equal(400, def.NavAgentRadius);
        Assert.Equal("Loot.Enemy.Monolith", def.LootType);
        Assert.Null(def.PullResistance);
        Assert.Equal(15000, def.PerceptionRange);
        Assert.Null(def.BarrageCount);
        Assert.Equal(30, def.CooldownSeconds);

        Assert.Equal(14, def.PartHealth.Count);
        Assert.Equal(4000, def.PartHealth[0].Health);
        Assert.Equal(600, def.PartHealth[4].Health);
        Assert.Equal(1200, def.PartHealth[13].Health);

        EnemyDamageSpec missile = Assert.Single(def.DamageData);
        Assert.Equal("Part.Decorator.ID.Weapon.Missile", missile.Identifier);
        Assert.Equal(1, missile.DamageType);
        Assert.Equal(30, missile.Damage);

        Assert.NotNull(def.FloatingMovement);
        Assert.Equal(250, def.FloatingMovement.HorizontalSpeed);
        Assert.Null(def.FloatingMovement.VerticalSpeed);

        Assert.NotNull(def.MonolithSpiralMine);
        Assert.Equal(1080, def.MonolithSpiralMine.TotalAngleDegrees);
        Assert.Equal(-60, def.MonolithSpiralMine.MinFirePitch);
        Assert.Equal(2.5, def.MonolithSpiralMine.ScatterVarianceDegrees);
        Assert.Equal(0.5, def.MonolithSpiralMine.ActivationDelay);
        Assert.Equal(30, def.MonolithSpiralMine.NumProjectilesTotal);
        Assert.Equal(20, def.MonolithSpiralMine.BulletRangeMultiplier);
        Assert.Equal(-50, def.MonolithSpiralMine.SpawnLocationOutOffset);
        Assert.True(def.MonolithSpiralMine.RandomizeMuzzleSpeed);
        Assert.Equal(70000, def.MonolithSpiralMine.MuzzleSpeed);
        Assert.Equal(2000, def.MonolithSpiralMine.MinMuzzleSpeed);
        Assert.Equal(2500, def.MonolithSpiralMine.MaxMuzzleSpeed);
        Assert.Equal(1, def.MonolithSpiralMine.MaxMuzzleDeviationAngleDeg);

        Assert.NotNull(def.MonolithScatterAttack);
        Assert.Equal(10, def.MonolithScatterAttack.AngularTiltTowardsTarget);
        Assert.Equal(20, def.MonolithScatterAttack.SpawnLocationOutOffset);
        Assert.Equal(2500, def.MonolithScatterAttack.MuzzleSpeed);
        Assert.Equal(
            ["StrikeWeaponSocket_1", "StrikeWeaponSocket_2", "StrikeWeaponSocket_3", "StrikeWeaponSocket_4"],
            def.MonolithScatterAttack.MuzzleSocketOverrides);
    }

    [Fact]
    public void Rose_matches_extracted_properties_and_leaves_undecoded_fields_null()
    {
        ExtractedEnemyDefinition def = CourierMonolithRoseCatalog.Rose;
        Assert.Equal("C_Rose", def.EntryName);
        Assert.Equal("/Game/Pioneer/Enemies/Turret/Rose/C_Rose.C_Rose_C", def.EnemyTypeClass);
        Assert.Equal(-1690775559, def.EnemyTypeId);
        Assert.Equal("Enemy.Turret.Rose", def.EnemyTag);
        Assert.Equal("Online.Release.2.0", def.ReleaseTag);
        Assert.Equal(2, def.DevelopmentAvailability);
        Assert.Equal(3, def.ExcludeActorSpawnFlags);
        Assert.Equal(10, def.SpawnBudgetCost);
        Assert.Equal(25, def.ThreatLevel);
        Assert.False(def.CanFly);
        Assert.Null(def.NavAgentRadius);
        Assert.Null(def.LootType);
        Assert.Equal(3, def.PullResistance);
        Assert.Null(def.PerceptionRange);
        Assert.Equal(16, def.BarrageCount);
        Assert.Null(def.CooldownSeconds);
        Assert.Null(def.FloatingMovement);

        Assert.Equal(5, def.PartHealth.Count);
        Assert.All(def.PartHealth, part => Assert.Equal(999999, part.Health));

        EnemyDamageSpec eye = Assert.Single(def.DamageData);
        Assert.Equal("Part.Decorator.ID.Eye", eye.Identifier);
        Assert.Equal(1, eye.DamageType);
        Assert.Equal(75, eye.Damage);
    }
}
