using Ares.Common.Game.Loot;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Loot;

/// <summary>What clients see of a wreck's search interaction.</summary>
/// <param name="State">Its state: usable, in use, or done with.</param>
/// <param name="OpenedAt">Server time the wreck was opened by the player who has it open now, or null.</param>
/// <param name="FirstOpenedAt">Server time anyone first opened it, or null.</param>
/// <param name="Searched">Whether its first search got past its delay, so that the next one has none.</param>
public readonly record struct ArcWreckView(CurrentInteractionState State, double? OpenedAt, double? FirstOpenedAt, bool Searched)
{
    /// <summary>A wreck nobody searched yet.</summary>
    public static ArcWreckView Untouched { get; } = new(CurrentInteractionState.Idle, null, null, false);
}

/// <summary>
/// The loot of a raid's destroyed ARCs, shared by its players: each wreck holds what was drawn for its ARC
/// (<see cref="ArcLootSettings"/>) and keeps what the players who searched it left inside. One player at a time holds a
/// wreck, from the press until they close it. A wreck left empty cannot be searched again and goes a little later; any
/// other stays for the raid.
/// </summary>
/// <param name="settings">What wrecks hold and how they are searched.</param>
/// <param name="seed">The raid's seed.</param>
public sealed class ArcWreckLoot(ArcLootSettings settings, int seed)
{
    // Ids of the wrecks' containers: above any id a player's own containers get, each wreck with one for every part.
    private const int FirstContainerId = 1000;
    private const int ContainerIdsPerArc = 256;

    // Turns the raid's seed into the seed of the wrecks' contents, so they draw apart from the other loot.
    private const int ContentSeedSalt = 0x57524543;

    private readonly Dictionary<int, Wreck> _wrecks = [];
    private readonly SortedDictionary<int, double> _removals = [];

    /// <summary>What wrecks hold and how they are searched.</summary>
    public ArcLootSettings Settings { get; } = settings ?? throw new ArgumentNullException(nameof(settings));

