using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The ziplines raiders ride: those the map places, and those its launchers shoot out.</content>
public sealed partial class RaidWorld
{
    /// <summary>The map's rideable ziplines.</summary>
    public ZiplineCatalog Ziplines { get; }

    /// <summary>The zipline launchers of the raid, or null in a raid without any. Advanced on the game loop only.</summary>
    public ZiplineLauncherStates? Launchers { get; }

    /// <summary>How clients get the launchers and their lines, or null on a map without any.</summary>
    public ZiplineLauncherCatalog? LauncherCatalog { get; }
}
