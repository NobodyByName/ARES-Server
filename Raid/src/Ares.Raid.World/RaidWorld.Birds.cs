using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The flocks of birds, which fly away from raiders.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's flocks of birds, or null on a map without any. Advanced on the game loop only.</summary>
    public BirdFlockStates? BirdFlocks { get; }

    /// <summary>How clients get the flocks, or null on a map without any.</summary>
    public BirdFlockCatalog? BirdFlockCatalog { get; }
}
