using System.Collections.Immutable;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// Verified cooked gameplay tag query extracted from an enemy data asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveTagQuery(
    int? TokenStreamVersion,
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription);

/// <summary>
/// Export in enemies batch 5 whose cooked property schema could not be decoded.
/// Decoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveUndecodedExport(
    string PackagePath,
    int ExportIndex,
    string AssetName,
    string ExportPath,
    string ClassReference,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified cooked persistence asset extracted from enemies batch 5.
/// </summary>
public sealed record EnemiesBatchFivePersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked enemy type asset extracted from <c>DA_EnemyType_Kebab_Gatling</c>.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveEnemyTypeDefinition(
    string PackagePath,
    string AssetName,
    string? EnemyTypeClassPath,
    int EnemyTypeId,
    string EnemyTag,
    int? ExcludeActorSpawnFlags,
    bool? CanFly,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int? DevelopmentAvailability,
    string PropertiesJson);

/// <summary>
/// Verified cooked attribute balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveAttributeEntry(
    string? IdentifierQueryName,
    EnemiesBatchFiveTagQuery? IdentifierQuery,
    double? Health);

/// <summary>
/// Verified cooked damage balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveDamageEntry(
    string? IdentifierQueryName,
    EnemiesBatchFiveTagQuery? IdentifierQuery,
    int? DamageType,
    double? Damage);

/// <summary>
/// Verified cooked balancing summary extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveBalancingDefinition(
    string PackagePath,
    string AssetName,
    string EntryName,
    double? PullResistance,
    ImmutableArray<EnemiesBatchFiveAttributeEntry> AttributeData,
    ImmutableArray<EnemiesBatchFiveDamageEntry> DamageData,
    int ForceDataCount,
    int ForceDataConstantsCount,
    int ForceDataGrabsCount);

/// <summary>
/// Verified cooked part-scavenge definition extracted from an enemy part-scavenge asset.
/// Unresolved quest import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFivePartScavengeEntry(
    EnemiesBatchFiveTagQuery? PartQuery,
    string? InteractionSemanticTag,
    int? PromptPositioningMethod,
    bool? UseStrictMatching,
    double? TimeToScavenge,
    int QuestImportCount,
    ImmutableArray<string?> Quests);

/// <summary>
/// Verified cooked part-scavenge setup asset extracted from enemies batch 5.
/// </summary>
public sealed record EnemiesBatchFivePartScavengeDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<EnemiesBatchFivePartScavengeEntry> Definitions);

/// <summary>
/// Verified cooked dismemberment rule extracted from <c>DA_Kebab_DismembermentSetup</c>.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveDismembermentRule(
    double? ProbabilityOfBreakingOff,
    bool? StayAttachedEvenIfDirectlyDestroyed,
    EnemiesBatchFiveTagQuery? PartQuery,
    double? StaggeredIndirectDestructionProbability,
    double? StaggeredIndirectDestructionMinSeconds,
    double? StaggeredIndirectDestructionMaxSeconds);

/// <summary>
/// Verified cooked UI enemy metadata item sub-export extracted from enemies batch 5.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchFiveUiEnemyMetaDataItem(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? EnemyIcon,
    string? EnemyImagePath,
    string? EnemyNameTableNamespace,
    string? EnemyNameKey);

/// <summary>
/// Verified cooked capability utility container extracted from enemies batch 5.
/// </summary>
public sealed record EnemiesBatchFiveCapabilityUtilityDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Utilities);

/// <summary>
/// Decoded <c>BT_*</c> utility sub-export in enemies batch 5 with verbatim <c>PropertiesJson</c>.
/// </summary>
public sealed record EnemiesBatchFiveUtilitySubExport(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassReference,
    int SerialSize,
    string PropertiesJson);

/// <summary>
/// Extracted catalog for <c>next-batch-enemies-5.json</c> (25 packages / 81 exports).
/// 50 exports decoded as <c>complete</c>; 31 exports remain undecoded with <see langword="null"/> properties.
/// </summary>
public static class EnemiesBatchFiveCatalog
{
    /// <summary>Total number of packages in <c>next-batch-enemies-5.json</c>.</summary>
    public const int PackageCount = 25;

    /// <summary>Total number of exports across all 25 packages.</summary>
    public const int ExportCount = 81;

