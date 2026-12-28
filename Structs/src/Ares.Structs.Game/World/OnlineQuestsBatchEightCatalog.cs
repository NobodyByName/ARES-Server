using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_InteractQuest_Loot*</c> asset under <c>/Game/Pioneer/Online/Quests/</c>
/// in batch 8.
/// </summary>
public sealed record OnlineQuestBatchEightDefinition(
    string AssetName,
    string DataAssetPackage,
    string Name,
    string IdentifierTag,
    int AssetId,
    bool? LimitInteractionToQuestHavers);

/// <summary>
/// Verified online interact quest loot definitions (batch 8) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_InteractQuest_Loot*</c> assets decoded with <c>schemaStatus: complete</c>;
/// absent <c>bLimitInteractionToQuestHavers</c> fields are preserved explicitly as <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatchEightCatalog
{
    /// <summary><c>DA_InteractQuest_LootArc_Pop</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcPop { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Pop",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Pop",
        Name: "LootArcPop",
        IdentifierTag: "Online.Quest.Interact.LootArc.Pop",
        AssetId: 1427291136,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Rocketeer_Frame</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcRocketeerFrame { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Rocketeer_Frame",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rocketeer_Frame",
        Name: "LootArcRocketeerFrame",
        IdentifierTag: "Online.Quest.Interact.LootArc.Rocketeer.Frame",
        AssetId: 1067746276,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Rocketeer_Thruster</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcRocketeerThruster { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Rocketeer_Thruster",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rocketeer_Thruster",
        Name: "LootArcRocketeerThruster",
        IdentifierTag: "Online.Quest.Interact.LootArc.Rocketeer.Thruster",
        AssetId: 1661026164,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Rollbot_Armor</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcRollbotArmor { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Rollbot_Armor",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rollbot_Armor",
        Name: "LootArcRollbotArmor",
        IdentifierTag: "Online.Quest.Interact.LootArc.Rollbot.Armor",
        AssetId: 849534909,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Rollbot_Frame</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcRollbotFrame { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Rollbot_Frame",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Rollbot_Frame",
        Name: "LootArcRollbotFrame",
        IdentifierTag: "Online.Quest.Interact.LootArc.Rollbot.Frame",
        AssetId: 2035221392,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Runner</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcRunner { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Runner",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Runner",
        Name: "LootArcRunner",
        IdentifierTag: "Online.Quest.Interact.LootArc.Runner",
        AssetId: -813073353,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Sentinel_01</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcSentinel01 { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Sentinel_01",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Sentinel_01",
        Name: "LootArcSentinel",
        IdentifierTag: "Online.Quest.Interact.LootArc.Sentinel",
        AssetId: -1411691521,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Snitch</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcSnitch { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Snitch",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Snitch",
        Name: "LootArcSnitch",
        IdentifierTag: "Online.Quest.Interact.LootArc.Snitch",
        AssetId: -1629897538,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Spearmint_Core</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcSpearmintCore { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Spearmint_Core",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Spearmint_Core",
        Name: "LootArcSpearmintCore",
        IdentifierTag: "Online.Quest.Interact.LootArc.Spearmint.Core",
        AssetId: -260647828,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Spearmint_Leg</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcSpearmintLeg { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Spearmint_Leg",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Spearmint_Leg",
        Name: "LootArcSpearmintLeg",
        IdentifierTag: "Online.Quest.Interact.LootArc.Spearmint.Leg",
        AssetId: -1696612279,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Tarragon_Frame</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcTarragonFrame { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Tarragon_Frame",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Tarragon_Frame",
        Name: "LootArcTarragonFrame",
        IdentifierTag: "Online.Quest.Interact.LootArc.Tarragon.Frame",
        AssetId: 576282225,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Tarragon_Head</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcTarragonHead { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Tarragon_Head",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Tarragon_Head",
        Name: "LootArcTarragonHead",
        IdentifierTag: "Online.Quest.Interact.LootArc.Tarragon.Head",
        AssetId: -48722378,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Tarragon_Legs</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcTarragonLegs { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Tarragon_Legs",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Tarragon_Legs",
        Name: "LootArcTarragonLegs",
        IdentifierTag: "Online.Quest.Interact.LootArc.Tarragon.Legs",
        AssetId: 24680907,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Tick</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcTick { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Tick",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Tick",
        Name: "LootArcTick",
        IdentifierTag: "Online.Quest.Interact.LootArc.Tick",
        AssetId: -1415834514,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Turret</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcTurret { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Turret",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Turret",
        Name: "LootArcTurret",
        IdentifierTag: "Online.Quest.Interact.LootArc.Turret",
        AssetId: 1279035360,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootArc_Wasp</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootArcWasp { get; } = new(
        AssetName: "DA_InteractQuest_LootArc_Wasp",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootArc_Wasp",
        Name: "LootArcWasp",
        IdentifierTag: "Online.Quest.Interact.LootArc.Wasp",
        AssetId: -1285097759,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootBackpack</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootBackpack { get; } = new(
        AssetName: "DA_InteractQuest_LootBackpack",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootBackpack",
        Name: "LootBackpack",
        IdentifierTag: "Online.Quest.Interact.LootBackpack",
        AssetId: -270966252,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootCandleberryBush</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootCandleberryBush { get; } = new(
        AssetName: "DA_InteractQuest_LootCandleberryBush",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootCandleberryBush",
        Name: "LootCandleberryBush",
        IdentifierTag: "Online.Quest.Interact.LootCandleberryBush",
        AssetId: 1884520829,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootCars</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootCars { get; } = new(
        AssetName: "DA_InteractQuest_LootCars",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootCars",
        Name: "LootCars",
        IdentifierTag: "Online.Quest.Interact.LootCars",
        AssetId: 572030064,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootComputers</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootComputers { get; } = new(
        AssetName: "DA_InteractQuest_LootComputers",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootComputers",
        Name: "LootComputers",
        IdentifierTag: "Online.Quest.Interact.LootComputers",
        AssetId: 878868533,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootDownedCargo</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootDownedCargo { get; } = new(
        AssetName: "DA_InteractQuest_LootDownedCargo",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootDownedCargo",
        Name: "LootDownedCargo",
        IdentifierTag: "Online.Quest.Interact.LootDownedCargo",
        AssetId: -1196180534,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootFrozenRaiderCaches</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootFrozenRaiderCaches { get; } = new(
        AssetName: "DA_InteractQuest_LootFrozenRaiderCaches",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootFrozenRaiderCaches",
        Name: "LootFrozenRaiderCache",
        IdentifierTag: "Online.Quest.Interact.LootFrozenRaiderCache",
        AssetId: 176884903,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootHusk_Any</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootHuskAny { get; } = new(
        AssetName: "DA_InteractQuest_LootHusk_Any",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootHusk_Any",
        Name: "LootHuskAny",
        IdentifierTag: "Online.Quest.Interact.LootHusk",
        AssetId: -552626417,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootHusk_Baron</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootHuskBaron { get; } = new(
        AssetName: "DA_InteractQuest_LootHusk_Baron",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootHusk_Baron",
        Name: "LootHuskBaron",
        IdentifierTag: "Online.Quest.Interact.LootHusk.Baron",
        AssetId: 1523642098,
        LimitInteractionToQuestHavers: null);

    /// <summary><c>DA_InteractQuest_LootHusk_Rocketeer</c>.</summary>
    public static OnlineQuestBatchEightDefinition LootHuskRocketeer { get; } = new(
        AssetName: "DA_InteractQuest_LootHusk_Rocketeer",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/DA_InteractQuest_LootHusk_Rocketeer",
        Name: "LootHuskRocketeer",
        IdentifierTag: "Online.Quest.Interact.LootHusk.Rocketeer",
        AssetId: -2080558679,
        LimitInteractionToQuestHavers: null);

    /// <summary>All twenty-five extracted <c>DA_InteractQuest_Loot*</c> definitions in batch 8.</summary>
    public static ImmutableArray<OnlineQuestBatchEightDefinition> All { get; } = [
        LootArcPop,
        LootArcRocketeerFrame,
        LootArcRocketeerThruster,
        LootArcRollbotArmor,
        LootArcRollbotFrame,
        LootArcRunner,
        LootArcSentinel01,
        LootArcSnitch,
        LootArcSpearmintCore,
        LootArcSpearmintLeg,
        LootArcTarragonFrame,
        LootArcTarragonHead,
        LootArcTarragonLegs,
        LootArcTick,
        LootArcTurret,
        LootArcWasp,
        LootBackpack,
        LootCandleberryBush,
        LootCars,
        LootComputers,
        LootDownedCargo,
        LootFrozenRaiderCaches,
        LootHuskAny,
        LootHuskBaron,
        LootHuskRocketeer,
    ];
}
