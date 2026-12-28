namespace Ares.Raid.World.Actors;

/// <summary>Verified part-health entry extracted from an enemy balancing data asset.</summary>
/// <param name="Identifier">Part decorator query identifier (<c>IdentifierQueryName</c>).</param>
/// <param name="Health">Extracted part health (<c>Health</c>).</param>
public sealed record EnemyPartHealthSpec(
    string Identifier,
    double Health);

/// <summary>Verified weapon damage entry extracted from an enemy balancing data asset.</summary>
/// <param name="Identifier">Weapon decorator query identifier (<c>IdentifierQueryName</c>).</param>
/// <param name="DamageType">Extracted raw damage type (<c>DamageType</c>).</param>
/// <param name="Damage">Extracted base damage (<c>Damage</c>).</param>
public sealed record EnemyDamageSpec(
    string Identifier,
    int DamageType,
    double Damage);

/// <summary>Verified <c>FloatingMovementComponent</c> properties extracted from an enemy blueprint.</summary>
/// <param name="HorizontalSpeed">Horizontal movement speed (<c>HorizontalSpeed</c>).</param>
/// <param name="VerticalSpeed">Vertical movement speed (<c>VerticalSpeed</c>), or null when absent.</param>
/// <param name="OvershootRadius">Overshoot radius (<c>OvershootRadius</c>), or null when absent.</param>
/// <param name="VelocityInterpSpeed">Velocity interpolation speed (<c>VelocityInterpSpeed</c>), or null when absent.</param>
/// <param name="MaxAcceleration">Maximum acceleration (<c>MaxAcceleration</c>), or null when absent.</param>
/// <param name="AgentRadius">Movement agent radius (<c>AgentRadius</c>), or null when absent.</param>
/// <param name="IsAvoidanceEnabled">Whether avoidance is enabled (<c>bIsAvoidanceEnabled</c>), or null when absent.</param>
/// <param name="MaxObstacleAvoidanceRadius">Maximum obstacle avoidance radius (<c>MaxObstacleAvoidanceRadius</c>), or null when absent.</param>
/// <param name="LandingDescentSpeed">Landing descent speed (<c>LandingDescentSpeed</c>), or null when absent.</param>
/// <param name="LandingGroundOffset">Landing ground offset (<c>LandingGroundOffset</c>), or null when absent.</param>
public sealed record EnemyFloatingMovementSpec(
    double HorizontalSpeed,
    double? VerticalSpeed = null,
    double? OvershootRadius = null,
    double? VelocityInterpSpeed = null,
    double? MaxAcceleration = null,
    double? AgentRadius = null,
    bool? IsAvoidanceEnabled = null,
    double? MaxObstacleAvoidanceRadius = null,
    double? LandingDescentSpeed = null,
    double? LandingGroundOffset = null);

/// <summary>Verified <c>CourierDockingStateService</c> properties extracted from <c>C_Courier</c>.</summary>
/// <param name="DockApproachTime">Dock approach time in seconds (<c>DockApproachTime</c>).</param>
/// <param name="DockApproachMaxSpeed">Dock approach maximum speed (<c>DockApproachMaxSpeed</c>).</param>
public sealed record CourierDockingSpec(
    double DockApproachTime,
    double DockApproachMaxSpeed);

/// <summary>Verified <c>AIScannerStyleDriver</c> properties extracted from <c>CS_Courier</c>.</summary>
/// <param name="ScanDistance">Scanner distance (<c>ScanDistance</c>).</param>
/// <param name="ScanAngle">Scanner angle in degrees (<c>ScanAngle</c>).</param>
/// <param name="TargetAngle">Target lock angle in degrees (<c>TargetAngle</c>).</param>
/// <param name="LengthChangeSpeed">Scanner length change speed (<c>LengthChangeSpeed</c>).</param>
/// <param name="OverrideTargetDistance">Override target distance (<c>OverrideTargetDistance</c>).</param>
public sealed record CourierScannerSpec(
    double ScanDistance,
    double ScanAngle,
    double TargetAngle,
    double LengthChangeSpeed,
    double OverrideTargetDistance);

