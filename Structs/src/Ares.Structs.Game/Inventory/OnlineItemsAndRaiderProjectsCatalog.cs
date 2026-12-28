using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted <c>Online</c> <c>DA_Item_*</c> asset.
/// Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedOnlineItemDefinition(
    string Name,
    string DataAssetPackage,
    string? ItemClass,
    string? DialogueObjectTag,
    int? ItemCategory,
    bool? CanDrop,
    bool? MustBeUniqueInInventory,
    int? MaxStackCount,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PickupEffectsPath,
    string? DropEffectsPath,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for an extracted <c>OnlinePeristence/DA_RaiderProject_*</c> asset.
/// Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ExtractedRaiderProjectDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified definitions for the remaining 5 <c>Online</c> <c>DA_Item_*</c> assets and 8
/// <c>OnlinePeristence/DA_RaiderProject_*</c> assets extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) packages. Absent or unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsAndRaiderProjectsCatalog
{
    /// <summary><c>DA_Item_OutpostRoomsInstalled</c>.</summary>
    public static ExtractedOnlineItemDefinition OutpostRoomsInstalled { get; } = new(
        Name: "OutpostRoomsInstalled",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Meta/RoomsInstalled/DA_Item_OutpostRoomsInstalled",
        ItemClass: "/Game/Pioneer/Online/Items/Outpost/Meta/RoomsInstalled/BP_Item_OutpostRoomsInstalled.BP_Item_OutpostRoomsInstalled_C",
        DialogueObjectTag: "DialogueBucketParameter.Item",
        ItemCategory: 19,
        CanDrop: false,
        MustBeUniqueInInventory: true,
        MaxStackCount: 2000000000,
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Online.Release.2.0",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_Unlock_OutpostCodexEntry</c>.</summary>
    public static ExtractedOnlineItemDefinition UnlockOutpostCodexEntry { get; } = new(
        Name: "Unlock_OutpostCodexEntry",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Outpost/Meta/Unlocks/OutpostCodexEntry/DA_Item_Unlock_OutpostCodexEntry",
        ItemClass: null,
        DialogueObjectTag: null,
        ItemCategory: null,
        CanDrop: null,
        MustBeUniqueInInventory: null,
        MaxStackCount: null,
        DevelopmentAvailability: 2,
        Tags: [
            "Online.Release.2.0",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_RoundsExtracted</c>.</summary>
    public static ExtractedOnlineItemDefinition RoundsExtracted { get; } = new(
        Name: "RoundsExtracted",
        DataAssetPackage: "/Game/Pioneer/Online/RoundsExtracted/DA_Item_RoundsExtracted",
        ItemClass: "/Game/Pioneer/Online/RoundsExtracted/BP_Item_RoundsExtracted.BP_Item_RoundsExtracted_C",
        DialogueObjectTag: "DialogueBucketParameter.Item",
        ItemCategory: 19,
        CanDrop: false,
        MustBeUniqueInInventory: true,
        MaxStackCount: 2000000000,
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Online.Release.Base",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_RoundsPlayed</c>.</summary>
    public static ExtractedOnlineItemDefinition RoundsPlayed { get; } = new(
        Name: "RoundsPlayed",
        DataAssetPackage: "/Game/Pioneer/Online/RoundsPlayed/DA_Item_RoundsPlayed",
        ItemClass: "/Game/Pioneer/Online/RoundsPlayed/BP_Item_RoundsPlayed.BP_Item_RoundsPlayed_C",
        DialogueObjectTag: "DialogueBucketParameter.Item",
        ItemCategory: 19,
        CanDrop: false,
        MustBeUniqueInInventory: true,
        MaxStackCount: 2000000000,
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Online.Release.Base",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Item_XP_Points</c>.</summary>
    public static ExtractedOnlineItemDefinition XpPoints { get; } = new(
        Name: "XP_Points",
        DataAssetPackage: "/Game/Pioneer/Online/XP/Points/DA_Item_XP_Points",
        ItemClass: "/Game/Pioneer/Online/XP/Points/BP_Item_XP_Points.BP_Item_XP_Points_C",
        DialogueObjectTag: "DialogueBucketParameter.Item",
        ItemCategory: 17,
        CanDrop: false,
        MustBeUniqueInInventory: true,
        MaxStackCount: 2000000000,
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Persistent",
            "Item.Flag.Unique",
            "Online.Release.Base",
        ],
        PickupEffectsPath: null,
        DropEffectsPath: null,
        PersistenceDataAssetPath: null);

    /// <summary>All 5 extracted <c>Online</c> <c>DA_Item_*</c> definitions.</summary>
    public static ImmutableArray<ExtractedOnlineItemDefinition> OnlineItems { get; } =
    [
        OutpostRoomsInstalled,
        UnlockOutpostCodexEntry,
        RoundsExtracted,
        RoundsPlayed,
        XpPoints,
    ];

    /// <summary><c>DA_RaiderProject_DeepBelow</c>.</summary>
    public static ExtractedRaiderProjectDefinition DeepBelow { get; } = new(
        Name: "DeepBelow",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_DeepBelow",
        IdentifierTag: "Online.RaiderProject.DeepBelow",
        AssetId: 1734418795);

    /// <summary><c>DA_RaiderProject_Expedition_Season_01</c>.</summary>
    public static ExtractedRaiderProjectDefinition ExpeditionSeason01 { get; } = new(
        Name: "Expedition_Season_01",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_Expedition_Season_01",
        IdentifierTag: "Online.RaiderProject.Expedition.Season1",
        AssetId: -1717035812);

    /// <summary><c>DA_RaiderProject_FlickeringFlames_2_Part1</c>.</summary>
    public static ExtractedRaiderProjectDefinition FlickeringFlames2Part1 { get; } = new(
        Name: "FlickeringFlames_2_Part1",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_FlickeringFlames_2_Part1",
        IdentifierTag: "Online.RaiderProject.FlickeringFlames.Part1",
        AssetId: -1732630574);

    /// <summary><c>DA_RaiderProject_FlickeringFlames_2_Part2</c>.</summary>
    public static ExtractedRaiderProjectDefinition FlickeringFlames2Part2 { get; } = new(
        Name: "FlickeringFlames_2_Part2",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_FlickeringFlames_2_Part2",
        IdentifierTag: "Online.RaiderProject.FlickeringFlames.Part2",
        AssetId: -2122446993);

    /// <summary><c>DA_RaiderProject_HalloweenProject</c>.</summary>
    public static ExtractedRaiderProjectDefinition HalloweenProject { get; } = new(
        Name: "HalloweenProject",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_HalloweenProject",
        IdentifierTag: "Online.RaiderProject.HalloweenProject",
        AssetId: 297555991);

    /// <summary><c>DA_RaiderProject_Outpost</c>.</summary>
    public static ExtractedRaiderProjectDefinition Outpost { get; } = new(
        Name: "Outpost",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_Outpost",
        IdentifierTag: "Online.RaiderProject.Outpost",
        AssetId: 1753015929);

    /// <summary><c>DA_RaiderProject_Skybucket</c>.</summary>
    public static ExtractedRaiderProjectDefinition Skybucket { get; } = new(
        Name: "Skybucket",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_Skybucket",
        IdentifierTag: "Online.RaiderProject.Skybucket",
        AssetId: -876711816);

    /// <summary><c>DA_RaiderProject_TrophyDisplay</c>.</summary>
    public static ExtractedRaiderProjectDefinition TrophyDisplay { get; } = new(
        Name: "TrophyDisplay",
        DataAssetPackage: "/Game/Pioneer/RaiderProjects/OnlinePeristence/DA_RaiderProject_TrophyDisplay",
        IdentifierTag: "Online.RaiderProject.TrophyDisplay",
        AssetId: 21522723);

    /// <summary>All 8 extracted <c>OnlinePeristence/DA_RaiderProject_*</c> definitions.</summary>
    public static ImmutableArray<ExtractedRaiderProjectDefinition> RaiderProjects { get; } =
    [
        DeepBelow,
        ExpeditionSeason01,
        FlickeringFlames2Part1,
        FlickeringFlames2Part2,
        HalloweenProject,
        Outpost,
        Skybucket,
        TrophyDisplay,
    ];
}
