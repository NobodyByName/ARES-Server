using Ares.Raid.Transport;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Movement;
using Ares.Raid.World.Replication;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The raider hatches as one player sees them: each hatch's state and interactions on its own channel, the player's
/// unlocks (which take the key) and the player leaving through an open one.
/// </summary>
internal sealed class PlayerHatches : ITimedFamily
{
    private readonly ChannelRange _channels;
    private Dictionary<int, (HatchChannel State, ReliableKey[] Keys)> _hatches = [];
    private Dictionary<int, HatchState> _states = [];
    private HashSet<int> _failed = [];

    // The hatch this player leaves through and the server world time of the press.
    private (Hatch Hatch, double PressedAt)? _exit;

    // The hatch this player unlocked and the raid clock until which its ending holds the pawn frames.
    private (Hatch Hatch, double Until)? _unlocked;

    /// <summary>Creates the hatches of a connection that has none yet.</summary>
    /// <param name="channels">The hatches' channels, one each.</param>
    public PlayerHatches(ChannelRange channels) => _channels = channels;

    private enum HatchChannel
    {
        Closed,
        Exporting,
        Spawning,
        NamingComponents,
        SettingInteractions,
        Open,
        Closing,
    }

    /// <summary>Hatches whose state and interactions this client has.</summary>
    public int Ready => _hatches.Values.Count(hatch => hatch.State == HatchChannel.Open);

    /// <summary>Hatch states this client has, by hatch index, as hatch:state@server world time it started.</summary>
    public string States => string.Join(' ', _states.OrderBy(entry => entry.Key).Select(entry => $"{entry.Key}:{entry.Value.State}@{PlayerChannels.Seconds(entry.Value.ChangedAt)}"));

    /// <summary>Hatches unlocked by this player.</summary>
    public int Unlocks { get; private set; }

    /// <summary>Unlock presses refused because the player lacked the key.</summary>
    public int MissingKeys { get; private set; }

    /// <summary>Times this player started leaving through a hatch.</summary>
    public int Exits { get; private set; }

    /// <inheritdoc />
    public IPlayerFamily Copy()
    {
        PlayerHatches copy = (PlayerHatches)MemberwiseClone();
        copy._hatches = new Dictionary<int, (HatchChannel, ReliableKey[])>(_hatches);
        copy._states = new Dictionary<int, HatchState>(_states);
        copy._failed = [.. _failed];
        return copy;
    }

    /// <inheritdoc />
    public bool ChannelFailed(IPlayerChannelsContext player, int channel)
    {
        if (_channels.IndexOf(channel) is not { } hatch)
        {
            return false;
        }

        _failed.Add(hatch);
        return true;
    }

    /// <inheritdoc />
    public bool TryHandle(IPlayerChannelsContext player, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        if (raid.Hatches.ByInteraction(request.Target) is null)
        {
            return false;
        }

        // The client runs both presses itself; the server decides what they do. No pawn frame may reset the unlock's
        // press until its ending has played.
        if ((request.Request & PendulumInput.PressRequest) == 0)
        {
            return true;
        }

        double at = raid.WorldSeconds(now);
        if (Unlockable(player, request.Target) is { } locked)
        {
            Unlock(player, locked, request, repeated, now);
        }
        else if (_exit is null && Extractable(player, request.Target) is { } open && raid.HatchStates.Extract(open.Index, player.Member.Id, at))
        {
            Exits++;
            _exit = (open, at);
            player.Member.Weapons.InteractionBlocksReload(request.Frame);
        }

        return true;
    }

    /// <inheritdoc />
    public bool Usable(IPlayerChannelsContext player, ulong target) => Unlockable(player, target) is not null || Extractable(player, target) is not null;

    /// <inheritdoc />
    public bool Knows(IPlayerChannelsContext player, ulong target) => player.Raid.Hatches.ByInteraction(target) is not null;

    /// <inheritdoc />
    public bool UsableWhileDowned(IPlayerChannelsContext player, ulong target) =>
        player.Raid.Hatches.ByInteraction(target) is { } hatch
        && DownedInteractable.Allows(HatchClasses.ActorClass, target == hatch.Unlock ? HatchClasses.UnlockComponent : HatchClasses.ExtractionComponent);

