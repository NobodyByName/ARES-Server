using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Ares.Structs.Core.Assets;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>What an Emperor Beacon that stands does (<c>EDeployableTransmitterState</c>).</summary>
public enum EmperorBeaconState : byte
{
    /// <summary>Not set up yet.</summary>
    Uninitialized = 0,

    /// <summary>It calls for a drop.</summary>
    Ready = 1,

    /// <summary>The drop is about to come down, and debris falls.</summary>
    DropIncoming = 2,

    /// <summary>The drop comes down or is down.</summary>
    Used = 3,
}

/// <summary>What the drop an Emperor Beacon calls does (<c>ETransmitterDropState</c>).</summary>
public enum BeaconDropState : byte
{
    /// <summary>Not set up yet.</summary>
    Uninitialized = 0,

    /// <summary>It is about to come down.</summary>
    Deployed = 1,

    /// <summary>It comes down.</summary>
    Falling = 2,

    /// <summary>It is down.</summary>
    Landed = 3,

    /// <summary>A raider has opened it.</summary>
    Looted = 4,
}

/// <summary>
/// The item a raider sets down as an Emperor Beacon, which calls a drop out of the sky (an item class below
/// <c>UDeployableItem</c> that puts down an <c>ADeployableTransmitter</c>).
/// </summary>
/// <param name="TechnicalName">Name of the item data asset (<see cref="ItemDefinition.TechnicalName"/>).</param>
/// <param name="ItemClass">Class path of the item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ActorClass">Class path of the beacon that is set down (<c>DeployableActorClass</c>).</param>
/// <param name="HoldDuration">Seconds the use button is held before the beacon stands (<c>DeploymentTime</c>).</param>
/// <param name="Cooldown">Seconds between two beacons (<c>CooldownAfterDeploy</c>).</param>
/// <param name="ConsumedOnUse">Whether a beacon set down is taken from the stack (<c>bConsumedOnUse</c>).</param>
/// <param name="WalkOnPrimaryUse">Whether the raider can only walk during the hold (<c>bWalkOnPrimaryUse</c>).</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether the raider cannot sprint during the hold (<c>bBlockSprintDuringPrimaryUse</c>).</param>
/// <param name="Placement">Where it can be set down.</param>
/// <param name="Clearance">What must be free around that place.</param>
/// <param name="DropSeconds">Seconds from when it stands until the drop comes down (<c>TimeBeforeDrop</c>).</param>
/// <param name="DebrisLeadSeconds">Seconds before that at which the first debris shows (<c>DebrisEffectLeadTime</c>).</param>
/// <param name="Drop">What comes down.</param>
public sealed record EmperorBeaconDefinition(
    string TechnicalName,
    string ItemClass,
    string ActorClass,
    double HoldDuration,
    double Cooldown,
    bool ConsumedOnUse,
    bool WalkOnPrimaryUse,
    bool BlockSprintDuringPrimaryUse,
    DeployPlacementRules Placement,
    BeaconClearance Clearance,
    double DropSeconds,
    double DebrisLeadSeconds,
    BeaconDrop Drop);

/// <summary>What must be free around an Emperor Beacon (<c>UDeployableTransmitterPlacementStrategy</c>), in centimetres.</summary>
/// <param name="BeaconDistance">Nearest another beacon may stand, level distance (<c>MinimumDistanceToOtherTransmitter</c>).</param>
/// <param name="SkyHeight">Height above the place from which the way down has to be free (<c>TrajectoryClearanceHeight</c>).</param>
/// <param name="SkyRadius">Radius of the ball that has to fit through it (<c>TrajectoryClearanceRadius</c>).</param>
/// <param name="SkyTolerance">How far above the place that ball may already touch something (<c>TrajectoryClearanceTolerance</c>).</param>
/// <param name="Headroom">Height of the free space right above the place (<c>InternalClearanceHeight</c>).</param>
/// <param name="HeadroomRadius">Radius of that space (<c>InternalClearanceRadius</c>).</param>
/// <param name="GroundOffset">How far above the place that space starts (<c>InternalClearanceGroundOffset</c>).</param>
public sealed record BeaconClearance(
    double BeaconDistance = 4000,
    double SkyHeight = 30200,
    double SkyRadius = 1200,
    double SkyTolerance = 200,
    double Headroom = 400,
    double HeadroomRadius = 100,
    double GroundOffset = 20);

