using Ares.Raid.World.Actors;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>What clients are told about a character that carries an object (<see cref="WorldCarryables"/>).</summary>
public sealed partial class WorldState
{
    /// <summary>Names the character's component that says what it carries.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The exports and the component's id.</returns>
    public (ObjectExports Exports, ulong Root) CourierExports(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        return (new ObjectExports([
            new DynamicActorExport(player.Pawn),
            new StableSubobjectExport(player.Courier, player.Pawn, Carryables.Courier, Replication.Catalog.Class(Carryables.CourierClass).Checksum),
        ]), player.Courier);
    }

    /// <summary>What the character carries; clients attach it to the hands, and its own client gives itself the effects of carrying.</summary>
    /// <param name="player">The player.</param>
    /// <param name="carryable">Index of the object, or null for empty hands.</param>
    /// <returns>The component's content.</returns>
    public StableSubobjectContent Carries(WorldPlayer player, int? carryable)
    {
        ArgumentNullException.ThrowIfNull(player);
        ulong carried = carryable is { } index ? CarryableBunches.Guid(index) : 0;
        return new StableSubobjectContent(player.Courier, Replication.Encode(Carryables.CourierClass,
            new Dictionary<string, object?> { [PropertyNames.RepCarryable] = carried },
            carried == 0 ? null : new Dictionary<ulong, string> { [carried] = Carryables.ActorClass }));
    }

    /// <summary>Tells a client that the character lets go of what it carries.</summary>
    /// <param name="player">The player.</param>
    /// <param name="change">The number of the change of its hands (<see cref="CarryingHands.Changes"/>).</param>
    /// <returns>The component's content.</returns>
    public StableSubobjectContent LetsGo(WorldPlayer player, int change)
    {
        ArgumentNullException.ThrowIfNull(player);
        return new StableSubobjectContent(player.Courier, Replication.Calls().Call(Carryables.CourierClass, Carryables.BeginDrop,
            new Dictionary<string, object?> { [PropertyNames.PickupDropKey] = change }, RpcDirection.Multicast));
    }
}
