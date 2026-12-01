using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Tests.Game;

public sealed class ArcAiStateTests
{
    [Fact]
    public void An_idle_wasp_s_state_codes_the_spawn_values_official_sends()
    {
        byte[] value = PendulumCodec.Default.Value(ArcAiState.DescriptorId, new ArcAiState(ArcAiState.Idle, 1529, 80, 0, 0).Values());
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[ArcAiState.DescriptorId].Fields;
        Assert.Equal(8390136UL, PendulumCodec.Integer(fields[ArcAiState.SightRangeField], value));
        Assert.Equal(80UL, PendulumCodec.Integer(fields[ArcAiState.SightHalfAngleField], value));
        Assert.Equal(0UL, PendulumCodec.Integer(fields[ArcAiState.AlertnessField], value));
    }

    [Fact]
    public void A_state_reads_back_as_it_was_written()
    {
        ArcAiState combat = new(ArcAiState.Combat, 1529, 96, ArcAiState.FullAwareness, 14216);
        Assert.Equal(combat, ArcAiState.Read(PendulumCodec.Default.Value(ArcAiState.DescriptorId, combat.Values())));
        ArcAiState negative = new(ArcAiState.Alert, -20, 88, 53, 0);
        Assert.Equal(negative, ArcAiState.Read(PendulumCodec.Default.Value(ArcAiState.DescriptorId, negative.Values())));
    }

    [Fact]
    public void Values_outside_their_fields_are_refused()
    {
        Assert.Throws<ArgumentException>(() => new ArcAiState(ArcAiState.Highest + 1, 0, 80, 0, 0).Values());
        Assert.Throws<ArgumentException>(() => new ArcAiState(ArcAiState.Idle, 0, 80, ArcAiState.FullAwareness + 1, 0).Values());
        Assert.Throws<ArgumentException>(() => new ArcAiState(ArcAiState.Idle, 9000000, 80, 0, 0).Values());
        Assert.Throws<ArgumentException>(() => new ArcAiState(ArcAiState.Idle, 0, 80, 0, (ulong)uint.MaxValue + 1).Values());
    }

    [Fact]
    public void The_combat_record_holds_one_entry_with_its_state()
    {
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[ArcCombatRecord.DescriptorId].Fields;
        foreach (int state in (int[])[ArcCombatRecord.NeverFought, ArcCombatRecord.Fighting, ArcCombatRecord.LeftCombat])
        {
            byte[] value = PendulumCodec.Default.Value(ArcCombatRecord.DescriptorId, ArcCombatRecord.Values(state));
            Assert.Equal(1UL, PendulumCodec.Integer(fields[0], value));
            Assert.Equal(state, ArcCombatRecord.Read(value));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => ArcCombatRecord.Values(3));
    }
}
