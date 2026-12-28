using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for a backpack charm (<c>DA_VP_BackpackCharm_*</c>) data asset
/// extracted from <c>next-batch-characters-backpacks-4.json</c>. Unresolved object-reference
/// import target paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch4Definition(
    string Name,
    string DataAssetPackage,
    bool IsCharm,
    int StaticMeshImport,
    string? StaticMeshPath);

/// <summary>
/// Characters backpacks batch 4 (25 packages / 25 complete exports: 25 charms)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import targets remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchFourCatalog
{
    /// <summary><c>DA_VP_BackpackCharm_CactusPot_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCactusPot01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CactusPot_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/CactusPot_01/DA_VP_BackpackCharm_CactusPot_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_CannedTomatoes_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCannedTomatoes01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CannedTomatoes_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/CannedTomatoes_01/DA_VP_BackpackCharm_CannedTomatoes_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_CarFreshner_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCarFreshner01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CarFreshner_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/CarFreshner_01/DA_VP_BackpackCharm_CarFreshner_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Cassette_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCassette01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Cassette_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Cassette_01/DA_VP_BackpackCharm_Cassette_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Hatchlingchick</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmHatchlingchick { get; } = new(
        Name: "DA_VP_BackpackCharm_Hatchlingchick",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ChickPendant_01/DA_VP_BackpackCharm_Hatchlingchick",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_ChristmasHorn_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmChristmasHorn01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ChristmasHorn_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ChristmasHorn_01/DA_VP_BackpackCharm_ChristmasHorn_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_CoffeePot_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCoffeePot01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CoffeePot_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/CoffeePot_01/DA_VP_BackpackCharm_CoffeePot_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_ComputerMouseDark_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmComputerMouseDark01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ComputerMouseDark_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ComputerMouseDark_01/DA_VP_BackpackCharm_ComputerMouseDark_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_ComputerMouse_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmComputerMouse01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ComputerMouse_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ComputerMouse_01/DA_VP_BackpackCharm_ComputerMouse_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_ConchShell_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmConchShell01A { get; } = new(
        Name: "DA_VP_BackpackCharm_ConchShell_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/ConchShell/DA_VP_BackpackCharm_ConchShell_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_CowBell_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmCowBell01A { get; } = new(
        Name: "DA_VP_BackpackCharm_CowBell_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/CowBell_01/DA_VP_BackpackCharm_CowBell_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_DeerSkull_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmDeerSkull01A { get; } = new(
        Name: "DA_VP_BackpackCharm_DeerSkull_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/DeerSkull_01/DA_VP_BackpackCharm_DeerSkull_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_DepthGauge</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmDepthGauge { get; } = new(
        Name: "DA_VP_BackpackCharm_DepthGauge",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/DepthGauge_01/DA_VP_BackpackCharm_DepthGauge",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_DivingGoggles</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmDivingGoggles { get; } = new(
        Name: "DA_VP_BackpackCharm_DivingGoggles",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/DivingGoggles_01/DA_VP_BackpackCharm_DivingGoggles",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Enamel_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmEnamel01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Enamel_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Enamel_01/DA_VP_BackpackCharm_Enamel_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_FieldGlass_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmFieldGlass01A { get; } = new(
        Name: "DA_VP_BackpackCharm_FieldGlass_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/FieldGlass_01/DA_VP_BackpackCharm_FieldGlass_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_FilmReel_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmFilmReel01A { get; } = new(
        Name: "DA_VP_BackpackCharm_FilmReel_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/FilmReel_01/DA_VP_BackpackCharm_FilmReel_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Fish_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmFish01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Fish_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Fish_01/DA_VP_BackpackCharm_Fish_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Floater_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmFloater01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Floater_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Floater_01/DA_VP_BackpackCharm_Floater_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_FloppyDisk_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmFloppyDisk01A { get; } = new(
        Name: "DA_VP_BackpackCharm_FloppyDisk_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/FloppyDisk_01/DA_VP_BackpackCharm_FloppyDisk_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_GearBracelet_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmGearBracelet01A { get; } = new(
        Name: "DA_VP_BackpackCharm_GearBracelet_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/GearBracelet_01/DA_VP_BackpackCharm_GearBracelet_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_GlowstickBundle_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmGlowstickBundle01A { get; } = new(
        Name: "DA_VP_BackpackCharm_GlowstickBundle_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/GlowstickBundle_01/DA_VP_BackpackCharm_GlowstickBundle_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Gourd_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmGourd01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Gourd_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Gourd_01/DA_VP_BackpackCharm_Gourd_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_HandheldLamp_01</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmHandheldLamp01 { get; } = new(
        Name: "DA_VP_BackpackCharm_HandheldLamp_01",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/HandheldLamp_01/DA_VP_BackpackCharm_HandheldLamp_01",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary><c>DA_VP_BackpackCharm_Harmonica_01_A</c>.</summary>
    public static CharactersBackpacksBatch4Definition CharmHarmonica01A { get; } = new(
        Name: "DA_VP_BackpackCharm_Harmonica_01_A",
        DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Harmonica_01/DA_VP_BackpackCharm_Harmonica_01_A",
        IsCharm: true,
        StaticMeshImport: -5,
        StaticMeshPath: null);

    /// <summary>All 25 extracted backpack charm definitions in batch 4.</summary>
    public static ImmutableArray<CharactersBackpacksBatch4Definition> All { get; } =
    [
        CharmCactusPot01A,
        CharmCannedTomatoes01A,
        CharmCarFreshner01A,
        CharmCassette01A,
        CharmHatchlingchick,
        CharmChristmasHorn01A,
        CharmCoffeePot01A,
        CharmComputerMouseDark01A,
        CharmComputerMouse01A,
        CharmConchShell01A,
        CharmCowBell01A,
        CharmDeerSkull01A,
        CharmDepthGauge,
        CharmDivingGoggles,
        CharmEnamel01A,
        CharmFieldGlass01A,
        CharmFilmReel01A,
        CharmFish01A,
        CharmFloater01A,
        CharmFloppyDisk01A,
        CharmGearBracelet01A,
        CharmGlowstickBundle01A,
        CharmGourd01A,
        CharmHandheldLamp01,
        CharmHarmonica01A
    ];
}
