using System.Globalization;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Players;

/// <summary>
/// Keeps a client's input frames to the raid's clock. A character moves, shoots, reloads and heals by its client's frames, so a
/// client that counts them faster than time passes would do all of it faster. Input ahead of the clock waits until the clock
/// reaches it, as if it had arrived later: nothing of it is read, acknowledged or played before. Every connection counts its
/// frames anew and has a pace of its own.
/// <para>
/// A client that falls behind is never ahead, however many frames it then sends at once: that is what a stalled client or raid
/// looks like. So a client may still be silent for a while and play that time's frames in a moment; over the whole connection it
/// gets no more frames than the time allows. A clock that stands still itself, on a machine that sleeps, would make every client
/// look too fast: the time it missed is added (<see cref="ClockPauses"/>).
/// </para>
/// </summary>
internal sealed class InputPace
{
    /// <summary>
    /// Frames a client may be ahead of the clock, for frames that arrive unevenly. ARES's own choice, with much room: none of five
    /// players in three raids got more than one frame ahead.
    /// </summary>
    public const uint SlackFrames = 45;

    /// <summary>
    /// How much faster than the raid's clock a client's may run, as a share. ARES's own choice: the same players' clocks gained no more
    /// than that one frame in up to ten minutes.
    /// </summary>
    public const double ClockDrift = 0.01;

    /// <summary>
    /// Frames that wait at most, past those a client may be ahead. Input further ahead is dropped like a lost packet, and so is all
    /// that follows for as long as the client stays that far ahead: the clock only catches up with one that slows down or stops.
    /// ARES's own choice: it bounds what a raid keeps for a client, whose frames may name any tick.
    /// </summary>
    public const uint MostWaitingFrames = 150;

    // By the newest frame of each.
    private SortedDictionary<uint, (uint Baseline, byte[] Payload)> _waiting = [];
    private (uint Frame, double At)? _start;
    private string? _firstAhead;
    private int _held;
    private int _dropped;

    /// <summary>
    /// For operators, how far the client was ahead when its input first had to wait, and how many payloads waited or were dropped
    /// since; null while none had to.
    /// </summary>
    public string? Ahead => _firstAhead is { } first ? string.Create(CultureInfo.InvariantCulture, $"{first}; {_held} held, {_dropped} dropped") : null;

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public InputPace Copy()
    {
        InputPace copy = (InputPace)MemberwiseClone();
        copy._waiting = new SortedDictionary<uint, (uint Baseline, byte[] Payload)>(_waiting);
        return copy;
    }

    /// <summary>
    /// The client's first input was read: its frames count from there. They began at the latest when the character was given to it,
    /// however late the first of them arrives (a slow connection, or a raid that stood still).
    /// </summary>
    /// <param name="frame">The newest frame of the first input; later calls change nothing.</param>
    /// <param name="at">Raid clock when the client got its character.</param>
    public void Start(uint frame, double at) => _start ??= (frame, at);

    /// <summary>Takes input whose newest frame is ahead of the clock: it waits, or is dropped when it is too far ahead.</summary>
    /// <param name="payload">The input payload.</param>
    /// <param name="input">The input read so far.</param>
    /// <param name="now">Raid clock.</param>
    /// <returns>False when the input can be read now, or reading refuses it whenever it is read.</returns>
    /// <exception cref="InvalidPacketException">The payload has no valid header.</exception>
    public bool Holds(byte[] payload, InputHistory input, double now)
    {
        // No clock reaches a frame past the last tick. A client codes its input against frames it knows arrived, which waiting ones
        // are not, so what it is coded against is known now or never.
        if (_start is not { } start || PendulumInputHeader.Read(new BitReader(payload)) is not { Latest: <= PawnBlackboardFrames.LastTick } header
            || !input.Received(header.Baseline))
        {
            return false;
        }

        uint newest = Newest(start, now);
        if (header.Latest <= newest)
        {
            return false;
        }

        _firstAhead ??= string.Create(CultureInfo.InvariantCulture, $"{header.Latest - (newest - SlackFrames)} frames ahead at frame {header.Latest}");
        if (header.Latest - newest > MostWaitingFrames)
        {
            _dropped++;
            return true;
        }

        _held++;
        _waiting[header.Latest] = (header.Baseline, payload);
        return true;
    }

    /// <summary>Whether waiting input is coded against a frame, which the input history must keep for it.</summary>
    /// <param name="frame">Input frame.</param>
    /// <returns>True when one is.</returns>
    public bool Needs(uint frame) => _waiting.Values.Any(waiting => waiting.Baseline == frame);

    /// <summary>The waiting input that the clock has reached, oldest first; each call takes one.</summary>
    /// <param name="now">Raid clock.</param>
    /// <returns>An input payload, or null when none is due.</returns>
    public byte[]? TakeDue(double now)
    {
        if (_waiting.Count == 0 || _start is not { } start)
        {
            return null;
        }

        (uint frame, (_, byte[] payload)) = _waiting.First();
        if (frame > Newest(start, now))
        {
            return null;
        }

        _waiting.Remove(frame);
        return payload;
    }

    // The newest frame the client may have come to.
    private static uint Newest((uint Frame, double At) start, double now) =>
        start.Frame + SlackFrames + (uint)(Math.Max(0, now - start.At) * (1 + ClockDrift) / PawnBlackboard.TickSeconds);
}
