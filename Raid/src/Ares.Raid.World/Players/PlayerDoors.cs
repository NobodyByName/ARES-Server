using Ares.Common.Game.Enemies;
using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The map doors as one player sees them: the doors of the cells the client reports visible, with their state
/// changes, and the player's presses, breaches and unlocks (a breach is loud to the raid's ARCs). Other players see the
/// player's presses and breaches as the character's interaction. The doors come last among the families taking
/// interaction requests: they take every request the others left.
/// </summary>
internal sealed class PlayerDoors : IPlayerFamily
{
    private const int MaxDoorsInFlight = 8;

    private readonly ChannelRange _channels;
    private Dictionary<int, (DoorChannel State, ReliableKey[] Keys)> _doors = [];
    private Dictionary<int, int> _revisions = [];
    private Dictionary<int, ReliableKey> _updates = [];
    private HashSet<int> _failed = [];
    private Dictionary<int, int> _breachRequests = [];
    private Dictionary<int, int> _unlockRequests = [];
    private (int Door, uint Checked)? _breach;

    /// <summary>Creates the doors of a connection that has none yet.</summary>
    /// <param name="channels">The doors' channels, one each.</param>
    public PlayerDoors(ChannelRange channels) => _channels = channels;

    private enum DoorChannel
    {
        Closed,
        Exporting,
        Opening,
        Open,
        Closing,
    }

    /// <summary>Door presses applied.</summary>
    public int Presses { get; private set; }

    /// <summary>Door requests ignored (not a press, door not open on this connection, or still moving).</summary>
    public int IgnoredRequests { get; private set; }

    /// <summary>Door breaches started.</summary>
    public int Breaches { get; private set; }

    /// <summary>Door breaches this player stopped by moving.</summary>
    public int CancelledBreaches { get; private set; }

    /// <summary>Request values received on breach buttons, with their counts (a hold sends more than a press).</summary>
    public IReadOnlyDictionary<int, int> BreachRequests => _breachRequests;

    /// <summary>Doors unlocked.</summary>
    public int Unlocks { get; private set; }

    /// <summary>Unlock presses refused because the player lacked the unlock items.</summary>
    public int MissingKeys { get; private set; }

    /// <summary>Request values received on unlock buttons, with their counts.</summary>
    public IReadOnlyDictionary<int, int> UnlockRequests => _unlockRequests;

