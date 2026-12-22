using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effects of carrying too much, as their classes define them. Both last until removed. The heavy effect multiplies
/// <c>MaxSpeedModifier</c> by a magnitude its caller sets; the super-heavy effect changes no attribute: its tags force a
/// walk and block jumping.
/// </summary>
public static class CarriedLoadEffects
{
    /// <summary>The effect of a load at or above the carrying limit.</summary>
    public static GameplayEffectDefinition Heavy { get; } = Lasting(GameNames.CarriedLoadEffects.Heavy,
        [
            new GameplayEffectModifier(PropertyNames.MaxSpeedModifier, GameplayModifierOperation.MultiplyAdditive, GameplayMagnitudeKind.SetByCaller,
                0, 0, 0, null, GameplayAttributeSource.Source, false),
        ],
        [GameNames.GraphTags.AttributeMovementHeavy]);

    /// <summary>The effect of a load far above the carrying limit.</summary>
    public static GameplayEffectDefinition SuperHeavy { get; } = Lasting(GameNames.CarriedLoadEffects.SuperHeavy, [],
        [GameNames.GraphTags.AttributeMovementSuperHeavy, GameNames.CarriedLoadEffects.JumpBlock]);

    private static GameplayEffectDefinition Lasting(string effectClass, IReadOnlyList<GameplayEffectModifier> modifiers, IReadOnlyList<string> grantedTags) =>
        new(effectClass, GameplayEffectDurationPolicy.Infinite, null, 0, false, GameplayPeriodInhibitionPolicy.NeverReset, modifiers, [], grantedTags, [], [], []);
}
