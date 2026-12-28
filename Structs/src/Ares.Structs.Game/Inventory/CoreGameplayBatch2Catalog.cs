using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Verified cooked localization and dialogue properties for a <c>DA_ExtractionPoint_*</c> asset in batch 2.</summary>
public sealed record ExtractionPointBatch2Definition(
    string Name,
    string DataAssetPackage,
    string TitleNamespace,
    string TitleKey,
    string DescriptionNamespace,
    string DescriptionKey,
    string DialogueTag);

/// <summary>
/// Extraction point definitions (core gameplay batch 2, 25 packages) extracted from cooked
/// Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets.
/// </summary>
public static class CoreGameplayBatch2Catalog
{
    /// <summary><c>DA_ExtractionPoint_NorthComplex</c>.</summary>
    public static ExtractionPointBatch2Definition NorthComplex { get; } = new(
        Name: "DA_ExtractionPoint_NorthComplex",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_NorthComplex",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_NORTHCOMPLEX_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_NORTHCOMPLEX_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.NorthComplex");

    /// <summary><c>DA_ExtractionPoint_OldBaron</c>.</summary>
    public static ExtractionPointBatch2Definition OldBaron { get; } = new(
        Name: "DA_ExtractionPoint_OldBaron",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_OldBaron",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_OLDBARON_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_OLDBARON_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Barons");

    /// <summary><c>DA_ExtractionPoint_OldTown</c>.</summary>
    public static ExtractionPointBatch2Definition OldTown { get; } = new(
        Name: "DA_ExtractionPoint_OldTown",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_OldTown",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "BURIEDCITY_OLDTOWN_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "BURIEDCITY_OLDTOWN_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.OldTown");

    /// <summary><c>DA_ExtractionPoint_PumpHouse</c>.</summary>
    public static ExtractionPointBatch2Definition PumpHouse { get; } = new(
        Name: "DA_ExtractionPoint_PumpHouse",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_PumpHouse",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_PUMPHOUSE_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_PUMPHOUSE_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Pumphouse");

    /// <summary><c>DA_ExtractionPoint_RedLakeBalcony</c>.</summary>
    public static ExtractionPointBatch2Definition RedLakeBalcony { get; } = new(
        Name: "DA_ExtractionPoint_RedLakeBalcony",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RedLakeBalcony",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_REDLAKEBALCONY_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_REDLAKEBALCONY_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.RedLakeBalcony");

