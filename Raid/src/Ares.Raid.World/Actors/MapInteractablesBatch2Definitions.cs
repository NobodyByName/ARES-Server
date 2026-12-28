namespace Ares.Raid.World.Actors;

/// <summary>Extracted linear RGBA color values.</summary>
/// <param name="Red">Red channel value.</param>
/// <param name="Green">Green channel value.</param>
/// <param name="Blue">Blue channel value.</param>
/// <param name="Alpha">Alpha channel value.</param>
public sealed record MapInteractableColor(double Red, double Green, double Blue, double Alpha);

/// <summary>Extracted 3D relative vector values in centimetres.</summary>
/// <param name="X">X coordinate.</param>
/// <param name="Y">Y coordinate.</param>
/// <param name="Z">Z coordinate.</param>
public sealed record MapInteractableVector3(double X, double Y, double Z);

/// <summary>
/// Verified extraction point settings derived from <c>next-batch-map-interactables-2.json</c>.
/// Properties absent from a data asset remain null rather than receiving guessed defaults.
/// </summary>
/// <param name="TechnicalName">Extraction point settings data-asset name.</param>
/// <param name="AssetPath">Package path in the game archive.</param>
/// <param name="UnlockHoldDurationSeconds">Verified <c>UnlockHoldDuration</c> in seconds, or null when absent.</param>
/// <param name="ExtractionHoldDurationSeconds">Verified <c>ExtractionHoldDuration</c> in seconds, or null when absent.</param>
/// <param name="DefaultExtractionTimeSeconds">Verified <c>DefaultExtractionTime</c> in seconds, or null when absent.</param>
/// <param name="DefaultTimeToExtractReadySeconds">Verified <c>DefaultTimeToExtractReady</c> in seconds, or null when absent.</param>
/// <param name="DeactivatedLightColor">Verified <c>DeactivatedLightColor</c> RGBA tuple, or null when absent.</param>
/// <param name="ShutdownLightColor">Verified <c>ShutdownLightColor</c> RGBA tuple, or null when absent.</param>
public sealed record ExtractionPointSettingsDefinition(
    string TechnicalName,
    string AssetPath,
    double? UnlockHoldDurationSeconds = null,
    double? ExtractionHoldDurationSeconds = null,
    double? DefaultExtractionTimeSeconds = null,
    double? DefaultTimeToExtractReadySeconds = null,
    MapInteractableColor? DeactivatedLightColor = null,
    MapInteractableColor? ShutdownLightColor = null);

/// <summary>
/// Verified world station blueprint properties derived from <c>next-batch-map-interactables-2.json</c>.
/// Properties absent or undecoded (such as <c>BP_RadarDish_01</c>) remain null.
/// </summary>
/// <param name="TechnicalName">Station blueprint technical name.</param>
/// <param name="AssetPath">Package path in the game archive.</param>
/// <param name="MapMarkerVisible">Verified <c>ClientMapMarkerComponent.bIsVisible</c>, or null when absent.</param>
/// <param name="MapMarkerTag">Verified map marker gameplay tag, or null when absent.</param>
/// <param name="DynamicLootTypeTag">Verified dynamic loot type gameplay tag, or null when absent.</param>
/// <param name="ItemSourceOrigin">Verified numeric <c>ItemSourceOrigin</c>/<c>ItemSource</c>, or null when absent.</param>
/// <param name="AcceptedCarryableTags">Verified accepted carryable tags on <c>DropzoneComponent</c>, or null when absent.</param>
/// <param name="DropzoneRelativeLocation">Verified <c>DropzoneComponent.RelativeLocation</c>, or null when absent.</param>
/// <param name="PingSoundLocation">Verified <c>PingSoundLocation</c>, or null when absent.</param>
/// <param name="ActivatedLightColor">Verified <c>ActivatedLightColor</c> RGBA tuple, or null when absent.</param>
/// <param name="WarningLightColor">Verified <c>WarningLightColor</c> RGBA tuple, or null when absent.</param>
public sealed record WorldStationDefinition(
    string TechnicalName,
    string AssetPath,
    bool? MapMarkerVisible = null,
    string? MapMarkerTag = null,
    string? DynamicLootTypeTag = null,
    int? ItemSourceOrigin = null,
    IReadOnlyList<string>? AcceptedCarryableTags = null,
    MapInteractableVector3? DropzoneRelativeLocation = null,
    MapInteractableVector3? PingSoundLocation = null,
    MapInteractableColor? ActivatedLightColor = null,
    MapInteractableColor? WarningLightColor = null);

