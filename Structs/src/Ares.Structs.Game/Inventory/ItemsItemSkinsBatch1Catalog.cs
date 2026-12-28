using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_ItemSkin_*</c> entry from <c>next-batch-items-itemskins-1.json</c>. Unresolved <c>PersistenceDataAsset</c> refs and absent paired entries remain <see langword="null"/>.</summary>
public sealed record ItemsItemSkinsBatch1SkinDefinition(
    string Name,
    string DataAssetPath,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    int DevelopmentAvailability,
    string ReleaseTag,
    string IdentityTag,
    ImmutableArray<string> Tags,
    ImmutableArray<string> VisualAssetPaths,
    string? PersistenceEntryName,
    string? UiMetaDataEntryName);

/// <summary>Cooked <c>DA_Persistence_ItemSkin_*</c> entry from <c>next-batch-items-itemskins-1.json</c>.</summary>
public sealed record ItemsItemSkinsBatch1PersistenceDefinition(
    string Name,
    string DataAssetPath,
    string IdentifierTag,
    int AssetId);

/// <summary>Cooked <c>DA_UIMetaData_ItemSkin_*</c> entry from <c>next-batch-items-itemskins-1.json</c>. Undecoded primary export, unresolved ref, and empty <c>Source</c> strings remain <see langword="null"/>.</summary>
public sealed record ItemsItemSkinsBatch1UiMetaDataDefinition(
    string Name,
    string DataAssetPath,
    string? UndecodedPrimaryMetaData,
    string SubExportName,
    int PersistenceDataAssetImport,
    string? PersistenceDataAssetPath,
    string IconMaterialPath,
    string DisplayNameNamespace,
    string DisplayNameKey,
    string? DisplayNameSource);

/// <summary>
/// Verified catalog of all 25 cooked assets (33 exports) in <c>next-batch-items-itemskins-1.json</c>
/// (9 <c>DA_ItemSkin_*</c>, 8 <c>DA_Persistence_ItemSkin_*</c>, 8 <c>DA_UIMetaData_ItemSkin_*</c>).
/// Undecoded primary <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports, unresolved <c>PersistenceDataAsset</c> refs, absent <c>Fulgurite</c> persistence/UI entries, and empty <c>Source</c> strings are explicitly <see langword="null"/>.
/// </summary>
public static class ItemsItemSkinsBatch1Catalog
{
    private const string WeaponStencilsNs = "/Game/Pioneer/UI/Localization/ST_WeaponStencils.ST_WeaponStencils";
    private const string OutfitVariationsNs = "/Game/Pioneer/UI/Localization/ST_Customization_OutfitVariations.ST_Customization_OutfitVariations";

