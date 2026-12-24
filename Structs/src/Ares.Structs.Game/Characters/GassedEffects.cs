using Ares.Structs.Game.Replication;

namespace Ares.Structs.Game.Characters;

/// <summary>What gas does to a raider who breathes it, as the effects' classes define it.</summary>
public static class GassedEffects
{
    /// <summary>Stamina each execution of <see cref="StaminaDrain"/> takes.</summary>
    public const float StaminaPerExecution = 6;

    /// <summary>The gas that takes stamina: it does so every period, the first time one period after it began, and keeps the raider from sprinting.</summary>
    public static GameplayEffectDefinition StaminaDrain { get; } = new(GameNames.GassedEffects.StaminaDrain, GameplayEffectDurationPolicy.HasDuration, 1.5, 0.1, false,
        GameplayPeriodInhibitionPolicy.NeverReset,
        [
            new GameplayEffectModifier(PropertyNames.Stamina, GameplayModifierOperation.AddBase, GameplayMagnitudeKind.ScalableFloat, -StaminaPerExecution, 0, 0, null,
                GameplayAttributeSource.Source, false),
        ],
        [], GameNames.GassedTags.StaminaDrainGranted, [], [], []);
}
