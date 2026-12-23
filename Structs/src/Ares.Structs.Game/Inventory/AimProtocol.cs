using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Pendulum;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// What a client's weapon input says about its aim (<c>UPioneerWeaponInputState</c>, <see cref="WeaponProtocol.InputDescriptor"/>)
/// and how a beam's target is stored in its firearm's node.
/// </summary>
public static class AimProtocol
{
    /// <summary>
    /// First of the three input fields holding the barrel relative to the character's feet, along its heading (X forward, Y
    /// to the right, Z up): <see cref="BarrelRange"/> either way maps to 0 and Maximum - 1.
    /// </summary>
    public const int BarrelXField = 1;

    /// <summary>Distance either way from the character's feet that the barrel fields span, in centimetres.</summary>
    public const double BarrelRange = 200;

    /// <summary>Input field holding the distance from the camera to what the crosshair is on, from 0 to <see cref="MostTargetDistance"/>.</summary>
    public const int TargetDistanceField = 10;

    /// <summary>The longest distance the target distance field holds, in centimetres.</summary>
    public const double MostTargetDistance = 100000;

    /// <summary>Input field holding the pitch of the aim's sway, a signed byte: <see cref="MostSwayDegrees"/> either way.</summary>
    public const int SwayPitchField = 18;

    /// <summary>Input field holding the heading of the aim's sway, the same way.</summary>
    public const int SwayYawField = 19;

    /// <summary>The largest sway the input holds, in degrees.</summary>
    public const double MostSwayDegrees = 1;

    /// <summary>Input field holding how much the player turned the aim upward on the tick, a signed byte (<c>AimDeltaPitch</c>): <see cref="MostTurnDegrees"/> either way.</summary>
    public const int TurnPitchField = 20;

    /// <summary>Input field holding how much the player turned the aim to the right, the same way (<c>AimDeltaYaw</c>).</summary>
    public const int TurnYawField = 21;

    /// <summary>The largest turn the input holds, in degrees.</summary>
    public const double MostTurnDegrees = 2;

    /// <summary>Distance either way from the world origin that a beam's target spans, in centimetres.</summary>
    private const double BeamTargetRange = 1048576;

    /// <summary>The values of the three fields that hold a beam's target (<c>BeamAimTarget</c>).</summary>
    /// <param name="descriptor">Descriptor of the firearm's node.</param>
    /// <param name="firstField">Field of the X coordinate; Y and Z follow.</param>
    /// <param name="target">The target.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyList<PendulumValue> BeamTarget(int descriptor, int firstField, Vector3D target)
    {
        double[] axes = [target.X, target.Y, target.Z];
        return
        [
            .. axes.Select((value, axis) =>
            {
                double steps = ((PendulumScalarField)PendulumRegistry.Descriptors[descriptor].Fields[firstField + axis]).Maximum - 1.0;
                double step = (value + BeamTargetRange) * steps / (2 * BeamTargetRange);
                return new PendulumIntegerValue(firstField + axis, (ulong)Math.Clamp(Math.Ceiling(step - 0.5), 0, steps));
            }),
        ];
    }
}