    /// <summary>All 9 item skin definitions in batch 1.</summary>
    public static ImmutableArray<ItemsItemSkinsBatch1SkinDefinition> SkinEntries { get; } =
    [
        new(
            "DA_ItemSkin_Banshee",
            "/Game/Pioneer/Items/ItemSkins/Banshee/DA_ItemSkin_Banshee",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.Banshee",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.Banshee", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", "Online.Release.2.0"],
            ["/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/Banshee/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_Banshee.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_Banshee"],
            "DA_Persistence_ItemSkin_Banshee",
            "DA_UIMetaData_ItemSkin_Banshee"),
        new(
            "DA_ItemSkin_Bells",
            "/Game/Pioneer/Items/ItemSkins/Bells/DA_ItemSkin_Bells",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.Bells",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.Bells", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "Online.Release.2.0"],
            ["/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/Bells/DA_WeaponVisuals_BattleRifle_LeverAction_01_Bells.DA_WeaponVisuals_BattleRifle_LeverAction_01_Bells"],
            "DA_Persistence_ItemSkin_Bells",
            "DA_UIMetaData_ItemSkin_Bells"),
        new(
            "DA_ItemSkin_CommonBlue",
            "/Game/Pioneer/Items/ItemSkins/CommonBlue/DA_ItemSkin_CommonBlue",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.CommonBlue",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.CommonBlue", "Online.Release.2.0", "ItemSkin.SkinnableItem.AssaultRifleBurst01", "ItemSkin.SkinnableItem.AssaultRifleBullpup01", "ItemSkin.SkinnableItem.AssaultRifleHeavy01", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "ItemSkin.SkinnableItem.LMGMedium01", "ItemSkin.SkinnableItem.Pistol01", "ItemSkin.SkinnableItem.PistolHighPower01", "ItemSkin.SkinnableItem.PistolSilenced01", "ItemSkin.SkinnableItem.ShotgunPumpAction01", "ItemSkin.SkinnableItem.ShotgunSemiAuto01", "ItemSkin.SkinnableItem.SMG01", "ItemSkin.SkinnableItem.SMGLowTier01", "ItemSkin.SkinnableItem.SMGMedium01", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Skins/CommonBlue/DA_WeaponVisuals_AssaultRifle_Burst_01_CommonBlue.DA_WeaponVisuals_AssaultRifle_Burst_01_CommonBlue", "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/CommonBlue/DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonBlue.DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonBlue", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Skins/CommonBlue/DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonBlue.DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonBlue", "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/CommonBlue/DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonBlue.DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonBlue", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Skins/CommonBlue/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonBlue.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonBlue", "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Skins/CommonBlue/DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonBlue.DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonBlue", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/CommonBlue/DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonBlue.DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonBlue", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Skins/CommonBlue/DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonBlue.DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonBlue", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Skins/CommonBlue/DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonBlue.DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonBlue", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/CommonBlue/DA_WeaponVisuals_HandCannon_SingleAction_01_CommonBlue.DA_WeaponVisuals_HandCannon_SingleAction_01_CommonBlue", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/Skins/CommonBlue/DA_WeaponVisuals_LMG_Medium_01_CommonBlue.DA_WeaponVisuals_LMG_Medium_01_CommonBlue", "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/CommonBlue/DA_WeaponVisuals_Pistol_01_CommonBlue.DA_WeaponVisuals_Pistol_01_CommonBlue", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Skins/CommonBlue/DA_WeaponVisuals_Pistol_HighPower_01_CommonBlue.DA_WeaponVisuals_Pistol_HighPower_01_CommonBlue", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Skins/CommonBlue/DA_WeaponVisuals_Pistol_Silenced_01_CommonBlue.DA_WeaponVisuals_Pistol_Silenced_01_CommonBlue", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/CommonBlue/DA_WeaponVisuals_Shotgun_PumpAction_01_CommonBlue.DA_WeaponVisuals_Shotgun_PumpAction_01_CommonBlue", "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Skins/CommonBlue/DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonBlue.DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonBlue", "/Game/Pioneer/Items/Firearms/SMG_01/Skins/CommonBlue/DA_WeaponVisuals_SMG_01_CommonBlue.DA_WeaponVisuals_SMG_01_CommonBlue", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Skins/CommonBlue/DA_WeaponVisuals_SMG_LowTier_01_CommonBlue.DA_WeaponVisuals_SMG_LowTier_01_CommonBlue", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Skins/CommonBlue/DA_WeaponVisuals_SMG_Medium_01_CommonBlue.DA_WeaponVisuals_SMG_Medium_01_CommonBlue", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/CommonBlue/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonBlue.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonBlue", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonBlue/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonBlue.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonBlue"],
            "DA_Persistence_ItemSkin_CommonBlue",
            "DA_UIMetaData_ItemSkin_CommonBlue"),
        new(
            "DA_ItemSkin_CommonGreen",
            "/Game/Pioneer/Items/ItemSkins/CommonGreen/DA_ItemSkin_CommonGreen",
            -7,
            null,
            2,
            "Online.Release.2.6",
            "ItemSkin.Identity.CommonGreen",
            ["ItemSkin.Identity.CommonGreen", "ItemSkin.ItemType.Skin", "Online.Release.2.6", "ItemSkin.SkinnableItem.AssaultRifleBurst01", "ItemSkin.SkinnableItem.AssaultRifleBullpup01", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "ItemSkin.SkinnableItem.LMGMedium01", "ItemSkin.SkinnableItem.Pistol01", "ItemSkin.SkinnableItem.PistolHighPower01", "ItemSkin.SkinnableItem.PistolSilenced01", "ItemSkin.SkinnableItem.ShotgunPumpAction01", "ItemSkin.SkinnableItem.ShotgunSemiAuto01", "ItemSkin.SkinnableItem.SMG01", "ItemSkin.SkinnableItem.SMGLowTier01", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", "ItemSkin.SkinnableItem.SMGMedium01", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Skins/CommonGreen/DA_WeaponVisuals_AssaultRifle_Burst_01_CommonGreen.DA_WeaponVisuals_AssaultRifle_Burst_01_CommonGreen", "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/CommonGreen/DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonGreen.DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonGreen", "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/CommonGreen/DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonGreen.DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonGreen", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Skins/CommonGreen/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonGreen.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonGreen", "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Skins/CommonGreen/DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonGreen.DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonGreen", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/CommonGreen/DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonGreen.DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonGreen", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/CommonGreen/DA_WeaponVisuals_HandCannon_SingleAction_01_CommonGreen.DA_WeaponVisuals_HandCannon_SingleAction_01_CommonGreen", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/Skins/CommonGreen/DA_WeaponVisuals_LMG_Medium_01_CommonGreen.DA_WeaponVisuals_LMG_Medium_01_CommonGreen", "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/CommonGreen/DA_WeaponVisuals_Pistol_01_CommonGreen.DA_WeaponVisuals_Pistol_01_CommonGreen", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Skins/CommonGreen/DA_WeaponVisuals_Pistol_HighPower_01_CommonGreen.DA_WeaponVisuals_Pistol_HighPower_01_CommonGreen", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Skins/CommonGreen/DA_WeaponVisuals_Pistol_Silenced_01_CommonGreen.DA_WeaponVisuals_Pistol_Silenced_01_CommonGreen", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/CommonGreen/DA_WeaponVisuals_Shotgun_PumpAction_01_CommonGreen.DA_WeaponVisuals_Shotgun_PumpAction_01_CommonGreen", "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Skins/CommonGreen/DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonGreen.DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonGreen", "/Game/Pioneer/Items/Firearms/SMG_01/Skins/CommonGreen/DA_WeaponVisuals_SMG_01_CommonGreen.DA_WeaponVisuals_SMG_01_CommonGreen", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Skins/CommonGreen/DA_WeaponVisuals_SMG_LowTier_01_CommonGreen.DA_WeaponVisuals_SMG_LowTier_01_CommonGreen", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/CommonGreen/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonGreen.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonGreen", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Skins/CommonGreen/DA_WeaponVisuals_SMG_Medium_01_CommonGreen.DA_WeaponVisuals_SMG_Medium_01_CommonGreen", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Skins/CommonGreen/DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonGreen.DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonGreen", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Skins/CommonGreen/DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonGreen.DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonGreen", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonGreen/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonGreen.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonGreen"],
            "DA_Persistence_ItemSkin_CommonGreen",
            "DA_UIMetaData_ItemSkin_CommonGreen"),
        new(
            "DA_ItemSkin_CommonRed",
            "/Game/Pioneer/Items/ItemSkins/CommonRed/DA_ItemSkin_CommonRed",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.CommonRed",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.CommonRed", "Online.Release.2.0", "ItemSkin.SkinnableItem.AssaultRifleBurst01", "ItemSkin.SkinnableItem.AssaultRifleBullpup01", "ItemSkin.SkinnableItem.AssaultRifleHeavy01", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "ItemSkin.SkinnableItem.LMGMedium01", "ItemSkin.SkinnableItem.Pistol01", "ItemSkin.SkinnableItem.PistolHighPower01", "ItemSkin.SkinnableItem.PistolSilenced01", "ItemSkin.SkinnableItem.ShotgunPumpAction01", "ItemSkin.SkinnableItem.ShotgunSemiAuto01", "ItemSkin.SkinnableItem.SMG01", "ItemSkin.SkinnableItem.SMGLowTier01", "ItemSkin.SkinnableItem.SMGMedium01", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Skins/CommonRed/DA_WeaponVisuals_AssaultRifle_Burst_01_CommonRed.DA_WeaponVisuals_AssaultRifle_Burst_01_CommonRed", "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/CommonRed/DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonRed.DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonRed", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Skins/CommonRed/DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonRed.DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonRed", "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/CommonRed/DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonRed.DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonRed", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Skins/CommonRed/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonRed.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonRed", "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Skins/CommonRed/DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonRed.DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonRed", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/CommonRed/DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonRed.DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonRed", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Skins/CommonRed/DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonRed.DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonRed", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Skins/CommonRed/DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonRed.DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonRed", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/CommonRed/DA_WeaponVisuals_HandCannon_SingleAction_01_CommonRed.DA_WeaponVisuals_HandCannon_SingleAction_01_CommonRed", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/Skins/CommonRed/DA_WeaponVisuals_LMG_Medium_01_CommonRed.DA_WeaponVisuals_LMG_Medium_01_CommonRed", "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/CommonRed/DA_WeaponVisuals_Pistol_01_CommonRed.DA_WeaponVisuals_Pistol_01_CommonRed", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Skins/CommonRed/DA_WeaponVisuals_Pistol_HighPower_01_CommonRed.DA_WeaponVisuals_Pistol_HighPower_01_CommonRed", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Skins/CommonRed/DA_WeaponVisuals_Pistol_Silenced_01_CommonRed.DA_WeaponVisuals_Pistol_Silenced_01_CommonRed", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/CommonRed/DA_WeaponVisuals_Shotgun_PumpAction_01_CommonRed.DA_WeaponVisuals_Shotgun_PumpAction_01_CommonRed", "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Skins/CommonRed/DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonRed.DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonRed", "/Game/Pioneer/Items/Firearms/SMG_01/Skins/CommonRed/DA_WeaponVisuals_SMG_01_CommonRed.DA_WeaponVisuals_SMG_01_CommonRed", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Skins/CommonRed/DA_WeaponVisuals_SMG_LowTier_01_CommonRed.DA_WeaponVisuals_SMG_LowTier_01_CommonRed", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Skins/CommonRed/DA_WeaponVisuals_SMG_Medium_01_CommonRed.DA_WeaponVisuals_SMG_Medium_01_CommonRed", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/CommonRed/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonRed.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonRed", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonRed/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonRed.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonRed"],
            "DA_Persistence_ItemSkin_CommonRed",
            "DA_UIMetaData_ItemSkin_CommonRed"),
        new(
            "DA_ItemSkin_CommonYellow",
            "/Game/Pioneer/Items/ItemSkins/CommonYellow/DA_ItemSkin_CommonYellow",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.CommonYellow",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.CommonYellow", "Online.Release.2.0", "ItemSkin.SkinnableItem.AssaultRifleBurst01", "ItemSkin.SkinnableItem.AssaultRifleBullpup01", "ItemSkin.SkinnableItem.AssaultRifleHeavy01", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "ItemSkin.SkinnableItem.BattleRifleSemiAutoLight01", "ItemSkin.SkinnableItem.HandCannonDoubleActionSnubnose01", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "ItemSkin.SkinnableItem.LMGMedium01", "ItemSkin.SkinnableItem.Pistol01", "ItemSkin.SkinnableItem.PistolHighPower01", "ItemSkin.SkinnableItem.PistolSilenced01", "ItemSkin.SkinnableItem.ShotgunPumpAction01", "ItemSkin.SkinnableItem.ShotgunSemiAuto01", "ItemSkin.SkinnableItem.SMG01", "ItemSkin.SkinnableItem.SMGLowTier01", "ItemSkin.SkinnableItem.SMGMedium01", "ItemSkin.SkinnableItem.SniperRifleBoltActionMedium01", "ItemSkin.SkinnableItem.LauncherAntiArcMedium01"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_Burst_01/Skins/CommonYellow/DA_WeaponVisuals_AssaultRifle_Burst_01_CommonYellow.DA_WeaponVisuals_AssaultRifle_Burst_01_CommonYellow", "/Game/Pioneer/Items/Firearms/AssaultRifle_Bullpup_01/Skins/CommonYellow/DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonYellow.DA_WeaponVisuals_AssaultRifle_Bullpup_01_CommonYellow", "/Game/Pioneer/Items/Firearms/AssaultRifle_Heavy_01/Skins/CommonYellow/DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonYellow.DA_WeaponVisuals_AssaultRifle_Heavy_01_CommonYellow", "/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/CommonYellow/DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonYellow.DA_WeaponVisuals_AssaultRifle_LowTier_01_CommonYellow", "/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Skins/CommonYellow/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonYellow.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_CommonYellow", "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Skins/CommonYellow/DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonYellow.DA_WeaponVisuals_BattleRifle_BreachAction_01_CommonYellow", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/CommonYellow/DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonYellow.DA_WeaponVisuals_BattleRifle_LeverAction_01_CommonYellow", "/Game/Pioneer/Items/Firearms/BattleRifle_SemiAuto_Light_01/Skins/CommonYellow/DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonYellow.DA_WeaponVisuals_BattleRifle_SemiAuto_Light_01_CommonYellow", "/Game/Pioneer/Items/Firearms/HandCannon_DoubleAction_Snubnose_01/Skins/CommonYellow/DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonYellow.DA_WeaponVisuals_HandCannon_DoubleAction_Snubnose_01_CommonYellow", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/CommonYellow/DA_WeaponVisuals_HandCannon_SingleAction_01_CommonYellow.DA_WeaponVisuals_HandCannon_SingleAction_01_CommonYellow", "/Game/Pioneer/Items/Firearms/LMG_Medium_01/Skins/CommonYellow/DA_WeaponVisuals_LMG_Medium_01_CommonYellow.DA_WeaponVisuals_LMG_Medium_01_CommonYellow", "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/CommonYellow/DA_WeaponVisuals_Pistol_01_CommonYellow.DA_WeaponVisuals_Pistol_01_CommonYellow", "/Game/Pioneer/Items/Firearms/Pistol_HighPower_01/Skins/CommonYellow/DA_WeaponVisuals_Pistol_HighPower_01_CommonYellow.DA_WeaponVisuals_Pistol_HighPower_01_CommonYellow", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Skins/CommonYellow/DA_WeaponVisuals_Pistol_Silenced_01_CommonYellow.DA_WeaponVisuals_Pistol_Silenced_01_CommonYellow", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/CommonYellow/DA_WeaponVisuals_Shotgun_PumpAction_01_CommonYellow.DA_WeaponVisuals_Shotgun_PumpAction_01_CommonYellow", "/Game/Pioneer/Items/Firearms/Shotgun_SemiAuto_01/Skins/CommonYellow/DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonYellow.DA_WeaponVisuals_Shotgun_SemiAuto_01_CommonYellow", "/Game/Pioneer/Items/Firearms/SMG_01/Skins/CommonYellow/DA_WeaponVisuals_SMG_01_CommonYellow.DA_WeaponVisuals_SMG_01_CommonYellow", "/Game/Pioneer/Items/Firearms/SMG_LowTier_01/Skins/CommonYellow/DA_WeaponVisuals_SMG_LowTier_01_CommonYellow.DA_WeaponVisuals_SMG_LowTier_01_CommonYellow", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Skins/CommonYellow/DA_WeaponVisuals_SMG_Medium_01_CommonYellow.DA_WeaponVisuals_SMG_Medium_01_CommonYellow", "/Game/Pioneer/Items/Firearms/SniperRifle_BoltAction_Medium_01/Skins/CommonYellow/DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonYellow.DA_WeaponVisuals_SniperRifle_BoltAction_Medium_01_CommonYellow", "/Game/Pioneer/Items/Launchers/Launcher_AntiArc_Medium_01/Skins/CommonYellow/DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonYellow.DA_WeaponVisuals_Launcher_AntiArc_Medium_01_CommonYellow"],
            "DA_Persistence_ItemSkin_CommonYellow",
            "DA_UIMetaData_ItemSkin_CommonYellow"),
        new(
            "DA_ItemSkin_Corto",
            "/Game/Pioneer/Items/ItemSkins/Corto/DA_ItemSkin_Corto",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.Corto",
            ["Online.Release.2.0", "ItemSkin.ItemType.Skin", "ItemSkin.SkinnableItem.AssaultRifleLowTier01", "ItemSkin.SkinnableItem.HandCannonSingleAction01", "ItemSkin.SkinnableItem.ShotgunPumpAction01", "ItemSkin.Identity.Corto"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_LowTier_01/Skins/Corto/DA_WeaponVisuals_AssaultRifle_LowTier_01_Corto.DA_WeaponVisuals_AssaultRifle_LowTier_01_Corto", "/Game/Pioneer/Items/Firearms/HandCannon_SingleAction_01/Skins/Corto/DA_WeaponVisuals_HandCannon_SingleAction_01_Corto.DA_WeaponVisuals_HandCannon_SingleAction_01_Corto", "/Game/Pioneer/Items/Firearms/Shotgun_PumpAction_01/Skins/Corto/DA_WeaponVisuals_Shotgun_PumpAction_01_Corto.DA_WeaponVisuals_Shotgun_PumpAction_01_Corto"],
            "DA_Persistence_ItemSkin_Corto",
            "DA_UIMetaData_ItemSkin_Corto"),
        new(
            "DA_ItemSkin_DustStrokeCamo",
            "/Game/Pioneer/Items/ItemSkins/DustStrokeCamo/DA_ItemSkin_DustStrokeCamo",
            -7,
            null,
            2,
            "Online.Release.2.0",
            "ItemSkin.Identity.DustStrokeCamo",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.DustStrokeCamo", "Online.Release.2.0", "ItemSkin.SkinnableItem.AssaultRiflePneumatic01", "ItemSkin.SkinnableItem.BattleRifleBreachAction01", "ItemSkin.SkinnableItem.BattleRifleLeverAction01", "ItemSkin.SkinnableItem.Pistol01", "ItemSkin.SkinnableItem.PistolSilenced01", "ItemSkin.SkinnableItem.SMGMedium01"],
            ["/Game/Pioneer/Items/Firearms/AssaultRifle_Pneumatic_01/Skins/DustStrokeCamo/DA_WeaponVisuals_AssaultRifle_Pneumatic_01_DustStrokeCamo.DA_WeaponVisuals_AssaultRifle_Pneumatic_01_DustStrokeCamo", "/Game/Pioneer/Items/Firearms/BattleRifle_BreachAction_01/Skins/DustStrokeCamo/DA_WeaponVisuals_BattleRifle_BreachAction_01_DustStrokeCamo.DA_WeaponVisuals_BattleRifle_BreachAction_01_DustStrokeCamo", "/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/DustStrokeCamo/DA_WeaponVisuals_BattleRifle_LeverAction_01_DustStrokeCamo.DA_WeaponVisuals_BattleRifle_LeverAction_01_DustStrokeCamo", "/Game/Pioneer/Items/Firearms/Pistol_01/Skins/DustStrokeCamo/DA_WeaponVisuals_Pistol_01_DustStrokeCamo.DA_WeaponVisuals_Pistol_01_DustStrokeCamo", "/Game/Pioneer/Items/Firearms/Pistol_Silenced_01/Skins/DustStrokeCamo/DA_WeaponVisuals_Pistol_Silenced_01_DustStrokeCamo.DA_WeaponVisuals_Pistol_Silenced_01_DustStrokeCamo", "/Game/Pioneer/Items/Firearms/SMG_Medium_01/Skins/DustStrokeCamo/DA_WeaponVisuals_SMG_Medium_01_DustStrokeCamo.DA_WeaponVisuals_SMG_Medium_01_DustStrokeCamo"],
            "DA_Persistence_ItemSkin_DustStrokeCamo",
            "DA_UIMetaData_ItemSkin_DustStrokeCamo"),
        new(
            "DA_ItemSkin_Fulgurite",
            "/Game/Pioneer/Items/ItemSkins/Fulgurite/DA_ItemSkin_Fulgurite",
            -7,
            null,
            2,
            "Online.Release.2.9",
            "ItemSkin.Identity.Fulgurite",
            ["ItemSkin.ItemType.Skin", "ItemSkin.Identity.Fulgurite", "Online.Release.2.9", "ItemSkin.SkinnableItem.BattleRifleLeverAction01"],
            ["/Game/Pioneer/Items/Firearms/BattleRifle_LeverAction_01/Skins/Fulgurite/DA_WeaponVisuals_BattleRifle_LeverAction_01_Fulgurite.DA_WeaponVisuals_BattleRifle_LeverAction_01_Fulgurite"],
            null,
            null),
    ];

