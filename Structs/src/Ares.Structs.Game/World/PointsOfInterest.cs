using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>
/// The loot value the map shows for a point of interest (the game's <c>EPointOfInterestEnemyThreatLevel</c>; the
/// map tooltip labels it "Loot value").
/// </summary>
public enum PointOfInterestLootValue
{
    /// <summary>No loot value is shown.</summary>
    Unknown,

    /// <summary>Low loot value.</summary>
    Low,

    /// <summary>Medium loot value.</summary>
    Medium,

    /// <summary>High loot value.</summary>
    High,
}

/// <summary>A named area of a map: a point-of-interest volume the map places.</summary>
/// <param name="Cell">Package that places the volume: a World Partition cell's, or the map's for the persistent level.</param>
/// <param name="Actor">The volume actor.</param>
/// <param name="Name">String-table key of the area's name (<c>ST_Location</c>), or null when it has none.</param>
/// <param name="Parent">The enclosing point of interest's actor, or null for a top-level area.</param>
/// <param name="LootValue">The loot value the map shows for the area.</param>
/// <param name="LootThemes">Loot categories the map lists for the area (<c>UI.ItemClassification.Theme.*</c> tags).</param>
/// <param name="Hulls">The volume's collision parts in world space; a point inside any part is inside the area.</param>
/// <param name="DynamicLootValue">
/// True when a raid can set another loot value (see <see cref="DynamicLootValueGroup"/>); <paramref name="LootValue"/> is
/// then the value of an area no active group picked.
/// </param>
public sealed record PointOfInterest(
    string Cell,
    string Actor,
    string? Name,
    string? Parent,
    PointOfInterestLootValue LootValue,
    IReadOnlyList<string> LootThemes,
    IReadOnlyList<LootVolumeHull> Hulls,
    bool DynamicLootValue = false);

/// <summary>
/// How a raid tells clients the loot values it gave the areas (<see cref="PointOfInterest.DynamicLootValue"/>): one actor lists the
/// areas' markers with their values, which the client's map then shows instead of the map's own.
/// </summary>
public static class PointOfInterestClasses
{
    /// <summary>Class of the actor (<c>ADynamicThreatLevelReplicator</c>).</summary>
    public const string LootValues = ClassPaths.DynamicThreatLevelReplicator;

    /// <summary>Name of an area's marker component.</summary>
    public const string Marker = "MapMarkerComponent";

    /// <summary>Class of an area's marker component.</summary>
    public const string MarkerClass = ClassPaths.PoiMapMarkerComponent;

    /// <summary>The loot value enum (<see cref="PointOfInterestLootValue"/>) as replication needs it.</summary>
    public static EnumDefinition LootValueEnum { get; } = new(EnumPaths.EPointOfInterestEnemyThreatLevel, 4, Enum.GetNames<PointOfInterestLootValue>());
}

/// <summary>An area a group can pick and the loot value the pick gives it.</summary>
/// <param name="Actor">The point of interest's actor (<see cref="PointOfInterest.Actor"/>).</param>
/// <param name="LootValue">The loot value the area gets for the raid.</param>
public sealed record DynamicLootValueArea(string Actor, PointOfInterestLootValue LootValue);

/// <summary>
/// A set of areas of which a raid gives a random number their loot value: between <see cref="Min"/> and
/// <see cref="Max"/> of <see cref="Areas"/>, chosen at random without repeats.
/// </summary>
/// <param name="Id">Activity node and position of the group within it.</param>
/// <param name="Path">Titles of the activity nodes from the root down to the group's node.</param>
/// <param name="Rounds">Round configurations in which the group is active (every node on the path applies to them).</param>
/// <param name="Min">Fewest areas chosen.</param>
/// <param name="Max">Most areas chosen.</param>
/// <param name="Areas">The areas to choose from, with the value each gets.</param>
/// <param name="ParentSelections">Partial choices of subnodes above the group that decide whether it is active at all.</param>
public sealed record DynamicLootValueGroup(
    string Id,
    IReadOnlyList<string> Path,
    IReadOnlyList<string> Rounds,
    int Min,
    int Max,
    IReadOnlyList<DynamicLootValueArea> Areas,
    IReadOnlyList<DynamicLootSelection> ParentSelections) : IDynamicLootActivity;
