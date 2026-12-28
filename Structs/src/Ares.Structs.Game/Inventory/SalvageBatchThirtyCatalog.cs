using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_Salvage_*</c> asset from
/// <c>next-batch-salvage-30.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record SalvageBatchThirtyDefinition(
    string Name,
    string PackagePath,
    string ItemClass,
    string DefaultPickupMesh,
    ImmutableArray<string>? MaterialOverrides,
    double? Weight,
    int? MaxStackCount,
    string DialogueObjectTag,
    int ItemCategory,
    int Purpose,
    bool? CanDrop,
    int DevelopmentAvailability,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<string> Tags,
    int PickupEffectsImport,
    int DropEffectsImport,
    int PersistenceDataAssetImport,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified batch 30 Salvage item definitions extracted from cooked <c>next-batch-salvage-30.json</c>.
/// Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class SalvageBatchThirtyCatalog
{
    private static readonly ImmutableArray<string> s_miscInventoryTags =
        ["Inventory.ItemType.Misc"];

    private static readonly ImmutableArray<string> s_trinketInventoryTags =
        ["Inventory.ItemType.Misc.Trinket"];

    private static readonly ImmutableArray<string> s_damKeyMaterialOverrides =
        ["/Game/Pioneer/Items/Shared/RaiderKey_01/MI_RaiderKey_01_D.MI_RaiderKey_01_D"];

    private static readonly ImmutableArray<string> s_damKeyAvoidGroups =
        ["Item.Drop.Type.Salvage.Key", "Item.Drop.Type.Consumable", "Item.Drop.Type.Equipment"];

    private static readonly ImmutableArray<string> s_trinketAvoidGroups =
        ["Item.Drop.Type.Salvage.Trinket"];

    private static readonly ImmutableArray<string> s_recyclablesAvoidGroups =
        ["Item.Drop.Type.Salvage.Recyclables"];

    private static readonly ImmutableArray<string> s_releaseBaseTags =
        ["Online.Release.Base"];

    private static readonly ImmutableArray<string> s_tellurionDropTags =
        ["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Category.Area.OldWorld", "Item.Drop.Tier.High"];

    private static readonly ImmutableArray<string> s_tellurionTags =
        ["Online.Release.1.33", "FE.Actors.RaiderDen.Item.Shelf"];

    private static readonly ImmutableArray<string> s_damKeyRareDropTags =
        ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.TheDam", "Item.Drop.Rarity.03Rare"];

    private static readonly ImmutableArray<string> s_damKeyEpicDropTags =
        ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.TheDam", "Item.Drop.Rarity.04Epic"];

    private static readonly ImmutableArray<string> s_damKeyUncommonDropTags =
        ["Item.Drop.Type.Salvage.Material.UtilityKey", "Item.Drop.Type.Salvage.Key.TheDam", "Item.Drop.Rarity.02Uncommon"];

    private static readonly ImmutableArray<string> s_thermostatDropTags =
        ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid"];

    private static readonly ImmutableArray<string> s_toasterDropTags =
        ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid", "Item.Drop.Type.Salvage.UpgradeItems"];

    private static readonly ImmutableArray<string> s_toasterTags =
        ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"];

    private static readonly ImmutableArray<string> s_torchGingerDropTags =
        ["Item.Drop.Category.Area.Nature", "Item.Drop.Type.Salvage.Material.Uncommon"];

    private static readonly ImmutableArray<string> s_tornBlanketDropTags =
        ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Medical", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid", "Item.Drop.Type.Salvage.UpgradeItems"];

    private static readonly ImmutableArray<string> s_trainModelDropTags =
        ["Item.Drop.Type.Salvage.Trinket", "Item.Drop.Category.Area.OldWorld", "Item.Drop.Tier.Low", "Item.Drop.Category.Area.Residential"];

    private static readonly ImmutableArray<string> s_trainModelTags =
        ["Online.Release.1.33", "FE.Actors.RaiderDen.Item.Shelf", "ItemSize.Small"];

    /// <summary><c>DA_Item_Salvage_Tellurion_01</c>.</summary>
    public static SalvageBatchThirtyDefinition Tellurion01 { get; } =
        new(
            Name: "Salvage_Tellurion_01",
            PackagePath: "/Game/Pioneer/Items/Salvage/Tellurion_01/DA_Item_Salvage_Tellurion_01",
            ItemClass: "/Game/Pioneer/Items/Salvage/Tellurion_01/BP_Item_Salvage_Tellurion_01.BP_Item_Salvage_Tellurion_01_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Tellurion_01/SM_Tellurion_01_A.SM_Tellurion_01_A",
            MaterialOverrides: null,
            Weight: 0.5,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.Tellurion",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            DropTags: s_tellurionDropTags,
            StaticLootAvoidGroups: s_trinketAvoidGroups,
            Tags: s_tellurionTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TheDamUtilityKey1</c>.</summary>
    public static SalvageBatchThirtyDefinition TheDamUtilityKey1 { get; } =
        new(
            Name: "Salvage_TheDamUtilityKey1",
            PackagePath: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey1/DA_Item_Salvage_TheDamUtilityKey1",
            ItemClass: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey1/BP_Item_Salvage_TheDamUtilityKey1.BP_Item_Salvage_TheDamUtilityKey1_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
            MaterialOverrides: s_damKeyMaterialOverrides,
            Weight: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamTestingAnnexKey",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_damKeyRareDropTags,
            StaticLootAvoidGroups: s_damKeyAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TheDamUtilityKey2</c>.</summary>
    public static SalvageBatchThirtyDefinition TheDamUtilityKey2 { get; } =
        new(
            Name: "Salvage_TheDamUtilityKey2",
            PackagePath: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey2/DA_Item_Salvage_TheDamUtilityKey2",
            ItemClass: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey2/BP_Item_Salvage_TheDamUtilityKey2.BP_Item_Salvage_TheDamUtilityKey2_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
            MaterialOverrides: s_damKeyMaterialOverrides,
            Weight: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamControlCenterTowerKey",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_damKeyEpicDropTags,
            StaticLootAvoidGroups: s_damKeyAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TheDamUtilityKey3</c>.</summary>
    public static SalvageBatchThirtyDefinition TheDamUtilityKey3 { get; } =
        new(
            Name: "Salvage_TheDamUtilityKey3",
            PackagePath: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey3/DA_Item_Salvage_TheDamUtilityKey3",
            ItemClass: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey3/BP_Item_Salvage_TheDamUtilityKey3.BP_Item_Salvage_TheDamUtilityKey3_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
            MaterialOverrides: s_damKeyMaterialOverrides,
            Weight: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamStaffRoomKey",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_damKeyUncommonDropTags,
            StaticLootAvoidGroups: s_damKeyAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TheDamUtilityKey4</c>.</summary>
    public static SalvageBatchThirtyDefinition TheDamUtilityKey4 { get; } =
        new(
            Name: "Salvage_TheDamUtilityKey4",
            PackagePath: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey4/DA_Item_Salvage_TheDamUtilityKey4",
            ItemClass: "/Game/Pioneer/Items/Salvage/TheDamUtilityKey4/BP_Item_Salvage_TheDamUtilityKey4.BP_Item_Salvage_TheDamUtilityKey4_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Shared/RaiderKey_01/SM_RaiderKey_01_A.SM_RaiderKey_01_A",
            MaterialOverrides: s_damKeyMaterialOverrides,
            Weight: null,
            MaxStackCount: null,
            DialogueObjectTag: "DialogueBucketParameter.Item.DamSurveillanceKey",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_damKeyUncommonDropTags,
            StaticLootAvoidGroups: s_damKeyAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Thermostat</c>.</summary>
    public static SalvageBatchThirtyDefinition Thermostat { get; } =
        new(
            Name: "Salvage_Thermostat",
            PackagePath: "/Game/Pioneer/Items/Salvage/Thermostat/DA_Item_Salvage_Thermostat",
            ItemClass: "/Game/Pioneer/Items/Salvage/Thermostat/BP_Item_Salvage_Thermostat.BP_Item_Salvage_Thermostat_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Thermostat/SM_Thermostat_01_A.SM_Thermostat_01_A",
            MaterialOverrides: null,
            Weight: 2,
            MaxStackCount: 3,
            DialogueObjectTag: "DialogueBucketParameter.Item.Thermostat",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_thermostatDropTags,
            StaticLootAvoidGroups: s_recyclablesAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_Toaster</c>.</summary>
    public static SalvageBatchThirtyDefinition Toaster { get; } =
        new(
            Name: "Salvage_Toaster",
            PackagePath: "/Game/Pioneer/Items/Salvage/Toaster/DA_Item_Salvage_Toaster",
            ItemClass: "/Game/Pioneer/Items/Salvage/Toaster/BP_Item_Salvage_Toaster.BP_Item_Salvage_Toaster_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Toaster/SM_Toaster_01_A.SM_Toaster_01_A",
            MaterialOverrides: null,
            Weight: 2,
            MaxStackCount: 3,
            DialogueObjectTag: "DialogueBucketParameter.Item.Toaster",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_toasterDropTags,
            StaticLootAvoidGroups: s_recyclablesAvoidGroups,
            Tags: s_toasterTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TorchGinger</c>.</summary>
    public static SalvageBatchThirtyDefinition TorchGinger { get; } =
        new(
            Name: "Salvage_TorchGinger",
            PackagePath: "/Game/Pioneer/Items/Salvage/TorchGinger/DA_Item_Salvage_TorchGinger",
            ItemClass: "/Game/Pioneer/Items/Salvage/TorchGinger/BP_Item_Salvage_TorchGinger.BP_Item_Salvage_TorchGinger_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TorchGinger/SM_Herbs_01_A.SM_Herbs_01_A",
            MaterialOverrides: null,
            Weight: 0.25,
            MaxStackCount: 15,
            DialogueObjectTag: "DialogueBucketParameter.Item.TorchGinger",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_torchGingerDropTags,
            StaticLootAvoidGroups: null,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TornBlanket</c>.</summary>
    public static SalvageBatchThirtyDefinition TornBlanket { get; } =
        new(
            Name: "Salvage_TornBlanket",
            PackagePath: "/Game/Pioneer/Items/Salvage/TornBlanket_01/DA_Item_Salvage_TornBlanket",
            ItemClass: "/Game/Pioneer/Items/Salvage/TornBlanket_01/BP_Item_Salvage_TornBlanket.BP_Item_Salvage_TornBlanket_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TornBlanket_01/SM_TornBlanket_01_A.SM_TornBlanket_01_A",
            MaterialOverrides: null,
            Weight: 2,
            MaxStackCount: 3,
            DialogueObjectTag: "DialogueBucketParameter.Item.TornBlanket",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_miscInventoryTags,
            DropTags: s_tornBlanketDropTags,
            StaticLootAvoidGroups: s_recyclablesAvoidGroups,
            Tags: s_releaseBaseTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary><c>DA_Item_Salvage_TrainModel</c>.</summary>
    public static SalvageBatchThirtyDefinition TrainModel { get; } =
        new(
            Name: "Salvage_TrainModel",
            PackagePath: "/Game/Pioneer/Items/Salvage/TrainModel/DA_Item_Salvage_TrainModel",
            ItemClass: "/Game/Pioneer/Items/Salvage/TrainModel/BP_Item_Salvage_TrainModel.BP_Item_Salvage_TrainModel_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/TrainModel/SM_TrainModel_01_A.SM_TrainModel_01_A",
            MaterialOverrides: null,
            Weight: 0.5,
            MaxStackCount: 10,
            DialogueObjectTag: "DialogueBucketParameter.Item.TrainModel",
            ItemCategory: 14,
            Purpose: 12,
            CanDrop: null,
            DevelopmentAvailability: 2,
            InventoryItemTypeTags: s_trinketInventoryTags,
            DropTags: s_trainModelDropTags,
            StaticLootAvoidGroups: null,
            Tags: s_trainModelTags,
            PickupEffectsImport: -5,
            DropEffectsImport: -4,
            PersistenceDataAssetImport: -13,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All ten verified Salvage item definitions in batch 30.</summary>
    public static ImmutableArray<SalvageBatchThirtyDefinition> All { get; } =
    [
        Tellurion01,
        TheDamUtilityKey1,
        TheDamUtilityKey2,
        TheDamUtilityKey3,
        TheDamUtilityKey4,
        Thermostat,
        Toaster,
        TorchGinger,
        TornBlanket,
        TrainModel,
    ];
}
