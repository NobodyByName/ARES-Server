namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effect of a map condition's lightning on a raider close to a strike, as its class defines it: the client shows it by
/// the cue the class holds. It changes nothing else: no attribute, no tag, no ability.
/// </summary>
public static class LightningEffect
{
    /// <summary>The effect.</summary>
    public static GameplayEffectDefinition Definition { get; } = new(GameNames.LightningEffects.Struck, GameplayEffectDurationPolicy.HasDuration, 1.2, 0, true,
        GameplayPeriodInhibitionPolicy.NeverReset, [], [], [], [], [], []);
}
