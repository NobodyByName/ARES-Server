using Ares.Common.GameData;
using Ares.Raid.World.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.World.Players;

/// <summary>
/// A character's frame state as the other players see it, made once per movement for all of them. There are two of each
/// movement: one that names the character's interaction, for the clients that have it, and one that does not. Owned by the
/// raid's game loop.
/// </summary>
/// <param name="skills">The character's skills, which stay the same all raid; null without skills.</param>
internal sealed class ObservedStates(PawnSkills? skills)
{
    private (PlayerMotion Motion, ulong Attacker, IReadOnlyDictionary<int, PendulumSlot> State)? _named;
    private (PlayerMotion Motion, ulong Attacker, IReadOnlyDictionary<int, PendulumSlot> State)? _unnamed;

    /// <summary>The character's state at a movement.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="motion">The movement.</param>
    /// <param name="interactionKnown">Whether the client has the character's interaction; otherwise the interaction and its animation set go as none.</param>
    /// <param name="attacker">The character knocking this one out, by its network id, 0 for none.</param>
    /// <returns>The state, shared by every client that sees the same: never changed afterwards.</returns>
    public IReadOnlyDictionary<int, PendulumSlot> At(GameDataSet data, PlayerMotion motion, bool interactionKnown, ulong attacker)
    {
        ArgumentNullException.ThrowIfNull(motion);
        bool named = interactionKnown || motion.Interaction is null;
        ref (PlayerMotion Motion, ulong Attacker, IReadOnlyDictionary<int, PendulumSlot> State)? last = ref named ? ref _named : ref _unnamed;
        if (last is { } made && ReferenceEquals(made.Motion, motion) && made.Attacker == attacker)
        {
            return made.State;
        }

        PawnInteraction? interaction = motion.Interaction is { } shown && !interactionKnown ? shown with { Current = 0, Animation = 0 } : motion.Interaction;
        IReadOnlyDictionary<int, PendulumSlot> state = KnockoutNodeValues.With(PawnBlackboardFrames.State(data, motion.Tick, motion.Motion, 0, weapons: motion.Weapons,
            timeOffset: motion.TimeOffset, interaction: interaction, skills: skills), attacker);
        last = (motion, attacker, state);
        return state;
    }
}
