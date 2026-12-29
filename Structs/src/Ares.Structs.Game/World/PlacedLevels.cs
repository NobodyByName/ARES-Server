using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.World;

/// <summary>
/// Another level a map's persistent level places as a whole (<c>ALevelInstance</c>). Every client loads it by itself, under
/// a package name of its own that ends with the instance's id; only the file it reports is this package.
/// </summary>
/// <param name="Package">The level's package.</param>
/// <param name="WorldName">Name of the world in it, which the persistent level and its actors are in.</param>
public sealed record PlacedLevel(string Package, string WorldName);

/// <summary>Members of the actor that places a level (<c>ALevelInstance</c>), which come before those of <c>AActor</c>.</summary>
public static class LevelInstanceMembers
{
    /// <summary>Script path of the class.</summary>
    public const string ClassPath = "/Script/Engine.LevelInstance";

    /// <summary><c>LevelInstanceComponent</c>: the root component, whose place is the level's.</summary>
    public const string LevelInstanceComponent = "LevelInstanceComponent";

    /// <summary><c>CookedWorldAsset</c>: the world the actor places.</summary>
    public const string CookedWorldAsset = "CookedWorldAsset";

    /// <summary>The class's chain up to <see cref="CookedWorldAsset"/>.</summary>
    public static StructSchema Schema { get; } = new("LevelInstance",
    [
        new PropertyField(LevelInstanceComponent, PropertyType.Object),
        new PropertyField(CookedWorldAsset, PropertyType.SoftObject),
    ]);
}
