using System.Collections.Frozen;
using Ares.Common.Maps;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;
using Quaternion = System.Numerics.Quaternion;

namespace Ares.Raid.World.Collision;

/// <summary>Something that comes down during a raid, at one place it can stand.</summary>
/// <param name="Package">Package its shapes are of, a cell of the arrivals' collision.</param>
/// <param name="Location">Where it stands, in centimetres.</param>
/// <param name="Rotation">Its rotation there, in degrees.</param>
/// <param name="Stands">Whether it stands there now: not while it comes down or leaves.</param>
public sealed record Arrival(string Package, Vector3D Location, Rotator Rotation, Func<bool> Stands);

/// <summary>
/// The bodies of what comes down during a raid, at each place where it can stand: a raid knows those when it is made, so its
/// <see cref="CollisionWorld"/> has them from the start, and they are in the way only while the thing stands there.
/// </summary>
public sealed class ArrivalCollision
{
    private readonly IReadOnlyList<Arrival> _arrivals;
    private readonly bool[] _stands;

    // The arrival each placement is of.
    private readonly int[] _owners;

    /// <summary>Places the shapes of a raid's arrivals.</summary>
    /// <param name="shapes">Their shapes: a cell for each package, with its bodies relative to where the thing stands.</param>
    /// <param name="arrivals">What can come down, and where. One whose package has no shapes is never in the way.</param>
    public ArrivalCollision(MapCollision shapes, IReadOnlyList<Arrival> arrivals)
    {
        ArgumentNullException.ThrowIfNull(shapes);
        _arrivals = arrivals ?? throw new ArgumentNullException(nameof(arrivals));
        _stands = new bool[arrivals.Count];
        FrozenDictionary<string, BodyPlacement[]> parts = shapes.Placements.GroupBy(placement => shapes.Cells[placement.CellIndex].PackageName, StringComparer.Ordinal)
            .ToFrozenDictionary(group => group.Key, group => group.ToArray(), StringComparer.Ordinal);
        MapCollisionBuilder builder = new(shapes.GameBuildId, shapes.MapName);
        List<int> owners = [];
        foreach ((int index, Arrival arrival) in arrivals.Index())
        {
            int cell = builder.AddCell(arrival.Package, []);
            foreach (BodyPlacement part in parts.GetValueOrDefault(arrival.Package) ?? [])
            {
                builder.AddPlacement(builder.AddBody(shapes.Bodies[part.BodyIndex]), cell, Place(arrival, part), part.Flags, part.Surface, part.MaterialSurfaces);
                owners.Add(index);
            }
        }

        Placed = builder.Build();
        _owners = [.. owners];
    }

    /// <summary>Leaves out the shapes of packages that never come down in a raid, so that it need not keep them.</summary>
    /// <param name="shapes">The shapes: a cell for each package.</param>
    /// <param name="absent">The packages to leave out.</param>
    /// <returns>The shapes of the others.</returns>
    internal static MapCollision Without(MapCollision shapes, IReadOnlySet<string> absent) =>
        shapes.Cells.Any(cell => absent.Contains(cell.PackageName))
            ? new ArrivalCollision(shapes, [.. shapes.Cells.Where(cell => !absent.Contains(cell.PackageName)).Select(cell => new Arrival(cell.PackageName, default, default, () => false))]).Placed
            : shapes;

    /// <summary>The bodies at their places in the world.</summary>
    internal MapCollision Placed { get; }

    /// <summary>Whether what a placed body is of stands there, as of the latest <see cref="Advance"/>.</summary>
    /// <param name="placement">Index in the placements of <see cref="Placed"/>.</param>
    /// <returns>True when it does.</returns>
    internal bool Stands(int placement) => _stands[_owners[placement]];

    /// <summary>Looks what stands now. Call it every tick.</summary>
    /// <returns>Placed bodies that went away since the last call, by index in the placements of <see cref="Placed"/>; what rested on them has to fall.</returns>
    internal IReadOnlyList<int> Advance()
    {
        List<int>? gone = null;
        for (int index = 0; index < _stands.Length; index++)
        {
            bool stands = _arrivals[index].Stands();
            if (_stands[index] && !stands)
            {
                gone ??= [];
                gone.AddRange(_owners.Index().Where(owner => owner.Item == index).Select(owner => owner.Index));
            }

            _stands[index] = stands;
        }

        return gone ?? (IReadOnlyList<int>)[];
    }

    private static Transform Place(Arrival arrival, in BodyPlacement part)
    {
        Ares.Structs.Core.Geometry.Quaternion stored = ArcHoverMath.FromRotator(arrival.Rotation);
        Quaternion rotation = new((float)stored.X, (float)stored.Y, (float)stored.Z, (float)stored.W);
        Quaternion turned = rotation * part.Rotation;
        return new Transform(new Ares.Structs.Core.Geometry.Quaternion(turned.X, turned.Y, turned.Z, turned.W),
            (Double3.From(arrival.Location) + Double3.From(part.Translation).Rotate(rotation)).ToVector3D(), new Vector3D(part.Scale.X, part.Scale.Y, part.Scale.Z));
    }
}
