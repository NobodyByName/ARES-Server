using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.Loot;

/// <summary>A weighted target stack count entry from <c>StaticLootSpawnTargetStacks</c>.</summary>
/// <param name="Target">Target number of item stacks to spawn.</param>
/// <param name="Weight">Relative selection weight.</param>
public sealed record LootStackTargetWeight(int Target, int Weight);

/// <summary>
/// Verified cooked properties for a world loot container Blueprint; fields not serialized on the export, inherited without
/// override, or behind unsupported struct layouts stay <c>null</c> (or empty arrays).
/// </summary>
/// <param name="Blueprint">Unreal package path of the container Blueprint.</param>
/// <param name="ClassPath">Blueprint generated class path (<c>Package.Name_C</c>).</param>
/// <param name="ParentBlueprint">Unreal package path of the parent Blueprint, or null for the root base class.</param>
/// <param name="OpenTimeSeconds">Serialized <c>ItemContainerComponent.OpenTime</c> override in seconds, or null.</param>
/// <param name="HoldDurationSeconds">Serialized <c>LootInteractionComponent.HoldDuration</c> override in seconds, or null.</param>
/// <param name="Acquisition">Serialized <c>LootInteractionComponent.LootAcquisitionMethod</c> override, or null.</param>
/// <param name="InstantLoot">Serialized <c>bInstantLoot</c> override on the CDO, or null.</param>
/// <param name="InteractionType">Serialized <c>LootInteractionComponent.InteractionType</c> override, or null.</param>
/// <param name="AlignmentTimeSeconds">Serialized <c>LootInteractionComponent.AlignmentTime</c> override in seconds, or null.</param>
/// <param name="InteractionAngleMultiplier">Serialized <c>LootInteractionComponent.InteractionAngleMultiplier</c>, or null.</param>
/// <param name="TraceVisibilityOptions">Serialized <c>LootInteractionComponent.TraceVisibilityOptions</c>, or null.</param>
/// <param name="DynamicLootTypeTag">Serialized <c>ItemContainerComponent.DynamicLootType.TagName</c>, or null.</param>
/// <param name="StaticLootSpawnTargetStacks">Serialized <c>ItemContainerComponent.StaticLootSpawnTargetStacks</c> entries.</param>
/// <param name="DispenserLocationsCm">Serialized <c>LootInteractionComponent.DispenserLocations</c> offsets, in centimetres.</param>
/// <param name="PromptTextKey">String table key for <c>LootInteractionComponent.PromptText</c>, or null.</param>
/// <param name="SearchPromptTextKey">String table key for <c>LootInteractionComponent.SearchPromptText</c>, or null.</param>
/// <param name="AnimationContainerPath">Asset path of <c>LootInteractionComponent.AnimationContainer</c>, or null.</param>
/// <param name="OpeningSoundPath">Asset path of <c>ItemContainerComponent.OpeningSound</c>, or null.</param>
/// <param name="OpenedSoundPath">Asset path of <c>ItemContainerComponent.OpenedSound</c>, or null.</param>
/// <param name="SearchingSoundPath">Asset path of <c>ItemContainerComponent.SearchingSound</c>, or null (including explicit null overrides).</param>
/// <param name="DepositSoundPath">Asset path of <c>ItemContainerComponent.DepositSound</c>, or null.</param>
/// <param name="SoundOffsetCm">Serialized <c>ItemContainerComponent.SoundOffset</c>, in centimetres, or null.</param>
/// <param name="PingInfoDataAssetPath">Asset path of <c>PioneerPingInfoComponent.PingInfoDataAsset</c>, or null.</param>
/// <param name="QuestAssetPaths">Asset paths of <c>SearchInteractQuestComponent.Quests</c>.</param>
/// <param name="InteractionRelativeLocationCm">Serialized <c>LootInteractionComponent.RelativeLocation</c>, in centimetres, or null.</param>
/// <param name="InteractionRelativeYawDegrees">Serialized <c>LootInteractionComponent.RelativeRotation.Yaw</c>, in degrees, or null.</param>
/// <param name="HasPartialReadGaps">True when one or more exports in the Blueprint stopped decoding on an unsupported layout.</param>
public sealed record WorldLootContainerDefinition(
    string Blueprint,
    string ClassPath,
    string? ParentBlueprint,
    double? OpenTimeSeconds,
    double? HoldDurationSeconds,
    LootAcquisitionMethod? Acquisition,
    bool? InstantLoot,
    int? InteractionType,
    double? AlignmentTimeSeconds,
    double? InteractionAngleMultiplier,
    int? TraceVisibilityOptions,
    string? DynamicLootTypeTag,
    ImmutableArray<LootStackTargetWeight> StaticLootSpawnTargetStacks,
    ImmutableArray<Vector3D> DispenserLocationsCm,
    string? PromptTextKey,
    string? SearchPromptTextKey,
    string? AnimationContainerPath,
    string? OpeningSoundPath,
    string? OpenedSoundPath,
    string? SearchingSoundPath,
    string? DepositSoundPath,
    Vector3D? SoundOffsetCm,
    string? PingInfoDataAssetPath,
    ImmutableArray<string> QuestAssetPaths,
    Vector3D? InteractionRelativeLocationCm,
    double? InteractionRelativeYawDegrees,
    bool HasPartialReadGaps);

