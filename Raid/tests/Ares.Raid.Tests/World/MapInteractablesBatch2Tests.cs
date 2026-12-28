using Ares.Raid.World.Actors;

namespace Ares.Raid.Tests.World;

/// <summary>Focused unit tests for the extracted batch-2 extraction settings, world stations, and interactive doors.</summary>
public sealed class MapInteractablesBatch2Tests
{
    [Fact]
    public void Catalog_contains_expected_counts_and_lookups()
    {
        Assert.Equal(6, MapInteractablesBatch2Catalog.AllExtractionPointSettings.Count);
        Assert.Equal(5, MapInteractablesBatch2Catalog.AllWorldStations.Count);
        Assert.Equal(4, MapInteractablesBatch2Catalog.AllInteractiveDoors.Count);

        Assert.True(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings("DA_ExtractionPointSettings_MultiProbe", out ExtractionPointSettingsDefinition? multiProbe));
        Assert.NotNull(multiProbe);
        Assert.False(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings("DA_ExtractionPointSettings_Unknown", out _));

        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_TubeDeliveryStation", out WorldStationDefinition? tube));
        Assert.NotNull(tube);
        Assert.False(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_UnknownStation", out _));

        Assert.True(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_InteractiveSecurityDoor", out InteractiveDoorDefinition? door));
        Assert.NotNull(door);
        Assert.False(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_UnknownDoor", out _));
    }

    [Fact]
    public void Extraction_point_settings_match_decoded_values_and_preserve_nulls()
    {
        Assert.True(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings("DA_ExtractionPointSettings_Hatch", out ExtractionPointSettingsDefinition? hatch));
        Assert.Equal(
            new ExtractionPointSettingsDefinition(
                "DA_ExtractionPointSettings_Hatch",
                "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_Hatch",
                UnlockHoldDurationSeconds: 0,
                ExtractionHoldDurationSeconds: 0),
            hatch);

        Assert.True(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings("DA_ExtractionPointSettings_MetroPracticeRange", out ExtractionPointSettingsDefinition? practice));
        Assert.Equal(
            new ExtractionPointSettingsDefinition(
                "DA_ExtractionPointSettings_MetroPracticeRange",
                "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_MetroPracticeRange",
                DefaultTimeToExtractReadySeconds: 15),
            practice);

        Assert.True(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings("DA_ExtractionPointSettings_MultiProbe", out ExtractionPointSettingsDefinition? multiProbe));
        Assert.Equal(
            new ExtractionPointSettingsDefinition(
                "DA_ExtractionPointSettings_MultiProbe",
                "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPointSettings_MultiProbe",
                UnlockHoldDurationSeconds: 0,
                ExtractionHoldDurationSeconds: 0,
                DefaultExtractionTimeSeconds: 120,
                DeactivatedLightColor: new MapInteractableColor(1, 0.456411, 0, 1),
                ShutdownLightColor: new MapInteractableColor(1, 0.078187, 0, 1)),
            multiProbe);

        foreach (string name in new[]
        {
            "DA_ExtractionPointSettings_Elevator",
            "DA_ExtractionPointSettings_Metro",
            "DA_ExtractionPointSettings_VerticalFan",
        })
        {
            Assert.True(MapInteractablesBatch2Catalog.TryGetExtractionPointSettings(name, out ExtractionPointSettingsDefinition? emptyDef));
            Assert.NotNull(emptyDef);
            Assert.Null(emptyDef.UnlockHoldDurationSeconds);
            Assert.Null(emptyDef.ExtractionHoldDurationSeconds);
            Assert.Null(emptyDef.DefaultExtractionTimeSeconds);
            Assert.Null(emptyDef.DefaultTimeToExtractReadySeconds);
            Assert.Null(emptyDef.DeactivatedLightColor);
            Assert.Null(emptyDef.ShutdownLightColor);
        }
    }

    [Fact]
    public void World_stations_match_decoded_values_and_leave_radar_dish_null()
    {
        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_AEDStation", out WorldStationDefinition? aed));
        Assert.NotNull(aed);
        Assert.Equal("UI.HUD.Map.Markers.AED", aed.MapMarkerTag);
        Assert.Null(aed.DynamicLootTypeTag);

        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_PowerStation", out WorldStationDefinition? power));
        Assert.NotNull(power);
        Assert.Equal(false, power.MapMarkerVisible);
        Assert.Equal(["Carryable.FuelCell"], power.AcceptedCarryableTags);
        Assert.Equal(new MapInteractableVector3(27.108416693986353, 1.4210854715202004e-14, 3.3980911582762987), power.DropzoneRelativeLocation);

        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_RadarDish_01", out WorldStationDefinition? radar));
        Assert.Equal(
            new WorldStationDefinition(
                "BP_RadarDish_01",
                "/Game/Pioneer/Environment/Props/Interactables/RadarDish_01/BP_RadarDish_01"),
            radar);

        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_ColonySupplyStation_A1", out WorldStationDefinition? colony));
        Assert.NotNull(colony);
        Assert.Equal("Loot.Activity.ColonyDrop", colony.DynamicLootTypeTag);
        Assert.Equal(0, colony.ItemSourceOrigin);
        Assert.Equal(["Carryable.ColonyFieldCrate"], colony.AcceptedCarryableTags);
        Assert.Equal(new MapInteractableColor(0.045849, 1, 0.025666, 2), colony.ActivatedLightColor);
        Assert.Equal(new MapInteractableColor(0.973958, 0.005073, 0.005073, 1), colony.WarningLightColor);

        Assert.True(MapInteractablesBatch2Catalog.TryGetWorldStation("BP_TubeDeliveryStation", out WorldStationDefinition? tube));
        Assert.NotNull(tube);
        Assert.Equal("UI.HUD.Map.Markers.TubeDeliveryStation", tube.MapMarkerTag);
        Assert.Equal("Loot.Activity.TubeDelivery", tube.DynamicLootTypeTag);
        Assert.Equal(9, tube.ItemSourceOrigin);
        Assert.Equal(new MapInteractableVector3(50, 0, 200), tube.PingSoundLocation);
    }

    [Fact]
    public void Interactive_doors_match_decoded_values_and_leave_event_bunker_null()
    {
        Assert.True(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_InteractiveDoor_Base", out InteractiveDoorDefinition? baseDoor));
        Assert.NotNull(baseDoor);
        Assert.Equal(new MapInteractableColor(1, 0.878431, 0.752941, 1), baseDoor.DefaultStateLampColor);
        Assert.Null(baseDoor.InteractionAngleMultiplier);

        Assert.True(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_InteractiveDoor_ElevatorDoor", out InteractiveDoorDefinition? elevator));
        Assert.NotNull(elevator);
        Assert.Equal(false, elevator.StartAsPowered);
        Assert.Equal(false, elevator.TryOpenWhenActivationSignaled);
        Assert.Equal(true, elevator.EquipRaiderToolDuringBreachInitialization);
        Assert.Equal(new MapInteractableVector3(-62.5, 0, 162.5), elevator.OpenCloseExteriorRelativeLocation);

        Assert.True(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_InteractiveDoor_EventBunker", out InteractiveDoorDefinition? bunker));
        Assert.Equal(
            new InteractiveDoorDefinition(
                "BP_InteractiveDoor_EventBunker",
                "/Game/Pioneer/Interactables/Doors/BP_InteractiveDoor_EventBunker"),
            bunker);

        Assert.True(MapInteractablesBatch2Catalog.TryGetInteractiveDoor("BP_InteractiveSecurityDoor", out InteractiveDoorDefinition? security));
        Assert.NotNull(security);
        Assert.Equal(true, security.EquipRaiderToolDuringBreachInitialization);
        Assert.Equal(0.4, security.InteractionAngleMultiplier);
        Assert.Equal(new MapInteractableVector3(-1.6650854917088509e-07, 0, 115), security.BreachRelativeLocation);
        Assert.Equal(new MapInteractableVector3(380.210787415348, -49.850247187541356, 135.80788), security.OpenCloseExteriorRelativeLocation);
        Assert.Equal(new MapInteractableVector3(380.29700794696925, 48.23045611615881, 135.80788000337282), security.OpenCloseInteriorRelativeLocation);
        Assert.Equal(new MapInteractableVector3(378.9887542111356, -49.77995192662221, 127.9636253024468), security.UnlockExteriorRelativeLocation);
    }
}
