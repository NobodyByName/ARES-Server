using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the root nodes a level's activity areas (<c>AActivityArea</c>) name. An area's whole tree is in the area's own
/// level, which can be the persistent level or a generated cell.
/// </summary>
internal sealed class ActivityAreaReader
{
    private const string AreaClass = "AActivityArea";
    private const string RootMember = "Activities";

    // Names of an export's chain down to its activity area: the world, its level and the area.
    private const int AreaDepth = 3;

    private static readonly PackageObjectIndex s_area = PackageObjectIndex.FromScriptPath("/Script/Angelscript.ActivityArea");

    private readonly StructSchema _area;

    /// <summary>A reader with the member chains of <paramref name="layouts"/>.</summary>
    /// <exception cref="InvalidDataException">The area class changed.</exception>
    public ActivityAreaReader(ScriptLayouts layouts)
    {
        ScriptMemberChain.ExpectReflected(layouts, AreaClass, "Root", "GameplayTags", RootMember);
        _area = layouts.Schemas().Of(AreaClass);
    }

    /// <summary>A node's object path below its area (world, level, area, then nodes): nodes can be the objects of other nodes, whose names repeat.</summary>
    public static string NameInArea(CookedPackage level, ZenExport export) => string.Join('.', ExportChains.Chain(level, export).Skip(AreaDepth));

    /// <summary>The export index of the root node of each area of <paramref name="level"/> that has one, in export order of the areas.</summary>
    /// <exception cref="InvalidDataException">An area does not decode.</exception>
    public IEnumerable<int> Roots(CookedPackage level) => level.Exports
        .Where(export => export.Class == s_area)
        .Select(area => SchemaPrefix.Read(level, area, _area, [RootMember]).Get(RootMember, default(ObjectReference)))
        .Where(root => !root.IsNull)
        .Select(root => root.Value - 1);
}
