using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The landed extractors as one player sees them, wherever they are, and the player's breaches and searches of their
/// hatches. A closed hatch is breached with the raider tool; a breach that is cut short goes on from there next time. A
/// breached hatch is searched like a loot container: its unseen items are revealed one by one (<see cref="LootReveal"/>),
/// and what the player leaves inside stays.
/// </summary>
internal sealed class PlayerLandedExtractors : ILootingFamily
{
    // The extractor's own, then that of the actor that brings it down.
    private const int ChannelsPerExtractor = 2;

    // How far (cm) the player may be from the hatch whose loot screen they have open.
    private const double CloseDistance = InteractionMovementParameters.StationaryPromptDistance + LootInteractions.ServerPromptLeeway;

    private readonly ChannelRange _channels;
    private Dictionary<int, Link> _links = [];
    private HashSet<int> _failed = [];

    // The extractors that hang far above their place on this client, because it refused the actor that brings them down.
    private HashSet<int> _stranded = [];
    private ReliableKey[]? _exports;
    private LootReveal _reveal = new();

    // The hatch pressed since the last service, and whether the press takes the raider tool out first; the search that runs;
    // the hatch that is open, as the player's container of that id; and whether the client closed its looting menu.
    private (ExtractorTarget Target, bool DrawsTool)? _press;
    private Search? _search;
    private (ExtractorTarget Target, int ItemContainer)? _open;
    private bool _closeRequested;

    /// <summary>Creates the extractors of a connection that has none of them yet.</summary>
    /// <param name="channels">The channels of the extractors, two each; none in a raid without them.</param>
    public PlayerLandedExtractors(ChannelRange channels) => _channels = channels;

    private enum Stage
    {
        Spawning,
        NamingComponents,
        SettingHatches,
        Open,
        Closing,
    }

    /// <summary>Channels a raid needs for its extractors.</summary>
    /// <param name="extractors">Most extractors that can come down.</param>
    /// <returns>The number of channels.</returns>
    public static int ChannelCount(int extractors) => ChannelsPerExtractor * extractors;

    /// <summary>Extractors whose state this client has.</summary>
    public int Ready => _links.Values.Count(link => link.Stage == Stage.Open);

    /// <summary>Hatches this player breached.</summary>
    public int Breached { get; private set; }

    /// <summary>Breaches and searches this player broke off, or that had no room for what is inside.</summary>
    public int Cancelled { get; private set; }

    /// <summary>Descents this client refused; it gets those extractors again once they are down.</summary>
    public int RefusedDescents { get; private set; }

    /// <inheritdoc />
    /// <remarks>While the player breaches or searches a hatch, before it opens.</remarks>
    public bool HoldsFrames(IPlayerChannelsContext player) => _search is not null;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerLandedExtractors copy = (PlayerLandedExtractors)MemberwiseClone();
        copy._links = new Dictionary<int, Link>(_links);
        copy._failed = [.. _failed];
        copy._stranded = [.. _stranded];
        copy._reveal = _reveal.Copy();
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (_channels.IndexOf(channel) is not { } index)
        {
            return false;
        }

        if (index % ChannelsPerExtractor == 0)
        {
            _failed.Add(index / ChannelsPerExtractor);
        }
        else if (_stranded.Add(index / ChannelsPerExtractor))
        {
            RefusedDescents++;
        }

