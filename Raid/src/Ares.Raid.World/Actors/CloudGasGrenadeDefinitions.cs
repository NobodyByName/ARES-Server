namespace Ares.Raid.World.Actors;

/// <summary>Verified gameplay effect modifier extracted from a grenade status-effect blueprint.</summary>
/// <param name="Attribute">Target attribute name (<c>Attribute</c>).</param>
/// <param name="Operation">Modifier operation name (<c>Operation</c>).</param>
/// <param name="MagnitudeKind">Magnitude calculation kind (<c>MagnitudeKind</c>).</param>
/// <param name="Coefficient">Extracted scalable-float coefficient (<c>Coefficient</c>).</param>
public sealed record CloudGasGameplayEffectModifier(
    string Attribute,
    string Operation,
    string MagnitudeKind,
    double Coefficient);

/// <summary>Verified periodic gameplay effect specification extracted from a status-effect blueprint.</summary>
/// <param name="EffectClassPath">Full blueprint effect class path (<c>EffectClass</c>).</param>
/// <param name="DurationPolicy">Duration policy string (<c>DurationPolicy</c>).</param>
/// <param name="DurationSeconds">Total effect duration in seconds (<c>Duration</c>).</param>
/// <param name="PeriodSeconds">Tick period in seconds (<c>Period</c>).</param>
/// <param name="ExecutePeriodicOnApplication">Whether the effect ticks immediately on application (<c>ExecutePeriodicOnApplication</c>).</param>
/// <param name="PeriodInhibitionPolicy">Inhibition policy string (<c>PeriodInhibitionPolicy</c>).</param>
/// <param name="Modifiers">Verified attribute modifiers (<c>Modifiers</c>).</param>
/// <param name="GrantedTags">Gameplay tags granted to the target while active (<c>GrantedTags</c>).</param>
public sealed record CloudGasGameplayEffectSpec(
    string EffectClassPath,
    string DurationPolicy,
    double DurationSeconds,
    double PeriodSeconds,
    bool ExecutePeriodicOnApplication,
    string PeriodInhibitionPolicy,
    IReadOnlyList<CloudGasGameplayEffectModifier> Modifiers,
    IReadOnlyList<string> GrantedTags);

/// <summary>
/// Verified definition of a smoke or gas cloud throwable derived solely from
/// extracted named properties in <c>cloud-gas-grenades.json</c>.
/// Properties absent from a blueprint export remain null rather than receiving guessed defaults.
/// </summary>
/// <param name="TechnicalName">Item data-asset technical name.</param>
/// <param name="ItemDataAssetPath">Item data-asset package path.</param>
/// <param name="WorldItemActorPath">World-item blueprint package path.</param>
/// <param name="ItemClassPath">Item blueprint package path.</param>
/// <param name="ItemActorClassPath">Equipped item actor blueprint package path.</param>
/// <param name="Weight">Extracted item weight (<c>Weight</c>).</param>
/// <param name="MaxStackCount">Extracted maximum stack size (<c>MaxStackCount</c>).</param>
/// <param name="ExplosionEffectAssetPath">Explosion effect data-asset package path.</param>
/// <param name="NiagaraSystemPath">Resolved Niagara system package path (<c>DefaultNiagaraSystem</c>).</param>
/// <param name="AudioSoundPath">Resolved detonation sound package path (<c>DefaultSound</c>).</param>
/// <param name="AudioFadeOutTimeSeconds">Audio fade-out duration in seconds (<c>FadeOutTime</c>).</param>
/// <param name="VisionObstructingRadius">Verified <c>VisionObstructingRadius</c> in centimetres, or null when absent.</param>
/// <param name="MaxEffectDurationSeconds">Verified <c>MaxEffectDuration</c> in seconds, or null when absent.</param>
/// <param name="AllowAttachingGoOffables">Verified <c>bAllowAttachingGoOffables</c>, or null when absent.</param>
/// <param name="MaxLaunchVelocity">Verified <c>MaxLaunchVelocity</c>, or null when absent.</param>
/// <param name="ChargeTimerDurationSeconds">Verified <c>ChargeTimerDuration</c> in seconds, or null when absent.</param>
/// <param name="GameplayEffect">Verified periodic status-effect specification, or null when absent.</param>
public sealed record CloudGasGrenadeDefinition(
    string TechnicalName,
    string ItemDataAssetPath,
    string WorldItemActorPath,
    string ItemClassPath,
    string ItemActorClassPath,
    double Weight,
    int MaxStackCount,
    string ExplosionEffectAssetPath,
    string NiagaraSystemPath,
    string AudioSoundPath,
    double AudioFadeOutTimeSeconds,
    double? VisionObstructingRadius = null,
    double? MaxEffectDurationSeconds = null,
    bool? AllowAttachingGoOffables = null,
    double? MaxLaunchVelocity = null,
    double? ChargeTimerDurationSeconds = null,
    CloudGasGameplayEffectSpec? GameplayEffect = null);

