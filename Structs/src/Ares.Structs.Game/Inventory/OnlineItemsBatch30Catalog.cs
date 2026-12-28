using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked properties for a <c>DA_Persistence_Unlock_*</c> asset in online items batch 30.</summary>
public sealed record OnlineItemBatch30PersistenceDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>Verified cooked properties for a <c>DA_OI_Unlock_*</c> asset in online items batch 30.</summary>
public sealed record OnlineItemBatch30ObjectDefinition(
    string Name,
    string DataAssetPackage,
    int DevelopmentAvailability,
    ImmutableArray<string> Tags,
    string? PersistenceDataAssetPath);

/// <summary>
/// Verified cooked properties for a nested <c>UIUnlockMetaDataItem_0</c> export inside a
/// <c>DA_UIMetaData_Unlock_*</c> package in online items batch 30. Undecoded outer exports, unresolved
/// import references, and empty localized source strings remain explicitly <c>null</c>.
/// </summary>
public sealed record OnlineItemBatch30MetaDataDefinition(
    string Name,
    string DataAssetPackage,
    string UnlockDescriptionNamespace,
    string UnlockDescriptionKey,
    string? UnlockDescriptionSource,
    string? PersistenceDataAssetPath,
    string? OuterMetaDataProperties);

/// <summary>
/// Online item unlock definitions (batch 30, 25 packages / 33 exports) extracted
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded, absent, unresolved, or
/// empty fields remain explicitly <c>null</c>.
/// </summary>
public static class OnlineItemsBatch30Catalog
{
    /// <summary><c>DA_OI_Unlock_AdvancedCameraCraft</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiAdvancedCameraCraft { get; } = new(
        Name: "DA_OI_Unlock_AdvancedCameraCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/AdvancedCameraCraft/DA_OI_Unlock_AdvancedCameraCraft",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_AdvancedCameraCraft</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceAdvancedCameraCraft { get; } = new(
        Name: "DA_Persistence_Unlock_AdvancedCameraCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/AdvancedCameraCraft/DA_Persistence_Unlock_AdvancedCameraCraft",
        IdentifierTag: "Online.Item.Unlock.AdvancedCameraCraft",
        AssetId: 1871561407);

