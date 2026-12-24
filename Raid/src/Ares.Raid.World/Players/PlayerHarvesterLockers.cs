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
/// The lockers in a Harvester as one player sees them while the client has their level, and the player's use of one: they
/// breach its hatch with the raider tool, then search it like a loot container (<see cref="ContainerSearch{TTarget}"/>).
/// </summary>
internal sealed class PlayerHarvesterLockers : ILootingFamily, ISearchedContainers<int>
{
    private PlacedDeviceChannels<HarvesterLockerView> _lockers;
    private ContainerSearch<int> _search = new();

    // The locker this player breaches, and the input frame up to which they stood still.
    private (int Locker, uint Checked)? _breach;
    private int _cancelledBreaches;

    /// <summary>Creates the lockers of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the lockers; none in a raid without a Harvester.</param>
    public PlayerHarvesterLockers(ChannelRange channels) => _lockers = new PlacedDeviceChannels<HarvesterLockerView>(channels);

    /// <summary>Lockers whose state this client has.</summary>
    public int Ready => _lockers.Ready;

    /// <summary>Lockers this player breached.</summary>
    public int Breached { get; private set; }

    /// <summary>Breaches and searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _cancelledBreaches + _search.Cancelled;

    /// <inheritdoc />
    /// <remarks>While the player breaches a locker, or searches it before it opens.</remarks>
    public bool HoldsFrames(IPlayerChannelsContext player) => _breach is not null || _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerHarvesterLockers copy = (PlayerHarvesterLockers)MemberwiseClone();
        copy._lockers = _lockers.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _lockers.Failed(channel);

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (Find(player, request.Target) is not { } found)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || _breach is not null || _search.Busy || !Usable(player, request.Target))
        {
            return true;
        }

        if (found.Use == LockerUse.Search)
        {
            _search.Press(player, found.Locker, request);
        }
        else
        {
            Breach(player, found.Locker, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target)
    {
        if (Find(player, target) is not { } found || !_lockers.Has(found.Locker))
        {
            return false;
        }

        HarvesterLockerState state = player.Raid.Lockers!.Get(found.Locker);
        return found.Use == LockerUse.Breach
            ? _breach?.Locker == found.Locker || state is { Breached: false, Hold: null }
            : _search.Has(found.Locker) || state is { Breached: true, Hold: null };
    }

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } found ? PromptReach.Of(Place(player.Raid.Lockers!.Design(found.Locker), found.Use), InteractionMovementParameters.StationaryPromptDistance) : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } found && _lockers.Has(found.Locker);

    /// <inheritdoc />
    /// <remarks>Also ends the player's breach once it is through; the search sees to itself.</remarks>
    public void FollowInput(IPlayerChannelsContext player, double now)
    {
        if (_breach is not { } breach || player.Raid.Lockers is not { } lockers)
        {
            return;
        }

        if (!Breaching(lockers, player.Member.Id, breach.Locker))
        {
            _breach = null;
            Breached++;
            player.HoldFrames(now + PlayerChannels.BreachEndingSeconds);
            player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
        }
        else if (player.MovedSince(breach.Checked))
        {
            LetGo(player);
            _cancelledBreaches++;
        }
        else
        {
            _breach = breach with { Checked = Math.Max(breach.Checked, player.InputFrame ?? breach.Checked) };
        }
    }

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player)
    {
        LetGo(player);
        _search.LetGo(player, this);
    }

    /// <inheritdoc />
    /// <remarks>What was done of a breach is kept, so it goes on from there next time.</remarks>
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now)
    {
        if (LetGo(player) is { } outcome)
        {
            return outcome;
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
        if (player.Raid is not { Lockers: { } lockers, LockerCatalog: { } catalog })
        {
            return;
        }

        _search.Service(player, sender, this, now);
        for (int locker = 0; locker < lockers.Count; locker++)
        {
            ServiceLocker(player, sender, lockers, catalog, locker);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<int>.Describe(IPlayerChannelsContext player, int target)
    {
        HarvesterLocker locker = player.Raid.Lockers!.Design(target);
        return new SearchedContainer(target, player.Raid.LockerCatalog!.Interaction(target, LockerUse.Search), locker.SearchLocation, locker.SearchOffset, 0, locker.SearchAlignmentSeconds,
            null, false, null, 0, player.Raid.Lockers.Get(target).OpenedAt is not null, locker.LootType, []);
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<int>.Items(IPlayerChannelsContext player, int target) => player.Raid.Lockers!.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<int>.TryHold(IPlayerChannelsContext player, int target, double holdStartsAt, double world) =>
        player.Raid.Lockers!.TrySearch(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    void ISearchedContainers<int>.Open(IPlayerChannelsContext player, int target, double world) => player.Raid.Lockers!.Open(target, world);

    /// <inheritdoc />
    void ISearchedContainers<int>.Store(IPlayerChannelsContext player, int target, IReadOnlyList<ContainerItem?> items) => player.Raid.Lockers!.Store(target, items);

    /// <inheritdoc />
    void ISearchedContainers<int>.SetSound(IPlayerChannelsContext player, int target, ItemContainerSoundState sound) => player.Raid.Lockers!.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<int>.Release(IPlayerChannelsContext player, int target, double world) => player.Raid.Lockers!.Release(target, player.Member.Id, world);

    /// <inheritdoc />
    void ISearchedContainers<int>.Show(IPlayerChannelsContext player, ReliableSender sender, int target) =>
        ServiceLocker(player, sender, player.Raid.Lockers!, player.Raid.LockerCatalog!, target);

    private static (int Locker, LockerUse Use)? Find(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid is { Lockers: not null, LockerCatalog: { } catalog } ? catalog.Find(interaction) : null;

    private static Vector3D Place(HarvesterLocker locker, LockerUse use) => use == LockerUse.Breach ? locker.BreachLocation : locker.SearchLocation;

    private static bool Breaching(HarvesterLockerStates lockers, long player, int locker) => lockers.Get(locker).Hold is { EndsAt: not null } hold && hold.Player == player;

    // Starts to breach a locker, once the raider tool is drawn and the character lined up.
    private void Breach(IPlayerChannelsContext player, int locker, InteractionRequest request, double now)
    {
        RaidWorld raid = player.Raid;
        HarvesterLockerStates lockers = raid.Lockers!;
        HarvesterLocker design = lockers.Design(locker);
        BunkerInteraction interaction = design.Breach;
        double draw = (request.Request & PendulumInput.EquipToolRequestFlag) != 0 ? PlayerLoot.ToolDrawSeconds(raid.GameData.Items, player.Member.Weapons) : 0;
        double requested = raid.WorldSeconds(now) + draw;
        double hold = SkilledCharacter.BreachSeconds(player.Member.Skills, interaction.HoldSeconds);
        if (player.InteractionRunning || !lockers.TryBreach(locker, player.Member.Id, interaction.HoldStartsAt(requested), hold))
        {
            return;
        }

        _breach = (locker, request.Frame);
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, requested, requested, interaction.HoldStartsAt(requested), 0, Immobilizes: true), null,
            InteractNodeSource.Of(raid.GameData.Data, interaction.AnimationContainer, design.AlignmentLocation, design.AlignmentYaw * Math.PI / 180, interaction.AlignmentSeconds,
                Math.Max(0, hold - lockers.Get(locker).KeptSeconds), restages: false));
    }

    // The player lets go of the locker they breach, unless they were through already; null when they breach none.
    private InterruptionOutcome? LetGo(IPlayerChannelsContext player)
    {
        if (_breach is not { } breach || player.Raid.Lockers is not { } lockers)
        {
            return null;
        }

        _breach = null;
        bool unfinished = Breaching(lockers, player.Member.Id, breach.Locker);
        if (unfinished)
        {
            lockers.Release(breach.Locker, player.Member.Id, player.Raid.WorldSeconds(player.Raid.Clock()));
        }
        else
        {
            Breached++;
        }

        player.ShownInteractionEvent(unfinished ? LastInteractionEvent.Failed : LastInteractionEvent.Succeeded);
        return unfinished ? InterruptionOutcome.Failed : InterruptionOutcome.Nothing;
    }

    private void ServiceLocker(IPlayerChannelsContext player, ReliableSender sender, HarvesterLockerStates lockers, HarvesterLockerCatalog catalog, int locker)
    {
        int? open = _search.Opened is { } opened && opened.Target == locker ? opened.ItemContainer : null;
        _lockers.Service(sender, catalog, locker, new HarvesterLockerView(lockers.Get(locker), open), lockers.Present(locker) && player.LevelVisible(catalog.Cell(locker)));
    }
}