/// <summary>
/// Registry of the three extracted smoke and stamina-DoT gas throwables.
/// Only verified properties from <c>cloud-gas-grenades.json</c> are populated; absent properties remain null.
/// </summary>
public static class CloudGasGrenadeCatalog
{
    private const double Tolerance = 1e-9;

    /// <summary>Technical name for the Smoke Grenade throwable.</summary>
    public const string SmokeGrenadeTechnicalName = "DA_Item_SmokeGrenade";

    /// <summary>Technical name for the Small Smoke Grenade (Li'l Smoke Grenade) throwable.</summary>
    public const string SmokeGrenadeSmallTechnicalName = "DA_Item_Throwable_SmokeGrenade_Small";

    /// <summary>Technical name for the Stamina DoT Gas Grenade throwable.</summary>
    public const string StaminaDoTGrenadeTechnicalName = "DA_Item_Throwable_StaminaDoTGrenade";

    /// <summary>Extracted definition for <c>SmokeGrenade</c> (<c>DA_Item_SmokeGrenade</c>).</summary>
    public static CloudGasGrenadeDefinition SmokeGrenade { get; } = new(
        TechnicalName: SmokeGrenadeTechnicalName,
        ItemDataAssetPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/DA_Item_SmokeGrenade",
        WorldItemActorPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_WItem_SmokeGrenade_NEW",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_Item_SmokeGrenade",
        ItemActorClassPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade/BP_ItemActor_SmokeGrenade",
        Weight: 0.2,
        MaxStackCount: 5,
        ExplosionEffectAssetPath: "/Game/Pioneer/Effects/DataAssets/Explosions/Grenades/DA_SmokeGrenade",
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/Smoke/NS_SmokeGrenade",
        AudioSoundPath: "/Game/Pioneer/Audio/Gadgets/Grenades/SmokeGrenade/SmokeGrenade_Explosion",
        AudioFadeOutTimeSeconds: 3,
        VisionObstructingRadius: 350,
        MaxEffectDurationSeconds: 20,
        AllowAttachingGoOffables: false,
        MaxLaunchVelocity: 2160,
        ChargeTimerDurationSeconds: 3.5);

    /// <summary>Extracted definition for <c>SmokeGrenade_Small</c> (<c>DA_Item_Throwable_SmokeGrenade_Small</c>).</summary>
    public static CloudGasGrenadeDefinition SmokeGrenadeSmall { get; } = new(
        TechnicalName: SmokeGrenadeSmallTechnicalName,
        ItemDataAssetPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/DA_Item_Throwable_SmokeGrenade_Small",
        WorldItemActorPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/BP_WItem_Throwable_SmokeGrenade_Small",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/BP_Item_Throwable_SmokeGrenade_Small",
        ItemActorClassPath: "/Game/Pioneer/Items/Throwable/SmokeGrenade_Small/BP_ItemActor_Throwable_SmokeGrenade_Small",
        Weight: 0.15,
        MaxStackCount: 5,
        ExplosionEffectAssetPath: "/Game/Pioneer/Effects/DataAssets/Explosions/Grenades/DA_SmokeGrenade_Small",
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/Smoke/NS_SmokeGrenade_Small",
        AudioSoundPath: "/Game/Pioneer/Audio/Gadgets/Grenades/SmokeGrenade/SmokeGrenade_Small_Explosion",
        AudioFadeOutTimeSeconds: 4,
        MaxEffectDurationSeconds: 6);

