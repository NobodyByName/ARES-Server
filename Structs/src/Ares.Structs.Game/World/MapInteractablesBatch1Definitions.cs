using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>Verified RGBA linear color value extracted from a cooked Blueprint export.</summary>
/// <param name="R">Red channel.</param>
/// <param name="G">Green channel.</param>
/// <param name="B">Blue channel.</param>
/// <param name="A">Alpha channel.</param>
public sealed record LinearColorRgba(double R, double G, double B, double A);

/// <summary>Verified <c>ExtractionPointDataAsset</c> metadata definition.</summary>
/// <param name="Package">Unreal package path of the data asset.</param>
/// <param name="TitleStringTable">String table package path for <c>TitleText</c>.</param>
/// <param name="TitleKey">String table key for <c>TitleText</c>.</param>
/// <param name="DialogueTag">Optional <c>DialogueTag</c> when serialized, or null otherwise.</param>
public sealed record ExtractionPointMetadataDefinition(
    string Package,
    string TitleStringTable,
    string TitleKey,
    string? DialogueTag);

/// <summary>Verified <c>OutpostFurnitureDataAsset</c> definition.</summary>
/// <param name="Package">Unreal package path of the data asset.</param>
/// <param name="ItemType">Serialized <c>ItemType</c> enum value, or null when not serialized.</param>
/// <param name="ActorClass">Blueprint actor class path, or null when not serialized.</param>
/// <param name="MeshPath">Static mesh path, or null when not serialized.</param>
/// <param name="OffsetTranslation">Serialized <c>OffsetTransform.Translation</c>, or null when not serialized.</param>
/// <param name="SlotAlignment">Serialized <c>SlotAlignment</c>, or null when not serialized.</param>
/// <param name="RandomYawRange">Serialized <c>RandomYawRange</c>, or null when not serialized.</param>
/// <param name="Tags">Gameplay tags applied to the furniture item.</param>
/// <param name="DevelopmentAvailability">Serialized <c>DevelopmentAvailability</c> enum value.</param>
public sealed record OutpostFurnitureDefinition(
    string Package,
    int? ItemType,
    string? ActorClass,
    string? MeshPath,
    Vector3D? OffsetTranslation,
    Vector3D? SlotAlignment,
    double? RandomYawRange,
    ImmutableArray<string> Tags,
    int DevelopmentAvailability);

/// <summary>Verified <c>BP_TubeRequestTerminal</c> definition; undecoded exports remain explicitly null.</summary>
/// <param name="Package">Unreal package path of the Blueprint.</param>
/// <param name="DeliveryTimeSeconds">Verified <c>DeliveryTime</c> in seconds.</param>
/// <param name="MapMarkerTag">Verified <c>ClientMapMarkerComponent.Tag</c>.</param>
/// <param name="PingInfoDataAssetRef">Serialized import reference index for <c>PingInfoComponent.PingInfoDataAsset</c>.</param>
/// <param name="AiNoiseEventComponent">Undecoded (<c>EmbarkComponentSelection</c>); left null.</param>
/// <param name="RequestInteraction">Undecoded (<c>EmbarkComponentSelection</c>); left null.</param>
/// <param name="MeshComponent">Undecoded (<c>StaticMeshComponent</c>); left null.</param>
/// <param name="SimpleConstructionScript">Undecoded (<c>SimpleConstructionScript</c>); left null.</param>
public sealed record TubeRequestTerminalDefinition(
    string Package,
    double DeliveryTimeSeconds,
    string MapMarkerTag,
    int PingInfoDataAssetRef,
    string? AiNoiseEventComponent,
    string? RequestInteraction,
    string? MeshComponent,
    string? SimpleConstructionScript);

/// <summary>Verified <c>SwitchMeshToUse</c> entry extracted from <c>BP_PowerSwitch_Breaker_2</c>.</summary>
/// <param name="SwitchType">Serialized <c>ESwitchTypeToUse</c> enum name.</param>
/// <param name="ObjectReferenceValue">Serialized object reference index.</param>
public sealed record SwitchMeshEntry(string SwitchType, int ObjectReferenceValue);

/// <summary>Verified <c>BP_PowerSwitch_Breaker_2</c> definition; undecoded exports remain explicitly null.</summary>
/// <param name="Package">Unreal package path of the Blueprint.</param>
/// <param name="EngagedColor">Verified <c>EngagedColor</c> RGBA.</param>
/// <param name="DisengagedColor">Verified <c>DisengagedColor</c> RGBA.</param>
/// <param name="IdleSoundPosition">Verified <c>IdleSoundPosition</c> vector.</param>
/// <param name="SwitchMeshToUse">Verified <c>SwitchMeshToUse</c> entries.</param>
/// <param name="SwitchMeshAnimationComponent">Undecoded (<c>EmbarkComponentSelection</c>); left null.</param>
/// <param name="ActivationInteraction">Undecoded (<c>EmbarkComponentSelection</c>); left null.</param>
/// <param name="SpotLightComponent">Undecoded (<c>SpotLightComponent</c>); left null.</param>
/// <param name="SimpleConstructionScript">Undecoded (<c>SimpleConstructionScript</c>); left null.</param>
/// <param name="MeshComponent">Undecoded (<c>StaticMeshComponent</c>); left null.</param>
public sealed record PowerSwitchBreakerDefinition(
    string Package,
    LinearColorRgba EngagedColor,
    LinearColorRgba DisengagedColor,
    Vector3D IdleSoundPosition,
    ImmutableArray<SwitchMeshEntry> SwitchMeshToUse,
    string? SwitchMeshAnimationComponent,
    string? ActivationInteraction,
    string? SpotLightComponent,
    string? SimpleConstructionScript,
    string? MeshComponent);

