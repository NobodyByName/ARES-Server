using System.Collections.Immutable;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>Where the lifts of a group are in one raid as clients see them. Clients interpolate how far a moving lift is.</summary>
/// <param name="State">Where they are, or go.</param>
/// <param name="ChangedAt">Server world time at which they last started to move; <see cref="MovableLiftClasses.NeverMoved"/> before that.</param>
/// <param name="Progress">Seconds of their way behind them when they last changed direction.</param>
public readonly record struct LiftState(
    MovablePlatformState State,
    double ChangedAt = MovableLiftClasses.NeverMoved,
    double Progress = MovableLiftClasses.NeverMoved);

/// <summary>A switch of a lift group in one raid as clients see it.</summary>
/// <param name="Engaged">Whether it is down, just after somebody pressed it.</param>
/// <param name="Hold">The player pressing it now, or null.</param>
public readonly record struct LiftSwitchState(bool Engaged = false, BunkerHold? Hold = null)
{
    /// <summary>State of its interaction: it can be used again and again, but not while it is engaged.</summary>
    public CurrentInteractionState Interaction =>
        Engaged ? CurrentInteractionState.SuccessDisabled
        : Hold is null ? CurrentInteractionState.Idle
        : CurrentInteractionState.Ongoing;
}

/// <summary>
/// The lifts and other non-bridge moving platforms of one raid, shared by its connections. A raider uses a switch and
/// the platforms of its group move to their other end, or reverse direction when already moving.
/// </summary>
public sealed class LiftStates
{
    /// <summary>Default seconds a switch stays engaged before it can be pressed again.</summary>
    private const double DefaultSwitchSeconds = 1.5;

    private readonly double _switchSeconds;
    private readonly bool[] _present;
    private readonly LiftState[] _groups;
    private readonly LiftSwitchState[] _switches;
    private readonly double[] _releaseAt;
    private readonly List<(int Group, MovablePlatformState Left)> _started = [];

    private LiftStates(LiftDevices devices, bool[] present, double switchSeconds)
    {
        Devices = devices;
        _present = present;
        _switchSeconds = switchSeconds;
        _groups = [.. devices.Groups.Select(group => new LiftState(group.StartState))];
        _switches = new LiftSwitchState[devices.Switches.Length];
        _releaseAt = new double[_switches.Length];
    }

    /// <summary>The lifts of a raid.</summary>
    /// <param name="groups">The map's lift groups.</param>
    /// <param name="activeDataLayers">Names of the raid's active data layers.</param>
    /// <param name="switchSeconds">Seconds a switch stays engaged after use.</param>
    /// <returns>The lifts, or null when the raid has none.</returns>
    public static LiftStates? Of(ImmutableArray<LiftGroup> groups, IReadOnlyCollection<string> activeDataLayers, double switchSeconds = DefaultSwitchSeconds)
    {
        ArgumentNullException.ThrowIfNull(activeDataLayers);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(switchSeconds);
        bool[] present = [.. groups.Select(group => group.DataLayer is not { } layer || activeDataLayers.Contains(layer))];
        return present.Contains(true) ? new LiftStates(new LiftDevices(groups), present, switchSeconds) : null;
    }

    /// <summary>The map's lifts and switches by index.</summary>
    public LiftDevices Devices { get; }

    /// <summary>Number of times a switch moved lifts.</summary>
    public int Moves { get; private set; }

    /// <summary>Where the lifts of a group are.</summary>
    /// <param name="group">Group index.</param>
    /// <returns>The state.</returns>
    public LiftState Get(int group) => _groups[group];

    /// <summary>A switch's state.</summary>
    /// <param name="switchIndex">Switch index.</param>
    /// <returns>The state.</returns>
    public LiftSwitchState Switch(int switchIndex) => _switches[switchIndex];

    /// <summary>Whether a group is present in this raid: always on the map, or its data layer is active.</summary>
    /// <param name="group">Group index.</param>
    /// <returns>True when present.</returns>
    public bool Present(int group) => _present[group];

    /// <summary>Whether the lifts of a group rest at <see cref="MovablePlatformState.Start"/>.</summary>
    public bool IsAtStart(int group) => _groups[group].State == MovablePlatformState.Start;

    /// <summary>Whether the lifts of a group rest at <see cref="MovablePlatformState.End"/>.</summary>
    public bool IsAtEnd(int group) => _groups[group].State == MovablePlatformState.End;

    /// <summary>Whether the lifts of a group are currently in motion.</summary>
    public bool IsMoving(int group) => _groups[group].State is MovablePlatformState.MovingToEnd or MovablePlatformState.MovingToStart;