        return true;
    }

    /// <inheritdoc />
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request)
    {
        if (_open is null || (request.Request & PendulumInput.LootingMenuClosedRequest) == 0)
        {
            return false;
        }

        _closeRequested = true;
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (LandedExtractorCatalog.Find(request.Target, player.Raid.Extractors) is not { } target)
        {
            return false;
        }

        if (repeated || (request.Request & PendulumInput.PressRequest) == 0 || _press is not null || _search is not null || _open is not null || !Usable(player, request.Target))
        {
            return true;
        }

        _press = (target, (request.Request & PendulumInput.EquipToolRequestFlag) != 0);

        // The search immobilizes the character, which blocks reloading from the press.
        player.Member.Weapons.InteractionBlocksReload(request.Frame);
        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Delivered(player, target) is { } found && (_search?.Target == found || _open?.Target == found || player.Raid.Extractors!.Free(found));

    /// <inheritdoc />
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return Delivered(player, target) is { } found ? PromptReach.Of(Place(player.Raid.Extractors!, found), InteractionMovementParameters.StationaryPromptDistance) : null;
    }

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => LandedExtractorCatalog.Find(target, player.Raid.Extractors) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Delivered(player, target) is not null;

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => LetGo(player);

    /// <inheritdoc />
    /// <remarks>A push ends a breach like a shock does. What was done of it is kept, so it goes on from there next time.</remarks>
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now)
    {
        if (!LetGo(player))
        {
            return InterruptionOutcome.Nothing;
        }

        player.ShownInteractionEvent(LastInteractionEvent.Failed);
        return InterruptionOutcome.Failed;
    }

    // The player's breach or search ends, and the hatch they have open closes with what they left inside. Returns whether
    // there was one.
    private bool LetGo(IPlayerChannelsContext player)
    {
        _press = null;
        _closeRequested = false;
        if (player.Raid.Extractors is not { } extractors)
        {
            return false;
        }

        double world = player.Raid.WorldSeconds(player.Raid.Clock());
        if (_open is { } open)
        {
            Close(player, extractors, open.Target, world);
            return true;
        }

        if (_search is not { } search)
        {
            return false;
        }

        _search = null;
        extractors.Release(search.Target, player.Member.Id, world);
        return true;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (player.Raid is not { Extractors: { } extractors, ExtractorCatalog: { } catalog })
        {
            return;
        }

        ServiceSearch(player, sender, extractors, catalog, now);
        for (int index = 0; index < extractors.Count; index++)
        {
            ServiceExtractor(sender, catalog, extractors.Get(index));
        }
    }

    private static Vector3D Place(LandedExtractorStates extractors, ExtractorTarget target) =>
        extractors.Get(target.Extractor).Place(extractors.Design.Hatches[target.Hatch].Location);

    // Where the search starts relative to the extractor, as the interactor reports it.
    private static Vector3D SearchLocation(ExtractorHatch hatch)
    {
        return new Vector3D(Floor(hatch.Location.X), Floor(hatch.Location.Y), Floor(hatch.Location.Z));

        static double Floor(double value) => Math.Floor(value / LootContainerBlueprintMembers.SearchLocationStep) * LootContainerBlueprintMembers.SearchLocationStep;
    }

    private static bool HasRoom(IPlayerChannelsContext player, LandedExtractorStates extractors, ExtractorTarget target) =>
        player.Member.Inventory.CanOpen(extractors.Items(target));

    // The hatch an interaction names, once the client has it.
    private ExtractorTarget? Delivered(IPlayerChannelsContext player, ulong interaction) =>
        LandedExtractorCatalog.Find(interaction, player.Raid.Extractors) is { } target && !_failed.Contains(target.Extractor)
        && _links.TryGetValue(target.Extractor, out Link? link) && link.Stage == Stage.Open ? target : null;

    // Runs this player's search like that of a loot container: starts it from a press unless someone else is at the hatch,
    // ends it on movement, opens the hatch when the hold ends, reveals its hidden items, and closes it when the player closes
    // the looting menu or walks away.
    private void ServiceSearch(IPlayerChannelsContext player, ReliableSender sender, LandedExtractorStates extractors, LandedExtractorCatalog catalog, double now)
    {
        if (_press is { } press)
        {
            _press = null;
            Start(player, sender, extractors, catalog, press.Target, press.DrawsTool, now);
        }

        if (_search is not null)
        {
            // The loot screen's call names the character's interactor.
            player.ExportInteractor(sender);
        }

        if (_search is { } search)
        {
            if (player.MovedSince(search.Frame) || !HasRoom(player, extractors, search.Target))
            {
                _search = null;
                extractors.Release(search.Target, player.Member.Id, player.Raid.WorldSeconds(now));
                Show(sender, extractors, catalog, search.Target);
                Cancelled++;
                player.ShownInteractionEvent(LastInteractionEvent.Failed);
            }
            else if (now >= search.OpensAt && player.InteractorExported)
            {
                Open(player, sender, extractors, catalog, search, now);
            }
            else if (player.Raid.WorldSeconds(now) >= search.HoldStartsAt)
            {
                extractors.SetSound(search.Target, ItemContainerSoundState.Opening);
            }
        }
        else if (_open is { } open)
        {
            if (_closeRequested || (player.InputPosition is { } feet && (Double3.From(feet) - Double3.From(Place(extractors, open.Target))).Length() > CloseDistance))
            {
                Close(player, extractors, open.Target, player.Raid.WorldSeconds(now));
                Show(sender, extractors, catalog, open.Target);
                player.SucceedInteraction();
                player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
                sender.Queue(Bunches.Actor(ChannelLayout.Pawn, player.Raid.State.InteractorCall(player.Player, FunctionNames.ClientEndInteractionSuccessfullyImplementation,
                    LandedExtractorCatalog.Interaction(open.Target), ExtractorClasses.InteractionClass).Write));
            }
            else
            {
                Reveal(player, extractors, open.Target, now);
            }
        }

        _closeRequested = false;
    }

    // Starts to breach a hatch, or to search a breached one, which takes no hold.
    private void Start(IPlayerChannelsContext player, ReliableSender sender, LandedExtractorStates extractors, LandedExtractorCatalog catalog, ExtractorTarget target, bool drawsTool,
        double now)
    {
        RaidWorld raid = player.Raid;
        ExtractorHatch hatch = extractors.Design.Hatches[target.Hatch];
        ExtractorHatchView view = extractors.Get(target.Extractor).Hatches[target.Hatch];
        bool breaches = view.OpenedAt is null;
        double draw = drawsTool && hatch.EquipsRaiderTool && breaches ? PlayerLoot.ToolDrawSeconds(raid.GameData.Items, player.Member.Weapons) : 0;
        double requested = raid.WorldSeconds(now) + draw;
        double holdStartsAt = requested + hatch.AlignmentSeconds;
        if (player.InteractionRunning || !HasRoom(player, extractors, target)
            || !extractors.TryHold(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume, raid.WorldSeconds(now)))
        {
            return;
        }

        double hold = breaches ? Math.Max(0, SkilledCharacter.BreachSeconds(player.Member.Skills, hatch.HoldSeconds) - view.KeptSeconds) : LootInteractions.OpenedHoldSeconds;
        _search = new Search(target, player.InputFrame ?? 0, requested, holdStartsAt, now + draw + hatch.AlignmentSeconds + hold);
        Show(sender, extractors, catalog, target);
        InteractNodeSource? node = breaches
            ? InteractNodeSource.Of(raid.GameData.Data, hatch.AnimationContainer, Place(extractors, target), extractors.Get(target.Extractor).Yaw * Math.PI / 180,
                hatch.AlignmentSeconds, hold, restages: true)
            : null;
        player.ShowInteraction(new PawnInteraction(LandedExtractorCatalog.Interaction(target), LastInteractionEvent.AlignmentStarted, requested, requested, holdStartsAt, 0,
            SearchLocation(hatch), catalog.Animation(hatch), Immobilizes: true), null, node);
    }

    // Opens the hatch at the end of the hold, its unseen items hidden, and the client's loot screen on it.
    private void Open(IPlayerChannelsContext player, ReliableSender sender, LandedExtractorStates extractors, LandedExtractorCatalog catalog, Search search, double now)
    {
        RaidWorld raid = player.Raid;
        ExtractorTarget target = search.Target;
        ExtractorHatch hatch = extractors.Design.Hatches[target.Hatch];
        ulong interaction = LandedExtractorCatalog.Interaction(target);
        IReadOnlyList<ContainerItem?> items = extractors.Items(target);
        IReadOnlyList<ItemSearchStatus>? statuses = _reveal.Start((target.Extractor * extractors.Design.Hatches.Length) + target.Hatch, items, now,
            raid.GameData.LootRules.RevealDelaySeconds(null, [hatch.LootType]) ?? LootInteractionDefaults.MinOpenDelaySeconds, player.Member.LootReveal.DurationMultiplier);
        int id = player.Member.Inventory.OpenWorldContainer(items, raid.GameData.Items.UnitWeights, statuses, revealTime: _reveal.Interval);
        bool first = extractors.Get(target.Extractor).Hatches[target.Hatch].OpenedAt is null;
        raid.Experience.Interacted(player.Member, interaction, hatch.Interactions, first);
        extractors.Open(target, raid.WorldSeconds(now));
        extractors.SetSound(target, _reveal.Sound(now));
        _search = null;
        _open = (target, id);
        if (first)
        {
            Breached++;
        }

        Show(sender, extractors, catalog, target);
        sender.Queue(Bunches.Actor(ChannelLayout.Pawn,
            raid.State.InteractorCall(player.Player, FunctionNames.ClientOpenUiInteractionScreen, interaction, ExtractorClasses.InteractionClass).Write));
        player.RunInteraction(new PawnInteraction(interaction, LastInteractionEvent.Restaged, search.RequestedAt, search.RequestedAt, search.RequestedAt + hatch.AlignmentSeconds,
            player.NextInteractionSequence(), SearchLocation(hatch), catalog.Animation(hatch)));
        player.ShownInteractionEvent(LastInteractionEvent.Restaged);
    }

    // Shows the hidden slots whose reveal is due.
    private void Reveal(IPlayerChannelsContext player, LandedExtractorStates extractors, ExtractorTarget target, double now)
    {
        RaidInventory inventory = player.Member.Inventory;
        LootStates states = player.Raid.LootStates;
        double chance = player.Member.LootReveal.DoubleRevealChance;
        while (_reveal.Next(now, inventory.LootItems, inventory.LootSearchStatuses, () => states.RollsDoubleReveal(chance)) is { } reveal)
        {
            inventory.RevealLootSlots(reveal.Revealed, reveal.Searching);
        }

        extractors.SetSound(target, _reveal.Sound(now));
    }

    // Closes the open hatch: the reveal stops and what the player left inside stays.
    private void Close(IPlayerChannelsContext player, LandedExtractorStates extractors, ExtractorTarget target, double world)
    {
        RaidInventory inventory = player.Member.Inventory;
        _reveal.Stop(inventory.LootItems, inventory.LootSearchStatuses);
        extractors.Store(target, inventory.CloseWorldContainer());
        extractors.Release(target, player.Member.Id, world);
        _open = null;
    }

    // Shows the client a hatch as it is now, before anything that follows.
    private void Show(ReliableSender sender, LandedExtractorStates extractors, LandedExtractorCatalog catalog, ExtractorTarget target) =>
        ServiceExtractor(sender, catalog, extractors.Get(target.Extractor));

    // Gives the client an extractor: exports what it names, spawns it, brings it down when it is still on its way, names its
    // hatches, then sends their state. The channel gets every later change.
    private void ServiceExtractor(ReliableSender sender, LandedExtractorCatalog catalog, LandedExtractor extractor)
    {
        int index = extractor.Index;
        if (_failed.Contains(index))
        {
            return;
        }

        _exports ??= [.. catalog.ExportBunches().Select(sender.Queue)];
        if (Array.Exists(_exports, sender.Pending))
        {
            return;
        }

        int channel = _channels.Channel(ChannelsPerExtractor * index);
        if (!_links.TryGetValue(index, out Link? link))
        {
            _links[index] = new Link(Stage.Spawning, sender.Queue(catalog.OpenBunch(extractor, channel, sender.NextSequence(channel))), new ExtractorView(extractor), extractor.Descending);
            return;
        }

        if (link.Stage == Stage.Open)
        {
            // Opened again, it is spawned at its place.
            if (!extractor.Descending && _stranded.Remove(index))
            {
                _links[index] = link with { Stage = Stage.Closing, Key = sender.Queue(Bunches.Close(channel, Bunches.Relevancy)) };
                return;
            }

            ExtractorView view = View(extractor);
            if (view == link.Shown)
            {
                return;
            }

            if (catalog.UpdateBunch(channel, link.Shown, view) is { } update)
            {
                sender.Queue(update);
            }

            _links[index] = link with { Shown = view };
            return;
        }

        if (sender.Pending(link.Key))
        {
            return;
        }

        switch (link.Stage)
        {
            case Stage.Spawning:
                if (link.Descends)
                {
                    sender.Queue(catalog.DescentBunch(extractor, channel + 1, sender.NextSequence(channel + 1)));
                }

                _links[index] = link with { Stage = Stage.NamingComponents, Key = sender.Queue(LandedExtractorCatalog.ComponentExportBunch(extractor)) };
                break;
            case Stage.NamingComponents:
                // The hatches of the state the extractor was spawned with; a later one follows as an update.
                _links[index] = link with { Stage = Stage.SettingHatches, Key = sender.Queue(catalog.HatchBunch(link.Shown, channel)) };
                break;
            case Stage.SettingHatches:
                _links[index] = link with { Stage = Stage.Open };
                break;
            case Stage.Closing:
                _links.Remove(index);
                break;
        }
    }

    private ExtractorView View(LandedExtractor extractor) =>
        _open is { } open && open.Target.Extractor == extractor.Index ? new ExtractorView(extractor, open.Target.Hatch, open.ItemContainer) : new ExtractorView(extractor);

    // An extractor on this connection: the bunch its stage waits for, what the client has of it, and whether it was on its
    // way down when it was spawned.
    private sealed record Link(Stage Stage, ReliableKey Key, ExtractorView Shown, bool Descends);

    // A breach or search that runs: its input frame, when it was requested and when its hold starts (world time), and when the
    // hatch opens (raid clock).
    private sealed record Search(ExtractorTarget Target, uint Frame, double RequestedAt, double HoldStartsAt, double OpensAt);
}
