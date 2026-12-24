using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;

namespace Ares.GameDataExtract.World;

/// <summary>Tells which Blueprint classes are objects raiders carry: those below <see cref="BaseClass"/>.</summary>
/// <param name="packages">The game's packages.</param>
/// <param name="layouts">The script layouts.</param>
internal sealed class CarryableClasses(PackageCache packages, ScriptLayouts layouts)
{
    /// <summary>The script class of every carried object.</summary>
    public const string BaseClass = "ACarryableBase";

    private const int MaxDepth = 32;

    private readonly Dictionary<string, bool> _known = new(StringComparer.Ordinal);

    /// <summary>Whether raiders can carry an object of a class.</summary>
    /// <param name="classPath">Path of the class (<c>/Game/Package.Name_C</c>).</param>
    /// <returns>True when the class derives from <see cref="BaseClass"/>; false also for a class the game's archives do not have.</returns>
    public bool Contains(string classPath)
    {
        if (_known.TryGetValue(classPath, out bool known))
        {
            return known;
        }

        bool carried = ScriptClass(classPath) is { } name && layouts.Derives(name, BaseClass);
        _known[classPath] = carried;
        return carried;
    }

    // The first script class above a Blueprint class, or null when the chain cannot be followed to one.
    private string? ScriptClass(string classPath)
    {
        int dot = classPath.LastIndexOf('.');
        if (dot < 0 || packages.Load(classPath[..dot]) is not { } package || package.Exports.FirstOrDefault(export => export.Name == classPath[(dot + 1)..]) is not { } type)
        {
            return null;
        }

        ExportRef current = new(package, type);
        for (int depth = 0; depth < MaxDepth; depth++)
        {
            PackageObjectIndex super = current.Export.Super;
            if (super.Kind == PackageObjectKind.ScriptImport)
            {
                return packages.ScriptPath(super) is { } path ? layouts.NameOf(path, "A") : null;
            }

            if (super.Kind != PackageObjectKind.PackageImport || packages.Resolve(current.Package, super) is not { } parent)
            {
                return null;
            }

            current = parent;
        }

        return null;
    }
}
