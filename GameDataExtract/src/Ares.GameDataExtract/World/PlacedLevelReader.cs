using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>A level the map places as a whole.</summary>
/// <param name="Level">The level, as the tables name it.</param>
/// <param name="Place">Where the map puts it: what is at the level's origin is there.</param>
internal sealed record LevelInstance(PlacedLevel Level, Transform Place)
{
    /// <summary>The level as a cell of the base map: every raid has it.</summary>
    public MapCell Cell => new(Level.Package, []);
}

/// <summary>
/// Reads the levels a map's persistent level places with level instance actors (<see cref="LevelInstanceMembers"/>). The
/// cells of the maps place such actors too, but only a stand-in for the Frigate, which is not read.
/// </summary>
internal static class PlacedLevelReader
{
    private static readonly PackageObjectIndex s_levelInstance = PackageObjectIndex.FromScriptPath(LevelInstanceMembers.ClassPath);

    /// <summary>The levels <paramref name="persistent"/> places, ordered by package (ordinal).</summary>
    /// <exception cref="InvalidDataException">An actor does not decode, names no world or is scaled, or two place the same level.</exception>
    public static ImmutableArray<LevelInstance> Read(PackageCache packages, CookedPackage persistent)
    {
        SceneResolver scenes = new ComponentReader(packages).Scenes;
        ImmutableArray<LevelInstance> levels =
        [
            .. PlacedActors.Actors(persistent).Where(actor => actor.Class == s_levelInstance)
                .Select(actor => ReadLevel(persistent, actor, scenes))
                .OrderBy(level => level.Level.Package, StringComparer.Ordinal),
        ];

        // The tables name an actor by its level's package, which would then stand for two actors.
        return levels.GroupBy(level => level.Level.Package, StringComparer.Ordinal).FirstOrDefault(same => same.Skip(1).Any()) is { } twice
            ? throw new InvalidDataException($"{persistent.Name} places the level {twice.Key} more than once")
            : levels;
    }

    private static LevelInstance ReadLevel(CookedPackage persistent, ZenExport actor, SceneResolver scenes)
    {
        string path = persistent.Header.ExportPath(actor.Index);
        try
        {
            PropertyBag members = SchemaPrefix.Read(persistent, actor, LevelInstanceMembers.Schema, [LevelInstanceMembers.LevelInstanceComponent, LevelInstanceMembers.CookedWorldAsset]);
            SoftObjectPath world = members.Get(LevelInstanceMembers.CookedWorldAsset, SoftObjectPath.Null);
            int root = members.Get(LevelInstanceMembers.LevelInstanceComponent, new ObjectReference(0)).Value;
            if (world.IsNull || root < 1 || root > persistent.Exports.Count)
            {
                throw new InvalidDataException("The actor names no world or has no root component");
            }

            // The engine places the actors of the level without the scale of the instance.
            Transform place = scenes.WorldTransform(persistent, persistent.Exports[root - 1]);
            return place.Scale3D == new Vector3D(1, 1, 1)
                ? new LevelInstance(new PlacedLevel(world.PackageName, world.AssetName), place)
                : throw new InvalidDataException("The placed level is scaled");
        }
        catch (InvalidDataException error)
        {
            throw new InvalidDataException($"{path}: {error.Message}", error);
        }
    }
}
