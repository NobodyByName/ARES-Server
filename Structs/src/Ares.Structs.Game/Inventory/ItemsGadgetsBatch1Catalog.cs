namespace Ares.Structs.Game.Inventory;

public sealed record GadgetPersistenceBatch1Entry(
    string PackageName,
    string AssetPath,
    string IdentifierTag,
    int AssetId);

public sealed record GadgetUiMetaDataBatch1Entry(
    string PackageName,
    string AssetPath,
    string? PersistenceDataAssetPath,
    string ItemNameNamespace,
    string ItemNameKey,
    string DescriptionNamespace,
    string DescriptionKey,
    int QualityLevel,
    string DisplayTag,
    string IconPath,
    string BigIconPath,
    int TraitCount,
    string? OuterDecodeError);

public sealed record GadgetSelfieAngleBatch1Entry(
    string PackageName,
    string AssetPath,
    string SelfieAngleTag,
    string TextNamespace,
    string TextKey,
    string IconPath,
    string? OuterDecodeError);

public sealed record GadgetCameraFilterUiBatch1Entry(
    string PackageName,
    string AssetPath,
    string CameraFilterTag,
    string TextNamespace,
    string TextKey,
    string IconPath,
    bool? IconStateActive,
    string? OuterDecodeError);

public sealed record GadgetCameraFilterDataBatch1Entry(
    string PackageName,
    string AssetPath,
    string? MetadataTag,
    string? DecodeError);

public sealed record GadgetAnimationBatch1Entry(
    string PackageName,
    string AssetPath,
    bool IsComplete,
    string? DecodeError);

public static class ItemsGadgetsBatch1Catalog
{
    private const string UiMetaDataError = "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";
    private const string PostProcessError = "Struct PostProcessSettings has no known layout";
    private const string BlendSettingsError = "Struct BWABlendSettings has no known layout";

    public static GadgetPersistenceBatch1Entry PersistenceArcFriendifierV2 { get; } = new(
        PackageName: "DA_Persistence_ARCFriendifierV2",
        AssetPath: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/DA_Persistence_ARCFriendifierV2",
        IdentifierTag: "Online.Item.Gadget.ARCFriendifierV2",
        AssetId: 2058762606);

    public static GadgetPersistenceBatch1Entry PersistenceBasicCamera { get; } = new(
        PackageName: "DA_Persistence_BasicCamera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/DA_Persistence_BasicCamera",
        IdentifierTag: "Online.Item.BasicCamera",
        AssetId: 1278703202);

    public static GadgetPersistenceBatch1Entry PersistenceCamera { get; } = new(
        PackageName: "DA_Persistence_Camera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/DA_Persistence_Camera",
        IdentifierTag: "Online.Item.Camera",
        AssetId: -1153261528);

    public static GadgetUiMetaDataBatch1Entry UiMetaDataArcFriendifierV2 { get; } = new(
        PackageName: "DA_UIMetaData_ARCFriendifierV2",
        AssetPath: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/DA_UIMetaData_ARCFriendifierV2",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_ItemNames_Gadgets.ST_ItemNames_Gadgets",
        ItemNameKey: "ID_ITEMNAMES_GADGETS_PHOTOELECTRIC_CLOAK",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Gadgets.ST_ItemDescriptions_Gadgets",
        DescriptionKey: "ID_ITEMDESC_ARCFRIENDIFIER",
        QualityLevel: 4,
        DisplayTag: "UI.ItemClassification.Category.Gadget",
        IconPath: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/T_UI_Icon_ARCFriendifierGadgetV2.T_UI_Icon_ARCFriendifierGadgetV2",
        BigIconPath: "/Game/Pioneer/Items/Gadgets/ARCFriendifierV2/T_UI_Icon_ARCFriendifierGadgetV2.T_UI_Icon_ARCFriendifierGadgetV2",
        TraitCount: 0,
        OuterDecodeError: UiMetaDataError);

