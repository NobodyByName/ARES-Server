using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The walls of ice of Pendola Pass.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's walls of ice, or null on a map without any. Advanced on the game loop only.</summary>
    public IceBlockerStates? IceBlockers { get; }

    /// <summary>How clients get the walls of ice, or null on a map without any.</summary>
    public IceBlockerCatalog? IceBlockerCatalog { get; }
}
