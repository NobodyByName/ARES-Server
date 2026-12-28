using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted shield (armor) item <c>ItemDataAsset</c> and its paired
/// Blueprint class default object (<c>Default__BP_Item_Armor_*_C</c>). Fields absent from the asset or referencing
/// unresolved imports remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short armor key (e.g., <c>LightBody</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Armor_*</c> asset.</param>
/// <param name="BlueprintPackage">Unreal package path of the <c>BP_Item_Armor_*</c> asset.</param>
/// <param name="ItemClass">Soft object path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="PartPath">Soft object path of <c>Part</c> on the Blueprint CDO.</param>
/// <param name="Weight">Serialized <c>Weight</c> on the <c>ItemDataAsset</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="VisualArmorType">Serialized <c>VisualArmorType</c> enum value on the Blueprint CDO.</param>
/// <param name="MaxArmorHealth">Serialized <c>MaxArmorHealth</c> on the Blueprint CDO.</param>
/// <param name="DamageMitigationPerPlate">Serialized <c>DamageMitigationPerPlate</c> on the Blueprint CDO.</param>
/// <param name="DurabilityLossFromArmorDamage">Serialized <c>DurabilityLossFromArmorDamage</c> on the Blueprint CDO, or null when absent.</param>
/// <param name="AllowMobileRepair">Serialized <c>bAllowMobileRepair</c> on the Blueprint CDO.</param>
/// <param name="ArmorZones">Serialized <c>ArmorZones</c> enum names on the Blueprint CDO.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags, or null when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="QuestTags">Serialized <c>QuestTags</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="PickupEffectsPath">Resolved asset path of <c>PickupEffects</c>, or null when unresolved.</param>
/// <param name="DropEffectsPath">Resolved asset path of <c>DropEffects</c>, or null when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Resolved asset path of <c>PersistenceDataAsset</c>, or null when unresolved.</param>
/// <param name="ArmorQualitySetPath">Resolved asset path of <c>ArmorQualitySet</c>, or null when unresolved.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded/unresolved fields; always null.</param>
public sealed record ExtractedShieldDefinition(
    string Name,
    string DataAssetPackage,
    string BlueprintPackage,
    string ItemClass,
    string DefaultPickupMesh,
    string PartPath,
    double Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int VisualArmorType,
    double MaxArmorHealth,
    double DamageMitigationPerPlate,
    double? DurabilityLossFromArmorDamage,
    bool AllowMobileRepair,
    ImmutableArray<string> ArmorZones,
    string DialogueObjectTag,
    ImmutableArray<string> DropTags,
    ImmutableArray<string>? DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> QuestTags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? ArmorQualitySetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified Light, Medium, and Heavy shield definitions extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedShieldsCatalog
{
    private static readonly ImmutableArray<string> s_allArmorZones =
    [
        "EArmorZone::Body",
        "EArmorZone::Head",
        "EArmorZone::Legs",
    ];

    /// <summary>Light Shield — <c>DA_Item_Armor_LightBody</c> / <c>BP_Item_Armor_LightBody</c>.</summary>
    public static ExtractedShieldDefinition LightBody { get; } = new(
        Name: "LightBody",
        DataAssetPackage: "/Game/Pioneer/Items/Armor/LightBody/DA_Item_Armor_LightBody",
        BlueprintPackage: "/Game/Pioneer/Items/Armor/LightBody/BP_Item_Armor_LightBody",
        ItemClass: "/Game/Pioneer/Items/Armor/LightBody/BP_Item_Armor_LightBody.BP_Item_Armor_LightBody_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Armor/LightBody/SM_Armor_01_Default_Light_Pickup.SM_Armor_01_Default_Light_Pickup",
        PartPath: "/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_LightArmor.DA_CP_Backpack_Alpha_LightArmor",
        Weight: 5.0,
        ItemCategory: 10,
        Purpose: 11,
        DevelopmentAvailability: 2,
        VisualArmorType: 1,
        MaxArmorHealth: 40.0,
        DamageMitigationPerPlate: 0.4,
        DurabilityLossFromArmorDamage: null,
        AllowMobileRepair: true,
        ArmorZones: s_allArmorZones,
        DialogueObjectTag: "DialogueBucketParameter.Item.LightArmor",
        DropTags: ["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.Low"],
        DisplayTags: null,
        Tags: ["Online.Release.Base"],
        QuestTags: ["Quest.Groups.Items.AllArmor"],
        InventoryItemTypeTags: ["Inventory.ItemType.Armor.Light"],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ArmorQualitySetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Medium Shield — <c>DA_Item_Armor_MediumBody</c> / <c>BP_Item_Armor_MediumBody</c>.</summary>
    public static ExtractedShieldDefinition MediumBody { get; } = new(
        Name: "MediumBody",
        DataAssetPackage: "/Game/Pioneer/Items/Armor/MediumBody/DA_Item_Armor_MediumBody",
        BlueprintPackage: "/Game/Pioneer/Items/Armor/MediumBody/BP_Item_Armor_MediumBody",
        ItemClass: "/Game/Pioneer/Items/Armor/MediumBody/BP_Item_Armor_MediumBody.BP_Item_Armor_MediumBody_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Armor/MediumBody/SM_Armor_01_Default_Medium_Pickup.SM_Armor_01_Default_Medium_Pickup",
        PartPath: "/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_Base_MediumArmor.DA_CP_Backpack_Alpha_Base_MediumArmor",
        Weight: 7.0,
        ItemCategory: 10,
        Purpose: 11,
        DevelopmentAvailability: 2,
        VisualArmorType: 2,
        MaxArmorHealth: 70.0,
        DamageMitigationPerPlate: 0.425,
        DurabilityLossFromArmorDamage: null,
        AllowMobileRepair: true,
        ArmorZones: s_allArmorZones,
        DialogueObjectTag: "DialogueBucketParameter.Item.MediumArmor",
        DropTags: ["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.Mid"],
        DisplayTags: ["UI.ItemClassification.Category.Armor"],
        Tags: ["Online.Release.Base"],
        QuestTags: ["Quest.Groups.Items.AllArmor"],
        InventoryItemTypeTags: ["Inventory.ItemType.Armor.Medium"],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ArmorQualitySetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Heavy Shield — <c>DA_Item_Armor_HeavyBody</c> / <c>BP_Item_Armor_HeavyBody</c>.</summary>
    public static ExtractedShieldDefinition HeavyBody { get; } = new(
        Name: "HeavyBody",
        DataAssetPackage: "/Game/Pioneer/Items/Armor/HeavyBody/DA_Item_Armor_HeavyBody",
        BlueprintPackage: "/Game/Pioneer/Items/Armor/HeavyBody/BP_Item_Armor_HeavyBody",
        ItemClass: "/Game/Pioneer/Items/Armor/HeavyBody/BP_Item_Armor_HeavyBody.BP_Item_Armor_HeavyBody_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Armor/HeavyBody/SM_Armor_01_Default_Heavy_Pickup.SM_Armor_01_Default_Heavy_Pickup",
        PartPath: "/Game/Pioneer/Characters/Backpacks/Alpha/Skins/Base/DA_CP_Backpack_Alpha_HeavyArmor.DA_CP_Backpack_Alpha_HeavyArmor",
        Weight: 9.0,
        ItemCategory: 10,
        Purpose: 11,
        DevelopmentAvailability: 2,
        VisualArmorType: 3,
        MaxArmorHealth: 90.0,
        DamageMitigationPerPlate: 0.525,
        DurabilityLossFromArmorDamage: 0.15,
        AllowMobileRepair: true,
        ArmorZones: s_allArmorZones,
        DialogueObjectTag: "DialogueBucketParameter.Item.HeavyArmor",
        DropTags: ["Item.Drop.Type.Equipment.Armor", "Item.Drop.Tier.High"],
        DisplayTags: null,
        Tags: ["Online.Release.Base"],
        QuestTags: ["Quest.Groups.Items.AllArmor"],
        InventoryItemTypeTags: ["Inventory.ItemType.Armor.Heavy"],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        ArmorQualitySetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All three extracted shield definitions.</summary>
    public static ImmutableArray<ExtractedShieldDefinition> All { get; } =
    [
        LightBody,
        MediumBody,
        HeavyBody,
    ];
}
