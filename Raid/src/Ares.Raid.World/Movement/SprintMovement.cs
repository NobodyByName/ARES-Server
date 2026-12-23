using Ares.Common.GameData;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>Sustained sprint speed and the initial authored burst.</summary>
public static class SprintMovement
{
    /// <summary>Evaluates maximum speed at the supplied elapsed sprint time.</summary>
    /// <param name="data">The game data: the sprint burst curve.</param>
    /// <param name="runSpeed">Maximum speed without sprinting.</param>
    /// <param name="parameters">Sprint speed and burst modifiers.</param>
    /// <param name="seconds">Elapsed sprint time in seconds.</param>
    /// <returns>The maximum world speed.</returns>
    public static double MaximumSpeed(GameDataSet data, double runSpeed, SprintMovementParameters parameters, double seconds)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (!double.IsFinite(seconds) || seconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(seconds));
        }

        if (!parameters.BurstAllowed)
        {
            return parameters.BaseSpeed;
        }

        double time = seconds;
        IReadOnlyList<WeightedCurveKey> keys = data.Movement.SprintBurstCurve;
        float peakTime = keys[1].Time;
        if (parameters.DurationBonus > 0 && time > peakTime)
        {
            time = Math.Max(peakTime, time - parameters.DurationBonus);
        }

        double alpha = WeightedCurve.Evaluate(keys, time);
        double speed = runSpeed + ((parameters.BaseSpeed - runSpeed) * Math.Min(1, alpha));
        return speed + (((parameters.BaseSpeed * SprintMovementParameters.BurstSpeedMultiplier) - speed) * Math.Max(0, alpha - 1));
    }
}
