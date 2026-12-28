using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Structs.Tests.Game;

/// <summary>Focused unit tests for the 6 verified map interactables from <c>next-batch-map-interactables.json</c>.</summary>
public sealed class MapInteractablesBatch1DefinitionsTests
{
    [Fact]
    public void Extraction_counts_match_next_batch_map_interactables()
    {
        Assert.Equal(29, MapInteractablesBatch1Catalog.TotalExports);
        Assert.Equal(11, MapInteractablesBatch1Catalog.DecodedExports);
    }

    [Fact]
    public void Extraction_point_metadata_matches_verified_values()
    {
        ExtractionPointMetadataDefinition generic = MapInteractablesBatch1Catalog.ExtractionPointGeneric;
        Assert.Equal("/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Generic", generic.Package);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping", generic.TitleStringTable);
        Assert.Equal("ID_PING_EXTRACTION_POINT", generic.TitleKey);
        Assert.Equal("DialogueBucketParameter.POI.Extraction", generic.DialogueTag);

        ExtractionPointMetadataDefinition onboarding = MapInteractablesBatch1Catalog.ExtractionPointOnboardingLevel;
        Assert.Equal("/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_OnboardingLevel", onboarding.Package);
        Assert.Equal("/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints", onboarding.TitleStringTable);
        Assert.Equal("ID_EXTRACTIONPOINTS_ONBOARDINGLEVEL", onboarding.TitleKey);
        Assert.Null(onboarding.DialogueTag);
    }

    [Fact]
    public void Outpost_furniture_definitions_match_verified_values()
    {
        OutpostFurnitureDefinition chest = MapInteractablesBatch1Catalog.ConsoleChest01A;
        Assert.Equal(1, chest.ItemType);
        Assert.Equal("/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/BP_ConsoleChest_01_A_Outpost.BP_ConsoleChest_01_A_Outpost_C", chest.ActorClass);
        Assert.Null(chest.MeshPath);
        Assert.Equal(new Vector3D(27, 0, 0), chest.OffsetTranslation);
        Assert.Equal(new Vector3D(-0.9, 0, 0), chest.SlotAlignment);
        Assert.Equal(5, chest.RandomYawRange);
        Assert.Equal(5, chest.Tags.Length);
        Assert.Equal(2, chest.DevelopmentAvailability);

        OutpostFurnitureDefinition console = MapInteractablesBatch1Catalog.OfferingsConsole;
        Assert.Null(console.ItemType);
        Assert.Null(console.ActorClass);
        Assert.Equal("/Game/Pioneer/Environment/Props/FrontEnd/SoulsOffering/CraneConsole_01/SM_CraneConsole_01_A.SM_CraneConsole_01_A", console.MeshPath);
        Assert.Null(console.OffsetTranslation);
        Assert.Null(console.SlotAlignment);
        Assert.Null(console.RandomYawRange);
        Assert.Equal(5, console.Tags.Length);
        Assert.Equal(2, console.DevelopmentAvailability);
    }

    [Fact]
    public void Tube_request_terminal_matches_verified_values_and_leaves_undecoded_null()
    {
        TubeRequestTerminalDefinition terminal = MapInteractablesBatch1Catalog.TubeRequestTerminal;
        Assert.Equal("/Game/Pioneer/Environment/Props/Interactables/TubeDelivery_01/BP_TubeRequestTerminal", terminal.Package);
        Assert.Equal(10, terminal.DeliveryTimeSeconds);
        Assert.Equal("UI.HUD.Map.Markers.TubeRequestTerminal", terminal.MapMarkerTag);
        Assert.Equal(-37, terminal.PingInfoDataAssetRef);
        Assert.Null(terminal.AiNoiseEventComponent);
        Assert.Null(terminal.RequestInteraction);
        Assert.Null(terminal.MeshComponent);
        Assert.Null(terminal.SimpleConstructionScript);
    }

    [Fact]
    public void Power_switch_breaker_2_matches_verified_values_and_leaves_undecoded_null()
    {
        PowerSwitchBreakerDefinition breaker = MapInteractablesBatch1Catalog.PowerSwitchBreaker2;
        Assert.Equal("/Game/Pioneer/Interactables/PoweredDevices/BP_PowerSwitch_Breaker_2", breaker.Package);
        Assert.Equal(new LinearColorRgba(0.122139, 0.737911, 0.122139, 1), breaker.EngagedColor);
        Assert.Equal(new LinearColorRgba(0.806952, 0.05448, 0.05448, 1), breaker.DisengagedColor);
        Assert.Equal(new Vector3D(42.387947, 0, 185.282318), breaker.IdleSoundPosition);
        Assert.Equal(2, breaker.SwitchMeshToUse.Length);
        Assert.Equal(new SwitchMeshEntry("ESwitchTypeToUse::Short", -47), breaker.SwitchMeshToUse[0]);
        Assert.Equal(new SwitchMeshEntry("ESwitchTypeToUse::Tall", -48), breaker.SwitchMeshToUse[1]);
        Assert.Null(breaker.SwitchMeshAnimationComponent);
        Assert.Null(breaker.ActivationInteraction);
        Assert.Null(breaker.SpotLightComponent);
        Assert.Null(breaker.SimpleConstructionScript);
        Assert.Null(breaker.MeshComponent);
    }
}
