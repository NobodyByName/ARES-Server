using Ares.Common.Game.Enemies;
using Ares.Common.Game.Raids;
using Ares.Raid.World.Actors;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>What a raid's map condition brings to it.</content>
public sealed partial class RaidWorld
{
    /// <summary>The Frigate of the round's map condition, null without any. Advanced on the game loop only.</summary>
    public RoundFrigate? Frigate { get; }

    /// <summary>The Hidden Bunker's antennas and entrance, or null in a raid without it.</summary>
    public HiddenBunkerStates? Bunker { get; }

    /// <summary>How clients get the devices of the Hidden Bunker, or null on a map without them.</summary>
    public HiddenBunkerCatalog? BunkerCatalog { get; }

    // Moves the Hidden Bunker on, and sends ARCs to each antenna whose connection a player requested.
    private void AdvanceBunker(double now, double world)
    {
        if (Bunker is not { } bunker)
        {
            return;
        }

        bunker.Advance(world);
        while (bunker.TryTakeCall(out BunkerCall call))
        {
            BunkerWaves waves = GameData.Map.HiddenBunker!.Waves;
            HiddenBunkerRules rules = GameData.HiddenBunker;
            if (!rules.Enabled || GameData.Data.EnemyTables.GetValueOrDefault(waves.EnemyTable) is not { } table)
            {
                continue;
            }

            BunkerAntennaSpot spot = bunker.Antennas[call.Antenna].Spot;
            Vector3D place = spot.Place(waves.Location);
            Arcs.Send(new ArcWaves($"{spot.Direction} antenna", table, waves.Count, waves.DelaySeconds,
                new ArcArrivalProfile(rules.MinDelaySeconds, rules.MaxDelaySeconds, rules.Spacing, rules.Height, rules.Awareness, []), rules.RoamRadius, place,
                State.FindPlayer(call.Player)?.AiTarget ?? 0, Player(call.Player)?.Motion?.Motion.Position ?? place), now, unchecked((Seed * 397) ^ call.Antenna));
        }
    }
}
