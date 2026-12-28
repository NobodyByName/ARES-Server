using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Persistence_Salvage_*</c> entry from <c>next-batch-items-salvage-7.json</c>.</summary>
public sealed record ItemsSalvageBatch7PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>UIGameplayItemMetaDataItem_0</c> sub-export from <c>next-batch-items-salvage-7.json</c>.</summary>
public sealed record ItemsSalvageBatch7UiMetaDataItem(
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

/// <summary>Cooked <c>DA_UIMetaData_Salvage_*</c> package from <c>next-batch-items-salvage-7.json</c>. Undecoded outer export remains <see langword="null"/>.</summary>
public sealed record ItemsSalvageBatch7UiMetaDataAsset(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    ImmutableArray<ItemsSalvageBatch7UiMetaDataItem> Items);

/// <summary>Cooked <c>DA_Explosion_*</c> export from <c>next-batch-items-salvage-7.json</c>.</summary>
public sealed record ItemsSalvageBatch7ExplosionAsset(
    string Name,
    string DataAssetPath,
    string ExportName,
    string ClassPath,
    long SerialSize,
    string PropertiesJson);

/// <summary>
/// Verified catalog of all 25 cooked assets (37 exports) in <c>next-batch-items-salvage-7.json</c>
/// from <c>/Game/Pioneer/Items/Salvage/</c> (11 <c>DA_Persistence_Salvage_*</c>, 12 <c>DA_UIMetaData_Salvage_*</c>, 2 <c>DA_Explosion_*</c>; 585 remaining).
/// All 12 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved import references, absent fields, and empty <c>Source</c> strings remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsSalvageBatch7Catalog
{
    /// <summary>All 11 salvage persistence identifier definitions in batch 7.</summary>
    public static ImmutableArray<ItemsSalvageBatch7PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_Salvage_ExodusBook", "/Game/Pioneer/Items/Salvage/ExodusBook/DA_Persistence_Salvage_ExodusBook", "Online.Item.Salvage.ExodusBook", -1547707894),
        new("DA_Persistence_Salvage_ExodusPrototype", "/Game/Pioneer/Items/Salvage/ExodusPrototype/DA_Persistence_Salvage_ExodusPrototype", "Online.Item.Salvage.ExodusPrototype", -1177716644),
        new("DA_Persistence_Salvage_ExpiredSecurityCode", "/Game/Pioneer/Items/Salvage/ExpiredSecurityCode/DA_Persistence_Salvage_ExpiredSecurityCode", "Online.Item.Salvage.ExpiredSecurityCode", 735654483),
        new("DA_Persistence_Salvage_ExplosiveMixture", "/Game/Pioneer/Items/Salvage/ExplosiveMixture/DA_Persistence_Salvage_ExplosiveMixture", "Online.Item.Salvage.ExplosiveMixture", 1625205858),
        new("DA_Persistence_Salvage_Extractor_Part", "/Game/Pioneer/Items/Salvage/ExtractorPart_01/DA_Persistence_Salvage_Extractor_Part", "Online.Item.Salvage.Extractor_Part", 431449547),
        new("DA_Persistence_Salvage_Fabric", "/Game/Pioneer/Items/Salvage/Fabric/DA_Persistence_Salvage_Fabric", "Online.Item.Salvage.Fabric", -1580114534),
        new("DA_Persistence_Salvage_Fertilizer", "/Game/Pioneer/Items/Salvage/Fertilizer/DA_Persistence_Salvage_Fertilizer", "Online.Item.Salvage.Fertilizer", -894995539),
        new("DA_Persistence_Salvage_FilmReel_01", "/Game/Pioneer/Items/Salvage/FilmReel_01/DA_Persistence_Salvage_FilmReel_01", "Online.Item.Salvage.FilmReel_01", -1442608039),
        new("DA_Persistence_Salvage_FineWristwatch_01", "/Game/Pioneer/Items/Salvage/FineWristwatch_01/DA_Persistence_Salvage_FineWristwatch_01", "Online.Item.Salvage.FineWristwatch_01", -483653282),
        new("DA_Persistence_Salvage_FireballPart", "/Game/Pioneer/Items/Salvage/FireballPart_01/DA_Persistence_Salvage_FireballPart", "Online.Item.Salvage.Mat_RollBot_Part", -1426003438),
        new("DA_Persistence_Salvage_FlashlightBroken_01", "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/DA_Persistence_Salvage_FlashlightBroken_01", "Online.Item.Salvage.FlashlightBroken_01", -1322084093),
    ];

    /// <summary>All 12 salvage UI metadata asset packages (12 complete sub-exports, 12 undecoded outer exports) in batch 7.</summary>
    public static ImmutableArray<ItemsSalvageBatch7UiMetaDataAsset> UiMetaDataAssets { get; } =
    [
        new("DA_UIMetaData_Salvage_Event_Item_Candleberries", "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/DA_UIMetaData_Salvage_Event_Item_Candleberries", null,
        [
            new("UIGameplayItemMetaDataItem_0", -12, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_CANDLEBERRIES", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_CANDLEBERRIES", null, ["UI.ItemClassification.Theme.Nature", "UI.ItemClassification.Category.Misc.Nature"], "/Game/Pioneer/Items/Salvage/Event_Item_Candleberries/T_UI_Icon_Salvage_Event_Item_Candleberries.T_UI_Icon_Salvage_Event_Item_Candleberries"),
        ]),
        new("DA_UIMetaData_Salvage_ExodusBook", "/Game/Pioneer/Items/Salvage/ExodusBook/DA_UIMetaData_Salvage_ExodusBook", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_EXODUSBOOK", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESCRIPTIONS_EXODUSBOOK_DESCRIPTION", null, ["UI.ItemClassification.Theme.Exodus", "UI.ItemClassification.Category.Misc.StudyItem"], "/Game/Pioneer/Items/Salvage/ExodusBook/T_UI_Icon_Salvage_ExodusBook.T_UI_Icon_Salvage_ExodusBook"),
        ]),
        new("DA_UIMetaData_Salvage_ExodusPrototype", "/Game/Pioneer/Items/Salvage/ExodusPrototype/DA_UIMetaData_Salvage_ExodusPrototype", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", "ID_ITEMNAMES_SALVAGE_EXODUS_MODULES", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Topside", "UI.ItemClassification.Theme.Exodus"], "/Game/Pioneer/Items/Salvage/ExodusPrototype/T_UI_Icon_Salvage_ExodusPrototype.T_UI_Icon_Salvage_ExodusPrototype"),
        ]),
        new("DA_UIMetaData_Salvage_ExpiredSecurityCode", "/Game/Pioneer/Items/Salvage/ExpiredSecurityCode/DA_UIMetaData_Salvage_ExpiredSecurityCode", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, null, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_EXPIRED_SECURITY_CODE", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_EXPIRED_SECURITYCODE", null, ["UI.ItemClassification.Category.Utility.Key"], "/Game/Pioneer/Items/Shared/SecurityCode_01/T_UI_Icon_Salvage_AncientFortSecurityCode_B.T_UI_Icon_Salvage_AncientFortSecurityCode_B"),
        ]),
        new("DA_UIMetaData_Salvage_ExplosiveMixture", "/Game/Pioneer/Items/Salvage/ExplosiveMixture/DA_UIMetaData_Salvage_ExplosiveMixture", null,
        [
            new("UIGameplayItemMetaDataItem_0", -12, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_EXPLOSIVE_MIXTURE", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESCRIPTION_USEINDICATORS_EXPLOSIVE_MIXTURE", null, ["UI.ItemClassification.Theme.Industrial", "UI.ItemClassification.Property.Usable", "UI.ItemClassification.Category.CraftingMaterial.Refined", "UI.ItemClassification.Theme.Security"], "/Game/Pioneer/Items/Salvage/ExplosiveMixture/T_UI_Icon_Salvage_ExplosiveMixture.T_UI_Icon_Salvage_ExplosiveMixture"),
        ]),
        new("DA_UIMetaData_Salvage_Extractor_Part", "/Game/Pioneer/Items/Salvage/ExtractorPart_01/DA_UIMetaData_Salvage_Extractor_Part", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 4, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_EXTRACTOR_PART", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable"], "/Game/Pioneer/Items/Salvage/ExtractorPart_01/T_UI_Icon_Salvage_Extractor_Part.T_UI_Icon_Salvage_Extractor_Part"),
        ]),
        new("DA_UIMetaData_Salvage_Fabric", "/Game/Pioneer/Items/Salvage/Fabric/DA_UIMetaData_Salvage_Fabric", null,
        [
            new("UIGameplayItemMetaDataItem_0", -12, null, 1, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FABRIC", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_CRAFTINGMEDSARMOR", null, ["UI.ItemClassification.Category.CraftingMaterial.Basic", "UI.ItemClassification.Theme.Commercial", "UI.ItemClassification.Theme.Medical", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/Fabric/T_UI_Icon_Salvage_Fabric.T_UI_Icon_Salvage_Fabric"),
        ]),
        new("DA_UIMetaData_Salvage_Fertilizer", "/Game/Pioneer/Items/Salvage/Fertilizer/DA_UIMetaData_Salvage_Fertilizer", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FERTILIZER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null, ["UI.ItemClassification.Theme.Nature", "UI.ItemClassification.Category.Misc.Nature"], "/Game/Pioneer/Items/Salvage/Fertilizer/T_UI_Icon_Salvage_Fertilizer.T_UI_Icon_Salvage_Fertilizer"),
        ]),
        new("DA_UIMetaData_Salvage_FilmReel_01", "/Game/Pioneer/Items/Salvage/FilmReel_01/DA_UIMetaData_Salvage_FilmReel_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FILM_REEL", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_SELLINGLOW", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.OldWorld", "UI.ItemClassification.Theme.Residential"], "/Game/Pioneer/Items/Salvage/FilmReel_01/T_UI_Icon_Salvage_FilmReel_01.T_UI_Icon_Salvage_FilmReel_01"),
        ]),
        new("DA_UIMetaData_Salvage_FineWristwatch_01", "/Game/Pioneer/Items/Salvage/FineWristwatch_01/DA_UIMetaData_Salvage_FineWristwatch_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FINE_WRISTWATCH", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions.ST_ItemDescriptions", "ID_ITEMDESC_FINE_WRISTWATCH", null, ["UI.ItemClassification.Category.Misc.Trinket", "UI.ItemClassification.Theme.Residential", "UI.ItemClassification.Theme.Commercial"], "/Game/Pioneer/Items/Salvage/FineWristwatch_01/T_UI_Icon_Salvage_FineWristwatch_01.T_UI_Icon_Salvage_FineWristwatch_01"),
        ]),
        new("DA_UIMetaData_Salvage_FireballPart", "/Game/Pioneer/Items/Salvage/FireballPart_01/DA_UIMetaData_Salvage_FireballPart", null,
        [
            new("UIGameplayItemMetaDataItem_0", -12, null, 2, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_FIREBALL_BURNER", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGARCALLOY", null, ["UI.ItemClassification.Theme.ARC", "UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Property.Usable"], "/Game/Pioneer/Items/Salvage/FireballPart_01/T_UI_Icon_Salvage_FireballPart.T_UI_Icon_Salvage_FireballPart"),
        ]),
        new("DA_UIMetaData_Salvage_FlashlightBroken_01", "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/DA_UIMetaData_Salvage_FlashlightBroken_01", null,
        [
            new("UIGameplayItemMetaDataItem_0", -10, null, 3, "/Game/Pioneer/UI/Localization/ST_ItemNames.ST_ItemNames", "ID_ITEMNAMES_BROKEN_FLASHLIGHT", null, "/Game/Pioneer/UI/Localization/ST_ItemDescriptions_UseIndicators.ST_ItemDescriptions_UseIndicators", "ID_ITEMDESC_RECYCLINGBROAD", null, ["UI.ItemClassification.Category.CraftingMaterial.Recyclable", "UI.ItemClassification.Theme.Security"], "/Game/Pioneer/Items/Salvage/FlashlightBroken_01/T_UI_Icon_Salvage_FlashlightBroken_01.T_UI_Icon_Salvage_FlashlightBroken_01"),
        ]),
    ];

    /// <summary>All 2 salvage explosion data asset exports in batch 7.</summary>
    public static ImmutableArray<ItemsSalvageBatch7ExplosionAsset> ExplosionAssets { get; } =
    [
        new("DA_Explosion_Salvage_ExplosiveMixture", "/Game/Pioneer/Items/Salvage/ExplosiveMixture/DA_Explosion_Salvage_ExplosiveMixture", "DA_Explosion_Salvage_ExplosiveMixture", "ScriptImport:8161d736ce20790", 84L, "{\"NiagaraSettings\":{\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Explosion/NS_ExplosiveMixture\",\"AssetName\":\"NS_ExplosiveMixture\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Explosion/NS_ExplosiveMixture.NS_ExplosiveMixture\"}}},\"AudioSettings\":{\"NormalOffset\":30,\"DefaultSound\":{\"PackageName\":\"/Game/Pioneer/Audio/Explosions/Explosion_XXS\",\"AssetName\":\"Explosion_XXS\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Audio/Explosions/Explosion_XXS.Explosion_XXS\"}},\"CameraShakeSettings\":{\"CameraShakeClass\":{\"Value\":-2,\"IsNull\":false},\"CameraShakeInnerRadius\":300,\"CameraShakeOuterRadius\":3000}}"),
        new("DA_Explosion_FireballPart", "/Game/Pioneer/Items/Salvage/FireballPart_01/DA_Explosion_FireballPart", "DA_Explosion_FireballPart", "ScriptImport:8161d736ce20790", 113L, "{\"NiagaraSettings\":{\"DefaultNiagaraSystem\":{\"NiagaraSystem\":{\"PackageName\":\"/Game/Pioneer/Effects/Systems/Items/Fire/NS_FireGrenade_New\",\"AssetName\":\"NS_FireGrenade_New\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Effects/Systems/Items/Fire/NS_FireGrenade_New.NS_FireGrenade_New\"}}},\"AudioSettings\":{\"NormalOffset\":100,\"DefaultSound\":{\"PackageName\":\"/Game/Pioneer/Audio/Explosions/Explosion_Incendiary_Grenade\",\"AssetName\":\"Explosion_Incendiary_Grenade\",\"SubPath\":\"\",\"IsNull\":false,\"Path\":\"/Game/Pioneer/Audio/Explosions/Explosion_Incendiary_Grenade.Explosion_Incendiary_Grenade\"}},\"DecalSettings\":{\"bAttachToComponent\":false,\"DefaultDecal\":{\"DecalRadius\":{\"X\":16,\"Y\":256,\"Z\":256}}},\"CameraShakeSettings\":{\"CameraShakeClass\":{\"Value\":-2,\"IsNull\":false},\"CameraShakeInnerRadius\":500,\"CameraShakeOuterRadius\":5000}}"),
    ];
}
