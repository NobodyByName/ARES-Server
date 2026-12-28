namespace Ares.Raid.World.Actors;

/// <summary>Server trigger definition extracted from an impact/push throwable blueprint (<c>ServerTriggers</c>).</summary>
/// <param name="Name">Optional trigger name (<c>OptionalName</c>).</param>
/// <param name="TriggerType">Raw <c>TriggerType</c> enum value from the blueprint export (1 = Impact, 2 = Manual).</param>
/// <param name="DelaySeconds">Trigger delay in seconds (<c>WithDelay</c>).</param>
/// <param name="Repeatable">Whether the trigger can fire more than once (<c>bRepeatable</c>).</param>
/// <param name="DestroyItem">Whether the trigger destroys the actor (<c>bDestroyItem</c>).</param>
/// <param name="NextTriggers">Manual triggers chained after this one (<c>OtherManualTriggersToRun</c>).</param>
public sealed record ImpactThrowableTriggerStep(
    string Name,
    int TriggerType,
    double DelaySeconds,
    bool Repeatable,
    bool DestroyItem,
    IReadOnlyList<string> NextTriggers);

/// <summary>Verified <c>DamageWorldItemComponent</c> properties extracted from a throwable blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that activates damage (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="CanDamageInstigator">Whether the damage component can hit the thrower (<c>bServer_CanDamageInstigator</c>).</param>
/// <param name="TargetTypePath">Target type blueprint class path (<c>Server_TargetType</c>), or null when not set.</param>
/// <param name="AttributeInitEffectPath">Attribute init gameplay effect path (<c>Server_AttributeInitEffect</c>), or null when not set.</param>
public sealed record DamageComponentSpec(
    string ActivationTriggerName,
    bool CanDamageInstigator,
    string? TargetTypePath = null,
    string? AttributeInitEffectPath = null);

/// <summary>Verified <c>RadialForceWorldItemComponent</c> properties extracted from a throwable blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that applies radial force (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="ForceMagnitude">Verified <c>ForceMagnitude</c> value.</param>
/// <param name="RadiusMagnitude">Verified <c>RadiusMagnitude</c> value, or null when not set in the export.</param>
public sealed record RadialForceComponentSpec(
    string ActivationTriggerName,
    double ForceMagnitude,
    double? RadiusMagnitude = null);

/// <summary>Verified <c>NoiseWorldItemComponent</c> properties extracted from a throwable blueprint.</summary>
/// <param name="ActivationTriggerName">Server trigger name that emits noise (<c>Server_ActivationTriggerName</c>).</param>
/// <param name="SoundTag">Gameplay tag emitted for AI audio perception (<c>Sound.TagName</c>).</param>
public sealed record NoiseComponentSpec(
    string ActivationTriggerName,
    string SoundTag);

/// <summary>Verified properties extracted from <c>BP_WItem_InflatableCrashPad</c>.</summary>
/// <param name="BlueprintPath">Package path of the inflatable crash pad blueprint.</param>
/// <param name="SuperClassPath">Parent class path (<c>/Script/Angelscript.InflatableCrashPad</c>).</param>
/// <param name="DitherOutTimeBeforeRemoval">Verified <c>DitherOutTimeBeforeRemoval</c> duration in seconds.</param>
/// <param name="UseUpVectorAsNormalIfNotSet">Verified <c>bUseUpVectorAsNormalIfNotSet</c> flag.</param>
public sealed record InflatableCrashPadDefinition(
    string BlueprintPath,
    string SuperClassPath,
    double DitherOutTimeBeforeRemoval,
    bool UseUpVectorAsNormalIfNotSet);

