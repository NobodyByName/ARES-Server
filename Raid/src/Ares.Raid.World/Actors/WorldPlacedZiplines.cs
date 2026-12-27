using Ares.Raid.World.Enemies.Movement;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.Raid.World.Actors;

/// <summary>What a placed zipline does now.</summary>
public enum PlacedZiplinePhase
{
    /// <summary>It stands where it was placed and raiders can ride it.</summary>
    Standing,

    /// <summary>It was removed (for example, to make room for a newer one).</summary>
    Removed,
}

/// <summary>A player-placed zipline in the raid.</summary>
/// <param name="Index">Its index among the raid's placed ziplines.</param>
/// <param name="Definition">What kind of zipline it is.</param>
/// <param name="Owner">Who placed it, as they were then.</param>
/// <param name="Start">Anchor point where the line begins, in world centimetres.</param>
/// <param name="End">Anchor point where the line ends, in world centimetres.</param>
/// <param name="Rotation">Rotation facing from <paramref name="Start"/> to <paramref name="End"/>.</param>
/// <param name="PlacedAt">Raid world time it was placed.</param>
public sealed record RaidPlacedZipline(
    int Index,
    DeployableZiplineDefinition Definition,
    RoundShooter Owner,
    Vector3D Start,
    Vector3D End,
    Rotator Rotation,
    double PlacedAt)
{
    /// <summary>What it does now.</summary>
    public PlacedZiplinePhase Phase { get; init; }

    /// <summary>Raid world time its phase began.</summary>
    public double Since { get; init; } = PlacedAt;

    /// <summary>Whether it still stands.</summary>
    public bool Stands => Phase == PlacedZiplinePhase.Standing;

    /// <summary>Whether it is gone.</summary>
    public bool Gone => Phase == PlacedZiplinePhase.Removed;

    /// <summary>Length of the cable span, in centimetres.</summary>
    public double Length => (Double3.From(End) - Double3.From(Start)).Length();

    /// <summary>The rideable line geometry, reusing the same builder as <see cref="LaunchedZiplines"/>.</summary>
    public ZiplineLine ToRideLine() => ZiplineLine.Between(Start, End, default, [], ZiplineClasses.LaunchedThresholdHome);
}

/// <summary>
/// The ziplines raiders place in a raid. Validates span length against the definition's bounds, enforces a cap by
/// removing the oldest standing line (matching <see cref="WorldMines"/>), and builds rideable <see cref="ZiplineLine"/>
/// instances matching <see cref="LaunchedZiplines"/>.
/// Used on the game loop only.
/// </summary>
/// <param name="maxCount">Most live placed ziplines allowed in the raid at once; one more removes the oldest.</param>
public sealed class WorldPlacedZiplines(int maxCount)
{
    private readonly List<RaidPlacedZipline> _lines = [];
    private readonly List<int> _live = [];

    /// <summary>Every placed zipline of the raid by index, including those that are gone.</summary>
    public IReadOnlyList<RaidPlacedZipline> All => _lines;

    /// <summary>Indices of the placed ziplines that are still standing, oldest first.</summary>
    public IReadOnlyList<int> Live => _live;

    /// <summary>Whether the span from <paramref name="start"/> to <paramref name="end"/> satisfies <paramref name="definition"/>.</summary>
    /// <param name="definition">Zipline definition.</param>
    /// <param name="start">Start anchor in world centimetres.</param>
    /// <param name="end">End anchor in world centimetres.</param>
    /// <returns>True when the span is finite and within [MinLength, MaxLength].</returns>
    public static bool IsValidSpan(DeployableZiplineDefinition definition, Vector3D start, Vector3D end)
    {
        ArgumentNullException.ThrowIfNull(definition);
        double length = (Double3.From(end) - Double3.From(start)).Length();
        return double.IsFinite(length) && length >= definition.MinLength && length <= definition.MaxLength;
    }

    /// <summary>Tries to place a zipline between two anchor points.</summary>
    /// <param name="owner">The raider placing the line.</param>
    /// <param name="definition">Zipline definition.</param>
    /// <param name="start">Start anchor in world centimetres.</param>
    /// <param name="end">End anchor in world centimetres.</param>
    /// <param name="world">Raid world time.</param>
    /// <returns>The placed zipline, or null if the span is invalid.</returns>
    public RaidPlacedZipline? TryPlace(RoundShooter owner, DeployableZiplineDefinition definition, Vector3D start, Vector3D end, double world)
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(definition);
        if (!IsValidSpan(definition, start, end))
        {
            return null;
        }

        if (_live.Count >= maxCount && _live.Count > 0)
        {
            End(_live[0], world);
        }

        Double3 way = Double3.From(end) - Double3.From(start);
        double yaw = Math.Atan2(way.Y, way.X) * (180.0 / Math.PI);
        double pitch = Math.Atan2(way.Z, Math.Sqrt((way.X * way.X) + (way.Y * way.Y))) * (180.0 / Math.PI);
        RaidPlacedZipline line = new(_lines.Count, definition, owner, start, end, new Rotator(pitch, yaw, 0), world);
        _lines.Add(line);
        _live.Add(line.Index);
        return line;
    }

    /// <summary>Removes a standing placed zipline.</summary>
    /// <param name="index">Zipline index.</param>
    /// <param name="world">Raid world time.</param>
    /// <returns>True if it was standing and is now removed.</returns>
    public bool Remove(int index, double world)
    {
        if (index < 0 || index >= _lines.Count || !_lines[index].Stands)
        {
            return false;
        }

        End(index, world);
        return true;
    }

    private void End(int index, double world)
    {
        _lines[index] = _lines[index] with { Phase = PlacedZiplinePhase.Removed, Since = world };
        _live.Remove(index);
    }
}