/// <summary>Verified <c>GA_Courier_AlertNearby</c> properties extracted from Courier capabilities.</summary>
/// <param name="NetworkAlertRange">Alert broadcast range (<c>NetworkAlertRange</c>).</param>
/// <param name="AlliesRequiredForFullUtility">Allies required for full utility (<c>AlliesRequiredForFullUtility</c>).</param>
/// <param name="OnlySendNetworkForMostRelevantTarget">Whether alerts fire only for the most relevant target (<c>bOnlySendNetworkForMostRelevantTarget</c>).</param>
public sealed record CourierAlertSpec(
    double NetworkAlertRange,
    int AlliesRequiredForFullUtility,
    bool OnlySendNetworkForMostRelevantTarget);

/// <summary>Verified <c>GE_CourierBreached</c> gameplay effect specification.</summary>
/// <param name="DurationPolicy">Duration policy string (<c>DurationPolicy</c>).</param>
/// <param name="DurationSeconds">Duration in seconds (<c>Duration</c>).</param>
/// <param name="GrantedTags">Tags granted while active (<c>GrantedTags</c>).</param>
/// <param name="IsPeriodic">Whether the effect ticks periodically (<c>IsPeriodic</c>).</param>
public sealed record CourierBreachedEffectSpec(
    string DurationPolicy,
    double DurationSeconds,
    IReadOnlyList<string> GrantedTags,
    bool IsPeriodic);

/// <summary>Verified <c>GA_Monolith_SpiralMineLayer</c> properties extracted from Monolith capabilities.</summary>
/// <param name="TotalAngleDegrees">Total sweep angle in degrees (<c>TotalAngleDegrees</c>).</param>
/// <param name="MinFirePitch">Minimum fire pitch (<c>MinFirePitch</c>).</param>
/// <param name="ScatterVarianceDegrees">Scatter variance in degrees (<c>ScatterVarianceDegrees</c>).</param>
/// <param name="ActivationDelay">Activation delay in seconds (<c>ActivationDelay</c>).</param>
/// <param name="NumProjectilesTotal">Total projectiles fired (<c>NumProjectilesTotal</c>).</param>
/// <param name="BulletRangeMultiplier">Bullet range multiplier (<c>BulletRangeMultiplier</c>).</param>
/// <param name="SpawnLocationOutOffset">Outward spawn offset (<c>SpawnLocationOutOffset</c>).</param>
/// <param name="RandomizeMuzzleSpeed">Whether muzzle speed is randomized (<c>bRandomizeMuzzleSpeed</c>).</param>
/// <param name="MuzzleSpeed">Nominal muzzle speed (<c>MuzzleSpeed</c>).</param>
/// <param name="MinMuzzleSpeed">Minimum randomized muzzle speed (<c>MinMuzzleSpeed</c>).</param>
/// <param name="MaxMuzzleSpeed">Maximum randomized muzzle speed (<c>MaxMuzzleSpeed</c>).</param>
/// <param name="MaxMuzzleDeviationAngleDeg">Maximum muzzle deviation angle in degrees (<c>MaxMuzzleDeviationAngleDeg</c>).</param>
public sealed record MonolithSpiralMineSpec(
    double TotalAngleDegrees,
    double MinFirePitch,
    double ScatterVarianceDegrees,
    double ActivationDelay,
    int NumProjectilesTotal,
    double BulletRangeMultiplier,
    double SpawnLocationOutOffset,
    bool RandomizeMuzzleSpeed,
    double MuzzleSpeed,
    double MinMuzzleSpeed,
    double MaxMuzzleSpeed,
    double MaxMuzzleDeviationAngleDeg);

/// <summary>Verified <c>GA_Monolith_ScatterAttack</c> properties extracted from Monolith capabilities.</summary>
/// <param name="AngularTiltTowardsTarget">Angular tilt toward target in degrees (<c>AngularTiltTowardsTarget</c>).</param>
/// <param name="SpawnLocationOutOffset">Outward spawn offset (<c>SpawnLocationOutOffset</c>).</param>
/// <param name="MuzzleSpeed">Muzzle speed (<c>MuzzleSpeed</c>).</param>
/// <param name="MuzzleSocketOverrides">Override muzzle socket names (<c>MuzzleSocketOverrides</c>).</param>
public sealed record MonolithScatterAttackSpec(
    double AngularTiltTowardsTarget,
    double SpawnLocationOutOffset,
    double MuzzleSpeed,
    IReadOnlyList<string> MuzzleSocketOverrides);