/// <summary>
/// Verified world loot container Blueprint definitions extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Unread, unset, and inherited fields without explicit overrides are intentionally left <c>null</c>.
/// </summary>
public static class WorldLootContainers
{
    private const string BaseSalvageBlueprint = "/Game/Pioneer/Items/LootSpawners/SalvageContainers/BP_SalvageContainer";
    private const string NatureSalvageBlueprint = "/Game/Pioneer/Items/LootSpawners/SalvageContainers/BP_NatureSalvageContainer";
    private const string SearchNatureQuest = "/Game/Pioneer/Online/Quests/DA_InteractQuest_SearchNature.DA_InteractQuest_SearchNature";
    private const string HarvestPlantsQuest = "/Game/Pioneer/Online/Quests/DA_InteractQuest_HarvestPlants.DA_InteractQuest_HarvestPlants";
    private const string SearchContainerQuest = "/Game/Pioneer/Online/Quests/DA_InteractQuest_SearchContainer.DA_InteractQuest_SearchContainer";
    private const string KickTreeSound = "/Game/Pioneer/Audio/Character/Movement/Melee/MeleeAttack_Kick_Tree.MeleeAttack_Kick_Tree";
    private const string HarvestablePingInfo = "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_HarvestableContainer.DA_PingInfo_HarvestableContainer";
    private const string ComputerSmallCompleteSound = "/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_ComputerSmall_Complete.Scavenge_ComputerSmall_Complete";
    private const string DroneSmallSearchSound = "/Game/Pioneer/Audio/Interactables/Scavenging/SearchContainer_DroneSmall.SearchContainer_DroneSmall";

    /// <summary>Asset path of the tree-kick interaction animation container (<c>DA_InteractionAnimation_Kick</c>).</summary>
    public const string KickAnimationContainerPath = "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_Kick.DA_InteractionAnimation_Kick";

    /// <summary>Asset path of the pry-from-above interaction animation container (<c>DA_InteractionAnimation_PryFromAbove</c>).</summary>
    public const string PryFromAboveAnimationContainerPath = "/Game/Pioneer/Characters/Avatar/Animations/DataAssets/DA_InteractionAnimation_PryFromAbove.DA_InteractionAnimation_PryFromAbove";

