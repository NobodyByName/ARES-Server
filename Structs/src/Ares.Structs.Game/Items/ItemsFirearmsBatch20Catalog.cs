using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Decoded string table reference for firearm UI metadata.
/// Empty <c>Source</c> strings remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsFirearmsBatch20StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Verified persistence identifier entry extracted from <c>DA_Persistence_*</c> in batch 20.
/// </summary>
public sealed record ItemsFirearmsBatch20PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified redirector entry extracted from <c>DA_Redirector_*</c> in batch 20.
/// Unresolved import refs and absent optional <c>QualityLevel</c> remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsFirearmsBatch20RedirectorEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string? PersistenceDataAsset,
    string? ActualItem,
    int? QualityLevel);

/// <summary>
/// Verified skin slot entry extracted from <c>DA_ItemSkinSlot_*</c> in batch 20.
/// Unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsFirearmsBatch20SkinSlotEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string? PersistenceDataAsset,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>
/// Verified gameplay item UI metadata export entry extracted from <c>DA_UIMetaData_*</c> in batch 20.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, absent <c>QualityLevel</c>, empty <c>Source</c> strings,
/// and unresolved refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsFirearmsBatch20UiMetaDataItem(
    string PackageName,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAsset,
    ItemsFirearmsBatch20StringRef ItemName,
    ItemsFirearmsBatch20StringRef Description,
    int? QualityLevel);

/// <summary>
/// Verified visual upgrade entry extracted from <c>DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds</c>.
/// Unresolved <c>SoundUpdateParams.Layers</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsFirearmsBatch20VisualUpgradeEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    bool IsAudio,
    string? SoundUpdateLayers,
    ImmutableArray<string> ParametersToWrite);

/// <summary>
/// Package-level index for all 25 extracted firearm assets (36 exports: 31 <c>complete</c>, 5 undecoded errors left <c>null</c>)
/// from <c>/Game/Pioneer/Items/Firearms/</c> batch 20 (115 remaining).
/// </summary>
public sealed record ItemsFirearmsBatch20AssetRecord(
    string Name,
    string DataAssetPackage,
    int ExportCount,
    int CompleteExportCount,
    string? UndecodedErrorSummary);

/// <summary>
/// Extracted firearm definitions (batch 20: 25 packages / 36 exports from
/// <c>/Game/Pioneer/Items/Firearms/</c>; 115 remaining) from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// Undecoded exports, empty <c>Source</c> strings, absent fields, and unresolved import refs remain explicitly <c>null</c>.
/// </summary>
public static class ItemsFirearmsBatch20Catalog
{
    private const string ItemNamesNamespace = "/Game/Pioneer/UI/Localization/ST_ItemNames_Firearms.ST_ItemNames_Firearms";
    private const string ItemDescriptionsNamespace = "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Firearms.ST_ItemDescriptions_Firearms";

