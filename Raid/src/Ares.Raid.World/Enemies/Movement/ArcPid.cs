namespace Ares.Raid.World.Enemies.Movement;

/// <summary>
/// A PID controller (the game's <c>FPid</c>). An update returns the proportional, integral and derivative terms of the
/// error clamped to the output range, using the accumulated error from before this update; it then adds the error to the
/// accumulated error (clamped to the same range) and keeps the error for the next derivative.
/// </summary>
internal sealed class ArcPid(ArcPidGains gains)
{
    private double _integral = gains.InitialIntegral;
    private double _previousError;

    /// <summary>Updates the controller.</summary>
    /// <param name="current">The measured value.</param>
    /// <param name="target">The value wanted.</param>
    /// <param name="deltaSeconds">The time step the derivative and integral use (the hover controller passes 1).</param>
    /// <returns>The clamped output.</returns>
    public double Update(double current, double target, double deltaSeconds = 1)
    {
        double error = target - current;
        double output = Math.Clamp((error * gains.Proportional) + (_integral * gains.Integral) + ((error - _previousError) / deltaSeconds * gains.Derivative),
            gains.MinOutput, gains.MaxOutput);
        _integral = Math.Clamp(_integral + (error * gains.IntegralGainScalar * deltaSeconds), gains.MinOutput, gains.MaxOutput);
        _previousError = error;
        return output;
    }
}
