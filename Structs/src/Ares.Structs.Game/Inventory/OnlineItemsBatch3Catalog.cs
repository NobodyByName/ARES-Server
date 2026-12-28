namespace Ares.Structs.Game.Inventory;

public sealed record OnlineItemBatch3Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAsset,
    int? OverrideItemAssetId,
    int? NumberOfStationSlots,
    string? ItemsQueryDescription,
    string? DefaultItemQueryDescription,
    IReadOnlyList<string> Tags,
    int DevelopmentAvailability);

public sealed record OnlineItemPersistenceBatch3Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record OnlineItemUiMetaDataBatch3Entry(
    string PackageName,
    string AssetPath,
    string? OuterWrapper,
    string WrapperSchemaError,
    string? PersistenceDataAsset,
    string ItemNameNamespace,
    string ItemNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    string TinyIconPath,
    string IconPath,
    string BigIconPath);

public static class OnlineItemsBatch3Catalog
{
    public static OnlineItemBatch3Entry BattlePassLegacy { get; } = new(
        PackageName: "DA_OI_BattlePass_Legacy",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/LegacyBattlePass/DA_OI_BattlePass_Legacy",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Item.BattlePass", "Online.Release.2.0"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry ChamberGeneratorSlot { get; } = new(
        PackageName: "DA_OI_ChamberGeneratorSlot",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_ChamberGeneratorSlot",
        PersistenceDataAsset: null,
        OverrideItemAssetId: 407,
        NumberOfStationSlots: null,
        ItemsQueryDescription: " ALL( Online.Item.ChamberStation )",
        DefaultItemQueryDescription: null,
        Tags: ["Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry CharacterCustomizationStore { get; } = new(
        PackageName: "DA_OI_CharacterCustomizationStore",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_CharacterCustomizationStore",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry ColonyRun { get; } = new(
        PackageName: "DA_OI_ColonyRun",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_ColonyRun",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry FieldCraftingOfferOwner { get; } = new(
        PackageName: "DA_OI_FieldCraftingOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_FieldCraftingOfferOwner",
        PersistenceDataAsset: null,
        OverrideItemAssetId: 510,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry FieldSalvageOfferOwner { get; } = new(
        PackageName: "DA_OI_FieldSalvageOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_FieldSalvageOfferOwner",
        PersistenceDataAsset: null,
        OverrideItemAssetId: 511,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry ItemSkinOfferOwner { get; } = new(
        PackageName: "DA_OI_ItemSkinOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_ItemSkinOfferOwner",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Release.2.0"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry OutpostOfferOwner { get; } = new(
        PackageName: "DA_OI_OutpostOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_OutpostOfferOwner",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Release.2.0"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry RecycleOfferOwner { get; } = new(
        PackageName: "DA_OI_RecycleOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_RecycleOfferOwner",
        PersistenceDataAsset: null,
        OverrideItemAssetId: 505,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRoomSlot { get; } = new(
        PackageName: "DA_OI_Workshop_RoomSlot",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_RoomSlot",
        PersistenceDataAsset: null,
        OverrideItemAssetId: 501,
        NumberOfStationSlots: null,
        ItemsQueryDescription: " ANY( Online.Item.Workshop.Room )",
        DefaultItemQueryDescription: " ANY( Online.Item.Workshop.Room.A_01 )",
        Tags: ["Online.Item.Workshop.RoomSlot", "Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRoomA01 { get; } = new(
        PackageName: "DA_OI_Workshop_Room_A_01",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_Room_A_01",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: 7,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Item.Workshop.Room.A_01", "Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRoomB01 { get; } = new(
        PackageName: "DA_OI_Workshop_Room_B_01",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_Room_B_01",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: 8,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Item.Workshop.Room.B_01", "Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRoomC01 { get; } = new(
        PackageName: "DA_OI_Workshop_Room_C_01",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_Room_C_01",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: 13,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Item.Workshop.Room.C_01", "Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRoomD01 { get; } = new(
        PackageName: "DA_OI_Workshop_Room_D_01",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_Room_D_01",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: 17,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Online.Item.Workshop.Room.D_01", "Item.Flag.Unique", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry WorkshopRootItem { get; } = new(
        PackageName: "DA_OI_Workshop_RootItem",
        AssetPath: "/Game/Pioneer/Online/Items/DA_OI_Workshop_RootItem",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: " ALL( Online.Item.Workshop.RoomSlot )",
        DefaultItemQueryDescription: null,
        Tags: ["Online.Item.Workshop.TreeRoot", "Item.Flag.Unique", "Item.Flag.Persistent", "Online.Release.Base"],
        DevelopmentAvailability: 2);

    public static OnlineItemBatch3Entry UnlockOutpostBaseTier { get; } = new(
        PackageName: "DA_OI_Unlock_OutpostBaseTier",
        AssetPath: "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostBaseTier/DA_OI_Unlock_OutpostBaseTier",
        PersistenceDataAsset: null,
        OverrideItemAssetId: null,
        NumberOfStationSlots: null,
        ItemsQueryDescription: null,
        DefaultItemQueryDescription: null,
        Tags: ["Item.Flag.Unlock", "Item.Flag.Persistent", "Online.Release.2.0"],
        DevelopmentAvailability: 2);

    public static OnlineItemPersistenceBatch3Entry PersistenceBattlePassFrozenTrailPremium1 { get; } = new(
        PackageName: "DA_Persistence_BattlePass_FrozenTrail_Premium1",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/FrozenTrailBattlePass/DA_Persistence_BattlePass_FrozenTrail_Premium1",
        IdentifierTag: "Online.Item.Battlepass.FrozenTrail.Premium",
        AssetId: 1038277689);

    public static OnlineItemPersistenceBatch3Entry PersistenceBattlePassLegacy { get; } = new(
        PackageName: "DA_Persistence_BattlePass_Legacy",
        AssetPath: "/Game/Pioneer/Online/Items/Battlepass/LegacyBattlePass/DA_Persistence_BattlePass_Legacy",
        IdentifierTag: "Online.Item.Battlepass.Legacy",
        AssetId: 899318129);

    public static OnlineItemPersistenceBatch3Entry PersistenceCharacterCustomizationStore { get; } = new(
        PackageName: "DA_Persistence_CharacterCustomizationStore",
        AssetPath: "/Game/Pioneer/Online/Items/DA_Persistence_CharacterCustomizationStore",
        IdentifierTag: "Online.Store.CharacterCustomization",
        AssetId: 937517099);

    public static OnlineItemPersistenceBatch3Entry PersistenceColonyRun { get; } = new(
        PackageName: "DA_Persistence_ColonyRun",
        AssetPath: "/Game/Pioneer/Online/Items/DA_Persistence_ColonyRun",
        IdentifierTag: "Online.Item.ColonyRun",
        AssetId: 489435858);

    public static OnlineItemPersistenceBatch3Entry PersistenceItemSkinOfferOwner { get; } = new(
        PackageName: "DA_Persistence_ItemSkinOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_Persistence_ItemSkinOfferOwner",
        IdentifierTag: "Online.ItemSkinOfferOwner",
        AssetId: 966739750);

    public static OnlineItemPersistenceBatch3Entry PersistenceOutpostOfferOwner { get; } = new(
        PackageName: "DA_Persistence_OutpostOfferOwner",
        AssetPath: "/Game/Pioneer/Online/Items/DA_Persistence_OutpostOfferOwner",
        IdentifierTag: "Online.Outpost.OfferOwner",
        AssetId: -1558549277);

    public static OnlineItemPersistenceBatch3Entry PersistenceWorkshopRootItem { get; } = new(
        PackageName: "DA_Persistence_Workshop_RootItem",
        AssetPath: "/Game/Pioneer/Online/Items/DA_Persistence_Workshop_RootItem",
        IdentifierTag: "Online.Item.Workshop.TreeRoot",
        AssetId: -1264657974);

    public static OnlineItemPersistenceBatch3Entry PersistenceOutpostRoomsInstalled { get; } = new(
        PackageName: "DA_Persistence_OutpostRoomsInstalled",
        AssetPath: "/Game/Pioneer/Online/Items/Outpost/Meta/RoomsInstalled/DA_Persistence_OutpostRoomsInstalled",
        IdentifierTag: "Online.Item.Meta.Outpost.RoomsInstalled",
        AssetId: -952298863);

    public static OnlineItemUiMetaDataBatch3Entry OutpostRoomsInstalledMetaData { get; } = new(
        PackageName: "DA_UIMetaData_OutpostRoomsInstalled",
        AssetPath: "/Game/Pioneer/Online/Items/Outpost/Meta/RoomsInstalled/DA_UIMetaData_OutpostRoomsInstalled",
        OuterWrapper: null,
        WrapperSchemaError: "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
        PersistenceDataAsset: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        ItemNameKey: "ID_OUTPOST_ROOMS_INSTALLED",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Outpost.ST_Outpost",
        DescriptionKey: "ID_OUTPOST_ROOMS_INSTALLED",
        TinyIconPath: "/Game/Pioneer/UI/Assets/Social/T_Icon_Platform_Embark.T_Icon_Platform_Embark",
        IconPath: "/Game/Pioneer/UI/Assets/Social/T_Icon_Platform_Embark.T_Icon_Platform_Embark",
        BigIconPath: "/Game/Pioneer/UI/Assets/Social/T_Icon_Platform_Embark.T_Icon_Platform_Embark");

    public static IReadOnlyList<OnlineItemBatch3Entry> Items { get; } =
    [
        BattlePassLegacy,
        ChamberGeneratorSlot,
        CharacterCustomizationStore,
        ColonyRun,
        FieldCraftingOfferOwner,
        FieldSalvageOfferOwner,
        ItemSkinOfferOwner,
        OutpostOfferOwner,
        RecycleOfferOwner,
        WorkshopRoomSlot,
        WorkshopRoomA01,
        WorkshopRoomB01,
        WorkshopRoomC01,
        WorkshopRoomD01,
        WorkshopRootItem,
        UnlockOutpostBaseTier,
    ];

    public static IReadOnlyList<OnlineItemPersistenceBatch3Entry> PersistenceEntries { get; } =
    [
        PersistenceBattlePassFrozenTrailPremium1,
        PersistenceBattlePassLegacy,
        PersistenceCharacterCustomizationStore,
        PersistenceColonyRun,
        PersistenceItemSkinOfferOwner,
        PersistenceOutpostOfferOwner,
        PersistenceWorkshopRootItem,
        PersistenceOutpostRoomsInstalled,
    ];

    public static IReadOnlyList<OnlineItemUiMetaDataBatch3Entry> UiMetaDataEntries { get; } =
    [
        OutpostRoomsInstalledMetaData,
    ];
}
