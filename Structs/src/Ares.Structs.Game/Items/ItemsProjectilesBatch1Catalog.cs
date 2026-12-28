using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Decoded string table reference for projectile/ammo metadata. Empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record ItemsProjectilesBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Decoded persistence asset (<c>DA_Persistence_*</c>) extracted from <c>/Game/Pioneer/Items/Projectiles/</c>.
/// </summary>
public sealed record ItemsProjectilesBatch1PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Decoded UI metadata export (<c>UIGameplayItemMetaDataItem_*</c>) extracted from <c>/Game/Pioneer/Items/Projectiles/</c>.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent <c>Description</c> /
/// <c>QualityLevel</c>, and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsProjectilesBatch1UiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAssetRef,
    ItemsProjectilesBatch1StringRef ItemName,
    ItemsProjectilesBatch1StringRef? Description,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string TinyIconPath,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Verified catalog of all 12 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Items/Projectiles/</c> (batch 1).
/// Covers all 17 exports (12 <c>complete</c>, 5 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <c>null</c>).
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/Items/Projectiles/</c>: <c>0</c>.
/// </summary>
public static class ItemsProjectilesBatch1Catalog
{
    public const int PackageCount = 12;
    public const int ExportCount = 17;
    public const int CompleteExportCount = 12;
    public const int ErrorExportCount = 5;
    public const int RemainingUnextractedCount = 0;

    private static readonly ImmutableArray<string> s_riflePayloadTags =
        ImmutableArray.Create("UI.ItemClassification.Category.RiflePayload");

    public static ImmutableArray<ItemsProjectilesBatch1PersistenceEntry> PersistenceAssets { get; } =
        ImmutableArray.Create<ItemsProjectilesBatch1PersistenceEntry>(
            new("DA_Persistence_EnergyAmmo", "/Game/Pioneer/Items/Projectiles/EnergyAmmo/DA_Persistence_EnergyAmmo", 24, "Online.Item.Payload.Rifle.EnergyAmmo", 1619184001),
            new("DA_Persistence_HeavyAmmo", "/Game/Pioneer/Items/Projectiles/HeavyAmmo/DA_Persistence_HeavyAmmo", 24, "Online.Item.Payload.Rifle.HeavyAmmo", -1402742438),
            new("DA_Persistence_LightAmmo", "/Game/Pioneer/Items/Projectiles/LightAmmo/DA_Persistence_LightAmmo", 24, "Online.Item.Payload.Rifle.LightAmmo", -1875547390),
            new("DA_Persistence_LightBullets", "/Game/Pioneer/Items/Projectiles/LightBullets/DA_Item_LightBullets/DA_Persistence_LightBullets", 24, "Online.Item.Payload.Rifle.LightBullets", -241570191),
            new("DA_Persistence_MediumAmmo", "/Game/Pioneer/Items/Projectiles/MediumAmmo/DA_Persistence_MediumAmmo", 24, "Online.Item.Payload.Rifle.MediumAmmo", 313013500),
            new("DA_Persistence_RifleBullets_Common", "/Game/Pioneer/Items/Projectiles/RifleBullets_Common/DA_Persistence_RifleBullets_Common", 24, "Online.Item.Payload.Rifle.RifleBullets_Common", 1920068360),
            new("DA_Persistence_ShotgunAmmo", "/Game/Pioneer/Items/Projectiles/ShotgunAmmo/DA_Persistence_ShotgunAmmo", 24, "Online.Item.Payload.Rifle.ShotgunAmmo", -1873522360));

    public static ImmutableArray<ItemsProjectilesBatch1UiMetaDataEntry> UiMetaDataExports { get; } =
        ImmutableArray.Create<ItemsProjectilesBatch1UiMetaDataEntry>(
            new(
                "DA_UIMetaData_EnergyAmmo",
                "/Game/Pioneer/Items/Projectiles/EnergyAmmo/DA_UIMetaData_EnergyAmmo",
                null,
                "UIGameplayItemMetaDataItem_4",
                169,
                null,
                new("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_ENERGY_AMMO", null),
                new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_ENERGYAMMO", null),
                3,
                s_riflePayloadTags,
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Energy.T_UI_Ammo_Energy",
                "/Game/Pioneer/Items/Projectiles/EnergyAmmo/T_UI_Icon_EnergyAmmo.T_UI_Icon_EnergyAmmo",
                "/Game/Pioneer/Items/Projectiles/EnergyAmmo/T_UI_Icon_EnergyAmmo.T_UI_Icon_EnergyAmmo"),
            new(
                "DA_UIMetaData_HeavyAmmo",
                "/Game/Pioneer/Items/Projectiles/HeavyAmmo/DA_UIMetaData_HeavyAmmo",
                null,
                "UIGameplayItemMetaDataItem_5",
                127,
                null,
                new("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_HEAVY_AMMO", null),
                null,
                null,
                s_riflePayloadTags,
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Heavy.T_UI_Ammo_Heavy",
                "/Game/Pioneer/Items/Projectiles/HeavyAmmo/T_UI_Icon_HeavyAmmo.T_UI_Icon_HeavyAmmo",
                "/Game/Pioneer/Items/Projectiles/HeavyAmmo/T_UI_Icon_HeavyAmmo.T_UI_Icon_HeavyAmmo"),
            new(
                "DA_UIMetaData_LightAmmo",
                "/Game/Pioneer/Items/Projectiles/LightAmmo/DA_UIMetaData_LightAmmo",
                null,
                "UIGameplayItemMetaDataItem_4",
                127,
                null,
                new("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_LIGHT_AMMO", null),
                null,
                null,
                s_riflePayloadTags,
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Light.T_UI_Ammo_Light",
                "/Game/Pioneer/Items/Projectiles/LightAmmo/T_UI_Icon_LightAmmo.T_UI_Icon_LightAmmo",
                "/Game/Pioneer/Items/Projectiles/LightAmmo/T_UI_Icon_LightAmmo.T_UI_Icon_LightAmmo"),
            new(
                "DA_UIMetaData_MediumAmmo",
                "/Game/Pioneer/Items/Projectiles/MediumAmmo/DA_UIMetaData_MediumAmmo",
                null,
                "UIGameplayItemMetaDataItem_6",
                128,
                null,
                new("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_MEDIUM_AMMO", null),
                null,
                null,
                s_riflePayloadTags,
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Medium.T_UI_Ammo_Medium",
                "/Game/Pioneer/Items/Projectiles/MediumAmmo/T_UI_Icon_MediumAmmo.T_UI_Icon_MediumAmmo",
                "/Game/Pioneer/Items/Projectiles/MediumAmmo/T_UI_Icon_MediumAmmo.T_UI_Icon_MediumAmmo"),
            new(
                "DA_UIMetaData_ShotgunAmmo",
                "/Game/Pioneer/Items/Projectiles/ShotgunAmmo/DA_UIMetaData_ShotgunAmmo",
                null,
                "UIGameplayItemMetaDataItem_0",
                129,
                null,
                new("/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_SHOTGUN_AMMO", null),
                null,
                null,
                s_riflePayloadTags,
                "/Game/Pioneer/UI/Assets/ItemCategories/T_UI_Ammo_Shotgun.T_UI_Ammo_Shotgun",
                "/Game/Pioneer/Items/Projectiles/ShotgunAmmo/T_UI_Icon_ShotgunAmmo.T_UI_Icon_ShotgunAmmo",
                "/Game/Pioneer/Items/Projectiles/ShotgunAmmo/T_UI_Icon_ShotgunAmmo.T_UI_Icon_ShotgunAmmo"));
}