    /// <summary>Total number of exports with <c>schemaStatus == "complete"</c>.</summary>
    public const int CompleteExportCount = 50;

    /// <summary>The 31 exports whose cooked schema could not be decoded; properties remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchFiveUndecodedExport> UndecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchFiveUndecodedExport>(
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_EnemyMetaData_HeavyDroneMissile", 1, "DA_EnemyMetaData_HeavyDroneMissile", "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_EnemyMetaData_HeavyDroneMissile.DA_EnemyMetaData_HeavyDroneMissile", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_HeavyDroneMissile_AI", 0, "DA_HeavyDroneMissile_AI", "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_HeavyDroneMissile_AI.DA_HeavyDroneMissile_AI", "ScriptImport:343d54ddd7b7f600", 298, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 5, "DA_Hunt_Idle_Utility_HeavyDrone", "/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone.DA_Hunt_Idle_Utility_HeavyDrone", "ScriptImport:2cf423ce572b447e", 103, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DA_HeavyDrone_Alert_Utility", 3, "DA_HeavyDrone_Alert_Utility", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DA_HeavyDrone_Alert_Utility.DA_HeavyDrone_Alert_Utility", "ScriptImport:2cf423ce572b447e", 98, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 0, "DA_HeavyDronePerception", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception", "ScriptImport:1bedae640eb52277", 202, "error: No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Damage_0", "ScriptImport:3f54c879f5c660a2", 16, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Hearing_0", "ScriptImport:6a06c6738567bd5", 14, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 3, "EmbarkAISenseConfig_Network_1", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Network_1", "ScriptImport:3948126331ecd759", 10, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Network", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 4, "EmbarkAISenseConfig_Sight_0", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Sight_0", "ScriptImport:c1f27c8812a2f33", 43, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 5, "EmbarkAISenseConfig_Sight_1", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Sight_1", "ScriptImport:c1f27c8812a2f33", 53, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 6, "EmbarkAISenseConfig_Sight_2", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Sight_2", "ScriptImport:c1f27c8812a2f33", 45, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception", 7, "EmbarkAISenseConfig_Touch_0", "/Game/Pioneer/Enemies/HeavyDrone/Shared/DataAssets/DA_HeavyDronePerception.DA_HeavyDronePerception:EmbarkAISenseConfig_Touch_0", "ScriptImport:1ef4b5596b3d0735", 10, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_AITemplate_Kebab_Gatling", 0, "DA_AITemplate_Kebab_Gatling", "/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_AITemplate_Kebab_Gatling.DA_AITemplate_Kebab_Gatling", "ScriptImport:343d54ddd7b7f600", 93, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 0, "DA_Kebab_Perception", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception", "ScriptImport:1bedae640eb52277", 194, "error: No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Damage_0", "ScriptImport:3f54c879f5c660a2", 22, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Hearing_0", "ScriptImport:6a06c6738567bd5", 15, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 3, "EmbarkAISenseConfig_Network_1", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Network_1", "ScriptImport:3948126331ecd759", 16, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Network", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 4, "EmbarkAISenseConfig_Sight_0", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Sight_0", "ScriptImport:c1f27c8812a2f33", 49, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 5, "EmbarkAISenseConfig_Sight_1", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Sight_1", "ScriptImport:c1f27c8812a2f33", 49, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception", 6, "EmbarkAISenseConfig_Touch_0", "/Game/Pioneer/Enemies/Kebab/Shared/DataAssets/DA_Kebab_Perception.DA_Kebab_Perception:EmbarkAISenseConfig_Touch_0", "ScriptImport:1ef4b5596b3d0735", 10, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_EnemyMetaData_LightDrone_02", 1, "DA_EnemyMetaData_LightDrone_02", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_EnemyMetaData_LightDrone_02.DA_EnemyMetaData_LightDrone_02", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_AI", 0, "DA_LightDrone_02_AI", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_AI.DA_LightDrone_02_AI", "ScriptImport:343d54ddd7b7f600", 2467, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 0, "DA_LightDrone_02_Perception", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception", "ScriptImport:1bedae640eb52277", 205, "error: No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Damage_0", "ScriptImport:3f54c879f5c660a2", 22, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Hearing_0", "ScriptImport:6a06c6738567bd5", 19, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 3, "EmbarkAISenseConfig_Network_1", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Network_1", "ScriptImport:3948126331ecd759", 16, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Network", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 4, "EmbarkAISenseConfig_Sight_0", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Sight_0", "ScriptImport:c1f27c8812a2f33", 55, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 5, "EmbarkAISenseConfig_Sight_3", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Sight_3", "ScriptImport:c1f27c8812a2f33", 55, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 6, "EmbarkAISenseConfig_Sight_4", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Sight_4", "ScriptImport:c1f27c8812a2f33", 53, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception", 7, "EmbarkAISenseConfig_Touch_0", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_LightDrone_02_Perception.DA_LightDrone_02_Perception:EmbarkAISenseConfig_Touch_0", "ScriptImport:1ef4b5596b3d0735", 10, "error: No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchFiveUndecodedExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 16, "DA_Lightdrone_02_Guard_Utility", "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility.DA_Lightdrone_02_Guard_Utility", "ScriptImport:2cf423ce572b447e", 197, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null));

    /// <summary>Verified enemy persistence definitions from batch 5.</summary>
    public static ImmutableArray<EnemiesBatchFivePersistenceDefinition> PersistenceDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchFivePersistenceDefinition>(
            new EnemiesBatchFivePersistenceDefinition("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_Persistence_Enemy_HeavyDroneMissile", "DA_Persistence_Enemy_HeavyDroneMissile", "Online.Enemy.HeavyDroneMissile", 903845622),
            new EnemiesBatchFivePersistenceDefinition("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Persistence_Enemy_Kebab_Gatling", "DA_Persistence_Enemy_Kebab_Gatling", "Online.Enemy.Kebab.Gatling", 1895600671));

    /// <summary>Verified enemy type definitions from batch 5; unresolved object imports remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchFiveEnemyTypeDefinition> EnemyTypeDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchFiveEnemyTypeDefinition>(
            new EnemiesBatchFiveEnemyTypeDefinition("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_EnemyType_Kebab_Gatling", "DA_EnemyType_Kebab_Gatling", "/Game/Pioneer/Enemies/Kebab/Gatling/C_Kebab_Gatling.C_Kebab_Gatling_C", 1895600671, "Enemy.Kebab.Gatling", 3, false, null, ImmutableArray.Create("Online.Release.2.0"), 2, "{\"EnemyTypeClass\":{\"PackageName\":\"/Game/Pioneer/Enemies/Kebab/Gatling/C_Kebab_Gatling\",\"AssetName\":\"C_Kebab_Gatling_C\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Enemies/Kebab/Gatling/C_Kebab_Gatling.C_Kebab_Gatling_C\"},\"EnemyTypeId\":1895600671,\"EnemyTag\":{\"TagName\":\"Enemy.Kebab.Gatling\"},\"ExcludeActorSpawnFlags\":3,\"bCanFly\":false,\"PersistenceDataAsset\":{\"Value\":-7,\"IsNull\":false},\"Tags\":[\"Online.Release.2.0\"],\"DevelopmentAvailability\":2}"));

    /// <summary>Verified enemy balancing definitions from batch 5.</summary>
    public static ImmutableArray<EnemiesBatchFiveBalancingDefinition> BalancingDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchFiveBalancingDefinition>(
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_Balancing_C_HeavyDrone_Missile",
                "DA_Balancing_C_HeavyDrone_Missile",
                "C_HeavyDrone_Missile",
                3,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1100),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 12),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Medium", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Medium"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Medium )"), 24),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 96),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 345),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon.Missile", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Missile"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 2000),
                    new EnemiesBatchFiveAttributeEntry("[Part.Decorator.Group.Indestructible] [Part.Decorator.ID.Weapon.Missile] ", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible", "Part.Decorator.ID.Weapon.Missile"), ImmutableArray.Create(0, 1, 5, 2, 2, 1, 0, 3, 1, 1), "", " ALL(  ALL( Part.Decorator.Group.Indestructible ),\n  NONE( Part.Decorator.ID.Weapon.Missile ) )"), 2000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Critical", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Critical"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Critical )"), 2600)),
                ImmutableArray.Create<EnemiesBatchFiveDamageEntry>(
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Weapon.Missile", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Missile"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1, 90)),
                2,
                2,
                2),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_Balancing_C_HeavyDrone_MissileTut",
                "DA_Balancing_C_HeavyDrone_MissileTut",
                "C_HeavyDrone_MissileTut",
                3,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 600),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 450),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Medium", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Medium"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 675),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1170),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 300),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon.Missile", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Missile"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 2250),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon.Cannon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Cannon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 2250),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Eye", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Eye"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 640),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 600),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Indestructible", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 10000)),
                ImmutableArray.Create<EnemiesBatchFiveDamageEntry>(
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Weapon.Missile", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Missile"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 35),
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Weapon.Cannon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Cannon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 35)),
                2,
                2,
                1),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/Hunter/Hunter/DataAssets/DA_Balancing_C_Hunter",
                "DA_Balancing_C_Hunter",
                "C_Hunter",
                null,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Frame )"), 200),
                    new EnemiesBatchFiveAttributeEntry("", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 3, 1, 0), "Not Frame", " NONE( Part.Decorator.ID.Frame )"), 50)),
                ImmutableArray<EnemiesBatchFiveDamageEntry>.Empty,
                0,
                0,
                0),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Balancing_C_Kebab_Gatling",
                "DA_Balancing_C_Kebab_Gatling",
                "C_Kebab_Gatling",
                null,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Frame", " ANY( Part.Decorator.ID.Frame )"), 900),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Joint", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Joint"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Joint", " ANY( Part.Decorator.ID.Joint )"), 480),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Core", " ANY( Part.Decorator.ID.Core )"), 800),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon.GatlingGun", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.GatlingGun"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Weapon.GatlingGun", " ANY( Part.Decorator.ID.Weapon.GatlingGun )"), 242),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor )"), 50),
                    new EnemiesBatchFiveAttributeEntry("[Part.Decorator.ID.DummyRoot] [Part.Decorator.Group.Indestructible] ", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.DummyRoot", "Part.Decorator.Group.Indestructible"), ImmutableArray.Create(0, 1, 1, 2, 0, 1), "", " ANY( Part.Decorator.ID.DummyRoot,\n Part.Decorator.Group.Indestructible )"), 9999)),
                ImmutableArray.Create<EnemiesBatchFiveDamageEntry>(
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Segment", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Segment"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Segment )"), 0, 1.7)),
                0,
                0,
                0),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/Kebab/Missile/DataAssets/DA_Balancing_C_Kebab_Missile",
                "DA_Balancing_C_Kebab_Missile",
                "C_Kebab_Missile",
                null,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Frame", " ANY( Part.Decorator.ID.Frame )"), 600),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Joint", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Joint"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Joint", " ANY( Part.Decorator.ID.Joint )"), 250),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Head", " ANY( Part.Decorator.ID.Head )"), 2000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Core", " ANY( Part.Decorator.ID.Core )"), 2000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 1, 1, 0), "Part.Decorator.ID.Weapon.GatlingGun", " ANY( Part.Decorator.ID.Weapon )"), 125),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor )"), 150)),
                ImmutableArray<EnemiesBatchFiveDamageEntry>.Empty,
                0,
                0,
                0),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/LightDrone/Training/DA_Balancing_C_LightDrone_02_MLTraining",
                "DA_Balancing_C_LightDrone_02_MLTraining",
                "C_LightDrone_02_MLTraining",
                1,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 10),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Explosive", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Explosive"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 110),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 30),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Weakpoint", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Weakpoint"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1300),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Critical", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Critical"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Critical )"), 1300),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Head )"), 1000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor )"), 100),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.HealthGroup.Base", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.Base"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.Base )"), 1000)),
                ImmutableArray.Create<EnemiesBatchFiveDamageEntry>(
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Weapon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 2.5),
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.Group.Explosive", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Explosive"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 30)),
                2,
                2,
                1),
            new EnemiesBatchFiveBalancingDefinition(
                "/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Balancing_C_LightDrone_02",
                "DA_Balancing_C_LightDrone_02",
                "C_LightDrone_02",
                1,
                ImmutableArray.Create<EnemiesBatchFiveAttributeEntry>(
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 10),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Weapon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Explosive", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Explosive"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 110),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 30),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Weakpoint", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Weakpoint"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1300),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.Group.Critical", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Critical"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Critical )"), 1300),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Head )"), 1000),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.ID.Armor", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor )"), 100),
                    new EnemiesBatchFiveAttributeEntry("Part.Decorator.HealthGroup.Base", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.Base"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.Base )"), 1000)),
                ImmutableArray.Create<EnemiesBatchFiveDamageEntry>(
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.ID.Weapon", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 2.5),
                    new EnemiesBatchFiveDamageEntry("Part.Decorator.Group.Explosive", new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Explosive"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 30)),
                2,
                2,
                1));

    /// <summary>Verified enemy part-scavenge setup definitions from batch 5.</summary>
    public static ImmutableArray<EnemiesBatchFivePartScavengeDefinition> PartScavengeDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchFivePartScavengeDefinition>(
            new EnemiesBatchFivePartScavengeDefinition(
                "/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_PartScavengeSetup_HeavyDrone",
                "DA_PartScavengeSetup_HeavyDrone",
                ImmutableArray.Create<EnemiesBatchFivePartScavengeEntry>(
                    new EnemiesBatchFivePartScavengeEntry(new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "Frame", " ALL( Part.Decorator.ID.Frame )"), "Interaction.Semantic.LootContainer.Arc", 8, false, 2, 2, ImmutableArray.Create<string?>(null, null)),
                    new EnemiesBatchFivePartScavengeEntry(new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "Thruster", " ALL( Part.Decorator.ID.Thruster )"), "Interaction.Semantic.LootContainer.Arc", 8, true, 0.2, 2, ImmutableArray.Create<string?>(null, null)))),
            new EnemiesBatchFivePartScavengeDefinition(
                "/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_PartScavengeSetup_Kebab_Gatling",
                "DA_PartScavengeSetup_Kebab_Gatling",
                ImmutableArray.Create<EnemiesBatchFivePartScavengeEntry>(
                    new EnemiesBatchFivePartScavengeEntry(new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "Head", " ALL( Part.Decorator.ID.Head )"), "Interaction.Semantic.LootContainer.Arc", 4, false, 2, 2, ImmutableArray.Create<string?>(null, null)),
                    new EnemiesBatchFivePartScavengeEntry(new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Joint"), ImmutableArray.Create(0, 1, 2, 1, 0), "Turrets", " ALL( Part.Decorator.ID.Joint )"), "Interaction.Semantic.LootContainer.Arc", 4, true, 2, 2, ImmutableArray.Create<string?>(null, null)))));

    /// <summary>Package path for <c>DA_Kebab_DismembermentSetup</c>.</summary>
    public const string DismembermentPackagePath = "/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_DismembermentSetup";

    /// <summary>Verified default dismemberment rule from <c>DA_Kebab_DismembermentSetup</c>.</summary>
    public static EnemiesBatchFiveDismembermentRule DefaultDismembermentRule { get; } =
        new(1, null, null, 0, null, null);

    /// <summary>Verified dismemberment rules from <c>DA_Kebab_DismembermentSetup</c>.</summary>
    public static ImmutableArray<EnemiesBatchFiveDismembermentRule> DismembermentRules { get; } =
        ImmutableArray.Create<EnemiesBatchFiveDismembermentRule>(
            new EnemiesBatchFiveDismembermentRule(1, false, new EnemiesBatchFiveTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Joint"), ImmutableArray.Create(0, 1, 2, 1, 0), "Turrets", " ALL( Part.Decorator.ID.Joint )"), 0, 0.2, 1));

    /// <summary>Verified UI enemy metadata item sub-exports from batch 5; unresolved imports remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchFiveUiEnemyMetaDataItem> UiEnemyMetaDataItems { get; } =
        ImmutableArray.Create<EnemiesBatchFiveUiEnemyMetaDataItem>(
            new EnemiesBatchFiveUiEnemyMetaDataItem("/Game/Pioneer/Enemies/HeavyDrone/HeavyDroneMissile/DataAssets/DA_EnemyMetaData_HeavyDroneMissile", "UIEnemyMetaDataItem_40", null, null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Rocketeer.T_UI_ARC_Rocketeer", "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy", "ID_ENEMY_ROCKETEER_NAME"),
            new EnemiesBatchFiveUiEnemyMetaDataItem("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_EnemyMetaData_LightDrone_02", "UIEnemyMetaDataItem_14", null, null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Wasp.T_UI_ARC_Wasp", "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy", "ID_ENEMY_WASP_NAME"));

    /// <summary>Verified capability utility containers from batch 5.</summary>
    public static ImmutableArray<EnemiesBatchFiveCapabilityUtilityDefinition> CapabilityUtilities { get; } =
        ImmutableArray.Create<EnemiesBatchFiveCapabilityUtilityDefinition>(
            new EnemiesBatchFiveCapabilityUtilityDefinition("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", "DA_Kebab_Gatling_CapabilityUtility", ImmutableArray.Create("[Primary, Ares.GameDataExtract.Properties.PropertyBag]", "[Secondary, Ares.GameDataExtract.Properties.PropertyBag]", "[Tertiary, Ares.GameDataExtract.Properties.PropertyBag]", "[Emerge, Ares.GameDataExtract.Properties.PropertyBag]")));

    /// <summary>Decoded <c>BT_*</c> utility sub-exports from batch 5 with verbatim <c>PropertiesJson</c>.</summary>
    public static ImmutableArray<EnemiesBatchFiveUtilitySubExport> UtilitySubExports { get; } =
        ImmutableArray.Create<EnemiesBatchFiveUtilitySubExport>(
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 0, "BT_AlertnessStateTimeUtility_0", "ScriptImport:29c3e689bfdff1b8", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":115,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":120,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 1, "BT_AlertnessStateTimeUtility_1", "ScriptImport:29c3e689bfdff1b8", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":115,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":120,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 2, "BT_CurrentHpaNavigationSpaceUtility_0", "ScriptImport:1424be4c98560a8e", 6, "{}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 3, "BT_UtilityOutdooriness_0", "ScriptImport:3004ce37dc894ef", 68, "{\"OutdoorinessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.6,\"Value\":0.1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/Behavior/DA_Hunt_Idle_Utility_HeavyDrone", 4, "BT_UtilityOutdooriness_1", "ScriptImport:3004ce37dc894ef", 68, "{\"OutdoorinessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0.6,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.7,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DA_HeavyDrone_Alert_Utility", 0, "BT_AlertnessUtility_0", "ScriptImport:2bacd4296e0051a8", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.1,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.2,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DA_HeavyDrone_Alert_Utility", 1, "BT_AlertnessUtility_1", "ScriptImport:2bacd4296e0051a8", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.2,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":0.5,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/HeavyDrone/Shared/DA_HeavyDrone_Alert_Utility", 2, "BT_AlertnessUtility_2", "ScriptImport:2bacd4296e0051a8", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.5,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":10,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 0, "BT_AlertnessStateTimeUtility_0", "ScriptImport:29c3e689bfdff1b8", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":1.9,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":2,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 1, "BT_AlertnessStateTimeUtility_1", "ScriptImport:29c3e689bfdff1b8", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":1.9,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":2,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 2, "BT_AlertnessStateTimeUtility_4", "ScriptImport:29c3e689bfdff1b8", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":1.9,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":2,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 3, "BT_AlertnessUtility_1", "ScriptImport:2bacd4296e0051a8", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0.2630294,\"LeaveTangent\":3.35717},{\"Time\":0.18632028,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":-2.4648213}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 4, "BT_AssignedTargetAngleUtility_0", "ScriptImport:312b9036976128a3", 89, "{\"AngleToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Tertiary\"},\"RequiredTimeSinceSensed\":1,\"bIgnoreZAxis\":true}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 5, "BT_AssignedTargetAngleUtility_2", "ScriptImport:312b9036976128a3", 89, "{\"AngleToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Secondary\"},\"RequiredTimeSinceSensed\":1,\"bIgnoreZAxis\":true}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 6, "BT_AssignedTargetAngleUtility_3", "ScriptImport:312b9036976128a3", 89, "{\"AngleToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Primary\"},\"RequiredTimeSinceSensed\":1,\"bIgnoreZAxis\":true}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 7, "BT_IsDyingUtility_0", "ScriptImport:fb3fdb80f4b4950", 11, "{\"DyingUtility\":0,\"NotDyingUtility\":1}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 8, "BT_IsDyingUtility_1", "ScriptImport:fb3fdb80f4b4950", 11, "{\"DyingUtility\":0,\"NotDyingUtility\":1}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/Kebab/Gatling/DataAssets/DA_Kebab_Gatling_CapabilityUtility", 9, "BT_IsDyingUtility_2", "ScriptImport:fb3fdb80f4b4950", 11, "{\"DyingUtility\":0,\"NotDyingUtility\":1}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 0, "BT_AlertnessStateTimeUtility_1", "ScriptImport:29c3e689bfdff1b8", 10, "{\"TimeSinceEntered\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 1, "BT_AlertnessStateTimeUtility_2", "ScriptImport:29c3e689bfdff1b8", 10, "{\"TimeSinceEntered\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 2, "BT_AlertnessUtility_0", "ScriptImport:2bacd4296e0051a8", 96, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.7,\"Value\":1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":-1,\"LeaveTangent\":-1},{\"Time\":1,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"SpecificSense\":2}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 3, "BT_AlertnessUtility_1", "ScriptImport:2bacd4296e0051a8", 96, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.7,\"Value\":1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":-1,\"LeaveTangent\":-1},{\"Time\":1,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"SpecificSense\":2}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 4, "BT_CapabilityUtility_1", "ScriptImport:a955a8b721a7bbb", 19, "{\"bHasUtilityWhileActive\":true,\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Primary\"}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 5, "BT_CapabilityUtility_2", "ScriptImport:a955a8b721a7bbb", 19, "{\"bHasUtilityWhileActive\":true,\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Primary\"}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 6, "BT_ClearShotUtility_0", "ScriptImport:3cfa7e1e96e6b17e", 95, "{\"ClearShotToUtilityCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.15,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":2.4881027,\"LeaveTangent\":2.4881039},{\"Time\":0.9,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 7, "BT_HomeAreaDistanceUtility_0", "ScriptImport:2984c560326ccae0", 68, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0.4,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1000,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 8, "BT_HomeAreaDistanceUtility_2", "ScriptImport:2984c560326ccae0", 68, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0.4,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1000,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 9, "BT_PlayerOnTopUtility_0", "ScriptImport:1c7501a554cb3093", 130, "{\"TimeSpentOnTop\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":120,\"Value\":1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"AbsoluteDamageFromPlayerOnTop\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":20,\"Value\":1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 10, "BT_PositionImprovementUtility_2", "ScriptImport:3b0d548dbed3fed0", 184, "{\"PreferredRangeCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0.1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":1000,\"Value\":0.4,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":2000,\"Value\":0.4,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":3000,\"Value\":0.2,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"DistanceToQuerierCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0,\"Value\":0.4,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":3000,\"Value\":0.1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 11, "BT_TargetAngleUtility_0", "ScriptImport:1fc8b1406f402af6", 95, "{\"AngleToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":0.75,\"Value\":0.1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":0.9330348,\"Value\":0.727944,\"Interpolation\":\"Cubic\",\"ArriveTangent\":12.426957,\"LeaveTangent\":12.427048},{\"Time\":1,\"Value\":1,\"Interpolation\":\"Cubic\",\"ArriveTangent\":0,\"LeaveTangent\":8.353954}]}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 12, "BT_TargetDistanceToHomeAreaUtility_0", "ScriptImport:3711bc57f71b95c8", 10, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 13, "BT_TargetDistanceToHomeAreaUtility_1", "ScriptImport:3711bc57f71b95c8", 10, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 14, "BT_TargetDistanceUtility_1", "ScriptImport:3044369fe34d04a", 69, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":500,\"Value\":0.2,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":600,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}},\"bUse2D\":true}"),
            new EnemiesBatchFiveUtilitySubExport("/Game/Pioneer/Enemies/LightDrone/Wasp/DA_Lightdrone_02_Guard_Utility", 15, "BT_TimeSinceExecuted_1", "ScriptImport:1a7be32a1dff635e", 95, "{\"ExpirationUtility\":{\"EditorCurveData\":{\"Keys\":[{\"Time\":9.573065E-06,\"Value\":0,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":3.4685636,\"Value\":0.21359766,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0},{\"Time\":4,\"Value\":1,\"Interpolation\":\"Linear\",\"ArriveTangent\":0,\"LeaveTangent\":0}]}}}"));
}
