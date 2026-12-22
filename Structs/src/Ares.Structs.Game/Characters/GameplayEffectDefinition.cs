namespace Ares.Structs.Game.Characters;

/// <summary>How long a gameplay effect lasts (<c>EGameplayEffectDurationType</c>).</summary>
public enum GameplayEffectDurationPolicy : byte
{
    /// <summary>Applies once and is gone.</summary>
    Instant = 0,

    /// <summary>Lasts until removed.</summary>
    Infinite = 1,

    /// <summary>Lasts its duration.</summary>
    HasDuration = 2,
}

/// <summary>
/// What becomes of a periodic effect's period when it stops being inhibited (<c>EGameplayEffectPeriodInhibitionRemovedPolicy</c>).
/// While inhibited, the period keeps running and the executions it reaches are skipped.
/// </summary>
public enum GameplayPeriodInhibitionPolicy : byte
{
    /// <summary>The period goes on as if the effect had never been inhibited.</summary>
    NeverReset = 0,

    /// <summary>The period starts again: the next execution is one period after the inhibition ends.</summary>
    ResetPeriod = 1,

    /// <summary>The effect executes when the inhibition ends, then every period from there.</summary>
    ExecuteAndResetPeriod = 2,
}

/// <summary>How a modifier changes its attribute (<c>EGameplayModOp</c>).</summary>
public enum GameplayModifierOperation : byte
{
    /// <summary>Adds the magnitude to the attribute.</summary>
    AddBase = 0,

    /// <summary>Adds the magnitude to the attribute's multiplier.</summary>
    MultiplyAdditive = 1,

    /// <summary>Adds the magnitude to the attribute's divisor.</summary>
    DivideAdditive = 2,

    /// <summary>Replaces the attribute with the magnitude.</summary>
    Override = 3,

    /// <summary>Multiplies the attribute by the magnitude.</summary>
    MultiplyCompound = 4,

    /// <summary>Adds the magnitude after every other operation.</summary>
    AddFinal = 5,
}

/// <summary>How a modifier's magnitude is computed (<c>EGameplayEffectMagnitudeCalculation</c>).</summary>
public enum GameplayMagnitudeKind : byte
{
    /// <summary>A fixed value.</summary>
    ScalableFloat = 0,

    /// <summary>A coefficient times an attribute, plus additive values.</summary>
    AttributeBased = 1,

    /// <summary>A calculation class computes it.</summary>
    CustomCalculationClass = 2,

    /// <summary>The applier sets it.</summary>
    SetByCaller = 3,
}

/// <summary>Whose attribute an attribute-based magnitude reads (<c>EGameplayEffectAttributeCaptureSource</c>).</summary>
public enum GameplayAttributeSource : byte
{
    /// <summary>The effect's source (who applied it).</summary>
    Source = 0,

    /// <summary>The effect's target.</summary>
    Target = 1,
}

