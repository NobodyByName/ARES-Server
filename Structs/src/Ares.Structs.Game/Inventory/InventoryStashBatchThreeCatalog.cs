using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked persistence data asset (<c>DA_Persistence_*</c>) in the final inventory stash batch 3.
/// </summary>
public sealed record InventoryStashBatchThreePersistenceDefinition(
    string Name,
    string PackagePath,
    string ClassImport,
    long SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Catalog of the final 18 extracted <c>/Game/Pioneer/InventoryAssets/Stash/</c> packages (18 complete <c>DA_Persistence_*</c> exports; 0 remaining)
/// sourced from <c>next-batch-inventoryassets-stash-3.json</c>.
/// </summary>
public static class InventoryStashBatchThreeCatalog
{
    /// <summary>All 18 final stash persistence definitions (<c>SecretStashContainer_T4</c>-<c>T9</c> and <c>StashContainer_T01</c>-<c>T12</c>).</summary>
    public static ImmutableArray<InventoryStashBatchThreePersistenceDefinition> PersistenceAssets { get; } =
    [
        new(
            "DA_Persistence_SecretStashContainer_T4",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T4",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T4",
            1768491383),
        new(
            "DA_Persistence_SecretStashContainer_T5",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T5",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T5",
            891719871),
        new(
            "DA_Persistence_SecretStashContainer_T6",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T6",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T6",
            1232658973),
        new(
            "DA_Persistence_SecretStashContainer_T7",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T7",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T7",
            1291280677),
        new(
            "DA_Persistence_SecretStashContainer_T8",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T8",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T8",
            1078822883),
        new(
            "DA_Persistence_SecretStashContainer_T9",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_SecretStashContainer_T9",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.SecretStashContainer.T9",
            1943868668),
        new(
            "DA_Persistence_StashContainer_T01",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T01",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T1",
            -848973549),
        new(
            "DA_Persistence_StashContainer_T02",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T02",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T2",
            670024569),
        new(
            "DA_Persistence_StashContainer_T03",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T03",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T3",
            -935651405),
        new(
            "DA_Persistence_StashContainer_T04",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T04",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T4",
            459629608),
        new(
            "DA_Persistence_StashContainer_T05",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T05",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T5",
            1466788008),
        new(
            "DA_Persistence_StashContainer_T06",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T06",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T6",
            492462603),
        new(
            "DA_Persistence_StashContainer_T07",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T07",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T7",
            -223459290),
        new(
            "DA_Persistence_StashContainer_T08",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T08",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T8",
            686076007),
        new(
            "DA_Persistence_StashContainer_T09",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T09",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T9",
            -47408010),
        new(
            "DA_Persistence_StashContainer_T10",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T10",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T10",
            824256753),
        new(
            "DA_Persistence_StashContainer_T11",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T11",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T11",
            -584971121),
        new(
            "DA_Persistence_StashContainer_T12",
            "/Game/Pioneer/InventoryAssets/Stash/DA_Persistence_StashContainer_T12",
            "ScriptImport:3a2e3362c240f94b",
            24L,
            "Online.Item.Inventory.StashContainer.T12",
            1615602760),
    ];
}
