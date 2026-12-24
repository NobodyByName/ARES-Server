using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>Where a giant walking ARC is in its cycle of steps, in which each of its feet steps once.</summary>
/// <param name="Phase">How far the cycle is, from 0 to 1.</param>
/// <param name="Seconds">How long a whole cycle takes, in seconds.</param>
public sealed record ArcStepCycle(double Phase, double Seconds)
{
    /// <summary>Descriptor of the variable.</summary>
    public const int DescriptorId = 108;

    private const int PhaseField = 0;
    private const int SecondsField = 1;

    private static readonly PendulumRange s_phaseRange = new(0, 1, 12);
    private static readonly PendulumRange s_secondsRange = new(0, 100, 14);

    /// <summary>The cycle as the variable's field values: the fields that differ from their defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values() =>
        ArcSlotValues.Changed(PendulumRegistry.Descriptors[DescriptorId].Fields, [s_phaseRange.Quantize(Phase), s_secondsRange.Quantize(Seconds)]);

    /// <summary>Reads the cycle from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The cycle.</returns>
    public static ArcStepCycle FromValue(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[DescriptorId].Fields;
        return new ArcStepCycle(s_phaseRange.Value(PendulumCodec.Integer(fields[PhaseField], value)), s_secondsRange.Value(PendulumCodec.Integer(fields[SecondsField], value)));
    }
}
