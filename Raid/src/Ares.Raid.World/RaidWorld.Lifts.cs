using Ares.Raid.World.Actors;

namespace Ares.Raid.World;

/// <content>The lifts and moving platforms that raiders operate with switches.</content>
public sealed partial class RaidWorld
{
    /// <summary>The raid's lifts and moving platforms, or null in a raid without any. Advanced on the game loop only.</summary>
    public LiftStates? Lifts { get; }

    /// <summary>How clients get the lifts and their switches, or null on a map without any.</summary>
    public LiftCatalog? LiftCatalog { get; }
}