    /// <summary><c>DA_ExtractionPoint_RivenTides_CustomsElevator</c>.</summary>
    public static ExtractionPointBatch2Definition RivenTidesCustomsElevator { get; } = new(
        Name: "DA_ExtractionPoint_RivenTides_CustomsElevator",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RivenTides_CustomsElevator",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_ELEVATOR2",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_ELEVATOR2_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.Customs");

    /// <summary><c>DA_ExtractionPoint_RivenTides_HilltopHatch</c>.</summary>
    public static ExtractionPointBatch2Definition RivenTidesHilltopHatch { get; } = new(
        Name: "DA_ExtractionPoint_RivenTides_HilltopHatch",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RivenTides_HilltopHatch",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH2",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH2_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Hilltop");

    /// <summary><c>DA_ExtractionPoint_RivenTides_SaltsweptHatch</c>.</summary>
    public static ExtractionPointBatch2Definition RivenTidesSaltsweptHatch { get; } = new(
        Name: "DA_ExtractionPoint_RivenTides_SaltsweptHatch",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RivenTides_SaltsweptHatch",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH1",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH1_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Saltswept");

    /// <summary><c>DA_ExtractionPoint_RivenTides_SeasideElevator</c>.</summary>
    public static ExtractionPointBatch2Definition RivenTidesSeasideElevator { get; } = new(
        Name: "DA_ExtractionPoint_RivenTides_SeasideElevator",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RivenTides_SeasideElevator",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_ELEVATOR1",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_ELEVATOR1_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.Seaside");

    /// <summary><c>DA_ExtractionPoint_RivenTides_WeighbridgeHatch</c>.</summary>
    public static ExtractionPointBatch2Definition RivenTidesWeighbridgeHatch { get; } = new(
        Name: "DA_ExtractionPoint_RivenTides_WeighbridgeHatch",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_RivenTides_WeighbridgeHatch",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH3",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RIVENTIDES_HATCH3_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Weighbridge");

    /// <summary><c>DA_ExtractionPoint_Spaceport_Elevator_Central</c>.</summary>
    public static ExtractionPointBatch2Definition SpaceportElevatorCentral { get; } = new(
        Name: "DA_ExtractionPoint_Spaceport_Elevator_Central",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Spaceport_Elevator_Central",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_CENTRAL_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_CENTRAL_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.Central");

    /// <summary><c>DA_ExtractionPoint_Spaceport_Elevator_East</c>.</summary>
    public static ExtractionPointBatch2Definition SpaceportElevatorEast { get; } = new(
        Name: "DA_ExtractionPoint_Spaceport_Elevator_East",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Spaceport_Elevator_East",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_EAST_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_EAST_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.East");

    /// <summary><c>DA_ExtractionPoint_Spaceport_Elevator_South</c>.</summary>
    public static ExtractionPointBatch2Definition SpaceportElevatorSouth { get; } = new(
        Name: "DA_ExtractionPoint_Spaceport_Elevator_South",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Spaceport_Elevator_South",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_SOUTH_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_SOUTH_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.South");

    /// <summary><c>DA_ExtractionPoint_Spaceport_Elevator_West</c>.</summary>
    public static ExtractionPointBatch2Definition SpaceportElevatorWest { get; } = new(
        Name: "DA_ExtractionPoint_Spaceport_Elevator_West",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Spaceport_Elevator_West",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "SPACEPORT_WEST_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "SPACEPORT_WEST_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.West");

    /// <summary><c>DA_ExtractionPoint_Spillway</c>.</summary>
    public static ExtractionPointBatch2Definition Spillway { get; } = new(
        Name: "DA_ExtractionPoint_Spillway",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Spillway",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_RED_LAKES_HATCH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_RED_LAKES_HATCH_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Spillway");

    /// <summary><c>DA_ExtractionPoint_Sunroof</c>.</summary>
    public static ExtractionPointBatch2Definition Sunroof { get; } = new(
        Name: "DA_ExtractionPoint_Sunroof",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Sunroof",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_LAINES_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_LAINES_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Sunroof");

    /// <summary><c>DA_ExtractionPoint_SwampLift</c>.</summary>
    public static ExtractionPointBatch2Definition SwampLift { get; } = new(
        Name: "DA_ExtractionPoint_SwampLift",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_SwampLift",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "DAM_SWAMPLIFT_TITLE",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_SWAMPLIFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.CentralSwampLift");

    /// <summary><c>DA_ExtractionPoint_Swampside</c>.</summary>
    public static ExtractionPointBatch2Definition Swampside { get; } = new(
        Name: "DA_ExtractionPoint_Swampside",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Swampside",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_WATER_TREATMENT_ELEVATOR",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "DAM_SWAMPSIDE_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Elevator.Swampside");

    /// <summary><c>DA_ExtractionPoint_TBG_AirshaftCentral</c>.</summary>
    public static ExtractionPointBatch2Definition TBGAirshaftCentral { get; } = new(
        Name: "DA_ExtractionPoint_TBG_AirshaftCentral",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_AirshaftCentral",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_CLIFFSIDE_AIRSHAFT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_CLIFFSIDE_AIRSHAFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Fan.Cliffside");

    /// <summary><c>DA_ExtractionPoint_TBG_AirshaftEast</c>.</summary>
    public static ExtractionPointBatch2Definition TBGAirshaftEast { get; } = new(
        Name: "DA_ExtractionPoint_TBG_AirshaftEast",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_AirshaftEast",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_OVERLOOK_AIRSHAFT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_OVERLOOK_AIRSHAFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Fan.Overlook");

    /// <summary><c>DA_ExtractionPoint_TBG_AirshaftNorth</c>.</summary>
    public static ExtractionPointBatch2Definition TBGAirshaftNorth { get; } = new(
        Name: "DA_ExtractionPoint_TBG_AirshaftNorth",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_AirshaftNorth",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_HANGAR_AIRSHAFT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_HANGAR_AIRSHAFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Fan.Warehouse");

    /// <summary><c>DA_ExtractionPoint_TBG_AirshaftSouth</c>.</summary>
    public static ExtractionPointBatch2Definition TBGAirshaftSouth { get; } = new(
        Name: "DA_ExtractionPoint_TBG_AirshaftSouth",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_AirshaftSouth",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_FOREST_AIRSHAFT",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_FOREST_AIRSHAFT_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Fan.Forest");

    /// <summary><c>DA_ExtractionPoint_TBG_HatchForest</c>.</summary>
    public static ExtractionPointBatch2Definition TBGHatchForest { get; } = new(
        Name: "DA_ExtractionPoint_TBG_HatchForest",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_HatchForest",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_BLUEGATE_WRECKAGEHATCH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BLUEGATE_WRECKAGEHATCH_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Reinforced");

    /// <summary><c>DA_ExtractionPoint_TBG_HatchMountains</c>.</summary>
    public static ExtractionPointBatch2Definition TBGHatchMountains { get; } = new(
        Name: "DA_ExtractionPoint_TBG_HatchMountains",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_HatchMountains",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_BLUEGATE_CONSTRUCTIONSITEHATCH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BLUEGATE_CONSTRUCTIONSITEHATCH_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Prefab");

    /// <summary><c>DA_ExtractionPoint_TBG_HatchSouth</c>.</summary>
    public static ExtractionPointBatch2Definition TBGHatchSouth { get; } = new(
        Name: "DA_ExtractionPoint_TBG_HatchSouth",
        DataAssetPackage: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_TBG_HatchSouth",
        TitleNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_BLUEGATE_OLIVEGROVEHATCH",
        DescriptionNamespace: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        DescriptionKey: "ID_EXTRACTIONPOINTS_BLUEGATE_OLIVEGROVEHATCH_DESC",
        DialogueTag: "DialogueBucketParameter.POI.Extraction.Hatch.Fragrant");

    /// <summary>All 25 extracted <c>DA_ExtractionPoint_*</c> definitions in batch 2.</summary>
    public static ImmutableArray<ExtractionPointBatch2Definition> All { get; } =
    [
        NorthComplex,
        OldBaron,
        OldTown,
        PumpHouse,
        RedLakeBalcony,
        RivenTidesCustomsElevator,
        RivenTidesHilltopHatch,
        RivenTidesSaltsweptHatch,
        RivenTidesSeasideElevator,
        RivenTidesWeighbridgeHatch,
        SpaceportElevatorCentral,
        SpaceportElevatorEast,
        SpaceportElevatorSouth,
        SpaceportElevatorWest,
        Spillway,
        Sunroof,
        SwampLift,
        Swampside,
        TBGAirshaftCentral,
        TBGAirshaftEast,
        TBGAirshaftNorth,
        TBGAirshaftSouth,
        TBGHatchForest,
        TBGHatchMountains,
        TBGHatchSouth,
    ];
}
