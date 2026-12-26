using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The wrecks of ARCs the map places.</content>
public sealed partial class RaidWorld
{
    /// <summary>The wrecks of ARCs raiders can search, or null in a raid without any. Used on the game loop only.</summary>
    public HuskStates? Husks { get; }

    /// <summary>How clients get the wrecks, or null on a map without any.</summary>
    public HuskCatalog? HuskCatalog { get; }
}
