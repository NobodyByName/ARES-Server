using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked material override entry from <c>next-batch-characters-backpacks-5.json</c>.
/// Unresolved material object-reference indices and paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch5MaterialOverrideDefinition(
    string SlotName,
    int? MaterialRef,
    string? ResolvedPath);

/// <summary>
/// Verified cooked properties for a backpack charm (<c>DA_VP_BackpackCharm_*</c>) data asset
/// extracted from <c>next-batch-characters-backpacks-5.json</c>. Unresolved object-reference
/// indices/paths and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch5Definition(
    string Name,
    string DataAssetPackage,
    int? StaticMeshRef,
    string? StaticMeshPath,
    bool? CanBeMerged,
    ImmutableArray<CharactersBackpacksBatch5MaterialOverrideDefinition>? MaterialOverrides);

/// <summary>
/// Characters backpacks batch 5 (25 packages / 25 complete exports: all <c>DA_VP_BackpackCharm_*</c>)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import references and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchFiveCatalog
{
    /// <summary>All 25 <c>DA_VP_BackpackCharm_*</c> definitions in characters backpacks batch 5.</summary>
    public static ImmutableArray<CharactersBackpacksBatch5Definition> All { get; } =
    [
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_HighwayTorch",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/HighwayTorch_01/DA_VP_BackpackCharm_HighwayTorch",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Horse_01",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Horse_01/DA_VP_BackpackCharm_Horse_01",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_HotAirBalloon_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/HotAirBalloon_01/DA_VP_BackpackCharm_HotAirBalloon_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_IceScrewsBundle_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/IceScrewsBundle_01/DA_VP_BackpackCharm_IceScrewsBundle_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Joystick_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Joystick_01/DA_VP_BackpackCharm_Joystick_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Karabiner",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Karabiner/DA_VP_BackpackCharm_Karabiner",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: [new CharactersBackpacksBatch5MaterialOverrideDefinition(SlotName: "Karabiner", MaterialRef: null, ResolvedPath: null)]),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_KillCounter_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/KillCounter_01/DA_VP_BackpackCharm_KillCounter_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_LanceKeyChain_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/LanceKeyChain_01/DA_VP_BackpackCharm_LanceKeyChain_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Lemons_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Lemons_01/DA_VP_BackpackCharm_Lemons_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Lizzie_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Lizzie_01/DA_VP_BackpackCharm_Lizzie_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Medal_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Medal_01/DA_VP_BackpackCharm_Medal_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Medal_02_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Medal_02/DA_VP_BackpackCharm_Medal_02_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_MiniRemote_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/MiniRemote_01/DA_VP_BackpackCharm_MiniRemote_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_MoonLander_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/MoonLander_01/DA_VP_BackpackCharm_MoonLander_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Oiler_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Oiler_01/DA_VP_BackpackCharm_Oiler_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Origami_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Origami_01/DA_VP_BackpackCharm_Origami_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Pager_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Pager_01/DA_VP_BackpackCharm_Pager_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_PocketRadar",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/PocketRadar_01/DA_VP_BackpackCharm_PocketRadar",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: false,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_PolaroidCamera_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/PolaroidCamera_01/DA_VP_BackpackCharm_PolaroidCamera_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_PortableJammer_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/PortableJammer_01/DA_VP_BackpackCharm_PortableJammer_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_PressureGauge_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/PressureGauge_01/DA_VP_BackpackCharm_PressureGauge_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_PinkRabbitsFoot",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RabbitFoot_01/DA_VP_BackpackCharm_PinkRabbitsFoot",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_RabbitFoot",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RabbitFoot_01/DA_VP_BackpackCharm_RabbitFoot",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_Radio_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/Radio_01/DA_VP_BackpackCharm_Radio_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
        new CharactersBackpacksBatch5Definition(
            Name: "DA_VP_BackpackCharm_RemoveBeforeFlight_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/RemoveBeforeFlight_01/DA_VP_BackpackCharm_RemoveBeforeFlight_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            CanBeMerged: null,
            MaterialOverrides: null),
    ];
}