    /// <summary>All 25 packages represented in batch 20 (115 remaining in <c>/Game/Pioneer/Items/Firearms/</c>).</summary>
    public static ImmutableArray<ItemsFirearmsBatch20AssetRecord> AllPackages { get; } = ImmutableArray.Create<ItemsFirearmsBatch20AssetRecord>(
        new("DA_DispersionState_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_DispersionState_SMG_Medium_01", 1, 1, null),
        new("DA_ItemAnimationContainer_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_ItemAnimationContainer_SMG_Medium_01", 1, 0, "WeaponItemAnimationContainer.WeaponLocoStates at offset 1774: Struct BWABlendSettings has no known layout"),
        new("DA_ItemSkinSlot_SMGMedium01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_ItemSkinSlot_SMGMedium01", 1, 1, null),
        new("DA_Persistence_ItemSkinSlot_SMGMedium01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_Persistence_ItemSkinSlot_SMGMedium01", 1, 1, null),
        new("DA_Persistence_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_Persistence_SMG_Medium_01", 1, 1, null),
        new("DA_RecoilProfile_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_RecoilProfile_SMG_Medium_01", 1, 1, null),
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", 6, 5, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
        new("DA_UIMetaData_SMG_Medium_01_Stats", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01_Stats", 2, 1, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
        new("DA_WeaponAnimations_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_WeaponAnimations_SMG_Medium_01", 1, 1, null),
        new("DA_Persistence_SMG_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T0", 1, 1, null),
        new("DA_Persistence_SMG_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T1", 1, 1, null),
        new("DA_Persistence_SMG_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T2", 1, 1, null),
        new("DA_Persistence_SMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T3", 1, 1, null),
        new("DA_Redirector_SMG_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T0", 1, 1, null),
        new("DA_Redirector_SMG_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T1", 1, 1, null),
        new("DA_Redirector_SMG_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T2", 1, 1, null),
        new("DA_Redirector_SMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T3", 1, 1, null),
        new("DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds", 1, 1, null),
        new("DA_DispersionState_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_DispersionState_Shotgun_PumpAction_01", 1, 1, null),
        new("DA_ItemAnimationContainer_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_ItemAnimationContainer_Shotgun_PumpAction_01", 1, 0, "WeaponItemAnimationContainer.WeaponLocoStates at offset 1631: Struct BWABlendSettings has no known layout"),
        new("DA_ItemSkinSlot_ShotgunPumpAction01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_ItemSkinSlot_ShotgunPumpAction01", 1, 1, null),
        new("DA_Persistence_ItemSkinSlot_ShotgunPumpAction01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Persistence_ItemSkinSlot_ShotgunPumpAction01", 1, 1, null),
        new("DA_Persistence_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Persistence_Shotgun_PumpAction_01", 1, 1, null),
        new("DA_RecoilProfile_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_RecoilProfile_Shotgun_PumpAction_01", 1, 1, null),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", 6, 5, "No property chain is known for /Script/EmbarkUI.UIMetaDataAsset")
    );

    /// <summary>All 8 decoded persistence entries in batch 20.</summary>
    public static ImmutableArray<ItemsFirearmsBatch20PersistenceEntry> PersistenceEntries { get; } = ImmutableArray.Create<ItemsFirearmsBatch20PersistenceEntry>(
        new("DA_Persistence_ItemSkinSlot_SMGMedium01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_Persistence_ItemSkinSlot_SMGMedium01", 24, "Online.Item.ItemSkinSlot.SMGMedium01", 755284931),
        new("DA_Persistence_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_Persistence_SMG_Medium_01", 24, "Online.Item.Weapon.Firearm.SMG.Medium_01", 885364202),
        new("DA_Persistence_SMG_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T0", 24, "Online.Item.Weapon.Firearm.SMG.Medium_01.T0", -764908128),
        new("DA_Persistence_SMG_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T1", 24, "Online.Item.Weapon.Firearm.SMG.Medium_01.T1", 756732693),
        new("DA_Persistence_SMG_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T2", 24, "Online.Item.Weapon.Firearm.SMG.Medium_01.T2", -133724223),
        new("DA_Persistence_SMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Persistence_SMG_Medium_01_T3", 24, "Online.Item.Weapon.Firearm.SMG.Medium_01.T3", 2099640885),
        new("DA_Persistence_ItemSkinSlot_ShotgunPumpAction01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Persistence_ItemSkinSlot_ShotgunPumpAction01", 24, "Online.Item.ItemSkinSlot.ShotgunPumpAction01", -1580377729),
        new("DA_Persistence_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Persistence_Shotgun_PumpAction_01", 24, "Online.Item.Weapon.Rifle.Shotgun_02", -17510831)
    );

    /// <summary>All 4 decoded redirector entries in batch 20.</summary>
    public static ImmutableArray<ItemsFirearmsBatch20RedirectorEntry> RedirectorEntries { get; } = ImmutableArray.Create<ItemsFirearmsBatch20RedirectorEntry>(
        new("DA_Redirector_SMG_Medium_01_T0", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T0", 14, null, null, null),
        new("DA_Redirector_SMG_Medium_01_T1", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T1", 18, null, null, 1),
        new("DA_Redirector_SMG_Medium_01_T2", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T2", 18, null, null, 2),
        new("DA_Redirector_SMG_Medium_01_T3", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Upgrades/DA_Redirector_SMG_Medium_01_T3", 18, null, null, 3)
    );

    /// <summary>All 2 decoded skin slot entries in batch 20.</summary>
    public static ImmutableArray<ItemsFirearmsBatch20SkinSlotEntry> SkinSlotEntries { get; } = ImmutableArray.Create<ItemsFirearmsBatch20SkinSlotEntry>(
        new(
            "DA_ItemSkinSlot_SMGMedium01",
            "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_ItemSkinSlot_SMGMedium01",
            43,
            null,
            ImmutableArray.Create(item1: "ItemSkin.ItemType.Slot", item2: "ItemSkin.SkinnableItem.SMGMedium01", item3: "Online.Release.2.0"),
            2),
        new(
            "DA_ItemSkinSlot_ShotgunPumpAction01",
            "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_ItemSkinSlot_ShotgunPumpAction01",
            43,
            null,
            ImmutableArray.Create(item1: "ItemSkin.ItemType.Slot", item2: "ItemSkin.SkinnableItem.ShotgunPumpAction01", item3: "Online.Release.2.0"),
            2)
    );

    /// <summary>All 10 decoded gameplay item UI metadata item exports in batch 20.</summary>
    public static ImmutableArray<ItemsFirearmsBatch20UiMetaDataItem> UiMetaDataItems { get; } = ImmutableArray.Create<ItemsFirearmsBatch20UiMetaDataItem>(
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", null, "UIGameplayItemMetaDataItem_0", 461, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SMG_MEDIUM_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SMG_MEDIUM_01", null), 3),
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", null, "UIGameplayItemMetaDataItem_1", 698, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SMG_MEDIUM_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SMG_MEDIUM_01", null), 3),
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", null, "UIGameplayItemMetaDataItem_2", 948, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SMG_MEDIUM_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SMG_MEDIUM_01", null), 3),
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", null, "UIGameplayItemMetaDataItem_3", 948, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SMG_MEDIUM_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SMG_MEDIUM_01", null), 3),
        new("DA_UIMetaData_SMG_Medium_01", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/DA_UIMetaData_SMG_Medium_01", null, "UIGameplayItemMetaDataItem_4", 948, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SMG_MEDIUM_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SMG_MEDIUM_01", null), 3),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", null, "UIGameplayItemMetaDataItem_250", 438, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SHOTGUN_PUMPACTION_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUN_PUMPACTION_01_SHORT", null), null),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", null, "UIGameplayItemMetaDataItem_251", 668, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SHOTGUN_PUMPACTION_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUN_PUMPACTION_01_SHORT", null), 2),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", null, "UIGameplayItemMetaDataItem_252", 750, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SHOTGUN_PUMPACTION_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUN_PUMPACTION_01_SHORT", null), 2),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", null, "UIGameplayItemMetaDataItem_253", 750, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SHOTGUN_PUMPACTION_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUN_PUMPACTION_01_SHORT", null), 2),
        new("DA_UIMetaData_Shotgun_PumpAction_01", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_UIMetaData_Shotgun_PumpAction_01", null, "UIGameplayItemMetaDataItem_254", 750, null, new(ItemNamesNamespace, "ST_ITEMNAME_FIREARM_SHOTGUN_PUMPACTION_01", null), new(ItemDescriptionsNamespace, "ID_ITEMDESC_SHOTGUN_PUMPACTION_01_SHORT", null), 2)
    );

    /// <summary>Visual upgrade entry for <c>DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds</c>.</summary>
    public static ItemsFirearmsBatch20VisualUpgradeEntry SlugRoundsVisualUpgrade { get; } = new(
        "DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds",
        "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/DA_Visual_Upgrade_Shotgun_PumpAction_01_SlugRounds",
        77,
        true,
        null,
        ImmutableArray.Create(item1: "[MuzzlePitch, 0,85]", item2: "[MuzzleAmp, 0,8]", item3: "[MuzzleOffset, 35]"));
}
