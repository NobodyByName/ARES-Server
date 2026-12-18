using Ares.Common.Maps;
using Ares.Structs.Game.Collision;

namespace Ares.Raid.World.Collision;

/// <summary>The world without its trees and shrubs, for movement that flies through foliage.</summary>
public sealed partial class CollisionWorld
{
    /// <summary>
    /// The same world without its foliage: placed bodies from a vegetation or trees folder of the game's assets, or with
    /// a tree-log surface. Buildings, rocks, props and the landscape stay. It is built on first use and shared.
    /// </summary>
    public CollisionWorld WithoutFoliage
    {
        get
        {
            if (field is { } built)
            {
                return built;
            }

            CollisionWorld world = new(this, index => !IsFoliage(Map, index));
            return Interlocked.CompareExchange(ref field, world, null) ?? world;
        }

        private set;
    }

    // A world of the placements of another one that pass a filter, sharing its landscape and mesh trees.
    private CollisionWorld(CollisionWorld source, Func<int, bool> keep)
    {
        Map = source.Map;
        _meshTrees = source._meshTrees;
        _hullTrees = source._hullTrees;
        _tiles = source._tiles;
        _tileBounds = source._tileBounds;
        _tileTree = source._tileTree;
        _placements = [.. source._placements.Where(keep)];
        _placementTree = BoundingVolumeHierarchy.Build([.. _placements.Select(index =>
            new WorldBox(Double3.From(Map.Placements[index].WorldMinimum), Double3.From(Map.Placements[index].WorldMaximum)))]);
        WithoutFoliage = this;
        Air = source.Air;
        Blockers = source.Blockers;
    }

    private static bool IsFoliage(MapCollision map, int index)
    {
        BodyPlacement placement = map.Placements[index];
        if (placement.Surface == PhysicalSurfaceType.TreeLog)
        {
            return true;
        }

        string name = map.Bodies[placement.BodyIndex].Name;
        return name.Contains("/Vegetation/", StringComparison.OrdinalIgnoreCase) || name.Contains("/Trees/", StringComparison.OrdinalIgnoreCase);
    }
}
