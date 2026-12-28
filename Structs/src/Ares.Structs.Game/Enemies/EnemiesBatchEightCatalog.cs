using System.Collections.Immutable;

namespace Ares.Structs.Game.Enemies;

/// <summary>
/// Verified cooked gameplay tag query extracted from an enemy data asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightTagQuery(
    int? TokenStreamVersion,
    ImmutableArray<string> TagDictionary,
    ImmutableArray<int> QueryTokenStream,
    string? UserDescription,
    string? AutoDescription);

/// <summary>
/// Export in enemies batch 8 whose cooked property schema could not be decoded.
/// Decoded properties remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightUndecodedExport(
    string PackagePath,
    int ExportIndex,
    string AssetName,
    string ExportPath,
    string ClassReference,
    int SerialSize,
    string PropertyError,
    string? Properties);

/// <summary>
/// Verified cooked persistence asset extracted from enemies batch 8.
/// </summary>
public sealed record EnemiesBatchEightPersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified cooked enemy type asset extracted from enemies batch 8.
/// Unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightEnemyTypeDefinition(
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
public sealed record EnemiesBatchEightAttributeEntry(
    string? IdentifierQueryName,
    EnemiesBatchEightTagQuery? IdentifierQuery,
    double? Health);

/// <summary>
/// Verified cooked damage balancing entry extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightDamageEntry(
    string? IdentifierQueryName,
    EnemiesBatchEightTagQuery? IdentifierQuery,
    int? DamageType,
    double? Damage);

/// <summary>
/// Verified cooked balancing summary extracted from an enemy balancing asset.
/// Absent optional fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightBalancingDefinition(
    string PackagePath,
    string AssetName,
    string EntryName,
    double? PullResistance,
    ImmutableArray<EnemiesBatchEightAttributeEntry> AttributeData,
    ImmutableArray<EnemiesBatchEightDamageEntry> DamageData,
    int ForceDataCount,
    int ForceDataConstantsCount,
    int ForceDataGrabsCount);

/// <summary>
/// Decoded export in enemies batch 8 with verbatim <c>PropertiesJson</c>.
/// Absent optional fields and unresolved object references remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnemiesBatchEightDecodedExport(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassReference,
    int SerialSize,
    string? PropertiesJson);

/// <summary>
/// Extracted catalog for <c>next-batch-enemies-8.json</c> (25 packages / 56 exports).
/// 34 exports decoded with <c>propertyError == null</c>; 22 exports remain undecoded with <see langword="null"/> properties.
/// </summary>
public static class EnemiesBatchEightCatalog
{
    /// <summary>Total number of packages in <c>next-batch-enemies-8.json</c>.</summary>
    public const int PackageCount = 25;

    /// <summary>Total number of exports across all 25 packages.</summary>
    public const int ExportCount = 56;

    /// <summary>Total number of exports with <c>propertyError == null</c>.</summary>
    public const int DecodedExportCount = 34;

