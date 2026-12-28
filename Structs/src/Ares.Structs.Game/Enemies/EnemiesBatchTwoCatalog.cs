using System.Collections.Immutable;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// Verified cooked gameplay tag query extracted from an enemy data asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoTagQuery(
    int? TokenStreamVersion,
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription);

/// <summary>
/// Export in enemies batch 2 whose cooked property schema could not be decoded.
/// Decoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoUndecodedExport(
    string PackagePath,
    int ExportIndex,
    string AssetName,
    string ExportPath,
    string ClassReference,
    int SerialSize,
    string SchemaStatus,
    string? Properties);

/// <summary>
/// Verified cooked persistence asset extracted from enemies batch 2.
/// </summary>
public sealed record EnemiesBatchTwoPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked attribute balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoAttributeEntry(
    string? IdentifierQueryName,
    EnemiesBatchTwoTagQuery? IdentifierQuery,
    double? Health);

/// <summary>
/// Verified cooked damage balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoDamageEntry(
    string? IdentifierQueryName,
    EnemiesBatchTwoTagQuery? IdentifierQuery,
    int? DamageType,
    double? Damage);

/// <summary>
/// Verified cooked balancing summary extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoBalancingDefinition(
    string PackagePath,
    string AssetName,
    string EntryName,
    double? PullResistance,
    ImmutableArray<EnemiesBatchTwoAttributeEntry> AttributeData,
    ImmutableArray<EnemiesBatchTwoDamageEntry> DamageData,
    int ForceDataCount,
    int ForceDataConstantsCount,
    int ForceDataGrabsCount);

/// <summary>
/// Verified cooked part-scavenge definition extracted from an enemy part-scavenge asset.
/// Unresolved quest import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoPartScavengeEntry(
    EnemiesBatchTwoTagQuery? PartQuery,
    string? InteractionSemanticTag,
    int? PromptPositioningMethod,
    bool? UseStrictMatching,
    double? TimeToScavenge,
    int QuestImportCount,
    ImmutableArray<string?> Quests);

/// <summary>
/// Verified cooked part-scavenge setup asset extracted from enemies batch 2.
/// </summary>
public sealed record EnemiesBatchTwoPartScavengeDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<EnemiesBatchTwoPartScavengeEntry> Definitions);

/// <summary>
/// Verified cooked dismemberment rule extracted from <c>DA_EliteDrone_Dismemberment</c>.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoDismembermentRule(
    double? ProbabilityOfBreakingOff,
    bool? StayAttachedEvenIfDirectlyDestroyed,
    EnemiesBatchTwoTagQuery? PartQuery,
    double? StaggeredIndirectDestructionProbability,
    double? StaggeredIndirectDestructionMinSeconds,
    double? StaggeredIndirectDestructionMaxSeconds);

/// <summary>
/// Verified cooked effect asset extracted from enemies batch 2.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoEffectDefinition(
    string PackagePath,
    string AssetName,
    bool? NiagaraAttachToComponent,
    bool? AudioAttachToComponent,
    double? AudioFadeOutTime);

/// <summary>
/// Verified cooked UI enemy metadata item sub-export extracted from enemies batch 2.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoUiEnemyMetaDataItem(
    string PackagePath,
    string ExportName,
    string? PersistenceDataAsset,
    string? EnemyIcon,
    string? EnemyImagePath,
    string? EnemyNameTableNamespace,
    string? EnemyNameKey);

/// <summary>
/// Verified cooked capability utility container extracted from enemies batch 2.
/// </summary>
public sealed record EnemiesBatchTwoCapabilityUtilityDefinition(
    string PackagePath,
    string AssetName,
    ImmutableArray<string> Utilities);

/// <summary>
/// Metadata summary for a decoded <c>BT_*</c> or utility sub-export in enemies batch 2.
/// Absent optional fields and unresolved curve/object references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchTwoUtilitySubExport(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassReference,
    int SerialSize,
    ImmutableArray<string> PropertyKeys);

