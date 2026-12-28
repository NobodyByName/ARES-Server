using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-12.json</c>.</summary>
public sealed record ItemsSalvageBatch12PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-12.json</c>.</summary>
public sealed record ItemsSalvageBatch12UiMetaDataItem(
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int? QualityLevel,
    string ItemNameNamespace,
    string ItemNameKey,
    string? ItemNameSource,
    string? DescriptionNamespace,
    string? DescriptionKey,
    string? DescriptionSource,
    ImmutableArray<string> DisplayTags,
    string? IconPath);

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-12.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch12UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch12UiMetaDataItem> Items);

/// <summary>Decoded <c>NiagaraSettings</c> subset for a salvage effect asset in batch 12.</summary>
public sealed record ItemsSalvageBatch12EffectNiagaraSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    string? DefaultNiagaraSystemPath,
    bool? CanBePredicted);

/// <summary>Decoded <c>AudioSettings</c> subset for a salvage effect asset in batch 12.</summary>
public sealed record ItemsSalvageBatch12EffectAudioSettings(
    bool? AttachToComponent,
    int? AttachmentRule,
    double? NormalOffset,
    string? DefaultSoundPath,
    double? FadeOutTime);

/// <summary>Decoded <c>CameraShakeSettings</c> subset for a salvage effect asset in batch 12. Unresolved import paths remain <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch12EffectCameraShakeSettings(
    bool? EnableCameraShake,
    int? CameraShakeClassImport,
    string? CameraShakeClassPath,
    double? OuterRadius);

/// <summary>Cooked <c>DA_Effect_Salvage_*</c> entry from <c>next-batch-items-salvage-12.json</c>.</summary>
public sealed record ItemsSalvageBatch12EffectAsset(
    string Name,
    string DataAssetPath,
    ItemsSalvageBatch12EffectNiagaraSettings NiagaraSettings,
    ItemsSalvageBatch12EffectAudioSettings AudioSettings,
    ItemsSalvageBatch12EffectCameraShakeSettings CameraShakeSettings);

