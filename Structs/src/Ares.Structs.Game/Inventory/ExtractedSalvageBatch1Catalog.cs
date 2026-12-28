using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Serialized <c>StaticLootPlacement</c> socket entry on a salvage <c>ItemDataAsset</c>.
/// </summary>
/// <param name="SocketTag">Allowed container or world loot socket tag (<c>SocketTag.TagName</c>).</param>
/// <param name="ExcludeTags">Excluded sub-socket tags (<c>ExcludeTags</c>).</param>
public sealed record ExtractedSalvageLootPlacement(
    string SocketTag,
    ImmutableArray<string> ExcludeTags);

/// <summary>
/// Verified cooked properties for an extracted salvage <c>ItemDataAsset</c> (<c>DA_Item_Salvage_*</c>).
/// Fields absent from an asset or referencing unresolved imports remain explicitly <c>null</c>.
/// </summary>
/// <param name="Name">Short item key (e.g., <c>ARCMemoryCard</c>).</param>
/// <param name="DataAssetPackage">Unreal package path of the <c>DA_Item_Salvage_*</c> asset.</param>
/// <param name="ItemClass">Soft object path of <c>ItemClass</c>.</param>
/// <param name="DefaultPickupMesh">Soft object path of <c>DefaultPickupMesh</c>.</param>
/// <param name="Weight">Serialized <c>Weight</c>, or <c>null</c> when absent.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="MaxStackCount">Serialized <c>MaxStackCount</c>, or <c>null</c> when absent.</param>
/// <param name="DialogueObjectTag">Serialized <c>DialogueObjectTag.TagName</c>.</param>
/// <param name="DropTags">Serialized <c>DropTags</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootAvoidGroups">Serialized <c>StaticLootAvoidGroups</c> gameplay tags, or <c>null</c> when absent.</param>
/// <param name="StaticLootPlacement">Serialized <c>StaticLootPlacement</c> entries, or <c>null</c> when absent.</param>
/// <param name="Tags">Serialized <c>Tags</c> gameplay tags.</param>
/// <param name="InventoryItemTypeTags">Serialized <c>InventoryItemTypeTags</c> gameplay tags.</param>
/// <param name="PickupEffectsPath">Resolved asset path of <c>PickupEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="DropEffectsPath">Resolved asset path of <c>DropEffects</c>, or <c>null</c> when unresolved.</param>
/// <param name="PersistenceDataAssetPath">Resolved asset path of <c>PersistenceDataAsset</c>, or <c>null</c> when unresolved.</param>
/// <param name="TrailingUnverifiedPayload">Explicit placeholder for undecoded/unresolved fields; always <c>null</c>.</param>
public sealed record ExtractedSalvageItemDefinition(
    string Name,
    string DataAssetPackage,
    string ItemClass,
    string DefaultPickupMesh,
    double? Weight,
    int ItemCategory,
    int Purpose,
    int DevelopmentAvailability,
    int? MaxStackCount,
    string DialogueObjectTag,
    ImmutableArray<string>? DropTags,
    ImmutableArray<string>? StaticLootAvoidGroups,
    ImmutableArray<ExtractedSalvageLootPlacement>? StaticLootPlacement,
    ImmutableArray<string> Tags,
    ImmutableArray<string> InventoryItemTypeTags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath,
    string? TrailingUnverifiedPayload);

