namespace Ares.Structs.Game.Inventory;

public sealed record AscendedFirearmBatch6Entry(
    string PackageName,
    string AssetPath,
    string? ItemActorClass,
    int ItemCategory,
    int DevelopmentAvailability,
    int? Rarity,
    int? Purpose,
    bool? CanDrop,
    int? MaxStackCount,
    double Weight,
    IReadOnlyList<string> Tags,
    IReadOnlyList<string> InventoryItemTypeTags,
    IReadOnlyList<string>? DropTags);

public static class AscendedFirearmsBatch6Catalog
{
    public static AscendedFirearmBatch6Entry ShotgunPumpAction01MoreReload { get; } = new(
        PackageName: "DA_Item_Shotgun_PumpAction_01_MoreReload",
        AssetPath: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/Permutations/DA_Item_Shotgun_PumpAction_01_MoreReload",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_WeaponActor_Shotgun_PumpAction_01.BP_WeaponActor_Shotgun_PumpAction_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 8.0,
        Tags:
        [
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.ShotgunPumpAction01",
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry ShotgunPumpAction01MoreReloadSlugRounds { get; } = new(
        PackageName: "DA_Item_Shotgun_PumpAction_01_MoreReload_SlugRounds",
        AssetPath: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/Permutations/DA_Item_Shotgun_PumpAction_01_MoreReload_SlugRounds",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_WeaponActor_Shotgun_PumpAction_01.BP_WeaponActor_Shotgun_PumpAction_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 8.0,
        Tags:
        [
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.ShotgunPumpAction01",
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry ShotgunPumpAction01SlugRounds { get; } = new(
        PackageName: "DA_Item_Shotgun_PumpAction_01_SlugRounds",
        AssetPath: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Ascended/Permutations/DA_Item_Shotgun_PumpAction_01_SlugRounds",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/BP_WeaponActor_Shotgun_PumpAction_01.BP_WeaponActor_Shotgun_PumpAction_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 8.0,
        Tags:
        [
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.ShotgunPumpAction01",
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SniperRifleBoltActionMedium01Ascended { get; } = new(
        PackageName: "DA_Item_SniperRifle_BoltAction_Medium_01_Ascended",
        AssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/DA_Item_SniperRifle_BoltAction_Medium_01_Ascended",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 7.0,
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SniperRifleBoltActionMedium01AntiWeakPoint { get; } = new(
        PackageName: "DA_Item_SniperRifle_BoltAction_Medium_01_AntiWeakPoint",
        AssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Item_SniperRifle_BoltAction_Medium_01_AntiWeakPoint",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 7.0,
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SniperRifleBoltActionMedium01StraightBolt { get; } = new(
        PackageName: "DA_Item_SniperRifle_BoltAction_Medium_01_StraightBolt",
        AssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Item_SniperRifle_BoltAction_Medium_01_StraightBolt",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 7.0,
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SniperRifleBoltActionMedium01StraightBoltAntiWeakPoint { get; } = new(
        PackageName: "DA_Item_SniperRifle_BoltAction_Medium_01_StraightBolt_AntiWeakPoint",
        AssetPath: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Ascended/Permutations/DA_Item_SniperRifle_BoltAction_Medium_01_StraightBolt_AntiWeakPoint",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/BP_WeaponActor_SniperRifle_BoltAction_Medium_01.BP_WeaponActor_SniperRifle_BoltAction_Medium_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: null,
        MaxStackCount: null,
        Weight: 7.0,
        Tags:
        [
            "Item.Flag.Upgraded",
            "Online.Release.2.0",
            "ItemSkin.ItemType.SkinnableItem",
            "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01",
        ],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SpecialBeamRifle01Ascended { get; } = new(
        PackageName: "DA_Item_Special_BeamRifle_01_Ascended",
        AssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/DA_Item_Special_BeamRifle_01_Ascended",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_WeaponActor_Special_BeamRifle_01.BP_WeaponActor_Special_BeamRifle_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: false,
        MaxStackCount: null,
        Weight: 14.0,
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SpecialBeamRifle01AntiWeakPoint { get; } = new(
        PackageName: "DA_Item_Special_BeamRifle_01_AntiWeakPoint",
        AssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Item_Special_BeamRifle_01_AntiWeakPoint",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_WeaponActor_Special_BeamRifle_01.BP_WeaponActor_Special_BeamRifle_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: false,
        MaxStackCount: null,
        Weight: 14.0,
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static AscendedFirearmBatch6Entry SpecialBeamRifle01AntiWeakPointBiggerMag { get; } = new(
        PackageName: "DA_Item_Special_BeamRifle_01_AntiWeakPoint_BiggerMag",
        AssetPath: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/Ascended/Permutations/DA_Item_Special_BeamRifle_01_AntiWeakPoint_BiggerMag",
        ItemActorClass: "/Game/Pioneer/Items/Firearms/Special_BeamRifle_01/BP_WeaponActor_Special_BeamRifle_01.BP_WeaponActor_Special_BeamRifle_01_C",
        ItemCategory: 1,
        DevelopmentAvailability: 2,
        Rarity: null,
        Purpose: 8,
        CanDrop: false,
        MaxStackCount: null,
        Weight: 14.0,
        Tags: ["Item.Flag.Upgraded", "Online.Release.2.0"],
        InventoryItemTypeTags: ["Inventory.ItemType.Weapon.Firearm"],
        DropTags: null);

    public static IReadOnlyList<AscendedFirearmBatch6Entry> All { get; } =
    [
        ShotgunPumpAction01MoreReload,
        ShotgunPumpAction01MoreReloadSlugRounds,
        ShotgunPumpAction01SlugRounds,
        SniperRifleBoltActionMedium01Ascended,
        SniperRifleBoltActionMedium01AntiWeakPoint,
        SniperRifleBoltActionMedium01StraightBolt,
        SniperRifleBoltActionMedium01StraightBoltAntiWeakPoint,
        SpecialBeamRifle01Ascended,
        SpecialBeamRifle01AntiWeakPoint,
        SpecialBeamRifle01AntiWeakPointBiggerMag,
    ];
}
