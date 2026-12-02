using Ares.Structs.Core.Geometry;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class CapabilityServiceTests
{
    private static readonly Vector3D s_targetLocation = new(443241.5718364244, 559493.3872920726, -39559.237033087025);

    [Fact]
    public void A_rifle_start_codes_as_official_sends_it()
    {
        CapabilityEvent start = new(CapabilityEventType.Start, 15870, s_targetLocation, WaspRifleStates.CapabilityId, 12);

        ActorFieldPayload payload = CapabilityService.Events([start]);

        Assert.Equal((CapabilityService.EventsField, "0300d86f6fcdf79864dab0114458b264ac301112b499665c790e350e0cc000", 244L), Hex(payload));
        Assert.Equal(start, Assert.Single(CapabilityService.ReadEvents(payload)));
    }

    [Fact]
    public void A_stop_keeps_the_start_location_and_sends_no_target()
    {
        CapabilityEvent stop = new(CapabilityEventType.Stop, 0, s_targetLocation, WaspRifleStates.CapabilityId, 68);

        ActorFieldPayload payload = CapabilityService.Events([stop]);

        Assert.Equal((CapabilityService.EventsField, "030064cdf79864dab0114458b264ac301112b499665c790e350e0c4004", 228L), Hex(payload));
        Assert.Equal(stop, Assert.Single(CapabilityService.ReadEvents(payload)));
    }

    [Fact]
    public void Rifle_state_changes_code_as_official_sends_them()
    {
        ActorFieldPayload windup = CapabilityService.States([new CapabilityStateChange(WaspRifleStates.CapabilityId, WaspRifleStates.UnknownKind, WaspRifleStates.Windup, 13)]);
        Assert.Equal((CapabilityService.StatesField, "030000040a4c03", 54L), Hex(windup));

        CapabilityStateChange[] stop =
        [
            new(WaspRifleStates.CapabilityId, WaspRifleStates.UnknownKind, WaspRifleStates.Cooldown, 67),
            new(WaspRifleStates.CapabilityId, WaspRifleStates.UnknownKind, WaspRifleStates.Idle, 69),
        ];
        ActorFieldPayload payload = CapabilityService.States(stop);
        Assert.Equal((CapabilityService.StatesField, "050000044ac4108040692902", 91L), Hex(payload));
        Assert.Equal(stop, CapabilityService.ReadStates(payload));
    }

    [Theory]
    [InlineData(WaspRifleStates.Windup, "030000040a4c03")]
    [InlineData(WaspRifleStates.Ready, "030000044a8903")]
    [InlineData(WaspRifleStates.Shot, "030000048ac503")]
    [InlineData(WaspRifleStates.Wait, "030000044a0104")]
    [InlineData(WaspRifleStates.PatternEnd, "030000048a4310")]
    [InlineData(WaspRifleStates.Cooldown, "030000044a8410")]
    [InlineData(WaspRifleStates.Interrupted, "03000004cac436")]
    public void Each_rifle_state_code_reads_from_its_official_record(ushort state, string hex)
    {
        CapabilityStateChange change = Assert.Single(CapabilityService.ReadStates(new ActorFieldPayload(CapabilityService.StatesField, Convert.FromHexString(hex), 54)));

        Assert.Equal((WaspRifleStates.CapabilityId, WaspRifleStates.UnknownKind, state), (change.CapabilityId, change.UnknownKind, change.State));
    }

    [Fact]
    public void A_procedural_activation_leaves_out_capability_zero()
    {
        ProceduralActivationCall activation = new(WaspRifleStates.CapabilityId, 122, 1621);

        ActorFieldPayload payload = CapabilityService.Activation(activation);

        Assert.Equal((CapabilityService.ProceduralActivationField, "eaad3200", 27L), Hex(payload));
        Assert.Equal(activation, CapabilityService.ReadActivation(payload));
        ProceduralActivationCall negative = new(253, 0, -2);
        Assert.Equal(negative, CapabilityService.ReadActivation(CapabilityService.Activation(negative)));
    }

    [Fact]
    public void Blocks_carry_one_call_addressed_among_thirteen_fields()
    {
        CapabilityEvent start = new(CapabilityEventType.Start, 12808, new Vector3D(496969.6251596643, 581831.3750586829, -41112.30131558694), 1, 0);
        ActorContentBlock events = CapabilityService.Block(CapabilityService.Events([start]));
        Assert.Equal(("922e30008011c8e4da298026551e4112b107c08ec12141f69560a40913e4c00100", 264L, false),
            (Convert.ToHexStringLower(events.Payload), events.PayloadBits, events.HasRepLayout));

        ActorContentBlock states = CapabilityService.Block(CapabilityService.States([new CapabilityStateChange(1, 2, 0x61, 1)]));
        Assert.Equal(("c336002040200c0400", 66L), (Convert.ToHexStringLower(states.Payload), states.PayloadBits));

        ActorFieldPayload read = Assert.Single(CapabilityService.ReadBlock(events));
        Assert.Equal(start, Assert.Single(CapabilityService.ReadEvents(read)));
    }

    [Fact]
    public void Malformed_calls_are_refused()
    {
        Assert.Throws<ArgumentException>(() => CapabilityService.Events([]));
        Assert.Throws<InvalidPacketException>(() => CapabilityService.States([new CapabilityStateChange(0, 2, 1 << CapabilityStateChange.StateBits, 0)]));
        Assert.Throws<InvalidPacketException>(() => CapabilityService.Events([new CapabilityEvent((CapabilityEventType)4, 0, default, 0, 0)]));
        Assert.Throws<InvalidPacketException>(() => CapabilityService.ReadStates(CapabilityService.Activation(new ProceduralActivationCall(0, 1, 1))));

        BitWriter trailing = new();
        new ProceduralActivationCall(0, 1, 1).Write(trailing);
        trailing.WriteBit(true);
        Assert.Throws<InvalidPacketException>(() => CapabilityService.ReadActivation(new ActorFieldPayload(CapabilityService.ProceduralActivationField, trailing.ToArray(), trailing.Length)));
    }

    private static (int Field, string Hex, long Bits) Hex(ActorFieldPayload payload) => (payload.Index, Convert.ToHexStringLower(payload.Payload), payload.PayloadBits);
}
