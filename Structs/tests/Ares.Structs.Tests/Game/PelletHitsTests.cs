using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

/// <summary>What a client says its energy shotgun's pellets hit.</summary>
public sealed class PelletHitsTests
{
    private const ulong Pawn = 0x100;
    private const ulong Arc = 0x204;

    [Fact]
    public void Each_target_has_its_pellets_part_and_the_distance_of_the_first()
    {
        PelletHits hits = PelletHits.Read(Slot(
        [
            new PendulumIntegerValue(PelletHits.TargetCountField, 2),
            new PendulumIntegerValue(PelletHits.NearestField, 0),
            new PendulumIntegerValue(PelletHits.NearestField + 1, 1023),
            // The fourth pellet hit nothing, whatever its entry says.
            new PendulumIntegerValue(PelletHits.PelletsField, 0b10111),
            new PendulumIntegerValue(PelletHits.SpreadField, 255),
            // A component known by its path in its actor, and one known by its own network id.
            new PendulumArrayValue(PelletHits.TargetsField, [Target(0, 7, 1 | (Pawn << 32)), Target(1, 255, Arc)]),
            new PendulumArrayValue(PelletHits.HitsField, [Pellet(0, 254, 1), Pellet(1, 0, 2), Pellet(2, 0, 1), Pellet(3, 0, 1), Pellet(4, 0, 0)]),
        ]));

        Assert.Equal([new PelletTarget(Pawn, 7, 2, 0.5), new PelletTarget(Arc, null, 1, 0)], hits.Targets);
        Assert.Equal(1, hits.Spread);
    }

    [Fact]
    public void The_shotguns_node_takes_over_the_shot_and_counts_it()
    {
        PelletHits hits = PelletHits.Read(Slot(
        [
            new PendulumIntegerValue(PelletHits.TargetCountField, 1),
            new PendulumIntegerValue(PelletHits.PelletsField, 1),
            new PendulumIntegerValue(PelletHits.SpreadField, 40),
            new PendulumIntegerValue(PelletHits.ShotField, 255),
            new PendulumArrayValue(PelletHits.TargetsField, [Target(0, 7, 1 | (Pawn << 32))]),
            new PendulumArrayValue(PelletHits.HitsField, [Pellet(0, 254, 1)]),
        ]));

        FirearmNodeLayout layout = FirearmNodes.EnergyShotgun;
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[layout.Descriptor].Fields;
        byte[] node = PendulumCodec.Default.Value(layout.Descriptor, hits.NodeValues);
        Assert.All(hits.NodeValues, value => Assert.Contains(value.Field, layout.OwnFields));
        Assert.Equal([1UL, 1UL, 40UL, 0UL], [Sent(16), Sent(27), Sent(50), Sent(51)]);
        byte[] pellet = PendulumCodec.Elements((PendulumArrayField)fields[55], node, 1)[0];
        Assert.Equal([254UL, 1UL], ((PendulumArrayField)fields[55]).ElementFields.Take(2).Select(field => PendulumCodec.Integer(field, pellet)));
        return;

        ulong Sent(int field) => PendulumCodec.Integer(fields[field], node);
    }

    [Fact]
    public void The_copied_fields_hold_the_same_in_the_input_and_the_node()
    {
        PelletHits hits = PelletHits.Read(Slot([]));
        byte[] node = PendulumCodec.Default.Value(FirearmNodes.EnergyShotgun.Descriptor, hits.NodeValues.Where(value => value.Field != 51));

        // An empty shot is what a node starts with.
        Assert.Equal(PendulumCodec.Default.DefaultValue(FirearmNodes.EnergyShotgun.Descriptor), node);
    }

    [Theory]
    [InlineData(3000U)]
    [InlineData(uint.MaxValue)]
    public void Values_a_delta_leads_past_their_field_can_still_be_shown(uint beyond)
    {
        // The highest number is also what a delta below zero leaves.
        PelletHits hits = PelletHits.Read(Slot(
        [
            .. new[] { PelletHits.TargetCountField, PelletHits.NearestField, 3, 4, 5 }.Select(field => new PendulumIntegerValue(field, beyond)),
            new PendulumIntegerValue(PelletHits.PelletsField, 1),
            new PendulumArrayValue(PelletHits.TargetsField, [Target(0, 7, Arc)]),
            new PendulumArrayValue(PelletHits.HitsField, [Pellet(0, beyond, 1), Pellet(1, 0, beyond)]),
        ]));

        Assert.Equal([new PelletTarget(Arc, 7, 1, 1)], hits.Targets);

        // As the node goes to everyone who sees the character.
        int descriptor = FirearmNodes.EnergyShotgun.Descriptor;
        BitWriter writer = new();
        PendulumCodec.Default.WriteFrame(writer, [new PendulumSlot(8, 0, 4, descriptor, PendulumCodec.Default.Value(descriptor, hits.NodeValues))], new Dictionary<int, PendulumSlot>());
        Assert.NotEqual(0, writer.Length);
    }

    [Fact]
    public void Another_input_is_refused() =>
        Assert.Throws<InvalidPacketException>(() => PelletHits.Read(new PendulumSlot(8, 0, 1, WeaponProtocol.InputDescriptor, [])));

    private static PendulumSlot Slot(IReadOnlyList<PendulumValue> values) =>
        new(8, 0, 3, PelletHits.InputDescriptor, PendulumCodec.Default.Value(PelletHits.InputDescriptor, values));

    private static PendulumArrayElement Target(int index, ulong part, ulong component) =>
        new(index, [new PendulumIntegerValue(0, part), new PendulumIntegerValue(1, component)]);

    private static PendulumArrayElement Pellet(int index, ulong distance, ulong target) =>
        new(index, [new PendulumIntegerValue(0, distance), new PendulumIntegerValue(1, target)]);
}
