namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effect of a map condition's cold on a raider, as its class defines it: from one period after it is applied until it
/// is removed, each execution takes health, whatever shield the raider wears. It grants
/// <see cref="GameNames.FreezingTags.Freezing"/>.
/// </summary>
public static class FreezingEffect
{
    /// <summary>The effect.</summary>
    public static GameplayEffectDefinition Definition { get; } = new(GameNames.FreezingEffects.Freezing, GameplayEffectDurationPolicy.Infinite, null, 1, false,
        GameplayPeriodInhibitionPolicy.NeverReset, [], [GameNames.FreezingTags.Freezing], [GameNames.FreezingTags.Freezing], [], [], []);

    /// <summary>Health one execution takes.</summary>
    public const double Damage = 1.3;
}
