using System.Collections.Immutable;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads the runtime data layers of a World Partition map from its persistent level: the data layer instances of the
/// world data layers actor (<see cref="DataLayerInstanceMembers"/>).
/// </summary>
internal static class DataLayerReader
{
    private static readonly PackageObjectIndex s_instance = PackageObjectIndex.FromScriptPath(DataLayerInstanceMembers.ClassPath);

    /// <summary>The data layers of <paramref name="level"/>, ordered by name (ordinal).</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="level">The map's persistent level package.</param>
    /// <exception cref="InvalidDataException">A layer does not decode, names no asset or has a parent.</exception>
    public static ImmutableArray<DataLayer> Read(PackageCache packages, CookedPackage level)
    {
        return
        [
            .. level.Exports.Where(export => export.Class == s_instance)
                .Select(export => ReadLayer(packages, level, export))
                .OrderBy(layer => layer.Name, StringComparer.Ordinal),
        ];
    }

    private static DataLayer ReadLayer(PackageCache packages, CookedPackage level, ZenExport export)
    {
        UnversionedHeader header = UnversionedHeader.Read(level.Data, CookedPackage.StartOf(export));
        if (header.Members.FirstOrDefault(member => member.Index is not (DataLayerInstanceMembers.Asset or DataLayerInstanceMembers.InitialRuntimeState
                or DataLayerInstanceMembers.Unknown4)) is { Index: not 0 } unknown)
        {
            throw new InvalidDataException($"{level.Header.ExportPath(export.Index)}: data layer member {unknown.Index} is not known");
        }

        if (!header.IsNonZero(DataLayerInstanceMembers.Asset)
            || packages.Reference(level, level.ReadInt32(header.ValuesOffset)) is not { } asset)
        {
            throw new InvalidDataException($"{level.Header.ExportPath(export.Index)}: the data layer names no asset");
        }

        DataLayerRuntimeState state = header.IsNonZero(DataLayerInstanceMembers.InitialRuntimeState)
            ? (DataLayerRuntimeState)level.ReadByte(header.ValuesOffset + sizeof(int))
            : DataLayerRuntimeState.Unloaded;
        return Enum.IsDefined(state)
            ? new DataLayer(export.Name, asset.Path, state)
            : throw new InvalidDataException($"{level.Header.ExportPath(export.Index)}: unknown data layer state {(int)state}");
    }
}
