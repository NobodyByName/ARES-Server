using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Extracted catalog entry for a research unlock item (<c>DA_Item_Research_*</c>). Absent or undecoded fields
/// remain explicitly <see langword="null"/>.
/// </summary>
/// <param name="AssetKey">Folder/identifier key from the game archives.</param>
/// <param name="DataAssetPath">Package path of the item data asset (<c>DA_Item_Research_*</c>).</param>
/// <param name="ItemClass">Full class path of <c>ItemClass</c> (<c>BP_Item_Research_*_C</c>).</param>
/// <param name="DefaultPickupMesh">Full path of <c>DefaultPickupMesh</c>.</param>
/// <param name="MaterialOverridePath">Full path of the first entry in <c>MaterialOverrides</c>.</param>
/// <param name="ItemCategory">Serialized <c>ItemCategory</c> enum value.</param>
/// <param name="CanDrop">Whether the item can be dropped (<c>CanDrop</c>).</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
/// <param name="Weight">Item weight, or <see langword="null"/> when omitted.</param>
/// <param name="MaxStackCount">Maximum stack count, or <see langword="null"/> when omitted.</param>
/// <param name="Purpose">Serialized <c>Purpose</c> enum value, or <see langword="null"/> when omitted.</param>
/// <param name="EquipTimeSeconds">Equip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="UnequipTimeSeconds">Unequip time in seconds, or <see langword="null"/> when omitted.</param>
/// <param name="Tags">Gameplay tags from <c>DA_Item_Research_*</c>.</param>
/// <param name="PersistenceDataAssetPath">Resolved path of <c>PersistenceDataAsset</c>, or <see langword="null"/> when unresolved.</param>
public sealed record ResearchBatch1Entry(
    string AssetKey,
    string DataAssetPath,
    string ItemClass,
    string DefaultPickupMesh,
    string MaterialOverridePath,
    int ItemCategory,
    bool CanDrop,
    int DevelopmentAvailability,
    double? Weight,
    int? MaxStackCount,
    int? Purpose,
    double? EquipTimeSeconds,
    double? UnequipTimeSeconds,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified catalog definitions for extracted research unlock items (batch 1: first 10 of 15) from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Absent or unresolved fields remain explicitly <see langword="null"/>.
/// </summary>
public static class ResearchItemsBatch1Catalog
{
    private const string SharedFolderMesh = "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/SM_AscendedFolder_01_A.SM_AscendedFolder_01_A";
    private static readonly ImmutableArray<string> s_unlockTags = ["Research.ItemType.Unlock", "Online.Release.2.0"];

    /// <summary>Ascended Anti-Shield research unlock (<c>DA_Item_Research_Ascended_AntiShield</c>).</summary>
    public static ResearchBatch1Entry AscendedAntiShield { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_AntiShield",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_AntiShield/DA_Item_Research_Ascended_AntiShield",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_AntiShield/BP_Item_Research_Ascended_AntiShield.BP_Item_Research_Ascended_AntiShield_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_AntiShield_A_01.MI_AscendedFolder_AntiShield_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Anti-Weak-Point research unlock (<c>DA_Item_Research_Ascended_AntiWeakPoint</c>).</summary>
    public static ResearchBatch1Entry AscendedAntiWeakPoint { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_AntiWeakPoint",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_AntiWeakPoint/DA_Item_Research_Ascended_AntiWeakPoint",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_AntiWeakPoint/BP_Item_Research_Ascended_AntiWeakPoint.BP_Item_Research_Ascended_AntiWeakPoint_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_AntiWeakPoint_A_01.MI_AscendedFolder_AntiWeakPoint_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Burst Fire research unlock (<c>DA_Item_Research_Ascended_BurstFire</c>).</summary>
    public static ResearchBatch1Entry AscendedBurstFire { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_BurstFire",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_BurstFire/DA_Item_Research_Ascended_BurstFire",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_BurstFire/BP_Item_Research_Ascended_BurstFire.BP_Item_Research_Ascended_BurstFire_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_BurstFire_A_01.MI_AscendedFolder_BurstFire_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Charged Burst research unlock (<c>DA_Item_Research_Ascended_ChargedBurst</c>).</summary>
    public static ResearchBatch1Entry AscendedChargedBurst { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_ChargedBurst",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_ChargedBurst/DA_Item_Research_Ascended_ChargedBurst",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_ChargedBurst/BP_Item_Research_Ascended_ChargedBurst.BP_Item_Research_Ascended_ChargedBurst_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_ChargeBurst_A_01.MI_AscendedFolder_ChargeBurst_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Drum Mag research unlock (<c>DA_Item_Research_Ascended_DrumMag</c>).</summary>
    public static ResearchBatch1Entry AscendedDrumMag { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_DrumMag",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_DrumMag/DA_Item_Research_Ascended_DrumMag",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_DrumMag/BP_Item_Research_Ascended_DrumMag.BP_Item_Research_Ascended_DrumMag_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_DrumMag_A_01.MI_AscendedFolder_DrumMag_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Incendiary Grenades research unlock (<c>DA_Item_Research_Ascended_IncendiaryGrenades</c>).</summary>
    public static ResearchBatch1Entry AscendedIncendiaryGrenades { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_IncendiaryGrenades",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_IncendiaryGrenades/DA_Item_Research_Ascended_IncendiaryGrenades",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_IncendiaryGrenades/BP_Item_Research_Ascended_IncendiaryGrenades.BP_Item_Research_Ascended_IncendiaryGrenades_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_IncendiaryGrenades_A_01.MI_AscendedFolder_IncendiaryGrenades_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Incendiary Rounds research unlock (<c>DA_Item_Research_Ascended_IncendiaryRounds</c>).</summary>
    public static ResearchBatch1Entry AscendedIncendiaryRounds { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_IncendiaryRounds",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_IncendiaryRounds/DA_Item_Research_Ascended_IncendiaryRounds",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_IncendiaryRounds/BP_Item_Research_Ascended_IncendiaryRounds.BP_Item_Research_Ascended_IncendiaryRounds_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_IcendiaryRounds_A_01.MI_AscendedFolder_IcendiaryRounds_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Increased Burst research unlock (<c>DA_Item_Research_Ascended_IncreasedBurst</c>).</summary>
    public static ResearchBatch1Entry AscendedIncreasedBurst { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_IncreasedBurst",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_IncreasedBurst/DA_Item_Research_Ascended_IncreasedBurst",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_IncreasedBurst/BP_Item_Research_Ascended_IncreasedBurst.BP_Item_Research_Ascended_IncreasedBurst_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_IncreasedBurst_A_01.MI_AscendedFolder_IncreasedBurst_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Ramping Damage research unlock (<c>DA_Item_Research_Ascended_RampingDamage</c>).</summary>
    public static ResearchBatch1Entry AscendedRampingDamage { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_RampingDamage",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_RampingDamage/DA_Item_Research_Ascended_RampingDamage",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_RampingDamage/BP_Item_Research_Ascended_RampingDamage.BP_Item_Research_Ascended_RampingDamage_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_RampingDamage_A_01.MI_AscendedFolder_RampingDamage_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>Ascended Scoped research unlock (<c>DA_Item_Research_Ascended_Scoped</c>).</summary>
    public static ResearchBatch1Entry AscendedScoped { get; } = new ResearchBatch1Entry(
        AssetKey: "Ascended_Scoped",
        DataAssetPath: "/Game/Pioneer/Items/Research/Ascended_Scoped/DA_Item_Research_Ascended_Scoped",
        ItemClass: "/Game/Pioneer/Items/Research/Ascended_Scoped/BP_Item_Research_Ascended_Scoped.BP_Item_Research_Ascended_Scoped_C",
        DefaultPickupMesh: SharedFolderMesh,
        MaterialOverridePath: "/Game/Pioneer/Items/Research/Shared/AscendedFolder_01/MI_AscendedFolder_Scoped_A_01.MI_AscendedFolder_Scoped_A_01",
        ItemCategory: 19,
        CanDrop: false,
        DevelopmentAvailability: 2,
        Weight: null,
        MaxStackCount: null,
        Purpose: null,
        EquipTimeSeconds: null,
        UnequipTimeSeconds: null,
        Tags: s_unlockTags,
        PersistenceDataAssetPath: null);

    /// <summary>All ten extracted research unlock item definitions in batch 1.</summary>
    public static ImmutableArray<ResearchBatch1Entry> All { get; } =
    [
        AscendedAntiShield,
        AscendedAntiWeakPoint,
        AscendedBurstFire,
        AscendedChargedBurst,
        AscendedDrumMag,
        AscendedIncendiaryGrenades,
        AscendedIncendiaryRounds,
        AscendedIncreasedBurst,
        AscendedRampingDamage,
        AscendedScoped,
    ];
}
