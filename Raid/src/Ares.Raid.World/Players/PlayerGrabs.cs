using Ares.Structs.Game.Characters;

namespace Ares.Raid.World.Players;

/// <summary>Whether ARCs hold on to a character.</summary>
public enum GrabbedPhase : byte
{
    /// <summary>None does.</summary>
    None = 0,

    /// <summary>At least one holds on: the character is slowed and cannot fire, reload or use an item.</summary>
    Held = 1,

    /// <summary>The character just got rid of them: none can hold on.</summary>
    Released = 2,
}

/// <summary>
/// The ARCs that hold on to a character (<see cref="GrabbedEffects"/>). A dodge roll the character starts while held, the end
/// of one hold, going down, dying and leaving the raid free it of all of them; after the first two none can hold on for a
/// while. Times are the raid's world time, in seconds.
/// </summary>
public sealed class PlayerGrabs
{
    private static readonly double s_releaseSeconds = GrabbedEffects.Release.Duration ?? throw new InvalidOperationException("The release has no duration");

    private readonly Lock _lock = new();
    private readonly PlayerVitals _vitals;
    private readonly HashSet<int> _holders = [];
    private double _heldAt = double.NegativeInfinity;
    private double _releasedAt = double.NegativeInfinity;
    private bool _rolls;
    private bool _closed;

    /// <summary>Creates the state of a character no ARC holds on to.</summary>
    /// <param name="vitals">The character's vitals: only one that is up can be held.</param>
    public PlayerGrabs(PlayerVitals vitals)
    {
        _vitals = vitals ?? throw new ArgumentNullException(nameof(vitals));
        _vitals.StatusChanged += _ => End();
    }

    /// <summary>World time the running hold or the last release started.</summary>
    /// <param name="phase">The phase that runs.</param>
    /// <returns>The time; for any other phase, of the last hold or release, if there was one.</returns>
    public double StartOf(GrabbedPhase phase)
    {
        lock (_lock)
        {
            return phase == GrabbedPhase.Held ? _heldAt : _releasedAt;
        }
    }

    /// <summary>Whether ARCs hold on to the character.</summary>
    /// <param name="now">World time.</param>
    public GrabbedPhase PhaseAt(double now)
    {
        lock (_lock)
        {
            return _holders.Count > 0 ? GrabbedPhase.Held : now - _releasedAt < s_releaseSeconds ? GrabbedPhase.Released : GrabbedPhase.None;
        }
    }

    /// <summary>Whether an ARC holds on to the character.</summary>
    /// <param name="arc">The ARC's index in the raid.</param>
    public bool HeldBy(int arc)
    {
        lock (_lock)
        {
            return _holders.Contains(arc);
        }
    }

    /// <summary>An ARC reached the character.</summary>
    /// <param name="arc">The ARC's index in the raid.</param>
    /// <param name="now">World time.</param>
    /// <returns>Whether it holds on; false for a character that is not up, left the raid or just got rid of one.</returns>
    public bool Grab(int arc, double now)
    {
        lock (_lock)
        {
            if (_closed || !double.IsFinite(now) || _vitals.Status != PlayerStateStatus.Alive || now - _releasedAt < s_releaseSeconds)
            {
                return false;
            }

            if (_holders.Count == 0)
            {
                _heldAt = now;
            }

            return _holders.Add(arc);
        }
    }

    /// <summary>An ARC lets go: every other one does too.</summary>
    /// <param name="arc">The ARC's index in the raid.</param>
    /// <param name="now">World time.</param>
    public void Release(int arc, double now)
    {
        lock (_lock)
        {
            if (_holders.Contains(arc))
            {
                Free(now);
            }
        }
    }

    /// <summary>What the character does: a dodge roll it starts frees it.</summary>
    /// <param name="rolls">Whether it is in a dodge roll.</param>
    /// <param name="now">World time.</param>
    public void Moves(bool rolls, double now)
    {
        lock (_lock)
        {
            if (rolls && !_rolls && _holders.Count > 0)
            {
                Free(now);
            }

            _rolls = rolls;
        }
    }

    /// <summary>The character left the raid: nothing holds on to it, or can.</summary>
    internal void Close()
    {
        lock (_lock)
        {
            _closed = true;
        }

        End();
    }

    private void Free(double now)
    {
        _holders.Clear();
        _releasedAt = now;
    }

    private void End()
    {
        lock (_lock)
        {
            _holders.Clear();
            _releasedAt = double.NegativeInfinity;
        }
    }
}
