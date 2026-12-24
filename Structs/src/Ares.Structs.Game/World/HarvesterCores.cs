using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The core of a Harvester (<c>AHarvesterCore</c>): it opens once raiders put a power cell into each of its boxes and shot
/// every weak point, and until then it vents heat again and again.
/// </summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Venting">How often and how long it vents.</param>
/// <param name="Heat">Where that burns raiders.</param>
/// <param name="OpeningSeconds">Seconds it takes to open.</param>
/// <param name="Sectors">Its sectors, in its order.</param>
/// <param name="Containers">What there is to loot once it is open, in its order.</param>
public sealed record HarvesterCore(
    string Actor,
    HarvesterVenting Venting,
    HarvesterHeat Heat,
    double OpeningSeconds,
    ImmutableArray<HarvesterSector> Sectors,
    ImmutableArray<HarvesterCoreContainer> Containers);

/// <summary>How a Harvester's core vents.</summary>
/// <param name="IdleSeconds">Seconds between two ventings.</param>
/// <param name="WarningSeconds">Seconds it warns before one.</param>
/// <param name="Seconds">Seconds one lasts.</param>
/// <param name="Heat">How hot clients show the first one, from 0 to 1.</param>
/// <param name="HeatStep">How much hotter each further one gets.</param>
/// <param name="MaxHeat">The hottest one.</param>
/// <param name="Baseline">How hot clients show the core between two ventings, at first.</param>
/// <param name="BaselineStep">How much hotter that gets with each venting.</param>
/// <param name="MaxBaseline">The hottest it gets between two.</param>
public sealed record HarvesterVenting(
    double IdleSeconds,
    double WarningSeconds,
    double Seconds,
    double Heat,
    double HeatStep,
    double MaxHeat,
    double Baseline,
    double BaselineStep,
    double MaxBaseline)
{
    /// <summary>How hot clients show a venting.</summary>
    /// <param name="before">Number of ventings before it.</param>
    /// <returns>The heat, from 0 to 1.</returns>
    public double HeatOf(int before) => Math.Min(Heat + (before * HeatStep), MaxHeat);

    /// <summary>How hot clients show the core while it does not vent.</summary>
    /// <param name="before">Number of ventings so far.</param>
    /// <returns>The heat, from 0 to 1.</returns>
    public double BaselineOf(int before) => Math.Min(Baseline + (before * BaselineStep), MaxBaseline);
}

/// <summary>Where a Harvester's core burns raiders while it vents: whoever touches one of these shapes.</summary>
/// <param name="Source">Where the heat comes from: the core.</param>
/// <param name="Boxes">The boxes of its damage volume.</param>
/// <param name="Capsules">The capsules of its damage volume.</param>
public sealed record HarvesterHeat(Vector3D Source, ImmutableArray<TriggerBox> Boxes, ImmutableArray<TriggerCapsule> Capsules);

/// <summary>A sector of a Harvester's core (<c>FHarvesterSectorData</c>): it is done once its weak points are destroyed.</summary>
/// <param name="Box">Its box for a power cell.</param>
/// <param name="WeakPoints">Its weak points, in its order.</param>
public sealed record HarvesterSector(HarvesterBox Box, ImmutableArray<HarvesterWeakPoint> WeakPoints);

/// <summary>A box that takes a power cell (<c>AHarvesterPowerCell</c>): a raider opens its hatch, then puts the cell in.</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="ButtonLocation">Where the interaction is that opens the hatch; a player has to be near.</param>
/// <param name="Button">That interaction.</param>
/// <param name="Drop">Where the cell goes.</param>
/// <param name="OpenSeconds">Seconds the hatch stays open.</param>
public sealed record HarvesterBox(string Actor, Vector3D ButtonLocation, BunkerInteraction Button, DropBox Drop, double OpenSeconds)
{
    /// <summary>One of its interactions.</summary>
    /// <param name="use">The hatch or the place for the cell.</param>
    /// <returns>The interaction.</returns>
    public BunkerInteraction Interaction(HarvesterBoxUse use) => use == HarvesterBoxUse.Hatch ? Button : Drop.Interaction;

    /// <summary>Where one of its interactions is.</summary>
    /// <param name="use">The hatch or the place for the cell.</param>
    /// <returns>The place.</returns>
    public Vector3D Location(HarvesterBoxUse use) => use == HarvesterBoxUse.Hatch ? ButtonLocation : Drop.Location;
}

