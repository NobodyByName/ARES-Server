using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>What a carried load does to its character's movement.</summary>
/// <param name="Load">The load's class.</param>
/// <param name="SpeedMultiplier">What the heavy effect multiplies <c>MaxSpeedModifier</c> by; 1 below the carrying limit.</param>
public readonly record struct CarriedMovement(CarriedLoad Load, float SpeedMultiplier)
{
    /// <summary>A load below the carrying limit: it changes nothing.</summary>
    public static CarriedMovement None { get; } = new(CarriedLoad.Normal, 1);

    /// <summary>
    /// The effect of a carried weight. From the carrying limit on the load is heavy and the speed falls evenly with the
    /// weight above it, by up to the given slowdown where the load becomes super heavy.
    /// </summary>
    /// <param name="weight">The <c>Weight</c> attribute.</param>
    /// <param name="maximum">The <c>MaxWeight</c> attribute.</param>
    /// <param name="slowdownPercent">Speed lost where the load becomes super heavy, in percent.</param>
    /// <returns>The effect.</returns>
    public static CarriedMovement Of(float weight, float maximum, int slowdownPercent)
    {
        CarriedLoad load = MovementModifiers.Classify(weight, maximum);
        double excess = Math.Clamp((weight - maximum) / MovementModifierParameters.SuperHeavyWeightMargin, 0, 1);
        return load == CarriedLoad.Normal ? None : new CarriedMovement(load, (float)(1 - (excess * slowdownPercent / 100)));
    }

    /// <summary>The movement input of a character with this load.</summary>
    /// <param name="electrified">Whether an electric shock slows the character, which replaces the load's slowdown.</param>
    /// <returns>The input.</returns>
    public MovementModifierInput Input(bool electrified) => new(
        electrified ? MovementModifiers.ElectrifiedAttributes : SpeedAttributes.Default.WithMaxSpeedMultiplier(SpeedMultiplier),
        Heavy: Load != CarriedLoad.Normal, SuperHeavy: Load == CarriedLoad.SuperHeavy);
}
