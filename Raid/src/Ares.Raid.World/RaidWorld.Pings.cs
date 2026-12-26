using Ares.Raid.World.Pings;

namespace Ares.Raid.World;

/// <content>The players' pings.</content>
public sealed partial class RaidWorld
{
    /// <summary>The players' pings and markers. Used on the game loop only.</summary>
    public WorldPings Pings => field ??= new WorldPings(this);
}
