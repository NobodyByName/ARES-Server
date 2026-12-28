using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked export from <c>/Game/Pioneer/Environment/POI/</c> batch 1 (<c>next-batch-environment-poi-1.json</c>).
/// Absent fields and unresolved import refs remain explicitly <see langword="null"/>.
/// </summary>
public sealed record EnvironmentPoiBatchOneExportDefinition(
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
    string? PropertiesJson);

/// <summary>
/// Catalog of all 7 remaining unextracted <c>/Game/Pioneer/Environment/POI/</c> packages (7 decoded exports; 0 remaining)
/// sourced from <c>next-batch-environment-poi-1.json</c>.
/// </summary>
public static class EnvironmentPoiBatchOneCatalog
{
    /// <summary>Total package count represented in this batch.</summary>
    public const int PackageCount = 7;

    /// <summary>All 7 decoded exports across the 7 extracted <c>/Game/Pioneer/Environment/POI/</c> packages.</summary>
    public static ImmutableArray<EnvironmentPoiBatchOneExportDefinition> Exports { get; } =
    [
        new(
            "/Game/Pioneer/Environment/POI/MountainCompound/Props/Rover_01/DA_LootContainer_Rover_01",
            0,
            "DA_LootContainer_Rover_01",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Mechanical.Rover.Lid",
            "/Game/Pioneer/Environment/POI/MountainCompound/Props/Rover_01/BP_SocketContainer_Rover_01.BP_SocketContainer_Rover_01_C",
            2,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Mechanical.Rover.Lid\"},\"ContainerClasses\":[{\"refVal\":-10,\"resolved\":\"/Game/Pioneer/Environment/POI/MountainCompound/Props/Rover_01/BP_SocketContainer_Rover_01.BP_SocketContainer_Rover_01_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/DA_LootContainer_Rocketparts_01_A_Lid",
            0,
            "DA_LootContainer_Rocketparts_01_A_Lid",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Exodus.Rocketparts_01.Lid_A",
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_A_Lid.BP_SocketContainer_Rocketparts_01_A_Lid_C",
            2,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Exodus.Rocketparts_01.Lid_A\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_A_Lid.BP_SocketContainer_Rocketparts_01_A_Lid_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/DA_LootContainer_Rocketparts_01_B_Lid",
            0,
            "DA_LootContainer_Rocketparts_01_B_Lid",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Exodus.Rocketparts_01.Lid_B",
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_B_Lid.BP_SocketContainer_Rocketparts_01_B_Lid_C",
            2,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Exodus.Rocketparts_01.Lid_B\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_B_Lid.BP_SocketContainer_Rocketparts_01_B_Lid_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/DA_LootContainer_Rocketparts_01_C_Lid",
            0,
            "DA_LootContainer_Rocketparts_01_C_Lid",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Exodus.Rocketparts_01.Lid_C",
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_C_Lid.BP_SocketContainer_Rocketparts_01_C_Lid_C",
            2,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Exodus.Rocketparts_01.Lid_C\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_01/BP_SocketContainer_Rocketparts_01_C_Lid.BP_SocketContainer_Rocketparts_01_C_Lid_C\"}],\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/DA_LootContainer_Rocketparts_02_Lid_01",
            0,
            "DA_LootContainer_Rocketparts_02_Lid_01",
            "/Script/Angelscript.LootContainerDataAsset",
            31L,
            null,
            "Socket.LootContainer.Exodus.Rocketparts_02.Lid_01",
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/BP_SocketContainer_Rocketparts_02_Lid_01.BP_SocketContainer_Rocketparts_02_Lid_01_C",
            2,
            1,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Exodus.Rocketparts_02.Lid_01\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/BP_SocketContainer_Rocketparts_02_Lid_01.BP_SocketContainer_Rocketparts_02_Lid_01_C\"}],\"MaxContainersPerGroup\":1,\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/DA_LootContainer_Rocketparts_02_Lid_02",
            0,
            "DA_LootContainer_Rocketparts_02_Lid_02",
            "/Script/Angelscript.LootContainerDataAsset",
            31L,
            null,
            "Socket.LootContainer.Exodus.Rocketparts_02.Lid_02",
            "/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/BP_SocketContainer_Rocketparts_02_Lid_02.BP_SocketContainer_Rocketparts_02_Lid_02_C",
            2,
            1,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Exodus.Rocketparts_02.Lid_02\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/POI09/Props/RocketParts_02/BP_SocketContainer_Rocketparts_02_Lid_02.BP_SocketContainer_Rocketparts_02_Lid_02_C\"}],\"MaxContainersPerGroup\":1,\"DevelopmentAvailability\":2}"),
        new(
            "/Game/Pioneer/Environment/POI/TheBlueGate/Support_Structures/DA_LootContainer_SupportStructure_Small_01",
            0,
            "DA_LootContainer_SupportStructure_Small_01",
            "/Script/Angelscript.LootContainerDataAsset",
            27L,
            null,
            "Socket.LootContainer.Electrical.SupportStructure.Lid",
            "/Game/Pioneer/Environment/POI/TheBlueGate/Support_Structures/BP_SocketContainer_SupportStructure_Small_01.BP_SocketContainer_SupportStructure_Small_01_C",
            2,
            null,
            "{\"LootContainerTag\":{\"TagName\":\"Socket.LootContainer.Electrical.SupportStructure.Lid\"},\"ContainerClasses\":[{\"refVal\":-8,\"resolved\":\"/Game/Pioneer/Environment/POI/TheBlueGate/Support_Structures/BP_SocketContainer_SupportStructure_Small_01.BP_SocketContainer_SupportStructure_Small_01_C\"}],\"DevelopmentAvailability\":2}")
    ];
}
