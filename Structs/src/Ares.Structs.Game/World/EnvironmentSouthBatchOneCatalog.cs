using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for a <c>DA_LootContainer_*</c> asset in environment south batch 1.
/// Unresolved <c>ContainerClasses</c> imports and absent fields remain explicitly <c>null</c>.
/// </summary>
public sealed record EnvironmentSouthBatch1LootContainerDefinition(
    string Name,
    string DataAssetPackage,
    string LootContainerTag,
    bool? IgnoreMaterialOverrides,
    int? MaxContainersPerGroup,
    int DevelopmentAvailability,
    string? ContainerClassesPath);

/// <summary>
/// Verified entry for a scatter <c>DA_*</c> asset with an empty decoded property bag in environment
/// south batch 1.
/// </summary>
public sealed record EnvironmentSouthBatch1ScatterDefinition(
    string Name,
    string DataAssetPackage);

/// <summary>
/// Environment South definitions (batch 1, 25 packages / 25 <c>complete</c> exports) extracted from
/// cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets under <c>/Game/Pioneer/Environment/South/</c>.
/// Unresolved imports and absent fields remain explicitly <c>null</c>.
/// </summary>
public static class EnvironmentSouthBatchOneCatalog
{
    /// <summary><c>DA_LootContainer_Moss_Rock</c>.</summary>
    public static EnvironmentSouthBatch1LootContainerDefinition LootContainerMossRock { get; } = new(
        Name: "DA_LootContainer_Moss_Rock",
        DataAssetPackage: "/Game/Pioneer/Environment/South/Base/Meshes/Rock_XL_07/DA_LootContainer_Moss_Rock",
        LootContainerTag: "Socket.LootContainer.Nature.Moss",
        IgnoreMaterialOverrides: true,
        MaxContainersPerGroup: 3,
        DevelopmentAvailability: 2,
        ContainerClassesPath: null);

    /// <summary><c>DA_LootContainer_Agave</c>.</summary>
    public static EnvironmentSouthBatch1LootContainerDefinition LootContainerAgave { get; } = new(
        Name: "DA_LootContainer_Agave",
        DataAssetPackage: "/Game/Pioneer/Environment/South/Base/Vegetation/Agave_01/DA_LootContainer_Agave",
        LootContainerTag: "Socket.LootContainer.Nature.Agave",
        IgnoreMaterialOverrides: null,
        MaxContainersPerGroup: null,
        DevelopmentAvailability: 2,
        ContainerClassesPath: null);

    /// <summary>All 2 extracted <c>DA_LootContainer_*</c> definitions in environment south batch 1.</summary>
    public static ImmutableArray<EnvironmentSouthBatch1LootContainerDefinition> AllLootContainers { get; } =
    [
        LootContainerMossRock,
        LootContainerAgave,
    ];

    /// <summary>All 23 extracted scatter <c>DA_*</c> assets (empty property bags) in environment south batch 1.</summary>
    public static ImmutableArray<EnvironmentSouthBatch1ScatterDefinition> AllScatters { get; } =
    [
        new("DA_South_Base_Bush_Scatter_Small_S_01", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Bush_Scatter_Small_S_01"),
        new("DA_South_Base_Rock_Scatter_L_01", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Rock_Scatter_L_01"),
        new("DA_South_Base_Rock_Scatter_L_01_NoLidar", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Rock_Scatter_L_01_NoLidar"),
        new("DA_South_Base_Rock_Scatter_M_01", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Rock_Scatter_M_01"),
        new("DA_South_Base_Rock_Scatter_M_01_NoLidar", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Rock_Scatter_M_01_NoLidar"),
        new("DA_South_Base_Rock_Scatter_S_01", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Rock_Scatter_S_01"),
        new("DA_South_Base_Shub_Large_01", "/Game/Pioneer/Environment/South/Base/Scatter/DA_South_Base_Shub_Large_01"),
        new("DA_Base_GrassScatter_01", "/Game/Pioneer/Environment/South/Base/Scatter/Grass_01/DA_Base_GrassScatter_01"),
        new("DA_South_Coastal_DatePalm_Leaves_01", "/Game/Pioneer/Environment/South/Coastal/ScatterBPs/DA_South_Coastal_DatePalm_Leaves_01"),
        new("DA_South_DeepForest_Bushes_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Bushes_01"),
        new("DA_South_DeepForest_Debris_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Debris_01"),
        new("DA_South_DeepForest_Grass_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Grass_01"),
        new("DA_South_DeepForest_Rocks_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Rocks_01"),
        new("DA_South_DeepForest_Trees_M_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Trees_M_01"),
        new("DA_South_DeepForest_Trees_S_01", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Trees_S_01"),
        new("DA_South_DeepForest_Trees_S_02", "/Game/Pioneer/Environment/South/DeepForest/ScatterBPs/DA_South_DeepForest_Trees_S_02"),
        new("DA_South_Dunes_Bushes_01", "/Game/Pioneer/Environment/South/Dunes/ScatterBPs/DA_South_Dunes_Bushes_01"),
        new("DA_South_Dunes_Rocks_01", "/Game/Pioneer/Environment/South/Dunes/ScatterBPs/DA_South_Dunes_Rocks_01"),
        new("DA_South_Forest_Bush_S_01", "/Game/Pioneer/Environment/South/Forest/ScatterBPs/DA_South_Forest_Bush_S_01"),
        new("DA_South_Forest_Rocks_S_01", "/Game/Pioneer/Environment/South/Forest/ScatterBPs/DA_South_Forest_Rocks_S_01"),
        new("DA_South_Forest_Rock_Scatter_M_01", "/Game/Pioneer/Environment/South/Forest/ScatterBPs/DA_South_Forest_Rock_Scatter_M_01"),
        new("DA_South_Forest_Rock_Wall_01", "/Game/Pioneer/Environment/South/Forest/ScatterBPs/DA_South_Forest_Rock_Wall_01"),
        new("DA_South_Forest_Shrubs_Scatter_M_01", "/Game/Pioneer/Environment/South/Forest/ScatterBPs/DA_South_Forest_Shrubs_Scatter_M_01"),
    ];
}