    /// <summary>The groups that left a resting position since the last call, with the state they left.</summary>
    public IReadOnlyList<(int Group, MovablePlatformState Left)> TakeStarted()
    {
        if (_started.Count == 0)
        {
            return [];
        }

        (int Group, MovablePlatformState Left)[] started = [.. _started];
        _started.Clear();
        return started;
    }

    /// <summary>A player starts to press a switch; ignored while it is unavailable.</summary>
    public bool Hold(int switchIndex, long player, double at)
    {
        if (!Present(Devices.Switches[switchIndex].Group) || _switches[switchIndex].Interaction != CurrentInteractionState.Idle)
        {
            return false;
        }

        _switches[switchIndex] = _switches[switchIndex] with { Hold = new BunkerHold(player, at) };
        return true;
    }

    /// <summary>A player lets go of a switch before it engaged: others can press it.</summary>
    public bool Release(long player)
    {
        int switchIndex = Array.FindIndex(_switches, state => state.Hold?.Player == player);
        if (switchIndex < 0)
        {
            return false;
        }

        _switches[switchIndex] = _switches[switchIndex] with { Hold = null };
        return true;
    }

    /// <summary>Lets lifts arrive, moves those whose switch engaged, and releases switches after cooldown.</summary>
    public void Advance(double world)
    {
        for (int group = 0; group < _groups.Length; group++)
        {
            LiftState state = _groups[group];
            if (state.State is MovablePlatformState.MovingToEnd or MovablePlatformState.MovingToStart && Behind(group, world) >= Devices.Groups[group].MoveSeconds)
            {
                _groups[group] = state with { State = state.State == MovablePlatformState.MovingToEnd ? MovablePlatformState.End : MovablePlatformState.Start };
            }
        }

        for (int switchIndex = 0; switchIndex < _switches.Length; switchIndex++)
        {
            (PowerSwitchPlacement placed, int group) = Devices.Switches[switchIndex];
            LiftSwitchState state = _switches[switchIndex];
            if (state.Hold is { } hold && world >= placed.Interaction.EndsAt(hold.PressedAt))
            {
                _switches[switchIndex] = state with { Engaged = true, Hold = null };
                _releaseAt[switchIndex] = world + _switchSeconds;
                Move(group, world);
            }
            else if (state.Engaged && world >= _releaseAt[switchIndex])
            {
                _switches[switchIndex] = state with { Engaged = false };
            }
        }
    }

    private double Behind(int group, double world) => _groups[group].Progress + Math.Max(0, world - _groups[group].ChangedAt);

    private void Move(int group, double world)
    {
        MovablePlatformState current = _groups[group].State;
        (MovablePlatformState next, double behind) = current switch
        {
            MovablePlatformState.Start => (MovablePlatformState.MovingToEnd, 0),
            MovablePlatformState.End => (MovablePlatformState.MovingToStart, 0),
            MovablePlatformState.MovingToEnd => (MovablePlatformState.MovingToStart, Left()),
            _ => (MovablePlatformState.MovingToEnd, Left()),
        };

        if (current is MovablePlatformState.Start or MovablePlatformState.End)
        {
            _started.Add((group, current));
        }

        _groups[group] = new LiftState(next, world, behind);
        Moves++;
        return;

        double Left() => Math.Max(0, Devices.Groups[group].MoveSeconds - Behind(group, world));
    }
}

/// <summary>The lifts of a map and their switches, by index: group by group.</summary>
/// <param name="groups">The groups of lifts that move together.</param>
public sealed class LiftDevices(ImmutableArray<LiftGroup> groups)
{
    /// <summary>The groups.</summary>
    public ImmutableArray<LiftGroup> Groups { get; } = groups;

    /// <summary>The lifts, with the index of their group.</summary>
    public ImmutableArray<(MovableLift Lift, int Group)> Lifts { get; } =
        [.. groups.SelectMany((group, index) => group.Lifts.Select(lift => (lift, index)))];

    /// <summary>The switches, with the index of the group they move.</summary>
    public ImmutableArray<(PowerSwitchPlacement Switch, int Group)> Switches { get; } =
        [.. groups.SelectMany((group, index) => group.Switches.Select(sw => (sw, index)))];

    /// <summary>Finds the lift index for a placed actor.</summary>
    /// <param name="cell">Level that places the actor.</param>
    /// <param name="actor">The actor's name.</param>
    /// <returns>Index of the lift, or null when it is none.</returns>
    public int? Find(string cell, string actor)
    {
        for (int lift = 0; lift < Lifts.Length; lift++)
        {
            if (Lifts[lift].Lift.Actor == actor && Lifts[lift].Lift.Cell == cell)
            {
                return lift;
            }
        }

        return null;
    }
}
