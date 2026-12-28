namespace Ares.Raid.World.Actors;

/// <summary>Server trigger definition extracted from a grenade world-item blueprint (<c>ServerTriggers</c>).</summary>
/// <param name="Name">Optional trigger name (<c>OptionalName</c>).</param>
/// <param name="TriggerType">Raw <c>TriggerType</c> enum value from the blueprint export (e.g. 0 = Start, 2 = Manual).</param>
/// <param name="DelaySeconds">Trigger delay in seconds (<c>WithDelay</c>).</param>
/// <param name="DestroyItem">Whether the trigger destroys the actor (<c>bDestroyItem</c>).</param>
/// <param name="TagsToAdd">Gameplay tags applied when the trigger fires (<c>TagsToAdd</c>).</param>
/// <param name="BlockedTags">Gameplay tags that prevent the trigger from firing (<c>BlockedTags</c>).</param>
/// <param name="NextTriggers">Manual triggers chained after this one (<c>OtherManualTriggersToRun</c>).</param>
/// <param name="GameplayCueTag">Optional gameplay cue tag fired by the trigger, if present in the export.</param>
public sealed record GrenadeTriggerStep(
    string Name,
    int TriggerType,
    double DelaySeconds,
    bool DestroyItem,
    IReadOnlyList<string> TagsToAdd,
    IReadOnlyList<string> BlockedTags,
    IReadOnlyList<string> NextTriggers,
    string? GameplayCueTag = null);

/// <summary>Verified <c>WolfpackHomingWorldItemComponent</c> properties extracted from a missile blueprint.</summary>
/// <param name="ServerTargetReceivedTrigger">Server manual trigger name fired when a target is received.</param>
/// <param name="ClientTargetReceivedTrigger">Client manual trigger name fired when a target is received.</param>
/// <param name="TargetDelaySeconds">Delay before acquiring a target (<c>TargetDelay</c>), or null when not set in the export.</param>
/// <param name="AddWorldItemToDqm">Whether to register the world item with DQM (<c>bAddWorldItemToDQM</c>), or null when not set in the export.</param>
public sealed record HomingComponentSpec(
    string ServerTargetReceivedTrigger,
    string ClientTargetReceivedTrigger,
    double? TargetDelaySeconds = null,
    bool? AddWorldItemToDqm = null);

/// <summary>Verified <c>WolfpackScatterWorldItemComponent</c> properties extracted from a scatter grenade blueprint.</summary>
/// <param name="ScatterAmount">Number of child missiles spawned (<c>ScatterAmount</c>).</param>
/// <param name="SearchRadius">Initial target search radius in centimetres (<c>SearchRadius</c>).</param>
/// <param name="TargetingRadiusBeyondFirstTarget">Search radius beyond the first target in centimetres (<c>TargetingRadiusBeyondFirstTarget</c>).</param>
/// <param name="ScatterInitialVelocity">Initial launch velocity of scattered missiles (<c>ScatterInitialVelocity</c>).</param>
/// <param name="ScatterPattern">Extracted <c>ScatterPattern</c> enum value.</param>
/// <param name="FilterByAttitude">Whether target selection filters by attitude (<c>bFilterByAttitude</c>).</param>
/// <param name="ScatterActorClass">Blueprint class path spawned for each scattered missile (<c>ScatterActorClass</c>).</param>
public sealed record ScatterComponentSpec(
    int ScatterAmount,
    double SearchRadius,
    double TargetingRadiusBeyondFirstTarget,
    double ScatterInitialVelocity,
    int ScatterPattern,
    bool FilterByAttitude,
    string ScatterActorClass);

