using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// The effects a worn shield slows its raider with, as their classes define them. Both last until removed and multiply one
/// speed attribute by a magnitude the shield sets; walking, crouching and aiming keep their speeds.
/// </summary>
public static class ShieldSpeedEffects
{
    /// <summary>The effect on running, by its <c>RunSpeedModifier</c>.</summary>
    public static GameplayEffectDefinition Run { get; } = Multiplying(GameNames.ShieldSpeedEffects.Run, PropertyNames.RunSpeedModifier);

    /// <summary>The effect on sprinting, by its <c>SprintSpeedModifier</c>.</summary>
    public static GameplayEffectDefinition Sprint { get; } = Multiplying(GameNames.ShieldSpeedEffects.Sprint, PropertyNames.SprintSpeedModifier);

    private static GameplayEffectDefinition Multiplying(string effectClass, string attribute) =>
        new(effectClass, GameplayEffectDurationPolicy.Infinite, null, 0, false, GameplayPeriodInhibitionPolicy.NeverReset,
            [
                new GameplayEffectModifier(attribute, GameplayModifierOperation.MultiplyAdditive, GameplayMagnitudeKind.SetByCaller,
                    0, 0, 0, null, GameplayAttributeSource.Source, false),
            ],
            [], [], [], [], []);
}
