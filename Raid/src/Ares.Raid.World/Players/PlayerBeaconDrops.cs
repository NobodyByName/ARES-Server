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
/// The drops the Emperor Beacons call as one player sees them, wherever they are, and the player's breach and search of one that
/// is down (<see cref="ContainerSearch{TTarget}"/>).
/// </summary>
/// <param name="dropChannels">The channels the drops share.</param>
/// <param name="descentChannels">The channels the actors that land them share.</param>
internal sealed class PlayerBeaconDrops(ChannelRange dropChannels, ChannelRange descentChannels) : ILootingFamily, ISearchedContainers<int>
{
    // How long after a landing the client keeps the actor that brought the drop down, which puts it in its place at the end.
    private const double SettleSeconds = 10;

    private SpawnedActorChannels<BeaconDropShown> _drops = new(dropChannels);
    private SpawnedActorChannels<BeaconDescent> _descents = new(descentChannels);
    private ContainerSearch<int> _search = new();

    // The drops this client got a second time, at their place, because it refused the actor that lands them.
    private HashSet<int> _replaced = [];

    /// <summary>Drops this client has.</summary>
    public int Ready => _drops.Ready;

    /// <summary>Drops this player breached.</summary>
    public int Breached { get; private set; }

    /// <summary>Breaches and searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _search.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerBeaconDrops copy = (PlayerBeaconDrops)MemberwiseClone();
        copy._drops = _drops.Copy();
        copy._descents = _descents.Copy();
        copy._search = _search.Copy();
        copy._replaced = [.. _replaced];
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _drops.Failed(channel) || _descents.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } drop)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !_search.Busy && Usable(player, request.Target))
        {
            _search.Press(player, drop, request);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Find(player, target) is { } drop && _drops.Has(drop) && (_search.Has(drop) || View(player.Raid, drop) is { Usable: true, Container.Player: null });

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } drop && _drops.Has(drop)
            ? PromptReach.Of(player.Raid.Beacons.All[drop].SearchLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } drop && _drops.Has(drop);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => _search.LetGo(player, this);

    /// <inheritdoc />
    /// <remarks>What was done of a breach is kept, so it goes on from there next time.</remarks>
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
        _search.Service(player, sender, this, now);
        double world = player.Raid.WorldSeconds(now);
        for (int drop = 0; drop < player.Raid.BeaconDrops.Count; drop++)
        {
            Show(player, sender, drop);
            RaidBeacon beacon = player.Raid.Beacons.All[drop];
            bool lands = world >= beacon.DropsAt && world < beacon.LandsAt + SettleSeconds && (_descents.HasChannel(drop) || _drops.Has(drop));
            _descents.Service(sender, player.Raid.BeaconDropBunches, drop, lands ? new BeaconDescent(beacon.DropsAt) : null);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        RaidBeacon beacon = player.Raid.Beacons.All[target];
        BeaconContainer container = beacon.Beacon.Drop.Container;
        BeaconDropView view = View(player.Raid, target)!.Value;
        bool opened = view.Container.OpenedAt is not null;
        double? breach = opened ? null : Math.Max(0, SkilledCharacter.BreachSeconds(player.Member.Skills, container.HoldSeconds) - view.KeptSeconds);
        return new SearchedContainer(target, BeaconDropBunches.Interaction(target), beacon.SearchLocation, container.Location, beacon.DropRotation.Yaw, container.AlignmentSeconds,
            breach, container.EquipsRaiderTool, container.AnimationContainer, player.Raid.BeaconDropBunches.Animation(target), opened, container.LootType, container.Interactions)
        {
            TakeOnly = true,
        };
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.BeaconDrops.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.BeaconDrops.TrySearch(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume, world);

    /// <inheritdoc />
    bool ISearchedContainers<int>.StillHeld(IPlayerChannelsContext player, int target) => player.Raid.BeaconDrops.Searches(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world)
    {
        if (View(player.Raid, target) is { Container.OpenedAt: null })
        {
            Breached++;
        }

        player.Raid.BeaconDrops.LookInside(target, world);
    }

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items) =>
        player.Raid.BeaconDrops.Store(target, player.Member.Id, items);

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.BeaconDrops.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.BeaconDrops.Release(target, player.Member.Id, world);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) => Show(player, sender, target);

    private static int? Find(IPlayerChannelsContext player, ulong interaction) => BeaconDropBunches.Find(interaction, player.Raid.BeaconDrops.Count);

    private static BeaconDropView? View(RaidWorld raid, int drop) => raid.BeaconDrops.Get(drop, raid.WorldSeconds(raid.Clock()));

    private void Show(IPlayerChannelsContext player, ReliableSender sender, int drop)
    {
        BeaconDropView? view = View(player.Raid, drop);
        if (_descents.Refused(drop) && view is { State: not BeaconDropState.Falling } && !_replaced.Contains(drop))
        {
            // It hangs far above its place on this client: once it is gone there, it is spawned again where it landed.
            view = null;
            if (!_drops.HasChannel(drop))
            {
                _replaced.Add(drop);
            }
        }

        _drops.Service(sender, player.Raid.BeaconDropBunches, drop,
            view is { } shown ? new BeaconDropShown(shown, _search.Opened is { } open && open.Target == drop ? open.ItemContainer : null) : null);
    }
}
