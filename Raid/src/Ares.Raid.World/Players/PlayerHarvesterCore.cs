using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The core of a Harvester and its weak points as one player sees them while the client has their level, and the player's search
/// of what is in the open core (<see cref="ContainerSearch{TTarget}"/>).
/// </summary>
/// <param name="core">The core's channel; none in a raid without a Harvester.</param>
/// <param name="weakPoints">The channels of its weak points.</param>
internal sealed class PlayerHarvesterCore(ChannelRange core, ChannelRange weakPoints) : ILootingFamily, ISearchedContainers<int>
{
    private PlacedDeviceChannels<HarvesterCoreShown> _core = new(core);
    private PlacedDeviceChannels<HarvesterWeakPointView> _weakPoints = new(weakPoints);
    private ContainerSearch<int> _search = new();

    /// <summary>Whether this client has the core.</summary>
    public bool Ready => _core.Ready > 0;

    /// <summary>Weak points this client has.</summary>
    public int WeakPoints => _weakPoints.Ready;

    /// <summary>Searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _search.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerHarvesterCore copy = (PlayerHarvesterCore)MemberwiseClone();
        copy._core = _core.Copy();
        copy._weakPoints = _weakPoints.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _core.Failed(channel) || _weakPoints.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } container)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !_search.Busy && Usable(player, request.Target))
        {
            _search.Press(player, container, request);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Find(player, target) is { } container && _core.Has(0) && (_search.Has(container) || (player.Raid.CoreLoot is { Open: true } loot && loot.Get(container).Player is null));

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } container ? PromptReach.Of(player.Raid.CoreLoot!.Design(container).Location, InteractionMovementParameters.StationaryPromptDistance) : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null && _core.Has(0);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => _search.LetGo(player, this);

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now)
    {
        if (!_search.LetGo(player, this))
        {
            return InterruptionOutcome.Nothing;
        }

        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return InterruptionOutcome.Failed;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { HarvesterCore: { } states, CoreCatalogs.WeakPoints: { } catalog })
        {
            return;
        }

        _search.Service(player, sender, this, now);
        ServiceCore(player, sender);
        bool present = player.LevelVisible(catalog.Cell);
        for (int weakPoint = 0; weakPoint < states.WeakPoints; weakPoint++)
        {
            _weakPoints.Service(sender, catalog, weakPoint, states.WeakPoint(weakPoint), present);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        HarvesterCoreContainer container = player.Raid.CoreLoot!.Design(target);
        return new SearchedContainer(target, player.Raid.CoreCatalogs!.Core.Interaction(target), container.Location, container.Offset, 0, container.AlignmentSeconds,
            null, false, null, 0, player.Raid.CoreLoot.Get(target).OpenedAt is not null, container.LootType, []);
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.CoreLoot!.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.CoreLoot!.TrySearch(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world) => player.Raid.CoreLoot!.LookInside(target, world);

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items) => player.Raid.CoreLoot!.Store(target, items);

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.CoreLoot!.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.CoreLoot!.Release(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) => ServiceCore(player, sender);

    private static int? Find(IPlayerChannelsContext player, ulong interaction) => player.Raid is { CoreLoot: not null, CoreCatalogs.Core: { } catalog } ? catalog.Find(interaction) : null;

    private void ServiceCore(IPlayerChannelsContext player, ReliableSender sender)
    {
        if (player.Raid is { HarvesterCore: { } states, CoreLoot: { } loot, CoreCatalogs.Core: { } catalog })
        {
            _core.Service(sender, catalog, 0, new HarvesterCoreShown(states.View, loot.Get(0), loot.Get(1), loot.Get(2), _search.Opened), player.LevelVisible(catalog.Cell));
        }
    }
}
