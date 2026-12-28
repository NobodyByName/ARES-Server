using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> from
/// <c>next-batch-salvage-9.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical salvage item name (for example <c>FlashlightBroken_01</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Salvage_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="MaterialOverridePath">First <c>MaterialOverrides</c> asset path, or <c>null</c> when absent.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="CanDrop">Serialized <c>CanDrop</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="PersistenceDataAssetImport">Raw import index of <c>PersistenceDataAsset</c>.</param>
/// <param name="PickupEffectsImport">Raw import index of <c>PickupEffects</c>.</param>
/// <param name="DropEffectsImport">Raw import index of <c>DropEffects</c>.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DataAssetReadComplete">Whether the <c>ItemDataAsset</c> export decoded completely.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded fields; always <c>null</c>.</param>
public sealed record SalvageItemBatch9Definition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string? MaterialOverridePath,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    bool? CanDrop,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    int PersistenceDataAssetImport,
    int PickupEffectsImport,
    int DropEffectsImport,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Batch 9 extracted salvage item definitions from cooked <c>next-batch-salvage-9.json</c>.
/// Absent, null, and unresolved asset reference paths remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedSalvageItemsBatch9
{
    private const string FootballShoesMesh = "/Game/Pioneer/Items/Shared/FootballShoes_01/SM_FootballShoes_01_A.SM_FootballShoes_01_A";
    private const string RecyclablesTag = "Item.Drop.Type.Salvage.Recyclables";
    private const string TrinketDropTag = "Item.Drop.Type.Salvage.Trinket";
    private const string ExodusAreaTag = "Item.Drop.Category.Area.Exodus";
    private const string FrigateAreaTag = "Item.Drop.Category.Area.Frigate";
    private const string LegendaryMaterialTag = "Item.Drop.Type.Salvage.Material.Legendary";
    private const string OldWorldAreaTag = "Item.Drop.Category.Area.OldWorld";
    private const string ResidentialAreaTag = "Item.Drop.Category.Area.Residential";
    private const string MidTierTag = "Item.Drop.Tier.Mid";
    private const string HighTierTag = "Item.Drop.Tier.High";
    private const string ColorfulShoesDialogueTag = "DialogueBucketParameter.Item.ColorfulShoes";

    private static readonly ImmutableArray<string> s_miscItemTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_trinketItemTypeTags = ["Inventory.ItemType.Misc.Trinket"];
    private static readonly ImmutableArray<string> s_recyclablesAvoidGroups = [RecyclablesTag];
    private static readonly ImmutableArray<string> s_exodusRecyclablesDropTags = [RecyclablesTag, ExodusAreaTag, HighTierTag];
    private static readonly ImmutableArray<string> s_exodusRecyclablesAvoidGroups = [RecyclablesTag, ExodusAreaTag];
    private static readonly ImmutableArray<string> s_trinketAvoidGroups = [TrinketDropTag];
    private static readonly ImmutableArray<string> s_highTrinketDropTags = [TrinketDropTag, OldWorldAreaTag, HighTierTag, ResidentialAreaTag];
    private static readonly ImmutableArray<string> s_footballShoesTags = ["Online.Release.1.33", "FE.Actors.RaiderDen.Item.Floor"];
    private static readonly ImmutableArray<string> s_frigateDropTags = [LegendaryMaterialTag, FrigateAreaTag];
    private static readonly ImmutableArray<string> s_release12Tags = ["Online.Release.1.2"];
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];

    /// <summary>FlashlightBroken_01 — <c>DA_Item_Salvage_FlashlightBroken_01</c>.</summary>
    public static SalvageItemBatch9Definition FlashlightBroken_01 { get; } = new(
        Name: "FlashlightBroken_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/DA_Item_Salvage_FlashlightBroken_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/BP_Item_Salvage_FlashlightBroken_01.BP_Item_Salvage_FlashlightBroken_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/SM_FlashLightBroken_01_A.SM_FlashLightBroken_01_A",
        MaterialOverridePath: null,
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.BrokenFlashlight",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: ["Item.Drop.Category.Area.Security", RecyclablesTag, ResidentialAreaTag, MidTierTag],
        StaticLootAvoidGroups: s_recyclablesAvoidGroups,
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FlowController — <c>DA_Item_Salvage_FlowController</c>.</summary>
    public static SalvageItemBatch9Definition FlowController { get; } = new(
        Name: "FlowController",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FlowController/DA_Item_Salvage_FlowController",
        ItemClass: "/Game/Pioneer/Items/Salvage/FlowController/BP_Item_Salvage_FlowController.BP_Item_Salvage_FlowController_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FlowController/SM_FlowController_01_A.SM_FlowController_01_A",
        MaterialOverridePath: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FlowController",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_exodusRecyclablesDropTags,
        StaticLootAvoidGroups: s_exodusRecyclablesAvoidGroups,
        Tags: s_release12Tags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FootballShoes_01_Green — cooked <c>MaterialOverrides</c> references <c>MI_FootballShoes_01_Red_A</c> verbatim.</summary>
    public static SalvageItemBatch9Definition FootballShoes_01_Green { get; } = new(
        Name: "FootballShoes_01_Green",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Green/DA_Item_Salvage_FootballShoes_01_Green",
        ItemClass: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Green/BP_Item_Salvage_FootballShoes_01_Green.BP_Item_Salvage_FootballShoes_01_Green_C",
        DefaultPickupMesh: FootballShoesMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Red_A.MI_FootballShoes_01_Red_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: ColorfulShoesDialogueTag,
        InventoryItemTypeTags: s_trinketItemTypeTags,
        DropTags: [TrinketDropTag, MidTierTag, OldWorldAreaTag, ResidentialAreaTag],
        StaticLootAvoidGroups: s_trinketAvoidGroups,
        Tags: s_footballShoesTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FootballShoes_01_Red — cooked <c>MaterialOverrides</c> references <c>MI_FootballShoes_01_Green_A</c> verbatim.</summary>
    public static SalvageItemBatch9Definition FootballShoes_01_Red { get; } = new(
        Name: "FootballShoes_01_Red",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Red/DA_Item_Salvage_FootballShoes_01_Red",
        ItemClass: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Red/BP_Item_Salvage_FootballShoes_01_Red.BP_Item_Salvage_FootballShoes_01_Red_C",
        DefaultPickupMesh: FootballShoesMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Green_A.MI_FootballShoes_01_Green_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: ColorfulShoesDialogueTag,
        InventoryItemTypeTags: s_trinketItemTypeTags,
        DropTags: s_highTrinketDropTags,
        StaticLootAvoidGroups: s_trinketAvoidGroups,
        Tags: s_footballShoesTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FootballShoes_01_Silver — <c>DA_Item_Salvage_FootballShoes_01_Silver</c>.</summary>
    public static SalvageItemBatch9Definition FootballShoes_01_Silver { get; } = new(
        Name: "FootballShoes_01_Silver",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Silver/DA_Item_Salvage_FootballShoes_01_Silver",
        ItemClass: "/Game/Pioneer/Items/Salvage/FootballShoes_01_Silver/BP_Item_Salvage_FootballShoes_01_Silver.BP_Item_Salvage_FootballShoes_01_Silver_C",
        DefaultPickupMesh: FootballShoesMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Shared/FootballShoes_01/MI_FootballShoes_01_Silver_A.MI_FootballShoes_01_Silver_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: ColorfulShoesDialogueTag,
        InventoryItemTypeTags: s_trinketItemTypeTags,
        DropTags: s_highTrinketDropTags,
        StaticLootAvoidGroups: s_trinketAvoidGroups,
        Tags: s_footballShoesTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FossilizedLightning — <c>DA_Item_Salvage_FossilizedLightning</c>.</summary>
    public static SalvageItemBatch9Definition FossilizedLightning { get; } = new(
        Name: "FossilizedLightning",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FossilizedLightning/DA_Item_Salvage_FossilizedLightning",
        ItemClass: "/Game/Pioneer/Items/Salvage/FossilizedLightning/BP_Item_Salvage_FossilizedLightning.BP_Item_Salvage_FossilizedLightning_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FossilizedLightning/SM_FossilizedLightning.SM_FossilizedLightning",
        MaterialOverridePath: null,
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FossilizedLightning",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: null,
        StaticLootAvoidGroups: null,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FrequencyModulationBox — <c>DA_Item_Salvage_FrequencyModulationBox</c>.</summary>
    public static SalvageItemBatch9Definition FrequencyModulationBox { get; } = new(
        Name: "FrequencyModulationBox",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/DA_Item_Salvage_FrequencyModulationBox",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/BP_Item_Salvage_FrequencyModulationBox.BP_Item_Salvage_FrequencyModulationBox_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FrequencyModulationBox/SM_FrequencyModulationBox_01_A.SM_FrequencyModulationBox_01_A",
        MaterialOverridePath: null,
        Weight: 1.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FrequencyModulationBox",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_exodusRecyclablesDropTags,
        StaticLootAvoidGroups: s_exodusRecyclablesAvoidGroups,
        Tags: s_release12Tags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FriedMotherboard — <c>DA_Item_Salvage_FriedMotherboard</c>.</summary>
    public static SalvageItemBatch9Definition FriedMotherboard { get; } = new(
        Name: "FriedMotherboard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FriedMotherboard/DA_Item_Salvage_FriedMotherboard",
        ItemClass: "/Game/Pioneer/Items/Salvage/FriedMotherboard/BP_Item_Salvage_FriedMotherboard.BP_Item_Salvage_FriedMotherboard_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FriedMotherboard/SM_CircuitBoard_01_A.SM_CircuitBoard_01_A",
        MaterialOverridePath: null,
        Weight: 3.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FriedMotherboard",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: [RecyclablesTag, "Item.Drop.Category.Area.Technological", HighTierTag, "Item.Drop.Type.Salvage.UpgradeItems"],
        StaticLootAvoidGroups: s_recyclablesAvoidGroups,
        Tags: s_releaseBaseTags,
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>Frigate1 — <c>DA_Item_Salvage_Frigate1</c>.</summary>
    public static SalvageItemBatch9Definition Frigate1 { get; } = new(
        Name: "Frigate1",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Frigate1/DA_Item_Salvage_Frigate1",
        ItemClass: "/Game/Pioneer/Items/Salvage/Frigate1/BP_Item_Salvage_Frigate1.BP_Item_Salvage_Frigate1_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Frigate1/SM_FrigatePart_01_A.SM_FrigatePart_01_A",
        MaterialOverridePath: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: false,
        DialogueObjectTag: "DialogueBucketParameter.Item.FrigateInductor",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_frigateDropTags,
        StaticLootAvoidGroups: null,
        Tags: ["Online.Release.2.0"],
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>FrigateMemoryModule — <c>DA_Item_Salvage_FrigateMemoryModule</c>.</summary>
    public static SalvageItemBatch9Definition FrigateMemoryModule { get; } = new(
        Name: "FrigateMemoryModule",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/DA_Item_Salvage_FrigateMemoryModule",
        ItemClass: "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/BP_Item_Salvage_FrigateMemoryModule.BP_Item_Salvage_FrigateMemoryModule_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/FrigateMemoryModule/SM_FrigateMemoryModule_01_A.SM_FrigateMemoryModule_01_A",
        MaterialOverridePath: null,
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        CanDrop: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.FrigateDiagnosticNode",
        InventoryItemTypeTags: s_miscItemTypeTags,
        DropTags: s_frigateDropTags,
        StaticLootAvoidGroups: null,
        Tags: ["Online.Release.2.0", "Research.ItemType.Study"],
        PersistenceDataAssetImport: -13,
        PickupEffectsImport: -5,
        DropEffectsImport: -4,
        PersistenceDataAssetPath: null,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        DataAssetReadComplete: true,
        TrailingUnverifiedPayload: null);

    /// <summary>All ten extracted salvage item definitions in batch 9.</summary>
    public static ImmutableArray<SalvageItemBatch9Definition> All { get; } =
    [
        FlashlightBroken_01,
        FlowController,
        FootballShoes_01_Green,
        FootballShoes_01_Red,
        FootballShoes_01_Silver,
        FossilizedLightning,
        FrequencyModulationBox,
        FriedMotherboard,
        Frigate1,
        FrigateMemoryModule,
    ];
}
