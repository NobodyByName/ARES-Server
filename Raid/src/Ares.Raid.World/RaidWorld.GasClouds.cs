using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies.Abilities;

namespace Ares.Raid.World;

/// <content>The clouds of gas and smoke in the raid.</content>
public sealed partial class RaidWorld
{
    /// <summary>The clouds of gas and smoke. Used on the game loop only.</summary>
    public WorldGasClouds Gas => field ??= new WorldGasClouds(Dose);

    // Everyone in a cloud breathes it, whoever it comes from. ARCs do not.
    private void Dose(RaidGasCloud cloud)
    {
        double now = WorldSeconds(Clock());
        foreach (ReachedPlayer reached in Arcs.Around(cloud.Location, cloud.Kind.Radius, GameData.Mines.GasThroughWalls)?.Players ?? [])
        {
            Unsheltered(reached.Target)?.Gas.Breathe(now);
        }
    }
}
