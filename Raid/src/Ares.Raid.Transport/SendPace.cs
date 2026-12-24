namespace Ares.Raid.Transport;

/// <summary>
/// How fast packets go to one connection, however often the server polls: in bursts of a few packets, and one per server tick
/// once its client leaves too many unanswered. Copied with the connection's state.
/// </summary>
public readonly record struct SendPace
{
    /// <summary>
    /// Packets of a burst at most; more follow after <see cref="BurstInterval"/>. Official servers send a burst whole, up to
    /// 33 packets in a tick; ARES spreads as many over the tick (a guess), so that a burst cannot fill a slow line at once.
    /// </summary>
    public const int PacketsPerBurst = 8;

    /// <summary>Seconds between two bursts: four fit into a server tick.</summary>
    public const double BurstInterval = RaidConnections.DefaultServiceInterval / 4;

    /// <summary>
    /// Unanswered packets from which on there is one packet per tick only, until the client answers. The sender remembers
    /// 256: it would send the content of forgotten ones again and again, and drop the player in the end.
    /// </summary>
    public const int MaxUnansweredPackets = 200;

    // When the packets sent lately no longer count, and how many they are.
    private double BurstEndsAt { get; init; }

    private int Packets { get; init; }

    /// <summary>Whether another packet may go now.</summary>
    /// <param name="now">Current time in seconds.</param>
    /// <param name="unanswered">Packets the client has not answered yet.</param>
    /// <param name="tick">Whether it is the first packet of a server tick.</param>
    /// <returns>True when it may.</returns>
    public bool Allows(double now, int unanswered, bool tick) =>
        (now >= BurstEndsAt || Packets < PacketsPerBurst) && (tick || unanswered < MaxUnansweredPackets);

    /// <summary>When more may go without an answer or a tick, for a connection that has more to send.</summary>
    /// <param name="unanswered">Packets the client has not answered yet.</param>
    /// <returns>The time in seconds, or null when only an answer or a tick lets more go.</returns>
    public double? ResumesAt(int unanswered) => unanswered < MaxUnansweredPackets ? BurstEndsAt : null;

    /// <summary>Counts a packet that goes now.</summary>
    /// <param name="now">Current time in seconds.</param>
    /// <returns>The pace after it.</returns>
    public SendPace Sent(double now) => now >= BurstEndsAt
        ? new SendPace { BurstEndsAt = now + BurstInterval, Packets = 1 }
        : this with { Packets = Packets + 1 };
}
