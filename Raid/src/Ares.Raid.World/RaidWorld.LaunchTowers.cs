using Ares.Common.Game.Enemies;
using Ares.Raid.World.Actors;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The boxes on the launch towers, which the Launch Tower Loot condition brings.</content>
public sealed partial class RaidWorld
{
    // Keeps what the boxes draw apart from the bunker's and the extractors'.
    private const int TowerBoxSalt = 0x300;

    /// <summary>The boxes on the launch towers, or null in a raid without any. Used on the game loop only.</summary>
    public LaunchTowerBoxStates? TowerBoxes { get; }

    /// <summary>How clients get the boxes, or null on a map without any.</summary>
    public LaunchTowerBoxCatalog? TowerBoxCatalog { get; }

    // Moves the boxes on. One that was turned on sends ARCs to whoever did it, and the ARCs around hear it until it opens.
    private void AdvanceTowerBoxes(double now, double world)
    {
        if (TowerBoxes is null)
        {
            return;
        }

        TowerBoxes.Advance(world);
        LaunchTowerBoxes design = TowerBoxes.Design;
        while (TowerBoxes.TryTakeCall(out TowerBoxCall call))
        {
            SendArcs($"tower box {call.Box}", GameData.HiddenBunker.Waves, design.Waves.EnemyTable, design.Waves.Count, design.Waves.DelaySeconds,
                design.Spots[call.Box].Place(design.Waves.Location), call.Player, now, unchecked((Seed * 397) ^ (TowerBoxSalt + call.Box)));
        }

        for (int box = 0; box < TowerBoxes.Count; box++)
        {
            if (TowerBoxes.Get(box).Loot == LootActivityState.PostUnlockingWait)
            {
                Arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, design.Spots[box].Location, now);
            }
        }
    }
}