/// <summary>The drop an Emperor Beacon calls (<c>ATransmitterDrop</c>).</summary>
/// <param name="ActorClass">Class path of the drop.</param>
/// <param name="DescentClass">Class path of the actor that lands it.</param>
/// <param name="LandingSeconds">Seconds it takes to come down.</param>
/// <param name="LockedSeconds">Seconds after its landing before raiders can open it (<c>TimeBeforeInteractionAvailable</c>).</param>
/// <param name="Container">What it holds and how raiders open it.</param>
/// <param name="Stacks">Weighted numbers of stacks inside (<c>StaticLootSpawnTargetStacks</c>), in stored order.</param>
/// <param name="Landing">What its landing does to those below.</param>
/// <param name="Debris">The debris that comes down before it.</param>
public sealed record BeaconDrop(
    string ActorClass,
    string DescentClass,
    double LandingSeconds,
    double LockedSeconds,
    BeaconContainer Container,
    ImmutableArray<LootTargetStacks> Stacks,
    BeaconImpact Landing,
    BeaconDebrisFall Debris);

/// <summary>What something that falls from the sky does to those around the place it hits (<c>UDamageApplierComponent</c>).</summary>
/// <param name="Area">The sphere it reaches.</param>
/// <param name="Damage">Its damage.</param>
/// <param name="Push">How it pushes characters away; null when it does not.</param>
public sealed record BeaconImpact(
    BlastArea Area,
    ArcAttackDamage Damage,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] JumpMinePush? Push = null);

/// <summary>The debris that comes down around a drop before it lands.</summary>
/// <param name="Count">How many pieces hurt those they hit (<c>NumDamagingDebrisActors</c>).</param>
/// <param name="LatestSeconds">Fewest seconds before the drop's landing at which a piece hits (<c>DebrisImpactTimeBeforeLanding</c>).</param>
/// <param name="EarliestSeconds">Most seconds before the drop's landing at which one does.</param>
/// <param name="Timing">Seconds before the landing by a share of 0 to 1, which spreads the pieces over that time (<c>DebrisImpactTimeCurve</c>).</param>
/// <param name="NearestDistance">Nearest to the drop's place a piece hits, in centimetres (<c>DebrisTargetDistance</c>).</param>
/// <param name="FarthestDistance">Farthest from it one does.</param>
/// <param name="AngleSpread">How far a piece strays from its even share of the circle, in such shares (<c>DebrisRandomAngleFraction</c>).</param>
/// <param name="MediumWeight">Relative weight of the medium pieces (<c>MediumDebrisWeight</c>).</param>
/// <param name="LargeWeight">Relative weight of the large pieces (<c>LargeDebrisWeight</c>).</param>
/// <param name="Medium">The medium pieces, in stored order.</param>
/// <param name="Large">The large pieces, which raiders can search, in stored order.</param>
public sealed record BeaconDebrisFall(
    int Count,
    double LatestSeconds,
    double EarliestSeconds,
    IReadOnlyList<FloatCurveKey> Timing,
    double NearestDistance,
    double FarthestDistance,
    double AngleSpread,
    double MediumWeight,
    double LargeWeight,
    ImmutableArray<BeaconDebris> Medium,
    ImmutableArray<BeaconDebris> Large);

/// <summary>A piece of debris (<c>ATransmitterDebris</c>).</summary>
/// <param name="ActorClass">Class path of the piece.</param>
/// <param name="Weight">Relative weight among the pieces of its size (<c>SpawnWeight</c>).</param>
/// <param name="Impact">What it does to those it hits.</param>
/// <param name="Container">What it holds and how raiders search it; null for one that holds nothing.</param>
public sealed record BeaconDebris(
    string ActorClass,
    double Weight,
    BeaconImpact Impact,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] BeaconContainer? Container = null);