    /// <summary>Whether this player breaches a door now.</summary>
    public bool Breaching => _breach is not null;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public PlayerDoors Copy()
    {
        PlayerDoors copy = (PlayerDoors)MemberwiseClone();
        copy._doors = new Dictionary<int, (DoorChannel, ReliableKey[])>(_doors);
        copy._revisions = new Dictionary<int, int>(_revisions);
        copy._updates = new Dictionary<int, ReliableKey>(_updates);
        copy._failed = [.. _failed];
        copy._breachRequests = new Dictionary<int, int>(_breachRequests);
        copy._unlockRequests = new Dictionary<int, int>(_unlockRequests);
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (_channels.IndexOf(channel) is not { } index)
        {
            return false;
        }

        _failed.Add(index);
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        double breachHold = SkilledCharacter.BreachSeconds(player.Member.Skills, DoorClasses.BreachHoldSeconds);
        if (raid.Doors.ByBreach(request.Target) is not null)
        {
            _breachRequests[request.Request] = _breachRequests.GetValueOrDefault(request.Request) + 1;
        }
        else if (raid.Doors.ByUnlock(request.Target) is not null)
        {
            _unlockRequests[request.Request] = _unlockRequests.GetValueOrDefault(request.Request) + 1;
        }

        // The request is a set of flags; a press has the press flag, with the take-out-raider-tool flag when
        // the breach is pressed with the tool holstered. Other flags are not decoded yet.
        if ((request.Request & PendulumInput.PressRequest) == 0)
        {
            IgnoredRequests++;
        }
        else if (UsableDoor(player, request.Target) is { } door && raid.DoorStates.Press(door.Index, now))
        {
            Presses++;
            double pressed = raid.WorldSeconds(now);
            double started = pressed + InteractionMovementParameters.DoorButtonAlignmentSeconds;
            player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, pressed, pressed, started, 0), started);
        }
        else if (BreachableDoor(player, request.Target) is { } barricaded && raid.DoorStates.StartBreach(barricaded.Index, now, breachHold))
        {
            Breaches++;
            _breach = (barricaded.Index, request.Frame);
            player.Member.Weapons.InteractionBlocksReload(request.Frame);
            double pressed = raid.WorldSeconds(now);
            player.ShowInteraction(new PawnInteraction(request.Target, LastInteractionEvent.AlignmentStarted, pressed, pressed, pressed + DoorClasses.BreachAlignmentSeconds, 0,
                Immobilizes: true), null, InteractNodeSource.Of(raid.GameData.Data, raid.GameData.Data.Names.DoorBreachAnimation.Path, null, 0,
                DoorClasses.BreachAlignmentSeconds, breachHold, restages: false));
        }
        else if (UnlockableDoor(player, request.Target) is { } locked && Unlock(player, locked, request.Frame))
        {
            Unlocks++;
        }
        else
        {
            IgnoredRequests++;
            if (!repeated)
            {
                player.LogUnhandled(request);
            }
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) =>
        UsableDoor(player, target) is not null || BreachableDoor(player, target) is not null || UnlockableDoor(player, target) is not null;

    /// <inheritdoc />
    /// <remarks>Of a door whose buttons' places the game data lacks, every press counts.</remarks>
    public PromptReach? ReachOf(IPlayerChannelsContext player, ulong target)
    {
        ArgumentNullException.ThrowIfNull(player);
        return player.Raid.Doors.PlaceOf(target) is { } place ? PromptReach.Of(place, InteractionMovementParameters.StationaryPromptDistance) : null;
    }

    /// <summary>Whether an interaction is a door button a downed character may use (<see cref="DownedInteractable"/>).</summary>
    /// <param name="raid">The raid.</param>
    /// <param name="button">The button's interaction.</param>
    /// <returns>True for a door's open/close or unlock button.</returns>
    public static bool UsableWhileDowned(RaidWorld raid, ulong button)
    {
        ArgumentNullException.ThrowIfNull(raid);
        string? component = raid.Doors.ByButton(button) is { } door ? DoorClasses.InteractionComponents[door.Buttons.ToList().IndexOf(button)]
            : raid.Doors.ByUnlock(button) is not null ? DoorClasses.UnlockInteractionComponent
            : raid.Doors.ByBreach(button) is not null ? DoorClasses.BreachInteractionComponent
            : null;
        return component is not null && DownedInteractable.Allows(DoorClasses.ActorClass, component);
    }

    /// <summary>Whether the client has a door button (open/close, breach or unlock): its door is replicated on this connection.</summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="button">The button's interaction.</param>
    /// <returns>True while the client has it.</returns>
    public bool Has(IPlayerChannelsContext player, ulong button) =>
        (player.Raid.Doors.ByButton(button) ?? player.Raid.Doors.ByBreach(button) ?? player.Raid.Doors.ByUnlock(button)) is { } door && Replicated(player, door);

    /// <summary>
    /// Watches the breaching player's movement axes after the start frame: the breach is a hold that movement input
    /// cancels (the client stops it on its side and sends no request when it does).
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <param name="now">Raid clock.</param>
    public void CancelBreachOnMovement(IPlayerChannelsContext player, double now)
    {
        if (_breach is not { } breach)
        {
            return;
        }

        if (!player.Raid.DoorStates.Breaching(breach.Door))
        {
            _breach = null;
            player.HoldFrames(now + PlayerChannels.BreachEndingSeconds);
            player.ShownInteractionEvent(LastInteractionEvent.Succeeded);
            // A breached door cannot be breached again.
            player.Raid.Experience.Interacted(player.Member, player.Raid.Doors.Doors[breach.Door].Breach, [GameNames.Interactions.BreachDoor], first: true);
            PlayerBreaches.GiveItems(player, player.Raid.GameData.Data.Names.DoorBreachItems, now);
            return;
        }

        if (player.MovedSince(breach.Checked))
        {
            player.Raid.DoorStates.CancelBreach(breach.Door);
            CancelledBreaches++;
            _breach = null;
            player.ShownInteractionEvent(LastInteractionEvent.Failed);
            return;
        }

        _breach = breach with { Checked = Math.Max(breach.Checked, player.InputFrame ?? breach.Checked) };
    }

    /// <summary>
    /// The character was stunned or went down, or its player's connection closed: its breach ends unsuccessfully, and the door can
    /// be breached again, unless its barricade had gone already.
    /// </summary>
    /// <param name="player">The player's channels.</param>
    /// <returns>Whether a breach ended unsuccessfully.</returns>
    public bool Interrupt(IPlayerChannelsContext player)
    {
        if (_breach is not { } breach)
        {
            return false;
        }

        bool unfinished = player.Raid.DoorStates.Breaching(breach.Door);
        if (unfinished)
        {
            player.Raid.DoorStates.CancelBreach(breach.Door);
        }

        _breach = null;
        player.ShownInteractionEvent(unfinished ? LastInteractionEvent.Failed : LastInteractionEvent.Succeeded);
        return unfinished;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        // Replicates the doors of the cells the client reports visible: exports each door's path, opens its
        // channel with usable buttons, sends state changes, and closes the channel when the cell unloads.
        RaidWorld raid = player.Raid;
        // A breach is loud: ARCs in earshot hear it from the breaching player.
        if (_breach is { } breach && raid.DoorStates.Breaching(breach.Door))
        {
            raid.Arcs.HearWorldNoise(ArcWorldNoise.DoorBreach, player.RelevancePosition, now);
        }

        Func<ReliableKey, bool> pending = sender.Pending;
        int inFlight = _doors.Values.Count(door => door.Keys.Any(pending));
        foreach (Door door in raid.Doors.Doors)
        {
            (DoorChannel state, ReliableKey[] keys) = _doors.GetValueOrDefault(door.Index, (DoorChannel.Closed, []));
            if (keys.Any(pending))
            {
                continue;
            }

            int channel = _channels.Channel(door.Index);
            (DoorState value, int revision, _) = raid.DoorStates.Get(door.Index);
            switch (state)
            {
                case DoorChannel.Exporting:
                    (state, keys) = (DoorChannel.Opening, [sender.Queue(raid.Doors.OpenBunch(door, channel, sender.NextSequence(channel), raid.DoorStates.Buttons(door.Index), value))]);
                    _revisions[door.Index] = revision;
                    break;
                case DoorChannel.Opening:
                    (state, keys) = (DoorChannel.Open, []);
                    break;
                case DoorChannel.Closing:
                    (state, keys) = (DoorChannel.Closed, []);
                    break;
            }

            bool wanted = player.LevelVisible(door.Cell) && !_failed.Contains(door.Index);
            switch (state)
            {
                case DoorChannel.Closed when wanted && inFlight < MaxDoorsInFlight:
                    (state, keys) = (DoorChannel.Exporting, [.. raid.Doors.ExportBunches(door).Select(sender.Queue)]);
                    inFlight++;
                    break;
                case DoorChannel.Open when !wanted:
                    (state, keys) = (DoorChannel.Closing, [sender.Queue(Bunches.Close(channel, Bunches.LevelUnloaded))]);
                    _updates.Remove(door.Index);
                    break;
                case DoorChannel.Open when revision != _revisions.GetValueOrDefault(door.Index)
                    && (!_updates.TryGetValue(door.Index, out ReliableKey update) || !sender.Pending(update)):
                    _updates[door.Index] = sender.Queue(raid.Doors.UpdateBunch(door, channel, value, raid.DoorStates.Buttons(door.Index)));
                    _revisions[door.Index] = revision;
                    break;
            }

            // A door without an entry is closed with nothing pending, which keeps the table (copied with the connection
            // state) to the doors the client has or is getting.
            if (state == DoorChannel.Closed && keys.Length == 0)
            {
                _doors.Remove(door.Index);
            }
            else
            {
                _doors[door.Index] = (state, keys);
            }
        }
    }

    // The door of a button the client may use: possessed, door replicated on this connection, cell visible,
    // and the door not barricaded, locked or without power.
    private Door? UsableDoor(IPlayerChannelsContext player, ulong button) =>
        player.Raid.Doors.ByButton(button) is { } door && Replicated(player, door) && player.Raid.DoorStates.Usable(door.Index) ? door : null;

    // The door of a breach button the client may use: replicated as above and still barricaded.
    private Door? BreachableDoor(IPlayerChannelsContext player, ulong button) =>
        player.Raid.Doors.ByBreach(button) is { } door && Replicated(player, door) && player.Raid.DoorStates.Breachable(door.Index) ? door : null;

    // The door of an unlock button the client may use: replicated as above and still locked.
    private Door? UnlockableDoor(IPlayerChannelsContext player, ulong button) =>
        player.Raid.Doors.ByUnlock(button) is { } door && Replicated(player, door) && player.Raid.DoorStates.Unlockable(door.Index) ? door : null;

    // Unlocks a door when the player carries every unlock item, then takes those the door consumes: a refused unlock
    // takes nothing.
    private bool Unlock(IPlayerChannelsContext player, Door door, uint frame)
    {
        RaidInventory inventory = player.Member.Inventory;
        if (!UnlockKeys.Carried(inventory, door.Keys))
        {
            MissingKeys++;
            return false;
        }

        if (UnlockKeys.Consume(inventory, door.Keys))
        {
            player.InventoryChangedAt(frame);
        }

        return player.Raid.DoorStates.Unlock(door.Index);
    }

    private bool Replicated(IPlayerChannelsContext player, Door door) =>
        player.Phase == DeliveryPhase.Possessed && !_failed.Contains(door.Index)
        && _doors.GetValueOrDefault(door.Index).State == DoorChannel.Open && player.LevelVisible(door.Cell);
}
