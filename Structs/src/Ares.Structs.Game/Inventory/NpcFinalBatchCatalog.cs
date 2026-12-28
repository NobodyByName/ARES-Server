using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_Item_NPC_*</c> data asset from
/// <c>next-batch-npc-final.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record NpcFinalBatchItemDefinition(
    string Name,
    string DataAssetPackage,
    string BackgroundActorTag,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    int? ItemCategory,
    int? Purpose,
    double? Weight,
    int? MaxStackCount,
    bool? CanDrop,
    string? DialogueObjectTag,
    ImmutableArray<string>? InventoryItemTypeTags,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string> Tags,
    int SerialSize,
    bool DataAssetReadComplete,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified final batch of all eight NPC item definitions extracted from cooked
/// <c>next-batch-npc-final.json</c>. Absent, null, and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class NpcFinalBatchCatalog
{
    /// <summary>Apollo NPC item — <c>DA_Item_NPC_Apollo</c>.</summary>
    public static NpcFinalBatchItemDefinition Apollo { get; } =
        new(
            Name: "NPC_Apollo",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Apollo/DA_Item_NPC_Apollo",
            BackgroundActorTag: "FE.Actors.NPC.Apollo",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Apollo", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Bilguun NPC item — <c>DA_Item_NPC_Bilguun</c>.</summary>
    public static NpcFinalBatchItemDefinition Bilguun { get; } =
        new(
            Name: "NPC_Bilguun",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Bilguun/DA_Item_NPC_Bilguun",
            BackgroundActorTag: "FE.Actors.NPC.Bilguun",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Bilguun", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Celeste NPC item — <c>DA_Item_NPC_Celeste</c>.</summary>
    public static NpcFinalBatchItemDefinition Celeste { get; } =
        new(
            Name: "NPC_Celeste",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Celeste/DA_Item_NPC_Celeste",
            BackgroundActorTag: "FE.Actors.NPC.Celeste",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Celeste", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Juanito NPC item — <c>DA_Item_NPC_Juanito</c>.</summary>
    public static NpcFinalBatchItemDefinition Juanito { get; } =
        new(
            Name: "NPC_Juanito",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Juanito/DA_Item_NPC_Juanito",
            BackgroundActorTag: "FE.Actors.NPC.Juanito",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Juanito", "Online.Release.1.26", "Item.Flag.Unlock"],
            SerialSize: 53,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Lance NPC item — <c>DA_Item_NPC_Lance</c>.</summary>
    public static NpcFinalBatchItemDefinition Lance { get; } =
        new(
            Name: "NPC_Lance",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Lance/DA_Item_NPC_Lance",
            BackgroundActorTag: "FE.Actors.NPC.Lance",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Lance", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Posh NPC item — <c>DA_Item_NPC_Posh</c>.</summary>
    public static NpcFinalBatchItemDefinition Posh { get; } =
        new(
            Name: "NPC_Posh",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Posh/DA_Item_NPC_Posh",
            BackgroundActorTag: "FE.Actors.NPC.Posh",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Posh", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>Shani NPC item — <c>DA_Item_NPC_Shani</c>.</summary>
    public static NpcFinalBatchItemDefinition Shani { get; } =
        new(
            Name: "NPC_Shani",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/Shani/DA_Item_NPC_Shani",
            BackgroundActorTag: "FE.Actors.NPC.Shani",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.Shani", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>TianWen NPC item — <c>DA_Item_NPC_TianWen</c>.</summary>
    public static NpcFinalBatchItemDefinition TianWen { get; } =
        new(
            Name: "NPC_TianWen",
            DataAssetPackage: "/Game/Pioneer/Items/NPC/TianWen/DA_Item_NPC_TianWen",
            BackgroundActorTag: "FE.Actors.NPC.TianWen",
            PersistenceDataAssetImport: -7,
            PersistenceDataAssetPath: null,
            DevelopmentAvailability: 2,
            ItemCategory: null,
            Purpose: null,
            Weight: null,
            MaxStackCount: null,
            CanDrop: null,
            DialogueObjectTag: null,
            InventoryItemTypeTags: null,
            DropTags: null,
            Tags: ["Item.NPC.TianWen", "Online.Release.Base"],
            SerialSize: 45,
            DataAssetReadComplete: true,
            TrailingUnverifiedPayload: null);

    /// <summary>All eight verified NPC item definitions from <c>next-batch-npc-final.json</c>.</summary>
    public static ImmutableArray<NpcFinalBatchItemDefinition> All { get; } =
    [
        Apollo,
        Bilguun,
        Celeste,
        Juanito,
        Lance,
        Posh,
        Shani,
        TianWen,
    ];
}
