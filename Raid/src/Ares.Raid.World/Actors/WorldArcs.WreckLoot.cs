using Ares.Raid.World.Loot;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The wrecks as containers (<see cref="ArcWreckLoot"/>). A dead ARC's blackboard names the container of its searched part
/// (<see cref="ArcDebrisContainers"/>), which the client's search interaction opens; the interaction shows the search to
/// every client that has the wreck, and the ARC's item container (<see cref="ArcItemContainer"/>) plays its sound. Any ARC
/// whose blackboard has the variable can be searched, by the part its class names.
/// </summary>
public sealed partial class WorldArcs
{
    // The item container component takes the last id of an ARC's range, past its part interactions.
    internal const ulong ItemContainerOffset = GuidStride - 2;

    /// <summary>What the wrecks hold; without it, wrecks cannot be searched.</summary>
    public ArcWreckLoot? WreckLoot { get; init; }

    /// <summary>The part of an ARC's wreck players search.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The part id.</returns>
    public int SearchedPartId(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return arc.Class.SearchedPart?.PartId ?? _motions[arc.Index].Health?.Model.FramePartId ?? 0;
    }

    /// <summary>Whether an ARC is a wreck with something inside.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>True from its death until it is left empty or gone.</returns>
    public bool WreckSearchable(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return WreckLoot is { Settings.Enabled: true } && !_arcs[arc.Index].Destroyed && IsWreck(arc) && DebrisService(arc) is not null && !WreckLoot.Emptied(arc.Index);
    }

    /// <summary>Whether an ARC is a wreck that was left empty, which goes soon and reaches no client that lacks it.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>True once it is empty and closed.</returns>
    public bool WreckEmptied(WorldArc arc)
    {
        ArgumentNullException.ThrowIfNull(arc);
        return WreckLoot?.Emptied(arc.Index) == true;
    }

    /// <summary>The wreck whose search interaction this is.</summary>
    /// <param name="interaction">Object id of the interaction.</param>
    /// <returns>The ARC, or null when it is no wreck with something inside.</returns>
    public WorldArc? ByWreckInteraction(ulong interaction)
    {
        if (interaction < FirstGuid || (interaction - FirstGuid) / GuidStride is var index && index >= (ulong)_arcs.Count)
        {
            return null;
        }

        WorldArc arc = _arcs[(int)index];
        return arc.FrameInteraction == interaction && WreckSearchable(arc) ? arc : null;
    }

    /// <summary>
    /// The blackboard state an ARC's death carries: its state, its searched part still there. The client creates no search
    /// interaction for a part that is gone, so a part leaves only after the death.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The slots by index.</returns>
    public IReadOnlyDictionary<int, PendulumSlot> DeathState(WorldArc arc) => StateWith(arc, partsRemoved: false);

    /// <summary>A wreck's search as its clients see it: its sounds, then its interaction.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="channel">Channel index.</param>
    /// <param name="sounds">The sounds the client has not heard, oldest first, with their volume.</param>
    /// <param name="view">The interaction to show, or null when the client has it.</param>
    /// <returns>The bunch.</returns>
    public ChannelBunch WreckSearchBunch(WorldArc arc, int channel, IReadOnlyList<(ItemContainerSoundState State, double Volume)> sounds, ArcWreckView? view)
    {
        ArgumentNullException.ThrowIfNull(arc);
        ArgumentNullException.ThrowIfNull(sounds);
        int part = SearchedPartId(arc);
        ActorContentBlock? interaction = view is { } shown ? _replication.Encode(Arcs.PartInteractionClass, SearchValues(shown)) : null;
        return Bunches.Actor(channel, writer =>
        {
            foreach ((ItemContainerSoundState sound, double volume) in sounds)
            {
                new StableSubobjectContent(arc.ItemContainer, ArcItemContainer.SoundBlock(sound, arc.Guid, part, volume)).Write(writer);
            }

            if (interaction is not null)
            {
                new StableSubobjectContent(arc.FrameInteraction, interaction).Write(writer);
            }
        });
    }

    // What a search shows on the interaction. Once a wreck has been opened, its next search has no delay and no animation.
    private static Dictionary<string, object?> SearchValues(ArcWreckView view)
    {
        Dictionary<string, object?> values = new()
        {
            [PropertyNames.CurrentInteractionState] = (ulong)view.State,
        };
        if (view.FirstOpenedAt is not { } first)
        {
            return values;
        }

        values[PropertyNames.InteractionServerHoldStartedTime] = view.OpenedAt ?? LootInteractions.NoHoldStartedTime;
        values[PropertyNames.HasBeenOpened] = true;
        values[PropertyNames.FirstOpenedServerTime] = first;
        values[PropertyNames.UseAnimationContainer] = false;
        if (view.Searched)
        {
            values[PropertyNames.UseWaitDelayForAnimationNonLocal] = false;
        }

        return values;
    }

    // The debris service's variable in the ARC's blackboard, or null when its class has none.
    private static PendulumVariable? DebrisService(WorldArc arc) =>
        arc.Class.Blackboard.InitialState.FirstOrDefault(variable => ArcDebrisContainers.Describes(variable.DescriptorId));

    // The variables an ARC fills its own way: those of its kind, and a wreck's container.
    private IReadOnlyDictionary<int, IReadOnlyList<PendulumValue>>? OwnSlots(WorldArc arc, bool partsRemoved = true)
    {
        IReadOnlyDictionary<int, IReadOnlyList<PendulumValue>>? own = Own(arc);
        if (WreckLoot is not { Settings.Enabled: true } || !IsWreck(arc) || DebrisService(arc) is not { } service)
        {
            return own;
        }

        int part = SearchedPartId(arc);
        ArcDebrisContainers containers = new(partsRemoved && WreckLoot.Emptied(arc.Index) ? [part] : [], [new ArcDebrisContainer(ArcWreckLoot.ContainerId(arc.Index, part), part)]);
        return new Dictionary<int, IReadOnlyList<PendulumValue>>(own ?? new Dictionary<int, IReadOnlyList<PendulumValue>>())
        {
            [service.Slot] = [.. service.Values, .. containers.Values(service.DescriptorId)],
        };
    }

    // The emptied wrecks that are due go.
    private void RemoveEmptiedWrecks(double now)
    {
        foreach (int index in WreckLoot?.TakeRemovals(now) ?? [])
        {
            _arcs[index] = _arcs[index] with { Destroyed = true };
        }
    }
}
