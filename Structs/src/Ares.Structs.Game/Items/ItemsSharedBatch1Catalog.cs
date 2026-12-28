using System.Collections.Immutable;

namespace Ares.Structs.Game.Items;

/// <summary>
/// Package-level metadata for an extracted asset under <c>/Game/Pioneer/Items/Shared/</c> (batch 1).
/// </summary>
public sealed record ItemsSharedBatch1PackageEntry(
    string Name,
    string DataAssetPackage,
    int ExportCount,
    int CompleteExportCount,
    int ErrorExportCount,
    int PrimarySerialSize,
    string? SchemaError);

/// <summary>
/// Decoded animation container asset (<c>DA_Animation_Container_*</c>).
/// Unresolved import refs (<c>BasePose</c>, <c>PrimaryUseAnimations</c>, <c>SecondaryUseAnimations</c>) remain <c>null</c>.
/// </summary>
public sealed record ItemsSharedBatch1AnimationContainerEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string AnimationTagName,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    float RightHandItemSize,
    bool HasPrimaryUseAnimations,
    bool HasSecondaryUseAnimations,
    string? BasePoseRef,
    string? PrimaryUseAnimationsRef,
    string? SecondaryUseAnimationsRef);

/// <summary>
/// Decoded string table reference for shared item metadata. Empty <c>Source</c> strings remain <c>null</c>.
/// </summary>
public sealed record ItemsSharedBatch1StringRef(
    string Namespace,
    string Key,
    string? Source);

/// <summary>
/// Persistence asset entry (<c>DA_Persistence_*</c>) extracted from <c>/Game/Pioneer/Items/Shared/</c>.
/// </summary>
public sealed record ItemsSharedBatch1PersistenceEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// UI metadata export (<c>UIGameplayItemMetaDataItem_*</c>) extracted from <c>/Game/Pioneer/Items/Shared/</c>.
/// Outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> payloads, empty <c>Source</c> strings, absent fields,
/// and unresolved <c>PersistenceDataAsset</c> import refs remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsSharedBatch1UiMetaDataEntry(
    string Name,
    string DataAssetPackage,
    string? OuterMetaDataAssetProperties,
    string ExportName,
    int SerialSize,
    string? PersistenceDataAssetRef,
    ItemsSharedBatch1StringRef ItemName,
    ItemsSharedBatch1StringRef? Description,
    int? QualityLevel,
    ImmutableArray<string> DisplayTags,
    string IconPath,
    string BigIconPath);

/// <summary>
/// Audio surface mapping entry from a melee hit effect data asset.
/// </summary>
public sealed record ItemsSharedBatch1SurfaceAudioEntry(
    string SurfaceType,
    string SoundPath);

/// <summary>
/// Melee hit effect data asset (<c>DA_BasicMeleeWeapon_Hit</c>, <c>DA_WeaponBash_Hit_Rifle</c>).
/// Undecoded Niagara surface mapping property bags and unresolved override <c>DefaultSound</c> refs remain <c>null</c>.
/// </summary>
public sealed record ItemsSharedBatch1HitEffectEntry(
    string Name,
    string DataAssetPackage,
    int SerialSize,
    bool AttachToComponent,
    float NormalOffset,
    float FadeOutTime,
    string DefaultSoundPath,
    int NiagaraSurfaceMappingCount,
    string? NiagaraSurfaceMappingsDecoded,
    ImmutableArray<ItemsSharedBatch1SurfaceAudioEntry> AudioSurfaceMappings,
    string? OverrideTagAutoDescription,
    string? OverrideDefaultSoundRef);

/// <summary>
/// Verified catalog of all 18 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Items/Shared/</c> (batch 1).
/// Covers all 20 exports (18 <c>complete</c>, 2 undecoded outer <c>/Script/EmbarkUI.UIMetaDataAsset</c> errors left <c>null</c>).
/// Zero guessed constants. Remaining unextracted count in <c>/Game/Pioneer/Items/Shared/</c>: <c>0</c>.
/// </summary>
public static class ItemsSharedBatch1Catalog
{
    public const int PackageCount = 18;
    public const int ExportCount = 20;
    public const int CompleteExportCount = 18;
    public const int ErrorExportCount = 2;
    public const int RemainingUnextractedCount = 0;