/// <summary>
/// Verified definition for <c>Courier</c>, <c>Monolith</c>, or <c>Turret/Rose</c> derived solely from
/// <c>reclaimer-turbine-frigate.json</c> and <c>reclaimer-turbine-frigate-details.json</c>.
/// Verified raw-uasset perception and cooldown values are populated where unambiguous; undecoded fields remain null.
/// </summary>
/// <param name="EntryName">Balancing entry name (<c>EntryName</c>).</param>
/// <param name="EnemyTypeClass">Full enemy class path (<c>EnemyTypeClass</c>).</param>
/// <param name="EnemyTypeId">Numeric enemy type ID (<c>EnemyTypeId</c>).</param>
/// <param name="EnemyTag">Enemy gameplay tag (<c>EnemyTag.TagName</c>).</param>
/// <param name="ReleaseTag">Release tag (<c>Tags</c>).</param>
/// <param name="DevelopmentAvailability">Development availability enum value (<c>DevelopmentAvailability</c>).</param>
/// <param name="ExcludeActorSpawnFlags">Exclude actor spawn flags (<c>ExcludeActorSpawnFlags</c>).</param>
/// <param name="SpawnBudgetCost">Spawn budget cost (<c>SpawnBudgetCost</c>).</param>
/// <param name="ThreatLevel">Threat level (<c>ThreatLevel</c>).</param>
/// <param name="PartHealth">Verified balancing part-health entries (<c>AttributeData</c>).</param>
/// <param name="DamageData">Verified balancing weapon-damage entries (<c>DamageData</c>).</param>
/// <param name="CanFly">Verified <c>bCanFly</c> flag, or null when absent.</param>
/// <param name="NavAgentRadius">Verified <c>CachedNavProps.AgentRadius</c>, or null when absent.</param>
/// <param name="LootType">Verified <c>DebrisService.LootType.TagName</c>, or null when absent.</param>
/// <param name="PullResistance">Verified <c>PullResistance</c>, or null when absent.</param>
/// <param name="PerceptionRange">Default sight radius (<c>Sight_1.SightRadius</c>) from raw <c>DA_*_Perception.uasset</c> (Monolith: 15000; Courier has Damage/Touch <c>MaxAge=30</c> only; Rose has no senses).</param>
/// <param name="BarrageCount">Decoded grid shot count (<c>GridCells.X * GridCells.Y = 4 * 4 = 16</c>) from raw <c>GA_Rose_Barrage.uasset</c> (<c>IntVector2(4, 4)</c> at <c>0x0668..0x066F</c>), or null when absent.</param>
/// <param name="CooldownSeconds">Verified cooldown duration from raw <c>GE_*_Cooldown.uasset</c> (Monolith <c>GE_Monolith_SpiralMineCooldown</c>: 30 s; <c>GE_Monolith_StunPlayer</c> duration: 1.5 s), or null when absent.</param>
/// <param name="FloatingMovement">Verified floating movement spec, or null when absent.</param>
/// <param name="CourierDocking">Verified Courier docking spec, or null when absent.</param>
/// <param name="CourierScanner">Verified Courier scanner spec, or null when absent.</param>
/// <param name="CourierAlert">Verified Courier alert spec, or null when absent.</param>
/// <param name="CourierBreachedEffect">Verified Courier breached effect spec, or null when absent.</param>
/// <param name="MonolithSpiralMine">Verified Monolith spiral mine layer spec, or null when absent.</param>
/// <param name="MonolithScatterAttack">Verified Monolith scatter attack spec, or null when absent.</param>
public sealed record ExtractedEnemyDefinition(
    string EntryName,
    string EnemyTypeClass,
    int EnemyTypeId,
    string EnemyTag,
    string ReleaseTag,
    int DevelopmentAvailability,
    int ExcludeActorSpawnFlags,
    int SpawnBudgetCost,
    int ThreatLevel,
    IReadOnlyList<EnemyPartHealthSpec> PartHealth,
    IReadOnlyList<EnemyDamageSpec> DamageData,
    bool? CanFly = null,
    double? NavAgentRadius = null,
    string? LootType = null,
    double? PullResistance = null,
    double? PerceptionRange = null,
    int? BarrageCount = null,
    double? CooldownSeconds = null,
    EnemyFloatingMovementSpec? FloatingMovement = null,
    CourierDockingSpec? CourierDocking = null,
    CourierScannerSpec? CourierScanner = null,
    CourierAlertSpec? CourierAlert = null,
    CourierBreachedEffectSpec? CourierBreachedEffect = null,
    MonolithSpiralMineSpec? MonolithSpiralMine = null,
    MonolithScatterAttackSpec? MonolithScatterAttack = null);

