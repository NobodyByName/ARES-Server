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
/// The panels with an Emperor Beacon as one player sees them, wherever they are, and the player's search of an open one
/// (<see cref="ContainerSearch{TTarget}"/>). A panel that shuts ends the search.
/// </summary>
/// <param name="channels">The panels' channels; none in a raid that opens none.</param>
internal sealed class PlayerBeaconPanels(ChannelRange channels) : ILootingFamily, ISearchedContainers<int>
{
    private SpawnedActorChannels<BeaconPanelShown> _panels = new(channels);
    private ContainerSearch<int> _search = new();

    /// <summary>Panels this client has.</summary>
    public int Ready => _panels.Ready;

    /// <summary>Panels this player looked into.</summary>
    public int Opened { get; private set; }

    /// <summary>Searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _search.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerBeaconPanels copy = (PlayerBeaconPanels)MemberwiseClone();
        copy._panels = _panels.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _panels.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } panel)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !_search.Busy && Usable(player, request.Target))
        {
            _search.Press(player, panel, request);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Find(player, target) is { } panel && _panels.Has(panel)
        && (_search.Has(panel) || player.Raid.BeaconPanels!.Get(panel) is { State: BeaconPanelState.Open, Container.Player: null });

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } panel
            ? PromptReach.Of(player.Raid.BeaconPanels!.Design.Panels[panel].SearchLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } panel && _panels.Has(panel);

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
        if (player.Raid.BeaconPanels is not { } panels)
        {
            return;
        }

        _search.Service(player, sender, this, now);
        for (int panel = 0; panel < panels.Count; panel++)
        {
            Show(player, sender, panel);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        BeaconPanels design = player.Raid.BeaconPanels!.Design;
        BeaconPanel panel = design.Panels[target];
        BeaconContainer container = design.Container;
        return new SearchedContainer(target, BeaconPanelCatalog.Interaction(target), panel.SearchLocation, container.Location, panel.Rotation.Yaw, container.AlignmentSeconds,
            null, false, null, 0, player.Raid.BeaconPanels.Get(target).Container.OpenedAt is not null, container.LootType, container.Interactions)
        {
            TakeOnly = true,
        };
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.BeaconPanels!.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.BeaconPanels!.TrySearch(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    bool ISearchedContainers<int>.StillHeld(IPlayerChannelsContext player, int target) => player.Raid.BeaconPanels!.Searches(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world)
    {
        Opened++;
        player.Raid.BeaconPanels!.LookInside(target, world);
    }

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items) =>
        player.Raid.BeaconPanels!.Store(target, player.Member.Id, items);

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.BeaconPanels!.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.BeaconPanels!.Release(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) => Show(player, sender, target);

    private static int? Find(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid is { BeaconPanels: not null, BeaconPanelCatalog: { } catalog } ? catalog.Find(interaction) : null;

    private void Show(IPlayerChannelsContext player, ReliableSender sender, int panel) =>
        _panels.Service(sender, player.Raid.BeaconPanelCatalog!, panel,
            new BeaconPanelShown(player.Raid.BeaconPanels!.Get(panel), _search.Opened is { } open && open.Target == panel ? open.ItemContainer : null));
}