/// <summary>
/// Verified definitions for the 6 extracted map interactables in <c>next-batch-map-interactables.json</c>
/// (Arc Raiders 2.3.0 / UE 5.7.4 / CL1438640; 11/29 exports decoded; all undecoded exports explicitly null).
/// </summary>
public static class MapInteractablesBatch1Catalog
{
    /// <summary>Total export count recorded in <c>next-batch-map-interactables.json</c>.</summary>
    public const int TotalExports = 29;

    /// <summary>Decoded export count recorded in <c>next-batch-map-interactables.json</c>.</summary>
    public const int DecodedExports = 11;

    /// <summary>Verified <c>DA_ExtractionPoint_Generic</c> metadata.</summary>
    public static ExtractionPointMetadataDefinition ExtractionPointGeneric { get; } = new ExtractionPointMetadataDefinition(
        Package: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_Generic",
        TitleStringTable: "/Game/Pioneer/UI/Localization/ST_Ping.ST_Ping",
        TitleKey: "ID_PING_EXTRACTION_POINT",
        DialogueTag: "DialogueBucketParameter.POI.Extraction");

    /// <summary>Verified <c>DA_ExtractionPoint_OnboardingLevel</c> metadata.</summary>
    public static ExtractionPointMetadataDefinition ExtractionPointOnboardingLevel { get; } = new ExtractionPointMetadataDefinition(
        Package: "/Game/Pioneer/Core/Gameplay/ExtractionPoints/DA_ExtractionPoint_OnboardingLevel",
        TitleStringTable: "/Game/Pioneer/UI/Localization/ST_ExtractionPoints.ST_ExtractionPoints",
        TitleKey: "ID_EXTRACTIONPOINTS_ONBOARDINGLEVEL",
        DialogueTag: null);

    /// <summary>Verified <c>DA_OutpostFurniture_ConsoleChest_01_A</c> definition.</summary>
    public static OutpostFurnitureDefinition ConsoleChest01A { get; } = new OutpostFurnitureDefinition(
        Package: "/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/DA_OutpostFurniture_ConsoleChest_01_A",
        ItemType: 1,
        ActorClass: "/Game/Pioneer/Items/Outpost/Furniture/ConsoleChest_01_A/BP_ConsoleChest_01_A_Outpost.BP_ConsoleChest_01_A_Outpost_C",
        MeshPath: null,
        OffsetTranslation: new Vector3D(27, 0, 0),
        SlotAlignment: new Vector3D(-0.9, 0, 0),
        RandomYawRange: 5,
        Tags:
        [
            "Outpost.ItemType.Furniture.Floor",
            "Outpost.Furniture.Cabinet",
            "Outpost.ItemSize.X.50",
            "Outpost.ItemSize.Y.300",
            "Online.Release.2.0",
        ],
        DevelopmentAvailability: 2);

    /// <summary>Verified <c>DA_OutpostFurniture_OfferingsConsole</c> definition.</summary>
    public static OutpostFurnitureDefinition OfferingsConsole { get; } = new OutpostFurnitureDefinition(
        Package: "/Game/Pioneer/Items/Outpost/Furniture/OfferingsConsole/DA_OutpostFurniture_OfferingsConsole",
        ItemType: null,
        ActorClass: null,
        MeshPath: "/Game/Pioneer/Environment/Props/FrontEnd/SoulsOffering/CraneConsole_01/SM_CraneConsole_01_A.SM_CraneConsole_01_A",
        OffsetTranslation: null,
        SlotAlignment: null,
        RandomYawRange: null,
        Tags:
        [
            "Outpost.ItemType.Furniture.Floor",
            "Outpost.Furniture.Table",
            "Online.Release.2.3",
            "Outpost.ItemSize.X.100",
            "Outpost.ItemSize.Y.200",
        ],
        DevelopmentAvailability: 2);

    /// <summary>Verified <c>BP_TubeRequestTerminal</c> definition.</summary>
    public static TubeRequestTerminalDefinition TubeRequestTerminal { get; } = new TubeRequestTerminalDefinition(
        Package: "/Game/Pioneer/Environment/Props/Interactables/TubeDelivery_01/BP_TubeRequestTerminal",
        DeliveryTimeSeconds: 10,
        MapMarkerTag: "UI.HUD.Map.Markers.TubeRequestTerminal",
        PingInfoDataAssetRef: -37,
        AiNoiseEventComponent: null,
        RequestInteraction: null,
        MeshComponent: null,
        SimpleConstructionScript: null);

    /// <summary>Verified <c>BP_PowerSwitch_Breaker_2</c> definition.</summary>
    public static PowerSwitchBreakerDefinition PowerSwitchBreaker2 { get; } = new PowerSwitchBreakerDefinition(
        Package: "/Game/Pioneer/Interactables/PoweredDevices/BP_PowerSwitch_Breaker_2",
        EngagedColor: new LinearColorRgba(0.122139, 0.737911, 0.122139, 1),
        DisengagedColor: new LinearColorRgba(0.806952, 0.05448, 0.05448, 1),
        IdleSoundPosition: new Vector3D(42.387947, 0, 185.282318),
        SwitchMeshToUse:
        [
            new SwitchMeshEntry("ESwitchTypeToUse::Short", -47),
            new SwitchMeshEntry("ESwitchTypeToUse::Tall", -48),
        ],
        SwitchMeshAnimationComponent: null,
        ActivationInteraction: null,
        SpotLightComponent: null,
        SimpleConstructionScript: null,
        MeshComponent: null);
}
