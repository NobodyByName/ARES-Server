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
/// The wrecks of ARCs as one player sees them while the client has their level, and the player's use of one: they pry it open and
/// search it like a loot container (<see cref="ContainerSearch{TTarget}"/>), after the breach of its hatch when it has one.
/// </summary>
internal sealed class PlayerHusks : ILootingFamily, ISearchedContainers<(int Husk, int Container)>
{
    // Tells the containers of one wreck from the next one's; no wreck has as many.
    private const int ContainersPerHusk = 16;

    private PlacedDeviceChannels<HuskView> _husks;
    private ContainerSearch<(int Husk, int Container)> _search = new();

    // The wreck this player breaches, and the input frame up to which they stood still.
    private (int Husk, uint Checked)? _breach;
    private int _cancelledBreaches;

    /// <summary>Creates the wrecks of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the wrecks; none in a raid without any.</param>
    public PlayerHusks(ChannelRange channels) => _husks = new PlacedDeviceChannels<HuskView>(channels);

    /// <summary>Wrecks whose state this client has.</summary>
    public int Ready => _husks.Ready;

    /// <summary>Hatches this player breached.</summary>
    public int Breached { get; private set; }

    /// <summary>Containers this player was the first to look into.</summary>
    public int Opened { get; private set; }

    /// <summary>Breaches and searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled => _cancelledBreaches + _search.Cancelled;