    /// <inheritdoc />
    public bool ShowsOthersUsing(IPlayerChannelsContext player, ulong target) => false;

    /// <inheritdoc />
    public bool HoldsFrames(IPlayerChannelsContext player) => _exit is not null;

    /// <inheritdoc />
    /// <remarks>
    /// It no longer leaves through the hatch. A downed character still does (the interaction is usable while downed), and
    /// movement input does not stop it.
    /// </remarks>
    public InterruptionOutcome Interrupt(IPlayerChannelsContext player, ReliableSender sender, Interruption cause, double now)
    {
        if (cause == Interruption.Downed)
        {
            return _exit is null ? InterruptionOutcome.Nothing : InterruptionOutcome.GoesOn;
        }

        Depart(player);
        return InterruptionOutcome.Nothing;
    }

    /// <summary>The player left the raid, maybe another way: they no longer leave through a hatch.</summary>
    /// <param name="player">The player's channels.</param>
    public void Depart(IPlayerChannelsContext player)
    {
        if (_exit is not { } exit)
        {
            return;
        }

        player.Raid.HatchStates.CancelExit(exit.Hatch.Index, player.Member.Id);
        _exit = null;
    }

    /// <inheritdoc />
    public void Service(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        // Gives the client each hatch: exports what it names, spawns the actor, names its components, then sends its
        // interactions. A hatch a level places comes with that level, interactions included, and goes with it. An open
        // channel gets every later change.
        RaidWorld raid = player.Raid;
        ServiceExit(player, sender, now);
        ReleaseUnlockHold(player, now);
        foreach (Hatch hatch in raid.Hatches.Hatches)
        {
            (HatchChannel state, ReliableKey[] keys) = _hatches.GetValueOrDefault(hatch.Index, (HatchChannel.Closed, []));
            if (Array.Exists(keys, sender.Pending))
            {
                continue;
            }

            int channel = _channels.Channel(hatch.Index);
            HatchState value = raid.HatchStates.Get(hatch.Index);
            bool present = hatch.Cell is not { } cell || player.LevelVisible(cell);
            switch (state)
            {
                case HatchChannel.Closed when present && !_failed.Contains(hatch.Index):
                    (state, keys) = (HatchChannel.Exporting, [.. raid.Hatches.ExportBunches(hatch).Select(sender.Queue)]);
                    break;
                case HatchChannel.Exporting:
                    (state, keys) = (hatch.Cell is null ? HatchChannel.Spawning : HatchChannel.SettingInteractions, [sender.Queue(raid.Hatches.OpenBunch(hatch, channel, sender.NextSequence(channel), value))]);
                    _states[hatch.Index] = value;
                    break;
                case HatchChannel.Spawning:
                    (state, keys) = (HatchChannel.NamingComponents, [sender.Queue(HatchCatalog.ComponentExportBunch(hatch))]);
                    break;
                case HatchChannel.NamingComponents:
                    // The interactions of the state the actor was spawned with; a later one follows as an update.
                    (state, keys) = (HatchChannel.SettingInteractions, [sender.Queue(raid.Hatches.InteractionBunch(hatch, channel, _states[hatch.Index]))]);
                    break;
                case HatchChannel.SettingInteractions:
                    (state, keys) = (HatchChannel.Open, []);
                    break;
                case HatchChannel.Open when !present:
                    (state, keys) = (HatchChannel.Closing, [sender.Queue(Bunches.Close(channel, Bunches.LevelUnloaded))]);
                    _states.Remove(hatch.Index);
                    break;
                case HatchChannel.Closing:
                    (state, keys) = (HatchChannel.Closed, []);
                    break;
                case HatchChannel.Open when value != _states[hatch.Index] && !_failed.Contains(hatch.Index):
                    keys = raid.Hatches.UpdateBunch(hatch, channel, _states[hatch.Index], value) is { } update ? [sender.Queue(update)] : [];
                    _states[hatch.Index] = value;
                    break;
            }

            _hatches[hatch.Index] = (state, keys);
        }
    }

