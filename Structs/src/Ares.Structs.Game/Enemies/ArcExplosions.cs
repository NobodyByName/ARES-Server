using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Enemies;

/// <summary>One explosion an ARC has set off.</summary>
/// <param name="AffectedPartId">The part that explodes.</param>
/// <param name="TimerId">The ARC's timer that counts down to it; 0 for an explosion without a delay.</param>
public sealed record ArcPartExplosion(int AffectedPartId, int TimerId = 0);

/// <summary>
/// The explosions an ARC has set off since it spawned: none for one that never exploded, and one that stays in the list,
/// also of its wreck, once it did. It appears in the frame that destroys the exploding part. An ARC destroyed any other
/// way has none.
/// </summary>
/// <param name="Explosions">The explosions.</param>
public sealed record ArcExplosions(IReadOnlyList<ArcPartExplosion> Explosions)
{
    /// <summary>Descriptor of the explosions variable.</summary>
    public const int DescriptorId = 19;

    /// <summary>Most explosions the variable holds.</summary>
    public const int Capacity = 10;

    private const int CountField = 0;
    private const int EntriesField = 1;
    private const int AffectedPartIdField = 0;
    private const int TimerIdField = 1;

    /// <summary>No explosion (its value when spawned).</summary>
    public static ArcExplosions None { get; } = new([]);

    private static IReadOnlyList<PendulumField> Fields => PendulumRegistry.Descriptors[DescriptorId].Fields;

    /// <summary>The variable's values that differ from its defaults.</summary>
    /// <returns>The values.</returns>
    public IReadOnlyList<PendulumValue> Values()
    {
        ArgumentNullException.ThrowIfNull(Explosions);
        if (Explosions.Count > Capacity)
        {
            throw new ArgumentException("An ARC has at most 10 explosions");
        }

        if (Explosions.Any(explosion => explosion.AffectedPartId < 0 || explosion.TimerId < 0))
        {
            throw new ArgumentException("Explosion value outside its field");
        }

        IReadOnlyList<PendulumField> entry = ((PendulumArrayField)Fields[EntriesField]).ElementFields;
        List<PendulumValue> values = [];
        ArcSlotValues.AddList(values, CountField, EntriesField,
        [
            .. Explosions.Select(explosion => ArcSlotValues.Changed(entry,
                [Zero(entry, AffectedPartIdField) + (ulong)explosion.AffectedPartId, Zero(entry, TimerIdField) + (ulong)explosion.TimerId])),
        ]);
        return values;
    }

    /// <summary>Reads the explosions from the variable's value bytes.</summary>
    /// <param name="value">The value bytes (the descriptor's size).</param>
    /// <returns>The explosions.</returns>
    public static ArcExplosions Read(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        IReadOnlyList<PendulumField> entry = ((PendulumArrayField)Fields[EntriesField]).ElementFields;
        return new ArcExplosions(
        [
            .. ArcSlotValues.Elements(value, Fields, CountField, EntriesField)
                .Select(element => new ArcPartExplosion(Number(AffectedPartIdField, element), Number(TimerIdField, element))),
        ]);

        int Number(int field, byte[] element) => (int)((long)PendulumCodec.Integer(entry[field], element) - (long)Zero(entry, field));
    }

    // Both numbers are signed, stored from the middle of their field: the default stands for 0.
    private static ulong Zero(IReadOnlyList<PendulumField> entry, int field) => ((PendulumScalarField)entry[field]).Default;
}