/// <summary>
/// Verified definition of a homing, scatter, or comet missile grenade derived solely from
/// extracted named properties in <c>homing-missiles-named.json</c> (plus verified explosive damage values).
/// Native-only properties that were not present in the named exports (such as <see cref="MaxSpeedVal"/>)
/// are intentionally left nullable rather than given unverified defaults.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name.</param>
/// <param name="ParentActorPath">Parent world-item blueprint package path.</param>
/// <param name="MissileActorPath">Child missile world-item blueprint package path.</param>
/// <param name="TargetTypePath"><c>PioneerSphereTargetType</c> blueprint package path.</param>
/// <param name="InitEffectPath">Gameplay effect init blueprint package path.</param>
/// <param name="ExplosiveDamage">Verified explosive damage value.</param>
/// <param name="Radius">Verified sphere target radius in centimetres (<c>Radius</c>).</param>
/// <param name="AccelerationMagnitude">Verified <c>MissileMovementComponent.AccelerationMagnitude</c>.</param>
/// <param name="CanDamageInstigator">Verified <c>DamageWorldItemComponent.bServer_CanDamageInstigator</c>.</param>
/// <param name="ParentServerTriggers">Verified parent blueprint <c>ServerTriggers</c> sequence.</param>
/// <param name="Homing">Verified <c>WolfpackHomingWorldItemComponent</c> properties, or null when the missile lacks that component.</param>
/// <param name="Scatter">Verified <c>WolfpackScatterWorldItemComponent</c> properties, or null when the parent does not scatter.</param>
/// <param name="ManualRadius">Verified <c>CountDownVisualizerComponent.ManualRadius</c>, or null when absent.</param>
/// <param name="ForceMagnitude">Verified <c>RadialForceWorldItemComponent.ForceMagnitude</c>, or null when absent.</param>
/// <param name="ImpactForceMagnitude">Verified <c>ImpactForceWorldItemComponent.ImpactForceMagnitude</c>, or null when absent.</param>
/// <param name="UseUpVectorAsNormalIfNotSet">Verified <c>bUseUpVectorAsNormalIfNotSet</c>, or null when not set in the export.</param>
/// <param name="MaxSpeedVal">Native-only missile max speed; intentionally null until verified from native/binary data.</param>
/// <param name="TimeoutSeconds">Verified parent timeout delay in seconds when a timeout trigger exists, or null otherwise.</param>
/// <param name="DamageFalloffCurvePath">Resolved radial damage falloff curve asset path.</param>
public sealed record HomingGrenadeDefinition(
    string TechnicalName,
    string ParentActorPath,
    string MissileActorPath,
    string TargetTypePath,
    string InitEffectPath,
    double ExplosiveDamage,
    double Radius,
    double AccelerationMagnitude,
    bool CanDamageInstigator,
    IReadOnlyList<GrenadeTriggerStep> ParentServerTriggers,
    HomingComponentSpec? Homing = null,
    ScatterComponentSpec? Scatter = null,
    double? ManualRadius = null,
    double? ForceMagnitude = null,
    double? ImpactForceMagnitude = null,
    bool? UseUpVectorAsNormalIfNotSet = null,
    double? MaxSpeedVal = null,
    double? TimeoutSeconds = null,
    string? DamageFalloffCurvePath = null);

/// <summary>
/// Registry of the three extracted homing, scatter, and comet missile grenades.
/// Only verified named properties are populated; unverified native defaults remain null.
/// </summary>
public static class HomingGrenadeCatalog
{
    /// <summary>Shared radial damage falloff curve referenced by all three target types.</summary>
    public const string RadialDamageFalloffCurvePath =
        "/Game/Pioneer/Items/Common/Curve_AOE_RadialDamageFalloff.Curve_AOE_RadialDamageFalloff";

    /// <summary>Technical name for the Seeker / Homing Missile Grenade.</summary>
    private const string HomingMissileGrenadeTechnicalName = "DA_Item_HomingMissileGrenade";

    /// <summary>Technical name for the Wolfpack / Scatter Missile Grenade.</summary>
    private const string ScatterMissileGrenadeTechnicalName = "DA_Item_ScatterMissileGrenade";