    // Unlocks a hatch when the player carries the key, and takes it: a refused unlock takes nothing.
    private void Unlock(IPlayerChannelsContext player, Hatch hatch, InteractionRequest request, bool repeated, double now)
    {
        RaidWorld raid = player.Raid;
        if (!UnlockKeys.Carried(player.Member.Inventory, raid.Hatches.Keys))
        {
            MissingKeys += repeated ? 0 : 1;
            return;
        }

        double at = raid.WorldSeconds(now);
        if (!raid.HatchStates.Unlock(hatch.Index, at))
        {
            return;
        }

        Unlocks++;
        if (UnlockKeys.Consume(player.Member.Inventory, raid.Hatches.Keys))
        {
            player.InventoryChangedAt(request.Frame);
        }

        double until = now + raid.GameData.Map.ExtractionHatch.Unlock.EndsAt(0) + PlayerChannels.BreachEndingSeconds;
        _unlocked = (hatch, until);
        player.ExtendFrameHold(until);
    }

    // A player who turns to the open hatch gets the next pawn frame at once: the client starts leaving, with the climb
    // into the hatch, only after a frame said it may use the interaction it focuses.
    private void ReleaseUnlockHold(IPlayerChannelsContext player, double now)
    {
        if (_unlocked is not { } unlocked)
        {
            return;
        }

        if (now >= unlocked.Until)
        {
            _unlocked = null;
        }
        else if (player.InputFocus == unlocked.Hatch.Extraction && Extractable(player, unlocked.Hatch.Extraction) is not null)
        {
            _unlocked = null;
            player.HoldFrames(now);
        }
    }

    // Once this player is out through the hatch, the character's interactor gets the succeeded interaction (with the exit
    // animation set) and its end; the end of the player's round follows.
    private void ServiceExit(IPlayerChannelsContext player, ReliableSender sender, double now)
    {
        if (_exit is not { } exit || player.Raid.HatchStates.Get(exit.Hatch.Index).Exit?.Player == player.Member.Id)
        {
            return;
        }

        RaidWorld raid = player.Raid;
        if (player.InteractorExported && raid.HatchStates.Departure(player.Member.Id) is { } departure)
        {
            player.RunInteraction(new PawnInteraction(exit.Hatch.Extraction, LastInteractionEvent.Succeeded, exit.PressedAt, exit.PressedAt, departure.At,
                player.NextInteractionSequence(), Animation: raid.Hatches.ExitAnimation));
            sender.Queue(Bunches.Actor(ChannelLayout.Pawn, raid.State.InteractorCall(player.Player, FunctionNames.ClientEndInteractionSuccessfullyImplementation,
                exit.Hatch.Extraction, HatchClasses.InteractionClass).Write));
        }

        _exit = null;
        player.ExtendFrameHold(now + PlayerChannels.BreachEndingSeconds);
    }

    // The hatch of an unlock interaction this player may press: the client has it, closed and not being unlocked.
    private Hatch? Unlockable(IPlayerChannelsContext player, ulong interaction) =>
        Replicated(player, interaction) is { } hatch && hatch.Unlock == interaction
        && player.Raid.HatchStates.Get(hatch.Index).Unlock == CurrentInteractionState.Idle ? hatch : null;

    // The hatch of an extraction interaction this player may press: the client has it, open and nobody leaving through it.
    private Hatch? Extractable(IPlayerChannelsContext player, ulong interaction) =>
        Replicated(player, interaction) is { } hatch && hatch.Extraction == interaction
        && player.Raid.HatchStates.Get(hatch.Index).Extract == CurrentInteractionState.Idle ? hatch : null;

    private Hatch? Replicated(IPlayerChannelsContext player, ulong interaction) =>
        player.Phase == DeliveryPhase.Possessed && player.Raid.Hatches.ByInteraction(interaction) is { } hatch && !_failed.Contains(hatch.Index)
        && _hatches.GetValueOrDefault(hatch.Index).State == HatchChannel.Open ? hatch : null;
}
