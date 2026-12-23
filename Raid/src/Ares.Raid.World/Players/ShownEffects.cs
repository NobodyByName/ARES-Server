using Ares.Raid.Transport;
using Ares.Raid.World.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>
/// The active effects list of a character as its own client has it. Each change of the list is based on the one before, so
/// every effect the client is shown goes through here. Whoever adds effects keeps their replication ids to remove them by.
/// </summary>
/// <param name="state">The raid's player actors.</param>
/// <param name="player">The player.</param>
internal sealed class ShownEffects(WorldState state, WorldPlayer player)
{
    private ActiveEffectKeys _keys = ActiveEffectKeys.Initial;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public ShownEffects Copy() => (ShownEffects)MemberwiseClone();

    /// <summary>Sends the effect the character spawns in with, the first one it gets.</summary>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="effect">The effect's exported class default.</param>
    /// <param name="spawnedAt">World time the character spawned at, in seconds.</param>
    /// <returns>The bunch it goes out in.</returns>
    public ReliableKey AddSpawnIn(ReliableSender sender, ulong effect, double spawnedAt)
    {
        (StableSubobjectContent content, _keys) = state.SpawnInEffectAdded(player, effect, spawnedAt, _keys);
        return Queue(sender, content);
    }

    /// <summary>Sends the removal of the effect the character spawned in with.</summary>
    /// <param name="sender">The connection's sender.</param>
    public void RemoveSpawnIn(ReliableSender sender)
    {
        (StableSubobjectContent content, _keys) = state.SpawnInEffectRemoved(player, _keys);
        Queue(sender, content);
    }

    /// <summary>Sends effects the character applies to itself, in one change.</summary>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="effects">The effects, at least one.</param>
    /// <param name="startedAt">World time they started at, in seconds.</param>
    /// <returns>The effects' replication ids, in order, and the bunch they go out in.</returns>
    public (int[] Ids, ReliableKey Bunch) Add(ReliableSender sender, IReadOnlyList<SelfEffect> effects, double startedAt)
    {
        (StableSubobjectContent content, _keys, int[] ids) = state.SelfEffectsAdded(player, effects, startedAt, _keys);
        return (ids, Queue(sender, content));
    }

    /// <summary>Sends one effect the character applies to itself.</summary>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="effect">The effect.</param>
    /// <param name="startedAt">World time it started at, in seconds.</param>
    /// <returns>The effect's replication id.</returns>
    public int Add(ReliableSender sender, SelfEffect effect, double startedAt) => Add(sender, [effect], startedAt).Ids[0];

    /// <summary>Sends the removal of effects, in one change; nothing without any.</summary>
    /// <param name="sender">The connection's sender.</param>
    /// <param name="ids">The effects' replication ids.</param>
    /// <returns>The bunch it goes out in, or null when there was nothing to remove.</returns>
    public ReliableKey? Remove(ReliableSender sender, params IReadOnlyList<int> ids)
    {
        if (ids.Count == 0)
        {
            return null;
        }

        (StableSubobjectContent content, _keys) = state.EffectsRemoved(player, ids, _keys);
        return Queue(sender, content);
    }

    private static ReliableKey Queue(ReliableSender sender, StableSubobjectContent content) => sender.Queue(Bunches.Actor(ChannelLayout.Pawn, content.Write));
}