    /// <summary><c>DA_UIMetaData_Unlock_AdvancedCameraCraft</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiAdvancedCameraCraft { get; } = new(
        Name: "DA_UIMetaData_Unlock_AdvancedCameraCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/AdvancedCameraCraft/DA_UIMetaData_Unlock_AdvancedCameraCraft",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_BattlerifleLight01Craft</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiBattlerifleLight01Craft { get; } = new(
        Name: "DA_OI_Unlock_BattlerifleLight01Craft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BattlerifleLight01Craft/DA_OI_Unlock_BattlerifleLight01Craft",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_BattlerifleLight01Craft</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceBattlerifleLight01Craft { get; } = new(
        Name: "DA_Persistence_Unlock_BattlerifleLight01Craft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BattlerifleLight01Craft/DA_Persistence_Unlock_BattlerifleLight01Craft",
        IdentifierTag: "Online.Item.Unlock.BattlerifleLight01Craft",
        AssetId: 214361268);

    /// <summary><c>DA_UIMetaData_Unlock_BattlerifleLight01Craft</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiBattlerifleLight01Craft { get; } = new(
        Name: "DA_UIMetaData_Unlock_BattlerifleLight01Craft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BattlerifleLight01Craft/DA_UIMetaData_Unlock_BattlerifleLight01Craft",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_BlueGate_Rounds</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiBlueGateRounds { get; } = new(
        Name: "DA_OI_Unlock_BlueGate_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BlueGate_Rounds/DA_OI_Unlock_BlueGate_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_BlueGate_Rounds</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceBlueGateRounds { get; } = new(
        Name: "DA_Persistence_Unlock_BlueGate_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BlueGate_Rounds/DA_Persistence_Unlock_BlueGate_Rounds",
        IdentifierTag: "Online.Item.Unlock.BlueGate_Rounds",
        AssetId: -736810051);

    /// <summary><c>DA_UIMetaData_Unlock_BlueGate_Rounds</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiBlueGateRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_BlueGate_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BlueGate_Rounds/DA_UIMetaData_Unlock_BlueGate_Rounds",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_BuriedCity_Rounds</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiBuriedCityRounds { get; } = new(
        Name: "DA_OI_Unlock_BuriedCity_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BuriedCity_Rounds/DA_OI_Unlock_BuriedCity_Rounds",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_BuriedCity_Rounds</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceBuriedCityRounds { get; } = new(
        Name: "DA_Persistence_Unlock_BuriedCity_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BuriedCity_Rounds/DA_Persistence_Unlock_BuriedCity_Rounds",
        IdentifierTag: "Online.Item.Unlock.BuriedCity_Rounds",
        AssetId: -1545942594);

    /// <summary><c>DA_UIMetaData_Unlock_BuriedCity_Rounds</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiBuriedCityRounds { get; } = new(
        Name: "DA_UIMetaData_Unlock_BuriedCity_Rounds",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/BuriedCity_Rounds/DA_UIMetaData_Unlock_BuriedCity_Rounds",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Frontend.ST_Frontend",
        UnlockDescriptionKey: "ID_FRONTEND_ROUNDS_PLAYED",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CollectorKeyCraft</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiCollectorKeyCraft { get; } = new(
        Name: "DA_OI_Unlock_CollectorKeyCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CollectorKeyCraft/DA_OI_Unlock_CollectorKeyCraft",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.2.0",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CollectorKeyCraft</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceCollectorKeyCraft { get; } = new(
        Name: "DA_Persistence_Unlock_CollectorKeyCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CollectorKeyCraft/DA_Persistence_Unlock_CollectorKeyCraft",
        IdentifierTag: "Online.Item.Unlock.CollectorKeyCraft",
        AssetId: -913017921);

    /// <summary><c>DA_UIMetaData_Unlock_CollectorKeyCraft</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiCollectorKeyCraft { get; } = new(
        Name: "DA_UIMetaData_Unlock_CollectorKeyCraft",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CollectorKeyCraft/DA_UIMetaData_Unlock_CollectorKeyCraft",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAdvancedMechanicalComponents</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiCraftAdvancedMechanicalComponents { get; } = new(
        Name: "DA_OI_Unlock_CraftAdvancedMechanicalComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedMechanicalComponents/DA_OI_Unlock_CraftAdvancedMechanicalComponents",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftAdvancedMechanicalComponents</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceCraftAdvancedMechanicalComponents { get; } = new(
        Name: "DA_Persistence_Unlock_CraftAdvancedMechanicalComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedMechanicalComponents/DA_Persistence_Unlock_CraftAdvancedMechanicalComponents",
        IdentifierTag: "Online.Item.Unlock.CraftAdvancedMechanicalComponents",
        AssetId: -595587163);

    /// <summary><c>DA_UIMetaData_Unlock_CraftAdvancedMechanicalComponents</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiCraftAdvancedMechanicalComponents { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftAdvancedMechanicalComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedMechanicalComponents/DA_UIMetaData_Unlock_CraftAdvancedMechanicalComponents",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftAdvancedTechnologyComponents</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiCraftAdvancedTechnologyComponents { get; } = new(
        Name: "DA_OI_Unlock_CraftAdvancedTechnologyComponents",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftAdvancedTechnologyComponents/DA_OI_Unlock_CraftAdvancedTechnologyComponents",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_OI_Unlock_CraftARCCuircuitBoard</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiCraftArcCuircuitBoard { get; } = new(
        Name: "DA_OI_Unlock_CraftARCCuircuitBoard",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCCuircuitBoard/DA_OI_Unlock_CraftARCCuircuitBoard",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftARCCuircuitBoard</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceCraftArcCuircuitBoard { get; } = new(
        Name: "DA_Persistence_Unlock_CraftARCCuircuitBoard",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCCuircuitBoard/DA_Persistence_Unlock_CraftARCCuircuitBoard",
        IdentifierTag: "Online.Item.Unlock.CraftARCCuircuitBoard",
        AssetId: -1978698646);

