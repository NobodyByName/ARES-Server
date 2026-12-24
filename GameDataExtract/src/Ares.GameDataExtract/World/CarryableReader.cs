using System.Collections.Immutable;
using Ares.Common.Maps;
using Ares.GameDataExtract.Bodies;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the classes of objects raiders carry in their hands (<see cref="CarryableDefinition"/>): every Blueprint below
/// <c>ACarryableBase</c>, with the tags of its <see cref="Carryables.CarryComponent"/> and the outline of its mesh.
/// </summary>
internal sealed class CarryableReader
{
    private const string TagsMember = "Tags";
    private const string ClassSuffix = "_C";

    // The registry's name for a Blueprint's first script class.
    private const string ScriptParentTag = "NativeParentClass";
    private const string BaseName = "CarryableBase";

    private readonly ItemSources _sources;
    private readonly CarryableClasses _classes;
    private readonly ArcBlueprints _blueprints;
    private readonly ComponentReader _components;
    private readonly BodyLibrary _bodies;

    /// <summary>A reader over the game's assets.</summary>
    /// <param name="sources">The assets.</param>
    public CarryableReader(ItemSources sources)
    {
        _sources = sources;
        _classes = new CarryableClasses(sources.Packages, sources.Layouts);
        _blueprints = new ArcBlueprints(sources);
        _components = new ComponentReader(sources.Packages);
        _bodies = new BodyLibrary(sources.Packages, CollisionTraceFlag.UseDefault);
    }

    /// <summary>Reads the classes, by path.</summary>
    /// <returns>The classes.</returns>
    /// <exception cref="InvalidDataException">There are none, or one does not decode.</exception>
    public ImmutableArray<CarryableDefinition> Read()
    {
        ImmutableArray<CarryableDefinition> carryables =
        [
            .. _sources.Registry.Assets.Where(MayBeCarried).Select(asset => $"{asset.ObjectPath}{(asset.AssetName.EndsWith(ClassSuffix, StringComparison.Ordinal) ? "" : ClassSuffix)}")
                .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)
                .Where(_classes.Contains).Select(Read),
        ];
        return carryables.IsEmpty ? throw new InvalidDataException($"No Blueprint derives from {CarryableClasses.BaseClass}") : carryables;
    }

    // Scripts between the Blueprint and the base have the base's word in their name too.
    private bool MayBeCarried(RegistryAsset asset) => _sources.Registry.Tags(asset).TryGetValue(ScriptParentTag, out string? parent)
        && ScriptName(parent) is { } name && (name == BaseName || _sources.Derives($"A{name}", CarryableClasses.BaseClass));

    private static string? ScriptName(string parent)
    {
        string path = parent.Trim('\'', '"');
        int dot = path.LastIndexOf('.');
        return dot < 0 ? null : path[(dot + 1)..].TrimEnd('\'', '"');
    }

    private CarryableDefinition Read(string path)
    {
        ExportRef type = _blueprints.Export(path);
        ExportRef carry = _blueprints.Component(type, Carryables.CarryComponent) ?? throw new InvalidDataException($"{path} has no {Carryables.CarryComponent}");
        ExportRef mesh = _blueprints.Component(type, Carryables.Mesh) ?? throw new InvalidDataException($"{path} has no {Carryables.Mesh}");
        ImmutableArray<string> tags = [.. _sources.Defaults.Resolve(carry).Get<string[]>(TagsMember, [])];
        CollisionBody? body = _components.StaticMesh(mesh.Package, mesh.Export) is { } shown ? _bodies.GetMeshBody(shown.Path).Body : null;
        Vector3D scale = ScenePart.Read(mesh.Package, mesh.Export, StaticMeshComponentMembers.ScenePart, NativeTail.StaticMesh).Scale ?? Vector3D.One;
        return new CarryableDefinition(path, tags, body is null ? null : PickupBodyReader.Of(path[(path.LastIndexOf('.') + 1)..], body, scale));
    }
}
