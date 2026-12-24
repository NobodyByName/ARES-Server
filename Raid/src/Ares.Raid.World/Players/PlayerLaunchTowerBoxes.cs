using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The boxes on the launch towers as one player sees them, wherever they are, and the player's use of one: they hold it to turn
/// it on (<see cref="DeviceHold{TDevice}"/>), and search it once it is open (<see cref="ContainerSearch{TTarget}"/>).
/// </summary>
/// <param name="channels">The boxes' channels; none in a raid without any.</param>
internal sealed class PlayerLaunchTowerBoxes(ChannelRange channels) : ILootingFamily, IHeldDevices<int>, ISearchedContainers<int>
{
    private SpawnedActorChannels<TowerBoxShown> _boxes = new(channels);
    private DeviceHold<int> _hold = new();
    private ContainerSearch<int> _search = new();

    /// <summary>Boxes this client has.</summary>
    public int Ready => _boxes.Ready;

    /// <summary>Boxes this player turned on.</summary>
    public int Started { get; private set; }

    /// <summary>Boxes this player looked into.</summary>
    public int Opened { get; private set; }

    /// <summary>Holds and searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _hold.Cancelled + _search.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _hold.Running || _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerLaunchTowerBoxes copy = (PlayerLaunchTowerBoxes)MemberwiseClone();
        copy._boxes = _boxes.Copy();
        copy._hold = _hold.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _boxes.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } found)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || _hold.Running || _search.Busy || !Usable(player, request.Target))
        {
            return true;
        }

        if (found.Use == TowerBoxUse.Search)
        {
            _search.Press(player, found.Box, request);
        }
        else
        {
            _hold.Start(player, this, found.Box, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target)
    {
        if (player.Phase != DeliveryPhase.Possessed || Find(player, target) is not { } found || !_boxes.Has(found.Box))
        {
            return false;
        }

        TowerBoxView box = player.Raid.TowerBoxes!.Get(found.Box);
        return found.Use == TowerBoxUse.Unlock
            ? box.Unlock == CurrentInteractionState.Idle
            : _search.Has(found.Box) || box is { Open: true, Container.Player: null };
    }

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } found
            ? PromptReach.Of(Place(player.Raid.TowerBoxes!.Design, found.Box, found.Use), InteractionMovementParameters.StationaryPromptDistance)
            : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } found && _boxes.Has(found.Box);

    /// <inheritdoc />
    public void FollowInput(IPlayerChannelsContext player, double now) => _hold.Follow(player, this, now);

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player)
    {
        _hold.LetGo(player, this);
        _search.LetGo(player, this);
    }

    /// <inheritdoc />
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now)
    {
        if (_hold.Running)
        {
            return _hold.LetGo(player, this);
        }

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
        if (player.Raid.TowerBoxes is not { } boxes)
        {
            return;
        }

        _search.Service(player, sender, this, now);
        for (int box = 0; box < boxes.Count; box++)
        {
            Show(player, sender, box);
        }
    }

    /// <inheritdoc />
    BunkerInteraction IHeldDevices<int>.Interaction(IPlayerChannelsContext player, int device) => player.Raid.TowerBoxes!.Design.Unlock;

    /// <inheritdoc />
    bool IHeldDevices<int>.TryHold(IPlayerChannelsContext player, int device, double world) => player.Raid.TowerBoxes!.TryUnlock(device, player.Member.Id, world);

    /// <inheritdoc />
    bool IHeldDevices<int>.Holds(IPlayerChannelsContext player, int device) => player.Raid.TowerBoxes!.Unlocks(device, player.Member.Id);

    /// <inheritdoc />
    void IHeldDevices<int>.LetGo(IPlayerChannelsContext player) =>
        player.Raid.TowerBoxes!.ReleaseAll(player.Member.Id, player.Raid.WorldSeconds(player.Raid.Clock()));

    /// <inheritdoc />
    bool IHeldDevices<int>.Ended(IPlayerChannelsContext player, int device, uint frame)
    {
        if (player.Raid.TowerBoxes!.Get(device).Unlock != CurrentInteractionState.SuccessDisabled)
        {
            return false;
        }

        Started++;
        return true;
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        LaunchTowerBoxes design = player.Raid.TowerBoxes!.Design;
        BeaconContainer container = design.Container;
        return new SearchedContainer(target, LaunchTowerBoxCatalog.Interaction(target, TowerBoxUse.Search), Place(design, target, TowerBoxUse.Search), container.Location,
            design.Spots[target].Rotation.Yaw, container.AlignmentSeconds, null, false, null, 0, player.Raid.TowerBoxes.Get(target).Container.OpenedAt is not null,
            container.LootType, container.Interactions);
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.TowerBoxes!.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.TowerBoxes!.TrySearch(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    bool ISearchedContainers<int>.StillHeld(IPlayerChannelsContext player, int target) => player.Raid.TowerBoxes!.Searches(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world)
    {
        Opened++;
        player.Raid.TowerBoxes!.LookInside(target, world);
    }

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items) => player.Raid.TowerBoxes!.Store(target, items);

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.TowerBoxes!.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.TowerBoxes!.Release(target, player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) => Show(player, sender, target);

    private static (int Box, TowerBoxUse Use)? Find(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid is { TowerBoxes: not null, TowerBoxCatalog: { } catalog } ? catalog.Find(interaction) : null;

    private static Vector3D Place(LaunchTowerBoxes design, int box, TowerBoxUse use) =>
        design.Spots[box].Place(use == TowerBoxUse.Unlock ? design.UnlockLocation : design.Container.Location);

    private void Show(IPlayerChannelsContext player, ReliableSender sender, int box) =>
        _boxes.Service(sender, player.Raid.TowerBoxCatalog!, box,
            new TowerBoxShown(player.Raid.TowerBoxes!.Get(box), _search.Opened is { } open && open.Target == box ? open.ItemContainer : null));
}
