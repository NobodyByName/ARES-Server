using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The wrecks of ARCs: those the map places, and the Couriers and Probes that crashed on it.</content>
public sealed partial class RaidWorld
{
    /// <summary>The wrecks of ARCs raiders can search, or null in a raid without any. Used on the game loop only.</summary>
    public HuskStates? Husks { get; }

    /// <summary>How clients get the wrecks, or null on a map without any.</summary>
    public HuskCatalog? HuskCatalog { get; }

    /// <summary>The ARC Couriers and Probes that lie crashed on the map, or null in a raid without any. Used on the game loop only.</summary>
    public CrashedArcs? CrashedArcs { get; }

    /// <summary>How clients get those, or null in a raid without any.</summary>
    public CrashedArcCatalog? CrashedArcCatalog { get; }
}