/// <summary>The item container of a beacon panel, a drop or a piece of debris, and the interaction that searches it.</summary>
/// <param name="Interaction">Name of its search interaction.</param>
/// <param name="Container">Name of its item container.</param>
/// <param name="Location">Where the interaction is, relative to the actor.</param>
/// <param name="AlignmentSeconds">Seconds the character takes to line up.</param>
/// <param name="Alignment">Where the character lines up for a breach, relative to the actor; null when it does not have to.</param>
/// <param name="HoldSeconds">Seconds a breach takes; 0 for a container that is only searched.</param>
/// <param name="KeepsProgress">Whether a breach goes on where the last one stopped.</param>
/// <param name="EquipsRaiderTool">Whether a breach draws the raider tool.</param>
/// <param name="BreachItems">Asset name of the breach items a breach draws from, or null.</param>
/// <param name="AnimationContainer">Object path of the animation set the character plays, or null.</param>
/// <param name="LootType">Tag of what is inside.</param>
/// <param name="SlotCount">Slots of its item container.</param>
/// <param name="Interactions">Asset names of the interactions a search counts as for quests and experience.</param>
public sealed record BeaconContainer(
    string Interaction,
    string Container,
    Vector3D Location,
    double AlignmentSeconds,
    BeaconAlignment? Alignment,
    double HoldSeconds,
    bool KeepsProgress,
    bool EquipsRaiderTool,
    string? BreachItems,
    string? AnimationContainer,
    string LootType,
    int SlotCount,
    ImmutableArray<string> Interactions);

/// <summary>Where a character lines up for a breach, relative to the actor.</summary>
/// <param name="Location">The place.</param>
/// <param name="Yaw">The heading, in degrees.</param>
public sealed record BeaconAlignment(Vector3D Location, double Yaw);

/// <summary>The classes of the Emperor Beacons, their drops and debris, and the script members the tables read.</summary>
public static class EmperorBeaconClasses
{
    /// <summary>Script class of the beacon that stands.</summary>
    public const string BeaconScript = "/Script/Angelscript.DeployableTransmitter";

    /// <summary>The beacon's state enum (<see cref="EmperorBeaconState"/>) as replication needs it.</summary>
    public static EnumDefinition BeaconStateEnum { get; } = new(EnumPaths.EDeployableTransmitterState, 4, Enum.GetNames<EmperorBeaconState>());

    /// <summary>The drop's state enum (<see cref="BeaconDropState"/>) as replication needs it.</summary>
    public static EnumDefinition DropStateEnum { get; } = new(EnumPaths.ETransmitterDropState, 5, Enum.GetNames<BeaconDropState>());

    /// <summary><c>ADeployableTransmitter.SpawnOrchestratorAsset</c>: the asset that names the drop and the actor that lands it.</summary>
    public const string DropAsset = "SpawnOrchestratorAsset";

    /// <summary><c>ADeployableTransmitter.TimeBeforeDrop</c>, in seconds.</summary>
    public const string DropDelay = "TimeBeforeDrop";

    /// <summary><c>ADeployableTransmitter.TimeBeforeDrop</c> when no Blueprint sets it.</summary>
    public const double DefaultDropDelay = 20;

    /// <summary><c>ADeployableTransmitter.DebrisEffectLeadTime</c>, in seconds.</summary>
    public const string DebrisLead = "DebrisEffectLeadTime";

    /// <summary><c>ADeployableTransmitter.DebrisEffectLeadTime</c> when no Blueprint sets it.</summary>
    public const double DefaultDebrisLead = 3;

    /// <summary><c>ATransmitterDrop.TimeBeforeInteractionAvailable</c>, in seconds.</summary>
    public const string LockedDuration = "TimeBeforeInteractionAvailable";