    /// <summary>Technical name for the Comet Igniter / Comet Part missile throwable.</summary>
    private const string CometPartTechnicalName = "DA_Item_Salvage_CometPart";

    /// <summary>Extracted definition for <c>HomingMissileGrenade_01</c> (<c>DA_Item_HomingMissileGrenade</c>).</summary>
    public static HomingGrenadeDefinition HomingMissileGrenade { get; } = new(
        TechnicalName: HomingMissileGrenadeTechnicalName,
        ParentActorPath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/BP_WItem_HomingMissileGrenade",
        MissileActorPath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/BP_WItem_HomingMissileGrenade_Missile",
        TargetTypePath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/GETT_HomingMissileGrenade",
        InitEffectPath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/GE_Init_HomingMissileGrenade",
        ExplosiveDamage: 50,
        Radius: 250,
        AccelerationMagnitude: 25000,
        CanDamageInstigator: true,
        ParentServerTriggers:
        [
            new GrenadeTriggerStep("TargetFound", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, ["WorldItem.Targeting.Target"], [], ["OnSpawn"]),
            new GrenadeTriggerStep("OnSpawn", TriggerType: 2, DelaySeconds: 0.6, DestroyItem: false, [], [], ["OnSpawnEnd"]),
            new GrenadeTriggerStep("OnSpawnEnd", TriggerType: 2, DelaySeconds: 0.2, DestroyItem: true, [], [], []),
            new GrenadeTriggerStep("StartTimeOutTimer", TriggerType: 0, DelaySeconds: 3, DestroyItem: false, [], [], ["OnTimeOut"]),
            new GrenadeTriggerStep("OnTimeOut", TriggerType: 2, DelaySeconds: 0, DestroyItem: false, ["WorldItem.Status.Disarmed"], ["WorldItem.Targeting.Target"], ["DestroyActor"]),
            new GrenadeTriggerStep("DestroyActor", TriggerType: 2, DelaySeconds: 0.5, DestroyItem: true, [], [], []),
        ],
        Homing: new HomingComponentSpec(
            ServerTargetReceivedTrigger: "OnArmed",
            ClientTargetReceivedTrigger: "OnTargetReceived",
            TargetDelaySeconds: 0.2,
            AddWorldItemToDqm: true),
        ManualRadius: 600,
        ForceMagnitude: 1,
        TimeoutSeconds: 3,
        DamageFalloffCurvePath: RadialDamageFalloffCurvePath);

    /// <summary>Extracted definition for <c>ScatterMissileGrenade</c> (<c>DA_Item_ScatterMissileGrenade</c>).</summary>
    public static HomingGrenadeDefinition ScatterMissileGrenade { get; } = new(
        TechnicalName: ScatterMissileGrenadeTechnicalName,
        ParentActorPath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/BP_WItem_ScatterMissileGrenade",
        MissileActorPath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/BP_WItem_ScatterMissileGrenade_Missile",
        TargetTypePath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/GETT_ScatterMissileGrenade",
        InitEffectPath: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/GE_Init_ScatterMissileGrenade",
        ExplosiveDamage: 50,
        Radius: 250,
        AccelerationMagnitude: 25000,
        CanDamageInstigator: true,
        ParentServerTriggers:
        [
            new GrenadeTriggerStep("OnScatter", TriggerType: 0, DelaySeconds: 1.0, DestroyItem: true, [], [], [], "GameplayCue.Explosion.XSmall"),
        ],
        Homing: new HomingComponentSpec(
            ServerTargetReceivedTrigger: "OnArmed",
            ClientTargetReceivedTrigger: "OnTargetReceived"),
        Scatter: new ScatterComponentSpec(
            ScatterAmount: 12,
            SearchRadius: 10000,
            TargetingRadiusBeyondFirstTarget: 10000,
            ScatterInitialVelocity: 1000,
            ScatterPattern: 1,
            FilterByAttitude: true,
            ScatterActorClass: "/Game/Pioneer/Items/Throwable/ScatterMissileGrenade/BP_WItem_ScatterMissileGrenade_Missile.BP_WItem_ScatterMissileGrenade_Missile_C"),
        ImpactForceMagnitude: 3,
        DamageFalloffCurvePath: RadialDamageFalloffCurvePath);

