using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the enemy group tables of the asset registry (<c>UEnemyGroupTable</c>). A table's groups are those of its group
/// lists, then those it lists by round difficulty. Members a block does not store have the values of the script defaults.
/// </summary>
internal static class EnemyTableReader
{
    private const string TableClass = "/Script/Angelscript.EnemyGroupTable";

    /// <summary>A group's weight when its block stores none (the group struct's default).</summary>
    private const double DefaultWeight = 1;

    /// <summary>Every table, ordered by name (ordinal).</summary>
    /// <exception cref="InvalidDataException">A table does not decode, or two share a name.</exception>
    public static ImmutableArray<EnemyTable> Read(ItemSources sources)
    {
        ImmutableArray<EnemyTable> tables =
        [
            .. sources.AssetsOf(TableClass).Select(asset => Table(asset, sources.ReadAsset(asset))).OrderBy(table => table.Name, StringComparer.Ordinal),
        ];
        return tables.Zip(tables.Skip(1)).FirstOrDefault(pair => pair.First.Name == pair.Second.Name) is ({ } repeated, _)
            ? throw new InvalidDataException($"Two enemy group tables are named {repeated.Name}")
            : tables;
    }

    /// <summary>The table <paramref name="asset"/> with the members <paramref name="values"/>.</summary>
    /// <exception cref="InvalidDataException">A member holds a value of another type.</exception>
    internal static EnemyTable Table(RegistryAsset asset, PropertyBag values)
    {
        IEnumerable<PropertyBag> lists = values.Get<object[]>("GroupList", []).Cast<PropertyBag>()
            .Concat(values.Get<KeyValuePair<object, object>[]>("GroupListByRoundDifficulty", []).Select(entry => entry.Value).Cast<PropertyBag>());
        return new EnemyTable(asset.AssetName, [.. lists.SelectMany(list => list.Get<object[]>("Groups", [])).Cast<PropertyBag>().Select(Group)]);
    }

    /// <summary>A group with the kinds of it that name an enemy type; the game spawns nothing for the others.</summary>
    private static EnemyGroup Group(PropertyBag group) => new(
        group.Get("Weight", DefaultWeight),
        [
            .. group.Get<object[]>("Kinds", []).Cast<PropertyBag>()
                .Select(kind => (Type: kind.Get("EnemyType", SoftObjectPath.Null), Min: kind.Get("MinCount", 0), Max: kind.Get("MaxCount", 0)))
                .Where(kind => !kind.Type.IsNull)
                .Select(kind => new EnemyGroupKind(kind.Type.AssetName, kind.Min, kind.Max)),
        ]);
}
