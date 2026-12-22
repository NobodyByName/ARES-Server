using Ares.Structs.Game.Characters;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Players;

/// <summary>
/// The states of a character's knockout, revive and loot interactions for its life state: a downed character's knockout
/// and revive are usable (the knockout ongoing while another player holds it), a dead character's loot is.
/// </summary>
/// <param name="Knockout">The knockout interaction's state.</param>
/// <param name="Revive">The revive interaction's state.</param>
/// <param name="Loot">The loot interaction's state.</param>
internal readonly record struct DownedInteractionStates(CurrentInteractionState Knockout, CurrentInteractionState Revive, CurrentInteractionState Loot)
{
    /// <summary>All three off, as a character that is up has them.</summary>
    public static DownedInteractionStates Disabled { get; } = new(CurrentInteractionState.Disabled, CurrentInteractionState.Disabled, CurrentInteractionState.Disabled);

    /// <summary>The states for a character's vitals.</summary>
    /// <param name="vitals">The vitals.</param>
    /// <returns>The states.</returns>
    public static DownedInteractionStates Of(PlayerVitals vitals) => vitals.Status switch
    {
        PlayerStateStatus.Dbno => new DownedInteractionStates(vitals.Knockout is null ? CurrentInteractionState.Idle : CurrentInteractionState.Ongoing,
            CurrentInteractionState.Idle, CurrentInteractionState.Disabled),
        PlayerStateStatus.Dead => Disabled with { Loot = CurrentInteractionState.Idle },
        _ => Disabled,
    };
}
