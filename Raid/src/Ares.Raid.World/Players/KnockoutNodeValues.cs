using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Players;

/// <summary>
/// A downed character's knockout in its pawn frames: while another player knocks it out, its downed node has the
/// being-knocked-out flag and names the attacker's character.
/// </summary>
public static class KnockoutNodeValues
{
    private static readonly IReadOnlyList<PendulumField> s_fields = PendulumRegistry.Descriptors[PawnDownedNodeState.DescriptorId].Fields;

    /// <summary>The attacker's character knocking out the downed character of a player, or 0 for none.</summary>
    /// <param name="raid">The raid.</param>
    /// <param name="member">The downed player.</param>
    /// <returns>The attacker's character's network id, or 0.</returns>
    public static ulong Attacker(RaidWorld raid, RaidPlayer member)
    {
        ArgumentNullException.ThrowIfNull(raid);
        ArgumentNullException.ThrowIfNull(member);
        return member.Vitals.Knockout is { } knockout && raid.State.FindPlayer(knockout.Attacker) is { } attacker ? attacker.Pawn : 0;
    }

    /// <summary>A frame's state with the knockout in its downed node; the state as it is without a knockout or a downed node.</summary>
    /// <param name="state">The frame's state.</param>
    /// <param name="attacker">The attacker's character's network id, 0 for none.</param>
    /// <returns>The state.</returns>
    public static IReadOnlyDictionary<int, PendulumSlot> With(IReadOnlyDictionary<int, PendulumSlot> state, ulong attacker)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (attacker == 0 || state.Values.FirstOrDefault(slot => slot.DescriptorId == PawnDownedNodeState.DescriptorId) is not { } downed)
        {
            return state;
        }

        byte[] value = [.. downed.Value];
        ulong flags = PendulumCodec.Integer(s_fields[PawnDownedNodeState.FlagsField], value);
        PendulumCodec.Apply(s_fields, value, [
            new PendulumIntegerValue(PawnDownedNodeState.FlagsField, flags | PawnDownedNodeState.BeingKnockedOutFlag),
            new PendulumIntegerValue(PawnDownedNodeState.KnockoutAttackerField, attacker),
        ]);
        return new Dictionary<int, PendulumSlot>(state) { [downed.Slot] = downed with { Value = value } };
    }
}