    /// <summary>Extracted definition for <c>StaminaDoTGrenade</c> (<c>DA_Item_Throwable_StaminaDoTGrenade</c>).</summary>
    public static CloudGasGrenadeDefinition StaminaDoTGrenade { get; } = new(
        TechnicalName: StaminaDoTGrenadeTechnicalName,
        ItemDataAssetPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/DA_Item_Throwable_StaminaDoTGrenade",
        WorldItemActorPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/BP_WItem_Throwable_StaminaDoTGrenade",
        ItemClassPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/BP_Item_Throwable_StaminaDoTGrenade",
        ItemActorClassPath: "/Game/Pioneer/Items/Throwable/StaminaDoTGrenade/BP_Actor_Throwable_StaminaDoTGrenade",
        Weight: 0.2,
        MaxStackCount: 3,
        ExplosionEffectAssetPath: "/Game/Pioneer/Effects/DataAssets/Explosions/Grenades/DA_StaminaDoTGrenade",
        NiagaraSystemPath: "/Game/Pioneer/Effects/Systems/Items/Smoke/NS_StaminaGrenade",
        AudioSoundPath: "/Game/Pioneer/Audio/Gadgets/Grenades/GasGrenade/GasGrenade_Explosion",
        AudioFadeOutTimeSeconds: 3,
        GameplayEffect: new CloudGasGameplayEffectSpec(
            EffectClassPath: "/Game/Pioneer/Core/Gameplay/StatusEffects/GE_StaminaDotGrenade.GE_StaminaDotGrenade_C",
            DurationPolicy: "HasDuration",
            DurationSeconds: 1.5,
            PeriodSeconds: 0.1,
            ExecutePeriodicOnApplication: false,
            PeriodInhibitionPolicy: "NeverReset",
            Modifiers:
            [
                new CloudGasGameplayEffectModifier(
                    Attribute: "Stamina",
                    Operation: "AddBase",
                    MagnitudeKind: "ScalableFloat",
                    Coefficient: -6),
            ],
            GrantedTags:
            [
                "Status.StaminaDrain",
                "Ability.Block.Sprint",
                "Status.Gassed",
            ]));

    /// <summary>All extracted smoke and stamina-DoT gas throwable definitions keyed by technical name.</summary>
    public static IReadOnlyDictionary<string, CloudGasGrenadeDefinition> All { get; } =
        new Dictionary<string, CloudGasGrenadeDefinition>(StringComparer.Ordinal)
        {
            [SmokeGrenadeTechnicalName] = SmokeGrenade,
            [SmokeGrenadeSmallTechnicalName] = SmokeGrenadeSmall,
            [StaminaDoTGrenadeTechnicalName] = StaminaDoTGrenade,
        };

    /// <summary>Looks up a smoke or gas throwable definition by its technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">The matched definition, or null when not present.</param>
    /// <returns>True when found in <see cref="All"/>.</returns>
    public static bool TryGet(string technicalName, out CloudGasGrenadeDefinition? definition) =>
        All.TryGetValue(technicalName, out definition);

    /// <summary>Returns the number of periodic ticks executed during a single effect duration.</summary>
    /// <param name="effect">Periodic gameplay effect specification.</param>
    /// <returns>Total tick count across <see cref="CloudGasGameplayEffectSpec.DurationSeconds"/>.</returns>
    public static int ComputePeriodicTickCount(CloudGasGameplayEffectSpec effect)
    {
        ArgumentNullException.ThrowIfNull(effect);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(effect.PeriodSeconds);
        ArgumentOutOfRangeException.ThrowIfNegative(effect.DurationSeconds);

        int intervalTicks = (int)Math.Floor((effect.DurationSeconds / effect.PeriodSeconds) + Tolerance);
        return effect.ExecutePeriodicOnApplication ? intervalTicks + 1 : intervalTicks;
    }
}