/// <summary>
/// Verified salvage item definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ExtractedSalvageBatch1Catalog
{
    private static readonly ImmutableArray<string> s_releaseBaseTags = ["Online.Release.Base"];
    private static readonly ImmutableArray<string> s_miscTypeTags = ["Inventory.ItemType.Misc"];
    private static readonly ImmutableArray<string> s_recyclableAvoidGroups = ["Item.Drop.Type.Salvage.Recyclables"];

    /// <summary>ARC Memory Card — <c>DA_Item_Salvage_ARCMemoryCard</c>.</summary>
    public static ExtractedSalvageItemDefinition ArcMemoryCard { get; } = new(
        Name: "ARCMemoryCard",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/DA_Item_Salvage_ARCMemoryCard",
        ItemClass: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/BP_Item_Salvage_ARCMemoryCard.BP_Item_Salvage_ARCMemoryCard_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/ARCMemoryCard/SM_ArcMemoryCard_01_A.SM_ArcMemoryCard_01_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCDataModule",
        DropTags: ["Item.Drop.Category.Area.ARC", "Item.Drop.Type.Salvage.Material.Epic"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: ["Online.Release.2.0", "Research.ItemType.Study"],
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Accordion — <c>DA_Item_Salvage_Accordion_01</c>.</summary>
    public static ExtractedSalvageItemDefinition Accordion01 { get; } = new(
        Name: "Accordion_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/Accordion_01/DA_Item_Salvage_Accordion_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/Accordion_01/BP_Item_Salvage_Accordion_01.BP_Item_Salvage_Accordion_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/Accordion_01/SM_Accordion_01_A.SM_Accordion_01_A",
        Weight: 3.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.Accordion",
        DropTags: ["Item.Drop.Category.Area.Residential", "Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_recyclableAvoidGroups,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Suitcase",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                    "Socket.LootContainer.Residential.CupboardKitchen",
                    "Socket.LootContainer.Residential.KitchenBench",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerLarge",
                ]),
            new ExtractedSalvageLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Nature",
                    "Socket.Loot.Medical",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Console",
                    "Socket.Loot.Desk.Rsr",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.Workstation",
                ]),
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Centerbench",
                    "Socket.LootContainer.Commercial.CupboardCafe",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.Gvt",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.Shelf03",
                    "Socket.LootContainer.Commercial.SosBooth01",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Industrial",
                [
                    "Socket.LootContainer.Industrial.RsrMachineM01.Door",
                    "Socket.LootContainer.Industrial.Wrh.ToolTrolley",
                ]),
            new ExtractedSalvageLootPlacement("Socket.LootContainer.OldWorld", []),
        ],
        Tags: ["FE.Actors.RaiderDen.Item.Floor", "Online.Release.Base"],
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Advanced ARC Powercell — <c>DA_Item_Salvage_AdvancedARCPowercell</c>.</summary>
    public static ExtractedSalvageItemDefinition AdvancedArcPowercell { get; } = new(
        Name: "AdvancedARCPowercell",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/DA_Item_Salvage_AdvancedARCPowercell",
        ItemClass: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/BP_Item_Salvage_AdvancedARCPowercell.BP_Item_Salvage_AdvancedARCPowercell_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/AdvancedARCPowercell/SM_PowerCell_02_A.SM_PowerCell_02_A",
        Weight: 0.5,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.AdvancedARCPowercell",
        DropTags: ["Item.Drop.Tier.High", "Item.Drop.Category.Area.ARC.AdvancedPowerCell"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Advanced Electrical Components — <c>DA_Item_Salvage_AdvancedElectricalComponents</c>.</summary>
    public static ExtractedSalvageItemDefinition AdvancedElectricalComponents { get; } = new(
        Name: "AdvancedElectricalComponents",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/DA_Item_Salvage_AdvancedElectricalComponents",
        ItemClass: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/BP_Item_Salvage_AdvancedElectricalComponents.BP_Item_Salvage_AdvancedElectricalComponents_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/AdvancedElectricalComponents/SM_AdvancedElectricalComponents_01_A.SM_AdvancedElectricalComponents_01_A",
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.AdvancedElectricalComponents",
        DropTags: ["Item.Drop.Category.Area.Electrical", "Item.Drop.Type.QuestItem", "Item.Drop.Type.Salvage.Material.Rare"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement("Socket.Loot.Console", []),
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Electrical",
                [
                    "Socket.LootContainer.Electrical.ButtonPanel",
                    "Socket.LootContainer.Electrical.CabinetDoor",
                    "Socket.LootContainer.Electrical.GeneratorM02.Lid02",
                    "Socket.LootContainer.Electrical.SolarPanel03.HatchA",
                    "Socket.LootContainer.Electrical.Transformer.PanelSmall",
                    "Socket.LootContainer.Electrical.Fusebox.PanelSmall",
                ]),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Advanced Gun Parts — <c>DA_Item_Salvage_AdvancedGunParts</c>.</summary>
    public static ExtractedSalvageItemDefinition AdvancedGunParts { get; } = new(
        Name: "AdvancedGunParts",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/DA_Item_Salvage_AdvancedGunParts",
        ItemClass: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/BP_Item_Salvage_AdvancedGunParts.BP_Item_Salvage_AdvancedGunParts_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/AdvancedGunParts/SM_ScavengingParts_Epic_01_A.SM_ScavengingParts_Epic_01_A",
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.AdvancedGunParts",
        DropTags: ["Item.Drop.Category.Area.Mechanical", "Item.Drop.Type.Salvage.Material.Rare", "Item.Drop.Category.Area.Industrial"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement("Socket.LootContainer.Mechanical", []),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Alarm Clock — <c>DA_Item_Salvage_AlarmClock</c>.</summary>
    public static ExtractedSalvageItemDefinition AlarmClock { get; } = new(
        Name: "AlarmClock",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AlarmClock/DA_Item_Salvage_AlarmClock",
        ItemClass: "/Game/Pioneer/Items/Salvage/AlarmClock/BP_Item_Salvage_AlarmClock.BP_Item_Salvage_AlarmClock_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/AlarmClock/SM_AlarmClock_01_A.SM_AlarmClock_01_A",
        Weight: 2.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.AlarmClock",
        DropTags: ["Item.Drop.Type.Salvage.Recyclables", "Item.Drop.Category.Area.Residential", "Item.Drop.Tier.Mid"],
        StaticLootAvoidGroups: s_recyclableAvoidGroups,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Residential",
                [
                    "Socket.LootContainer.Residential.Refrigerator_01",
                    "Socket.LootContainer.Residential.Wrh.Desk.DrawerSmall",
                ]),
            new ExtractedSalvageLootPlacement(
                "Socket.LootContainer.Commercial",
                [
                    "Socket.LootContainer.Commercial.CashRegister",
                    "Socket.LootContainer.Commercial.Freezer",
                    "Socket.LootContainer.Commercial.Fridge",
                    "Socket.LootContainer.Commercial.InformationTerminal",
                    "Socket.LootContainer.Commercial.StackingBox",
                ]),
            new ExtractedSalvageLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Armchair",
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.Chair",
                    "Socket.Loot.Console",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Medical",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Sofa",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                ]),
        ],
        Tags: ["FE.Actors.RaiderDen.Item.Shelf", "Online.Release.Base"],
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Ancient Fort Security Code — <c>DA_Item_Salvage_AncientFortSecurityCode</c>.</summary>
    public static ExtractedSalvageItemDefinition AncientFortSecurityCode { get; } = new(
        Name: "AncientFortSecurityCode",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AncientFortSecurityCode/DA_Item_Salvage_AncientFortSecurityCode",
        ItemClass: "/Game/Pioneer/Items/Salvage/AncientFortSecurityCode/BP_Item_Salvage_AncientFortSecurityCode.BP_Item_Salvage_AncientFortSecurityCode_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Shared/SecurityCode_01/SM_SecurityCode_01_A.SM_SecurityCode_01_A",
        Weight: null,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: null,
        DialogueObjectTag: "DialogueBucketParameter.Item.AncientFortSecurityCode",
        DropTags: null,
        StaticLootAvoidGroups: null,
        StaticLootPlacement: null,
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: ["Inventory.ItemType.Misc.KeyCode"],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Antiseptic — <c>DA_Item_Salvage_AntiSeptic</c>.</summary>
    public static ExtractedSalvageItemDefinition AntiSeptic { get; } = new(
        Name: "AntiSeptic",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/AntiSeptic/DA_Item_Salvage_AntiSeptic",
        ItemClass: "/Game/Pioneer/Items/Salvage/AntiSeptic/BP_Item_Salvage_AntiSeptic.BP_Item_Salvage_AntiSeptic_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/AntiSeptic/SM_RustRemover_01_A.SM_RustRemover_01_A",
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 5,
        DialogueObjectTag: "DialogueBucketParameter.Item.Antiseptic",
        DropTags: ["Item.Drop.Category.Area.Medical", "Item.Drop.Type.Salvage.Material.Rare"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement("Socket.LootContainer.Medical", []),
            new ExtractedSalvageLootPlacement("Socket.Loot.Medical", []),
            new ExtractedSalvageLootPlacement(
                "Socket.Loot",
                [
                    "Socket.Loot.Bus",
                    "Socket.Loot.Car01",
                    "Socket.Loot.Car02",
                    "Socket.Loot.Car03",
                    "Socket.Loot.CartSupplies",
                    "Socket.Loot.Closet",
                    "Socket.Loot.Console",
                    "Socket.Loot.Desk",
                    "Socket.Loot.DeskDisplay",
                    "Socket.Loot.Nature",
                    "Socket.Loot.Security",
                    "Socket.Loot.StorageRack",
                    "Socket.Loot.TrolleyCargo",
                    "Socket.Loot.TrolleyTools",
                    "Socket.Loot.TruckUtility_02",
                    "Socket.Loot.Workstation",
                    "Socket.Loot.WrhShelf01",
                    "Socket.Loot.Chair",
                ]),
            new ExtractedSalvageLootPlacement("Socket.LootContainer.Generic", []),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>ARC Coolant — <c>DA_Item_Salvage_ArcCoolant_01</c>.</summary>
    public static ExtractedSalvageItemDefinition ArcCoolant01 { get; } = new(
        Name: "ArcCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/DA_Item_Salvage_ArcCoolant_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/BP_Item_Salvage_ArcCoolant_01.BP_Item_Salvage_ArcCoolant_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/ArcCoolant_01/SM_ArcCoolant_01_A.SM_ArcCoolant_01_A",
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ARCCoolant",
        DropTags: ["Item.Drop.Category.Activity.Husk", "Item.Drop.Tier.High", "Item.Drop.Category.Area.ARC.Coolant"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement("Socket.LootContainer.ARC.Parasitic.Lid", []),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>Impure ARC Coolant — <c>DA_Item_Salvage_ArcImpureCoolant_01</c>.</summary>
    public static ExtractedSalvageItemDefinition ArcImpureCoolant01 { get; } = new(
        Name: "ArcImpureCoolant_01",
        DataAssetPackage: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/DA_Item_Salvage_ArcImpureCoolant_01",
        ItemClass: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/BP_Item_Salvage_ArcImpureCoolant_01.BP_Item_Salvage_ArcImpureCoolant_01_C",
        DefaultPickupMesh: "/Game/Pioneer/Items/Salvage/ArcImpureCoolant_01/SM_ArcImpureCoolant_01_A.SM_ArcImpureCoolant_01_A",
        Weight: 1.0,
        ItemCategory: 14,
        Purpose: 12,
        DevelopmentAvailability: 2,
        MaxStackCount: 3,
        DialogueObjectTag: "DialogueBucketParameter.Item.ImpureARCCoolant",
        DropTags: ["Item.Drop.Category.Activity.Husk", "Item.Drop.Tier.Low", "Item.Drop.Category.Area.ARC"],
        StaticLootAvoidGroups: null,
        StaticLootPlacement:
        [
            new ExtractedSalvageLootPlacement("Socket.LootContainer.ARC.Parasitic.Lid", []),
        ],
        Tags: s_releaseBaseTags,
        InventoryItemTypeTags: s_miscTypeTags,
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null,
        TrailingUnverifiedPayload: null);

    /// <summary>All 10 extracted batch-1 salvage item definitions.</summary>
    public static ImmutableArray<ExtractedSalvageItemDefinition> All { get; } =
    [
        ArcMemoryCard,
        Accordion01,
        AdvancedArcPowercell,
        AdvancedElectricalComponents,
        AdvancedGunParts,
        AlarmClock,
        AncientFortSecurityCode,
        AntiSeptic,
        ArcCoolant01,
        ArcImpureCoolant01,
    ];
}
