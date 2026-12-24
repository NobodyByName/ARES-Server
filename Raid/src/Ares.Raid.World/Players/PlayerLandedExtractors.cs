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
/// The landed extractors as one player sees them, wherever they are, and the player's breaches and searches of their
/// hatches. A closed hatch is breached with the raider tool; a breach that is cut short goes on from there next time. A
/// breached hatch is searched like a loot container (<see cref="ContainerSearch{TTarget}"/>), and what the player leaves
/// inside stays.
/// </summary>
internal sealed class PlayerLandedExtractors : ILootingFamily, ISearchedContainers<ExtractorTarget>
{
    // The extractor's own, then that of the actor that brings it down.
    private const int ChannelsPerExtractor = 2;

    private readonly ChannelRange _channels;
    private Dictionary<int, Link> _links = [];
    private HashSet<int> _failed = [];

    // The extractors that hang far above their place on this client, because it refused the actor that brings them down.
    private HashSet<int> _stranded = [];
    private ReliableKey[]? _exports;
    private ContainerSearch<ExtractorTarget> _search = new();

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
    public int Cancelled => _search.Cancelled;

    /// <summary>Descents this client refused; it gets those extractors again once they are down.</summary>
    public int RefusedDescents { get; private set; }

    /// <inheritdoc />
    /// <remarks>While the player breaches or searches a hatch, before it opens.</remarks>
    public bool HoldsFrames(IPlayerChannelsContext player) => _search.Searching;

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerLandedExtractors copy = (PlayerLandedExtractors)MemberwiseClone();
        copy._links = new Dictionary<int, Link>(_links);
        copy._failed = [.. _failed];
        copy._stranded = [.. _stranded];
        copy._search = _search.Copy();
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
    public bool ClosesMenu(IPlayerChannelsContext player, InteractionRequest request) => _search.ClosesMenu(request);

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        if (LandedExtractorCatalog.Find(request.Target, player.Raid.Extractors) is not { } target)
        {
            return false;
        }

        if (!repeated && (request.Request & PendulumInput.PressRequest) != 0 && !_search.Busy && Usable(player, request.Target))
        {
            _search.Press(player, target, request);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        Delivered(player, target) is { } found && (_search.Has(found) || player.Raid.Extractors!.Free(found));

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
    public bool NeedsFreeHands(IPlayerChannelsContext player, ulong target) => Knows(player, target);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => Delivered(player, target) is not null;

    /// <inheritdoc />
    public void Release(IPlayerChannelsContext player) => _search.LetGo(player, this);

    /// <inheritdoc />
    /// <remarks>A push ends a breach like a shock does. What was done of it is kept, so it goes on from there next time.</remarks>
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
        if (player.Raid is not { Extractors: { } extractors, ExtractorCatalog: { } catalog })
        {
            return;
        }

        _search.Service(player, sender, this, now);
        for (int index = 0; index < extractors.Count; index++)
        {
            ServiceExtractor(sender, catalog, extractors.Get(index));
        }
    }

    /// <inheritdoc />
    SearchedContainer ISearchedContainers<ExtractorTarget>.Describe(IPlayerChannelsContext player, ExtractorTarget target)
    {
        LandedExtractorStates extractors = player.Raid.Extractors!;
        ExtractorHatch hatch = extractors.Design.Hatches[target.Hatch];
        LandedExtractor extractor = extractors.Get(target.Extractor);
        ExtractorHatchView view = extractor.Hatches[target.Hatch];
        double? breach = view.OpenedAt is null ? Math.Max(0, SkilledCharacter.BreachSeconds(player.Member.Skills, hatch.HoldSeconds) - view.KeptSeconds) : null;
        return new SearchedContainer((target.Extractor * extractors.Design.Hatches.Length) + target.Hatch, LandedExtractorCatalog.Interaction(target), Place(extractors, target),
            hatch.Location, extractor.Yaw, hatch.AlignmentSeconds, breach, hatch.EquipsRaiderTool, hatch.AnimationContainer, player.Raid.ExtractorCatalog!.Animation(hatch),
            view.OpenedAt is not null, hatch.LootType, hatch.Interactions);
    }

    /// <inheritdoc />
    IReadOnlyList<ContainerItem?> ISearchedContainers<ExtractorTarget>.Items(IPlayerChannelsContext player, ExtractorTarget target) => player.Raid.Extractors!.Items(target);

    /// <inheritdoc />
    bool ISearchedContainers<ExtractorTarget>.TryHold(IPlayerChannelsContext player, ExtractorTarget target, double holdStartsAt, double world) =>
        player.Raid.Extractors!.TryHold(target, player.Member.Id, holdStartsAt, player.Member.LootReveal.Volume, world);

    /// <inheritdoc />
    void ISearchedContainers<ExtractorTarget>.Open(IPlayerChannelsContext player, ExtractorTarget target, double world)
    {
        LandedExtractorStates extractors = player.Raid.Extractors!;
        if (extractors.Get(target.Extractor).Hatches[target.Hatch].OpenedAt is null)
        {
            Breached++;
        }

        extractors.Open(target, world);
    }

    /// <inheritdoc />
    void ISearchedContainers<ExtractorTarget>.Store(IPlayerChannelsContext player, ExtractorTarget target, IReadOnlyList<ContainerItem?> items) =>
        player.Raid.Extractors!.Store(target, items);

    /// <inheritdoc />
    void ISearchedContainers<ExtractorTarget>.SetSound(IPlayerChannelsContext player, ExtractorTarget target, ItemContainerSoundState sound) =>
        player.Raid.Extractors!.SetSound(target, sound);

    /// <inheritdoc />
    void ISearchedContainers<ExtractorTarget>.Release(IPlayerChannelsContext player, ExtractorTarget target, double world) =>
        player.Raid.Extractors!.Release(target, player.Member.Id, world);

    /// <inheritdoc />
    void ISearchedContainers<ExtractorTarget>.Show(IPlayerChannelsContext player, ReliableSender sender, ExtractorTarget target) =>
        ServiceExtractor(sender, player.Raid.ExtractorCatalog!, player.Raid.Extractors!.Get(target.Extractor));

    private static Vector3D Place(LandedExtractorStates extractors, ExtractorTarget target) =>
        extractors.Get(target.Extractor).Place(extractors.Design.Hatches[target.Hatch].Location);

    // The hatch an interaction names, once the client has it.
    private ExtractorTarget? Delivered(IPlayerChannelsContext player, ulong interaction) =>
        LandedExtractorCatalog.Find(interaction, player.Raid.Extractors) is { } target && !_failed.Contains(target.Extractor)
        && _links.TryGetValue(target.Extractor, out Link? link) && link.Stage == Stage.Open ? target : null;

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

    private ExtractorView View(LandedExtractor extractor) => _search.Opened is { } open && open.Target.Extractor == extractor.Index
        ? new ExtractorView(extractor, open.Target.Hatch, open.ItemContainer)
        : new ExtractorView(extractor);

    // An extractor on this connection: the bunch its stage waits for, what the client has of it, and whether it was on its
    // way down when it was spawned.
    private sealed record Link(Stage Stage, ReliableKey Key, ExtractorView Shown, bool Descends);
}
