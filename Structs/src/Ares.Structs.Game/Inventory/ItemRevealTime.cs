using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Time one hidden container slot takes to reveal, as the player container state sends it to the client (which uses it
/// as the length of the reveal progress).
/// </summary>
public sealed record ItemRevealTime
{
    private ItemRevealTime(double seconds) => Seconds = seconds;

    /// <summary>
    /// The field's range in seconds. Only its default is certain: one second is 26 of 255. The range is assumed, as the
    /// only one between round numbers of seconds from zero that gives that.
    /// </summary>
    public static PendulumRange Range { get; } = new(0, 10, 8);

    /// <summary>The default reveal time, one second.</summary>
    public static ItemRevealTime Default { get; } = new(1.0);

    /// <summary>Reveal time in seconds.</summary>
    public double Seconds { get; }

    /// <summary>The reveal time as the field holds it, to the nearest step of <see cref="Range"/>.</summary>
    public ulong Quantized => Range.Quantize(Seconds);

    /// <summary>Gets the reveal time for a duration.</summary>
    /// <param name="seconds">Duration in seconds.</param>
    /// <returns>The reveal time.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The duration is outside <see cref="Range"/>.</exception>
    public static ItemRevealTime FromSeconds(double seconds) => seconds >= Range.Minimum && seconds <= Range.Maximum
        ? new ItemRevealTime(seconds)
        : throw new ArgumentOutOfRangeException(nameof(seconds), seconds, "The reveal time is outside the field's range");
}
