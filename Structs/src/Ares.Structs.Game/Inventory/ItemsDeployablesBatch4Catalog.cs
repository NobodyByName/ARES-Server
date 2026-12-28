namespace Ares.Structs.Game.Inventory;

public sealed record DeployablePersistenceBatch4Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record DeployablePingInfoBatch4Entry(
    string PackageName,
    string AssetPath,
    string TitleNamespace,
    string TitleKey,
    string IconPath,
    string DialogueTag);

public sealed record DeployableUiItemEffectBatch4Entry(
    string StaticTitleKey,
    string TextFormatKey,
    int ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

public sealed record DeployableUiMetaDataBatch4Entry(
    string PackageName,
    string AssetPath,
    string InnerExportClass,
    string? PersistenceDataAssetPath,
    string? ItemNameNamespace,
    string? ItemNameKey,
    string? DescriptionNamespace,
    string? DescriptionKey,
    int? QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    int TraitCount,
    IReadOnlyList<DeployableUiItemEffectBatch4Entry> ItemEffects,
    string OuterDecodeError);

public sealed record DeployableSimpleAssetBatch4Entry(
    string PackageName,
    string AssetPath,
    string AssetKind);

public static class ItemsDeployablesBatch4Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    public static DeployablePersistenceBatch4Entry PersistenceRemoteFlareTrap { get; } = new(
        PackageName: "DA_Persistence_Deployable_RemoteFlareTrap",
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/DA_Persistence_Deployable_RemoteFlareTrap",
        IdentifierTag: "Online.Item.Gadget.Deployable.RemoteFlareTrap",
        AssetId: 1117029558);

    public static DeployablePersistenceBatch4Entry PersistenceSalvagePingerPart { get; } = new(
        PackageName: "DA_Persistence_Salvage_PingerPart",
        AssetPath: "/Game/Pioneer/Items/Deployables/PingerPart/DA_Persistence_Salvage_PingerPart",
        IdentifierTag: "Online.Item.Salvage.PingerPart",
        AssetId: -600381599);

    public static DeployablePersistenceBatch4Entry PersistenceSalvageMeerkatPartTurret { get; } = new(
        PackageName: "DA_Persistence_Salvage_Meerkat_Part_Turret",
        AssetPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_Persistence_Salvage_Meerkat_Part_Turret",
        IdentifierTag: "Online.Item.Salvage.Meerkat_Part",
        AssetId: 2086312520);

    public static DeployablePingInfoBatch4Entry PingInfoRemoteTrapFireworkBox { get; } = new(
        PackageName: "DA_PingInfo_RemoteTrap_FireworkBox",
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_PingInfo_RemoteTrap_FireworkBox",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Deployables.ST_ItemNames_Deployables",
        TitleKey: "ID_ITEMNAMES_DEPLOYABLES_REMOTETRAP_FIREWORKBOX",
        IconPath: "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/T_UI_Icon_RemoteTrap_FireworkBox.T_UI_Icon_RemoteTrap_FireworkBox",
        DialogueTag: "DialogueBucketParameter.Item.FireworksBox");

    public static DeployablePingInfoBatch4Entry PingInfoRemoteFlareTrap { get; } = new(
        PackageName: "DA_PingInfo_RemoteFlareTrap",
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/DA_PingInfo_RemoteFlareTrap",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
        TitleKey: "ID_ITEMNAMES_GADGETS_REMOTE_RAIDER_FLARE",
        IconPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/T_UI_Icon_Deployable_RemoteFlareTrap.T_UI_Icon_Deployable_RemoteFlareTrap",
        DialogueTag: "DialogueBucketParameter.Item.RemoteRaiderFlare");

    public static DeployablePingInfoBatch4Entry PingInfoPingerPart { get; } = new(
        PackageName: "DA_PingInfo_PingerPart",
        AssetPath: "/Game/Pioneer/Items/Deployables/PingerPart/DA_PingInfo_PingerPart",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        TitleKey: "ID_ITEMNAMES_SNITCH_PINGER_PART",
        IconPath: "/Game/Pioneer/Items/Deployables/PingerPart/T_UI_Icon_Salvage_PingerPart.T_UI_Icon_Salvage_PingerPart",
        DialogueTag: "DialogueBucketParameter.Item.SpotterRelay");

    public static DeployablePingInfoBatch4Entry PingInfoSalvageMeerkatPartTurret { get; } = new(
        PackageName: "DA_PingInfo_Salvage_Meerkat_Part_Turret",
        AssetPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_PingInfo_Salvage_Meerkat_Part_Turret",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage",
        TitleKey: "ID_ITEMNAMES_SALVAGE_MEERKAT_TURRET_PART",
        IconPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/T_UI_Icon_Deployable_MeerkatPart_02.T_UI_Icon_Deployable_MeerkatPart_02",
        DialogueTag: "DialogueBucketParameter.Item.SkulkerTargeter");

    public static DeployableUiMetaDataBatch4Entry UiMetaDataRemoteFlareTrapStats { get; } = new(
        PackageName: "DA_UIMetaData_Deployable_RemoteFlareTrap_Stats",
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/DA_UIMetaData_Deployable_RemoteFlareTrap_Stats",
        InnerExportClass: "UIStatsMetaDataItem",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: null,
        ItemNameKey: null,
        DescriptionNamespace: null,
        DescriptionKey: null,
        QualityLevel: null,
        DisplayTags: Array.Empty<string>(),
        IconPath: null,
        BigIconPath: null,
        TraitCount: 0,
        ItemEffects: Array.Empty<DeployableUiItemEffectBatch4Entry>(),
        OuterDecodeError: UiMetaDataError);

    public static DeployableUiMetaDataBatch4Entry UiMetaDataRemoteFlareTrap { get; } = new(
        PackageName: "DA_UIMetaData_Deployable_RemoteFlareTrap",
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/DA_UIMetaData_Deployable_RemoteFlareTrap",
        InnerExportClass: "UIGameplayItemMetaDataItem",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
        ItemNameKey: "ID_ITEMNAMES_GADGETS_REMOTE_RAIDER_FLARE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Deployables.ST_ItemDescriptions_Deployables",
        DescriptionKey: "ID_ITEMDESC_REMOTEFLARETRAP",
        QualityLevel: 1,
        DisplayTags: ["UI.ItemClassification.Category.Utility.Tools"],
        IconPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/T_UI_Icon_Deployable_RemoteFlareTrap.T_UI_Icon_Deployable_RemoteFlareTrap",
        BigIconPath: "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/T_UI_Icon_Deployable_RemoteFlareTrap.T_UI_Icon_Deployable_RemoteFlareTrap",
        TraitCount: 0,
        ItemEffects: Array.Empty<DeployableUiItemEffectBatch4Entry>(),
        OuterDecodeError: UiMetaDataError);

    public static DeployableUiMetaDataBatch4Entry UiMetaDataSalvagePingerPart { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_PingerPart",
        AssetPath: "/Game/Pioneer/Items/Deployables/PingerPart/DA_UIMetaData_Salvage_PingerPart",
        InnerExportClass: "UIGameplayItemMetaDataItem",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames",
        ItemNameKey: "ID_ITEMNAMES_SNITCH_PINGER_PART",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        QualityLevel: 2,
        DisplayTags:
        [
            "UI.ItemClassification.Theme.ARC",
            "UI.ItemClassification.Category.CraftingMaterial.Recyclable",
            "UI.ItemClassification.Property.Usable",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/PingerPart/T_UI_Icon_Salvage_PingerPart.T_UI_Icon_Salvage_PingerPart",
        BigIconPath: "/Game/Pioneer/Items/Deployables/PingerPart/T_UI_Icon_Salvage_PingerPart.T_UI_Icon_Salvage_PingerPart",
        TraitCount: 1,
        ItemEffects: Array.Empty<DeployableUiItemEffectBatch4Entry>(),
        OuterDecodeError: UiMetaDataError);

    public static DeployableUiMetaDataBatch4Entry UiMetaDataSalvageMeerkatPartTurret { get; } = new(
        PackageName: "DA_UIMetaData_Salvage_Meerkat_Part_Turret",
        AssetPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_UIMetaData_Salvage_Meerkat_Part_Turret",
        InnerExportClass: "UIGameplayItemMetaDataItem",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage",
        ItemNameKey: "ID_ITEMNAMES_SALVAGE_MEERKAT_TURRET_PART",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators",
        DescriptionKey: "ID_ITEMDESC_RECYCLINGBROAD",
        QualityLevel: 2,
        DisplayTags:
        [
            "UI.ItemClassification.Theme.ARC",
            "UI.ItemClassification.Category.CraftingMaterial.Recyclable",
            "UI.ItemClassification.Property.Usable",
        ],
        IconPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/T_UI_Icon_Deployable_MeerkatPart_02.T_UI_Icon_Deployable_MeerkatPart_02",
        BigIconPath: "/Game/Pioneer/Items/Deployables/MeerkatPart_02/T_UI_Icon_Deployable_MeerkatPart_02.T_UI_Icon_Deployable_MeerkatPart_02",
        TraitCount: 1,
        ItemEffects:
        [
            new(
                StaticTitleKey: "ID_ITEMSTATS_STATIC_MULTIDAMAGE_SCATTERMISSILEGRENADE",
                TextFormatKey: "ID_STATS_FORMAT_DEFAULT",
                ModifierValue: 9,
                AlwaysShowSign: false,
                EffectType: 2),
            new(
                StaticTitleKey: "ID_ITEMSTATS_STATIC_RANGE",
                TextFormatKey: "ID_STATS_FORMAT_RADIUS_METERS",
                ModifierValue: 25,
                AlwaysShowSign: false,
                EffectType: 2),
        ],
        OuterDecodeError: UiMetaDataError);

    public static IReadOnlyList<DeployablePersistenceBatch4Entry> PersistenceEntries { get; } =
    [
        PersistenceRemoteFlareTrap,
        PersistenceSalvagePingerPart,
        PersistenceSalvageMeerkatPartTurret,
    ];

    public static IReadOnlyList<DeployablePingInfoBatch4Entry> PingInfoEntries { get; } =
    [
        PingInfoRemoteTrapFireworkBox,
        PingInfoRemoteFlareTrap,
        PingInfoPingerPart,
        PingInfoSalvageMeerkatPartTurret,
    ];

    public static IReadOnlyList<DeployableUiMetaDataBatch4Entry> UiMetaDataEntries { get; } =
    [
        UiMetaDataRemoteFlareTrapStats,
        UiMetaDataRemoteFlareTrap,
        UiMetaDataSalvagePingerPart,
        UiMetaDataSalvageMeerkatPartTurret,
    ];

    public static IReadOnlyList<DeployableSimpleAssetBatch4Entry> EffectEntries { get; } =
    [
        new("DA_Effect_JumpMine_Deployed", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Effect_JumpMine_Deployed", "Effect"),
        new("DA_Effect_JumpMine_DefaultDetonation", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Effect_JumpMine_DefaultDetonation", "Effect"),
        new("DA_Effect_JumpMine_Arming", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Effect_JumpMine_Arming", "Effect"),
        new("DA_Effect_JumpMine_Armed", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Effect_JumpMine_Armed", "Effect"),
        new("DA_Effect_FireworksBox_Deployed", "/Game/Pioneer/Items/Deployables/Shared/FireworksBox/DA_Effect_FireworksBox_Deployed", "Effect"),
        new("DA_Effect_Salvage_PingerPart_Deployed", "/Game/Pioneer/Items/Deployables/PingerPart/DA_Effect_Salvage_PingerPart_Deployed", "Effect"),
        new("DA_Effect_Salvage_PingerPart_Armed", "/Game/Pioneer/Items/Deployables/PingerPart/DA_Effect_Salvage_PingerPart_Armed", "Effect"),
        new("DA_Effect_MeerkatPart_WeaponDeploy", "/Game/Pioneer/Items/Deployables/MeerkatPart_02/DA_Effect_MeerkatPart_WeaponDeploy", "Effect"),
    ];

    public static IReadOnlyList<DeployableSimpleAssetBatch4Entry> AnimationEntries { get; } =
    [
        new("DA_Animation_Container_SoundTrap", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Animation_Container_SoundTrap", "AnimationContainer"),
        new("DA_Animation_Container_Mine_01", "/Game/Pioneer/Items/Deployables/Shared/JumpMine/DA_Animation_Container_Mine_01", "AnimationContainer"),
        new("DA_Animation_Gadget_Trigger_Secondary_DeployableCopy", "/Game/Pioneer/Items/Deployables/Shared/Animation/DA_Animation_Gadget_Trigger_Secondary_DeployableCopy", "AnimationGadget"),
        new("DA_Animation_Container_RemoteTrap_FireworkBox", "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_Animation_Container_RemoteTrap_FireworkBox", "AnimationContainer"),
        new("DA_Animation_Container_FlareDeployable", "/Game/Pioneer/Items/Deployables/RemoteFlareTrap/DA_Animation_Container_FlareDeployable", "AnimationContainer"),
        new("DA_Animation_Container_Salvage_PingerPart", "/Game/Pioneer/Items/Deployables/PingerPart/DA_Animation_Container_Salvage_PingerPart", "AnimationContainer"),
    ];
}
