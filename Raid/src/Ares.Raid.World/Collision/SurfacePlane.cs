using System.Numerics;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Collision;

/// <summary>A surface near a queried shape, as the plane that touches it where it comes closest to the shape.</summary>
/// <param name="Point">World position of that place on the surface.</param>
/// <param name="Normal">Unit normal, from the surface towards the queried shape.</param>
/// <param name="Gap">Centimetres between the shape and the surface; negative when the shape is that deep in it.</param>
public readonly record struct SurfacePlane(Vector3D Point, Vector3 Normal, double Gap);
