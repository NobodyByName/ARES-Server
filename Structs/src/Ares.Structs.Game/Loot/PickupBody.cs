using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;

namespace Ares.Structs.Game.Loot;

/// <summary>
/// The body an item falls with when it lies in the world: the simple collision of its pickup mesh
/// (<c>UItemDataAsset.DefaultPickupMesh</c>) at the item's pickup scale, in the pickup actor's space, in centimetres.
/// </summary>
/// <param name="Item">The item's technical name.</param>
/// <param name="BoundsRadius">Radius of the mesh's bounding sphere, which keeps a drop's start clear of walls.</param>
/// <param name="CenterOfMass">Centre of mass, taking the shapes as equally dense.</param>
/// <param name="Points">The outermost points of the shapes: together they span the body's convex outline.</param>
public sealed record PickupBody(string Item, double BoundsRadius, Vector3D CenterOfMass, ImmutableArray<Vector3D> Points);
