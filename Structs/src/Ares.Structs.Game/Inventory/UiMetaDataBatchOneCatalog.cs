using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Tile rectangle extracted verbatim from a <c>UIBattlepassGridLayoutMetaDataItem_0</c> export.
/// </summary>
public sealed record UiMetaDataBatch1Tile(
    int Row,
    int Column,
    int RowSpan,
    int ColumnSpan);

/// <summary>
/// Verified cooked <c>DA_Persistence_BattlepassGridLayout_*</c> asset definition in UI metadata
/// batch 1.
/// </summary>
public sealed record UiMetaDataBatch1PersistenceDefinition(
    string PackagePath,
    string AssetName,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified cooked <c>DA_UIMetaData_BattlepassGridLayout_*</c> package entry in UI metadata
/// batch 1. The undecoded outer <c>UIMetaDataAsset</c> export and unresolved
/// <c>PersistenceDataAsset</c> import reference remain explicitly <see langword="null"/>.
/// </summary>
public sealed record UiMetaDataBatch1LayoutMetaDataDefinition(
    string PackagePath,
    string OuterAssetName,
    string OuterSchemaStatus,
    string? OuterProperties,
    string InnerExportName,
    string? PersistenceDataAssetPath,
    ImmutableArray<UiMetaDataBatch1Tile> TileList,
    string PreviewImagePath);

/// <summary>
/// Verified UI metadata definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets: 25 packages / 35 exports under
/// <c>/Game/Pioneer/UI/MetaData/</c> (15 <c>DA_Persistence_BattlepassGridLayout_*</c>,
/// 10 inner <c>UIBattlepassGridLayoutMetaDataItem_0</c>, and 10 undecoded outer
/// <c>/Script/EmbarkUI.UIMetaDataAsset</c> exports left explicitly <see langword="null"/>).
/// </summary>
public static class UiMetaDataBatchOneCatalog
{
    private const string UiMetaDataSchemaError =
        "error: No property chain is known for /Script/EmbarkUI.UIMetaDataAsset";

    /// <summary>All 15 <c>DA_Persistence_BattlepassGridLayout_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<UiMetaDataBatch1PersistenceDefinition> PersistenceDefinitions { get; } = [
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_1",
            "DA_Persistence_BattlepassGridLayout_Layout_1",
            "Online.BattlepassGridLayout.Layout_1",
            2009759482),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_5_1VH_1V_3",
            "DA_Persistence_BattlepassGridLayout_Layout_5_1VH_1V_3",
            "Online.BattlepassGridLayout.Layout_5_1VH_1V_3",
            1256588356),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_5_1V_1VH_03",
            "DA_Persistence_BattlepassGridLayout_Layout_5_1V_1VH_03",
            "Online.BattlepassGridLayout.Layout_5_1V_1VH_3",
            981764183),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_6_1VH_5",
            "DA_Persistence_BattlepassGridLayout_Layout_6_1VH_5",
            "Online.BattlepassGridLayout.Layout_6_1VH_5",
            -1535375243),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_6_2V_1H_3",
            "DA_Persistence_BattlepassGridLayout_Layout_6_2V_1H_3",
            "Online.BattlepassGridLayout.Layout_6_2V_1H_3",
            637013238),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_6_2_1V_3",
            "DA_Persistence_BattlepassGridLayout_Layout_6_2_1V_3",
            "Online.BattlepassGridLayout.Layout_6_2_1V_3",
            -1962546082),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_1H_1V_5",
            "DA_Persistence_BattlepassGridLayout_Layout_7_1H_1V_5",
            "Online.BattlepassGridLayout.Layout_7_1H_1V_5",
            -807607752),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_1V_1H_5",
            "DA_Persistence_BattlepassGridLayout_Layout_7_1V_1H_5",
            "Online.BattlepassGridLayout.Layout_7_1V_1H_5",
            1651794331),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_2H_5",
            "DA_Persistence_BattlepassGridLayout_Layout_7_2H_5",
            "Online.BattlepassGridLayout.Layout_7_2H_5",
            1358020638),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_2V_5",
            "DA_Persistence_BattlepassGridLayout_Layout_7_2V_5",
            "Online.BattlepassGridLayout.Layout_7_2V_5",
            2073606973),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_2V_5_2",
            "DA_Persistence_BattlepassGridLayout_Layout_7_2V_5_2",
            "Online.BattlepassGridLayout.Layout_7_2V_5_2",
            422572687),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_7_2V_5_3",
            "DA_Persistence_BattlepassGridLayout_Layout_7_2V_5_3",
            "Online.BattlepassGridLayout.Layout_7_2V_5_3",
            -532917507),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_8_1H_7",
            "DA_Persistence_BattlepassGridLayout_Layout_8_1H_7",
            "Online.BattlepassGridLayout.Layout_8_1H_7",
            -2037595939),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_8_1V_7",
            "DA_Persistence_BattlepassGridLayout_Layout_8_1V_7",
            "Online.BattlepassGridLayout.Layout_8_1V_7",
            -1381670029),
        new UiMetaDataBatch1PersistenceDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_Persistence_BattlepassGridLayout_Layout_9",
            "DA_Persistence_BattlepassGridLayout_Layout_9",
            "Online.BattlepassGridLayout.Layout_9",
            1438478150),
    ];

    /// <summary>All 10 <c>DA_UIMetaData_BattlepassGridLayout_*</c> definitions in batch 1.</summary>
    public static ImmutableArray<UiMetaDataBatch1LayoutMetaDataDefinition> LayoutMetaDataDefinitions { get; } = [
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_1",
            "DA_UIMetaData_BattlepassGridLayout_Layout_1",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 3, 3),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_1.Layout_1"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_5_1VH_1V_3",
            "DA_UIMetaData_BattlepassGridLayout_Layout_5_1VH_1V_3",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 2),
                new UiMetaDataBatch1Tile(0, 2, 2, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 1),
                new UiMetaDataBatch1Tile(2, 1, 1, 1),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_5_1VH_1V_3.Layout_5_1VH_1V_3"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_5_1V_1VH_03",
            "DA_UIMetaData_BattlepassGridLayout_Layout_5_1V_1VH_03",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 1),
                new UiMetaDataBatch1Tile(0, 1, 2, 2),
                new UiMetaDataBatch1Tile(2, 0, 1, 1),
                new UiMetaDataBatch1Tile(2, 1, 1, 1),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_5_1V_1VH_3.Layout_5_1V_1VH_3"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_6_1VH_5",
            "DA_UIMetaData_BattlepassGridLayout_Layout_6_1VH_5",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 2),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 2, 1, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 1),
                new UiMetaDataBatch1Tile(2, 1, 1, 1),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_6_1VH_5.Layout_6_1VH_5"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_6_2V_1H_3",
            "DA_UIMetaData_BattlepassGridLayout_Layout_6_2V_1H_3",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 1),
                new UiMetaDataBatch1Tile(0, 1, 1, 1),
                new UiMetaDataBatch1Tile(0, 2, 2, 1),
                new UiMetaDataBatch1Tile(1, 1, 1, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 2),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_6_2V_1H_3.Layout_6_2V_1H_3"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_6_2_1V_3",
            "DA_UIMetaData_BattlepassGridLayout_Layout_6_2_1V_3",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 1, 2),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 0, 1, 1),
                new UiMetaDataBatch1Tile(1, 1, 1, 1),
                new UiMetaDataBatch1Tile(1, 2, 2, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 2),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_6_2_1V_3.Layout_6_2_1V_3"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_7_1H_1V_5",
            "DA_UIMetaData_BattlepassGridLayout_Layout_7_1H_1V_5",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 1, 2),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 0, 2, 1),
                new UiMetaDataBatch1Tile(1, 1, 1, 1),
                new UiMetaDataBatch1Tile(1, 2, 1, 1),
                new UiMetaDataBatch1Tile(2, 1, 1, 1),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_7_1H_1V_5.Layout_7_1H_1V_5"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_7_1V_1H_5",
            "DA_UIMetaData_BattlepassGridLayout_Layout_7_1V_1H_5",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 1),
                new UiMetaDataBatch1Tile(0, 1, 1, 1),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 1, 1, 1),
                new UiMetaDataBatch1Tile(1, 2, 1, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 1),
                new UiMetaDataBatch1Tile(2, 1, 1, 2),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_7_1V_1H_5.Layout_7_1V_1H_5"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_7_2H_5",
            "DA_UIMetaData_BattlepassGridLayout_Layout_7_2H_5",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 1, 2),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 0, 1, 1),
                new UiMetaDataBatch1Tile(1, 1, 1, 1),
                new UiMetaDataBatch1Tile(1, 2, 1, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 2),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_7_2H_5.Layout_7_2H_5"),
        new UiMetaDataBatch1LayoutMetaDataDefinition(
            "/Game/Pioneer/UI/MetaData/BattlepassGridLayouts/DA_UIMetaData_BattlepassGridLayout_Layout_7_2V_5",
            "DA_UIMetaData_BattlepassGridLayout_Layout_7_2V_5",
            UiMetaDataSchemaError,
            null,
            "UIBattlepassGridLayoutMetaDataItem_0",
            null,
            [
                new UiMetaDataBatch1Tile(0, 0, 2, 1),
                new UiMetaDataBatch1Tile(0, 1, 1, 1),
                new UiMetaDataBatch1Tile(0, 2, 1, 1),
                new UiMetaDataBatch1Tile(1, 1, 2, 1),
                new UiMetaDataBatch1Tile(1, 2, 1, 1),
                new UiMetaDataBatch1Tile(2, 0, 1, 1),
                new UiMetaDataBatch1Tile(2, 2, 1, 1),
            ],
            "/Game/Pioneer/UI/Assets/BattlepassLayouts/Layout_7_2V_5.Layout_7_2V_5"),
    ];
}