/// <summary>What a player uses at a Harvester's box.</summary>
public enum HarvesterBoxUse
{
    /// <summary>Its hatch, which they open.</summary>
    Hatch = 0,

    /// <summary>The place for the power cell they carry.</summary>
    Drop = 1,
}

/// <summary>A weak point of a Harvester's core (<c>AHarvesterWeakPoint</c>), behind a shutter.</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Location">Where it is.</param>
/// <param name="Health">Damage it takes until it is destroyed.</param>
public sealed record HarvesterWeakPoint(string Actor, Vector3D Location, double Health);

/// <summary>A container in a Harvester's core.</summary>
/// <param name="Interaction">Name of the interaction that searches it.</param>
/// <param name="Container">Name of its item container.</param>
/// <param name="Location">Where the interaction is; a player has to be near.</param>
/// <param name="Offset">Where that is relative to the core.</param>
/// <param name="AlignmentSeconds">Seconds the character takes to line up for the search.</param>
/// <param name="LootType">Tag of what is inside.</param>
/// <param name="SlotCount">Slots of the item container.</param>
public sealed record HarvesterCoreContainer(string Interaction, string Container, Vector3D Location, Vector3D Offset, double AlignmentSeconds, string LootType, int SlotCount);

/// <summary>What a Harvester's core does (<c>EHarvesterCoreState</c>).</summary>
public enum HarvesterCoreState : byte
{
    /// <summary>Not set up yet.</summary>
    Uninitialized = 0,

    /// <summary>It runs.</summary>
    Idle = 1,

    /// <summary>One box has its cell.</summary>
    Stage1 = 2,

    /// <summary>Two boxes have theirs.</summary>
    Stage2 = 3,

    /// <summary>All boxes have theirs: the shutters in front of the weak points are open.</summary>
    Stage3 = 4,

    /// <summary>It is about to vent.</summary>
    VentingPrep = 5,

    /// <summary>It vents.</summary>
    Venting = 6,

    /// <summary>It opens.</summary>
    Opening = 7,

    /// <summary>It is open.</summary>
    Open = 8,
}

/// <summary>What the hatch of a Harvester's box does (<c>EPowerCellState</c>).</summary>
public enum HarvesterBoxState : byte
{
    /// <summary>It is open.</summary>
    Open = 0,

    /// <summary>It closes.</summary>
    Closing = 1,

    /// <summary>It is closed.</summary>
    Closed = 2,

    /// <summary>It is closed and can't be opened.</summary>
    Locked = 3,

    /// <summary>It is closed over a power cell.</summary>
    Loaded = 4,

    /// <summary>It opens.</summary>
    Opening = 5,
}

/// <summary>The classes of a Harvester's core, boxes and weak points, their components and the script members the tables read.</summary>
public static class HarvesterCoreClasses
{
    private const string Folder = "/Game/Pioneer/Environment/Props/Interactables/Harvester_01/";

    /// <summary>Packages of the core's Blueprint.</summary>
    public static IReadOnlyList<string> Cores { get; } = [$"{Folder}BP_HarvesterCore"];

    /// <summary>Class whose replication layout the core uses: its Blueprint adds no replicated member.</summary>
    public const string CoreClass = ClassPaths.HarvesterCore;

    /// <summary>Class whose replication layout the boxes use.</summary>
    public const string BoxClass = ClassPaths.HarvesterPowerCell;

    /// <summary>Class whose replication layout the weak points use.</summary>
    public const string WeakPointClass = ClassPaths.HarvesterWeakPoint;

    /// <summary>The root component of the core.</summary>
    public const string CoreRoot = "PlatformMesh";

    /// <summary>The component of the core whose mesh burns whoever touches it while the core vents.</summary>
    public const string DamageVolume = "DamageVolume";

    /// <summary><c>AHarvesterCore.VentingEffectToApply</c>: the burn, <see cref="GameNames.BurningEffects.HarvesterVenting"/>.</summary>
    public const string VentingEffect = "VentingEffectToApply";

    /// <summary>Seconds the hatch of a box takes to open or to close.</summary>
    public const double HatchSeconds = 1.5;