    /// <summary>Base parent Blueprint defaults (<c>BP_SalvageContainer</c>).</summary>
    public static WorldLootContainerDefinition BaseSalvageContainerDefaults { get; } = new(
        Blueprint: BaseSalvageBlueprint,
        ClassPath: BaseSalvageBlueprint + ".BP_SalvageContainer_C",
        ParentBlueprint: null,
        OpenTimeSeconds: null,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: null,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm: [],
        PromptTextKey: null,
        SearchPromptTextKey: null,
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: null,
        SearchingSoundPath: "/Game/Pioneer/Audio/Interactables/Scavenging/SearchContainer_Loop.SearchContainer_Loop",
        DepositSoundPath: "/Game/Pioneer/Audio/Inventory/Container_Stash_Item.Container_Stash_Item",
        SoundOffsetCm: null,
        PingInfoDataAssetPath: "/Game/Pioneer/Core/Gameplay/Ping/DA_PingInfo_GenericContainer.DA_PingInfo_GenericContainer",
        QuestAssetPaths: [SearchContainerQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: true);

    /// <summary>Nature parent Blueprint defaults (<c>BP_NatureSalvageContainer</c>).</summary>
    public static WorldLootContainerDefinition NatureSalvageContainerDefaults { get; } = new(
        Blueprint: NatureSalvageBlueprint,
        ClassPath: NatureSalvageBlueprint + ".BP_NatureSalvageContainer_C",
        ParentBlueprint: BaseSalvageBlueprint,
        OpenTimeSeconds: 3.0,
        HoldDurationSeconds: 3.0,
        Acquisition: LootAcquisitionMethod.AutoFill,
        InstantLoot: true,
        InteractionType: 1,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: null,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm: [],
        PromptTextKey: "ID_INTERACTION_HARVEST",
        SearchPromptTextKey: "ID_INTERACTION_HARVEST",
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: "/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Complete.Scavenge_Plant_Complete",
        SearchingSoundPath: "/Game/Pioneer/Audio/Interactables/Scavenging/Scavenge_Plant_Loop.Scavenge_Plant_Loop",
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [SearchNatureQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: false);

    /// <summary>Verified properties for <c>BP_SalvageContainer_Apricot</c>.</summary>
    public static WorldLootContainerDefinition Apricot { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/ApricotTree_01/BP_SalvageContainer_Apricot",
        ClassPath: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/ApricotTree_01/BP_SalvageContainer_Apricot.BP_SalvageContainer_Apricot_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: null,
        HoldDurationSeconds: 0.6,
        Acquisition: LootAcquisitionMethod.Dispenser,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: 9,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm:
        [
            new Vector3D(91.011337, 1.47268, 105.0),
            new Vector3D(-107.767266, -11.908817, 150.416759),
            new Vector3D(61.719418, -114.333884, 100.0),
        ],
        PromptTextKey: null,
        SearchPromptTextKey: "ID_INTERACTION_INTERACT",
        AnimationContainerPath: KickAnimationContainerPath,
        OpeningSoundPath: KickTreeSound,
        OpenedSoundPath: null,
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [SearchNatureQuest, HarvestPlantsQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: false);

    /// <summary>Verified properties for <c>BP_SalvageContainer_Lemon</c>.</summary>
    public static WorldLootContainerDefinition Lemon { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/LemonTree_01/BP_SalvageContainer_Lemon",
        ClassPath: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/LemonTree_01/BP_SalvageContainer_Lemon.BP_SalvageContainer_Lemon_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: null,
        HoldDurationSeconds: 0.6,
        Acquisition: LootAcquisitionMethod.Dispenser,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: 9,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm:
        [
            new Vector3D(75.0, -5.0, 105.0),
            new Vector3D(0.0, -50.0, 110.0),
            new Vector3D(-30.0, -90.0, 100.0),
        ],
        PromptTextKey: null,
        SearchPromptTextKey: "ID_INTERACTION_INTERACT",
        AnimationContainerPath: KickAnimationContainerPath,
        OpeningSoundPath: KickTreeSound,
        OpenedSoundPath: null,
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [SearchNatureQuest, HarvestPlantsQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: 94.9999992640952,
        HasPartialReadGaps: false);

    /// <summary>Verified properties for <c>BP_SalvageContainer_Olive</c>.</summary>
    public static WorldLootContainerDefinition Olive { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/Olive_01/BP_SalvageContainer_Olive",
        ClassPath: "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/Olive_01/BP_SalvageContainer_Olive.BP_SalvageContainer_Olive_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: null,
        HoldDurationSeconds: 0.6,
        Acquisition: LootAcquisitionMethod.Dispenser,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm:
        [
            new Vector3D(100.0, -150.0, 150.0),
            new Vector3D(-250.0, 50.0, 150.0),
            new Vector3D(150.0, -250.0, 150.0),
            new Vector3D(-180.0, -250.0, 200.0),
        ],
        PromptTextKey: null,
        SearchPromptTextKey: "ID_INTERACTION_INTERACT",
        AnimationContainerPath: KickAnimationContainerPath,
        OpeningSoundPath: KickTreeSound,
        OpenedSoundPath: null,
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [SearchNatureQuest, HarvestPlantsQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: false);

    /// <summary>Verified properties for <c>BP_SalvageContainer_Shrub_03_H</c>; interaction component stopped at <c>PromptProxyComponentSelector</c>.</summary>
    public static WorldLootContainerDefinition Shrub03H { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Props/Commercial/Planters/BP_SalvageContainer_Shrub_03_H",
        ClassPath: "/Game/Pioneer/Environment/Props/Commercial/Planters/BP_SalvageContainer_Shrub_03_H.BP_SalvageContainer_Shrub_03_H_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: 2.0,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: null,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: "Loot.Container.TorchGinger",
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm: [],
        PromptTextKey: null,
        SearchPromptTextKey: null,
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: null,
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: HarvestablePingInfo,
        QuestAssetPaths: [SearchNatureQuest, HarvestPlantsQuest],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: true);

    /// <summary>Verified properties for <c>BP_SalvageContainer_Fertilizer</c>; interaction component stopped at <c>PromptProxyComponentSelector</c>.</summary>
    public static WorldLootContainerDefinition Fertilizer { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Props/Dam/Planter_01/BP_SalvageContainer_Fertilizer",
        ClassPath: "/Game/Pioneer/Environment/Props/Dam/Planter_01/BP_SalvageContainer_Fertilizer.BP_SalvageContainer_Fertilizer_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: 2.0,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: null,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm: [],
        PromptTextKey: null,
        SearchPromptTextKey: null,
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: "/Game/Pioneer/Audio/Interactables/Scavenging/ScavengeComplete_Dirt.ScavengeComplete_Dirt",
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: HarvestablePingInfo,
        QuestAssetPaths: [],
        InteractionRelativeLocationCm: null,
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: true);

    /// <summary>Verified properties for <c>BP_SalvageContainer_VolcanicRock_Temp</c>.</summary>
    public static WorldLootContainerDefinition VolcanicRockTemp { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/South/VolcanicRed/Meshes/Cliff_XL_01/BP_SalvageContainer_VolcanicRock_Temp",
        ClassPath: "/Game/Pioneer/Environment/South/VolcanicRed/Meshes/Cliff_XL_01/BP_SalvageContainer_VolcanicRock_Temp.BP_SalvageContainer_VolcanicRock_Temp_C",
        ParentBlueprint: NatureSalvageBlueprint,
        OpenTimeSeconds: null,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: null,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks: [],
        DispenserLocationsCm: [],
        PromptTextKey: "ID_INTERACTION_BREAK",
        SearchPromptTextKey: "ID_INTERACTION_BREAK",
        AnimationContainerPath: PryFromAboveAnimationContainerPath,
        OpeningSoundPath: null,
        OpenedSoundPath: null,
        SearchingSoundPath: null,
        DepositSoundPath: null,
        SoundOffsetCm: null,
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [],
        InteractionRelativeLocationCm: new Vector3D(31.598495301367194, -8.59084394733145e-08, 54.0750109857091),
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: false);

    /// <summary>Verified properties for <c>BP_SocketContainer_Android_01_Lid_A</c>; animation/quest/trigger exports stopped on unsupported layouts.</summary>
    public static WorldLootContainerDefinition Android01LidA { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Props/Interactables/Android_01/BP_SocketContainer_Android_01_Lid_A",
        ClassPath: "/Game/Pioneer/Environment/Props/Interactables/Android_01/BP_SocketContainer_Android_01_Lid_A.BP_SocketContainer_Android_01_Lid_A_C",
        ParentBlueprint: BaseSalvageBlueprint,
        OpenTimeSeconds: 2.0,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: 1.0,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks:
        [
            new LootStackTargetWeight(2, 2),
            new LootStackTargetWeight(3, 1),
        ],
        DispenserLocationsCm: [],
        PromptTextKey: null,
        SearchPromptTextKey: null,
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: ComputerSmallCompleteSound,
        SearchingSoundPath: DroneSmallSearchSound,
        DepositSoundPath: null,
        SoundOffsetCm: new Vector3D(0.0, 30.0, 0.0),
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [],
        InteractionRelativeLocationCm: new Vector3D(2.789341371951739, 1.8830118071957989, 4.805349096501182),
        InteractionRelativeYawDegrees: null,
        HasPartialReadGaps: true);

    /// <summary>Verified properties for <c>BP_SocketContainer_Android_01_Lid_B</c>; animation/quest/trigger exports stopped on unsupported layouts.</summary>
    public static WorldLootContainerDefinition Android01LidB { get; } = new(
        Blueprint: "/Game/Pioneer/Environment/Props/Interactables/Android_01/BP_SocketContainer_Android_01_Lid_B",
        ClassPath: "/Game/Pioneer/Environment/Props/Interactables/Android_01/BP_SocketContainer_Android_01_Lid_B.BP_SocketContainer_Android_01_Lid_B_C",
        ParentBlueprint: BaseSalvageBlueprint,
        OpenTimeSeconds: 2.0,
        HoldDurationSeconds: null,
        Acquisition: null,
        InstantLoot: null,
        InteractionType: null,
        AlignmentTimeSeconds: 1.0,
        InteractionAngleMultiplier: 1.0,
        TraceVisibilityOptions: null,
        DynamicLootTypeTag: null,
        StaticLootSpawnTargetStacks:
        [
            new LootStackTargetWeight(2, 2),
            new LootStackTargetWeight(3, 1),
        ],
        DispenserLocationsCm: [],
        PromptTextKey: null,
        SearchPromptTextKey: null,
        AnimationContainerPath: null,
        OpeningSoundPath: null,
        OpenedSoundPath: ComputerSmallCompleteSound,
        SearchingSoundPath: DroneSmallSearchSound,
        DepositSoundPath: null,
        SoundOffsetCm: new Vector3D(0.0, 20.0, 0.0),
        PingInfoDataAssetPath: null,
        QuestAssetPaths: [],
        InteractionRelativeLocationCm: new Vector3D(6.167485343604463, 1.8830115469397097, 1.7549181795762863),
        InteractionRelativeYawDegrees: -179.99999860565373,
        HasPartialReadGaps: true);

    /// <summary>All eight extracted world loot container definitions.</summary>
    public static ImmutableArray<WorldLootContainerDefinition> All { get; } =
    [
        Apricot,
        Lemon,
        Olive,
        Shrub03H,
        Fertilizer,
        VolcanicRockTemp,
        Android01LidA,
        Android01LidB,
    ];
}