/// <summary>
/// Registry of the extracted <c>Courier</c>, <c>Monolith</c>, and <c>Turret/Rose</c> definitions.
/// Only verified properties are populated; undecoded fields remain explicitly null.
/// </summary>
public static class CourierMonolithRoseCatalog
{
    private const string CourierEntryName = "C_Courier";
    private const string MonolithEntryName = "C_Monolith";
    private const string RoseEntryName = "C_Rose";

    /// <summary>Extracted definition for <c>Courier</c> (<c>C_Courier</c>).</summary>
    public static ExtractedEnemyDefinition Courier { get; } = new(
        EntryName: CourierEntryName,
        EnemyTypeClass: "/Game/Pioneer/Enemies/Courier/C_Courier.C_Courier_C",
        EnemyTypeId: -1056665933,
        EnemyTag: "Enemy.Courier.Taxi",
        ReleaseTag: "Online.Release.2.0",
        DevelopmentAvailability: 2,
        ExcludeActorSpawnFlags: 3,
        SpawnBudgetCost: 10,
        ThreatLevel: 1,
        PartHealth:
        [
            new EnemyPartHealthSpec("Part.Decorator.ID.Frame", 830),
            new EnemyPartHealthSpec("Part.Decorator.ID.Thruster", 350),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Heavy", 10000),
        ],
        DamageData: [],
        NavAgentRadius: 300,
        LootType: "Loot.Enemy.Courier",
        PullResistance: 3,
        FloatingMovement: new EnemyFloatingMovementSpec(
            HorizontalSpeed: 1000,
            VerticalSpeed: 2500,
            OvershootRadius: 400,
            VelocityInterpSpeed: 2,
            MaxAcceleration: 2000,
            AgentRadius: 300,
            IsAvoidanceEnabled: true,
            MaxObstacleAvoidanceRadius: 1000,
            LandingDescentSpeed: 500,
            LandingGroundOffset: 100),
        CourierDocking: new CourierDockingSpec(
            DockApproachTime: 1.5,
            DockApproachMaxSpeed: 800),
        CourierScanner: new CourierScannerSpec(
            ScanDistance: 3500,
            ScanAngle: 30,
            TargetAngle: 10,
            LengthChangeSpeed: 1500,
            OverrideTargetDistance: 1200),
        CourierAlert: new CourierAlertSpec(
            NetworkAlertRange: 10000,
            AlliesRequiredForFullUtility: 1,
            OnlySendNetworkForMostRelevantTarget: true),
        CourierBreachedEffect: new CourierBreachedEffectSpec(
            DurationPolicy: "HasDuration",
            DurationSeconds: 20,
            GrantedTags: ["Ability.TakeOff.Emergency"],
            IsPeriodic: false));