/// <summary>
/// A gameplay effect class as its class default object and effect components define it: duration, period, modifiers and
/// tags. Tag lists are ordered as the game data stores them.
/// </summary>
/// <param name="EffectClass">Class path of the effect, for example <c>/Game/…/GE_X.GE_X_C</c>.</param>
/// <param name="DurationPolicy">How long the effect lasts (<c>DurationPolicy</c>).</param>
/// <param name="Duration">The duration in seconds of an effect that has one with a fixed value; otherwise null.</param>
/// <param name="Period">
/// Seconds between executions of a periodic effect (<c>Period</c>); 0 for an effect that does not execute periodically.
/// An effect executes first one period after it is applied unless <paramref name="ExecutePeriodicOnApplication"/>.
/// </param>
/// <param name="ExecutePeriodicOnApplication">Whether a periodic effect also executes when applied (<c>bExecutePeriodicEffectOnApplication</c>).</param>
/// <param name="PeriodInhibitionPolicy">
/// What becomes of the period when the effect stops being inhibited (<c>PeriodicInhibitionPolicy</c>).
/// </param>
/// <param name="Modifiers">The attribute changes each execution makes (<c>Modifiers</c>).</param>
/// <param name="AssetTags">The tags the effect has (<c>InheritableAssetTags</c>).</param>
/// <param name="GrantedTags">The tags the effect grants its target while active (<c>InheritableGrantedTagsContainer</c>).</param>
/// <param name="OngoingRequiredTags">
/// Tags the target must have for the effect to be active (<c>OngoingTagRequirements.RequireTags</c>); without them it is
/// inhibited: it stays applied but neither grants tags, modifies attributes nor executes.
/// </param>
/// <param name="OngoingIgnoredTags">
/// Tags that inhibit the effect while the target has any of them (<c>OngoingTagRequirements.IgnoreTags</c>).
/// </param>
/// <param name="RemovesEffectsWithTags">
/// Applying the effect removes the target's active effects whose own or granted tags include any of these
/// (<c>RemoveGameplayEffectQueries</c>).
/// </param>
public sealed record GameplayEffectDefinition(
    string EffectClass,
    GameplayEffectDurationPolicy DurationPolicy,
    double? Duration,
    double Period,
    bool ExecutePeriodicOnApplication,
    GameplayPeriodInhibitionPolicy PeriodInhibitionPolicy,
    IReadOnlyList<GameplayEffectModifier> Modifiers,
    IReadOnlyList<string> AssetTags,
    IReadOnlyList<string> GrantedTags,
    IReadOnlyList<string> OngoingRequiredTags,
    IReadOnlyList<string> OngoingIgnoredTags,
    IReadOnlyList<string> RemovesEffectsWithTags)
{
    /// <summary>Whether the effect executes periodically.</summary>
    public bool IsPeriodic => Period > 0;
}

/// <summary>
/// An attribute change of a gameplay effect (<c>FGameplayModifierInfo</c>). The magnitude is
/// <c>(Coefficient × (captured attribute + PreMultiplyAdditive)) + PostMultiplyAdditive</c> for an attribute-based
/// magnitude, and <see cref="Coefficient"/> for a fixed one.
/// </summary>
/// <param name="Attribute">Name of the changed attribute; empty for a modifier that names none and so changes nothing.</param>
/// <param name="Operation">How the magnitude changes it.</param>
/// <param name="MagnitudeKind">How the magnitude is computed.</param>
/// <param name="Coefficient">The fixed value, or the attribute-based magnitude's coefficient.</param>
/// <param name="PreMultiplyAdditive">Added to the captured attribute before the coefficient; 0 for a fixed magnitude.</param>
/// <param name="PostMultiplyAdditive">Added after the coefficient; 0 for a fixed magnitude.</param>
/// <param name="BackingAttribute">The attribute an attribute-based magnitude reads; null for other magnitudes.</param>
/// <param name="BackingSource">Whose attribute it reads.</param>
/// <param name="Snapshot">Whether the attribute is read once when the effect is applied, rather than at each execution.</param>
public sealed record GameplayEffectModifier(
    string Attribute,
    GameplayModifierOperation Operation,
    GameplayMagnitudeKind MagnitudeKind,
    double Coefficient,
    double PreMultiplyAdditive,
    double PostMultiplyAdditive,
    string? BackingAttribute,
    GameplayAttributeSource BackingSource,
    bool Snapshot)
{
    /// <summary>The magnitude for a captured attribute value <paramref name="attribute"/> (ignored for a fixed magnitude).</summary>
    /// <param name="attribute">The backing attribute's value.</param>
    /// <returns>The magnitude.</returns>
    public double Magnitude(double attribute) => MagnitudeKind == GameplayMagnitudeKind.AttributeBased
        ? (Coefficient * (attribute + PreMultiplyAdditive)) + PostMultiplyAdditive
        : Coefficient;
}
