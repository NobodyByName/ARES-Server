using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked export from <c>/Game/Pioneer/Environment/Nature/</c> batch 1 (<c>next-batch-environment-nature-1.json</c>).
/// Absent fields and unresolved import refs remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnvironmentNatureBatchOneExportDefinition(
    string PackagePath,
    int ExportIndex,
    string ExportName,
    string ClassPath,
    long SerialSize,
    string? PropertyError,
    string? LootContainerTag,
    string? PrimaryContainerClassRef,
    int? DevelopmentAvailability,
    int? MaxContainersPerGroup,
    bool? IgnoreMaterialOverrides,
    string? PropertiesJson);

/// <summary>
/// Catalog of all 8 remaining unextracted <c>/Game/Pioneer/Environment/Nature/</c> packages (8 decoded exports; 0 remaining)
/// sourced from <c>next-batch-environment-nature-1.json</c>.
/// </summary>
public static class EnvironmentNatureBatchOneCatalog
{
    /// <summary>Total package count represented in this batch.</summary>
    public const int PackageCount = 8;

    /// <summary>All 8 decoded exports across the 8 extracted <c>/Game/Pioneer/Environment/Nature/</c> packages.</summary>
    public static ImmutableArray<EnvironmentNatureBatchOneExportDefinition> Exports { get; } =
    [
        new(
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Bushes/Mullein_01/DA_LootContainer_TorchGinger",
            0,
            "DA_LootContainer_TorchGinger",
            "/Script/Angelscript.LootContainerDataAsset",
            32L,
            null,
            "Socket.LootContainer.Nature.GreatMullein",
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Bushes/Mullein_01/BP_SalvageContainer_GreatMullein.BP_SalvageContainer_GreatMullein_C",
            2,
            5,
            true,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Nature.GreatMullein\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/Nature/Locations/Generic/Bushes/Mullein_01/BP_SalvageContainer_GreatMullein.BP_SalvageContainer_GreatMullein_C\"}],\"bIgnoreMaterialOverrides\":true,\"MaxContainersPerGroup\":5,\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/ApricotTree_01/DA_LootContainer_Apricot",
            0,
            "DA_LootContainer_Apricot",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Nature.Apricot",
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/ApricotTree_01/BP_SalvageContainer_Apricot.BP_SalvageContainer_Apricot_C",
            2,
            null,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Nature.Apricot\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/ApricotTree_01/BP_SalvageContainer_Apricot.BP_SalvageContainer_Apricot_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/LemonTree_01/DA_LootContainer_LemonTree",
            0,
            "DA_LootContainer_LemonTree",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Nature.Lemon",
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/LemonTree_01/BP_SalvageContainer_Lemon.BP_SalvageContainer_Lemon_C",
            2,
            null,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Nature.Lemon\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/LemonTree_01/BP_SalvageContainer_Lemon.BP_SalvageContainer_Lemon_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/Olive_01/DA_LootContainer_Olive",
            0,
            "DA_LootContainer_Olive",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Nature.Olive",
            "/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/Olive_01/BP_SalvageContainer_Olive.BP_SalvageContainer_Olive_C",
            2,
            null,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Nature.Olive\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/Nature/Locations/Generic/Trees/Olive_01/BP_SalvageContainer_Olive.BP_SalvageContainer_Olive_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Bushes/CandleBerries_01/DA_LootContainer_CandleBerries",
            0,
            "DA_LootContainer_CandleBerries",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Nature.Candleberries",
            "/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Bushes/CandleBerries_01/BP_SocketContainer_CandleBerries.BP_SocketContainer_CandleBerries_C",
            2,
            null,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Nature.Candleberries\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Bushes/CandleBerries_01/BP_SocketContainer_CandleBerries.BP_SocketContainer_CandleBerries_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Scatter_BPs/DA_TBG_GrassCluster_01",
            0,
            "DA_TBG_GrassCluster_01",
            "/Script/Angelscript.ObjectScatterDataAsset",
            6L,
            null,
            null,
            null,
            null,
            null,
            null,
            "{}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Scatter_BPs/DA_TBG_RockScatter_S_01",
            0,
            "DA_TBG_RockScatter_S_01",
            "/Script/Angelscript.ObjectScatterDataAsset",
            6L,
            null,
            null,
            null,
            null,
            null,
            null,
            "{}"),
        new(
            "/Game/Pioneer/Environment/Nature/Locations/TheBlueGate/Scatter_BPs/DA_TBG_RockScatter_S_02",
            0,
            "DA_TBG_RockScatter_S_02",
            "/Script/Angelscript.ObjectScatterDataAsset",
            6L,
            null,
            null,
            null,
            null,
            null,
            null,
            "{}")
    ];
}