    /// <summary>Extracted definition for <c>CometPart_01</c> (<c>DA_Item_Salvage_CometPart</c>).</summary>
    public static HomingGrenadeDefinition CometPart { get; } = new(
        TechnicalName: CometPartTechnicalName,
        ParentActorPath: "/Game/Pioneer/Items/Throwable/CometPart_01/BP_WItem_CometPart",
        MissileActorPath: "/Game/Pioneer/Items/Throwable/CometPart_01/BP_WItem_CometPart_Missile",
        TargetTypePath: "/Game/Pioneer/Items/Throwable/CometPart_01/GETT_CometPart",
        InitEffectPath: "/Game/Pioneer/Items/Throwable/CometPart_01/GE_Init_CometPart",
        ExplosiveDamage: 60,
        Radius: 500,
        AccelerationMagnitude: 25000,
        CanDamageInstigator: true,
        ParentServerTriggers:
        [
            new GrenadeTriggerStep("OnStartDelayed", TriggerType: 0, DelaySeconds: 0.6, DestroyItem: false, [], [], ["SpawnAndDestroy"]),
            new GrenadeTriggerStep("SpawnAndDestroy", TriggerType: 2, DelaySeconds: 0.2, DestroyItem: true, [], [], []),
        ],
        ManualRadius: 600,
        ForceMagnitude: 1,
        UseUpVectorAsNormalIfNotSet: true,
        DamageFalloffCurvePath: RadialDamageFalloffCurvePath);

    /// <summary>All extracted homing, scatter, and comet grenade definitions keyed by technical name.</summary>
    public static IReadOnlyDictionary<string, HomingGrenadeDefinition> All { get; } =
        new Dictionary<string, HomingGrenadeDefinition>(StringComparer.Ordinal)
        {
            [HomingMissileGrenadeTechnicalName] = HomingMissileGrenade,
            [ScatterMissileGrenadeTechnicalName] = ScatterMissileGrenade,
            [CometPartTechnicalName] = CometPart,
        };

    /// <summary>Looks up a homing, scatter, or comet grenade definition by its technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string technicalName, out HomingGrenadeDefinition? definition) =>
        All.TryGetValue(technicalName, out definition);

    /// <summary>
    /// Walks the parent blueprint's chained <see cref="GrenadeTriggerStep"/> entries starting at <paramref name="startTriggerName"/>
    /// and returns the cumulative delay in seconds until a step destroys the item (or null if no destroying step is reached).
    /// </summary>
    /// <param name="definition">Grenade definition to inspect.</param>
    /// <param name="startTriggerName">Starting trigger name.</param>
    /// <returns>Total delay in seconds to destruction, or null if the chain does not terminate in a destroy step.</returns>
    public static double? TriggerChainDestroyDelaySeconds(HomingGrenadeDefinition definition, string startTriggerName)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(startTriggerName);

        Dictionary<string, GrenadeTriggerStep> byName = definition.ParentServerTriggers
            .ToDictionary(step => step.Name, StringComparer.Ordinal);
        HashSet<string> visited = new(StringComparer.Ordinal);

        string currentName = startTriggerName;
        double total = 0;
        while (visited.Add(currentName) && byName.TryGetValue(currentName, out GrenadeTriggerStep? step))
        {
            total += step.DelaySeconds;
            if (step.DestroyItem)
            {
                return total;
            }

            if (step.NextTriggers.Count == 0)
            {
                return null;
            }

            currentName = step.NextTriggers[0];
        }

        return null;
    }
}
