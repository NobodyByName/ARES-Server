using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted salvage/trinket <c>ItemDataAsset</c> from
/// <c>next-batch-salvage-34.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical item name (for example <c>Trinket_RubberDuck_Cow</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Salvage_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Soft class path of <c>ItemActorClass</c>, or <c>null</c> when absent.</param>
/// <param name="MaterialOverride">First <c>MaterialOverrides</c> soft object path, or <c>null</c> when absent.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="ConsumedOnUse">Serialized <c>bConsumedOnUse</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags in cooked order.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootPlacementSocketTags">Serialized <c>StaticLootPlacement.SocketTag.TagName</c> values in cooked order, or <c>null</c> when absent.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="OnUseSecondaryEffectDataAsset">Soft object path of <c>OnUseSecondaryEffect.EffectDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="OnUseSecondaryEndedEffectDataAsset">Soft object path of <c>OnUseSecondaryEffect.UseEndedEffectDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="ItemAnimationContainerImport">Raw import index of <c>ItemAnimationContainer</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="ItemAnimationContainerPath">Asset path of <c>ItemAnimationContainer</c>, or <c>null</c> when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record SalvageBatchThirtyFourDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string? ItemActorClass,
    string? MaterialOverride,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    bool? CanDrop,
    bool? ConsumedOnUse,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string>? StaticLootPlacementSocketTags,
    ImmutableArray<string>? QuestTags,
    ImmutableArray<string> Tags,
    string? OnUseSecondaryEffectDataAsset,
    string? OnUseSecondaryEndedEffectDataAsset,
    int PickupEffectsImport,
    int DropEffectsImport,
    int? ItemAnimationContainerImport,
    int PersistenceDataAssetImport,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? ItemAnimationContainerPath,
    string? PersistenceDataAssetPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 34 extracted salvage/trinket item definitions from cooked <c>next-batch-salvage-34.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchThirtyFourCatalog
{
    private const string RubberDuckMesh =
        "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/Shared/SM_ToyRubber_01_A.SM_ToyRubber_01_A";

    private const string SqueezeInEffect =
        "/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeIn.DA_Use_RubberDuck_SqueezeIn";

    private const string SqueezeOutEffect =
        "/Game/Pioneer/Effects/DataAssets/Items/DA_Use_RubberDuck_SqueezeOut.DA_Use_RubberDuck_SqueezeOut";

    private static readonly ImmutableArray<string> s_throwableDisplayTags = ["UI.HUD.Throwable"];
    private static readonly ImmutableArray<string> s_trinketAvoidGroups = ["Item.Drop.Type.Salvage.Trinket"];

    private static readonly ImmutableArray<string> s_duckItemTypeTags =
    [
        "Inventory.ItemType.Throwable",
        "Inventory.ItemType.Improvised",
        "Inventory.ItemType.Misc.Trinket"
    ];

    private static readonly ImmutableArray<string> s_winner01ItemTypeTags =
    [
        "Inventory.ItemType.Improvised",
        "Inventory.ItemType.Misc.Trinket",
        "Inventory.ItemType.Throwable"
    ];

    private static readonly ImmutableArray<string> s_duckRelease113Tags =
    [
        "ItemSize.Small",
        "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        "Online.Release.1.13"
    ];

    private static readonly ImmutableArray<string> s_duckRelease145Tags =
    [
        "ItemSize.Small",
        "FE.Actors.RaiderDen.Item.Shelf.Overflow",
        "Online.Release.1.45"
    ];

    private static readonly ImmutableArray<string> s_duckDropLowTags =
    [
        "Item.Drop.Type.Salvage.RubberDuck",
        "Item.Drop.Tier.Low"
    ];

    private static readonly ImmutableArray<string> s_duckDropMidTags =
    [
        "Item.Drop.Type.Salvage.RubberDuck",
        "Item.Drop.Tier.Mid"
    ];

    private static readonly ImmutableArray<string> s_duckDropHighTags =
    [
        "Item.Drop.Type.Salvage.RubberDuck",
        "Item.Drop.Tier.High"
    ];

    /// <summary>Trinket_RubberDuck_Cow — <c>GentleDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Cow { get; } = new(
        Name: "Trinket_RubberDuck_Cow",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Cow/DA_Item_Salvage_Trinket_RubberDuck_Cow",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Cow/BP_Item_Salvage_Trinket_RubberDuck_Cow.BP_Item_Salvage_Trinket_RubberDuck_Cow_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Cow/BP_ItemActor_Salvage_Trinket_RubberDuck_Cow.BP_ItemActor_Salvage_Trinket_RubberDuck_Cow_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Cow/MI_ToyRubber_01_Cow.MI_ToyRubber_01_Cow",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.GentleDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropLowTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease113Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_RubberDuck_Flamingo — <c>TropicalDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Flamingo { get; } = new(
        Name: "Trinket_RubberDuck_Flamingo",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Flamingo/DA_Item_Salvage_Trinket_RubberDuck_Flamingo",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Flamingo/BP_Item_Salvage_Trinket_RubberDuck_Flamingo.BP_Item_Salvage_Trinket_RubberDuck_Flamingo_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Flamingo/BP_ItemActor_Salvage_Trinket_RubberDuck_Flamingo.BP_ItemActor_Salvage_Trinket_RubberDuck_Flamingo_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Flamingo/MI_ToyRubber_01_Flamingo.MI_ToyRubber_01_Flamingo",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.TropicalDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropLowTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease113Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_RubberDuck_Glitter — <c>DoodlyDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Glitter { get; } = new(
        Name: "Trinket_RubberDuck_Glitter",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Glitter/DA_Item_Salvage_Trinket_RubberDuck_Glitter",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Glitter/BP_Item_Salvage_Trinket_RubberDuck_Glitter.BP_Item_Salvage_Trinket_RubberDuck_Glitter_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Glitter/BP_ItemActor_Salvage_Trinket_RubberDuck_Glitter.BP_ItemActor_Salvage_Trinket_RubberDuck_Glitter_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Glitter/MI_ToyRubber_01_Glitter.MI_ToyRubber_01_Glitter",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.DoodlyDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropMidTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease113Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_RubberDuck_Lance — <c>FlashyDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Lance { get; } = new(
        Name: "Trinket_RubberDuck_Lance",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Lance/DA_Item_Salvage_Trinket_RubberDuck_Lance",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Lance/BP_Item_Salvage_Trinket_RubberDuck_Lance.BP_Item_Salvage_Trinket_RubberDuck_Lance_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Lance/BP_ItemActor_Salvage_Trinket_RubberDuck_Lance.BP_ItemActor_Salvage_Trinket_RubberDuck_Lance_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Lance/MI_ToyRubber_01_Lance.MI_ToyRubber_01_Lance",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.FlashyDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropMidTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease113Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_RubberDuck_Scrappy — <c>FamiliarDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Scrappy { get; } = new(
        Name: "Trinket_RubberDuck_Scrappy",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Scrappy/DA_Item_Salvage_Trinket_RubberDuck_Scrappy",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Scrappy/BP_Item_Salvage_Trinket_RubberDuck_Scrappy.BP_Item_Salvage_Trinket_RubberDuck_Scrappy_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Scrappy/BP_ItemActor_Salvage_Trinket_RubberDuck_Scrappy.BP_ItemActor_Salvage_Trinket_RubberDuck_Scrappy_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Scrappy/MI_ToyRubber_01_Scrappy.MI_ToyRubber_01_Scrappy",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.FamiliarDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropHighTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease113Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_RubberDuck_Standard — <c>RubberDuck</c> (<c>MaterialOverride=null</c>).</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_RubberDuck_Standard { get; } = new(
        Name: "Trinket_RubberDuck_Standard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Standard/DA_Item_Salvage_Trinket_RubberDuck_Standard",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Standard/BP_Item_Salvage_Trinket_RubberDuck_Standard.BP_Item_Salvage_Trinket_RubberDuck_Standard_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Standard/BP_ItemActor_Salvage_Trinket_RubberDuck_Standard.BP_ItemActor_Salvage_Trinket_RubberDuck_Standard_C",
        MaterialOverride: null,
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.RubberDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags:
        [
            "Item.Drop.Category.Area.Residential",
            "Item.Drop.Category.Area.Commercial",
            "Item.Drop.Tier.Mid",
            "Item.Drop.Type.QuestItem",
            "Item.Drop.Type.Salvage.Trinket.Birdnest"
        ],
        StaticLootAvoidGroups: s_trinketAvoidGroups,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Residential",
            "Socket.LootContainer.Commercial",
            "Socket.Loot",
            "Socket.LootContainer.Medical",
            "Socket.LootContainer.Generic"
        ],
        QuestTags: null,
        Tags:
        [
            "ItemSize.Small",
            "Online.Release.Base",
            "FE.Actors.RaiderDen.Item.Shelf.Overflow"
        ],
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Salvage_RubberDuck_Winner01 — <c>MRIDuck</c> (unique <c>InventoryItemTypeTags</c> order).</summary>
    public static SalvageBatchThirtyFourDefinition Salvage_RubberDuck_Winner01 { get; } = new(
        Name: "Salvage_RubberDuck_Winner01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner01/DA_Item_Salvage_RubberDuck_Winner01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner01/BP_Item_Salvage_RubberDuck_Winner01.BP_Item_Salvage_RubberDuck_Winner01_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner01/BP_ItemActor_Salvage_Trinket_RubberDuck_Winner01.BP_ItemActor_Salvage_Trinket_RubberDuck_Winner01_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner01/MI_ToyRubber_MRI.MI_ToyRubber_MRI",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.MRIDuck",
        InventoryItemTypeTags: s_winner01ItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropHighTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease145Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Salvage_RubberDuck_Winner02 — <c>ArcadeDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Salvage_RubberDuck_Winner02 { get; } = new(
        Name: "Salvage_RubberDuck_Winner02",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner02/DA_Item_Salvage_RubberDuck_Winner02",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner02/BP_Item_Salvage_RubberDuck_Winner02.BP_Item_Salvage_RubberDuck_Winner02_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner02/BP_ItemActor_Salvage_Trinket_RubberDuck_Winner_02.BP_ItemActor_Salvage_Trinket_RubberDuck_Winner_02_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner02/MI_ToyRubber_Arcade.MI_ToyRubber_Arcade",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.ArcadeDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropHighTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease145Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Salvage_RubberDuck_Winner03 — <c>FrostyDuck</c>.</summary>
    public static SalvageBatchThirtyFourDefinition Salvage_RubberDuck_Winner03 { get; } = new(
        Name: "Salvage_RubberDuck_Winner03",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner03/DA_Item_Salvage_RubberDuck_Winner03",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner03/BP_Item_Salvage_RubberDuck_Winner03.BP_Item_Salvage_RubberDuck_Winner03_C",
        ItemActorClass: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner03/BP_ItemActor_Salvage_Trinket_RubberDuck_Winner_03.BP_ItemActor_Salvage_Trinket_RubberDuck_Winner_03_C",
        MaterialOverride: "/Game/Pioneer/Items/Salvage/Trinket_RubberDuck/RubberDuck_Winner03/MI_ToyRubber_Frosty_01.MI_ToyRubber_Frosty_01",
        DefaultPickupMesh: RubberDuckMesh,
        Weight: 0.3,
        ItemCategory: 6,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 15,
        CanDrop: null,
        ConsumedOnUse: true,
        DialogueObjectTag: "DialogueBucketParameter.Item.FrostyDuck",
        InventoryItemTypeTags: s_duckItemTypeTags,
        DisplayTags: s_throwableDisplayTags,
        DropTags: s_duckDropMidTags,
        StaticLootAvoidGroups: null,
        StaticLootPlacementSocketTags: null,
        QuestTags: null,
        Tags: s_duckRelease145Tags,
        OnUseSecondaryEffectDataAsset: SqueezeInEffect,
        OnUseSecondaryEndedEffectDataAsset: SqueezeOutEffect,
        PickupEffectsImport: -6,
        DropEffectsImport: -5,
        ItemAnimationContainerImport: -8,
        PersistenceDataAssetImport: -18,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Trinket_TornBook — <c>TornBook</c> (<c>ItemCategory=14</c>).</summary>
    public static SalvageBatchThirtyFourDefinition Trinket_TornBook { get; } = new(
        Name: "Trinket_TornBook",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Trinket_TornBook/DA_Item_Salvage_Trinket_TornBook",
        ItemClass: "/Game/Pioneer/Items/Salvage/Trinket_TornBook/BP_Item_Salvage_Trinket_TornBook.BP_Item_Salvage_Trinket_TornBook_C",
        ItemActorClass: null,
        MaterialOverride: null,
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Trinket_TornBook/SM_TornBook_01_A.SM_TornBook_01_A",
        Weight: 0.3,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        CanDrop: null,
        ConsumedOnUse: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.TornBook",
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.Trinket"],
        DisplayTags: null,
        DropTags:
        [
            "Item.Drop.Type.Salvage.Trinket",
            "Item.Drop.Category.Area.OldWorld",
            "Item.Drop.Category.Area.Residential"
        ],
        StaticLootAvoidGroups: s_trinketAvoidGroups,
        StaticLootPlacementSocketTags:
        [
            "Socket.LootContainer.Residential",
            "Socket.LootContainer.Commercial",
            "Socket.Loot",
            "Socket.LootContainer.OldWorld"
        ],
        QuestTags: null,
        Tags:
        [
            "FE.Actors.RaiderDen.Item.Floor",
            "Online.Release.Base"
        ],
        OnUseSecondaryEffectDataAsset: null,
        OnUseSecondaryEndedEffectDataAsset: null,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        ItemAnimationContainerImport: null,
        PersistenceDataAssetImport: -13,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        ItemAnimationContainerPath: null,
        PersistenceDataAssetPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten verified salvage/trinket item definitions from batch 34.</summary>
    public static ImmutableArray<SalvageBatchThirtyFourDefinition> All { get; } =
    [
        Trinket_RubberDuck_Cow,
        Trinket_RubberDuck_Flamingo,
        Trinket_RubberDuck_Glitter,
        Trinket_RubberDuck_Lance,
        Trinket_RubberDuck_Scrappy,
        Trinket_RubberDuck_Standard,
        Salvage_RubberDuck_Winner01,
        Salvage_RubberDuck_Winner02,
        Salvage_RubberDuck_Winner03,
        Trinket_TornBook
    ];
}