/// <summary>
/// Verified definition of an impact or push throwable derived solely from extracted properties
/// in <c>impact-push-throwables.json</c>. Properties not present in the named exports are left
/// nullable rather than filled with guessed constants.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name.</param>
/// <param name="WorldItemPath">World-item blueprint package path.</param>
/// <param name="ItemClassPath">Inventory item blueprint package path.</param>
/// <param name="SuperClassPath">Immediate parent blueprint or script class path.</param>
/// <param name="ServerTriggers">Verified <c>ServerTriggers</c> sequence (direct or inherited from base template).</param>
/// <param name="Damage">Verified <c>DamageWorldItemComponent</c> properties.</param>
/// <param name="RadialForce">Verified <c>RadialForceWorldItemComponent</c> properties.</param>
/// <param name="Noise">Verified <c>NoiseWorldItemComponent</c> properties.</param>
/// <param name="MaxBounces">Verified <c>MaxBounces</c> count, or null when absent.</param>
/// <param name="MaxChance">Verified <c>MaxChance</c> value, or null when absent.</param>
/// <param name="MaxLaunchVelocity">Verified <c>MaxLaunchVelocity</c> from the item blueprint, or null when absent.</param>
/// <param name="WorldItemToSpawn">Verified <c>WorldItemToSpawn</c> blueprint class path, or null when absent.</param>
/// <param name="SpawnedPad">Spawned inflatable crash pad definition when applicable, or null otherwise.</param>
public sealed record ImpactPushThrowableDefinition(
    string TechnicalName,
    string WorldItemPath,
    string ItemClassPath,
    string SuperClassPath,
    IReadOnlyList<ImpactThrowableTriggerStep> ServerTriggers,
    DamageComponentSpec Damage,
    RadialForceComponentSpec RadialForce,
    NoiseComponentSpec Noise,
    int? MaxBounces = null,
    long? MaxChance = null,
    double? MaxLaunchVelocity = null,
    string? WorldItemToSpawn = null,
    InflatableCrashPadDefinition? SpawnedPad = null);

/// <summary>
/// Registry of the three extracted impact/push throwables (<c>Snowball</c>, <c>VolcanicRock</c>,
/// and <c>CrashPad</c> with its spawned <c>InflatableCrashPad</c>).
/// Only verified exported properties are populated; unverified values remain null.
/// </summary>
public static class ImpactPushThrowableCatalog
{
    /// <summary>Shared simple throwable base blueprint path.</summary>
    public const string SimpleThrowableBasePath =
        "/Game/Pioneer/Items/TemplateDefaults/Throwable/SimpleThrowable/BP_WItem_SimpleThrowable_Base.BP_WItem_SimpleThrowable_Base_C";

    /// <summary>Technical name for the Snowball throwable.</summary>
    public const string SnowballTechnicalName = "DA_Item_Snowball";

    /// <summary>Technical name for the Volcanic Rock throwable.</summary>
    public const string VolcanicRockTechnicalName = "DA_Item_Throwable_VolcanicRock";

    /// <summary>Technical name for the Crash Pad throwable.</summary>
    public const string CrashPadTechnicalName = "DA_Item_CrashPad";

    /// <summary>Extracted definition for <c>BP_WItem_InflatableCrashPad</c>.</summary>
    public static InflatableCrashPadDefinition InflatableCrashPad { get; } = new(
        BlueprintPath: "/Game/Pioneer/Items/Throwable/CrashPad/BP_WItem_InflatableCrashPad",
        SuperClassPath: "/Script/Angelscript.InflatableCrashPad",
        DitherOutTimeBeforeRemoval: 6,
        UseUpVectorAsNormalIfNotSet: true);

    /// <summary>Extracted definition for <c>BP_WItem_Snowball</c> (<c>DA_Item_Snowball</c>).</summary>
    public static ImpactPushThrowableDefinition Snowball { get; } = new(
        TechnicalName: SnowballTechnicalName,
        WorldItemPath: "/Game/Pioneer/Items/Throwable/Snowball/BP_WItem_Snowball",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/Snowball/BP_Item_Snowball",
        SuperClassPath: SimpleThrowableBasePath,
        ServerTriggers:
        [
            new("OnImpact", TriggerType: 1, DelaySeconds: 0, Repeatable: false, DestroyItem: true, []),
        ],
        Damage: new DamageComponentSpec(
            ActivationTriggerName: "OnImpact",
            CanDamageInstigator: true,
            TargetTypePath: "/Game/Pioneer/Items/Throwable/Snowball/GETT_Snowball.GETT_Snowball_C",
            AttributeInitEffectPath: "/Game/Pioneer/Items/Throwable/Snowball/GE_Init_Snowball.GE_Init_Snowball_C"),
        RadialForce: new RadialForceComponentSpec(
            ActivationTriggerName: "OnImpact",
            ForceMagnitude: 1,
            RadiusMagnitude: 1),
        Noise: new NoiseComponentSpec(
            ActivationTriggerName: "OnImpact",
            SoundTag: "AI.Audio.Explosion.Small"));

