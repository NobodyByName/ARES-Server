using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The bridges that raiders move with levers.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's bridges that move, or null in a raid without any. Advanced on the game loop only.</summary>
    public BridgeStates? Bridges { get; }

    /// <summary>How clients get the bridges and their levers, or null on a map without any.</summary>
    public BridgeCatalog? BridgeCatalog { get; }
}