    public static ImmutableArray<ItemsSharedBatch1PackageEntry> Packages { get; } =
        ImmutableArray.Create<ItemsSharedBatch1PackageEntry>(
            new("DA_Animation_Container_Bandage_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Bandage_01", 1, 1, 0, 44, null),
            new("DA_Animation_Container_Binoculars_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Binoculars_01", 1, 1, 0, 40, null),
            new("DA_Animation_Container_Defib_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Defib_01", 1, 1, 0, 42, null),
            new("DA_Animation_Container_SonicLure_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_SonicLure_01", 1, 1, 0, 35, null),
            new("DA_Animation_Gadget_Bandage_Primary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_Bandage_Primary", 1, 1, 0, 20, null),
            new("DA_Animation_Gadget_Binocular_Secondary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_Binocular_Secondary", 1, 1, 0, 45, null),
            new("DA_Animation_Gadget_Deployable_GenericGeploy", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_Deployable_GenericGeploy", 1, 1, 0, 47, null),
            new("DA_Animation_Gadget_MetalDetector_Primary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_MetalDetector_Primary", 1, 1, 0, 41, null),
            new("DA_Animation_Gadget_RubberDuck_Secondary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_RubberDuck_Secondary", 1, 1, 0, 23, null),
            new("DA_Animation_Gadget_SimpleFood_Secondary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_SimpleFood_Secondary", 1, 1, 0, 20, null),
            new("DA_Animation_Gadget_Spray_Primary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_Spray_Primary", 1, 1, 0, 12, null),
            new("DA_Animation_Gadget_Spray_Secondary", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Gadget_Spray_Secondary", 1, 1, 0, 39, null),
            new("DA_Persistence_Salvage_BrokenTransmitter", "/Game/Pioneer/Items/Shared/BrokenTransmitter/DA_Persistence_Salvage_BrokenTransmitter", 1, 1, 0, 24, null),
            new("DA_UIMetaData_Salvage_BrokenTransmitter", "/Game/Pioneer/Items/Shared/BrokenTransmitter/DA_UIMetaData_Salvage_BrokenTransmitter", 2, 1, 1, 189, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"),
            new("DA_BasicMeleeWeapon_Hit", "/Game/Pioneer/Items/Shared/Effects/DA_BasicMeleeWeapon_Hit", 1, 1, 0, 1290, null),
            new("DA_WeaponBash_Hit_Rifle", "/Game/Pioneer/Items/Shared/Effects/DA_WeaponBash_Hit_Rifle", 1, 1, 0, 1228, null),
            new("DA_Persistence_HealthCloud", "/Game/Pioneer/Items/Shared/HealthCloud/DA_Persistence_HealthCloud", 1, 1, 0, 24, null),
            new("DA_UIMetaData_HealthCloud", "/Game/Pioneer/Items/Shared/HealthCloud/DA_UIMetaData_HealthCloud", 2, 1, 1, 128, "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset"));

    public static ImmutableArray<ItemsSharedBatch1AnimationContainerEntry> AnimationContainers { get; } =
        ImmutableArray.Create<ItemsSharedBatch1AnimationContainerEntry>(
            new("DA_Animation_Container_Bandage_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Bandage_01", 44, "Animation.Item.Gadget.Handheld.Bandage", 1, 1, 3f, true, true, null, null, null),
            new("DA_Animation_Container_Binoculars_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Binoculars_01", 40, "Animation.Item.Gadget.Handheld.Binoculars", 1, 3, 5.42f, false, true, null, null, null),
            new("DA_Animation_Container_Defib_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_Defib_01", 42, "Animation.Item.Gadget.Handheld.Defibrillator", 1, 1, 1.6666669845581057f, true, false, null, null, null),
            new("DA_Animation_Container_SonicLure_01", "/Game/Pioneer/Items/Shared/Animation/DA_Animation_Container_SonicLure_01", 35, "Animation.Item.Gadget.Handheld.SonicLure", 1, 3, 0f, true, false, null, null, null));

    public static ImmutableArray<string> GadgetAnimationAssetNames { get; } =
        ImmutableArray.Create("DA_Animation_Gadget_Bandage_Primary", "DA_Animation_Gadget_Binocular_Secondary", "DA_Animation_Gadget_Deployable_GenericGeploy", "DA_Animation_Gadget_MetalDetector_Primary", "DA_Animation_Gadget_RubberDuck_Secondary", "DA_Animation_Gadget_SimpleFood_Secondary", "DA_Animation_Gadget_Spray_Primary", "DA_Animation_Gadget_Spray_Secondary");

    public static ImmutableArray<ItemsSharedBatch1PersistenceEntry> PersistenceAssets { get; } =
        ImmutableArray.Create(
            new ItemsSharedBatch1PersistenceEntry("DA_Persistence_Salvage_BrokenTransmitter", "/Game/Pioneer/Items/Shared/BrokenTransmitter/DA_Persistence_Salvage_BrokenTransmitter", 24, "Online.Item.Salvage.BrokenTransmitter", 85698488),
            new ItemsSharedBatch1PersistenceEntry("DA_Persistence_HealthCloud", "/Game/Pioneer/Items/Shared/HealthCloud/DA_Persistence_HealthCloud", 24, "Online.Item.Gadget.Throwable.HealthCloud", -1662947648));

    public static ImmutableArray<ItemsSharedBatch1UiMetaDataEntry> UiMetaDataAssets { get; } =
        ImmutableArray.Create(
            new ItemsSharedBatch1UiMetaDataEntry("DA_UIMetaData_Salvage_BrokenTransmitter", "/Game/Pioneer/Items/Shared/BrokenTransmitter/DA_UIMetaData_Salvage_BrokenTransmitter", null, "UIGameplayItemMetaDataItem_0", 189, null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Salvage.ST_ItemNames_Salvage", "ID_ITEMNAMES_SALVAGE_BROKEN_TRANSMITTER", null), new("/Game/Pioneer/UI/Localization/ST_ItemDescriptions_Salvage.ST_ItemDescriptions_Salvage", "ID_ITEMDESCRIPTIONS_SALVAGE_BROKEN_TRANSMITTER", null), null, ImmutableArray.Create("UI.ItemClassification.Category.CraftingMaterial.Recyclable"), "/Game/Pioneer/Items/Shared/BrokenTransmitter/T_UI_Icon_TransmitterBroken.T_UI_Icon_TransmitterBroken", "/Game/Pioneer/Items/Shared/BrokenTransmitter/T_UI_Icon_TransmitterBroken.T_UI_Icon_TransmitterBroken"),
            new ItemsSharedBatch1UiMetaDataEntry("DA_UIMetaData_HealthCloud", "/Game/Pioneer/Items/Shared/HealthCloud/DA_UIMetaData_HealthCloud", null, "UIGameplayItemMetaDataItem_3", 128, null, new("/Game/Pioneer/UI/Localization/ST_ItemNames_Augments_Effects.ST_ItemNames_Augments_Effects", "ID_ITEMNAMES_AUGMENTEFFECT_REVIVALTOPUP", null), null, 2, ImmutableArray.Create("UI.ItemClassification.Category.Utility.Grenade"), "/Game/Pioneer/Core/UI/UI_Elements/Icons/default_icon.default_icon", "/Game/Pioneer/Core/UI/UI_Elements/Icons/default_icon.default_icon"));

    public static ImmutableArray<ItemsSharedBatch1HitEffectEntry> HitEffects { get; } =
        ImmutableArray.Create(
            new ItemsSharedBatch1HitEffectEntry(
                "DA_BasicMeleeWeapon_Hit",
                "/Game/Pioneer/Items/Shared/Effects/DA_BasicMeleeWeapon_Hit",
                1290,
                true,
                15f,
                2f,
                "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Stone.Impact_RaiderTool_Stone",
                3,
                null,
                ImmutableArray.Create<ItemsSharedBatch1SurfaceAudioEntry>(
                    new("SurfaceType14", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_MetalSolid.Impact_RaiderTool_MetalSolid"),
                    new("SurfaceType6", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Metal.Impact_RaiderTool_Metal"),
                    new("SurfaceType15", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_MetalThin.Impact_RaiderTool_MetalThin"),
                    new("SurfaceType24", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Vegetation.Impact_RaiderTool_Vegetation"),
                    new("SurfaceType22", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Vegetation.Impact_RaiderTool_Vegetation"),
                    new("SurfaceType11", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Wood.Impact_RaiderTool_Wood"),
                    new("SurfaceType9", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Water.Impact_RaiderTool_Water"),
                    new("SurfaceType16", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_MetalSolid.Impact_RaiderTool_MetalSolid"),
                    new("SurfaceType7", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Glass.Impact_RaiderTool_Glass"),
                    new("SurfaceType28", "/Game/Pioneer/Audio/Weapons/Melee/ImpactDamageMelee/DamageIndicatorMelee_Impact_PlayerBody.DamageIndicatorMelee_Impact_PlayerBody"),
                    new("SurfaceType29", "/Game/Pioneer/Audio/Weapons/Melee/ImpactDamageMelee/DamageIndicatorMelee_Impact_PlayerBody.DamageIndicatorMelee_Impact_PlayerBody"),
                    new("SurfaceType30", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_TreeTrunk.Impact_RaiderTool_TreeTrunk"),
                    new("SurfaceType1", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Stone.Impact_RaiderTool_Stone"),
                    new("SurfaceType25", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Concrete.Impact_RaiderTool_Concrete"),
                    new("SurfaceType26", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Stone.Impact_RaiderTool_Stone"),
                    new("SurfaceType32", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_RoofTile.Impact_RaiderTool_RoofTile"),
                    new("SurfaceType27", "/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_ChainlinkFence.BulletImpact_ChainlinkFence"),
                    new("SurfaceType36", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Vegetation.Impact_RaiderTool_Vegetation"),
                    new("SurfaceType35", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Plaster.Impact_RaiderTool_Plaster"),
                    new("SurfaceType33", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Wood.Impact_RaiderTool_Wood"),
                    new("SurfaceType2", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_DirtSand.Impact_RaiderTool_DirtSand"),
                    new("SurfaceType21", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_DirtSand.Impact_RaiderTool_DirtSand"),
                    new("SurfaceType12", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Gravel.Impact_RaiderTool_Gravel"),
                    new("SurfaceType5", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Gravel.Impact_RaiderTool_Gravel"),
                    new("SurfaceType18", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Gravel.Impact_RaiderTool_Gravel"),
                    new("SurfaceType19", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Gravel.Impact_RaiderTool_Gravel"),
                    new("SurfaceType20", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Gravel.Impact_RaiderTool_Gravel"),
                    new("SurfaceType17", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Grass.Impact_RaiderTool_Grass"),
                    new("SurfaceType23", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_DirtSand.Impact_RaiderTool_DirtSand"),
                    new("SurfaceType31", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Vegetation.Impact_RaiderTool_Vegetation"),
                    new("SurfaceType4", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Grass.Impact_RaiderTool_Grass"),
                    new("SurfaceType10", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Snow.Impact_RaiderTool_Snow"),
                    new("SurfaceType8", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Plastic.Impact_RaiderTool_Plastic"),
                    new("SurfaceType3", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_DirtSand.Impact_RaiderTool_DirtSand"),
                    new("SurfaceType37", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Glass.Impact_RaiderTool_Glass"),
                    new("SurfaceType38", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Ice.Impact_RaiderTool_Ice"),
                    new("SurfaceType13", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Core.Impact_RaiderTool_Core")),
                " ANY( Audio.MeshInfo.Piano )",
                null),
            new ItemsSharedBatch1HitEffectEntry(
                "DA_WeaponBash_Hit_Rifle",
                "/Game/Pioneer/Items/Shared/Effects/DA_WeaponBash_Hit_Rifle",
                1228,
                true,
                15f,
                2f,
                "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Concrete.Impact_WeaponBash_Rifle_Concrete",
                2,
                null,
                ImmutableArray.Create<ItemsSharedBatch1SurfaceAudioEntry>(
                    new("SurfaceType14", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_MetalSolid.Impact_WeaponBash_Rifle_MetalSolid"),
                    new("SurfaceType6", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Metal.Impact_WeaponBash_Rifle_Metal"),
                    new("SurfaceType15", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_MetalThin.Impact_WeaponBash_Rifle_MetalThin"),
                    new("SurfaceType24", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Vegetation.Impact_WeaponBash_Rifle_Vegetation"),
                    new("SurfaceType22", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Vegetation.Impact_WeaponBash_Rifle_Vegetation"),
                    new("SurfaceType11", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Wood.Impact_WeaponBash_Rifle_Wood"),
                    new("SurfaceType9", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_RaiderTool/Impact_RaiderTool_Water.Impact_RaiderTool_Water"),
                    new("SurfaceType16", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_MetalSolid.Impact_WeaponBash_Rifle_MetalSolid"),
                    new("SurfaceType7", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Glass.Impact_WeaponBash_Rifle_Glass"),
                    new("SurfaceType28", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_PlayerBody.Impact_WeaponBash_Rifle_PlayerBody"),
                    new("SurfaceType29", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_PlayerBody.Impact_WeaponBash_Rifle_PlayerBody"),
                    new("SurfaceType30", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_TreeTrunk.Impact_WeaponBash_Rifle_TreeTrunk"),
                    new("SurfaceType1", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Stone.Impact_WeaponBash_Rifle_Stone"),
                    new("SurfaceType25", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Concrete.Impact_WeaponBash_Rifle_Concrete"),
                    new("SurfaceType26", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Stone.Impact_WeaponBash_Rifle_Stone"),
                    new("SurfaceType32", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_RoofTile.Impact_WeaponBash_Rifle_RoofTile"),
                    new("SurfaceType27", "/Game/Pioneer/Audio/Weapons/Projectiles/BulletImpacts/BulletImpact_ChainlinkFence.BulletImpact_ChainlinkFence"),
                    new("SurfaceType36", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Vegetation.Impact_WeaponBash_Rifle_Vegetation"),
                    new("SurfaceType35", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Plaster.Impact_WeaponBash_Rifle_Plaster"),
                    new("SurfaceType33", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Wood.Impact_WeaponBash_Rifle_Wood"),
                    new("SurfaceType2", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_DirtSand.Impact_WeaponBash_Rifle_DirtSand"),
                    new("SurfaceType21", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_DirtSand.Impact_WeaponBash_Rifle_DirtSand"),
                    new("SurfaceType12", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Gravel.Impact_WeaponBash_Rifle_Gravel"),
                    new("SurfaceType5", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Gravel.Impact_WeaponBash_Rifle_Gravel"),
                    new("SurfaceType18", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Gravel.Impact_WeaponBash_Rifle_Gravel"),
                    new("SurfaceType19", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Gravel.Impact_WeaponBash_Rifle_Gravel"),
                    new("SurfaceType20", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Gravel.Impact_WeaponBash_Rifle_Gravel"),
                    new("SurfaceType17", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Grass.Impact_WeaponBash_Rifle_Grass"),
                    new("SurfaceType23", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_DirtSand.Impact_WeaponBash_Rifle_DirtSand"),
                    new("SurfaceType31", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Vegetation.Impact_WeaponBash_Rifle_Vegetation"),
                    new("SurfaceType4", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Grass.Impact_WeaponBash_Rifle_Grass"),
                    new("SurfaceType10", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Snow.Impact_WeaponBash_Rifle_Snow"),
                    new("SurfaceType8", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Plastic.Impact_WeaponBash_Rifle_Plastic"),
                    new("SurfaceType3", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_DirtSand.Impact_WeaponBash_Rifle_DirtSand"),
                    new("SurfaceType37", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Glass.Impact_WeaponBash_Rifle_Glass"),
                    new("SurfaceType38", "/Game/Pioneer/Audio/Weapons/Melee/Impacts_WeaponBash/Impact_WeaponBash_Rifle_Ice.Impact_WeaponBash_Rifle_Ice")),
                " ANY( Audio.MeshInfo.Piano )",
                null));
}
