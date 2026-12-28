using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted plant consumable <c>ItemDataAsset</c>, <c>BP_Item_*</c> CDO, and
/// <c>BP_Actor_*</c> CDO from <c>next-batch-consumables-3.json</c>. Absent, null, and unmapped fields remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short technical item name (for example <c>Agave</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_*</c> asset.</param>
/// <param name="BlueprintItemPackage">Unreal package path of the <c>BP_Item_*</c> asset.</param>
/// <param name="BlueprintActorPackage">Unreal package path of the <c>BP_Actor_*</c> asset.</param>
/// <param name="ItemClass">Soft class path of <c>ItemClass</c>.</param>
/// <param name="ItemActorClass">Soft class path of <c>ItemActorClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <c>null</c> when absent.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>.</param>
/// <param name="ConsumedOnUse">Serialized <c>bConsumedOnUse</c>.</param>
/// <param name="ConsumedOnUseSecondary">Serialized <c>bConsumedOnUseSecondary</c>.</param>
/// <param name="OverTime">Serialized <c>bOverTime</c> on the item CDO, or <c>null</c> when absent.</param>
/// <param name="DurationSeconds">Serialized <c>Duration</c> on the item CDO, or <c>null</c> when absent.</param>
/// <param name="BlockUseWhenBeingHealedOverTime">Serialized <c>bBlockUseWhenBeingHealedOverTime</c>, or <c>null</c> when absent.</param>
/// <param name="Healing">Serialized <c>Healing</c> on the item CDO, or <c>null</c> when absent.</param>
/// <param name="HoldDurationSeconds">Serialized <c>HoldDuration</c> on the item CDO.</param>
/// <param name="EffectImport">Raw import index of <c>Effect</c> on the item CDO, or <c>null</c> when absent.</param>
/// <param name="FinishUseEffectImport">Raw import index of <c>FinishUseEffect</c> on the item CDO.</param>
/// <param name="ItemDataAssetImport">Raw import index of <c>ItemDataAsset</c> on the item CDO.</param>
/// <param name="ActorItemDataAssetImport">Raw import index of <c>ItemDataAsset</c> on the actor CDO.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags.</param>
/// <param name="DisplayTags">Serialized <c>DisplayTags</c> gameplay tags.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="StaticLootPlacementSocketTags">Socket tags from <c>StaticLootPlacement</c>.</param>
/// <param name="OnUseEffectPath">Asset path of <c>OnUseEffect.EffectDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="OnUseSecondaryEffectPath">Asset path of <c>OnUseSecondaryEffect.EffectDataAsset</c>, or <c>null</c> when absent.</param>
/// <param name="PersistenceDataAssetPath">Asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="PickupEffectsPath">Asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="UnmappedComponentExports">Explicit placeholder for unmapped class/function/component exports; always <c>null</c>.</param>
public sealed record ExtractedPlantConsumableDefinition(
    string Name,
    string DataAssetPackage,
    string BlueprintItemPackage,
    string BlueprintActorPackage,
    string ItemClass,
    string ItemActorClass,
    string DefaultPickupMesh,
    double Weight,
    int ItemCategory,
    int? Purpose,
    int DevelopmentAvailability,
    int MaxStackCount,
    bool ConsumedOnUse,
    bool ConsumedOnUseSecondary,
    bool? OverTime,
    double? DurationSeconds,
    bool? BlockUseWhenBeingHealedOverTime,
    double? Healing,
    double HoldDurationSeconds,
    int? EffectImport,
    int FinishUseEffectImport,
    int ItemDataAssetImport,
    int ActorItemDataAssetImport,
    string DialogueObjectTag,
    ImmutableArray<string> InventoryItemTypeTags,
    ImmutableArray<string> DropTags,
    ImmutableArray<string> DisplayTags,
    ImmutableArray<string> Tags,
    ImmutableArray<string> StaticLootPlacementSocketTags,
    string? OnUseEffectPath,
    string? OnUseSecondaryEffectPath,
    string? PersistenceDataAssetPath,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? UnmappedComponentExports);

