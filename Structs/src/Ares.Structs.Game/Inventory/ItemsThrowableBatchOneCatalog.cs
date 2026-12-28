namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted throwable item asset entry from <c>/Game/Pioneer/Items/Throwable/</c>.
/// Undecoded outer <c>UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c>
/// references, and absent fields remain <see langword="null"/>.
/// </summary>
public sealed record ThrowableItemBatchOneAssetDefinition(
    string AssetName,
    string PackagePath,
    string Kind,
    string? Identifier,
    int? AssetId,
    string? PersistenceDataAssetPath,
    string? OuterUiMetaDataProperties);

/// <summary>
/// Catalog of 25 extracted packages (37 exports: 12 <c>DA_UIMetaData_*</c>,
/// 9 <c>DA_Persistence_*</c>, 3 <c>DA_Animation_*</c>, 1 <c>DA_AoE_Template</c>)
/// sourced from <c>next-batch-items-throwable-1.json</c>.
/// </summary>
public static class ItemsThrowableBatchOneCatalog
{
    public static IReadOnlyList<ThrowableItemBatchOneAssetDefinition> Assets { get; } =
    [
        new(
            AssetName: "DA_Animation_Container_LargeThrowable_Comet",
            PackagePath: "/Game/Pioneer/Items/Throwable/CometPart_01/DA_Animation_Container_LargeThrowable_Comet",
            Kind: "Animation",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Animation_Gadget_CometPart_01",
            PackagePath: "/Game/Pioneer/Items/Throwable/CometPart_01/DA_Animation_Gadget_CometPart_01",
            Kind: "Animation",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Salvage_CometPart",
            PackagePath: "/Game/Pioneer/Items/Throwable/CometPart_01/DA_Persistence_Salvage_CometPart",
            Kind: "Persistence",
            Identifier: "Online.Item.Salvage.Boom_Part",
            AssetId: -353362533,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Salvage_Comet_Part",
            PackagePath: "/Game/Pioneer/Items/Throwable/CometPart_01/DA_UIMetaData_Salvage_Comet_Part",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_CrashPad",
            PackagePath: "/Game/Pioneer/Items/Throwable/CrashPad/DA_UIMetaData_CrashPad",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_AoE_Template",
            PackagePath: "/Game/Pioneer/Items/Throwable/DoTGrenade/DA_AoE_Template",
            Kind: "AoETemplate",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_DoTGrenade",
            PackagePath: "/Game/Pioneer/Items/Throwable/DoTGrenade/DA_Persistence_DoTGrenade",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.DoTGrenade",
            AssetId: 697558734,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_DoTGrenade",
            PackagePath: "/Game/Pioneer/Items/Throwable/DoTGrenade/DA_UIMetaData_DoTGrenade",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_DoTGrenade_Stats",
            PackagePath: "/Game/Pioneer/Items/Throwable/DoTGrenade/DA_UIMetaData_DoTGrenade_Stats",
            Kind: "UIStatsMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Firecrackers",
            PackagePath: "/Game/Pioneer/Items/Throwable/Firecrackers/DA_UIMetaData_Firecrackers",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Animation_Container_Hornetflamethrower_Part",
            PackagePath: "/Game/Pioneer/Items/Throwable/FireflyPart_01/DA_Animation_Container_Hornetflamethrower_Part",
            Kind: "Animation",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Salvage_Hornetflamethrower_Part",
            PackagePath: "/Game/Pioneer/Items/Throwable/FireflyPart_01/DA_Persistence_Salvage_Hornetflamethrower_Part",
            Kind: "Persistence",
            Identifier: "Online.Item.Salvage.Hornetflamethrower_Part",
            AssetId: 1989094565,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Salvage_Hornetflamethrower_Part",
            PackagePath: "/Game/Pioneer/Items/Throwable/FireflyPart_01/DA_UIMetaData_Salvage_Hornetflamethrower_Part",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Throwable_Glowstick_Blue",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Blue/DA_Persistence_Throwable_Glowstick_Blue",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.Glowstick_Blue",
            AssetId: -1411069838,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Throwable_Glowstick_Blue",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Blue/DA_UIMetaData_Throwable_Glowstick_Blue",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Throwable_Glowstick_Green",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Green/DA_Persistence_Throwable_Glowstick_Green",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.Glowstick_Green",
            AssetId: -1318412075,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Throwable_Glowstick_Green",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Green/DA_UIMetaData_Throwable_Glowstick_Green",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Throwable_Glowstick_Red",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Red/DA_Persistence_Throwable_Glowstick_Red",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.Glowstick_Red",
            AssetId: 1967335777,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Throwable_Glowstick_Red",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Red/DA_UIMetaData_Throwable_Glowstick_Red",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Throwable_Glowstick_Yellow",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Yellow/DA_Persistence_Throwable_Glowstick_Yellow",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.Glowstick_Yellow",
            AssetId: -237588358,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Throwable_Glowstick_Yellow",
            PackagePath: "/Game/Pioneer/Items/Throwable/Glowstick_Yellow/DA_UIMetaData_Throwable_Glowstick_Yellow",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_HomingMissileGrenade",
            PackagePath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/DA_Persistence_HomingMissileGrenade",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.HomingMissileGrenade_01",
            AssetId: -922322200,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_HomingMissileGrenade",
            PackagePath: "/Game/Pioneer/Items/Throwable/HomingMissileGrenade_01/DA_UIMetaData_HomingMissileGrenade",
            Kind: "UIMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_Persistence_Throwable_ImpactGrenade_Small",
            PackagePath: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/DA_Persistence_Throwable_ImpactGrenade_Small",
            Kind: "Persistence",
            Identifier: "Online.Item.Gadget.Throwable.ImpactGrenade_Small",
            AssetId: 877778759,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
        new(
            AssetName: "DA_UIMetaData_Throwabale_ImpactGrenade_Small_Stats",
            PackagePath: "/Game/Pioneer/Items/Throwable/ImpactGrenade_Small/DA_UIMetaData_Throwabale_ImpactGrenade_Small_Stats",
            Kind: "UIStatsMetaData",
            Identifier: null,
            AssetId: null,
            PersistenceDataAssetPath: null,
            OuterUiMetaDataProperties: null),
    ];

    public static IReadOnlyDictionary<string, ThrowableItemBatchOneAssetDefinition> ByAssetName { get; } =
        Assets.ToDictionary(asset => asset.AssetName, StringComparer.Ordinal);
}
