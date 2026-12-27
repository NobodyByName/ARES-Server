namespace Ares.Structs.Game.Inventory;

/// <summary>
/// A barricade kit a raider puts down (<c>DA_Item_DeployableBarricade</c>).
/// </summary>
/// <param name="TechnicalName">Name of the item data asset (<see cref="ItemDefinition.TechnicalName"/>).</param>
/// <param name="ItemClass">Class path of the item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ActorClass">Class path of the barricade that is put down (<c>DeployableActorClass</c>).</param>
/// <param name="HoldDuration">Seconds the barricade takes to deploy (<c>DeploymentTime</c> when <c>bUseDeploymentTime</c> is true); 0 when instant.</param>
/// <param name="Cooldown">Seconds between two barricades (<c>CooldownAfterDeploy</c>).</param>
/// <param name="ConsumedOnUse">Whether a barricade put down is taken from the stack (<c>bConsumedOnUse</c>).</param>
/// <param name="WalkOnPrimaryUse">Whether the raider can only walk during the hold (<c>bWalkOnPrimaryUse</c>).</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether the raider cannot sprint during the hold.</param>
/// <param name="Placement">Where it can be put down.</param>
/// <param name="Health">Damage that breaks it (<c>HealthWorldItemComponent.MaxHealth</c>).</param>
/// <param name="Width">Width along its local Y axis, in centimetres.</param>
/// <param name="Thickness">Thickness along its local X axis, in centimetres.</param>
/// <param name="Height">Height along its local Z axis, in centimetres.</param>
/// <param name="FriendlyFire">Whether the squad of its owner can break it (<c>HealthWorldItemComponent.bFriendlyFire</c>).</param>
/// <param name="MinimumLedgeDistance">Minimum allowed distance from a ledge, in centimetres (<c>MinimumAllowedDistanceFromLedge</c>).</param>
/// <param name="FoldHoldDuration">Seconds to hold the interaction to fold/pick up a placed barricade (<c>FoldInteraction.HoldDuration</c>).</param>
public sealed record BarricadeDefinition(
    string TechnicalName,
    string ItemClass,
    string ActorClass,
    double HoldDuration,
    double Cooldown,
    bool ConsumedOnUse,
    bool WalkOnPrimaryUse,
    bool BlockSprintDuringPrimaryUse,
    DeployPlacementRules Placement,
    double Health,
    double Width,
    double Thickness,
    double Height,
    bool FriendlyFire = true,
    double MinimumLedgeDistance = 0,
    double FoldHoldDuration = 0);

/// <summary>Known identifiers and defaults for the barricade deployable.</summary>
public static class BarricadeDefaults
{
    /// <summary>Technical name of the Barricade Kit item.</summary>
    public const string TechnicalName = "DA_Item_DeployableBarricade";

    /// <summary>Item class path of the Barricade Kit.</summary>
    public const string ItemClass = "/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_Item_DeployableBarricade.BP_Item_DeployableBarricade_C";

    /// <summary>Actor class path of the placed barricade.</summary>
    public const string ActorClass = "/Game/Pioneer/Items/Deployables/DeployableBarricade/BP_WItem_DeployableBarricade.BP_WItem_DeployableBarricade_C";

    /// <summary>Seconds between two barricades.</summary>
    public const double Cooldown = 1.0;

    /// <summary>Placement reach, in centimetres (<c>BP_Item_DeployableBarricade.DeployRange</c>).</summary>
    public const double DeployRange = 500;

    /// <summary>Deployment duration, in seconds (<c>BP_Item_DeployableBarricade.DeploymentTime</c>, <c>bUseDeploymentTime: true</c>).</summary>
    public const double DeploymentTime = 1;

    /// <summary>Whether the raider can only walk while deploying (<c>BP_Item_DeployableBarricade.bWalkOnPrimaryUse</c>).</summary>
    public const bool WalkOnPrimaryUse = true;

    /// <summary>Downward ground trace distance, in centimetres (<c>BP_DeployablePlacement_DeployableBarricade.GroundTraceDistance</c>).</summary>
    public const double GroundTraceDistance = 350;

    /// <summary>Minimum allowed distance from a ledge, in centimetres (<c>BP_DeployablePlacement_DeployableBarricade.MinimumAllowedDistanceFromLedge</c>).</summary>
    public const double MinimumLedgeDistance = 100;

    /// <summary>Health before breaking (<c>BP_WItem_DeployableBarricade.HealthWorldItemComponent_GEN_VARIABLE.MaxHealth</c>).</summary>
    public const double Health = 500;

    /// <summary>Whether the owner's squad can damage the barricade (<c>BP_WItem_DeployableBarricade.HealthWorldItemComponent_GEN_VARIABLE.bFriendlyFire</c>).</summary>
    public const bool FriendlyFire = true;

