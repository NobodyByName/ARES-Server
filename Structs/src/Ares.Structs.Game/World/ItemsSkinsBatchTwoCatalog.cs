using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an item skin group extracted from
/// <c>/Game/Pioneer/Items/ItemSkins/</c> in batch 2. Undecoded outer <c>UIMetaDataAsset</c>
/// exports, unresolved <c>PersistenceDataAsset</c> references, absent <c>Outlander</c>
/// persistence/item entries, and empty <c>Source</c> strings are explicitly <see langword="null"/>.
/// </summary>
public sealed record ItemSkinBatchTwoDefinition(
    string SkinKey,
    string? PersistencePackage,
    string? PersistenceAssetName,
    string? IdentifierTag,
    int? AssetId,
    string? ItemSkinPackage,
    ImmutableArray<string>? Tags,
    string? ReleaseTag,
    ImmutableArray<string>? SkinnableItemTags,
    int? DevelopmentAvailability,
    string? ItemSkinPersistenceDataAsset,
    string UiMetaDataPackage,
    string UiMetaDataInnerExportName,
    string? UiMetaDataOuterPayload,
    string? UiMetaDataPersistenceDataAsset,
    string IconMaterialPath,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource);

/// <summary>
/// Verified item skin definitions (batch 2) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 34 exports under <c>/Game/Pioneer/Items/ItemSkins/</c>
/// (8 <c>DA_Persistence_*</c>, 8 <c>DA_ItemSkin_*</c>, 9 <c>DA_UIMetaData_ItemSkin_*</c>).
/// </summary>
public static class ItemsSkinsBatchTwoCatalog
{
    /// <summary><c>Outlander</c> skin group (UI metadata only in batch 2).</summary>
    public static ItemSkinBatchTwoDefinition Outlander { get; } = new(
        SkinKey: "Outlander",
        PersistencePackage: null,
        PersistenceAssetName: null,
        IdentifierTag: null,
        AssetId: null,
        ItemSkinPackage: null,
        Tags: null,
        ReleaseTag: null,
        SkinnableItemTags: null,
        DevelopmentAvailability: null,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/Outlander/DA_UIMetaData_ItemSkin_Outlander",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Outlander/MI_Outlander_Icon.MI_Outlander_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_OUTLANDER",
        DisplayNameSource: null);

