using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked 3D vector value from <c>next-batch-characters-backpacks-7.json</c>.
/// </summary>
public sealed record CharactersBackpacksBatch7VectorDefinition(
    double X,
    double Y,
    double Z);

/// <summary>
/// Verified cooked <c>ApplyTransform</c> entry from <c>next-batch-characters-backpacks-7.json</c>.
/// </summary>
public sealed record CharactersBackpacksBatch7TransformDefinition(
    CharactersBackpacksBatch7VectorDefinition Translation,
    CharactersBackpacksBatch7VectorDefinition Scale3D);

/// <summary>
/// Verified cooked material override entry from <c>next-batch-characters-backpacks-7.json</c>.
/// Unresolved material object-reference indices and paths remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch7MaterialOverrideDefinition(
    string SlotName,
    int? MaterialRef,
    string? ResolvedPath);

/// <summary>
/// Verified cooked properties for a backpack charm or container (<c>DA_VP_*</c>) data asset
/// extracted from <c>next-batch-characters-backpacks-7.json</c>. Unresolved object-reference
/// indices/paths and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record CharactersBackpacksBatch7Definition(
    string Name,
    string DataAssetPackage,
    int? StaticMeshRef,
    string? StaticMeshPath,
    int? MeshRef,
    string? MeshPath,
    bool? OverrideAttachment,
    CharactersBackpacksBatch7TransformDefinition? ApplyTransform,
    ImmutableArray<CharactersBackpacksBatch7MaterialOverrideDefinition>? MaterialOverrides);

/// <summary>
/// Characters backpacks batch 7 (25 packages / 25 complete exports: 2 <c>DA_VP_BackpackCharm_*</c>
/// entries, 14 container entries with <c>StaticMesh</c> and <c>MaterialOverrides</c>, and 9
/// container entries with <c>Mesh</c>, <c>MaterialOverrides</c>, and <c>bOverrideAttachment: true</c>)
/// extracted from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under
/// <c>/Game/Pioneer/Characters/BackPacks/</c>. Unresolved import references and absent fields remain
/// explicitly <c>null</c>.
/// </summary>
public static class CharactersBackpacksBatchSevenCatalog
{
    /// <summary>All 25 <c>DA_VP_*</c> definitions in characters backpacks batch 7.</summary>
    public static ImmutableArray<CharactersBackpacksBatch7Definition> All { get; } =
    [
        new(
            Name: "DA_VP_BackpackCharm_WineBottle_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/WineBottle_01/DA_VP_BackpackCharm_WineBottle_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides: null),
        new(
            Name: "DA_VP_BackpackCharm_WireSpool_01_A",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Charms/WireSpool_01/DA_VP_BackpackCharm_WireSpool_01_A",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides: null),
        new(
            Name: "DA_VP_ApocalypseBag_ApocalypseBag",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/ApocalypseBag/ApocalypseBag/DA_VP_ApocalypseBag_ApocalypseBag",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: new CharactersBackpacksBatch7TransformDefinition(
                Translation: new CharactersBackpacksBatch7VectorDefinition(X: -1.0, Y: 0.0, Z: 0.0),
                Scale3D: new CharactersBackpacksBatch7VectorDefinition(X: 0.9, Y: 0.9, Z: 0.9)),
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "ApocalypseBag", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_ArcPack_ArcPack",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/ArcPack/ArcPack/DA_VP_ArcPack_ArcPack",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "ArcPack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Barrel_Barrel",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Barrel/Barrel/DA_VP_Barrel_Barrel",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Barrel", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Barrel_BarrelExtras",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Barrel/BarrelExtras/DA_VP_Barrel_BarrelExtras",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "BarrelExtras", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_BasketBackpack_Container",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/BasketBackpack/BasketBackpack/DA_VP_BasketBackpack_Container",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "BasketBackpack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Boiler_Boiler",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Boiler/Boiler/DA_VP_Boiler_Boiler",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Boiler", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Cartographer_Backpack",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Cartographer/Backpack/DA_VP_Cartographer_Backpack",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Backpack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Duffelbag_Duffelbag",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Duffelbag/Duffelbag/DA_VP_Duffelbag_Duffelbag",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Duffelbag", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Fieldphone_Fieldphone",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Fieldphone/Fieldphone/DA_VP_Fieldphone_Fieldphone",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Fieldphone", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_FringeBag_FringeBag",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/FringeBag/FringeBag/DA_VP_FringeBag_FringeBag",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "FringeBag", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Hardcase_Hardcase",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Hardcase/Hardcase/DA_VP_Hardcase_Hardcase",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Hardcase", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_HikingBag_Backpack",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/HikingBag/Backpack/DA_VP_HikingBag_Backpack",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Backpack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_IronStove_IronStove",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/IronStove/IronStove/DA_VP_IronStove_IronStove",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "IronStove", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Luggage_Luggage",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Luggage/Luggage/DA_VP_Luggage_Luggage",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Luggage", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Occult_Occult",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Occult/Occult/DA_VP_Occult_Occult",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Occult", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_OxygenTank_OxygenTank",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/OxygenTank/OxygenTank/DA_VP_OxygenTank_OxygenTank",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "OxygenTank", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Poetmanteau",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Portmanteau/Bag/DA_VP_Poetmanteau",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Bag", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_RollupBackpack_Backpack",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/RollupBackpack/Backpack/DA_VP_RollupBackpack_Backpack",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Backpack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_RollupBackpack_Radiobox",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/RollupBackpack/Radiobox/DA_VP_RollupBackpack_Radiobox",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Radiobox", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Scout_ScoutContainer",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Scout/ScoutContainer/DA_VP_Scout_ScoutContainer",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "ScoutContainer", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_Seasack",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/Seasack/Seasack/DA_VP_Seasack",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: true,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "Seasack", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_SoulsOffering_SoulsOfferingAccessories",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/SoulsOffering/SoulsOfferingAccessories/DA_VP_SoulsOffering_SoulsOfferingAccessories",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "SoulsOfferingAccessories", MaterialRef: null, ResolvedPath: null),
            ]),
        new(
            Name: "DA_VP_SoulsOffering_SoulsOfferingBag",
            DataAssetPackage: "/Game/Pioneer/Characters/Backpacks/Containers/SoulsOffering/SoulsOfferingBag/DA_VP_SoulsOffering_SoulsOfferingBag",
            StaticMeshRef: null,
            StaticMeshPath: null,
            MeshRef: null,
            MeshPath: null,
            OverrideAttachment: null,
            ApplyTransform: null,
            MaterialOverrides:
            [
                new CharactersBackpacksBatch7MaterialOverrideDefinition(SlotName: "SoulsOfferingBag", MaterialRef: null, ResolvedPath: null),
            ]),
    ];
}