/// <summary>
/// Final four extracted plant consumable definitions (<c>Agave</c>, <c>Moss</c>, <c>Mushroom</c>, and <c>Resin</c>)
/// from cooked <c>next-batch-consumables-3.json</c>. Absent and undecoded fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedPlantConsumables
{
    private const string StartUseMossEffect = "/Game/Pioneer/Effects/DataAssets/Items/DA_StartUseMoss.DA_StartUseMoss";

    private static readonly ImmutableArray<string> s_sharedItemTypeTags =
        ["Inventory.ItemType.Consumable", "Inventory.ItemType.Improvised"];

    private static readonly ImmutableArray<string> s_sharedDisplayTags = ["UI.HUD.Throwable"];
    private static readonly ImmutableArray<string> s_sharedReleaseTags = ["Online.Release.Base"];

    /// <summary>Agave — <c>DA_Item_Consumable_Agave</c>.</summary>
    public static ExtractedPlantConsumableDefinition Agave { get; } =
        new ExtractedPlantConsumableDefinition(
            Name: "Agave",
            DataAssetPackage: "/Game/Pioneer/Items/Consumables/Agave/DA_Item_Consumable_Agave",
            BlueprintItemPackage: "/Game/Pioneer/Items/Consumables/Agave/BP_Item_Consumable_Agave",
            BlueprintActorPackage: "/Game/Pioneer/Items/Consumables/Agave/BP_Actor_Consumable_Agave",
            ItemClass: "/Game/Pioneer/Items/Consumables/Agave/BP_Item_Consumable_Agave.BP_Item_Consumable_Agave_C",
            ItemActorClass: "/Game/Pioneer/Items/Consumables/Agave/BP_Actor_Consumable_Agave.BP_Actor_Consumable_Agave_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Consumables/Agave/SM_Agave_01_A.SM_Agave_01_A",
            Weight: 0.2,
            ItemCategory: 2,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 10,
            ConsumedOnUse: true,
            ConsumedOnUseSecondary: true,
            OverTime: true,
            DurationSeconds: 10,
            BlockUseWhenBeingHealedOverTime: true,
            Healing: null,
            HoldDurationSeconds: 1,
            EffectImport: null,
            FinishUseEffectImport: -7,
            ItemDataAssetImport: -10,
            ActorItemDataAssetImport: -13,
            DialogueObjectTag: "DialogueBucketParameter.Item.Agave",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Mid", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
            DisplayTags: s_sharedDisplayTags,
            Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
            StaticLootPlacementSocketTags: ["Socket.LootContainer.Nature.Agave"],
            OnUseEffectPath: "/Game/Pioneer/Effects/DataAssets/Items/DA_Apple_Use.DA_Apple_Use",
            OnUseSecondaryEffectPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            UnmappedComponentExports: null);

    /// <summary>Moss — <c>DA_Item_Consumable_Moss</c>.</summary>
    public static ExtractedPlantConsumableDefinition Moss { get; } =
        new ExtractedPlantConsumableDefinition(
            Name: "Moss",
            DataAssetPackage: "/Game/Pioneer/Items/Consumables/Moss/DA_Item_Consumable_Moss",
            BlueprintItemPackage: "/Game/Pioneer/Items/Consumables/Moss/BP_Item_Consumable_Moss",
            BlueprintActorPackage: "/Game/Pioneer/Items/Consumables/Moss/BP_Actor_Consumable_Moss",
            ItemClass: "/Game/Pioneer/Items/Consumables/Moss/BP_Item_Consumable_Moss.BP_Item_Consumable_Moss_C",
            ItemActorClass: "/Game/Pioneer/Items/Consumables/Moss/BP_Actor_Consumable_Moss.BP_Actor_Consumable_Moss_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Consumables/Moss/SM_Moss_01_A.SM_Moss_01_A",
            Weight: 0.3,
            ItemCategory: 2,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 10,
            ConsumedOnUse: true,
            ConsumedOnUseSecondary: true,
            OverTime: true,
            DurationSeconds: 10,
            BlockUseWhenBeingHealedOverTime: true,
            Healing: null,
            HoldDurationSeconds: 1,
            EffectImport: null,
            FinishUseEffectImport: -7,
            ItemDataAssetImport: -10,
            ActorItemDataAssetImport: -13,
            DialogueObjectTag: "DialogueBucketParameter.Item.Moss",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Type.Salvage.Material.Rare"],
            DisplayTags: s_sharedDisplayTags,
            Tags: s_sharedReleaseTags,
            StaticLootPlacementSocketTags: ["Socket.LootContainer.Nature.Moss", "Socket.LootContainer.Nature.WaterTank"],
            OnUseEffectPath: StartUseMossEffect,
            OnUseSecondaryEffectPath: StartUseMossEffect,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            UnmappedComponentExports: null);

    /// <summary>Mushroom — <c>DA_Item_Consumable_Mushroom</c>.</summary>
    public static ExtractedPlantConsumableDefinition Mushroom { get; } =
        new ExtractedPlantConsumableDefinition(
            Name: "Mushroom",
            DataAssetPackage: "/Game/Pioneer/Items/Consumables/Mushroom/DA_Item_Consumable_Mushroom",
            BlueprintItemPackage: "/Game/Pioneer/Items/Consumables/Mushroom/BP_Item_Consumable_Mushroom",
            BlueprintActorPackage: "/Game/Pioneer/Items/Consumables/Mushroom/BP_Actor_Consumable_Mushroom",
            ItemClass: "/Game/Pioneer/Items/Consumables/Mushroom/BP_Item_Consumable_Mushroom.BP_Item_Consumable_Mushroom_C",
            ItemActorClass: "/Game/Pioneer/Items/Consumables/Mushroom/BP_Actor_Consumable_Mushroom.BP_Actor_Consumable_Mushroom_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Consumables/Mushroom/SM_Mushroom_01_A.SM_Mushroom_01_A",
            Weight: 0.2,
            ItemCategory: 2,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 10,
            ConsumedOnUse: true,
            ConsumedOnUseSecondary: true,
            OverTime: null,
            DurationSeconds: null,
            BlockUseWhenBeingHealedOverTime: null,
            Healing: 15,
            HoldDurationSeconds: 1,
            EffectImport: -3,
            FinishUseEffectImport: -8,
            ItemDataAssetImport: -12,
            ActorItemDataAssetImport: -13,
            DialogueObjectTag: "DialogueBucketParameter.Item.Mushroom",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Tier.Mid", "Item.Drop.Type.Salvage.Trinket.Birdnest"],
            DisplayTags: s_sharedDisplayTags,
            Tags: s_sharedReleaseTags,
            StaticLootPlacementSocketTags: ["Socket.LootContainer.Nature.Mushroom"],
            OnUseEffectPath: null,
            OnUseSecondaryEffectPath: null,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            UnmappedComponentExports: null);

    /// <summary>Resin — <c>DA_Item_Consumable_Resin</c>.</summary>
    public static ExtractedPlantConsumableDefinition Resin { get; } =
        new ExtractedPlantConsumableDefinition(
            Name: "Resin",
            DataAssetPackage: "/Game/Pioneer/Items/Consumables/Resin/DA_Item_Consumable_Resin",
            BlueprintItemPackage: "/Game/Pioneer/Items/Consumables/Resin/BP_Item_Consumable_Resin",
            BlueprintActorPackage: "/Game/Pioneer/Items/Consumables/Resin/BP_Actor_Consumable_Resin",
            ItemClass: "/Game/Pioneer/Items/Consumables/Resin/BP_Item_Consumable_Resin.BP_Item_Consumable_Resin_C",
            ItemActorClass: "/Game/Pioneer/Items/Consumables/Resin/BP_Actor_Consumable_Resin.BP_Actor_Consumable_Resin_C",
            DefaultPickupMesh: "/Game/Pioneer/Items/Consumables/Resin/SM_Resin_01_A.SM_Resin_01_A",
            Weight: 0.4,
            ItemCategory: 2,
            Purpose: null,
            DevelopmentAvailability: 2,
            MaxStackCount: 10,
            ConsumedOnUse: true,
            ConsumedOnUseSecondary: true,
            OverTime: true,
            DurationSeconds: 10,
            BlockUseWhenBeingHealedOverTime: true,
            Healing: null,
            HoldDurationSeconds: 1,
            EffectImport: null,
            FinishUseEffectImport: -7,
            ItemDataAssetImport: -10,
            ActorItemDataAssetImport: -13,
            DialogueObjectTag: "DialogueBucketParameter.Item.Resin",
            InventoryItemTypeTags: s_sharedItemTypeTags,
            DropTags: ["Item.Drop.Category.Area.Nature", "Item.Drop.Type.Salvage.Trinket", "Item.Drop.Tier.Mid"],
            DisplayTags: s_sharedDisplayTags,
            Tags: s_sharedReleaseTags,
            StaticLootPlacementSocketTags: ["Socket.LootContainer.Nature.Pine"],
            OnUseEffectPath: StartUseMossEffect,
            OnUseSecondaryEffectPath: StartUseMossEffect,
            PersistenceDataAssetPath: null,
            PickupEffectsPath: null,
            DropEffectsPath: null,
            UnmappedComponentExports: null);

    /// <summary>All four extracted plant consumable definitions.</summary>
    public static ImmutableArray<ExtractedPlantConsumableDefinition> All { get; } =
    [
        Agave,
        Moss,
        Mushroom,
        Resin,
    ];
}