    /// <summary>Seconds to hold the fold interaction (<c>BP_WItem_DeployableBarricade.FoldInteraction.HoldDuration</c>).</summary>
    public const double FoldHoldDuration = 5;

    /// <summary>Default width, in centimetres.</summary>
    public const double Width = 240;

    /// <summary>Default thickness, in centimetres.</summary>
    public const double Thickness = 40;

    /// <summary>Default height, in centimetres.</summary>
    public const double Height = 120;

    /// <summary>Default definition matching the Barricade Kit game assets.</summary>
    public static BarricadeDefinition Create() => new(
        TechnicalName,
        ItemClass,
        ActorClass,
        DeploymentTime,
        Cooldown,
        ConsumedOnUse: true,
        WalkOnPrimaryUse,
        BlockSprintDuringPrimaryUse: true,
        new DeployPlacementRules(DeployRange, AlignToSurface: false, AlignWithAim: true, LevelOnly: true, MostSlope: 35, GroundTrace: GroundTraceDistance),
        Health,
        Width,
        Thickness,
        Height,
        FriendlyFire,
        MinimumLedgeDistance,
        FoldHoldDuration);
}

/// <summary>
/// A zipline a raider places between two anchor points (<c>DA_Item_Zipline</c>).
/// </summary>
/// <param name="TechnicalName">Name of the item data asset (<see cref="ItemDefinition.TechnicalName"/>).</param>
/// <param name="ItemClass">Class path of the item, as <see cref="ItemDefinition.ItemClass"/> names it.</param>
/// <param name="ActorClass">Class path of the placed zipline actor.</param>
/// <param name="HoldDuration">Seconds the use button is held before the zipline is placed; 0 when instant.</param>
/// <param name="Cooldown">Seconds between two ziplines.</param>
/// <param name="ConsumedOnUse">Whether a zipline placed is taken from the stack.</param>
/// <param name="WalkOnPrimaryUse">Whether the raider can only walk during the hold.</param>
/// <param name="BlockSprintDuringPrimaryUse">Whether the raider cannot sprint during the hold.</param>
/// <param name="Placement">Where its anchors can be put down (<c>MaxDistanceFromPlayerToPlace</c>).</param>
/// <param name="MinLength">Shortest allowed cable span, in centimetres (<c>ZiplinesDistanceLimit.Min</c>).</param>
/// <param name="MaxLength">Longest allowed cable span, in centimetres (<c>ZiplinesDistanceLimit.Max</c>).</param>
/// <param name="ChargeTimerDuration">Charge timer duration, in seconds (<c>BP_Item_Zipline.ChargeTimerDuration</c>).</param>
public sealed record DeployableZiplineDefinition(
    string TechnicalName,
    string ItemClass,
    string ActorClass,
    double HoldDuration,
    double Cooldown,
    bool ConsumedOnUse,
    bool WalkOnPrimaryUse,
    bool BlockSprintDuringPrimaryUse,
    DeployPlacementRules Placement,
    double MinLength,
    double MaxLength,
    double ChargeTimerDuration = 0);

/// <summary>Known identifiers and defaults for the placed zipline deployable.</summary>
public static class DeployableZiplineDefaults
{
    /// <summary>Item class path of the Zipline item.</summary>
    public const string ItemClass = "/Game/Pioneer/Items/Deployables/Zipline/BP_Item_Zipline.BP_Item_Zipline_C";

    /// <summary>Minimum span length, in centimetres (<c>BP_Item_Zipline.ZiplinesDistanceLimit.Min</c>).</summary>
    public const double MinLength = 500;

    /// <summary>Maximum span length, in centimetres (<c>BP_Item_Zipline.ZiplinesDistanceLimit.Max</c>).</summary>
    public const double MaxLength = 6000;

    /// <summary>Placement reach, in centimetres (<c>BP_Item_Zipline.MaxDistanceFromPlayerToPlace</c>).</summary>
    public const double DeployRange = 6000;

    /// <summary>Charge timer duration, in seconds (<c>BP_Item_Zipline.ChargeTimerDuration</c>).</summary>
    public const double ChargeTimerDuration = 3;

    /// <summary>Default cooldown after placement, in seconds.</summary>
    public const double Cooldown = 1.0;

    /// <summary>Default definition matching the Zipline game assets.</summary>
    public static DeployableZiplineDefinition Create() => new(
        GameNames.Items.Zipline,
        ItemClass,
        World.ZiplineClasses.LineBlueprint,
        HoldDuration: 0,
        Cooldown,
        ConsumedOnUse: true,
        WalkOnPrimaryUse: false,
        BlockSprintDuringPrimaryUse: true,
        new DeployPlacementRules(DeployRange, AlignToSurface: false, AlignWithAim: true, LevelOnly: false, MostSlope: 90),
        MinLength,
        MaxLength,
        ChargeTimerDuration);
}
