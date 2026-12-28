namespace Ares.Structs.Game.Core;

public sealed record CoreGameModeStartingItem(
    int ItemDataAssetImportIndex,
    string? ItemDataAssetTargetPath,
    int Amount,
    double Durability,
    int QualityLevel);

public sealed record CoreGameModeStartingItemListEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    IReadOnlyList<CoreGameModeStartingItem> Items);

public sealed record CoreGameModeRequiredItemEntry(
    int RequiredItemImportIndex,
    string? RequiredItemTargetPath,
    int RequiredAmountMin,
    int RequiredAmountMax,
    double Weight);

public sealed record CoreGameModeRequiredItemTableEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    IReadOnlyList<CoreGameModeRequiredItemEntry> Entries);

public static class CoreGameModesBatchOneCatalog
{
    public static IReadOnlyList<CoreGameModeStartingItemListEntry> StartingItemLists { get; } = new CoreGameModeStartingItemListEntry[]
    {
        new("DA_OnboadringStartingItemList", "/Game/Pioneer/Core/GameModes/Onboarding/DA_OnboadringStartingItemList", "/Game/Pioneer/Core/GameModes/Onboarding/DA_OnboadringStartingItemList.DA_OnboadringStartingItemList", "ScriptImport:3a24f875b9187fd5", 67, new CoreGameModeStartingItem[] { new(-4, null, 1, 0.99d, 0), new(-5, null, 87, 1d, 0), new(-3, null, 2, 1d, 0) }),
    };

    public static IReadOnlyList<CoreGameModeRequiredItemTableEntry> RequiredItemTables { get; } = new CoreGameModeRequiredItemTableEntry[]
    {
        new("DA_RequiredItemTable_DamagedMastLift_A", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_DamagedMastLift_A", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_DamagedMastLift_A.DA_RequiredItemTable_DamagedMastLift_A", "ScriptImport:3ea32b20039e0cc0", 82, new CoreGameModeRequiredItemEntry[] { new(-3, null, 4, 8, 1d), new(-4, null, 10, 20, 1d), new(-2, null, 5, 10, 1d) }),
        new("DA_RequiredItemTable_DamagedMastLift_B", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_DamagedMastLift_B", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_DamagedMastLift_B.DA_RequiredItemTable_DamagedMastLift_B", "ScriptImport:3ea32b20039e0cc0", 82, new CoreGameModeRequiredItemEntry[] { new(-3, null, 1, 2, 1d), new(-4, null, 1, 3, 1d), new(-2, null, 1, 2, 1d) }),
        new("DA_RequiredItemTable_RepairExtraction_A", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_A", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_A.DA_RequiredItemTable_RepairExtraction_A", "ScriptImport:3ea32b20039e0cc0", 82, new CoreGameModeRequiredItemEntry[] { new(-4, null, 20, 25, 1d), new(-3, null, 20, 25, 1d), new(-2, null, 20, 25, 1d) }),
        new("DA_RequiredItemTable_RepairExtraction_B", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_B", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_B.DA_RequiredItemTable_RepairExtraction_B", "ScriptImport:3ea32b20039e0cc0", 202, new CoreGameModeRequiredItemEntry[] { new(-2, null, 5, 10, 1d), new(-4, null, 3, 5, 1d), new(-3, null, 5, 10, 1d), new(-6, null, 3, 5, 1d), new(-5, null, 3, 5, 1d), new(-7, null, 5, 10, 1d), new(-8, null, 3, 5, 1d), new(-9, null, 5, 10, 1d) }),
        new("DA_RequiredItemTable_RepairExtraction_C", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_C", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_RepairExtraction_C.DA_RequiredItemTable_RepairExtraction_C", "ScriptImport:3ea32b20039e0cc0", 154, new CoreGameModeRequiredItemEntry[] { new(-2, null, 1, 1, 1d), new(-3, null, 1, 1, 1d), new(-5, null, 1, 2, 1d), new(-6, null, 1, 3, 1d), new(-7, null, 1, 2, 1d), new(-4, null, 3, 5, 1d) }),
        new("DA_RequiredItemTable_SimplePowerCellCore", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_SimplePowerCellCore", "/Game/Pioneer/Core/GameModes/Scavenge/DA_RequiredItemTable_SimplePowerCellCore.DA_RequiredItemTable_SimplePowerCellCore", "ScriptImport:3ea32b20039e0cc0", 82, new CoreGameModeRequiredItemEntry[] { new(-3, null, 1, 2, 1d), new(-4, null, 2, 5, 1d), new(-2, null, 1, 2, 1d) }),
    };
}
