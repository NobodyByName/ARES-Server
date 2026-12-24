using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Structs.Game.World;

namespace Ares.Raid.World;

/// <content>The Harvester of the round's map condition: its lockers, its core with the boxes for power cells, and the core's weak points.</content>
public sealed partial class RaidWorld
{
    // How far (cm) from a weak point a bullet may land and still count for it. A guess, and a generous one: pellets are taken to
    // land on the middle line of their shot, and the map only says where the middle of the weak point is.
    private const double WeakPointMargin = 500;

    /// <summary>The lockers in the raid's Harvester, or null in a raid without one.</summary>
    public HarvesterLockerStates? Lockers { get; }

    /// <summary>How clients get the lockers, or null on a map without a Harvester.</summary>
    public HarvesterLockerCatalog? LockerCatalog { get; }

    /// <summary>The core of the raid's Harvester with its boxes and weak points, or null in a raid without one.</summary>
    public HarvesterCoreStates? HarvesterCore { get; }

    /// <summary>What burns the players at the core while it vents, or null in a raid without a Harvester. Called on the game loop only.</summary>
    internal HarvesterCoreFire? CoreFire { get; }

    /// <summary>What is in the core, or null in a raid without a Harvester.</summary>
    public HarvesterCoreLoot? CoreLoot { get; }

    /// <summary>How clients get the core, its boxes and its weak points, or null on a map without a Harvester.</summary>
    public HarvesterCoreCatalogs? CoreCatalogs { get; }

    /// <summary>Whether a player has a power cell in their hands that a box of the Harvester takes.</summary>
    /// <param name="player">User id of the player.</param>
    /// <param name="box">Box index.</param>
    /// <returns>True when they have.</returns>
    internal bool CarriesCell(long player, int box) => AcceptedCell(player, box) is not null;

    // The Harvester this raid has: the map always has it, or its data layer is active.
    private Harvester? RaidHarvester(MapData map) => map.Harvesters.FirstOrDefault(harvester => harvester.DataLayer is not { } layer || ActiveDataLayers.Contains(layer));

    // The core at the start of a raid. The doors in its level open while it vents.
    private HarvesterCoreStates? StartCore(MapData map) => RaidHarvester(map) is { } harvester
        ? new HarvesterCoreStates(harvester.Core, [.. map.Doors.Index().Where(door => door.Item.Held is not null && door.Item.Cell == harvester.Cell).Select(door => door.Index)], DoorStates, TakeCell)
        : null;

    // What is in the core at the start of a raid.
    private HarvesterCoreLoot? FillCore(MapData map, int seed, LootValueAreas values) => RaidHarvester(map) is { } harvester && HarvesterCore is { } core
        ? new HarvesterCoreLoot(harvester.Core.Containers, seed,
            (container, place, random) => FillHatch(container.LootType, HarvesterCoreClasses.CoreClass, container.SlotCount, values.At(place), random),
            () => core.State == HarvesterCoreState.Open)
        : null;

    // Takes the power cell out of the hands of the player who puts it into a box, unless they hold none by now.
    private bool TakeCell(long player, int box) => AcceptedCell(player, box) is { } tag && Carryables.Take(player, tag) is not null;

    // The tag for which a box takes the object a player holds, or null when it does not.
    private string? AcceptedCell(long player, int box) => HarvesterCore!.Design(box).Drop.Accepts.FirstOrDefault(tag => Carryables.HeldBy(player, tag) is not null);

    // Whether a client's hit on an object landed on a weak point of the Harvester's core.
    private bool IsWeakPoint(ulong actor) => HarvesterCore is not null && CoreCatalogs?.WeakPoints.Find(actor) is not null;

    // Lands a player's bullet on a weak point of the Harvester's core, whose client says it hit that, if it landed there. The
    // weak point has no armour and no parts: it takes the damage of the shot over its distance from the shooter's character.
    private void HurtWeakPoint(BulletHit hit)
    {
        if (HarvesterCore is null || CoreCatalogs?.WeakPoints.Find(hit.Actor) is not { } weakPoint || hit.Shot is not { Damage: { Damage.Physical: > 0 } damage }
            || Shooter(hit)?.Location is not { } shooter)
        {
            return;
        }

        Double3 place = Double3.From(HarvesterCore.WeakPointDesign(weakPoint).Location);
        if ((Double3.From(hit.ImpactPoint) - place).Length() <= WeakPointMargin)
        {
            _ = HarvesterCore.Hurt(weakPoint, damage.Damage.Physical * ArcDamageCalculator.Falloff(GameData.ArcDamage, damage, (Double3.From(shooter) - place).Length()));
        }
    }
}