    /// <summary>All 8 item skin persistence identifier definitions in batch 1.</summary>
    public static ImmutableArray<ItemsItemSkinsBatch1PersistenceDefinition> PersistenceEntries { get; } =
    [
        new("DA_Persistence_ItemSkin_Banshee", "/Game/Pioneer/Items/ItemSkins/Banshee/DA_Persistence_ItemSkin_Banshee", "Online.Item.ItemSkin.Banshee", -1488022955),
        new("DA_Persistence_ItemSkin_Bells", "/Game/Pioneer/Items/ItemSkins/Bells/DA_Persistence_ItemSkin_Bells", "Online.Item.ItemSkin.Bells", 1133659467),
        new("DA_Persistence_ItemSkin_CommonBlue", "/Game/Pioneer/Items/ItemSkins/CommonBlue/DA_Persistence_ItemSkin_CommonBlue", "Online.Item.ItemSkin.CommonBlue", 763561997),
        new("DA_Persistence_ItemSkin_CommonGreen", "/Game/Pioneer/Items/ItemSkins/CommonGreen/DA_Persistence_ItemSkin_CommonGreen", "Online.Item.ItemSkin.CommonGreen", -318102472),
        new("DA_Persistence_ItemSkin_CommonRed", "/Game/Pioneer/Items/ItemSkins/CommonRed/DA_Persistence_ItemSkin_CommonRed", "Online.Item.ItemSkin.CommonRed", -1878378455),
        new("DA_Persistence_ItemSkin_CommonYellow", "/Game/Pioneer/Items/ItemSkins/CommonYellow/DA_Persistence_ItemSkin_CommonYellow", "Online.Item.ItemSkin.CommonYellow", 1642478286),
        new("DA_Persistence_ItemSkin_Corto", "/Game/Pioneer/Items/ItemSkins/Corto/DA_Persistence_ItemSkin_Corto", "Online.Item.ItemSkin.Corto01", -1647256886),
        new("DA_Persistence_ItemSkin_DustStrokeCamo", "/Game/Pioneer/Items/ItemSkins/DustStrokeCamo/DA_Persistence_ItemSkin_DustStrokeCamo", "Online.Item.ItemSkin.DustStrokeCamo", -1599427903),
    ];

