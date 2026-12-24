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
/// The debris of the drops as one player sees it, wherever it is, and the player's search of a piece that holds something
/// (<see cref="ContainerSearch{TTarget}"/>).
/// </summary>
/// <param name="channels">The channels the pieces share.</param>
internal sealed class PlayerDebris(ChannelRange channels) : ILootingFamily, ISearchedContainers<int>
{
    private SpawnedActorChannels<DebrisShown> _pieces = new(channels);
    private ContainerSearch<int> _search = new();

    /// <summary>Pieces this client has.</summary>
    public int Ready => _pieces.Ready;

    /// <summary>Pieces this player looked into.</summary>
    public int Opened { get; private set; }

    /// <summary>Searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _search.Cancelled;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerDebris copy = (PlayerDebris)MemberwiseClone();
        copy._pieces = _pieces.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _pieces.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } piece)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !_search.Busy && Usable(player, request.Target))
        {
            _search.Press(player, piece, request);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Find(player, target) is { } piece && _pieces.Has(piece) && (_search.Has(piece) || View(player.Raid, piece) is { Usable: true, Container.Player: null });

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } piece && _pieces.Has(piece)
            ? PromptReach.Of(player.Raid.Debris[piece].SearchLocation, InteractionMovementParameters.StationaryPromptDistance)
            : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } piece && _pieces.Has(piece);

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
        _search.Service(player, sender, this, now);
        FallingDebris debris = player.Raid.Debris;
        _pieces.CloseOthers(sender, player.Raid.DebrisBunches, debris.There);
        foreach (int piece in debris.There)
        {
            Show(player, sender, piece);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        DebrisPiece piece = player.Raid.Debris[target];
        BeaconContainer container = piece.Debris.Container!;
        return new SearchedContainer(target, DebrisBunches.Interaction(target), piece.SearchLocation, container.Location, piece.Rotation.Yaw, container.AlignmentSeconds,
            null, false, null, 0, player.Raid.Debris.Container(target).State.OpenedAt is not null, container.LootType, container.Interactions)
        {
            TakeOnly = true,
        };
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.Debris.Container(target).Items;

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.Debris.Get(target, world) is { Usable: true } && player.Raid.Debris.Container(target).TrySearch(player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    bool ISearchedContainers<int>.StillHeld(IPlayerChannelsContext player, int target) => Holds(player, target);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world)
    {
        Opened++;
        player.Raid.Debris.Container(target).LookInside(world);
    }

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items)
    {
        if (Holds(player, target))
        {
            player.Raid.Debris.Container(target).Store(items);
        }
    }

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.Debris.Container(target).SetSound(sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.Debris.Container(target).Release(player.Member.Id);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) => Show(player, sender, target);

    private static int? Find(IPlayerChannelsContext player, ulong interaction) => player.Raid.DebrisBunches.Find(interaction);

    private static bool Holds(IPlayerChannelsContext player, int piece) => player.Raid.Debris.Container(piece).State.Player == player.Member.Id;

    private static DebrisView? View(RaidWorld raid, int piece) => raid.Debris.Get(piece, raid.WorldSeconds(raid.Clock()));

    private void Show(IPlayerChannelsContext player, ReliableSender sender, int piece) => _pieces.Service(sender, player.Raid.DebrisBunches, piece,
        View(player.Raid, piece) is { } view ? new DebrisShown(view, _search.Opened is { } open && open.Target == piece ? open.ItemContainer : null) : null);
}
