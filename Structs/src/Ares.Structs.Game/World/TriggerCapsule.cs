using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>A capsule the map places that reacts to who touches it, in world space: a ball moved along a line.</summary>
/// <param name="Center">World location of the middle of the line, in centimetres.</param>
/// <param name="Rotation">World rotation, in degrees: the line runs along its Z axis.</param>
/// <param name="HalfLength">Half the length of the line, in centimetres.</param>
/// <param name="Radius">Radius of the ball, in centimetres.</param>
public readonly record struct TriggerCapsule(Vector3D Center, Rotator Rotation, double HalfLength, double Radius);