/// <summary>
/// Verified interactive door blueprint properties derived from <c>next-batch-map-interactables-2.json</c>.
/// Properties absent or undecoded remain null rather than receiving guessed defaults.
/// </summary>
/// <param name="TechnicalName">Door blueprint technical name.</param>
/// <param name="AssetPath">Package path in the game archive.</param>
/// <param name="DefaultStateLampColor">Verified <c>DefaultStateLampColor</c> RGBA tuple, or null when absent.</param>
/// <param name="StartAsPowered">Verified <c>bStartAsPowered</c>, or null when absent.</param>
/// <param name="TryOpenWhenActivationSignaled">Verified <c>bTryOpenWhenActivationSignaled</c>, or null when absent.</param>
/// <param name="EquipRaiderToolDuringBreachInitialization">Verified <c>BreachInteraction.bEquipRaiderToolDuringInitialization</c>, or null when absent.</param>
/// <param name="InteractionAngleMultiplier">Verified <c>InteractionAngleMultiplier</c>, or null when absent.</param>
/// <param name="BreachRelativeLocation">Verified <c>BreachInteraction.RelativeLocation</c>, or null when absent.</param>
/// <param name="OpenCloseExteriorRelativeLocation">Verified <c>OpenCloseInteraction_Exterior.RelativeLocation</c>, or null when absent.</param>
/// <param name="OpenCloseInteriorRelativeLocation">Verified <c>OpenCloseInteraction_Interior.RelativeLocation</c>, or null when absent.</param>
/// <param name="UnlockExteriorRelativeLocation">Verified <c>UnlockingInteraction_Exterior.RelativeLocation</c>, or null when absent.</param>
public sealed record InteractiveDoorDefinition(
    string TechnicalName,
    string AssetPath,
    MapInteractableColor? DefaultStateLampColor = null,
    bool? StartAsPowered = null,
    bool? TryOpenWhenActivationSignaled = null,
    bool? EquipRaiderToolDuringBreachInitialization = null,
    double? InteractionAngleMultiplier = null,
    MapInteractableVector3? BreachRelativeLocation = null,
    MapInteractableVector3? OpenCloseExteriorRelativeLocation = null,
    MapInteractableVector3? OpenCloseInteriorRelativeLocation = null,
    MapInteractableVector3? UnlockExteriorRelativeLocation = null);

/// <summary>
/// Catalog of verified extraction point settings, world stations, and interactive doors
/// extracted in <c>next-batch-map-interactables-2.json</c>.
/// </summary>
public static class MapInteractablesBatch2Catalog
{
    private const string ExtractionElevatorName = "DA_ExtractionPointSettings_Elevator";
    private const string ExtractionHatchName = "DA_ExtractionPointSettings_Hatch";
    private const string ExtractionMetroName = "DA_ExtractionPointSettings_Metro";
    private const string ExtractionMetroPracticeRangeName = "DA_ExtractionPointSettings_MetroPracticeRange";
    private const string ExtractionMultiProbeName = "DA_ExtractionPointSettings_MultiProbe";
    private const string ExtractionVerticalFanName = "DA_ExtractionPointSettings_VerticalFan";

    private const string AedStationName = "BP_AEDStation";
    private const string PowerStationName = "BP_PowerStation";
    private const string RadarDishName = "BP_RadarDish_01";
    private const string ColonySupplyStationName = "BP_ColonySupplyStation_A1";
    private const string TubeDeliveryStationName = "BP_TubeDeliveryStation";

