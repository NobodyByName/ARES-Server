namespace Ares.Structs.Game.World;

/// <summary>
/// Extracted persistence weather session modifier (<c>DA_Persistence_SessionMod_Weather_*</c>).
/// </summary>
public sealed record SessionModifierBatchSixPersistenceDefinition(
    string AssetName,
    string PackagePath,
    string Identifier,
    int AssetId);

/// <summary>
/// Extracted gameplay session modifier (<c>DA_SessionMod_*</c>).
/// Absent fields and unresolved import references remain <see langword="null"/>.
/// </summary>
public sealed record SessionModifierBatchSixGameplayDefinition(
    string AssetName,
    string PackagePath,
    double? Magnitude,
    double? Multiplier,
    int? RulesCount,
    int? TargetType,
    string? ModifierTypePath,
    string? PersistenceDataAssetPath,
    string? GameplayEffectTypePath);

/// <summary>
/// Catalog of 25 extracted session modifier assets (7 weather persistence + 18 gameplay modifiers)
/// sourced from <c>next-batch-session-modifiers-6.json</c>.
/// </summary>
public static class SessionModifiersBatchSixCatalog
{
    public static IReadOnlyList<SessionModifierBatchSixPersistenceDefinition> PersistenceModifiers { get; } =
    [
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_HazyDay",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_HazyDay",
            Identifier: "Online.SessionMod.Weather.HazyDay",
            AssetId: -1970794979),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_Night",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_Night",
            Identifier: "Online.SessionMod.Weather.Night.TheDam",
            AssetId: -1421547668),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_PinkSunrise",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_PinkSunrise",
            Identifier: "Online.SessionMod.Weather.PinkSunrise",
            AssetId: -11312189),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_Rainstorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_Rainstorm",
            Identifier: "Online.SessionMod.Weather.Rainstorm",
            AssetId: 1125737218),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_Thunderstorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_Thunderstorm",
            Identifier: "Online.SessionMod.Weather.Thunderstorm.TheDam",
            AssetId: -1727430127),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_WindyStorm",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_WindyStorm",
            Identifier: "Online.SessionMod.Weather.WindyStorm.TheDam",
            AssetId: -610484577),
        new(
            AssetName: "DA_Persistence_SessionMod_Weather_TheDam_WinterSnowDam_01",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_TheDam_WinterSnowDam_01",
            Identifier: "Online.SessionMod.Weather.WinterSnow.Dam",
            AssetId: 789585082),
    ];

    public static IReadOnlyList<SessionModifierBatchSixGameplayDefinition> GameplayModifiers { get; } =
    [
        new(
            AssetName: "DA_SessionMod_BleedOutRate",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_BleedOutRate",
            Magnitude: 2,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_BleedOutRate_Less",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_BleedOutRate_Less",
            Magnitude: 0.75,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_BleedOutRate_More",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_BleedOutRate_More",
            Magnitude: 5,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_CeasefireContainers",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_CeasefireContainers",
            Magnitude: null,
            Multiplier: 0.7,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_CeasefireLoot",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_CeasefireLoot",
            Magnitude: null,
            Multiplier: null,
            RulesCount: 14,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_CollisionDamage",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_CollisionDamage",
            Magnitude: 20,
            Multiplier: null,
            RulesCount: null,
            TargetType: 2,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_DamageDealt_Enemies_Less",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_DamageDealt_Enemies_Less",
            Magnitude: 0.4000000059604645,
            Multiplier: null,
            RulesCount: null,
            TargetType: 2,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_DamageDealt_Enemies_More",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_DamageDealt_Enemies_More",
            Magnitude: 2,
            Multiplier: null,
            RulesCount: null,
            TargetType: 2,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_DamageDealt_Player",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_DamageDealt_Player",
            Magnitude: 1.399999976158142,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_DamageTaken_Enemies",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_DamageTaken_Enemies",
            Magnitude: 0.5,
            Multiplier: null,
            RulesCount: null,
            TargetType: 2,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_DamageTaken_Player",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_DamageTaken_Player",
            Magnitude: 1.5,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_HealthRegen_Player",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_HealthRegen_Player",
            Magnitude: 0.20000000298023224,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_Health_Player",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_Health_Player",
            Magnitude: 1.5,
            Multiplier: null,
            RulesCount: null,
            TargetType: null,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_LootDropAmount",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount",
            Magnitude: 10,
            Multiplier: null,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_LootDropAmount_Box_Less",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount_Box_Less",
            Magnitude: 0.75,
            Multiplier: null,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_LootDropAmount_Enemy",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount_Enemy",
            Magnitude: 1.5,
            Multiplier: null,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_LootDropAmount_Enemy_Less",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount_Enemy_Less",
            Magnitude: 0.5,
            Multiplier: null,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
        new(
            AssetName: "DA_SessionMod_LootDropAmount_Enemy_More",
            PackagePath: "/Game/Pioneer/SessionModifiers/DA_SessionMod_LootDropAmount_Enemy_More",
            Magnitude: 2,
            Multiplier: null,
            RulesCount: null,
            TargetType: 3,
            ModifierTypePath: null,
            PersistenceDataAssetPath: null,
            GameplayEffectTypePath: null),
    ];

    public static IReadOnlyDictionary<string, SessionModifierBatchSixPersistenceDefinition> PersistenceByName { get; } =
        PersistenceModifiers.ToDictionary(modifier => modifier.AssetName, StringComparer.Ordinal);

    public static IReadOnlyDictionary<string, SessionModifierBatchSixGameplayDefinition> GameplayByName { get; } =
        GameplayModifiers.ToDictionary(modifier => modifier.AssetName, StringComparer.Ordinal);
}
