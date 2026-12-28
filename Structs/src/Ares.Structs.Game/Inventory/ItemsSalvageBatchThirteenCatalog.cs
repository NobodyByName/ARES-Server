namespace Ares.Structs.Game.Inventory;

public sealed record ItemsSalvageBatchThirteenPersistenceEntry(
    string AssetName,
    string PackagePath,
    string IdentifierTagName,
    int AssetId);

public sealed record ItemsSalvageBatchThirteenLocText(
    string? History,
    string? Namespace,
    string? Key,
    string? Source);

public sealed record ItemsSalvageBatchThirteenTraitEntry(
    int DisplayType,
    ItemsSalvageBatchThirteenLocText HeaderText,
    ItemsSalvageBatchThirteenLocText DescriptionText,
    double ModifierValue);

public sealed record ItemsSalvageBatchThirteenItemEffectEntry(
    bool UseStaticTitle,
    ItemsSalvageBatchThirteenLocText StaticTitle,
    ItemsSalvageBatchThirteenLocText TextFormat,
    double ModifierValue,
    bool AlwaysShowSign,
    int EffectType);

public sealed record ItemsSalvageBatchThirteenUiMetadataEntry(
    string AssetName,
    string PackagePath,
    int? OuterExportImportRef,
    string OuterExportStatus,
    int? PersistenceDataAssetImportIndex,
    ItemsSalvageBatchThirteenLocText ItemName,
    ItemsSalvageBatchThirteenLocText Description,
    int QualityLevel,
    IReadOnlyList<string> DisplayTags,
    string? IconPath,
    string? BigIconPath,
    IReadOnlyList<ItemsSalvageBatchThirteenTraitEntry>? Traits,
    IReadOnlyList<ItemsSalvageBatchThirteenItemEffectEntry>? ItemEffectData);

public sealed record ItemsSalvageBatchThirteenDecalRadius(double X, double Y, double Z);

public sealed record ItemsSalvageBatchThirteenEffectEntry(
    string AssetName,
    string PackagePath,
    bool? NiagaraAttachToComponent,
    int? NiagaraAttachmentRule,
    string? DefaultNiagaraSystemPath,
    bool? AudioAttachToComponent,
    double? AudioNormalOffset,
    string? DefaultSoundPath,
    double? AudioFadeOutTime,
    bool? DecalAttachToComponent,
    string? DefaultDecalMaterialPath,
    ItemsSalvageBatchThirteenDecalRadius? DefaultDecalRadius,
    double? DefaultDecalRandomScaleFactor,
    int? CameraShakeClassImportIndex,
    double? CameraShakeInnerRadius,
    double? CameraShakeOuterRadius);

