using Ares.Common.Maps;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Actors;

/// <summary>Weak points a level places that bullets, blows and explosions destroy: those aboard the Frigate, or those inside the fallen Emperor.</summary>
/// <param name="collision">The raid's collision, or null without any.</param>
/// <param name="parts">What their bodies are parts of.</param>
/// <param name="first">Index of the first weak point among those parts; the others follow.</param>
/// <param name="places">Where each is, in world centimetres.</param>
/// <param name="find">Finds the weak point a network id belongs to.</param>
/// <param name="vulnerable">Whether something can damage a weak point now.</param>
/// <param name="hurt">Damages a weak point at a server world time.</param>
internal sealed class WeakPointGroup(CollisionWorld? collision, IArrivalParts parts, int first, IReadOnlyList<Vector3D> places, Func<ulong, int?> find,
    Predicate<int> vulnerable, Action<int, double, double> hurt)
{
    private readonly IReadOnlyList<int>[] _bodies = [.. places.Select((_, point) => collision?.PartsOf(parts, first + point, DoorPartKind.Breakable) ?? [])];

    /// <summary>Number of weak points.</summary>
    public int Count => places.Count;

    /// <summary>Where a weak point is.</summary>
    /// <param name="point">Its index.</param>
    /// <returns>The place, in world centimetres.</returns>
    public Vector3D Place(int point) => places[point];

    /// <summary>The placed bodies of a weak point.</summary>
    /// <param name="point">Its index.</param>
    /// <returns>The placements; empty when its shape is not known.</returns>
    public IReadOnlyList<int> Bodies(int point) => _bodies[point];

    /// <summary>The weak point a network id belongs to.</summary>
    /// <param name="actor">The id.</param>
    /// <returns>Its index, or null when it is none of these.</returns>
    public int? Find(ulong actor) => find(actor);

    /// <summary>Whether something can damage a weak point now.</summary>
    /// <param name="point">Its index.</param>
    /// <returns>True when it can.</returns>
    public bool Vulnerable(int point) => vulnerable(point);

    /// <summary>Damages a weak point.</summary>
    /// <param name="point">Its index.</param>
    /// <param name="damage">The damage.</param>
    /// <param name="world">Server world time.</param>
    public void Hurt(int point, double damage, double world) => hurt(point, damage, world);
}

/// <summary>One weak point of a group.</summary>
/// <param name="Group">The group.</param>
/// <param name="Point">Its index there.</param>
internal readonly record struct LevelWeakPoint(WeakPointGroup Group, int Point)
{
    /// <summary>Its placed bodies.</summary>
    public IReadOnlyList<int> Bodies => Group.Bodies(Point);

    /// <summary>Damages it.</summary>
    /// <param name="damage">The damage.</param>
    /// <param name="world">Server world time.</param>
    public void Hurt(double damage, double world) => Group.Hurt(Point, damage, world);
}