    /// <summary>The id a player who opens a wreck sees its container under, the same for every player.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="partId">The searched part.</param>
    /// <returns>The id.</returns>
    public static int ContainerId(int arc, int partId)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(arc);
        ArgumentOutOfRangeException.ThrowIfNegative(partId);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(partId, ContainerIdsPerArc);
        return FirstContainerId + (arc * ContainerIdsPerArc) + partId;
    }

    /// <summary>An ARC died: its wreck is there to be searched.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="enemyType">Its enemy type.</param>
    /// <param name="at">Raid clock.</param>
    public void Died(int arc, string enemyType, double at) => _wrecks.TryAdd(arc, new Wreck(enemyType, at));

    /// <summary>What a wreck holds now; its loot is drawn the first time.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <returns>Its slots.</returns>
    public IReadOnlyList<ContainerItem?> Items(int arc)
    {
        Wreck wreck = _wrecks[arc];
        return wreck.Items ??= Array.AsReadOnly<ContainerItem?>([.. Settings.Of(wreck.EnemyType).Roll(new Random(HashCode(arc)))
            .Select(stack => new ContainerItem(checked((ushort)stack.Item.UsableIndex), Guid.NewGuid(), stack.Amount, 1) { Source = ItemSource.PickupEnemy })]);
    }

    /// <summary>Whether a wreck was left empty.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <returns>True once its last item is gone and it is closed.</returns>
    public bool Emptied(int arc) => _wrecks.TryGetValue(arc, out Wreck? wreck) && wreck.Emptied;

    /// <summary>Who holds a wreck: searches it or has it open.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <returns>The player's user id, or null.</returns>
    public long? HolderOf(int arc) => _wrecks.TryGetValue(arc, out Wreck? wreck) ? wreck.Holder : null;

    /// <summary>What clients see of a wreck's search interaction now.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <returns>The view.</returns>
    public ArcWreckView ViewOf(int arc) => _wrecks.TryGetValue(arc, out Wreck? wreck)
        ? new ArcWreckView(
            wreck.Holder is not null ? CurrentInteractionState.Ongoing
                : wreck.Emptied ? CurrentInteractionState.SuccessDisabled
                : wreck.FirstOpenedAt is not null ? CurrentInteractionState.SuccessIdle
                : CurrentInteractionState.Idle,
            wreck.OpenedAt, wreck.FirstOpenedAt, wreck.Searched)
        : ArcWreckView.Untouched;

    /// <summary>Every sound a wreck's search made so far, oldest first; the last one plays now.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <returns>The sounds, each with its volume.</returns>
    public IReadOnlyList<(ItemContainerSoundState State, double Volume)> Sounds(int arc) => _wrecks.TryGetValue(arc, out Wreck? wreck) ? wreck.Sounds : [];

    /// <summary>A player starts to search a wreck; nobody else may until they are done.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="player">The player's user id.</param>
    /// <param name="volume">How loud the player searches (<see cref="Players.LootRevealModifiers.Volume"/>).</param>
    /// <returns>False when another player holds it or it is empty.</returns>
    public bool TryHold(int arc, long player, double volume = 1)
    {
        if (!Settings.Enabled || !_wrecks.TryGetValue(arc, out Wreck? wreck) || wreck.Emptied || (wreck.Holder is { } holder && holder != player))
        {
            return false;
        }

        (wreck.Holder, wreck.Volume) = (player, volume);
        return true;
    }

    /// <summary>The wreck's holder opens it.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="at">Server time.</param>
    public void Open(int arc, double at)
    {
        Wreck wreck = _wrecks[arc];
        wreck.OpenedAt = at;
        wreck.FirstOpenedAt ??= at;
        SetSound(arc, ItemContainerSoundState.Opening);
        SetSound(arc, ItemContainerSoundState.Opened);
    }

    /// <summary>Sets the sound of a wreck's search; items being revealed end the delay of its first search.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="sound">The sound.</param>
    public void SetSound(int arc, ItemContainerSoundState sound)
    {
        Wreck wreck = _wrecks[arc];
        wreck.Searched |= sound == ItemContainerSoundState.OpenedSearching;
        if ((wreck.Sounds.Count == 0 ? ItemContainerSoundState.None : wreck.Sounds[^1].State) != sound)
        {
            wreck.Sounds.Add((sound, wreck.Volume));
        }
    }

    /// <summary>The holder is done with a wreck they did not open, or keeps nothing of it: anyone may search it.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="player">The player's user id.</param>
    public void Release(int arc, long player)
    {
        if (!_wrecks.TryGetValue(arc, out Wreck? wreck) || wreck.Holder != player)
        {
            return;
        }

        wreck.Holder = null;
        wreck.OpenedAt = null;
        SetSound(arc, ItemContainerSoundState.None);
    }

    /// <summary>Frees every wreck a player still holds.</summary>
    /// <param name="player">The player's user id.</param>
    public void ReleaseAll(long player)
    {
        foreach (int arc in _wrecks.Where(entry => entry.Value.Holder == player).Select(entry => entry.Key).ToArray())
        {
            Release(arc, player);
        }
    }

    /// <summary>The holder closes a wreck, which keeps what they left inside; left empty, it goes at its next check.</summary>
    /// <param name="arc">Index of the ARC.</param>
    /// <param name="player">The player's user id.</param>
    /// <param name="items">Its slots as they left them.</param>
    /// <param name="now">Raid clock.</param>
    public void Close(int arc, long player, IReadOnlyList<ContainerItem?> items, double now)
    {
        ArgumentNullException.ThrowIfNull(items);
        Wreck wreck = _wrecks[arc];

        // The items had their mod containers in that player's set.
        wreck.Items = Array.AsReadOnly([.. items.Select(item => item is null ? null : item with { ModContainerId = null })]);
        wreck.Searched = true;
        if (wreck.Items.All(item => item is null))
        {
            wreck.Emptied = true;
            _removals[arc] = wreck.DiedAt + (Math.Max(1, Math.Ceiling((now - wreck.DiedAt) / Settings.RemoveEmptiedSeconds)) * Settings.RemoveEmptiedSeconds);
        }

        Release(arc, player);
    }

    /// <summary>Takes the emptied wrecks that are due to go.</summary>
    /// <param name="now">Raid clock.</param>
    /// <returns>Indices of their ARCs.</returns>
    public IReadOnlyList<int> TakeRemovals(double now)
    {
        if (_removals.Count == 0)
        {
            return [];
        }

        int[] due = [.. _removals.Where(entry => now >= entry.Value).Select(entry => entry.Key)];
        foreach (int arc in due)
        {
            _removals.Remove(arc);
        }

        return due;
    }

    private int HashCode(int arc) => unchecked(((seed ^ ContentSeedSalt) * 397) ^ arc);

    private sealed class Wreck(string enemyType, double diedAt)
    {
        public string EnemyType { get; } = enemyType;

        public double DiedAt { get; } = diedAt;

        public IReadOnlyList<ContainerItem?>? Items { get; set; }

        public long? Holder { get; set; }

        public double? OpenedAt { get; set; }

        public double? FirstOpenedAt { get; set; }

        public bool Searched { get; set; }

        public bool Emptied { get; set; }

        // How loud its latest holder searches.
        public double Volume { get; set; } = 1;

        public List<(ItemContainerSoundState State, double Volume)> Sounds { get; } = [];
    }
}