public static class ItemsSalvageBatchThirteenCatalog
{
    public static IReadOnlyList<ItemsSalvageBatchThirteenPersistenceEntry> PersistenceEntries { get; } = new ItemsSalvageBatchThirteenPersistenceEntry[]
    {
        new("DA_Persistence_Salvage_Mat_Enemy_Part6", "/Game/Pioneer/Items/Salvage/Mat_Enemy_Part6/DA_Persistence_Salvage_Mat_Enemy_Part6", "Online.Item.Salvage.Mat_Enemy_Part6", 1826426249),
        new("DA_Persistence_Salvage_Mat_HeavyDronePart", "/Game/Pioneer/Items/Salvage/Mat_HeavyDronePart/DA_Persistence_Salvage_Mat_HeavyDronePart", "Online.Item.Salvage.Mat_HeavyDronePart", 1352103757),
        new("DA_Persistence_Salvage_Mat_HeavyGunParts", "/Game/Pioneer/Items/Salvage/Mat_HeavyGunParts/DA_Persistence_Salvage_Mat_HeavyGunParts", "Online.Item.Salvage.Mat_HeavyGunParts", -1903407680),
        new("DA_Persistence_Salvage_Mat_Hornet_Part", "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/DA_Persistence_Salvage_Mat_Hornet_Part", "Online.Item.Salvage.Mat_Hornet_Part", 1004483718),
        new("DA_Persistence_Salvage_Mat_Intact_Baron_Cables", "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cables/DA_Persistence_Salvage_Mat_Intact_Baron_Cables", "Online.Item.Salvage.Mat_Intact_Baron_Cables", 411785053),
        new("DA_Persistence_Salvage_Mat_Intact_Baron_Cloth", "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cloth/DA_Persistence_Salvage_Mat_Intact_Baron_Cloth", "Online.Item.Salvage.Mat_Intact_Baron_Cloth", 1533374440),
        new("DA_Persistence_Salvage_Mat_Intact_Baron_Ingot", "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Ingot/DA_Persistence_Salvage_Mat_Intact_Baron_Ingot", "Online.Item.Salvage.Mat_Intact_Baron_Ingot", -1068126131),
        new("DA_Persistence_Salvage_Mat_Intact_Baron_Oil", "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Oil/DA_Persistence_Salvage_Mat_Intact_Baron_Oil", "Online.Item.Salvage.Mat_Intact_Baron_Oil", 10866537),
        new("DA_Persistence_Salvage_Mat_Intact_Baron_Rubber", "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Rubber/DA_Persistence_Salvage_Mat_Intact_Baron_Rubber", "Online.Item.Salvage.Mat_Intact_Baron_Rubber", -994234794),
        new("DA_Persistence_Salvage_Mat_Junk_2", "/Game/Pioneer/Items/Salvage/Mat_Junk_2/DA_Persistence_Salvage_Mat_Junk_2", "Online.Item.Salvage.Mat_Junk_2", 191704511),
        new("DA_Persistence_Salvage_Mat_Junk_3", "/Game/Pioneer/Items/Salvage/Mat_Junk_3/DA_Persistence_Salvage_Mat_Junk_3", "Online.Item.Salvage.Mat_Junk_3", 149941307),
        new("DA_Persistence_Salvage_Mat_RollBot_Damaged_Part", "/Game/Pioneer/Items/Salvage/Mat_RollBot_Damaged_Part/DA_Persistence_Salvage_Mat_RollBot_Damaged_Part", "Online.Item.Salvage.Mat_RollBot_Damaged_Part", 134844346),
    };