    /// <inheritdoc />
    /// <remarks>While the player breaches a wreck, or searches it before it opens.</remarks>
    public bool HoldsFrames(IPlayerChannelsContext player) => _breach is not null || _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerHusks copy = (PlayerHusks)MemberwiseClone();
        copy._husks = _husks.Copy();
        copy._search = _search.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel) => _husks.Failed(channel);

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

        if (found.Container is { } container)
        {
            _search.Press(player, (found.Husk, container), request);
        }
        else
        {
            Breach(player, found, request, now);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target)
    {
        if (Find(player, target) is not { } found || !_husks.Has(found.Husk))
        {
            return false;
        }

        HuskState state = player.Raid.Husks!.Get(found.Husk);
        return found.Container is { } container
            ? _search.Has((found.Husk, container)) || (state.Searchable && state.Containers[container].Shared.Player is null)
            : _breach?.Husk == found.Husk || state is { Searchable: false, Hold: null };
    }

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Find(player, target) is { } found && Place(player, found) is { } place ? PromptReach.Of(place.Location, InteractionMovementParameters.StationaryPromptDistance) : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => Find(player, target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Find(player, target) is { } found && _husks.Has(found.Husk);

    /// <inheritdoc />
    /// <remarks>Also ends the player's breach once it is through; the search sees to itself.</remarks>
    public void FollowInput(IPlayerChannelsContext player, double now)
    {
        if (_breach is not { } breach || player.Raid.Husks is not { } husks)
        {
            return;
        }

        if (!Breaching(husks, player.Member.Id, breach.Husk))
        {
            _breach = null;
            Through(player, breach.Husk, now);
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
        if (player.Raid is not { Husks: { } husks, HuskCatalog: { } catalog })
        {
            return;
        }

        _search.Service(player, sender, this, now);
        for (int husk = 0; husk < husks.Count; husk++)
        {
            ServiceHusk(player, sender, husks, catalog, husk);
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<(int Husk, int Container)>.Describe(IPlayerChannelsContext player, (int Husk, int Container) target)
    {
        HuskStates husks = player.Raid.Husks!;
        HuskCatalog catalog = player.Raid.HuskCatalog!;
        (BeaconContainer container, bool holdsEverySearch) = husks.Model(target.Husk).Containers[target.Container];
        HuskContainerState state = husks.Get(target.Husk).Containers[target.Container];
        HuskPlace place = husks.Design(target.Husk).Searches[target.Container];
        bool opened = state.Shared.OpenedAt is not null;
        double? hold = container.HoldSeconds > 0 && (!opened || holdsEverySearch)
            ? Math.Max(0, SkilledCharacter.BreachSeconds(player.Member.Skills, container.HoldSeconds) - state.KeptSeconds)
            : null;
        return new SearchedContainer((target.Husk * ContainersPerHusk) + target.Container, catalog.Interaction(new HuskTarget(target.Husk, target.Container)), place.Location, container.Location,
            place.Yaw, container.AlignmentSeconds, hold, container.EquipsRaiderTool, container.AnimationContainer, catalog.Animation(container.AnimationContainer), opened,
            container.LootType, container.Interactions);
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<(int Husk, int Container)>.Items(IPlayerChannelsContext player, (int Husk, int Container) target) =>
        player.Raid.Husks!.Items(target.Husk, target.Container);

    /// <inheritdoc />
    bool ISearchedContainers<(int Husk, int Container)>.TryHold(IPlayerChannelsContext player, (int Husk, int Container) target, double holdStartsAt, double world) =>
        player.Raid.Husks!.TrySearch(target.Husk, target.Container, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume);

    /// <inheritdoc />
    void ISearchedContainers<(int Husk, int Container)>.Open(IPlayerChannelsContext player, (int Husk, int Container) target, double world)
    {
        HuskStates husks = player.Raid.Husks!;
        bool first = husks.Get(target.Husk).Containers[target.Container].Shared.OpenedAt is null;
        husks.Open(target.Husk, target.Container, world);
        if (!first)
        {
            return;
        }

        Opened++;
        if (husks.Model(target.Husk).Containers[target.Container].Container is { EquipsRaiderTool: true, HoldSeconds: > 0, BreachItems: { } list })
        {
            GiveItems(player, list, player.Raid.Clock());
        }
    }

    /// <inheritdoc />
    void ISearchedContainers<(int Husk, int Container)>.Store(IPlayerChannelsContext player, (int Husk, int Container) target, IReadOnlyList<ContainerItem?> items) =>
        player.Raid.Husks!.Store(target.Husk, target.Container, items);

    /// <inheritdoc />
    void ISearchedContainers<(int Husk, int Container)>.SetSound(IPlayerChannelsContext player, (int Husk, int Container) target, ItemContainerSoundState sound) =>
        player.Raid.Husks!.SetSound(target.Husk, target.Container, sound);

    /// <inheritdoc />
    void ISearchedContainers<(int Husk, int Container)>.Release(IPlayerChannelsContext player, (int Husk, int Container) target, double world) =>
        player.Raid.Husks!.Release(target.Husk, target.Container, player.Member.Id, world);

    /// <inheritdoc />
    void ISearchedContainers<(int Husk, int Container)>.Show(IPlayerChannelsContext player, ReliableSender sender, (int Husk, int Container) target) =>
        ServiceHusk(player, sender, player.Raid.Husks!, player.Raid.HuskCatalog!, target.Husk);

    private static HuskTarget? Find(IPlayerChannelsContext player, ulong interaction) =>
        player.Raid is { Husks: not null, HuskCatalog: { } catalog } ? catalog.Find(interaction) : null;

    // Where the player uses a wreck; null for the hatch of one that has none to breach.
    private static HuskPlace? Place(IPlayerChannelsContext player, HuskTarget target)
    {
        Husk design = player.Raid.Husks!.Design(target.Husk);
        return target.Container is { } container ? design.Searches[container] : design.Breach;
    }

    private static bool Breaching(HuskStates husks, long player, int husk) => husks.Get(husk).Hold is { } hold && hold.Player == player;

    private static void GiveItems(IPlayerChannelsContext player, string list, double now) =>
        PlayerBreaches.GiveItems(player, player.Raid.GameData.Data.Loot.FindBreachItemList(list), now);

    // Starts to breach a hatch, once the raider tool is drawn and the character lined up.
    private void Breach(IPlayerChannelsContext player, HuskTarget target, InteractionRequest request, double now)
    {
        RaidWorld raid = player.Raid;
        HuskStates husks = raid.Husks!;
        if (husks.Model(target.Husk).Breach is not { Interaction: var interaction } || Place(player, target) is not { } place)
        {
            return;
        }

        double draw = (request.Request & PendulumInput.EquipToolRequestFlag) != 0 ? PlayerLoot.ToolDrawSeconds(raid.GameData.Items, player.Member.Weapons) : 0;
        double requested = raid.WorldSeconds(now) + draw;
        double hold = SkilledCharacter.BreachSeconds(player.Member.Skills, interaction.HoldSeconds);
        if (player.InteractionRunning || !husks.TryBreach(target.Husk, player.Member.Id, interaction.HoldStartsAt(requested), hold))
        {
            return;
        }

        _breach = (target.Husk, request.Frame);
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, requested, requested, interaction.HoldStartsAt(requested), 0,
            Animation: raid.HuskCatalog!.Animation(interaction.AnimationContainer), Immobilizes: true), null,
            InteractNodeSource.Of(raid.GameData.Data, interaction.AnimationContainer, place.Location, place.Yaw * Math.PI / 180, interaction.AlignmentSeconds,
                Math.Max(0, hold - husks.Get(target.Husk).KeptSeconds), restages: false));
    }

    // The player lets go of the hatch they breach, unless they were through already; null when they breach none.
    private InterruptionOutcome? LetGo(IPlayerChannelsContext player)
    {
        if (_breach is not { } breach || player.Raid.Husks is not { } husks)
        {
            return null;
        }

        _breach = null;
        double now = player.Raid.Clock();
        bool unfinished = Breaching(husks, player.Member.Id, breach.Husk);
        if (unfinished)
        {
            husks.ReleaseBreach(breach.Husk, player.Member.Id, player.Raid.WorldSeconds(now));
        }
        else
        {
            Through(player, breach.Husk, now);
        }

        player.ShownInteractionEvent(unfinished ? LastInteractionEvent.Failed : LastInteractionEvent.Succeeded);
        return unfinished ? InterruptionOutcome.Failed : InterruptionOutcome.Nothing;
    }

    // The player is through a hatch, which gives a raider with the skill for it some items.
    private void Through(IPlayerChannelsContext player, int husk, double now)
    {
        Breached++;
        if (player.Raid.Husks!.Model(husk).Breach?.BreachItems is { } list)
        {
            GiveItems(player, list, now);
        }
    }

    private void ServiceHusk(IPlayerChannelsContext player, ReliableSender sender, HuskStates husks, HuskCatalog catalog, int husk)
    {
        HuskView view = _search.Opened is { } opened && opened.Target.Husk == husk ? new HuskView(husks.Get(husk), opened.Target.Container, opened.ItemContainer) : new HuskView(husks.Get(husk));
        _husks.Service(sender, catalog, husk, view, husks.Present(husk) && player.LevelVisible(catalog.Cell(husk)));
    }
}
