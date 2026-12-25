namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effect of the cold on a raider, as its class defines it: from one period after it is applied until it is removed, each
/// execution takes health, whatever shield the raider wears. It grants a tag the client shows on the HUD.
/// </summary>
/// <param name="Definition">The effect.</param>
/// <param name="Tag">The tag it grants, one of <see cref="GameNames.FreezingTags"/>.</param>
/// <param name="Damage">Health one execution takes.</param>
public sealed record FreezingEffect(GameplayEffectDefinition Definition, string Tag, double Damage)
{
    /// <summary>The cold of a map condition.</summary>
    public static FreezingEffect MapCondition { get; } = Of(GameNames.FreezingEffects.Freezing, GameNames.FreezingTags.Freezing, 1.3);

    /// <summary>The cold of a flash freeze.</summary>
    public static FreezingEffect FlashFreeze { get; } = Of(GameNames.FreezingEffects.FlashFreeze, GameNames.FreezingTags.FlashFreeze, 1.3);

    private static FreezingEffect Of(string effectClass, string tag, double damage) => new(
        new GameplayEffectDefinition(effectClass, GameplayEffectDurationPolicy.Infinite, null, 1, false, GameplayPeriodInhibitionPolicy.NeverReset, [], [tag], [tag], [], [], []),
        tag, damage);
}