    public static IReadOnlyList<ItemsSalvageBatchThirteenUiMetadataEntry> UiMetadataEntries { get; } = new ItemsSalvageBatchThirteenUiMetadataEntry[]
    {
        new(
            "DA_UIMetaData_Salvage_Mat_Damaged_Wasp_Part",
            "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/DA_UIMetaData_Salvage_Mat_Damaged_Wasp_Part",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_DAMAGED_WASP_DRIVER", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            1,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/T_UI_Icon_Salvage_Mat_Damaged_Wasp_Part.T_UI_Icon_Salvage_Mat_Damaged_Wasp_Part",
            "/Game/Pioneer/Items/Salvage/Mat_Damaged_Wasp_Part/T_UI_Icon_Salvage_Mat_Damaged_Wasp_Part.T_UI_Icon_Salvage_Mat_Damaged_Wasp_Part",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_HeavyDronePart",
            "/Game/Pioneer/Items/Salvage/Mat_HeavyDronePart/DA_UIMetaData_Salvage_Mat_HeavyDronePart",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ROCKETEER_PART", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            4,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_HeavyDronePart/T_UI_Icon_Salvage_Mat_HeavyDronePart.T_UI_Icon_Salvage_Mat_HeavyDronePart",
            "/Game/Pioneer/Items/Salvage/Mat_HeavyDronePart/T_UI_Icon_Salvage_Mat_HeavyDronePart.T_UI_Icon_Salvage_Mat_HeavyDronePart",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_HeavyGunParts",
            "/Game/Pioneer/Items/Salvage/Mat_HeavyGunParts/DA_UIMetaData_Salvage_Mat_HeavyGunParts",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", "ID_ITEMNAMES_SALVAGE_HEAVY_GUN_PARTS", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGWEAPONS", null),
            3,
            new[] { "UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Security", "UI.ItemClassification.Theme.Raider" },
            "/Game/Pioneer/Items/Salvage/Mat_HeavyGunParts/T_UI_Icon_Salvage_Mat_HeavyGunParts.T_UI_Icon_Salvage_Mat_HeavyGunParts",
            "/Game/Pioneer/Items/Salvage/Mat_HeavyGunParts/T_UI_Icon_Salvage_Mat_HeavyGunParts.T_UI_Icon_Salvage_Mat_HeavyGunParts",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_Hornet_Part",
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/DA_UIMetaData_Salvage_Mat_Hornet_Part",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -12,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_HORNET_DRIVER", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGARCALLOY", null),
            3,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable" },
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/T_UI_Icon_Salvage_Mat_Hornet_Part.T_UI_Icon_Salvage_Mat_Hornet_Part",
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/T_UI_Icon_Salvage_Mat_Hornet_Part.T_UI_Icon_Salvage_Mat_Hornet_Part",
            new ItemsSalvageBatchThirteenTraitEntry[]
            {
                new(1, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_CAN_BE_THROWN_AND_WILL_BRIEFLY_STUN_NEARBY_TARGETS", null), 0d),
            },
            new ItemsSalvageBatchThirteenItemEffectEntry[]
            {
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNINTENSITY_ARC", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNINTENSITY_VALUE_SUBSTANTIAL", null), 0d, false, 2),
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_STUNDURATION_PLAYER", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 0.5d, false, 2),
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_RADIUS", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_RADIUS_METERS", null), 6d, false, 2),
            }),
        new(
            "DA_UIMetaData_Salvage_Mat_Intact_Baron_Cloth",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cloth/DA_UIMetaData_Salvage_Mat_Intact_Baron_Cloth",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ARC_THERMO_LINING", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            3,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cloth/T_UI_Icon_Salvage_Mat_Intact_Baron_Cloth.T_UI_Icon_Salvage_Mat_Intact_Baron_Cloth",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Cloth/T_UI_Icon_Salvage_Mat_Intact_Baron_Cloth.T_UI_Icon_Salvage_Mat_Intact_Baron_Cloth",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_Intact_Baron_Ingot",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Ingot/DA_UIMetaData_Salvage_Mat_Intact_Baron_Ingot",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ARC_PERFORMANCE_STEEL", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            3,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Ingot/T_UI_Icon_Salvage_Mat_Intact_Baron_Ingot.T_UI_Icon_Salvage_Mat_Intact_Baron_Ingot",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Ingot/T_UI_Icon_Salvage_Mat_Intact_Baron_Ingot.T_UI_Icon_Salvage_Mat_Intact_Baron_Ingot",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_Intact_Baron_Oil",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Oil/DA_UIMetaData_Salvage_Mat_Intact_Baron_Oil",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ARC_SYNTHETIC_RESIN", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            3,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Oil/T_UI_Icon_Salvage_Mat_Intact_Baron_Oil.T_UI_Icon_Salvage_Mat_Intact_Baron_Oil",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Oil/T_UI_Icon_Salvage_Mat_Intact_Baron_Oil.T_UI_Icon_Salvage_Mat_Intact_Baron_Oil",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_Intact_Baron_Rubber",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Rubber/DA_UIMetaData_Salvage_Mat_Intact_Baron_Rubber",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -10,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ARC_FLEX_RUBBER", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null),
            3,
            new[] { "UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable" },
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Rubber/T_UI_Icon_Salvage_Mat_Intact_Baron_Rubber.T_UI_Icon_Salvage_Mat_Intact_Baron_Rubber",
            "/Game/Pioneer/Items/Salvage/Mat_Intact_Baron_Rubber/T_UI_Icon_Salvage_Mat_Intact_Baron_Rubber.T_UI_Icon_Salvage_Mat_Intact_Baron_Rubber",
            null,
            null),
        new(
            "DA_UIMetaData_Salvage_Mat_Junk_2",
            "/Game/Pioneer/Items/Salvage/Mat_Junk_2/DA_UIMetaData_Salvage_Mat_Junk_2",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -13,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_EXPIRED_PASTA", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_EXPIREDPASTA", null),
            1,
            new[] { "UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Property.Usable", "UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Residential" },
            "/Game/Pioneer/Items/Salvage/Mat_Junk_2/T_UI_Icon_Salvage_Mat_Junk_2.T_UI_Icon_Salvage_Mat_Junk_2",
            "/Game/Pioneer/Items/Salvage/Mat_Junk_2/T_UI_Icon_Salvage_Mat_Junk_2.T_UI_Icon_Salvage_Mat_Junk_2",
            new ItemsSalvageBatchThirteenTraitEntry[]
            {
                new(1, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTIONS_USEINDICATORS_CAN_RELUCTANTLY_BE_CONSUMED_TO_RESTORE_SMALL_AMOUNTS_OF_HEALTH", null), 0d),
            },
            new ItemsSalvageBatchThirteenItemEffectEntry[]
            {
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATHEALING", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 15d, false, 2),
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_INTERACTIONTIME", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 1d, false, 2),
            }),
        new(
            "DA_UIMetaData_Salvage_Mat_Junk_3",
            "/Game/Pioneer/Items/Salvage/Mat_Junk_3/DA_UIMetaData_Salvage_Mat_Junk_3",
            null,
            "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset",
            -13,
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_BLOATED_TUNA_CAN", null),
            new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_BLOATEDTUNACAN", null),
            1,
            new[] { "UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Property.Usable", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial" },
            "/Game/Pioneer/Items/Salvage/Mat_Junk_3/T_UI_Icon_Salvage_Mat_Junk_3.T_UI_Icon_Salvage_Mat_Junk_3",
            "/Game/Pioneer/Items/Salvage/Mat_Junk_3/T_UI_Icon_Salvage_Mat_Junk_3.T_UI_Icon_Salvage_Mat_Junk_3",
            new ItemsSalvageBatchThirteenTraitEntry[]
            {
                new(1, new("None", null, null, null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RESTOREHEALTHRELUCTANT", null), 0d),
            },
            new ItemsSalvageBatchThirteenItemEffectEntry[]
            {
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_FLATSTAMINA", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DEFAULT", null), 25d, false, 2),
                new(true, new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_ItemStats_Static.ST_ItemStats_Static", "ID_ITEMSTATS_STATIC_INTERACTIONTIME", null), new("StringTableEntry", "/Game/Pioneer/UI/Localization/ST_Stats_Format.ST_Stats_Format", "ID_STATS_FORMAT_DURATION_SECONDS", null), 1d, false, 2),
            }),
    };

    public static IReadOnlyList<ItemsSalvageBatchThirteenEffectEntry> EffectEntries { get; } = new ItemsSalvageBatchThirteenEffectEntry[]
    {
        new(
            "DA_Effect_Salvage_Mat_Hornet_Part_ActiveStun",
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/DA_Effect_Salvage_Mat_Hornet_Part_ActiveStun",
            true,
            null,
            "/Game/Pioneer/Effects/Systems/Weapons/Throwable/StunGrenade/NS_Grenade_ActiveStun.NS_Grenade_ActiveStun",
            true,
            30d,
            "/Game/Pioneer/Audio/Gadgets/TeslaCoil/TeslaCoil_Idle.TeslaCoil_Idle",
            0.25d,
            false,
            null,
            new(16d, 256d, 256d),
            null,
            null,
            300d,
            null),
        new(
            "DA_Effect_Salvage_Mat_Hornet_Part_EndExplosion",
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/DA_Effect_Salvage_Mat_Hornet_Part_EndExplosion",
            null,
            null,
            "/Game/Pioneer/Effects/Systems/Weapons/Throwable/StunGrenade/PSN_StunDart.PSN_StunDart",
            null,
            20d,
            "/Game/Pioneer/Audio/Explosions/Stun/Explosion_StunDart.Explosion_StunDart",
            null,
            null,
            "/Game/Pioneer/Items/Projectiles/Shared/Blockout/projectile_materials/M_ProjectileImpactDecal_Generic.M_ProjectileImpactDecal_Generic",
            new(4d, 16d, 16d),
            2d,
            -2,
            300d,
            3000d),
        new(
            "DA_Effect_Salvage_Mat_Hornet_Part_Zap",
            "/Game/Pioneer/Items/Salvage/Mat_Hornet_Part/DA_Effect_Salvage_Mat_Hornet_Part_Zap",
            true,
            2,
            null,
            true,
            20d,
            "/Game/Pioneer/Audio/Explosions/Stun/Explosion_StunDart.Explosion_StunDart",
            null,
            false,
            null,
            new(16d, 256d, 256d),
            null,
            -2,
            300d,
            null),
    };
}