    /// <summary><c>DA_UIMetaData_Unlock_CraftARCCuircuitBoard</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiCraftArcCuircuitBoard { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftARCCuircuitBoard",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCCuircuitBoard/DA_UIMetaData_Unlock_CraftARCCuircuitBoard",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary><c>DA_OI_Unlock_CraftARCMechanism</c>.</summary>
    public static OnlineItemBatch30ObjectDefinition OiCraftArcMechanism { get; } = new(
        Name: "DA_OI_Unlock_CraftARCMechanism",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCMechanism/DA_OI_Unlock_CraftARCMechanism",
        DevelopmentAvailability: 2,
        Tags: [
            "Item.Flag.Unlock",
            "Item.Flag.Persistent",
            "Online.Release.Base",
        ],
        PersistenceDataAssetPath: null);

    /// <summary><c>DA_Persistence_Unlock_CraftARCMechanism</c>.</summary>
    public static OnlineItemBatch30PersistenceDefinition PersistenceCraftArcMechanism { get; } = new(
        Name: "DA_Persistence_Unlock_CraftARCMechanism",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCMechanism/DA_Persistence_Unlock_CraftARCMechanism",
        IdentifierTag: "Online.Item.Unlock.CraftARCMechanism",
        AssetId: 737449244);

    /// <summary><c>DA_UIMetaData_Unlock_CraftARCMechanism</c>.</summary>
    public static OnlineItemBatch30MetaDataDefinition UiCraftArcMechanism { get; } = new(
        Name: "DA_UIMetaData_Unlock_CraftARCMechanism",
        DataAssetPackage: "/Game/Pioneer/Online/Items/Unlocks/CraftARCMechanism/DA_UIMetaData_Unlock_CraftARCMechanism",
        UnlockDescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_Inventory.ST_Inventory",
        UnlockDescriptionKey: "ID_INVENTORY_MISSING_RECIPE",
        UnlockDescriptionSource: null,
        PersistenceDataAssetPath: null,
        OuterMetaDataProperties: null);

    /// <summary>All nine extracted <c>DA_OI_Unlock_*</c> definitions in batch 30.</summary>
    public static ImmutableArray<OnlineItemBatch30ObjectDefinition> Objects { get; } = [
        OiAdvancedCameraCraft,
        OiBattlerifleLight01Craft,
        OiBlueGateRounds,
        OiBuriedCityRounds,
        OiCollectorKeyCraft,
        OiCraftAdvancedMechanicalComponents,
        OiCraftAdvancedTechnologyComponents,
        OiCraftArcCuircuitBoard,
        OiCraftArcMechanism,
    ];

    /// <summary>All eight extracted <c>DA_Persistence_Unlock_*</c> definitions in batch 30.</summary>
    public static ImmutableArray<OnlineItemBatch30PersistenceDefinition> Persistence { get; } = [
        PersistenceAdvancedCameraCraft,
        PersistenceBattlerifleLight01Craft,
        PersistenceBlueGateRounds,
        PersistenceBuriedCityRounds,
        PersistenceCollectorKeyCraft,
        PersistenceCraftAdvancedMechanicalComponents,
        PersistenceCraftArcCuircuitBoard,
        PersistenceCraftArcMechanism,
    ];

    /// <summary>All eight extracted <c>DA_UIMetaData_Unlock_*</c> definitions in batch 30.</summary>
    public static ImmutableArray<OnlineItemBatch30MetaDataDefinition> MetaData { get; } = [
        UiAdvancedCameraCraft,
        UiBattlerifleLight01Craft,
        UiBlueGateRounds,
        UiBuriedCityRounds,
        UiCollectorKeyCraft,
        UiCraftAdvancedMechanicalComponents,
        UiCraftArcCuircuitBoard,
        UiCraftArcMechanism,
    ];
}
