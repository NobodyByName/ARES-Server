using Ares.Structs.Game.Characters;
using Ares.Structs.Game.World;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Players;

/// <summary>The interaction that pulls ARCs off a character (<see cref="GrabRemovalInteraction"/>) as clients see it.</summary>
/// <param name="State">Off while no ARC holds on, ongoing while a player pulls.</param>
/// <param name="HoldSeconds">How long the button is held; null while it is off.</param>
internal readonly record struct GrabRemovalShown(CurrentInteractionState State, double? HoldSeconds)
{
    /// <summary>Off, as a character no ARC holds on to has it.</summary>
    public static GrabRemovalShown Disabled { get; } = new(CurrentInteractionState.Disabled, null);

    /// <summary>The interaction of a character.</summary>
    /// <param name="grabs">The ARCs that hold on to it.</param>
    /// <returns>The interaction.</returns>
    public static GrabRemovalShown Of(PlayerGrabs grabs) => grabs.RemovalSeconds is { } seconds
        ? new GrabRemovalShown(grabs.Removal is null ? CurrentInteractionState.Idle : CurrentInteractionState.Ongoing, seconds)
        : Disabled;
}

/// <summary>The interaction that pulls ARCs off a character.</summary>
public sealed partial class WorldState
{
    private readonly Dictionary<ulong, ulong> _grabRemovals = [];

    /// <summary>The network id of the interaction that pulls ARCs off a character, given on first use.</summary>
    /// <param name="player">The character's player.</param>
    /// <returns>The id.</returns>
    public ulong GrabRemovalOf(WorldPlayer player)
    {
        ArgumentNullException.ThrowIfNull(player);
        lock (_lock)
        {
            if (_grabRemovals.TryGetValue(player.Pawn, out ulong interaction))
            {
                return interaction;
            }

            interaction = Next();
            _grabRemovals[player.Pawn] = interaction;
            return interaction;
        }
    }

    /// <summary>Names the interaction that pulls ARCs off a character.</summary>
    /// <param name="player">The character's player.</param>
    /// <returns>The exports and their root.</returns>
    public (ObjectExports Exports, ulong Interaction) GrabRemovalExports(WorldPlayer player)
    {
        ulong interaction = GrabRemovalOf(player);
        return (new ObjectExports([
            new DynamicActorExport(player.Pawn),
            new StableSubobjectExport(interaction, player.Pawn, GrabRemovalInteraction.Name, Replication.Catalog.Class(GrabRemovalInteraction.InteractionClass).Checksum),
        ]), interaction);
    }

    /// <summary>The state of the interaction that pulls ARCs off a character, with its hold time where that changed.</summary>
    /// <param name="player">The character's player.</param>
    /// <param name="shown">The interaction.</param>
    /// <param name="before">What the client has.</param>
    /// <returns>The interaction's content.</returns>
    internal StableSubobjectContent GrabRemovalContent(WorldPlayer player, GrabRemovalShown shown, GrabRemovalShown before) =>
        DownedInteractionContent(GrabRemovalOf(player), false, shown.State, shown.HoldSeconds.Equals(before.HoldSeconds) ? null : shown.HoldSeconds);
}
