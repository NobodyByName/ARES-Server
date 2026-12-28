using System.Collections.Immutable;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// Verified cooked gameplay tag query extracted from an enemy data asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenTagQuery(
    int? TokenStreamVersion,
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription);

/// <summary>
/// Export in enemies batch 11 whose cooked property schema could not be decoded.
/// Decoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenUndecodedExport(
    string PackagePath,
    int ExportIndex,
    string AssetName,
    string ExportPath,
    string ClassReference,
    int SerialSize,
    string PropertyError,
    string? Properties);

/// <summary>
/// Verified cooked persistence asset extracted from enemies batch 11.
/// </summary>
public sealed record EnemiesBatchElevenPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked enemy type asset extracted from <c>DA_EnemyType_Sniper</c>.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenEnemyTypeDefinition(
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
public sealed record EnemiesBatchElevenAttributeEntry(
    string? IdentifierQueryName,
    EnemiesBatchElevenTagQuery? IdentifierQuery,
    double? Health);

/// <summary>
/// Verified cooked damage balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenDamageEntry(
    string? IdentifierQueryName,
    EnemiesBatchElevenTagQuery? IdentifierQuery,
    int? DamageType,
    double? Damage);

/// <summary>
/// Verified cooked balancing summary extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenBalancingDefinition(
    string PackagePath,
    string AssetName,
    string EntryName,
    double? PullResistance,
    ImmutableArray<EnemiesBatchElevenAttributeEntry> AttributeData,
    ImmutableArray<EnemiesBatchElevenDamageEntry> DamageData,
    int ForceDataCount,
    int ForceDataConstantsCount,
    int ForceDataGrabsCount);

/// <summary>
/// Decoded export in enemies batch 11 with verbatim <c>PropertiesJson</c>.
/// Absent optional fields and unresolved object references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchElevenDecodedExport(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassReference,
    int SerialSize,
    string? PropertiesJson);

/// <summary>
/// Extracted catalog for <c>next-batch-enemies-11.json</c> (25 packages / 72 exports).
/// 59 exports decoded with <c>propertyError == null</c>; 13 exports remain undecoded with <see langword="null"/> properties.
/// </summary>
public static class EnemiesBatchElevenCatalog
{
    /// <summary>Total number of packages in <c>next-batch-enemies-11.json</c>.</summary>
    public const int PackageCount = 25;

    /// <summary>Total number of exports across all 25 packages.</summary>
    public const int ExportCount = 72;

    /// <summary>Total number of exports with <c>propertyError == null</c>.</summary>
    public const int DecodedExportCount = 59;