/// <summary>
/// Extracted catalog for <c>next-batch-enemies-2.json</c> (25 packages / 98 exports).
/// 87 exports decoded as <c>complete</c>; 11 exports remain undecoded with <see langword="null"/> properties.
/// </summary>
public static class EnemiesBatchTwoCatalog
{
    /// <summary>Total number of packages in <c>next-batch-enemies-2.json</c>.</summary>
    public const int PackageCount = 25;

    /// <summary>Total number of exports across all 25 packages.</summary>
    public const int ExportCount = 98;

    /// <summary>Total number of exports with <c>schemaStatus == "complete"</c>.</summary>
    public const int CompleteExportCount = 87;

    /// <summary>The 11 exports whose cooked schema could not be decoded; properties remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchTwoUndecodedExport> UndecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchTwoUndecodedExport>(
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_AITemplate", 0, "DA_Courier_AITemplate", "/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_AITemplate.DA_Courier_AITemplate", "ScriptImport:343d54ddd7b7f600", 472, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 9, "DA_Courier_Utility", "/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility.DA_Courier_Utility", "ScriptImport:2cf423ce572b447e", 150, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 10, "DA_Courier_Utility_Combat", "/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat.DA_Courier_Utility_Combat", "ScriptImport:2cf423ce572b447e", 151, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 5, "DA_Courier_Utility_Shared", "/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared.DA_Courier_Utility_Shared", "ScriptImport:2cf423ce572b447e", 56, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 11, "DA_EliteDrone_Flamethrower_Utility", "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility.DA_EliteDrone_Flamethrower_Utility", "ScriptImport:2cf423ce572b447e", 209, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EliteDrone_Flamethrower_AI", 0, "DA_EliteDrone_Flamethrower_AI", "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EliteDrone_Flamethrower_AI.DA_EliteDrone_Flamethrower_AI", "ScriptImport:343d54ddd7b7f600", 983, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EnemyMetaData_EliteDrone_Flamethrower", 1, "DA_EnemyMetaData_EliteDrone_Flamethrower", "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EnemyMetaData_EliteDrone_Flamethrower.DA_EnemyMetaData_EliteDrone_Flamethrower", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_EnemyMetaData_LightDroneElite", 1, "DA_EnemyMetaData_LightDroneElite", "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_EnemyMetaData_LightDroneElite.DA_EnemyMetaData_LightDroneElite", "ScriptImport:2b79c39079edd6b7", 14, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 9, "DA_Hornet_Hunt_Utility", "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility.DA_Hornet_Hunt_Utility", "ScriptImport:2cf423ce572b447e", 119, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 20, "DA_Hornet_Utility", "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility.DA_Hornet_Utility", "ScriptImport:2cf423ce572b447e", 210, "error: No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchTwoUndecodedExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_LightDroneEliteAI", 0, "DA_LightDroneEliteAI", "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_LightDroneEliteAI.DA_LightDroneEliteAI", "ScriptImport:343d54ddd7b7f600", 1098, "error: No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null));

    /// <summary>Verified enemy persistence definitions from batch 2.</summary>
    public static ImmutableArray<EnemiesBatchTwoPersistenceDefinition> PersistenceDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchTwoPersistenceDefinition>(
            new EnemiesBatchTwoPersistenceDefinition("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Persistence_Enemy_Courier", "DA_Persistence_Enemy_Courier", "Online.Enemy.Courier", -1056665933),
            new EnemiesBatchTwoPersistenceDefinition("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EliteDrone_Flamethrower_Persistence", "DA_EliteDrone_Flamethrower_Persistence", "Online.Enemy.EliteDrone.FlameThrower", -1524715377),
            new EnemiesBatchTwoPersistenceDefinition("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Persistence_Enemy_LightDroneElite", "DA_Persistence_Enemy_LightDroneElite", "Online.Enemy.LightDroneElite", 664422097));