    public static GadgetUiMetaDataBatch1Entry UiMetaDataBasicCamera { get; } = new(
        PackageName: "DA_UIMetaData_BasicCamera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/DA_UIMetaData_BasicCamera",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        ItemNameKey: "ID_CAMERA_ITEMNAME_CAMERA",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        DescriptionKey: "ID_CAMERA_ITEMDESC_CAMERA",
        QualityLevel: 2,
        DisplayTag: "UI.ItemClassification.Category.Gadget",
        IconPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/T_UI_Icon_BasicCamera.T_UI_Icon_BasicCamera",
        BigIconPath: "/Game/Pioneer/Items/Gadgets/Camera/BasicCamera/T_UI_Icon_BasicCamera.T_UI_Icon_BasicCamera",
        TraitCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static GadgetUiMetaDataBatch1Entry UiMetaDataCamera { get; } = new(
        PackageName: "DA_UIMetaData_Camera",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/DA_UIMetaData_Camera",
        PersistenceDataAssetPath: null,
        ItemNameNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        ItemNameKey: "ID_CAMERA_ITEMNAME_ADVANCEDCAMERA",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        DescriptionKey: "ID_CAMERA_ITEMDESC_ADVANCEDCAMERA",
        QualityLevel: 3,
        DisplayTag: "UI.ItemClassification.Category.Gadget",
        IconPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/T_UI_Icon_Camera.T_UI_Icon_Camera",
        BigIconPath: "/Game/Pioneer/Items/Gadgets/Camera/Camera/T_UI_Icon_Camera.T_UI_Icon_Camera",
        TraitCount: 1,
        OuterDecodeError: UiMetaDataError);

    public static GadgetSelfieAngleBatch1Entry SelfieAngleCenter { get; } = new(
        PackageName: "DA_UIMetaData_SelfieAngle_Center",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_UIMetaData_SelfieAngle_Center",
        SelfieAngleTag: "UI.SelfieAngle.Center",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_SELFIEANGLE_CENTER",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Button-State_Highlight.T_UI_Icon_Button-State_Highlight",
        OuterDecodeError: UiMetaDataError);

    public static GadgetSelfieAngleBatch1Entry SelfieAngleLeft { get; } = new(
        PackageName: "DA_UIMetaData_SelfieAngle_Left",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_UIMetaData_SelfieAngle_Left",
        SelfieAngleTag: "UI.SelfieAngle.Left",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_SELFIEANGLE_LEFT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Button-State_Arrow_Left.T_UI_Icon_Button-State_Arrow_Left",
        OuterDecodeError: UiMetaDataError);

    public static GadgetSelfieAngleBatch1Entry SelfieAngleRight { get; } = new(
        PackageName: "DA_UIMetaData_SelfieAngle_Right",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_UIMetaData_SelfieAngle_Right",
        SelfieAngleTag: "UI.SelfieAngle.Right",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_SELFIEANGLE_RIGHT",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Button-State_Arrow_Right.T_UI_Icon_Button-State_Arrow_Right",
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterUiBatch1Entry CameraFilterUiBlackWhite { get; } = new(
        PackageName: "DA_UIMetaData_CameraFilter_BlackWhite",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_UIMetaData_CameraFilter_BlackWhite",
        CameraFilterTag: "UI.CameraFilter.BlackAndWhite",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_FILTER_BLACKWHITE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Camera_FilterSettings_2.T_UI_Icon_Camera_FilterSettings_2",
        IconStateActive: null,
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterUiBatch1Entry CameraFilterUiClassicFilmGrain { get; } = new(
        PackageName: "DA_UIMetaData_CameraFilter_ClassicFilmGrain",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_UIMetaData_CameraFilter_ClassicFilmGrain",
        CameraFilterTag: "UI.CameraFilter.ClassicFilm",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_FILTER_CLASSICFILM",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Camera_FilterSettings_1.T_UI_Icon_Camera_FilterSettings_1",
        IconStateActive: null,
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterUiBatch1Entry CameraFilterUiColorPush { get; } = new(
        PackageName: "DA_UIMetaData_CameraFilter_ColorPush",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_UIMetaData_CameraFilter_ColorPush",
        CameraFilterTag: "UI.CameraFilter.ColorPush",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_FILTER_COLORPUSH",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Camera_FilterSettings_3.T_UI_Icon_Camera_FilterSettings_3",
        IconStateActive: null,
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterUiBatch1Entry CameraFilterUiContrastPush { get; } = new(
        PackageName: "DA_UIMetaData_CameraFilter_ContrastPush",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_UIMetaData_CameraFilter_ContrastPush",
        CameraFilterTag: "UI.CameraFilter.ContrastPush",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_FILTER_CONTRASTPUSH",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Camera_FilterSettings_3.T_UI_Icon_Camera_FilterSettings_3",
        IconStateActive: null,
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterUiBatch1Entry CameraFilterUiNone { get; } = new(
        PackageName: "DA_UIMetaData_CameraFilter_None",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_UIMetaData_CameraFilter_None",
        CameraFilterTag: "UI.CameraFilter.None",
        TextNamespace: "/Game/Pioneer/UI/Localization/ST_Camera.ST_Camera",
        TextKey: "ID_CAMERA_FILTER_NONE",
        IconPath: "/Game/Pioneer/UI/Assets/Icons/T_UI_Icon_Camera_Filter.T_UI_Icon_Camera_Filter",
        IconStateActive: false,
        OuterDecodeError: UiMetaDataError);

    public static GadgetCameraFilterDataBatch1Entry CameraFilterBlackWhite { get; } = new(
        PackageName: "DA_CameraFilter_BlackWhite",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_CameraFilter_BlackWhite",
        MetadataTag: null,
        DecodeError: PostProcessError);

    public static GadgetCameraFilterDataBatch1Entry CameraFilterClassicFilm { get; } = new(
        PackageName: "DA_CameraFilter_ClassicFilm",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_CameraFilter_ClassicFilm",
        MetadataTag: null,
        DecodeError: PostProcessError);

    public static GadgetCameraFilterDataBatch1Entry CameraFilterColorPush { get; } = new(
        PackageName: "DA_CameraFilter_ColorPush",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_CameraFilter_ColorPush",
        MetadataTag: null,
        DecodeError: PostProcessError);

    public static GadgetCameraFilterDataBatch1Entry CameraFilterNone { get; } = new(
        PackageName: "DA_CameraFilter_None",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/Filters/DA_CameraFilter_None",
        MetadataTag: "UI.CameraFilter.None",
        DecodeError: null);

    public static GadgetAnimationBatch1Entry AnimationContainerCameraItem { get; } = new(
        PackageName: "DA_AnimationContainer_CameraItem",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_AnimationContainer_CameraItem",
        IsComplete: false,
        DecodeError: BlendSettingsError);

    public static GadgetAnimationBatch1Entry AnimationContainerCameraItemAdvanced { get; } = new(
        PackageName: "DA_AnimationContainer_CameraItemAdvanced",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_AnimationContainer_CameraItemAdvanced",
        IsComplete: false,
        DecodeError: BlendSettingsError);

    public static GadgetAnimationBatch1Entry AnimationGadgetCameraGadgetPrimary { get; } = new(
        PackageName: "DA_Animation_Gadget_CameraGadget_Primary",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_Animation_Gadget_CameraGadget_Primary",
        IsComplete: true,
        DecodeError: null);

    public static GadgetAnimationBatch1Entry AnimationGadgetCameraGadgetSecondary { get; } = new(
        PackageName: "DA_Animation_Gadget_CameraGadget_Secondary",
        AssetPath: "/Game/Pioneer/Items/Gadgets/Camera/Shared/DA_Animation_Gadget_CameraGadget_Secondary",
        IsComplete: true,
        DecodeError: null);

    public static GadgetAnimationBatch1Entry AnimationContainerGrapplingHook { get; } = new(
        PackageName: "DA_Animation_Container_GrapplingHook",
        AssetPath: "/Game/Pioneer/Items/Gadgets/GrapplingHook/DA_Animation_Container_GrapplingHook",
        IsComplete: false,
        DecodeError: BlendSettingsError);

    public static GadgetAnimationBatch1Entry AnimationGadgetGrappleHookPrimary { get; } = new(
        PackageName: "DA_Animation_Gadget_GrappleHook_Primary",
        AssetPath: "/Game/Pioneer/Items/Gadgets/GrapplingHook/DA_Animation_Gadget_GrappleHook_Primary",
        IsComplete: true,
        DecodeError: null);

    public static GadgetAnimationBatch1Entry AnimationGadgetGrappleHookSecondary { get; } = new(
        PackageName: "DA_Animation_Gadget_GrappleHook_Secondary",
        AssetPath: "/Game/Pioneer/Items/Gadgets/GrapplingHook/DA_Animation_Gadget_GrappleHook_Secondary",
        IsComplete: true,
        DecodeError: null);

    public static IReadOnlyList<GadgetPersistenceBatch1Entry> PersistenceEntries { get; } =
    [
        PersistenceArcFriendifierV2,
        PersistenceBasicCamera,
        PersistenceCamera,
    ];

    public static IReadOnlyList<GadgetUiMetaDataBatch1Entry> UiItemMetaDataEntries { get; } =
    [
        UiMetaDataArcFriendifierV2,
        UiMetaDataBasicCamera,
        UiMetaDataCamera,
    ];

    public static IReadOnlyList<GadgetSelfieAngleBatch1Entry> SelfieAngleEntries { get; } =
    [
        SelfieAngleCenter,
        SelfieAngleLeft,
        SelfieAngleRight,
    ];

    public static IReadOnlyList<GadgetCameraFilterUiBatch1Entry> CameraFilterUiEntries { get; } =
    [
        CameraFilterUiBlackWhite,
        CameraFilterUiClassicFilmGrain,
        CameraFilterUiColorPush,
        CameraFilterUiContrastPush,
        CameraFilterUiNone,
    ];

    public static IReadOnlyList<GadgetCameraFilterDataBatch1Entry> CameraFilterDataEntries { get; } =
    [
        CameraFilterBlackWhite,
        CameraFilterClassicFilm,
        CameraFilterColorPush,
        CameraFilterNone,
    ];

    public static IReadOnlyList<GadgetAnimationBatch1Entry> AnimationEntries { get; } =
    [
        AnimationContainerCameraItem,
        AnimationContainerCameraItemAdvanced,
        AnimationGadgetCameraGadgetPrimary,
        AnimationGadgetCameraGadgetSecondary,
        AnimationContainerGrapplingHook,
        AnimationGadgetGrappleHookPrimary,
        AnimationGadgetGrappleHookSecondary,
    ];
}