    /// <summary>The 13 exports whose cooked schema could not be decoded; properties remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchElevenUndecodedExport> UndecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchElevenUndecodedExport>(
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_EnemyMetaData_Sniper", 1, "DA_EnemyMetaData_Sniper", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_EnemyMetaData_Sniper.DA_EnemyMetaData_Sniper", "/Script/EmbarkUI.UIMetaDataAsset", 14, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_AITemplate", 0, "DA_Sniper_AITemplate", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_AITemplate.DA_Sniper_AITemplate", "/Script/EmbarkAI.AITemplateDataAsset", 100, "No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 0, "DA_Sniper_Perception", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception", "/Script/EmbarkAI.ConstructablePerceptionServiceConfig", 125, "No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Damage_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Damage", 10, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Hearing_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Hearing", 22, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 3, "EmbarkAISenseConfig_Sight_0", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Sight_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 53, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 4, "EmbarkAISenseConfig_Sight_2", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Sight_2", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 49, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 5, "EmbarkAISenseConfig_Sight_5", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Sight_5", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 53, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception", 6, "EmbarkAISenseConfig_Touch_0", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Perception.DA_Sniper_Perception:EmbarkAISenseConfig_Touch_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Touch", 10, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility", 4, "DA_Sniper_Utility", "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility.DA_Sniper_Utility", "/Script/EmbarkAI.BTUtilityCalculationData", 74, "No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 6, "DA_Snitch_Utility", "/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility.DA_Snitch_Utility", "/Script/EmbarkAI.BTUtilityCalculationData", 110, "No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DataAssets/DA_EnemyMetaData_SnitchBot", 1, "DA_EnemyMetaData_SnitchBot", "/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DataAssets/DA_EnemyMetaData_SnitchBot.DA_EnemyMetaData_SnitchBot", "/Script/EmbarkUI.UIMetaDataAsset", 14, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchElevenUndecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 14, "DA_Tarragon_Combat_Utility", "/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility.DA_Tarragon_Combat_Utility", "/Script/EmbarkAI.BTUtilityCalculationData", 214, "No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null));

    /// <summary>Verified enemy persistence definitions from batch 11.</summary>
    public static ImmutableArray<EnemiesBatchElevenPersistenceDefinition> PersistenceDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchElevenPersistenceDefinition>(
            new EnemiesBatchElevenPersistenceDefinition("/Game/Pioneer/Enemies/Salt/DA_Persistence_Enemy_Salt", "DA_Persistence_Enemy_Salt", "Online.Enemy.Salt", 2041946890),
            new EnemiesBatchElevenPersistenceDefinition("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Persistence", "DA_Sniper_Persistence", "Online.Enemy.Sniper", -1122989322),
            new EnemiesBatchElevenPersistenceDefinition("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DataAssets/DA_Persistence_Enemy_SnitchBot", "DA_Persistence_Enemy_SnitchBot", "Online.Enemy.ScoutDrone", 1786451563),
            new EnemiesBatchElevenPersistenceDefinition("/Game/Pioneer/Enemies/SnitchBot/Snitch_DataPayload/DataAssets/DA_Persistence_Enemy_Snitch_DataPayload", "DA_Persistence_Enemy_Snitch_DataPayload", "Online.Enemy.ScoutDroneDataPayload", 973403528));

    /// <summary>Verified enemy type definitions from batch 11; unresolved object imports remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchElevenEnemyTypeDefinition> EnemyTypeDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchElevenEnemyTypeDefinition>(
            new EnemiesBatchElevenEnemyTypeDefinition("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_EnemyType_Sniper", "DA_EnemyType_Sniper", null, -1122989322, "Enemy.Sniper.RailGun", null, false, null, ImmutableArray.Create("Online.Release.Base"), 2, "{\"EnemyTypeClass\":\"/Game/Pioneer/Enemies/Sniper/C_Sniper.C_Sniper_C\",\"EnemyTypeId\":-1122989322,\"EnemyTag\":{\"TagName\":\"Enemy.Sniper.RailGun\"},\"bCanFly\":false,\"PersistenceDataAsset\":{\"refVal\":-7,\"resolved\":\"/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Persistence.DA_Sniper_Persistence\"},\"Tags\":[\"Online.Release.Base\"],\"DevelopmentAvailability\":2}"));

    /// <summary>Verified enemy balancing definitions from batch 11.</summary>
    public static ImmutableArray<EnemiesBatchElevenBalancingDefinition> BalancingDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchElevenBalancingDefinition>(
            new EnemiesBatchElevenBalancingDefinition(
                "/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Balancing_C_Sniper",
                "DA_Balancing_C_Sniper",
                "C_Sniper",
                3,
                ImmutableArray.Create<EnemiesBatchElevenAttributeEntry>(
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Weapon", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Weapon )"), 300),
                    new EnemiesBatchElevenAttributeEntry("[Part.Decorator.ID.Frame] [Part.Decorator.ID.Head] [Part.Decorator.ID.Arm] [Part.Decorator.Group.Indestructible] ", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame", "Part.Decorator.ID.Head", "Part.Decorator.ID.Arm", "Part.Decorator.Group.Indestructible"), ImmutableArray.Create(0, 1, 1, 4, 0, 1, 2, 3), "General BodyParts", " ANY( Part.Decorator.ID.Frame,\n Part.Decorator.ID.Head,\n Part.Decorator.ID.Arm,\n Part.Decorator.Group.Indestructible )"), 300),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.Group.Weakpoint", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Weakpoint"), ImmutableArray.Create(0, 1, 2, 1, 0), "Weakpoints", " ALL( Part.Decorator.Group.Weakpoint )"), 225)),
                ImmutableArray.Create<EnemiesBatchElevenDamageEntry>(
                    new EnemiesBatchElevenDamageEntry("Part.Decorator.ID.Weapon", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Weapon"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Weapon )"), 0, 80)),
                2,
                2,
                1),
            new EnemiesBatchElevenBalancingDefinition(
                "/Game/Pioneer/Enemies/SnitchBot/Snitch_DataPayload/DataAssets/DA_Balancing_C_Snitch_DataPayload",
                "DA_Balancing_C_Snitch_DataPayload",
                "C_Snitch_DataPayload",
                2,
                ImmutableArray.Create<EnemiesBatchElevenAttributeEntry>(
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 50),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Radar", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Radar"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 150),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 100),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Light )"), 5),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.HealthGroup.SubParts", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.SubParts"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.SubParts )"), 48)),
                ImmutableArray<EnemiesBatchElevenDamageEntry>.Empty,
                2,
                2,
                1),
            new EnemiesBatchElevenBalancingDefinition(
                "/Game/Pioneer/Enemies/SnitchBot/Snitch_Infected/DA_Balancing_C_Snitch_Infected",
                "DA_Balancing_C_Snitch_Infected",
                "C_Snitch_Infected",
                2,
                ImmutableArray.Create<EnemiesBatchElevenAttributeEntry>(
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 144),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Radar", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Radar"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 150),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 100),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Armor.Light )"), 5),
                    new EnemiesBatchElevenAttributeEntry("Part.Decorator.HealthGroup.SubParts", new EnemiesBatchElevenTagQuery(0, ImmutableArray.Create("Part.Decorator.HealthGroup.SubParts"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.HealthGroup.SubParts )"), 48)),
                ImmutableArray<EnemiesBatchElevenDamageEntry>.Empty,
                2,
                2,
                1));

    /// <summary>All remaining decoded exports from batch 11 with verbatim <c>PropertiesJson</c>.</summary>
    public static ImmutableArray<EnemiesBatchElevenDecodedExport> DecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchElevenDecodedExport>(
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Shared/Da_PartScavengeSetup_Empty", 0, "Da_PartScavengeSetup_Empty", "/Script/Angelscript.PartScavengeSetup", 6, "{}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_AimAssistPartSetup_SniperHead", 0, "DA_AimAssistPartSetup_SniperHead", "/Script/Angelscript.ConstructablePartAASetupDataAsset", 48, "{\"CategoryTag\":{\"TagName\":\"Part.Decorator.ID.Head\"},\"AcquisitionCapsuleRadiusMultiplier\":0.4,\"AcquisitionCapsuleHalfHeightMultiplier\":0.4,\"AcquisitionLostCapsuleRadiusMultiplier\":1.3,\"AcquisitionLostCapsuleHalfHeightMultiplier\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_EnemyMetaData_Sniper", 0, "UIEnemyMetaDataItem_46", "/Script/Angelscript.UIEnemyMetaDataItem", 72, "{\"PersistenceDataAsset\":{\"refVal\":-9,\"resolved\":\"/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Persistence.DA_Sniper_Persistence\"},\"EnemyIcon\":{\"refVal\":-12,\"resolved\":\"/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Sniper.T_UI_Ping_Enemy_Sniper\"},\"EnemyImage\":\"/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Sniper.T_UI_ARC_Sniper\",\"EnemyName\":\"\"}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Dismemberment", 0, "DA_Sniper_Dismemberment", "/Script/Angelscript.DismembermentSetup", 437, "{\"DefaultDismembermentDefinition\":{\"ProbabilityOfBreakingOff\":0.5,\"PartQuery\":{\"TagDictionary\":[],\"QueryTokenStream\":[],\"UserDescription\":\"\"},\"StaggeredIndirectDestructionProbability\":0},\"DismembermentDefinitions\":[{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":false,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Frame\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Frame\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Frame )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":0.7}}},{\"ProbabilityOfBreakingOff\":1,\"bStayAttachedEvenIfDirectlyDestroyed\":false,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Head\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Head Part\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Head )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":0.7}}},{\"ProbabilityOfBreakingOff\":1,\"bStayAttachedEvenIfDirectlyDestroyed\":false,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Weapon\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Weapon\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Weapon )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":3.3}}},{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":false,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.HeadPivot\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Head Pivot Dummy\",\"AutoDescription\":\" ALL( Part.Decorator.ID.HeadPivot )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":3.3}}}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_PartScavenge", 0, "DA_Sniper_PartScavenge", "/Script/Angelscript.PartScavengeSetup", 134, "{\"Definitions\":[{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.Group.Scavenge\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Scavengeable Part\",\"AutoDescription\":\" ALL( Part.Decorator.Group.Scavenge )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":true,\"TimeToScavenge\":3,\"Quests\":[{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"},{\"refVal\":-4,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Sentinel_01.DA_InteractQuest_LootArc_Sentinel_01\"}]}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility", 0, "BT_AlertnessStateTimeUtility_1", "/Script/Angelscript.BT_AlertnessStateTimeUtility", 68, "{\"TimeSinceEntered\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 1, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility", 1, "BT_CapabilityUtility_0", "/Script/Angelscript.BT_CapabilityUtility", 16, "{\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Weapon.Primary\"}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility", 2, "BT_ClearShotUtility_0", "/Script/Angelscript.BT_ClearShotUtility", 95, "{\"ClearShotToUtilityCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,4, Value = 0,5, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,9, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Sniper/DataAssets/DA_Sniper_Utility", 3, "BT_TargetSenseUtility_1", "/Script/Angelscript.BT_TargetSenseUtility", 96, "{\"TimeSinceSensed\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 1, Value = 0,1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle", 0, "CapabilitySwipeLocation_3", "/Script/Angelscript.CapabilitySwipeLocation", 66, "{\"StartOffset\":\"Vector3D { X = 1401,770751953125, Y = -2656,95556640625, Z = -1204,7501220703125 }\",\"EndOffset\":\"Vector3D { X = 1401,770751953125, Y = -2656,95556640625, Z = -1204,7501220703125 }\",\"bOwnerIsTarget\":true,\"bZOffsetShouldBeGroundOffset\":true,\"Duration\":3.3333332538604736}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle", 1, "CapabilitySwipeLocation_4", "/Script/Angelscript.CapabilitySwipeLocation", 66, "{\"StartOffset\":\"Vector3D { X = 3891,81884765625, Y = -29,56591796875, Z = -1204,7501220703125 }\",\"EndOffset\":\"Vector3D { X = 1401,770751953125, Y = -2656,95556640625, Z = -1204,7501220703125 }\",\"bOwnerIsTarget\":true,\"bZOffsetShouldBeGroundOffset\":true,\"Duration\":3.3333332538604736}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle", 2, "CapabilitySwipeLocation_5", "/Script/Angelscript.CapabilitySwipeLocation", 66, "{\"StartOffset\":\"Vector3D { X = 711,51904296875, Y = 3257,99267578125, Z = -1204,7501220703125 }\",\"EndOffset\":\"Vector3D { X = 3891,81884765625, Y = -29,56591796875, Z = -1204,7501220703125 }\",\"bOwnerIsTarget\":true,\"bZOffsetShouldBeGroundOffset\":true,\"Duration\":3.3333332538604736}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle", 3, "DA_Scan_Swipe_Idle", "/Script/Angelscript.CapabilitySwipePatternDataAsset", 24, "{\"Swipes\":[{\"refVal\":3,\"resolved\":\"/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle.DA_Scan_Swipe_Idle:CapabilitySwipeLocation_5\"},{\"refVal\":2,\"resolved\":\"/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle.DA_Scan_Swipe_Idle:CapabilitySwipeLocation_4\"},{\"refVal\":1,\"resolved\":\"/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Scan_Swipe_Idle.DA_Scan_Swipe_Idle:CapabilitySwipeLocation_3\"}],\"bSnapshotTargetLocationOnPatternBegin\":false,\"bOwnerPartIsTarget\":true}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 0, "BT_PlayerOnTopUtility_0", "/Script/Angelscript.BT_PlayerOnTopUtility", 130, "{\"TimeSpentOnTop\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 120, Value = 1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"AbsoluteDamageFromPlayerOnTop\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 25, Value = 1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 1, "BT_TargetDistanceUtility_0", "/Script/Angelscript.BT_TargetDistanceUtility", 96, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 3000, Value = 0,1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 4000, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"bUse2D\":true}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 2, "BT_TargetDistanceUtility_1", "/Script/Angelscript.BT_TargetDistanceUtility", 96, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 3500, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 4000, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"bUse2D\":true}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 3, "BT_TargetSenseUtility_0", "/Script/Angelscript.BT_TargetSenseUtility", 96, "{\"TimeSinceSensed\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 5, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 10, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 4, "BT_UtilityNumFriendlyNearby_0", "/Script/Angelscript.BT_UtilityNumFriendlyNearby", 10, "{\"NumberOfFriendlies\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DA_Snitch_Utility", 5, "BT_UtilityOutdooriness_0", "/Script/Angelscript.BT_UtilityOutdooriness", 95, "{\"OutdoorinessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,9, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 1, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DataAssets/DA_EnemyMetaData_SnitchBot", 0, "UIEnemyMetaDataItem_10", "/Script/Angelscript.UIEnemyMetaDataItem", 75, "{\"PersistenceDataAsset\":{\"refVal\":-9,\"resolved\":\"/Game/Pioneer/Enemies/SnitchBot/Snitch_02/DataAssets/DA_Persistence_Enemy_SnitchBot.DA_Persistence_Enemy_SnitchBot\"},\"EnemyIcon\":{\"refVal\":-12,\"resolved\":\"/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Drone_Scout.T_UI_Ping_Enemy_Drone_Scout\"},\"EnemyImage\":\"/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Snitch.T_UI_ARC_Snitch\",\"EnemyName\":\"\"}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 0, "BT_AlertnessStateTimeUtility_0", "/Script/Angelscript.BT_AlertnessStateTimeUtility", 10, "{\"TimeSinceEntered\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 1, "BT_AlertnessStateTimeUtility_1", "/Script/Angelscript.BT_AlertnessStateTimeUtility", 10, "{\"TimeSinceEntered\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 2, "BT_AlertnessStateTimeUtility_2", "/Script/Angelscript.BT_AlertnessStateTimeUtility", 10, "{\"TimeSinceEntered\":{\"EditorCurveData\":{}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 3, "BT_EmotionalStateUtility_0", "/Script/Angelscript.BT_EmotionalStateUtility", 26, "{\"EmotionalStateToUtility\":[{\"k\":\"EAIEmotionalState::Enraged\",\"v\":1}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 4, "BT_EmotionalStateUtility_1", "/Script/Angelscript.BT_EmotionalStateUtility", 26, "{\"EmotionalStateToUtility\":[{\"k\":\"EAIEmotionalState::Enraged\",\"v\":1}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 5, "BT_HasGameplayTagsUtility_0", "/Script/Angelscript.BT_HasGameplayTagsUtility", 18, "{\"Tags\":[\"AI.CombatState.Defensive\"]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 6, "BT_HasGameplayTagsUtility_1", "/Script/Angelscript.BT_HasGameplayTagsUtility", 25, "{\"Tags\":[\"AI.PowerState.Drained\"],\"UtilitySatisfied\":0,\"UtilityNotSatisfied\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 7, "BT_HasGameplayTagsUtility_2", "/Script/Angelscript.BT_HasGameplayTagsUtility", 25, "{\"Tags\":[\"AI.PowerState.Drained\"],\"UtilitySatisfied\":0,\"UtilityNotSatisfied\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 8, "BT_HasGameplayTagsUtility_3", "/Script/Angelscript.BT_HasGameplayTagsUtility", 25, "{\"Tags\":[\"AI.PowerState.Drained\"],\"UtilitySatisfied\":0,\"UtilityNotSatisfied\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 9, "BT_PlayerOnTopUtility_0", "/Script/Angelscript.BT_PlayerOnTopUtility", 130, "{\"TimeSpentOnTop\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 120, Value = 1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"AbsoluteDamageFromPlayerOnTop\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 80, Value = 1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 10, "BT_TargetDistanceUtility_4", "/Script/Angelscript.BT_TargetDistanceUtility", 105, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 1500, Value = 0, Interpolation = Cubic, ArriveTangent = 0,0010036255, LeaveTangent = 0,0010038776 }\",\"FloatCurveKey { Time = 3500, Value = 1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 10000, Value = 0, Interpolation = Cubic, ArriveTangent = -0,00023877388, LeaveTangent = -0,00023877442 }\"]}},\"MaxAllowedTimeSinceSensed\":5}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 11, "BT_UniformRandomUtility_0", "/Script/Angelscript.BT_UniformRandomUtility", 14, "{\"MinValue\":0.5,\"MaxValue\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility", 12, "DA_Tarragon_CapabilityUtility", "/Script/Angelscript.BTCapabilityUtilityCalculationData", 170, "{\"Utilities\":[{\"k\":\"FirePatches\",\"v\":{\"Calculations\":[{\"refVal\":5,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_EmotionalStateUtility_1\"},{\"refVal\":12,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_UniformRandomUtility_0\"}],\"MultiplicativeCalculations\":[]}},{\"k\":\"ProximityBurn\",\"v\":{\"Calculations\":[{\"refVal\":4,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_EmotionalStateUtility_0\"}],\"MultiplicativeCalculations\":[]}},{\"k\":\"GrenadeLauncher\",\"v\":{\"Calculations\":[{\"refVal\":3,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_AlertnessStateTimeUtility_2\"},{\"refVal\":7,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_HasGameplayTagsUtility_1\"}],\"MultiplicativeCalculations\":[]}},{\"k\":\"Shotgun\",\"v\":{\"Calculations\":[{\"refVal\":2,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_AlertnessStateTimeUtility_1\"},{\"refVal\":9,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_HasGameplayTagsUtility_3\"}],\"MultiplicativeCalculations\":[]}},{\"k\":\"GrenadeLauncherMainTarget\",\"v\":{\"Calculations\":[{\"refVal\":11,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_TargetDistanceUtility_4\"},{\"refVal\":6,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_HasGameplayTagsUtility_0\"},{\"refVal\":8,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_HasGameplayTagsUtility_2\"},{\"refVal\":1,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_AlertnessStateTimeUtility_0\"}],\"MultiplicativeCalculations\":[]}},{\"k\":\"ThrowOff\",\"v\":{\"Calculations\":[{\"refVal\":10,\"resolved\":\"/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_CapabilityUtility.DA_Tarragon_CapabilityUtility:BT_PlayerOnTopUtility_0\"}],\"MultiplicativeCalculations\":[]}}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 0, "BT_CapabilityUtility_4", "/Script/Angelscript.BT_CapabilityUtility", 19, "{\"bHasUtilityWhileActive\":true,\"CapabilityGroupTag\":{\"TagName\":\"Part.Capability.Ram\"}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 1, "BT_ConstantUtility_0", "/Script/Angelscript.BT_ConstantUtility", 10, "{\"Value\":0.01}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 2, "BT_EmotionalStateUtility_0", "/Script/Angelscript.BT_EmotionalStateUtility", 26, "{\"EmotionalStateToUtility\":[{\"k\":\"EAIEmotionalState::Enraged\",\"v\":1}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 3, "BT_EmotionalStateUtility_1", "/Script/Angelscript.BT_EmotionalStateUtility", 26, "{\"EmotionalStateToUtility\":[{\"k\":\"EAIEmotionalState::Enraged\",\"v\":1}]}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 4, "BT_GroundUpAngleUtility_0", "/Script/Angelscript.BT_GroundUpAngleUtility", 103, "{\"AngleToUtilityCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 20, Value = 1, Interpolation = Cubic, ArriveTangent = -0,118114226, LeaveTangent = -0,11811408 }\",\"FloatCurveKey { Time = 30, Value = 0,05, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"EstimationFailedUtility\":0.05}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 5, "BT_HasGameplayTagsUtility_0", "/Script/Angelscript.BT_HasGameplayTagsUtility", 25, "{\"Tags\":[\"AI.CombatState.Approach\"],\"UtilitySatisfied\":0,\"UtilityNotSatisfied\":1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 6, "BT_TargetDistanceUtility_0", "/Script/Angelscript.BT_TargetDistanceUtility", 69, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,3, Interpolation = Cubic, ArriveTangent = 6,949014E-06, LeaveTangent = 6,9410125E-06 }\",\"FloatCurveKey { Time = 7000, Value = 0,8, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"bUse2D\":true}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 7, "BT_TargetDistanceUtility_1", "/Script/Angelscript.BT_TargetDistanceUtility", 95, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 500, Value = 0,7, Interpolation = Cubic, ArriveTangent = 0,0003026738, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 4000, Value = 1, Interpolation = Cubic, ArriveTangent = -5,662455E-06, LeaveTangent = -5,702804E-06 }\",\"FloatCurveKey { Time = 10000, Value = 0,5, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 8, "BT_TargetDistanceUtility_2", "/Script/Angelscript.BT_TargetDistanceUtility", 106, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,7, Interpolation = Cubic, ArriveTangent = 7,4738164E-05, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 5000, Value = 1, Interpolation = Cubic, ArriveTangent = 3,9909755E-05, LeaveTangent = 3,961836E-05 }\",\"FloatCurveKey { Time = 10000, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5,\"MaxAllowedTimeSinceSensed\":0.1}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 9, "BT_TargetDistanceUtility_3", "/Script/Angelscript.BT_TargetDistanceUtility", 95, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 500, Value = 0,7, Interpolation = Cubic, ArriveTangent = 0,0003026738, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 2000, Value = 1, Interpolation = Cubic, ArriveTangent = -5,662455E-06, LeaveTangent = -5,702804E-06 }\",\"FloatCurveKey { Time = 10000, Value = 0,8, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 10, "BT_TargetDistanceUtility_8", "/Script/Angelscript.BT_TargetDistanceUtility", 69, "{\"DistanceToRewardCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,8, Interpolation = Cubic, ArriveTangent = -0,0007046244, LeaveTangent = -0,0004513633 }\",\"FloatCurveKey { Time = 4000, Value = 0, Interpolation = Cubic, ArriveTangent = -0,0002525686, LeaveTangent = -0,0002531685 }\"]}},\"bUse2D\":true}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 11, "BT_TimeSinceExecuted_0", "/Script/Angelscript.BT_TimeSinceExecuted", 68, "{\"ExpirationUtility\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 2, Value = 0,001, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 8, Value = 1, Interpolation = Cubic, ArriveTangent = 0,5470661, LeaveTangent = 1,1509044 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 12, "BT_TimeSinceExecuted_1", "/Script/Angelscript.BT_TimeSinceExecuted", 68, "{\"ExpirationUtility\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0,1, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 5, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Behavior/DA_Tarragon_Combat_Utility", 13, "BT_TimeSinceExecuted_2", "/Script/Angelscript.BT_TimeSinceExecuted", 68, "{\"ExpirationUtility\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 14, Value = 0, Interpolation = Cubic, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 16, Value = 1, Interpolation = Cubic, ArriveTangent = 0,43863878, LeaveTangent = 0,43863434 }\"]}}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Capabilities/FirePatches/DA_Tarragon_FirePatchesFX", 0, "DA_Tarragon_FirePatchesFX", "/Script/Angelscript.EffectDataAsset", 47, "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"AttachmentRule\":2,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Enemies/Tarragon/NS_Tarragon_Headless_Spray.NS_Tarragon_Headless_Spray\"}},\"AudioSettings\":{\"bAttachToComponent\":true,\"FadeOutTime\":2}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Capabilities/GrenadeLauncher/DA_Tarragon_GrenadeExplosion", 0, "DA_Tarragon_GrenadeExplosion", "/Script/Angelscript.EffectDataAsset", 450, "{\"NiagaraSettings\":{\"DefaultNiagaraSystem\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Enemies/Tarragon/NS_Tarragon_GrenadeExplosion.NS_Tarragon_GrenadeExplosion\"},\"SurfaceTypeMappings\":[{\"k\":\"SurfaceType9\",\"v\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Water/NS_WaterSplash_Medium_VT.NS_WaterSplash_Medium_VT\",\"bCastShadow\":false,\"bCanBePredicted\":true,\"NiagaraDataChannelAsset\":{\"refVal\":0,\"resolved\":null}}}]},\"AudioSettings\":{\"NormalOffset\":100,\"DefaultSound\":\"/Game/Pioneer/Audio/Explosions/Explosion_Airburst_Small.Explosion_Airburst_Small\",\"SurfaceTypeMappings\":[{\"k\":\"SurfaceType9\",\"v\":\"/Game/Pioneer/Audio/Explosions/Explosion_Water_Small.Explosion_Water_Small\"},{\"k\":\"SurfaceType6\",\"v\":\"/Game/Pioneer/Audio/Explosions/Explosion_Small_Metal.Explosion_Small_Metal\"},{\"k\":\"SurfaceType14\",\"v\":\"/Game/Pioneer/Audio/Explosions/Explosion_Small_Metal.Explosion_Small_Metal\"},{\"k\":\"SurfaceType15\",\"v\":\"/Game/Pioneer/Audio/Explosions/Explosion_Small_Metal.Explosion_Small_Metal\"},{\"k\":\"SurfaceType13\",\"v\":\"/Game/Pioneer/Audio/Explosions/Explosion_Small_Metal.Explosion_Small_Metal\"}],\"FadeOutTime\":10},\"DecalSettings\":{\"bAttachToComponent\":false,\"DefaultDecal\":{\"Material\":\"/Game/Pioneer/Effects/Materials/Generic/Decals/MI_FX_GrenadeScorchMark.MI_FX_GrenadeScorchMark\",\"DecalRadius\":\"Vector3D { X = 512, Y = 512, Z = 512 }\",\"LifeTime\":40,\"FadeOutTime\":5},\"SurfaceTypeMappings\":[{\"k\":\"SurfaceType9\",\"v\":{\"Material\":\"\",\"DecalRadius\":\"Vector3D { X = 256, Y = 128, Z = 128 }\",\"RandomScaleFactor\":1,\"bRandomRotation\":true,\"LifeTime\":0,\"FadeInTime\":0,\"FadeOutTime\":1,\"FadeScreenSize\":0.002,\"bPassRotationVectorsToMaterial\":false}}]},\"CameraShakeSettings\":{\"bEnableCameraShake\":true,\"CameraShakeClass\":{\"refVal\":-2,\"resolved\":\"/Game/Pioneer/Characters/Avatar/Animations/Prototype/CameraShakes/HECameraShake.HECameraShake_C\"},\"CameraShakeInnerRadius\":500,\"CameraShakeOuterRadius\":3000}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Capabilities/GrenadeLauncher/DA_Tarragon_GrenadeImpulse", 0, "DA_Tarragon_GrenadeImpulse", "/Script/Angelscript.EffectDataAsset", 275, "{\"NiagaraSettings\":{\"DefaultNiagaraSystem\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Enemies/Tarragon/NS_Tarragon_GrenadePopup.NS_Tarragon_GrenadePopup\"},\"SurfaceTypeMappings\":[{\"k\":\"SurfaceType9\",\"v\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Water/NS_WaterSplash_Medium_VT.NS_WaterSplash_Medium_VT\",\"bCastShadow\":false,\"bCanBePredicted\":true,\"NiagaraDataChannelAsset\":{\"refVal\":0,\"resolved\":null}}}]},\"AudioSettings\":{\"NormalOffset\":100,\"DefaultSound\":\"/Game/Pioneer/Audio/Drones/Tarragon/Tarragon_ScatterGrenade_Impulse.Tarragon_ScatterGrenade_Impulse\",\"FadeOutTime\":10},\"DecalSettings\":{\"bAttachToComponent\":false,\"DefaultDecal\":{\"DecalRadius\":\"Vector3D { X = 512, Y = 512, Z = 512 }\",\"LifeTime\":40,\"FadeOutTime\":5},\"SurfaceTypeMappings\":[{\"k\":\"SurfaceType9\",\"v\":{\"Material\":\"\",\"DecalRadius\":\"Vector3D { X = 256, Y = 128, Z = 128 }\",\"RandomScaleFactor\":1,\"bRandomRotation\":true,\"LifeTime\":0,\"FadeInTime\":0,\"FadeOutTime\":1,\"FadeScreenSize\":0.002,\"bPassRotationVectorsToMaterial\":false}}]},\"CameraShakeSettings\":{\"CameraShakeClass\":{\"refVal\":-2,\"resolved\":\"/Game/Pioneer/Characters/Avatar/Animations/Prototype/CameraShakes/HECameraShake.HECameraShake_C\"},\"CameraShakeInnerRadius\":500,\"CameraShakeOuterRadius\":5000}}"),
            new EnemiesBatchElevenDecodedExport("/Game/Pioneer/Enemies/Tarragon/Capabilities/GrenadeLauncher/DA_Tarragon_GrenadeLauncher_Prepare", 0, "DA_Tarragon_GrenadeLauncher_Prepare", "/Script/Angelscript.EffectDataAsset", 45, "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"AttachmentRule\":2},\"AudioSettings\":{\"bAttachToComponent\":true,\"DefaultSound\":\"/Game/Pioneer/Audio/Drones/Tarragon/Tarragon_ScatterGrenade_Launcher_Prepare.Tarragon_ScatterGrenade_Launcher_Prepare\",\"FadeOutTime\":2}}"));
}
