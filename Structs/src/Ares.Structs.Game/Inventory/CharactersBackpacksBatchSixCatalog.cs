using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a backpack charm (<c>DA_VP_BackpackCharm_*</c>) data asset
/// extracted from <c>next-batch-characters-backpacks-6.json</c>. Unresolved object-reference
/// import target paths and absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch6Definition(
    string Name,
    string DataAssetPackage,
    bool IsCharm,
    int StaticMeshImport,
    string? StaticMeshPath,
    bool? CanBeMerged);

/// <summary>
/// Characters backpacks batch 6 (25 packages / 25 complete exports: 25 charms; 42 remaining)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import targets and absent optional
/// fields remain explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchSixCatalog
{
    /// <summary><c>DA_VP_BackpackCharm_RomanOilLamp_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmRomanOilLamp01A { get; } = new(
        Name: "DA_VP_BackpackCharm_RomanOilLamp_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RomanOilLamp_01/DA_VP_BackpackCharm_RomanOilLamp_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_RubberDuck_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmRubberDuck01A { get; } = new(
        Name: "DA_VP_BackpackCharm_RubberDuck_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RubberDuck_01/DA_VP_BackpackCharm_RubberDuck_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_RubberDuck_02_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmRubberDuck02A { get; } = new(
        Name: "DA_VP_BackpackCharm_RubberDuck_02_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RubberDuck_01/DA_VP_BackpackCharm_RubberDuck_02_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SampleTube_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSampleTube01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SampleTube_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SampleTube_01/DA_VP_BackpackCharm_SampleTube_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_Sextant_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSextant01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Sextant_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Sextant_01/DA_VP_BackpackCharm_Sextant_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_Shears_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmShears01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Shears_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Shears_01/DA_VP_BackpackCharm_Shears_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SheriffBadge_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSheriffBadge01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SheriffBadge_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SheriffBadge_01/DA_VP_BackpackCharm_SheriffBadge_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_ShuttleKeyChain_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmShuttleKeyChain01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ShuttleKeyChain_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ShuttleKeyChain_01/DA_VP_BackpackCharm_ShuttleKeyChain_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SnowGlobe_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSnowGlobe01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SnowGlobe_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SnowGlobe_01/DA_VP_BackpackCharm_SnowGlobe_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: false);

    /// <summary><c>DA_VP_BackpackCharm_SoccerFinalsTicket_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSoccerFinalsTicket01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SoccerFinalsTicket_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SoccerFinalsTicket_01/DA_VP_BackpackCharm_SoccerFinalsTicket_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SodaCan_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSodaCan01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SodaCan_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SodaCan_01/DA_VP_BackpackCharm_SodaCan_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SpaceBlaster</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSpaceBlaster { get; } = new(
        Name: "DA_VP_BackpackCharm_SpaceBlaster",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SpaceGun_01/DA_VP_BackpackCharm_SpaceBlaster",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_SpottingScope_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSpottingScope01A { get; } = new(
        Name: "DA_VP_BackpackCharm_SpottingScope_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/SpottingScope_01/DA_VP_BackpackCharm_SpottingScope_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_Stapler_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmStapler01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Stapler_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Stapler_01/DA_VP_BackpackCharm_Stapler_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_Sundial</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmSundial { get; } = new(
        Name: "DA_VP_BackpackCharm_Sundial",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Sundial_01/DA_VP_BackpackCharm_Sundial",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_ChatteringTeeth</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmChatteringTeeth { get; } = new(
        Name: "DA_VP_BackpackCharm_ChatteringTeeth",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/TalkingTeeth_01/DA_VP_BackpackCharm_ChatteringTeeth",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: false);

    /// <summary><c>DA_VP_BackpackCharm_ToyPlane_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmToyPlane01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ToyPlane_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ToyPlane_01/DA_VP_BackpackCharm_ToyPlane_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_ToyRobot_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmToyRobot01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ToyRobot_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ToyRobot_01/DA_VP_BackpackCharm_ToyRobot_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_TrafficBand_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmTrafficBand01A { get; } = new(
        Name: "DA_VP_BackpackCharm_TrafficBand_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/TrafficBand_01/DA_VP_BackpackCharm_TrafficBand_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_TwigTrinket_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmTwigTrinket01A { get; } = new(
        Name: "DA_VP_BackpackCharm_TwigTrinket_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/TwigTrinket_01/DA_VP_BackpackCharm_TwigTrinket_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_VintageMic_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmVintageMic01A { get; } = new(
        Name: "DA_VP_BackpackCharm_VintageMic_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/VintageMic_01/DA_VP_BackpackCharm_VintageMic_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_VintageToyCar_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmVintageToyCar01A { get; } = new(
        Name: "DA_VP_BackpackCharm_VintageToyCar_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/VintageToyCar_01/DA_VP_BackpackCharm_VintageToyCar_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_CasettePlayer_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmCasettePlayer01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CasettePlayer_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Walkman_01/DA_VP_BackpackCharm_CasettePlayer_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_WaterBottle_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmWaterBottle01A { get; } = new(
        Name: "DA_VP_BackpackCharm_WaterBottle_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/WaterBottle_01/DA_VP_BackpackCharm_WaterBottle_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary><c>DA_VP_BackpackCharm_WhistleBundle_01_A</c>.</summary>
    public static CharactersBackpacksBatch6Definition CharmWhistleBundle01A { get; } = new(
        Name: "DA_VP_BackpackCharm_WhistleBundle_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/WhistleBundle_01/DA_VP_BackpackCharm_WhistleBundle_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null,
        CanBeMerged: null);

    /// <summary>All 25 extracted backpack charm definitions in batch 6.</summary>
    public static ImmutableArray<CharactersBackpacksBatch6Definition> All { get; } =
    [
        CharmRomanOilLamp01A,
        CharmRubberDuck01A,
        CharmRubberDuck02A,
        CharmSampleTube01A,
        CharmSextant01A,
        CharmShears01A,
        CharmSheriffBadge01A,
        CharmShuttleKeyChain01A,
        CharmSnowGlobe01A,
        CharmSoccerFinalsTicket01A,
        CharmSodaCan01A,
        CharmSpaceBlaster,
        CharmSpottingScope01A,
        CharmStapler01A,
        CharmSundial,
        CharmChatteringTeeth,
        CharmToyPlane01A,
        CharmToyRobot01A,
        CharmTrafficBand01A,
        CharmTwigTrinket01A,
        CharmVintageMic01A,
        CharmVintageToyCar01A,
        CharmCasettePlayer01A,
        CharmWaterBottle01A,
        CharmWhistleBundle01A
    ];
}