    /// <summary>Extracted definition for <c>BP_WItem_Throwable_VolcanicRock</c> (<c>DA_Item_Throwable_VolcanicRock</c>).</summary>
    public static ImpactPushThrowableDefinition VolcanicRock { get; } = new(
        TechnicalName: VolcanicRockTechnicalName,
        WorldItemPath: "/Game/Pioneer/Items/Throwable/VolcanicRock/BP_WItem_Throwable_VolcanicRock",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/VolcanicRock/BP_Item_Throwable_VolcanicRock",
        SuperClassPath: SimpleThrowableBasePath,
        ServerTriggers:
        [
            new("OnImpact", TriggerType: 1, DelaySeconds: 0, Repeatable: true, DestroyItem: false, ["OnFirstImpact"]),
            new("OnFirstImpact", TriggerType: 2, DelaySeconds: 0, Repeatable: false, DestroyItem: false, []),
            new("OnDestroy", TriggerType: 2, DelaySeconds: 0, Repeatable: false, DestroyItem: true, []),
        ],
        Damage: new DamageComponentSpec(
            ActivationTriggerName: "OnFirstImpact",
            CanDamageInstigator: true,
            TargetTypePath: "/Game/Pioneer/Items/Throwable/VolcanicRock/GETT_Throwable_VolcanicRock.GETT_Throwable_VolcanicRock_C",
            AttributeInitEffectPath: "/Game/Pioneer/Items/Throwable/VolcanicRock/GE_Init_Throwable_VolcanicRock.GE_Init_Throwable_VolcanicRock_C"),
        RadialForce: new RadialForceComponentSpec(
            ActivationTriggerName: "OnFirstImpact",
            ForceMagnitude: 1),
        Noise: new NoiseComponentSpec(
            ActivationTriggerName: "OnImpact",
            SoundTag: "AI.Audio.SoundTrap.Loud"),
        MaxBounces: 2);

    /// <summary>Extracted definition for <c>BP_WItem_CrashPad</c> (<c>DA_Item_CrashPad</c>).</summary>
    public static ImpactPushThrowableDefinition CrashPad { get; } = new(
        TechnicalName: CrashPadTechnicalName,
        WorldItemPath: "/Game/Pioneer/Items/Throwable/CrashPad/BP_WItem_CrashPad",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/CrashPad/BP_Item_CrashPad",
        SuperClassPath: "/Script/Angelscript.CrashPadGrenadeWorldItem",
        ServerTriggers:
        [
            new("OnImpact", TriggerType: 1, DelaySeconds: 0, Repeatable: false, DestroyItem: false, []),
        ],
        Damage: new DamageComponentSpec(
            ActivationTriggerName: "OnImpact",
            CanDamageInstigator: true),
        RadialForce: new RadialForceComponentSpec(
            ActivationTriggerName: "OnImpact",
            ForceMagnitude: 1),
        Noise: new NoiseComponentSpec(
            ActivationTriggerName: "OnImpact",
            SoundTag: "AI.Audio.Explosion.Small"),
        MaxChance: 1000,
        MaxLaunchVelocity: 2160,
        WorldItemToSpawn: "/Game/Pioneer/Items/Throwable/CrashPad/BP_WItem_InflatableCrashPad.BP_WItem_InflatableCrashPad_C",
        SpawnedPad: InflatableCrashPad);

    /// <summary>All extracted impact/push throwable definitions keyed by technical name.</summary>
    public static IReadOnlyDictionary<string, ImpactPushThrowableDefinition> All { get; } =
        new Dictionary<string, ImpactPushThrowableDefinition>(StringComparer.Ordinal)
        {
            [SnowballTechnicalName] = Snowball,
            [VolcanicRockTechnicalName] = VolcanicRock,
            [CrashPadTechnicalName] = CrashPad,
        };

    /// <summary>Looks up an impact/push throwable definition by its technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string technicalName, out ImpactPushThrowableDefinition? definition) =>
        All.TryGetValue(technicalName, out definition);

    /// <summary>
    /// Finds a server trigger step by name on the given definition.
    /// </summary>
    /// <param name="definition">Throwable definition to inspect.</param>
    /// <param name="triggerName">Trigger name to locate.</param>
    /// <returns>The matching trigger step, or null when absent.</returns>
    public static ImpactThrowableTriggerStep? FindTrigger(ImpactPushThrowableDefinition definition, string triggerName)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(triggerName);

        foreach (ImpactThrowableTriggerStep step in definition.ServerTriggers)
        {
            if (string.Equals(step.Name, triggerName, StringComparison.Ordinal))
            {
                return step;
            }
        }

        return null;
    }
}
