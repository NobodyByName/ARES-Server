using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted currency <c>ItemDataAsset</c> from
/// <c>next-batch-currency-or-research.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical currency name (for example <c>Hard</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Currency_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>, or <c>null</c> when absent.</param>
/// <param name="AmountBasedPickupMeshCount">Count of serialized <c>AmountBasedPickupMeshes</c> entries, or <c>null</c> when absent.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>.</param>
/// <param name="MustBeUniqueInInventory">Serialized <c>bMustBeUniqueInInventory</c>.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>, or <c>null</c> when absent.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record ExtractedCurrencyDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? DefaultPickupMesh,
    int? AmountBasedPickupMeshCount,
    double? Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    bool CanDrop,
    bool MustBeUniqueInInventory,
    string? DialogueObjectTag,
    ImmutableArray<string> Tags,
    int PersistenceDataAssetImport,
    int? PickupEffectsImport,
    int? DropEffectsImport,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// First batch of ten extracted currency item definitions from cooked <c>next-batch-currency-or-research.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedCurrencies
{
    private const string SharedDialogueTag = "DialogueBucketParameter.Item";
    private const string FlagPersistent = "Item.Flag.Persistent";
    private const string FlagUnique = "Item.Flag.Unique";

    private static readonly ImmutableArray<string> s_release20Tags = [FlagPersistent, FlagUnique, "Online.Release.2.0"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = [FlagPersistent, FlagUnique, "Online.Release.Base"];

    /// <summary>Base reward pass points — <c>DA_Item_Currency_BaseRewardPassPoints</c>.</summary>
    public static ExtractedCurrencyDefinition BaseRewardPassPoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "BaseRewardPassPoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_BaseRewardPassPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_BaseRewardPassPoints.BP_Item_Currency_BaseRewardPassPoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: s_release20Tags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Battle pass points — <c>DA_Item_Currency_BattlePassPoints</c>.</summary>
    public static ExtractedCurrencyDefinition BattlePassPoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "BattlePassPoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_BattlePassPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_BattlePassPoints.BP_Item_Currency_BattlePassPoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: s_releaseBaseTags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Flickering Flames reward pass points — <c>DA_Item_Currency_FlickeringFlamesRewardPassPoints</c>.</summary>
    public static ExtractedCurrencyDefinition FlickeringFlamesRewardPassPoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "FlickeringFlamesRewardPassPoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_FlickeringFlamesRewardPassPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_FlickeringFlamesRewardPassPoints.BP_Item_Currency_FlickeringFlamesRewardPassPoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: [FlagPersistent, FlagUnique, "Online.Release.2.9"],
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Frozen Trail reward pass points — <c>DA_Item_Currency_FrozenTrailRewardPassPoints</c>.</summary>
    public static ExtractedCurrencyDefinition FrozenTrailRewardPassPoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "FrozenTrailRewardPassPoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_FrozenTrailRewardPassPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_FrozenTrailRewardPassPoints.BP_Item_Currency_FrozenTrailRewardPassPoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: s_release20Tags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Legacy reward pass points — <c>DA_Item_Currency_LegacyRewardPassPoints</c>.</summary>
    public static ExtractedCurrencyDefinition LegacyRewardPassPoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "LegacyRewardPassPoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_LegacyRewardPassPoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_LegacyRewardPassPoints.BP_Item_Currency_LegacyRewardPassPoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: s_release20Tags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Milestone points — <c>DA_Item_Currency_MilestonePoints</c>.</summary>
    public static ExtractedCurrencyDefinition MilestonePoints { get; } =
        new ExtractedCurrencyDefinition(
            Name: "MilestonePoints",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/BattlePassPoints/DA_Item_Currency_MilestonePoints",
            ItemClass: "/Game/Pioneer/Items/Currency/BattlePassPoints/BP_Item_Currency_MilestonePoints.BP_Item_Currency_MilestonePoints_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: null,
            Tags: s_release20Tags,
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Expedition reward currency — <c>DA_Item_Currency_ExpeditionReward</c>.</summary>
    public static ExtractedCurrencyDefinition ExpeditionReward { get; } =
        new ExtractedCurrencyDefinition(
            Name: "ExpeditionReward",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/Expeditions/DA_Item_Currency_ExpeditionReward",
            ItemClass: "/Game/Pioneer/Items/Currency/Expeditions/BP_Item_Currency_ExpeditionReward.BP_Item_Currency_ExpeditionReward_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 20,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: [FlagPersistent, FlagUnique, "Online.Release.1.29"],
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Hard currency (Raider Tokens) — <c>DA_Item_Currency_Hard</c>.</summary>
    public static ExtractedCurrencyDefinition Hard { get; } =
        new ExtractedCurrencyDefinition(
            Name: "Hard",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/HardCurrency/DA_Item_Currency_Hard",
            ItemClass: "/Game/Pioneer/Items/Currency/HardCurrency/BP_Item_Currency_Hard.BP_Item_Currency_Hard_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Currency/HardCurrency/SM_RaiderToken_01_A.SM_RaiderToken_01_A",
            AmountBasedPickupMeshCount: 6,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: s_releaseBaseTags,
            PersistenceDataAssetImport: -13,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Live event 03 currency — <c>DA_Item_Currency_LiveEvent03</c>.</summary>
    public static ExtractedCurrencyDefinition LiveEvent03 { get; } =
        new ExtractedCurrencyDefinition(
            Name: "LiveEvent03",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/LiveEventCurrency/DA_Item_Currency_LiveEvent03",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent03.BP_Item_Currency_LiveEvent03_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: [FlagPersistent, FlagUnique, "Online.Release.1.15"],
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Live event 04 currency — <c>DA_Item_Currency_LiveEvent04</c>.</summary>
    public static ExtractedCurrencyDefinition LiveEvent04 { get; } =
        new ExtractedCurrencyDefinition(
            Name: "LiveEvent04",
            DataAssetPackage: "/Game/Pioneer/Items/Currency/LiveEventCurrency/DA_Item_Currency_LiveEvent04",
            ItemClass: "/Game/Pioneer/Items/Currency/LiveEventCurrency/BP_Item_Currency_LiveEvent04.BP_Item_Currency_LiveEvent04_C",
            DefaultPickupMesh: null,
            AmountBasedPickupMeshCount: null,
            Weight: null,
            ItemCategory: 17,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 2000000000,
            CanDrop: false,
            MustBeUniqueInInventory: true,
            DialogueObjectTag: SharedDialogueTag,
            Tags: [FlagPersistent, FlagUnique, "Online.Release.1.22"],
            PersistenceDataAssetImport: -7,
            PickupEffectsImport: null,
            DropEffectsImport: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted currency item definitions in batch 1.</summary>
    public static ImmutableArray<ExtractedCurrencyDefinition> All { get; } =
    [
        BaseRewardPassPoints,
        BattlePassPoints,
        FlickeringFlamesRewardPassPoints,
        FrozenTrailRewardPassPoints,
        LegacyRewardPassPoints,
        MilestonePoints,
        ExpeditionReward,
        Hard,
        LiveEvent03,
        LiveEvent04,
    ];
}