    /// <summary>The item containers in the core and the interactions that search them, in its order.</summary>
    public static IReadOnlyList<(string Interaction, string Container)> Containers { get; } =
    [
        ("LootInteractionComponent_01", "ItemContainerComponent_01"),
        ("LootInteractionComponent_02", "ItemContainerComponent_02"),
        ("LootInteractionComponent_03", "ItemContainerComponent_03"),
    ];

    /// <summary>The interaction that opens a box's hatch.</summary>
    public const string ButtonInteraction = "ButtonInteractionComponent";

    /// <summary>The component of a box that takes the power cell.</summary>
    public const string DropComponent = "DropzoneComponent";

    /// <summary>The interaction that puts a power cell into a box.</summary>
    public const string DropInteraction = "DropInteractionComponent";

    /// <summary>The component of a weak point that has its health.</summary>
    public const string HealthComponent = "ActorHealthComponent";

    /// <summary>The root component of a weak point.</summary>
    public const string WeakPointRoot = "Root";

    /// <summary><c>AHarvesterCore.Sectors</c>.</summary>
    public const string Sectors = "Sectors";

    /// <summary><c>FHarvesterSectorData.PowerCell</c>: the sector's box.</summary>
    public const string PowerCell = "PowerCell";

    /// <summary><c>FHarvesterSectorData.WeakPoints</c>.</summary>
    public const string WeakPoints = "WeakPoints";

    /// <summary><c>AHarvesterPowerCell.AutomaticCloseTime</c>.</summary>
    public const string AutomaticCloseTime = "AutomaticCloseTime";

    /// <summary>Its class default.</summary>
    public const double DefaultAutomaticCloseTime = 5;

    /// <summary><c>UActorHealthComponent.MaxHealth</c>.</summary>
    public const string MaxHealth = "MaxHealth";

    /// <summary>Its class default.</summary>
    public const double DefaultMaxHealth = 100;

    /// <summary><c>AHarvesterCore.OpeningDuration</c>.</summary>
    public const string OpeningDuration = "OpeningDuration";

    /// <summary>Its class default.</summary>
    public const double DefaultOpeningDuration = 3;

    /// <summary><c>AHarvesterCore.IdleVentingCycle</c>.</summary>
    public const string IdleVentingCycle = "IdleVentingCycle";

    /// <summary><c>AHarvesterCore.VentingPrepCycle</c>.</summary>
    public const string VentingPrepCycle = "VentingPrepCycle";

    /// <summary><c>AHarvesterCore.VentingDuration</c>.</summary>
    public const string VentingDuration = "VentingDuration";

    /// <summary><c>AHarvesterCore.VentingHeatAmount</c>.</summary>
    public const string VentingHeatAmount = "VentingHeatAmount";

    /// <summary><c>AHarvesterCore.VentingHeatIncreasePerStep</c>.</summary>
    public const string VentingHeatIncreasePerStep = "VentingHeatIncreasePerStep";

    /// <summary><c>AHarvesterCore.MaxVentingHeatAmount</c>.</summary>
    public const string MaxVentingHeatAmount = "MaxVentingHeatAmount";

    /// <summary><c>AHarvesterCore.HeatBaseline</c>.</summary>
    public const string HeatBaseline = "HeatBaseline";

    /// <summary><c>AHarvesterCore.HeatBaselineIncreasePerStep</c>.</summary>
    public const string HeatBaselineIncreasePerStep = "HeatBaselineIncreasePerStep";

    /// <summary><c>AHarvesterCore.MaxHeatBaseline</c>.</summary>
    public const string MaxHeatBaseline = "MaxHeatBaseline";

    /// <summary>The class defaults of these members.</summary>
    public static HarvesterVenting DefaultVenting { get; } = new(IdleSeconds: 45, WarningSeconds: 5, Seconds: 7, Heat: 0.5, HeatStep: 0.025, MaxHeat: 0.7, Baseline: 0, BaselineStep: 0.025, MaxBaseline: 0.4);

    /// <summary>The core's state enum as replication needs it.</summary>
    public static EnumDefinition CoreStateEnum { get; } = new(EnumPaths.EHarvesterCoreState, 9, Enum.GetNames<HarvesterCoreState>());

    /// <summary>The state enum of a box's hatch as replication needs it.</summary>
    public static EnumDefinition BoxStateEnum { get; } = new(EnumPaths.EPowerCellState, 6, Enum.GetNames<HarvesterBoxState>());
}
