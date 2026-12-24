using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.World;

/// <summary>A box the map places that reacts to who touches it, in world space.</summary>
/// <param name="Center">World location of the box centre, in centimetres.</param>
/// <param name="Rotation">World rotation of the box, in degrees.</param>
/// <param name="HalfExtent">Half the box size along each of its axes, in centimetres.</param>
public readonly record struct TriggerBox(Vector3D Center, Rotator Rotation, Vector3D HalfExtent);