    /// <summary>The 22 exports whose cooked schema could not be decoded; properties remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchEightUndecodedExport> UndecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchEightUndecodedExport>(
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 5, "DA_Pop_Alert_Utility", "/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility.DA_Pop_Alert_Utility", "/Script/EmbarkAI.BTUtilityCalculationData", 128, "No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_EnemyMetaData_RollBot_Pop", 1, "DA_EnemyMetaData_RollBot_Pop", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_EnemyMetaData_RollBot_Pop.DA_EnemyMetaData_RollBot_Pop", "/Script/EmbarkUI.UIMetaDataAsset", 14, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_AITemplate", 0, "DA_RollBot_Pop_AITemplate", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_AITemplate.DA_RollBot_Pop_AITemplate", "/Script/EmbarkAI.AITemplateDataAsset", 339, "No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 0, "DA_RollBot_Pop_Perception", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception", "/Script/EmbarkAI.ConstructablePerceptionServiceConfig", 126, "No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Damage_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Damage", 22, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Hearing_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Hearing", 13, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 3, "EmbarkAISenseConfig_Network_0", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Network_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Network", 16, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Network", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 4, "EmbarkAISenseConfig_Sight_0", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Sight_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 47, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 5, "EmbarkAISenseConfig_Sight_1", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Sight_1", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 47, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 6, "EmbarkAISenseConfig_Sight_2", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Sight_2", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 45, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception", 7, "EmbarkAISenseConfig_Touch_1", "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Perception.DA_RollBot_Pop_Perception:EmbarkAISenseConfig_Touch_1", "/Script/EmbarkAI.EmbarkAISenseConfig_Touch", 10, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 5, "DA_Boom_Alert_Utility", "/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility.DA_Boom_Alert_Utility", "/Script/EmbarkAI.BTUtilityCalculationData", 128, "No property chain is known for /Script/EmbarkAI.BTUtilityCalculationData", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_EnemyMetaData_Rollbot_Boom", 1, "DA_EnemyMetaData_Rollbot_Boom", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_EnemyMetaData_Rollbot_Boom.DA_EnemyMetaData_Rollbot_Boom", "/Script/EmbarkUI.UIMetaDataAsset", 14, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_AITemplate", 0, "DA_Rollbot_Boom_AITemplate", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_AITemplate.DA_Rollbot_Boom_AITemplate", "/Script/EmbarkAI.AITemplateDataAsset", 330, "No property chain is known for /Script/EmbarkAI.AITemplateDataAsset", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 0, "DA_Rollbot_Boom_Perception", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception", "/Script/EmbarkAI.ConstructablePerceptionServiceConfig", 121, "No property chain is known for /Script/EmbarkAI.ConstructablePerceptionServiceConfig", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 1, "EmbarkAISenseConfig_Damage_0", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Damage_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Damage", 16, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Damage", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 2, "EmbarkAISenseConfig_Hearing_0", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Hearing_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Hearing", 15, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Hearing", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 3, "EmbarkAISenseConfig_Network_0", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Network_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Network", 10, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Network", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 4, "EmbarkAISenseConfig_Sight_1", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Sight_1", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 45, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 5, "EmbarkAISenseConfig_Sight_2", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Sight_2", "/Script/EmbarkAI.EmbarkAISenseConfig_Sight", 49, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Sight", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception", 6, "EmbarkAISenseConfig_Touch_0", "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_Perception.DA_Rollbot_Boom_Perception:EmbarkAISenseConfig_Touch_0", "/Script/EmbarkAI.EmbarkAISenseConfig_Touch", 10, "No property chain is known for /Script/EmbarkAI.EmbarkAISenseConfig_Touch", null),
            new EnemiesBatchEightUndecodedExport("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_EnemyMetaData_RollBot_Normal", 1, "DA_EnemyMetaData_RollBot_Normal", "/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_EnemyMetaData_RollBot_Normal.DA_EnemyMetaData_RollBot_Normal", "/Script/EmbarkUI.UIMetaDataAsset", 14, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset", null));

    /// <summary>Verified enemy persistence definitions from batch 8.</summary>
    public static ImmutableArray<EnemiesBatchEightPersistenceDefinition> PersistenceDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchEightPersistenceDefinition>(
            new EnemiesBatchEightPersistenceDefinition("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Persistence", "DA_RollBot_Pop_Persistence", "Online.Enemy.Rollbot.Pop", -504231823),
            new EnemiesBatchEightPersistenceDefinition("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Persistence_Enemy_Rollbot_Boom", "DA_Persistence_Enemy_Rollbot_Boom", "Online.Enemy.Rollbot_Boom", -1780443771),
            new EnemiesBatchEightPersistenceDefinition("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_Persistence_Enemy_RollBot_Normal", "DA_Persistence_Enemy_RollBot_Normal", "Online.Enemy.RollBot.Normal", 1143392102));

    /// <summary>Verified enemy type definitions from batch 8; unresolved object imports remain <see langword="null"/>.</summary>
    public static ImmutableArray<EnemiesBatchEightEnemyTypeDefinition> EnemyTypeDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchEightEnemyTypeDefinition>(
            new EnemiesBatchEightEnemyTypeDefinition("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_EnemyType_RollBot_Pop", "DA_EnemyType_RollBot_Pop", null, -504231823, "Enemy.Pop.Explode", null, false, null, ImmutableArray.Create("Online.Release.Base"), 2, "{\"EnemyTypeClass\":\"/Game/Pioneer/Enemies/Pop/Pop/C_RollBot_Pop.C_RollBot_Pop_C\",\"EnemyTypeId\":-504231823,\"EnemyTag\":{\"TagName\":\"Enemy.Pop.Explode\"},\"AirStrikeSpawnEffect\":{\"EffectClass\":{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Effects/Blueprints/Enemies/BP_SmokeTrail_Drone.BP_SmokeTrail_Drone_C\"}},\"bMeleeVulnerable\":true,\"bCanFly\":false,\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Persistence.DA_RollBot_Pop_Persistence\"},\"Tags\":[\"Online.Release.Base\"],\"DevelopmentAvailability\":2}"),
            new EnemiesBatchEightEnemyTypeDefinition("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_EnemyType_Rollbot_Boom", "DA_EnemyType_Rollbot_Boom", null, -1780443771, "Enemy.HeavyRollbot.Boom", null, false, null, ImmutableArray.Create("Online.Release.1.17"), 2, "{\"EnemyTypeClass\":\"/Game/Pioneer/Enemies/RollBot/Boom/C_Rollbot_Boom.C_Rollbot_Boom_C\",\"EnemyTypeId\":-1780443771,\"EnemyTag\":{\"TagName\":\"Enemy.HeavyRollbot.Boom\"},\"AirStrikeSpawnEffect\":{\"EffectClass\":{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Effects/Blueprints/Enemies/BP_SmokeTrail_OrbitalStrike_Heavy.BP_SmokeTrail_OrbitalStrike_Heavy_C\"},\"EffectDuration\":2},\"bCanFly\":false,\"PersistenceDataAsset\":{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Persistence_Enemy_Rollbot_Boom.DA_Persistence_Enemy_Rollbot_Boom\"},\"Tags\":[\"Online.Release.1.17\"],\"DevelopmentAvailability\":2}"),
            new EnemiesBatchEightEnemyTypeDefinition("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_EnemyType_RollBot", "DA_EnemyType_RollBot", null, 1143392102, "Enemy.HeavyRollbot.Surveyor", null, false, null, ImmutableArray.Create("Online.Release.Base"), 2, "{\"EnemyTypeClass\":\"/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/C_RollBot_01_Blockout_Normal.C_RollBot_01_Blockout_Normal_C\",\"EnemyTypeId\":1143392102,\"EnemyTag\":{\"TagName\":\"Enemy.HeavyRollbot.Surveyor\"},\"bCanFly\":false,\"PersistenceDataAsset\":{\"refVal\":-7,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_Persistence_Enemy_RollBot_Normal.DA_Persistence_Enemy_RollBot_Normal\"},\"Tags\":[\"Online.Release.Base\"],\"DevelopmentAvailability\":2}"));

    /// <summary>Verified enemy balancing definitions from batch 8.</summary>
    public static ImmutableArray<EnemiesBatchEightBalancingDefinition> BalancingDefinitions { get; } =
        ImmutableArray.Create<EnemiesBatchEightBalancingDefinition>(
            new EnemiesBatchEightBalancingDefinition(
                "/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_Balancing_C_RollBot_Pop",
                "DA_Balancing_C_RollBot_Pop",
                "C_RollBot_Pop",
                1,
                ImmutableArray.Create<EnemiesBatchEightAttributeEntry>(
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 20),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Rollbot.Root", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Rollbot.Root"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Flap", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Flap"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Flap )"), 10),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Arm", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Arm"), ImmutableArray.Create(0, 1, 1, 1, 0), "", " ANY( Part.Decorator.ID.Arm )"), 20),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Head", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Head"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Head )"), 20)),
                ImmutableArray<EnemiesBatchEightDamageEntry>.Empty,
                2,
                2,
                1),
            new EnemiesBatchEightBalancingDefinition(
                "/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Balancing_C_Rollbot_Boom",
                "DA_Balancing_C_Rollbot_Boom",
                "C_Rollbot_Boom",
                2,
                ImmutableArray.Create<EnemiesBatchEightAttributeEntry>(
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 10),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Core )"), 150),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 150),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Rollbot.Root", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Rollbot.Root"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.Group.Indestructible", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Indestructible )"), 3000),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.Group.Relative.Middle", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Relative.Middle"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Relative.Middle )"), 150),
                    new EnemiesBatchEightAttributeEntry("", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Wheel"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Wheel )"), 85)),
                ImmutableArray<EnemiesBatchEightDamageEntry>.Empty,
                2,
                2,
                7),
            new EnemiesBatchEightBalancingDefinition(
                "/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_Balancing_C_RollBot_01_Blockout_Normal",
                "DA_Balancing_C_RollBot_01_Blockout_Normal",
                "C_RollBot_01_Blockout_Normal",
                3,
                ImmutableArray.Create<EnemiesBatchEightAttributeEntry>(
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Armor.Heavy", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Heavy"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 37),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Armor.Light", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Armor.Light"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 14),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.Group.Indestructible", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.Group.Indestructible"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.Group.Indestructible )"), 1000),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Core", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Core"), ImmutableArray.Create(0, 1, 2, 1, 0), "", " ALL( Part.Decorator.ID.Core )"), 1300),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Frame", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Frame"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 257),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Rollbot.Root", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Rollbot.Root"), ImmutableArray.Create(0, 1, 2, 1, 0), "", ""), 1000),
                    new EnemiesBatchEightAttributeEntry("Part.Decorator.ID.Antenna", new EnemiesBatchEightTagQuery(0, ImmutableArray.Create("Part.Decorator.ID.Antenna"), ImmutableArray.Create(0, 1, 1, 1, 0), "", " ANY( Part.Decorator.ID.Antenna )"), 100)),
                ImmutableArray<EnemiesBatchEightDamageEntry>.Empty,
                2,
                2,
                2));

    /// <summary>All remaining decoded exports from batch 8 with verbatim <c>PropertiesJson</c>.</summary>
    public static ImmutableArray<EnemiesBatchEightDecodedExport> DecodedExports { get; } =
        ImmutableArray.Create<EnemiesBatchEightDecodedExport>(
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 0, "BT_AlertnessUtility_0", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 1, "BT_AlertnessUtility_1", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 1, Value = 0,5, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 2, "BT_AlertnessUtility_2", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,5, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 10, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 3, "BT_AlertnessUtility_3", "/Script/Angelscript.BT_AlertnessUtility", 150, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = -0,0012904406, Value = -0,003743291, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 0,02551186, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,55, Value = 1,0108888, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,61, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DA_Pop_Alert_Utility", 4, "BT_TargetSenseUtility_1", "/Script/Angelscript.BT_TargetSenseUtility", 96, "{\"TimeSinceSensed\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,25, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_EnemyMetaData_RollBot_Pop", 0, "UIEnemyMetaDataItem_0", "/Script/Angelscript.UIEnemyMetaDataItem", 69, "{\"PersistenceDataAsset\":{\"refVal\":-9,\"resolved\":\"/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_Persistence.DA_RollBot_Pop_Persistence\"},\"EnemyIcon\":{\"refVal\":-12,\"resolved\":\"/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Pop.T_UI_Ping_Enemy_Pop\"},\"EnemyImage\":\"/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Pop.T_UI_ARC_Pop\",\"EnemyName\":\"\"}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Pop/DataAssets/DA_RollBot_Pop_PartScavenge", 0, "DA_RollBot_Pop_PartScavenge", "/Script/Angelscript.PartScavengeSetup", 130, "{\"Definitions\":[{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.Group.Scavenge\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Scavenge Part\",\"AutoDescription\":\" ALL( Part.Decorator.Group.Scavenge )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":false,\"TimeToScavenge\":0.1,\"Quests\":[{\"refVal\":-4,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Pop.DA_InteractQuest_LootArc_Pop\"},{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"}]}]}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/Pop/Shared/DataAssets/DA_PopShared_Dismemberment_AttachedFrame", 0, "DA_PopShared_Dismemberment_AttachedFrame", "/Script/Angelscript.DismembermentSetup", 325, "{\"DefaultDismembermentDefinition\":{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":true,\"PartQuery\":{\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Frame\"}],\"UserDescription\":\"Frame\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Frame )\"},\"StaggeredIndirectDestructionProbability\":0},\"DismembermentDefinitions\":[{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":true,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.Group.Scavenge\"},{\"TagName\":\"Part.Decorator.ID.Head\"}],\"QueryTokenStream\":[0,1,2,2,0,1],\"UserDescription\":\"Scavengeable Part\",\"AutoDescription\":\" ALL( Part.Decorator.Group.Scavenge,\\n Part.Decorator.ID.Head )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":3.3}}},{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":true,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.HeadPivot\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Head Pivot\",\"AutoDescription\":\" ALL( Part.Decorator.ID.HeadPivot )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":3.3}}}]}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 0, "BT_AlertnessUtility_0", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 1, "BT_AlertnessUtility_1", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 1, Value = 0,5, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 2, "BT_AlertnessUtility_2", "/Script/Angelscript.BT_AlertnessUtility", 95, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,5, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 10, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 3, "BT_AlertnessUtility_3", "/Script/Angelscript.BT_AlertnessUtility", 150, "{\"AlertnessCurve\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = -0,0012904406, Value = -0,003743291, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 0,02551186, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,2, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,55, Value = 1,0108888, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,61, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/Behavior/DA_Boom_Alert_Utility", 4, "BT_TargetSenseUtility_1", "/Script/Angelscript.BT_TargetSenseUtility", 96, "{\"TimeSinceSensed\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,1, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0,25, Value = 0, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"SpecificSense\":5}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_Dismemberment_CenterChainAttached", 0, "DA_Boom_Dismemberment_CenterChainAttached", "/Script/Angelscript.DismembermentSetup", 296, "{\"DefaultDismembermentDefinition\":{\"ProbabilityOfBreakingOff\":1,\"StaggeredIndirectDestructionProbability\":0},\"DismembermentDefinitions\":[{\"ProbabilityOfBreakingOff\":0,\"bStayAttachedEvenIfDirectlyDestroyed\":true,\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Frame\"},{\"TagName\":\"Part.Decorator.ID.Hull\"},{\"TagName\":\"Part.Decorator.ID.HeadPivot\"}],\"QueryTokenStream\":[0,1,1,3,0,1,2],\"UserDescription\":\"Frame-HeadPivot-Hull chain\",\"AutoDescription\":\" ANY( Part.Decorator.ID.Frame,\\n Part.Decorator.ID.Hull,\\n Part.Decorator.ID.HeadPivot )\"},\"StaggeredIndirectDestructionProbability\":0,\"StaggeredIndirectDestructionTimeRange\":{\"LowerBound\":{\"Type\":0,\"Value\":0.2},\"UpperBound\":{\"Type\":0,\"Value\":3.3}}}],\"PartsToObliterateWhenDestroyed\":{\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Wheel\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Wheel-Proxy-Parts\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Wheel )\"}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 0, "BalancingModule_0", "/Script/Angelscript.BalancingModule", 61, "{\"StabilityAcceptableSettle\":0.2,\"MaximumStabilityVelocity\":3,\"StabilityDistance\":140,\"AlwaysActivateWithTag\":{\"TagName\":\"Animation.Constructable.Rollbot.Unfold\"},\"bAlwaysBalanceRoll\":true,\"AlwaysBalanceForceMultiplier\":0.5,\"ThrusterCapacityScaling\":{\"OnThrusterLossConvergenceTimeIncrease\":{\"EditorCurveData\":{}}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 1, "BodyTurningModule_0", "/Script/Angelscript.BodyTurningModule", 33, "{\"TurnAcceptableSettle\":0.1,\"MaximumTurningVelocity\":6,\"bConstraintToAgentRotatorZ\":false,\"CompareAngularVelocityAroundUpVectorFraction\":1}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 2, "DA_Boom_GroundPhysicsMovementSettings", "/Script/Angelscript.GroundPhysicsMovementSettingsDataAsset", 308, "{\"SpeedMatrix\":[{\"k\":\"EAIMovementSpeed::VerySlow\",\"v\":320},{\"k\":\"EAIMovementSpeed::Slow\",\"v\":360},{\"k\":\"EAIMovementSpeed::Normal\",\"v\":400},{\"k\":\"EAIMovementSpeed::Fast\",\"v\":1000},{\"k\":\"EAIMovementSpeed::VeryFast\",\"v\":1400}],\"MovementForceApplicationOffset\":\"Vector3D { X = 0, Y = 0, Z = 63 }\",\"bForcePointFixedToBody\":false,\"bConstrainAgentForwardToGround\":true,\"AcceptableStabilityDirections\":[\"Rotator { Pitch = 0, Yaw = 0, Roll = 0 }\",\"Rotator { Pitch = -120, Yaw = 0, Roll = 0 }\",\"Rotator { Pitch = 120, Yaw = 0, Roll = 0 }\"],\"bAllowStabilityDirectionsUpsideDown\":false,\"MaxReachableHeight\":100,\"MaxComfortableGroundHeight\":70,\"MinComfortableGroundHeight\":20,\"DurationUntilConsideredStuck\":3,\"TraceModule\":{\"refVal\":6,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings.DA_Boom_GroundPhysicsMovementSettings:TriangleTraceModule_0\"},\"MomentumModule\":{\"refVal\":4,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings.DA_Boom_GroundPhysicsMovementSettings:LinearMomentumPidModule_0\"},\"StabilityModule\":{\"refVal\":1,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings.DA_Boom_GroundPhysicsMovementSettings:BalancingModule_0\"},\"TurningModule\":{\"refVal\":2,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings.DA_Boom_GroundPhysicsMovementSettings:BodyTurningModule_0\"},\"CustomModules\":[{\"refVal\":5,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings.DA_Boom_GroundPhysicsMovementSettings:SpinToLiftModule_0\"}],\"SurfaceTrackKind\":4,\"SurfaceTrackWidthCm\":70,\"bAdjustSurfaceTrackFromAlertness\":true,\"SurfaceTrackAlertnessDefinitions\":[{\"k\":\"EAIAlertness::InCombat\",\"v\":{\"TrackWidthMultiplier\":1.4,\"bBlotsWhenEntered\":true,\"SeamBlotSizeMultiplier\":1.65}}]}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 3, "LinearMomentumPidModule_0", "/Script/Angelscript.LinearMomentumPidModule", 364, "{\"bAdjustSpeedBasedOnCurve\":true,\"CurvatureInput\":\"System.Double[]\",\"SpeedAdjustmentOutput\":\"System.Double[]\",\"bAdjustSpeedBasedOnHeightDeltaSlope\":true,\"HeightSlopeToSpeedAdjustment\":{\"EditorCurveData\":{\"Keys\":[\"FloatCurveKey { Time = -44,838963, Value = 0,8969, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = -28,432585, Value = 0,93649995, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = -15, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 0, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 5, Value = 1, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 10, Value = 0,95, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 25, Value = 0,4, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\",\"FloatCurveKey { Time = 35, Value = 0,3, Interpolation = Linear, ArriveTangent = 0, LeaveTangent = 0 }\"]}},\"RequiredUpAngle\":100,\"GravityAssist\":0.5,\"DecelerationDistanceModifier\":0.4,\"PidKP\":2,\"PidKI\":1.7,\"PidKD\":0.2,\"PidMaxOutput\":3500,\"bUseFacingAngleMultiplier\":true,\"bAllowBidirectionalFacing\":true,\"MinFacingAngleDiff\":10,\"MaxFacingAngleDiff\":60,\"MinFacingRadiansDiff\":0.1745329238474369,\"MaxFacingRadiansDiff\":1.0471975430846214,\"ThrusterCapacityScaling\":{\"OnThrusterLossConvergenceTimeIncrease\":{\"EditorCurveData\":{}}}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 4, "SpinToLiftModule_0", "/Script/Angelscript.SpinToLiftModule", 6, "{}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Boom_GroundPhysicsMovementSettings", 5, "TriangleTraceModule_0", "/Script/Angelscript.TriangleTraceModule", 14, "{\"CacheDistanceSquared\":1600}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_EnemyMetaData_Rollbot_Boom", 0, "UIEnemyMetaDataItem_0", "/Script/Angelscript.UIEnemyMetaDataItem", 70, "{\"PersistenceDataAsset\":{\"refVal\":-9,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Persistence_Enemy_Rollbot_Boom.DA_Persistence_Enemy_Rollbot_Boom\"},\"EnemyIcon\":{\"refVal\":-12,\"resolved\":\"/Game/Pioneer/UI/Assets/Enemies/T_UI_Ping_Enemy_Boom.T_UI_Ping_Enemy_Boom\"},\"EnemyImage\":\"/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Comet.T_UI_ARC_Comet\",\"EnemyName\":\"\"}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Boom/DataAssets/DA_Rollbot_Boom_PartScavenge", 0, "DA_Rollbot_Boom_PartScavenge", "/Script/Angelscript.PartScavengeSetup", 245, "{\"Definitions\":[{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.Group.Scavenge\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Scavenge Part\",\"AutoDescription\":\" ALL( Part.Decorator.Group.Scavenge )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":false,\"TimeToScavenge\":0.1,\"Quests\":[{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"},{\"refVal\":-4,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Comet.DA_InteractQuest_LootArc_Comet\"}]},{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Core\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Core - Optional\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Core )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":true,\"TimeToScavenge\":0.1,\"Quests\":[{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"},{\"refVal\":-4,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Comet.DA_InteractQuest_LootArc_Comet\"}]}]}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_EnemyMetaData_RollBot_Normal", 0, "UIEnemyMetaDataItem_96", "/Script/Angelscript.UIEnemyMetaDataItem", 73, "{\"PersistenceDataAsset\":{\"refVal\":-9,\"resolved\":\"/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_Persistence_Enemy_RollBot_Normal.DA_Persistence_Enemy_RollBot_Normal\"},\"EnemyIcon\":{\"refVal\":-12,\"resolved\":\"/Game/Pioneer/Core/UI/UI_Elements/Icons/Enemies/T_UI_Ping_Enemy_Rollbot.T_UI_Ping_Enemy_Rollbot\"},\"EnemyImage\":\"/Game/Pioneer/UI/Assets/Images/ARC/T_UI_ARC_Rollbot.T_UI_ARC_Rollbot\",\"EnemyName\":\"\"}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_Extractor_Surveyor_Beam_Additive", 0, "DA_Extractor_Surveyor_Beam_Additive", "/Script/Angelscript.EffectDataAsset", 62, "{\"NiagaraSettings\":{\"bAttachToComponent\":true,\"AttachmentRule\":2,\"DefaultNiagaraSystem\":{\"NiagaraSystem\":\"/Game/Pioneer/Effects/Systems/Gameplay/WorldActivities/Extractor/NS_Extractor_Surveyor_Beam_Additive.NS_Extractor_Surveyor_Beam_Additive\",\"bCanBePredicted\":false},\"bForceDestroyOnStop\":true},\"AudioSettings\":{\"DefaultSound\":\"/Game/Pioneer/Audio/Interactables/Extractor/Extractor_LaserBeacon.Extractor_LaserBeacon\"}}"),
            new EnemiesBatchEightDecodedExport("/Game/Pioneer/Enemies/RollBot/Rollbot_Normal_Version/DataAssets/DA_PartScavengeSetup_Rollbot", 0, "DA_PartScavengeSetup_Rollbot", "/Script/Angelscript.PartScavengeSetup", 222, "{\"Definitions\":[{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Frame\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Frame\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Frame )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":false,\"TimeToScavenge\":0.10000000149011612,\"Quests\":[{\"refVal\":-5,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rollbot_Frame.DA_InteractQuest_LootArc_Rollbot_Frame\"},{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"}]},{\"PartQuery\":{\"TokenStreamVersion\":0,\"TagDictionary\":[{\"TagName\":\"Part.Decorator.ID.Armor\"}],\"QueryTokenStream\":[0,1,2,1,0],\"UserDescription\":\"Armor\",\"AutoDescription\":\" ALL( Part.Decorator.ID.Armor )\"},\"InteractionSemanticTag\":{\"TagName\":\"Interaction.Semantic.LootContainer.Arc\"},\"PromptPositioningMethod\":8,\"bUseStrictMatching\":false,\"TimeToScavenge\":0.10000000149011612,\"Quests\":[{\"refVal\":-4,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rollbot_Armor.DA_InteractQuest_LootArc_Rollbot_Armor\"},{\"refVal\":-3,\"resolved\":\"/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Any.DA_InteractQuest_LootArc_Any\"}]}]}"));
}