    /// <summary>All 8 item skin UI metadata definitions in batch 1.</summary>
    public static ImmutableArray<ItemsItemSkinsBatch1UiMetaDataDefinition> UiMetaDataEntries { get; } =
    [
        new("DA_UIMetaData_ItemSkin_Banshee", "/Game/Pioneer/Items/ItemSkins/Banshee/DA_UIMetaData_ItemSkin_Banshee", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/Banshee/MI_Banshee_Icon.MI_Banshee_Icon", OutfitVariationsNs, "ID_OUTFITVARIATION_EMPYREAN", null),
        new("DA_UIMetaData_ItemSkin_Bells", "/Game/Pioneer/Items/ItemSkins/Bells/DA_UIMetaData_ItemSkin_Bells", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/Bells/MI_Bells_Icon.MI_Bells_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_FURCOVEREDSWIRL", null),
        new("DA_UIMetaData_ItemSkin_CommonBlue", "/Game/Pioneer/Items/ItemSkins/CommonBlue/DA_UIMetaData_ItemSkin_CommonBlue", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/CommonBlue/MI_CommonBlue_Icon.MI_CommonBlue_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_COMMON_BLUE", null),
        new("DA_UIMetaData_ItemSkin_CommonGreen", "/Game/Pioneer/Items/ItemSkins/CommonGreen/DA_UIMetaData_ItemSkin_CommonGreen", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/CommonGreen/MI_CommonGreen_Icon.MI_CommonGreen_Icon", OutfitVariationsNs, "ID_OUTFITVARIATION_GOLDENOLIVE", null),
        new("DA_UIMetaData_ItemSkin_CommonRed", "/Game/Pioneer/Items/ItemSkins/CommonRed/DA_UIMetaData_ItemSkin_CommonRed", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/CommonRed/MI_CommonRed_Icon.MI_CommonRed_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_RED", null),
        new("DA_UIMetaData_ItemSkin_CommonYellow", "/Game/Pioneer/Items/ItemSkins/CommonYellow/DA_UIMetaData_ItemSkin_CommonYellow", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/CommonYellow/MI_CommonYellow_Icon.MI_CommonYellow_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_COMMON_COMMON_YELLOW", null),
        new("DA_UIMetaData_ItemSkin_Corto", "/Game/Pioneer/Items/ItemSkins/Corto/DA_UIMetaData_ItemSkin_Corto", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/Corto/MI_Corto_Icon.MI_Corto_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_CORTO", null),
        new("DA_UIMetaData_ItemSkin_DustStrokeCamo", "/Game/Pioneer/Items/ItemSkins/DustStrokeCamo/DA_UIMetaData_ItemSkin_DustStrokeCamo", null, "UIItemSkinMetaDataItem_0", -8, null, "/Game/Pioneer/Items/ItemSkins/DustStrokeCamo/MI_DustStrokeCamo_Icon.MI_DustStrokeCamo_Icon", WeaponStencilsNs, "ID_CUSTOMIZATION_STENCIL_DUST_STROKE_CAMO", null),
    ];
}