    /// <summary><c>ATransmitterDrop.TimeBeforeInteractionAvailable</c> when no Blueprint sets it.</summary>
    public const double DefaultLockedDuration = 10;

    /// <summary><c>ATransmitterDrop.MediumDebrisClasses</c>.</summary>
    public const string MediumDebris = "MediumDebrisClasses";

    /// <summary><c>ATransmitterDrop.LargeDebrisClasses</c>.</summary>
    public const string LargeDebris = "LargeDebrisClasses";

    /// <summary><c>FDebrisTransmitterSetup.DebrisClass</c>.</summary>
    public const string DebrisClass = "DebrisClass";

    /// <summary><c>FDebrisTransmitterSetup.SpawnWeight</c>.</summary>
    public const string DebrisClassWeight = "SpawnWeight";

    /// <summary><c>ATransmitterDrop.MediumDebrisWeight</c>.</summary>
    public const string MediumWeight = "MediumDebrisWeight";

    /// <summary><c>ATransmitterDrop.MediumDebrisWeight</c> when no Blueprint sets it.</summary>
    public const double DefaultMediumWeight = 3;

    /// <summary><c>ATransmitterDrop.LargeDebrisWeight</c>.</summary>
    public const string LargeWeight = "LargeDebrisWeight";

    /// <summary><c>ATransmitterDrop.LargeDebrisWeight</c> when no Blueprint sets it.</summary>
    public const double DefaultLargeWeight = 1;

    /// <summary><c>ATransmitterDrop.NumDamagingDebrisActors</c>.</summary>
    public const string DebrisCount = "NumDamagingDebrisActors";

    /// <summary><c>ATransmitterDrop.DebrisImpactTimeBeforeLanding</c>, an interval of seconds.</summary>
    public const string DebrisTimes = "DebrisImpactTimeBeforeLanding";

    /// <summary><c>ATransmitterDrop.DebrisImpactTimeCurve</c>.</summary>
    public const string DebrisTiming = "DebrisImpactTimeCurve";

    /// <summary><c>ATransmitterDrop.DebrisTargetDistance</c>, an interval in centimetres.</summary>
    public const string DebrisDistances = "DebrisTargetDistance";

    /// <summary><c>ATransmitterDrop.DebrisRandomAngleFraction</c>.</summary>
    public const string DebrisAngle = "DebrisRandomAngleFraction";

    /// <summary><c>ATransmitterDrop.DebrisRandomAngleFraction</c> when no Blueprint sets it.</summary>
    public const double DefaultDebrisAngle = 1;

    /// <summary><c>ATransmitterDebris.MinimumSpeed</c>: how fast debris falls at least, in centimetres a second. No Blueprint sets another.</summary>
    public const double DebrisSpeed = 4000;

    /// <summary><c>ATransmitterDebris.NonLootableLifetime</c>: how long a piece that holds nothing lies there, in seconds. No Blueprint sets another.</summary>
    public const double DebrisSeconds = 5;

    /// <summary>The share of <see cref="DebrisSeconds"/> a piece may be gone earlier or later.</summary>
    public const double DebrisSecondsSpread = 0.2;

    /// <summary>The component of a drop or a piece of debris that says what its impact does.</summary>
    public const string DamageComponent = "Damage";

    /// <summary><c>UDamageApplierComponent.AreaTargeting</c>: the sphere it reaches.</summary>
    public const string DamageArea = "AreaTargeting";

    /// <summary><c>UDamageApplierComponent.AreaEffects</c>: what it does there.</summary>
    public const string DamageEffects = "AreaEffects";

    /// <summary><c>UDamageApplierComponent.ForceConfig</c>: how it pushes.</summary>
    public const string DamageForce = "ForceConfig";

    /// <summary><c>UItemContainerComponent.StaticLootSpawnTargetStacks</c>.</summary>
    public const string TargetStacks = "StaticLootSpawnTargetStacks";
}