    /// <summary><c>RelicTerracotta</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition RelicTerracotta { get; } = new(
        SkinKey: "RelicTerracotta",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/RelicTerracotta/DA_Persistence_ItemSkin_RelicTerracotta",
        PersistenceAssetName: "DA_Persistence_ItemSkin_RelicTerracotta",
        IdentifierTag: "Online.Item.ItemSkin.RelicTerracotta",
        AssetId: 616035586,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/RelicTerracotta/DA_ItemSkin_RelicTerracotta",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.RelicTerracotta",
            "ItemSkin.SkinnableItem.HandCannonSingleAction01",
            "Online.Release.2.6",
        ],
        ReleaseTag: "Online.Release.2.6",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.HandCannonSingleAction01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/RelicTerracotta/DA_UIMetaData_ItemSkin_RelicTerracotta",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/RelicTerracotta/MI_RelicTerracotta_Icon.MI_RelicTerracotta_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_SUNDOG",
        DisplayNameSource: null);

    /// <summary><c>Renzo</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition Renzo { get; } = new(
        SkinKey: "Renzo",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/Renzo/DA_Persistence_ItemSkin_Renzo",
        PersistenceAssetName: "DA_Persistence_ItemSkin_Renzo",
        IdentifierTag: "Online.Item.ItemSkin.Renzo",
        AssetId: -297618087,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/Renzo/DA_ItemSkin_Renzo",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.Renzo",
            "ItemSkin.SkinnableItem.AssaultRifleBullpup01",
            "Online.Release.2.0",
        ],
        ReleaseTag: "Online.Release.2.0",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.AssaultRifleBullpup01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/Renzo/DA_UIMetaData_ItemSkin_Renzo",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Renzo/MI_Renzo_Icon.MI_Renzo_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_DRAGON",
        DisplayNameSource: null);

    /// <summary><c>RustScrape</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition RustScrape { get; } = new(
        SkinKey: "RustScrape",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/RustScrape/DA_Persistence_ItemSkin_RustScrape",
        PersistenceAssetName: "DA_Persistence_ItemSkin_RustScrape",
        IdentifierTag: "Online.Item.ItemSkin.RustScrape",
        AssetId: 521553392,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/RustScrape/DA_ItemSkin_RustScrape",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.RustScrape",
            "ItemSkin.SkinnableItem.Pistol01",
            "Online.Release.2.9",
        ],
        ReleaseTag: "Online.Release.2.9",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.Pistol01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/RustScrape/DA_UIMetaData_ItemSkin_RustScrape",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/RustScrape/MI_RustScrape_Icon.MI_RustScrape_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_TIGERIRON",
        DisplayNameSource: null);

    /// <summary><c>ShrineViridian</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition ShrineViridian { get; } = new(
        SkinKey: "ShrineViridian",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/ShrineViridian/DA_Persistence_ItemSkin_ShrineViridian",
        PersistenceAssetName: "DA_Persistence_ItemSkin_ShrineViridian",
        IdentifierTag: "Online.Item.ItemSkin.ShrineViridian",
        AssetId: -62818346,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/ShrineViridian/DA_ItemSkin_ShrineViridian",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.ShrineViridian",
            "Online.Release.2.6",
            "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01",
        ],
        ReleaseTag: "Online.Release.2.6",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/ShrineViridian/DA_UIMetaData_ItemSkin_ShrineViridian",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/ShrineViridian/MI_ShrineViridian_Icon.MI_ShrineViridian_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_MALOCCHIO",
        DisplayNameSource: null);

    /// <summary><c>StationMaster</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition StationMaster { get; } = new(
        SkinKey: "StationMaster",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/StationMaster/DA_Persistence_ItemSkin_StationMaster",
        PersistenceAssetName: "DA_Persistence_ItemSkin_StationMaster",
        IdentifierTag: "Online.Item.ItemSkin.StationMaster",
        AssetId: -503731201,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/StationMaster/DA_ItemSkin_StationMaster",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.StationMaster",
            "ItemSkin.SkinnableItem.HandCannonSingleAction01",
            "Online.Release.2.0",
        ],
        ReleaseTag: "Online.Release.2.0",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.HandCannonSingleAction01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/StationMaster/DA_UIMetaData_ItemSkin_StationMaster",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/StationMaster/MI_StationMaster_Icon.MI_StationMaster_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_FORTUNA",
        DisplayNameSource: null);

    /// <summary><c>Theraphosa</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition Theraphosa { get; } = new(
        SkinKey: "Theraphosa",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/Theraphosa/DA_Persistence_ItemSkin_Theraphosa",
        PersistenceAssetName: "DA_Persistence_ItemSkin_Theraphosa",
        IdentifierTag: "Online.Item.ItemSkin.Theraphosa",
        AssetId: 452946598,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/Theraphosa/DA_ItemSkin_Theraphosa",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.Theraphosa",
            "ItemSkin.SkinnableItem.SMG01",
            "Online.Release.2.9",
        ],
        ReleaseTag: "Online.Release.2.9",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.SMG01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/Theraphosa/DA_UIMetaData_ItemSkin_Theraphosa",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Theraphosa/MI_Theraphosa_Icon.MI_Theraphosa_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_EXUVIA",
        DisplayNameSource: null);

    /// <summary><c>Tortoiseshell</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition Tortoiseshell { get; } = new(
        SkinKey: "Tortoiseshell",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/Tortoiseshell/DA_Persistence_ItemSkin_Tortoiseshell",
        PersistenceAssetName: "DA_Persistence_ItemSkin_Tortoiseshell",
        IdentifierTag: "Online.Item.ItemSkin.Tortoise01",
        AssetId: -253593691,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/Tortoiseshell/DA_ItemSkin_Tortoiseshell",
        Tags: [
            "Online.Release.2.0",
            "ItemSkin.ItemType.Skin",
            "ItemSkin.SkinnableItem.AssaultRifleLowTier01",
            "ItemSkin.SkinnableItem.HandCannonSingleAction01",
            "ItemSkin.Identity.Tortoiseshell",
        ],
        ReleaseTag: "Online.Release.2.0",
        SkinnableItemTags: [
            "ItemSkin.SkinnableItem.AssaultRifleLowTier01",
            "ItemSkin.SkinnableItem.HandCannonSingleAction01",
        ],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/Tortoiseshell/DA_UIMetaData_ItemSkin_Tortoiseshell",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Tortoiseshell/MI_Tortoiseshell_Icon.MI_Tortoiseshell_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemSkins.ST_ItemSkins",
        DisplayNameKey: "ID_ITEMSKINS_TORTOISE",
        DisplayNameSource: null);

    /// <summary><c>Yeti</c> skin group.</summary>
    public static ItemSkinBatchTwoDefinition Yeti { get; } = new(
        SkinKey: "Yeti",
        PersistencePackage: "/Game/Pioneer/Items/ItemSkins/Yeti/DA_Persistence_ItemSkin_Yeti",
        PersistenceAssetName: "DA_Persistence_ItemSkin_Yeti",
        IdentifierTag: "Online.Item.ItemSkin.Yeti",
        AssetId: -1164379577,
        ItemSkinPackage: "/Game/Pioneer/Items/ItemSkins/Yeti/DA_ItemSkin_Yeti",
        Tags: [
            "ItemSkin.ItemType.Skin",
            "ItemSkin.Identity.Yeti",
            "ItemSkin.SkinnableItem.SMG01",
            "Online.Release.2.0",
        ],
        ReleaseTag: "Online.Release.2.0",
        SkinnableItemTags: ["ItemSkin.SkinnableItem.SMG01"],
        DevelopmentAvailability: 2,
        ItemSkinPersistenceDataAsset: null,
        UiMetaDataPackage: "/Game/Pioneer/Items/ItemSkins/Yeti/DA_UIMetaData_ItemSkin_Yeti",
        UiMetaDataInnerExportName: "UIItemSkinMetaDataItem_0",
        UiMetaDataOuterPayload: null,
        UiMetaDataPersistenceDataAsset: null,
        IconMaterialPath: "/Game/Pioneer/Items/ItemSkins/Yeti/MI_Yeti_Icon.MI_Yeti_Icon",
        DisplayNameNamespace: "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils",
        DisplayNameKey: "ID_CUSTOMIZATION_STENCIL_YETI",
        DisplayNameSource: null);

    /// <summary>All nine extracted item skin groups in batch 2.</summary>
    public static ImmutableArray<ItemSkinBatchTwoDefinition> All { get; } = [
        Outlander,
        RelicTerracotta,
        Renzo,
        RustScrape,
        ShrineViridian,
        StationMaster,
        Theraphosa,
        Tortoiseshell,
        Yeti,
    ];
}
