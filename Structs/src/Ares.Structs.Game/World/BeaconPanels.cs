using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>What a panel that holds an Emperor Beacon is doing (<c>ECollectorTransmitterPanelState</c>).</summary>
public enum BeaconPanelState : byte
{
    /// <summary>It stays shut for the whole round.</summary>
    Disabled = 0,

    /// <summary>It is shut.</summary>
    Closed = 1,

    /// <summary>Its lid moves up.</summary>
    Opening = 2,

    /// <summary>It is open, and raiders can take what is inside.</summary>
    Open = 3,
}

/// <summary>
/// The panels of a map that hold an Emperor Beacon in rounds with the Redirection condition. They stand in groups, and one of
/// each group is open at a time.
/// </summary>
/// <param name="DataLayer">Name of the data layer that opens them while it is active, or null when they always open. They stand there in every round.</param>
/// <param name="ShortestWaitSeconds">Fewest seconds a group has no open panel.</param>
/// <param name="LongestWaitSeconds">Most seconds a group has no open panel.</param>
/// <param name="OpenSeconds">Seconds a panel stays open.</param>
/// <param name="OpeningSeconds">Seconds its lid takes to move up.</param>
/// <param name="Container">What it holds and how raiders take it.</param>
/// <param name="Panels">The panels, ordered by actor name (ordinal).</param>
public sealed record BeaconPanels(
    string? DataLayer,
    double ShortestWaitSeconds,
    double LongestWaitSeconds,
    double OpenSeconds,
    double OpeningSeconds,
    BeaconContainer Container,
    ImmutableArray<BeaconPanel> Panels);

/// <summary>A panel that holds an Emperor Beacon (<c>ACollectorTransmitterPanel</c>).</summary>
/// <param name="Actor">Its actor's name.</param>
/// <param name="Group">Tag of its group.</param>
/// <param name="Location">Where it stands.</param>
/// <param name="Rotation">How it is turned; most are tilted.</param>
/// <param name="Scale">Its size, the same along each axis.</param>
/// <param name="SearchLocation">Where the interaction is that searches it.</param>
/// <param name="Lid">The space its lid closes over: whoever is inside is pushed away.</param>
public sealed record BeaconPanel(string Actor, string Group, Vector3D Location, Rotator Rotation, double Scale, Vector3D SearchLocation, TriggerBox Lid);

/// <summary>The classes of the panels that hold an Emperor Beacon and the script members the tables read.</summary>
public static class BeaconPanelClasses
{
    private const string Package = "/Game/Pioneer/Interactables/CollectorTransmitterPanel/BP_CollectorTransmitterPanel";

    /// <summary>The panel's Blueprint, with its class default.</summary>
    public static ArchetypeClass Panel { get; } = new($"{Package}.BP_CollectorTransmitterPanel_C", $"{Package}.Default__BP_CollectorTransmitterPanel_C");

    /// <summary>Package of the panel's Blueprint.</summary>
    public static IReadOnlyList<string> Panels { get; } = [Package];

    /// <summary>Package of the Blueprint of the actor that opens and closes them.</summary>
    public static IReadOnlyList<string> Handlers { get; } = ["/Game/Pioneer/MapConditions/Redirection/BP_CollectorPanelHandler"];

    /// <summary><c>ACollectorTransmitterPanel.GroupTag</c>.</summary>
    public const string Group = "GroupTag";

    /// <summary>The panel's animation of its lid.</summary>
    public const string LidAnimation = "PanelAnimation";

    /// <summary>The panel's box that says whom the closing lid pushes away.</summary>
    public const string LidBox = "Box";

    /// <summary><c>ACollectorPanelHandler.MinOpenInterval</c>, in seconds.</summary>
    public const string ShortestWait = "MinOpenInterval";

    /// <summary><c>ACollectorPanelHandler.MinOpenInterval</c> when nothing sets it.</summary>
    public const double DefaultShortestWait = 80;

    /// <summary><c>ACollectorPanelHandler.MaxOpenInterval</c>, in seconds.</summary>
    public const string LongestWait = "MaxOpenInterval";

    /// <summary><c>ACollectorPanelHandler.MaxOpenInterval</c> when nothing sets it.</summary>
    public const double DefaultLongestWait = 100;

    /// <summary><c>ACollectorPanelHandler.OpenDuration</c>, in seconds.</summary>
    public const string OpenDuration = "OpenDuration";

    /// <summary><c>ACollectorPanelHandler.OpenDuration</c> when nothing sets it.</summary>
    public const double DefaultOpenDuration = 230;
}
