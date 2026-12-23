namespace Ares.Structs.Game.Movement;

/// <summary>
/// Script constants of the flow state (<c>FlowStateMeter</c> of the persistent action layer): a meter from 0 to 1 that
/// chained moves fill for a character with the skill for it. The fuller it is, the less stamina moves cost and the faster
/// vaults play.
/// </summary>
public static class FlowStateParameters
{
    /// <summary>What a vault, a jump off one or a recovery roll out of a fall adds to the meter.</summary>
    public const double ChainGain = 0.15;

    /// <summary>Seconds a full meter takes to empty.</summary>
    public const double FullDrainSeconds = 25;

    /// <summary>How much faster the meter empties while the character moves on its feet without sprinting.</summary>
    public const double NoSprintDrainMultiplier = 6;

    /// <summary>What a full meter multiplies stamina costs by; an empty one leaves them as they are.</summary>
    public const double StaminaCostMultiplierAtMaximum = 0.35;

    /// <summary>What a full meter multiplies the speed of vaults by; an empty one leaves it as it is.</summary>
    public const double SpeedMultiplierAtMaximum = 1.25;
}