/// <summary>
/// Verified catalog of all 25 cooked assets (36 exports) in <c>next-batch-items-salvage-12.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (12 <c>DA_Persistence_Salvage_*</c>, 11 <c>DA_UIMetaData_Salvage_*</c>, 2 <c>DA_Effect_Salvage_*</c>; 460 remaining).
/// All 11 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch12Catalog
{
    /// <summary>All 12 salvage persistence identifier definitions in batch 12.</summary>
    public static ImmutableArray<ItemsSalvageBatch12PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_Mat_Baron_Ingot", "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/DA_Persistence_Salvage_Mat_Baron_Ingot", "Online.Item.Salvage.Mat_Baron_Ingot", -174734319),
        new("DA_Persistence_Salvage_Mat_Baron_Oil", "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/DA_Persistence_Salvage_Mat_Baron_Oil", "Online.Item.Salvage.Mat_Baron_Oil", -2113221072),
        new("DA_Persistence_Salvage_Mat_Baron_Rubber", "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/DA_Persistence_Salvage_Mat_Baron_Rubber", "Online.Item.Salvage.Mat_Baron_Rubber", 517463307),
        new("DA_Persistence_Salvage_Mat_Bison_Part", "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/DA_Persistence_Salvage_Mat_Bison_Part", "Online.Item.Salvage.Mat_Bison_Part", 1151565517),
        new("DA_Persistence_Salvage_Mat_Burned_ARC_CircuitBoard", "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/DA_Persistence_Salvage_Mat_Burned_ARC_CircuitBoard", "Online.Item.Salvage.Mat_Burned_ARC_CircuitBoard", 341892685),
        new("DA_Persistence_Salvage_Mat_Damage_Rocketeer_Part", "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/DA_Persistence_Salvage_Mat_Damage_Rocketeer_Part", "Online.Item.Salvage.Mat_Damage_Rocketeer_Part", 937482096),
        new("DA_Persistence_Salvage_Mat_Damaged_ARC_Core", "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/DA_Persistence_Salvage_Mat_Damaged_ARC_Core", "Online.Item.Salvage.Mat_Damaged_ARC_Core", -1994200966),
        new("DA_Persistence_Salvage_Mat_Damaged_Bison_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/DA_Persistence_Salvage_Mat_Damaged_Bison_Part", "Online.Item.Salvage.Mat_Damaged_Bison_Part", -1184915542),
        new("DA_Persistence_Salvage_Mat_Damaged_Hornet_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/DA_Persistence_Salvage_Mat_Damaged_Hornet_Part", "Online.Item.Salvage.Mat_Damaged_Hornet_Part", -320978515),
        new("DA_Persistence_Salvage_Mat_Damaged_Meerkat_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Meerkat_Part/DA_Persistence_Salvage_Mat_Damaged_Meerkat_Part", "Online.Item.Salvage.Mat_Damaged_Meerkat_Part", -495468312),
        new("DA_Persistence_Salvage_Mat_Damaged_Snitch_Scanner", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/DA_Persistence_Salvage_Mat_Damaged_Snitch_Scanner", "Online.Item.Salvage.Mat_Damaged_Snitch_Scanner", 1148851826),
        new("DA_Persistence_Salvage_Mat_Damaged_Wasp_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/DA_Persistence_Salvage_Mat_Damaged_Wasp_Part", "Online.Item.Salvage.Mat_Damaged_Wasp_Part", -969924004),
    ];

    /// <summary>All 11 salvage UI metadata asset packages (11 complete sub-exports, 11 undecoded outer exports) in batch 12.</summary>
    public static ImmutableArray<ItemsSalvageBatch12UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_Salvage_Mat_Baron_Cloth", "/Game/Pioneer/Items/Salvage/Mat_Baron_Cloth/DA_UIMetaData_Salvage_Mat_Baron_Cloth", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_TATTERED_ARC_LINING", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Baron_Cloth/T_UI_Icon_Salvage_Mat_Baron_Cloth.T_UI_Icon_Salvage_Mat_Baron_Cloth"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Baron_Ingot", "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/DA_UIMetaData_Salvage_Mat_Baron_Ingot", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_RUSTY_ARC_STEEL", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Baron_Ingot/T_UI_Icon_Salvage_Mat_Baron_Ingot.T_UI_Icon_Salvage_Mat_Baron_Ingot"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Baron_Oil", "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/DA_UIMetaData_Salvage_Mat_Baron_Oil", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DRIED_OUT_ARC_RESIN", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Baron_Oil/T_UI_Icon_Salvage_Mat_Baron_Oil.T_UI_Icon_Salvage_Mat_Baron_Oil"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Baron_Rubber", "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/DA_UIMetaData_Salvage_Mat_Baron_Rubber", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DEGRADED_ARC_RUBBER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Baron_Rubber/T_UI_Icon_Salvage_Mat_Baron_Rubber.T_UI_Icon_Salvage_Mat_Baron_Rubber"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Bison_Part", "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/DA_UIMetaData_Salvage_Mat_Bison_Part", null,
        [
            new("UIGameplayItemMetaDataItem_0", -12, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_BISON_DRIVER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/T_UI_Icon_Salvage_Mat_Bison_Part.T_UI_Icon_Salvage_Mat_Bison_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Burned_ARC_CircuitBoard", "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/DA_UIMetaData_Salvage_Mat_Burned_ARC_CircuitBoard", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_BURNED_ARC_CIRCUITRY", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Burned_ARC_CircuitBoard/T_UI_Icon_Salvage_Mat_Burned_ARC_CircuitBoard.T_UI_Icon_Salvage_Mat_Burned_ARC_CircuitBoard"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Damage_Rocketeer_Part", "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/DA_UIMetaData_Salvage_Mat_Damage_Rocketeer_Part", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_ROCKETEER_PART", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Damage_Rocketeer_Part/T_UI_Icon_Salvage_Mat_Damage_Rocketeer_Part.T_UI_Icon_Salvage_Mat_Damage_Rocketeer_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Damaged_ARC_Core", "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/DA_UIMetaData_Salvage_Mat_Damaged_ARC_Core", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_ARC_POWERCELL", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Damaged_ARC_Core/T_UI_Icon_Salvage_Mat_Damaged_ARC_Core.T_UI_Icon_Salvage_Mat_Damaged_ARC_Core"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Damaged_Bison_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/DA_UIMetaData_Salvage_Mat_Damaged_Bison_Part", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_BISON_DRIVER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Damaged_Bison_Part/T_UI_Icon_Salvage_Mat_Damaged_Bison_Part.T_UI_Icon_Salvage_Mat_Damaged_Bison_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Damaged_Hornet_Part", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/DA_UIMetaData_Salvage_Mat_Damaged_Hornet_Part", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_HORNET_DRIVER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Damaged_Hornet_Part/T_UI_Icon_Salvage_Mat_Damaged_Hornet_Part.T_UI_Icon_Salvage_Mat_Damaged_Hornet_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Mat_Damaged_Snitch_Scanner", "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/DA_UIMetaData_Salvage_Mat_Damaged_Snitch_Scanner", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_SNITCH_SCANNER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/Mat_Damaged_Snitch_Scanner/T_UI_Icon_Salvage_Mat_Damaged_Snitch_Scanner.T_UI_Icon_Salvage_Mat_Damaged_Snitch_Scanner"),
        ]),
    ];

    /// <summary>All 2 salvage effect assets (<c>DA_Effect_Salvage_Mat_Bison_Part_*</c>) in batch 12.</summary>
    public static ImmutableArray<ItemsSalvageBatch12EffectAsset> EffectAssets { get; } =
    [
        new("DA_Effect_Salvage_Mat_Bison_Part_ChargeUp", "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/DA_Effect_Salvage_Mat_Bison_Part_ChargeUp", new(true, 2, "/Game/Pioneer/Effects/Systems/Enemies/BullCrab/NS_BullCrab_Part_Shockwave_Windup.NS_BullCrab_Part_Shockwave_Windup", false), new(true, null, 300d, "/Game/Pioneer/Audio/Drones/BullCrab/BullCrab_ShockWave_Prepare.BullCrab_ShockWave_Prepare", 0d), new(null, null, null, 2500d)),
        new("DA_Effect_Salvage_Mat_Bison_Part_Explosion", "/Game/Pioneer/Items/Salvage/Mat_Bison_Part/DA_Effect_Salvage_Mat_Bison_Part_Explosion", new(null, null, "/Game/Pioneer/Effects/Systems/Enemies/BullCrab/NS_BullCrab_Part_Shockwave.NS_BullCrab_Part_Shockwave", false), new(true, 2, 300d, "/Game/Pioneer/Audio/Drones/BullCrab/BullCrab_ShockWave.BullCrab_ShockWave", 2d), new(true, -2, null, 5000d)),
    ];
}