    /// <summary>Verified enemy balancing definitions from batch 2.</summary>
    public static ImmutableArray<EnemiesBatchTwoBalancingDefinition> BalancingDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchTwoBalancingDefinition>(
            new EnemiesBatchTwoBalancingDefinition(
                "/Game/Pioneer/Enemies/ChonkMortar/ChonkPlatform/Training/DA_Balancing_C_ChonkPlatform_Mortar_Training",
                "DA_Balancing_C_ChonkPlatform_Mortar_Training",
                "C_ChonkPlatform_Mortar_Training",
                null,
                ImmutableArray.Create<EnemiesBatchTwoAttributeEntry>(
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1870),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.Group.Weakpoint", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Weakpoint"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Weakpoint )"), 450),
                    new EnemiesBatchTwoAttributeEntry("[Part.Decorator.ID.Leg] [Part.Decorator.Group.Relative.Upper] ", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Leg", "Part.Decorator.Group.Relative.Upper"), ImmutableArray.Create(0, 1, 2, 2, 0, 1), "", " ALL( Part.Decorator.ID.Leg,\n Part.Decorator.Group.Relative.Upper )"), 280),
                    new EnemiesBatchTwoAttributeEntry("[Part.Decorator.ID.Leg] [Part.Decorator.Group.Relative.Lower] ", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Leg", "Part.Decorator.Group.Relative.Lower"), ImmutableArray.Create(0, 1, 2, 2, 0, 1), "", " ALL( Part.Decorator.ID.Leg,\n Part.Decorator.Group.Relative.Lower )"), 180),
                    new EnemiesBatchTwoAttributeEntry("[Part.Decorator.ID.Armor.Heavy] [Part.Decorator.HealthGroup.SubParts.01] ", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy", "Part.Decorator.HealthGroup.SubParts.01"), ImmutableArray.Create(0, 1, 5, 2, 2, 1, 0, 3, 1, 1), "", " ALL(  ALL( Part.Decorator.ID.Armor.Heavy ),\n  NONE( Part.Decorator.HealthGroup.SubParts.01 ) )"), 500),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Medium", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Medium"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 48),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Head )"), 10000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Turret", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Turret"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Turret )"), 10000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Arm.Front", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Arm.Front"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Arm.Front )"), 10000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Joint", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Joint"), ImmutableArray.Create(0, 1, 1, 1, 0), "", " ANY( Part.Decorator.ID.Joint )"), 180),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.HealthGroup.Base", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.Base"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.Base )"), 250),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.HeadPivot", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.HeadPivot"), ImmutableArray.Create(0, 1, 1, 1, 0), "", " ANY( Part.Decorator.ID.HeadPivot )"), 10000000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Core )"), 5000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.HealthGroup.SubParts.01", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.SubParts.01"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.SubParts.01 )"), 10000)),
                ImmutableArray.Create<EnemiesBatchTwoDamageEntry>(
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 2, 0.5),
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Turret", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Turret"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Turret )"), 0, 5)),
                2,
                4,
                4),
            new EnemiesBatchTwoBalancingDefinition(
                "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_Balancing_C_EliteDrone_Flamethrower",
                "DA_Balancing_C_EliteDrone_Flamethrower",
                "C_EliteDrone_Flamethrower",
                2,
                ImmutableArray.Create<EnemiesBatchTwoAttributeEntry>(
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Body"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Body )"), 60),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Heavy )"), 30),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Medium", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Medium"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Medium )"), 15),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Light )"), 6),
                    new EnemiesBatchTwoAttributeEntry("[Part.Decorator.Group.Indestructible] [Part.Decorator.ID.Weapon.Rifle] ", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible", "Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 5, 2, 2, 1, 0, 3, 1, 1), "", " ALL(  ALL( Part.Decorator.Group.Indestructible ),\n  NONE( Part.Decorator.ID.Weapon.Rifle ) )"), 1000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Head )"), 1300),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 200),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 30),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Weapon.Rifle", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 1, 1, 0), "", " ANY( Part.Decorator.ID.Core )"), 167)),
                ImmutableArray.Create<EnemiesBatchTwoDamageEntry>(
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 30),
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Weapon.Rifle", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 25)),
                3,
                2,
                1),
            new EnemiesBatchTwoBalancingDefinition(
                "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Balancing_C_LightDrone_Elite",
                "DA_Balancing_C_LightDrone_Elite",
                "C_LightDrone_Elite",
                2,
                ImmutableArray.Create<EnemiesBatchTwoAttributeEntry>(
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 48),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Medium", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Medium"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Medium )"), 16),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Light )"), 6),
                    new EnemiesBatchTwoAttributeEntry("[Part.Decorator.Group.Indestructible] [Part.Decorator.ID.Weapon.Rifle] ", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible", "Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 5, 2, 2, 1, 0, 3, 1, 1), "", " ALL(  ALL( Part.Decorator.Group.Indestructible ),\n  NONE( Part.Decorator.ID.Weapon.Rifle ) )"), 1000),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.Group.Critical", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Critical"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Critical )"), 1300),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 200),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Thruster", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Thruster"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 30),
                    new EnemiesBatchTwoAttributeEntry("Part.Decorator.ID.Weapon.Rifle", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000)),
                ImmutableArray.Create<EnemiesBatchTwoDamageEntry>(
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Frame", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 30),
                    new EnemiesBatchTwoDamageEntry("Part.Decorator.ID.Weapon.Rifle", new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon.Rifle"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 0, 25)),
                3,
                2,
                1));

    /// <summary>Verified enemy part-scavenge setup definitions from batch 2.</summary>
    public static ImmutableArray<EnemiesBatchTwoPartScavengeDefinition> PartScavengeDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchTwoPartScavengeDefinition>(
            new EnemiesBatchTwoPartScavengeDefinition(
                "/Game/Pioneer/Enemies/Courier/DataAssets/DA_PartScavengeSetup_Courier",
                "DA_PartScavengeSetup_Courier",
                ImmutableArray.Create<EnemiesBatchTwoPartScavengeEntry>(
                    new EnemiesBatchTwoPartScavengeEntry(new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "Frame", " ALL( Part.Decorator.ID.Frame )"), "Interaction.Semantic.LootContainer.Arc", 4, false, 2, 2, ImmutableArray.Create<string?>(null, null)))),
            new EnemiesBatchTwoPartScavengeDefinition(
                "/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EliteDrone_Flamethrower_PartScavenge",
                "DA_EliteDrone_Flamethrower_PartScavenge",
                ImmutableArray.Create<EnemiesBatchTwoPartScavengeEntry>(
                    new EnemiesBatchTwoPartScavengeEntry(new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Scavenge", "Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 2, 0, 1), "Frame", " ALL( Part.Decorator.Group.Scavenge,\n Part.Decorator.ID.Frame )"), "Interaction.Semantic.LootContainer.Arc", 8, false, 0.2, 2, ImmutableArray.Create<string?>(null, null)))),
            new EnemiesBatchTwoPartScavengeDefinition(
                "/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_PartScavengeSetup_Hornet",
                "DA_PartScavengeSetup_Hornet",
                ImmutableArray.Create<EnemiesBatchTwoPartScavengeEntry>(
                    new EnemiesBatchTwoPartScavengeEntry(new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Scavenge", "Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 2, 0, 1), "Frame", " ALL( Part.Decorator.Group.Scavenge,\n Part.Decorator.ID.Frame )"), "Interaction.Semantic.LootContainer.Arc", 8, false, 0.20000000298023224, 2, ImmutableArray.Create<string?>(null, null)))));

    /// <summary>Package path for <c>DA_EliteDrone_Dismemberment</c>.</summary>
    public const string DismembermentPackagePath = "/Game/Pioneer/Enemies/EliteDrone/Shared/DataAssets/DA_EliteDrone_Dismemberment";

    /// <summary>Verified default dismemberment rule from <c>DA_EliteDrone_Dismemberment</c>.</summary>
    public static EnemiesBatchTwoDismembermentRule DefaultDismembermentRule { get; } =
        new(0.95, null, new EnemiesBatchTwoTagQuery(null, ImmutableArray<string>.Empty, ImmutableArray<int>.Empty, "", null), 0.1, 0.1, 0.5);

    /// <summary>Verified dismemberment rules from <c>DA_EliteDrone_Dismemberment</c>.</summary>
    public static ImmutableArray<EnemiesBatchTwoDismembermentRule> DismembermentRules { get; } =
        ImmutableArray.Create<EnemiesBatchTwoDismembermentRule>(
            new EnemiesBatchTwoDismembermentRule(0, false, new EnemiesBatchTwoTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Relative.Upper", "Part.Decorator.ID.Armor"), ImmutableArray.Create(0, 1, 2, 2, 0, 1), "UpperArmor", " ALL( Part.Decorator.Group.Relative.Upper,\n Part.Decorator.ID.Armor )"), 0, 0.2, 3.3));

    /// <summary>Verified Niagara/audio effect definitions from batch 2.</summary>
    public static ImmutableArray<EnemiesBatchTwoEffectDefinition> EffectDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchTwoEffectDefinition>(
            new EnemiesBatchTwoEffectDefinition("/Game/Pioneer/Enemies/Courier/Capabilities/DA_Courier_ShieldRechargeEffect", "DA_Courier_ShieldRechargeEffect", true, true, 0.10000000149011612),
            new EnemiesBatchTwoEffectDefinition("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EliteDrone_Flamethrower", "DA_EliteDrone_Flamethrower", true, true, null));

    /// <summary>Verified UI enemy metadata item sub-exports from batch 2; unresolved imports remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchTwoUiEnemyMetaDataItem> UiEnemyMetaDataItems { get; } =
        ImmutableArray.Create<EnemiesBatchTwoUiEnemyMetaDataItem>(
            new EnemiesBatchTwoUiEnemyMetaDataItem("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/DataAssets/DA_EnemyMetaData_EliteDrone_Flamethrower", "UIEnemyMetaDataItem_0", null, null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Firefly.T_UI_ARC_Firefly", "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy", "ID_ENEMY_HORNETFLAMETHROWER_NAME"),
            new EnemiesBatchTwoUiEnemyMetaDataItem("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_EnemyMetaData_LightDroneElite", "UIEnemyMetaDataItem_36", null, null, "/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Hornet.T_UI_ARC_Hornet", "/Game/Pioneer/UI/Localization/ST_Enemy.ST_Enemy", "ID_ENEMY_HORNET_NAME"));

    /// <summary>Verified capability utility containers from batch 2.</summary>
    public static ImmutableArray<EnemiesBatchTwoCapabilityUtilityDefinition> CapabilityUtilities { get; } =
        ImmutableArray.Create<EnemiesBatchTwoCapabilityUtilityDefinition>(
            new EnemiesBatchTwoCapabilityUtilityDefinition("/Game/Pioneer/Enemies/Courier/Capabilities/DA_Courier_CapabilityUtility", "DA_Courier_CapabilityUtility", ImmutableArray.Create("[TakeOff, Ares.GameDataExtract.Properties.PropertyBag]", "[AlertNearby, Ares.GameDataExtract.Properties.PropertyBag]")),
            new EnemiesBatchTwoCapabilityUtilityDefinition("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_CapabilityUtility", "DA_EliteDrone_Flamethrower_CapabilityUtility", ImmutableArray.Create("[Primary, Ares.GameDataExtract.Properties.PropertyBag]")));

    /// <summary>Verified metadata summaries for the 71 decoded <c>BT_*</c> and utility sub-exports.</summary>
    public static ImmutableArray<EnemiesBatchTwoUtilitySubExport> UtilitySubExports { get; } =
        ImmutableArray.Create<EnemiesBatchTwoUtilitySubExport>(
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/Capabilities/DA_Courier_CapabilityUtility", 0, "BT_CourierDockingStateUtility_0", "ScriptImport:2e63c9d7b95949d9", 10, ImmutableArray.Create("DockingStateMask")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/Capabilities/DA_Courier_CapabilityUtility", 1, "BT_TimeSinceCapability_0", "ScriptImport:3051685c79e565cc", 80, ImmutableArray.Create("TimeSinceUtility", "CapabilityGroupTags")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 0, "BT_CourierDockingStateUtility_1", "ScriptImport:2e63c9d7b95949d9", 10, ImmutableArray.Create("UtilitySatisfied")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 1, "BT_CourierDockingStateUtility_3", "ScriptImport:2e63c9d7b95949d9", 10, ImmutableArray.Create("UtilitySatisfied")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 2, "BT_CourierDockingStateUtility_5", "ScriptImport:2e63c9d7b95949d9", 17, ImmutableArray.Create("DockingStateMask", "UtilitySatisfied", "UtilityNotSatisfied")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 3, "BT_CourierDockingStateUtility_6", "ScriptImport:2e63c9d7b95949d9", 10, ImmutableArray.Create("DockingStateMask")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 4, "BT_FrigateDistanceUtility_1", "ScriptImport:358cd56b516a9624", 79, ImmutableArray.Create("DistanceToRewardCurve", "TargetComponentTag", "AggregationOption")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 5, "BT_FrigateMovementStateUtility_1", "ScriptImport:1e3b2a31563bb592", 11, ImmutableArray.Create("State", "bInvert", "bIncludeAboutToStart")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 6, "BT_NumCouriersInStateUtility_0", "ScriptImport:3106c4a02248f7d2", 72, ImmutableArray.Create("DockingStateMask", "NumToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 7, "BT_TimeSinceCourierDockingState_0", "ScriptImport:134d4ab0d0ca809a", 69, ImmutableArray.Create("DockingState", "ExpirationUtility")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility", 8, "BT_TimeSinceExecuted_1", "ScriptImport:1a7be32a1dff635e", 68, ImmutableArray.Create("ExpirationUtility")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 0, "BT_AlertnessStateTimeUtility_0", "ScriptImport:29c3e689bfdff1b8", 10, ImmutableArray.Create("TimeSinceEntered")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 1, "BT_ConstantUtility_1", "ScriptImport:380d728411cc18b6", 10, ImmutableArray.Create("Value")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 2, "BT_CourierDockingStateUtility_0", "ScriptImport:2e63c9d7b95949d9", 6, ImmutableArray<string>.Empty),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 3, "BT_CourierDockingStateUtility_4", "ScriptImport:2e63c9d7b95949d9", 6, ImmutableArray<string>.Empty),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 4, "BT_CourierDockingStateUtility_5", "ScriptImport:2e63c9d7b95949d9", 16, ImmutableArray.Create("DockingStateMask", "UtilitySatisfied")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 5, "BT_FloatingMovementState_0", "ScriptImport:237674507054a52", 69, ImmutableArray.Create("UtilityCurve", "TargetState")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 6, "BT_FloatingMovementState_1", "ScriptImport:237674507054a52", 68, ImmutableArray.Create("UtilityCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 7, "BT_FrigateDistanceUtility_0", "ScriptImport:358cd56b516a9624", 79, ImmutableArray.Create("DistanceToRewardCurve", "TargetComponentTag", "AggregationOption")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 8, "BT_FrigateMovementStateUtility_2", "ScriptImport:1e3b2a31563bb592", 11, ImmutableArray.Create("State", "bInvert", "bIncludeAboutToStart")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Combat", 9, "BT_FrigateMovementStateUtility_3", "ScriptImport:1e3b2a31563bb592", 11, ImmutableArray.Create("State", "bInvert", "bIncludeAboutToStart")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 0, "BT_CourierDockingStateUtility_2", "ScriptImport:2e63c9d7b95949d9", 10, ImmutableArray.Create("DockingStateMask")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 1, "BT_CurrentHpaNavigationSpaceUtility_0", "ScriptImport:1424be4c98560a8e", 70, ImmutableArray.Create("NavigationTagQuery")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 2, "BT_FrigateDistanceUtility_6", "ScriptImport:358cd56b516a9624", 79, ImmutableArray.Create("DistanceToRewardCurve", "TargetComponentTag", "AggregationOption")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 3, "BT_FrigateMovementStateUtility_0", "ScriptImport:1e3b2a31563bb592", 8, ImmutableArray.Create("State", "bInvert")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/Courier/DataAssets/DA_Courier_Utility_Shared", 4, "BT_HasCourierSlotUtility_0", "ScriptImport:11a0fcfd837c5ee5", 6, ImmutableArray<string>.Empty),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_CapabilityUtility", 0, "BT_AlertnessStateTimeUtility_1", "ScriptImport:29c3e689bfdff1b8", 68, ImmutableArray.Create("TimeSinceEntered")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_CapabilityUtility", 1, "BT_ClearShotUtility_0", "ScriptImport:3cfa7e1e96e6b17e", 68, ImmutableArray.Create("ClearShotToUtilityCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_CapabilityUtility", 2, "BT_TargetAngleUtility_0", "ScriptImport:1fc8b1406f402af6", 105, ImmutableArray.Create("AngleToRewardCurve", "CapabilityGroupTag")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_CapabilityUtility", 3, "BT_TargetDistanceUtility_0", "ScriptImport:3044369fe34d04a", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 0, "BT_AlertnessUtility_0", "ScriptImport:2bacd4296e0051a8", 96, ImmutableArray.Create("AlertnessCurve", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 1, "BT_CapabilityStateUtility_0", "ScriptImport:175e4b56bb477c85", 17, ImmutableArray.Create("CapabilityGroupTag", "CapabilityGroupState")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 2, "BT_HomeAreaDistanceUtility_2", "ScriptImport:2984c560326ccae0", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 3, "BT_PlayerOnTopUtility_0", "ScriptImport:1c7501a554cb3093", 130, ImmutableArray.Create("TimeSpentOnTop", "AbsoluteDamageFromPlayerOnTop")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 4, "BT_PositionImprovementUtility_1", "ScriptImport:3b0d548dbed3fed0", 211, ImmutableArray.Create("PreferredRangeCurve", "DistanceToQuerierCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 5, "BT_TargetDistanceToHomeAreaUtility_1", "ScriptImport:3711bc57f71b95c8", 10, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 6, "BT_TargetDistanceUtility_0", "ScriptImport:3044369fe34d04a", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 7, "BT_TargetDistanceUtility_4", "ScriptImport:3044369fe34d04a", 122, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 8, "BT_TargetSenseUtility_0", "ScriptImport:359aa64ea9976dbb", 69, ImmutableArray.Create("TimeSinceSensed", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 9, "BT_TargetSenseUtility_1", "ScriptImport:359aa64ea9976dbb", 69, ImmutableArray.Create("TimeSinceSensed", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 10, "BT_TimeSinceCapability_0", "ScriptImport:3051685c79e565cc", 80, ImmutableArray.Create("TimeSinceUtility", "CapabilityGroupTags")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Flamethrower/Behavior/DA_EliteDrone_Flamethrower_Utility", 12, "SpeedUtility_0", "ScriptImport:2fc11f008a71dabb", 68, ImmutableArray.Create("SpeedToUtilityCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 0, "BT_AlertnessStateTimeUtility_0", "ScriptImport:29c3e689bfdff1b8", 10, ImmutableArray.Create("TimeSinceEntered")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 1, "BT_CapabilityUtility_0", "ScriptImport:a955a8b721a7bbb", 16, ImmutableArray.Create("CapabilityGroupTag")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 2, "BT_ClearShotUtility_0", "ScriptImport:3cfa7e1e96e6b17e", 10, ImmutableArray.Create("ClearShotToUtilityCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 3, "BT_PlayerOnTopUtility_0", "ScriptImport:1c7501a554cb3093", 130, ImmutableArray.Create("TimeSpentOnTop", "AbsoluteDamageFromPlayerOnTop")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 4, "BT_PositionImprovementUtility_0", "ScriptImport:3b0d548dbed3fed0", 14, ImmutableArray.Create("PreferredRangeCurve", "DistanceToQuerierCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 5, "BT_TargetAngleUtility_0", "ScriptImport:1fc8b1406f402af6", 95, ImmutableArray.Create("AngleToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 6, "BT_TargetDistanceUtility_0", "ScriptImport:3044369fe34d04a", 123, ImmutableArray.Create("DistanceToRewardCurve", "bUse2D")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 7, "BT_TargetDistanceUtility_1", "ScriptImport:3044369fe34d04a", 69, ImmutableArray.Create("DistanceToRewardCurve", "bUse2D")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Hunt_Utility", 8, "BT_TimeSinceExecuted_0", "ScriptImport:1a7be32a1dff635e", 68, ImmutableArray.Create("ExpirationUtility")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 0, "BT_AlertnessStateTimeUtility_0", "ScriptImport:29c3e689bfdff1b8", 10, ImmutableArray.Create("TimeSinceEntered")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 1, "BT_AlertnessStateTimeUtility_1", "ScriptImport:29c3e689bfdff1b8", 10, ImmutableArray.Create("TimeSinceEntered")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 2, "BT_AlertnessUtility_0", "ScriptImport:2bacd4296e0051a8", 96, ImmutableArray.Create("AlertnessCurve", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 3, "BT_AlertnessUtility_2", "ScriptImport:2bacd4296e0051a8", 96, ImmutableArray.Create("AlertnessCurve", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 4, "BT_CapabilityUtility_0", "ScriptImport:a955a8b721a7bbb", 19, ImmutableArray.Create("bHasUtilityWhileActive", "CapabilityGroupTag")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 5, "BT_CapabilityUtility_1", "ScriptImport:a955a8b721a7bbb", 16, ImmutableArray.Create("CapabilityGroupTag")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 6, "BT_ClearShotUtility_0", "ScriptImport:3cfa7e1e96e6b17e", 10, ImmutableArray.Create("ClearShotToUtilityCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 7, "BT_HomeAreaDistanceUtility_1", "ScriptImport:2984c560326ccae0", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 8, "BT_HomeAreaDistanceUtility_2", "ScriptImport:2984c560326ccae0", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 9, "BT_PlayerOnTopUtility_0", "ScriptImport:1c7501a554cb3093", 130, ImmutableArray.Create("TimeSpentOnTop", "AbsoluteDamageFromPlayerOnTop")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 10, "BT_PositionImprovementUtility_1", "ScriptImport:3b0d548dbed3fed0", 211, ImmutableArray.Create("PreferredRangeCurve", "DistanceToQuerierCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 11, "BT_TargetAngleUtility_0", "ScriptImport:1fc8b1406f402af6", 95, ImmutableArray.Create("AngleToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 12, "BT_TargetDistanceToHomeAreaUtility_1", "ScriptImport:3711bc57f71b95c8", 10, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 13, "BT_TargetDistanceToHomeAreaUtility_2", "ScriptImport:3711bc57f71b95c8", 10, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 14, "BT_TargetDistanceUtility_0", "ScriptImport:3044369fe34d04a", 123, ImmutableArray.Create("DistanceToRewardCurve", "bUse2D")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 15, "BT_TargetDistanceUtility_3", "ScriptImport:3044369fe34d04a", 68, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 16, "BT_TargetDistanceUtility_4", "ScriptImport:3044369fe34d04a", 122, ImmutableArray.Create("DistanceToRewardCurve")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 17, "BT_TargetSenseUtility_0", "ScriptImport:359aa64ea9976dbb", 69, ImmutableArray.Create("TimeSinceSensed", "SpecificSense")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 18, "BT_TimeSinceExecuted_0", "ScriptImport:1a7be32a1dff635e", 68, ImmutableArray.Create("ExpirationUtility")),
            new EnemiesBatchTwoUtilitySubExport("/Game/Pioneer/Enemies/EliteDrone/Hornet/DataAssets/DA_Hornet_Utility", 19, "BT_TimeSinceExecuted_2", "ScriptImport:1a7be32a1dff635e", 68, ImmutableArray.Create("ExpirationUtility")));
}
