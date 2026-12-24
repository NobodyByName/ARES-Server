using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.World;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The fire of a Harvester's core: a player burns (<see cref="BurningEffects.HarvesterVenting"/>) while they touch its damage
/// volume and it vents. Leaving the volume, or the end of the venting, puts the burn out.
/// </summary>
public sealed class HarvesterCoreFire
{
    private const string SourceName = "Harvester core";

    private readonly HarvesterHeat _heat;
    private readonly HarvesterCoreStates _core;
    private readonly NetGameplayTag _damageTag;

    // The players the core set on fire, by id.
    private readonly HashSet<long> _lit = [];

    /// <summary>Creates the fire of a raid's core.</summary>
    /// <param name="heat">Where it burns.</param>
    /// <param name="core">The core, which tells whether it vents.</param>
    /// <param name="damageTag">The thermal damage tag clients are shown.</param>
    public HarvesterCoreFire(HarvesterHeat heat, HarvesterCoreStates core, NetGameplayTag damageTag)
    {
        _heat = heat ?? throw new ArgumentNullException(nameof(heat));
        _core = core ?? throw new ArgumentNullException(nameof(core));
        _damageTag = damageTag;
    }

    /// <summary>Sets a player still in the raid on fire, keeps them burning or puts the fire out, by where they stand.</summary>
    /// <param name="player">The player.</param>
    /// <param name="now">World time, in seconds.</param>
    public void Advance(RaidPlayer player, double now)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (_core.State == HarvesterCoreState.Venting && player.Motion?.Motion.Position is { } position && Reaches(position))
        {
            if (player.Burning.Apply(BurningEffects.HarvesterVenting, new BurnSource(SourceName, new PlayerHitSource(0, null, null, _heat.Source, position, default, _damageTag)), now))
            {
                _lit.Add(player.Id);
            }
        }
        else if (_lit.Remove(player.Id))
        {
            player.Burning.Remove(BurningEffects.HarvesterVenting);
        }
    }

    /// <summary>Whether the fire reaches a player at a location, with any part of their body.</summary>
    /// <param name="feet">World location of the feet, in centimetres.</param>
    /// <returns>Whether it does.</returns>
    internal bool Reaches(Vector3D feet)
    {
        foreach (TriggerBox box in _heat.Boxes.AsSpan())
        {
            if (box.Touches(feet, PlayerStartCapsule.Group))
            {
                return true;
            }
        }

        foreach (TriggerCapsule capsule in _heat.Capsules.AsSpan())
        {
            if (capsule.Touches(feet, PlayerStartCapsule.Group))
            {
                return true;
            }
        }

        return false;
    }
}