    private const string InteractiveDoorBaseName = "BP_InteractiveDoor_Base";
    private const string InteractiveDoorElevatorName = "BP_InteractiveDoor_ElevatorDoor";
    private const string InteractiveDoorEventBunkerName = "BP_InteractiveDoor_EventBunker";
    private const string InteractiveSecurityDoorName = "BP_InteractiveSecurityDoor";

    private static readonly IReadOnlyList<ExtractionPointSettingsDefinition> s_extractionSettingsList =
    [
        new(
            TechnicalName: ExtractionElevatorName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_Elevator"),
        new(
            TechnicalName: ExtractionHatchName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_Hatch",
            UnlockHoldDurationSeconds: 0,
            ExtractionHoldDurationSeconds: 0),
        new(
            TechnicalName: ExtractionMetroName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_Metro"),
        new(
            TechnicalName: ExtractionMetroPracticeRangeName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_MetroPracticeRange",
            DefaultTimeToExtractReadySeconds: 15),
        new(
            TechnicalName: ExtractionMultiProbeName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_MultiProbe",
            UnlockHoldDurationSeconds: 0,
            ExtractionHoldDurationSeconds: 0,
            DefaultExtractionTimeSeconds: 120,
            DeactivatedLightColor: new MapInteractableColor(1, 0.456411, 0, 1),
            ShutdownLightColor: new MapInteractableColor(1, 0.078187, 0, 1)),
        new(
            TechnicalName: ExtractionVerticalFanName,
            AssetPath: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_VerticalFan"),
    ];

    private static readonly IReadOnlyList<WorldStationDefinition> s_worldStationsList =
    [
        new(
            TechnicalName: AedStationName,
            AssetPath: "/Game/Pioneer/Environment/Props/Interactables/AED_01/BP_AEDStation",
            MapMarkerTag: "UI.HUD.Map.Markers.AED"),
        new(
            TechnicalName: PowerStationName,
            AssetPath: "/Game/Pioneer/Environment/Props/Interactables/PowerStation_01/BP_PowerStation",
            MapMarkerVisible: false,
            AcceptedCarryableTags: ["Carryable.FuelCell"],
            DropzoneRelativeLocation: new MapInteractableVector3(27.108416693986353, 1.4210854715202004e-14, 3.3980911582762987)),
        new(
            TechnicalName: RadarDishName,
            AssetPath: "/Game/Pioneer/Environment/Props/Interactables/RadarDish_01/BP_RadarDish_01"),
        new(
            TechnicalName: ColonySupplyStationName,
            AssetPath: "/Game/Pioneer/Environment/Props/Interactables/SupplyStationColony_01/BP_ColonySupplyStation_A1",
            DynamicLootTypeTag: "Loot.Activity.ColonyDrop",
            ItemSourceOrigin: 0,
            AcceptedCarryableTags: ["Carryable.ColonyFieldCrate"],
            DropzoneRelativeLocation: new MapInteractableVector3(0, 27.440861, 71.791309),
            ActivatedLightColor: new MapInteractableColor(0.045849, 1, 0.025666, 2),
            WarningLightColor: new MapInteractableColor(0.973958, 0.005073, 0.005073, 1)),
        new(
            TechnicalName: TubeDeliveryStationName,
            AssetPath: "/Game/Pioneer/Environment/Props/Interactables/TubeDelivery_01/BP_TubeDeliveryStation",
            MapMarkerTag: "UI.HUD.Map.Markers.TubeDeliveryStation",
            DynamicLootTypeTag: "Loot.Activity.TubeDelivery",
            ItemSourceOrigin: 9,
            PingSoundLocation: new MapInteractableVector3(50, 0, 200)),
    ];

    private static readonly IReadOnlyList<InteractiveDoorDefinition> s_interactiveDoorsList =
    [
        new(
            TechnicalName: InteractiveDoorBaseName,
            AssetPath: "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_Base",
            DefaultStateLampColor: new MapInteractableColor(1, 0.878431, 0.752941, 1)),
        new(
            TechnicalName: InteractiveDoorElevatorName,
            AssetPath: "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_ElevatorDoor",
            StartAsPowered: false,
            TryOpenWhenActivationSignaled: false,
            EquipRaiderToolDuringBreachInitialization: true,
            BreachRelativeLocation: new MapInteractableVector3(-1.6650854917088509e-07, 0, 0),
            OpenCloseExteriorRelativeLocation: new MapInteractableVector3(-62.5, 0, 162.5),
            UnlockExteriorRelativeLocation: new MapInteractableVector3(-85.98333868145792, -18.168595905784063, 16.323423462294894)),
        new(
            TechnicalName: InteractiveDoorEventBunkerName,
            AssetPath: "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_EventBunker"),
        new(
            TechnicalName: InteractiveSecurityDoorName,
            AssetPath: "/Game/Pioneer/Interactables/Doors/BP_InteractiveSecurityDoor",
            EquipRaiderToolDuringBreachInitialization: true,
            InteractionAngleMultiplier: 0.4,
            BreachRelativeLocation: new MapInteractableVector3(-1.6650854917088509e-07, 0, 115),
            OpenCloseExteriorRelativeLocation: new MapInteractableVector3(380.210787415348, -49.850247187541356, 135.80788),
            OpenCloseInteriorRelativeLocation: new MapInteractableVector3(380.29700794696925, 48.23045611615881, 135.80788000337282),
            UnlockExteriorRelativeLocation: new MapInteractableVector3(378.9887542111356, -49.77995192662221, 127.9636253024468)),
    ];

    private static readonly Dictionary<string, ExtractionPointSettingsDefinition> s_extractionSettingsByName =
        s_extractionSettingsList.ToDictionary(static d => d.TechnicalName, StringComparer.Ordinal);

    private static readonly Dictionary<string, WorldStationDefinition> s_worldStationsByName =
        s_worldStationsList.ToDictionary(static d => d.TechnicalName, StringComparer.Ordinal);

    private static readonly Dictionary<string, InteractiveDoorDefinition> s_interactiveDoorsByName =
        s_interactiveDoorsList.ToDictionary(static d => d.TechnicalName, StringComparer.Ordinal);

    /// <summary>Gets all six extracted extraction point settings definitions.</summary>
    public static IReadOnlyList<ExtractionPointSettingsDefinition> AllExtractionPointSettings => s_extractionSettingsList;

    /// <summary>Gets all five extracted world station definitions.</summary>
    public static IReadOnlyList<WorldStationDefinition> AllWorldStations => s_worldStationsList;

    /// <summary>Gets all four extracted interactive door definitions.</summary>
    public static IReadOnlyList<InteractiveDoorDefinition> AllInteractiveDoors => s_interactiveDoorsList;

    /// <summary>Attempts to look up an extraction point settings definition by technical name.</summary>
    /// <param name="technicalName">Data-asset technical name.</param>
    /// <param name="definition">Matched definition when found.</param>
    /// <returns><c>true</c> if the technical name exists in the catalog.</returns>
    public static bool TryGetExtractionPointSettings(string technicalName, out ExtractionPointSettingsDefinition? definition)
        => s_extractionSettingsByName.TryGetValue(technicalName, out definition);

    /// <summary>Attempts to look up a world station definition by technical name.</summary>
    /// <param name="technicalName">Blueprint technical name.</param>
    /// <param name="definition">Matched definition when found.</param>
    /// <returns><c>true</c> if the technical name exists in the catalog.</returns>
    public static bool TryGetWorldStation(string technicalName, out WorldStationDefinition? definition)
        => s_worldStationsByName.TryGetValue(technicalName, out definition);

    /// <summary>Attempts to look up an interactive door definition by technical name.</summary>
    /// <param name="technicalName">Blueprint technical name.</param>
    /// <param name="definition">Matched definition when found.</param>
    /// <returns><c>true</c> if the technical name exists in the catalog.</returns>
    public static bool TryGetInteractiveDoor(string technicalName, out InteractiveDoorDefinition? definition)
        => s_interactiveDoorsByName.TryGetValue(technicalName, out definition);
}