    /// <summary>Extracted definition for <c>Monolith</c> (<c>C_Monolith</c>).</summary>
    public static ExtractedEnemyDefinition Monolith { get; } = new(
        EntryName: MonolithEntryName,
        EnemyTypeClass: "/Game/Pioneer/Enemies/Monolith/Monolith/C_Monolith.C_Monolith_C",
        EnemyTypeId: -400146311,
        EnemyTag: "Enemy.Monolith.Monolith",
        ReleaseTag: "Online.Release.1.26",
        DevelopmentAvailability: 2,
        ExcludeActorSpawnFlags: 3,
        SpawnBudgetCost: 25,
        ThreatLevel: 30,
        PartHealth:
        [
            new EnemyPartHealthSpec("Part.Decorator.ID.Frame", 4000),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Medium", 40),
            new EnemyPartHealthSpec("Part.Decorator.ID.Thruster", 90000),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Heavy", 350),
            new EnemyPartHealthSpec("Part.Decorator.ID.Core", 600),
            new EnemyPartHealthSpec("[Part.Decorator.ID.Leg] [Part.Decorator.Group.Relative.Upper]", 640),
            new EnemyPartHealthSpec("[Part.Decorator.ID.Leg] [Part.Decorator.Group.Relative.Lower]", 320),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Core", 50),
            new EnemyPartHealthSpec("Part.Decorator.ID.Flap.Medium", 150),
            new EnemyPartHealthSpec("Part.Decorator.ID.Foot", 320),
            new EnemyPartHealthSpec("Part.Decorator.ID.Spinner", 5000),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Head", 90000),
            new EnemyPartHealthSpec("Part.Decorator.ID.Armor.Body", 600),
            new EnemyPartHealthSpec("Part.Decorator.ID.Subframe", 1200),
        ],
        DamageData:
        [
            new EnemyDamageSpec("Part.Decorator.ID.Weapon.Missile", DamageType: 1, Damage: 30),
        ],
        CanFly: false,
        NavAgentRadius: 400,
        LootType: "Loot.Enemy.Monolith",
        PerceptionRange: 15000,
        CooldownSeconds: 30,
        FloatingMovement: new EnemyFloatingMovementSpec(
            HorizontalSpeed: 250),
        MonolithSpiralMine: new MonolithSpiralMineSpec(
            TotalAngleDegrees: 1080,
            MinFirePitch: -60,
            ScatterVarianceDegrees: 2.5,
            ActivationDelay: 0.5,
            NumProjectilesTotal: 30,
            BulletRangeMultiplier: 20,
            SpawnLocationOutOffset: -50,
            RandomizeMuzzleSpeed: true,
            MuzzleSpeed: 70000,
            MinMuzzleSpeed: 2000,
            MaxMuzzleSpeed: 2500,
            MaxMuzzleDeviationAngleDeg: 1),
        MonolithScatterAttack: new MonolithScatterAttackSpec(
            AngularTiltTowardsTarget: 10,
            SpawnLocationOutOffset: 20,
            MuzzleSpeed: 2500,
            MuzzleSocketOverrides:
            [
                "StrikeWeaponSocket_1",
                "StrikeWeaponSocket_2",
                "StrikeWeaponSocket_3",
                "StrikeWeaponSocket_4",
            ]));

    /// <summary>Extracted definition for <c>Turret/Rose</c> (<c>C_Rose</c>).</summary>
    public static ExtractedEnemyDefinition Rose { get; } = new(
        EntryName: RoseEntryName,
        EnemyTypeClass: "/Game/Pioneer/Enemies/Turret/Rose/C_Rose.C_Rose_C",
        EnemyTypeId: -1690775559,
        EnemyTag: "Enemy.Turret.Rose",
        ReleaseTag: "Online.Release.2.0",
        DevelopmentAvailability: 2,
        ExcludeActorSpawnFlags: 3,
        SpawnBudgetCost: 10,
        ThreatLevel: 25,
        PartHealth:
        [
            new EnemyPartHealthSpec("Part.Decorator.ID.Frame", 999999),
            new EnemyPartHealthSpec("Part.Decorator.ID.Arm", 999999),
            new EnemyPartHealthSpec("Part.Decorator.Muzzle", 999999),
            new EnemyPartHealthSpec("Part.Decorator.ID.Joint", 999999),
            new EnemyPartHealthSpec("Part.Decorator.ID.Weapon", 999999),
        ],
        DamageData:
        [
            new EnemyDamageSpec("Part.Decorator.ID.Eye", DamageType: 1, Damage: 75),
        ],
        CanFly: false,
        PullResistance: 3,
        BarrageCount: 16);

    /// <summary>All extracted enemy definitions keyed by balancing entry name.</summary>
    public static IReadOnlyDictionary<string, ExtractedEnemyDefinition> All { get; } =
        new Dictionary<string, ExtractedEnemyDefinition>(StringComparer.Ordinal)
        {
            [CourierEntryName] = Courier,
            [MonolithEntryName] = Monolith,
            [RoseEntryName] = Rose,
        };

    /// <summary>Looks up an extracted enemy definition by its balancing entry name.</summary>
    /// <param name="entryName">Balancing entry name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string entryName, out ExtractedEnemyDefinition? definition) =>
        All.TryGetValue(entryName, out definition);
}
