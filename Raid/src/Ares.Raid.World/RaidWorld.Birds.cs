using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World;

/// <content>The flocks of birds, which fly away from raiders, explosions, landings, and big impacts.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's flocks of birds, or null on a map without any. Advanced on the game loop only.</summary>
    public BirdFlockStates? BirdFlocks { get; }

    /// <summary>How clients get the flocks, or null on a map without any.</summary>
    public BirdFlockCatalog? BirdFlockCatalog { get; }

    // Scares any flock reached by an explosion, landing, or big impact at the given place.
    private void DisturbBirds(Vector3D location, double radius = 0) => BirdFlocks?.Disturb(location, radius);
}
