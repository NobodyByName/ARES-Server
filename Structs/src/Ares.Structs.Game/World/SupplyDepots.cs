using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The supply depots of a map (<c>ASupplyStation</c>). A raider puts a field crate into the hatch of one, which shuts and opens
/// again, and there is something to loot behind its door.
/// </summary>
/// <param name="HatchSeconds">Seconds the hatch takes to shut or to open.</param>
/// <param name="ReopenSeconds">Seconds it stays shut.</param>
/// <param name="Container">What a depot holds and how raiders search it.</param>
/// <param name="Deliveries">Asset names of the interactions a delivery counts as for quests and experience.</param>
/// <param name="Placed">The depots, ordered by cell, then by actor name (ordinal).</param>
public sealed record SupplyDepots(
    double HatchSeconds,
    double ReopenSeconds,
    BeaconContainer Container,
    ImmutableArray<string> Deliveries,
    ImmutableArray<SupplyDepot> Placed);

/// <summary>A supply depot a map places.</summary>
/// <param name="Cell">Package of the level it is in.</param>
/// <param name="DataLayer">Data layer that has to be active for it to be there, or null when it always is.</param>
/// <param name="Actor">Name of its actor.</param>
/// <param name="Hatch">What takes the crate.</param>
/// <param name="SearchLocation">Where raiders search it.</param>
/// <param name="SearchYaw">How that place is turned, in degrees.</param>
public sealed record SupplyDepot(string Cell, string? DataLayer, string Actor, DropBox Hatch, Vector3D SearchLocation, double SearchYaw);

/// <summary>What the hatch of a supply depot does (<c>ESupplyStationHatchState</c>).</summary>
public enum SupplyHatchState
{
    /// <summary>Not set up.</summary>
    Dormant = 0,

    /// <summary>It is open and takes a crate.</summary>
    Start = 1,

    /// <summary>It is shut.</summary>
    End = 2,

    /// <summary>It shuts.</summary>
    MovingToEnd = 3,

    /// <summary>It opens.</summary>
    MovingToStart = 4,
}

/// <summary>The class of the supply depots, their components and the script members the tables read.</summary>
public static class SupplyDepotClasses
{
    /// <summary>Class whose replication layout a depot uses: its Blueprint adds no replicated member.</summary>
    public const string DepotClass = ClassPaths.SupplyStation;

    /// <summary>Package of the depots' Blueprint.</summary>
    public const string Package = "/Game/Pioneer/Environment/Props/Interactables/SupplyStationColony_01/BP_ColonySupplyStation_A1";

    /// <summary>The depots' Blueprint.</summary>
    public const string Blueprint = $"{Package}.BP_ColonySupplyStation_A1_C";

    /// <summary>Path of the Blueprint's class default within its package.</summary>
    public const string ClassDefault = ".Default__BP_ColonySupplyStation_A1_C";

    /// <summary>The component that takes the crate.</summary>
    public const string HatchComponent = "DropzoneComponent";

    /// <summary>The interaction that puts a crate in.</summary>
    public const string DropInteraction = "DropInteraction";

    /// <summary>The interaction that searches a depot.</summary>
    public const string SearchInteraction = "LootInteractionComponent";

    /// <summary>The component that says what a delivery counts as.</summary>
    public const string DeliveryQuests = "InteractQuestComponent";

    /// <summary>The component that says what a search counts as.</summary>
    public const string SearchQuests = "InteractQuestComponent_SearchContainer";

    /// <summary>The animation of the hatch.</summary>
    public const string HatchAnimation = "HatchAnimationComponent";

    /// <summary><c>ASupplyStation.HatchReopenDelay</c>, in seconds.</summary>
    public const string ReopenDelay = "HatchReopenDelay";

    /// <summary>The script's default of <see cref="ReopenDelay"/>.</summary>
    public const double DefaultReopenDelay = 3;

    /// <summary>Tag of what a depot holds.</summary>
    public const string LootType = "Loot.Activity.ColonyDrop";

    /// <summary><see cref="SupplyHatchState"/> as the client's enum.</summary>
    public static EnumDefinition HatchEnum { get; } = new(EnumPaths.ESupplyStationHatchState, 5, Enum.GetNames<SupplyHatchState>());
}
