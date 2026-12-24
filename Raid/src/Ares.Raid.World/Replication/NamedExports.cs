using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Replication;

/// <summary>
/// Collects the objects a family names to clients by their paths, such as class defaults and animation sets. Each gets a static
/// id in the order they are added, after that of its package. Clients load what they do not have yet.
/// </summary>
/// <param name="firstGuid">First id of the family's range.</param>
internal sealed class NamedExports(ulong firstGuid)
{
    private readonly List<StaticObjectExport> _records = [];
    private readonly Dictionary<string, ulong> _guids = new(StringComparer.Ordinal);

    /// <summary>Names an object, once however often it is added.</summary>
    /// <param name="path">Its path: the package, a dot and the object's name.</param>
    /// <returns>Its id.</returns>
    public ulong Add(string path)
    {
        if (_guids.TryGetValue(path, out ulong existing))
        {
            return existing;
        }

        int dot = path.LastIndexOf('.');
        return _guids[path] = Record(Record(0, path[..dot]), path[(dot + 1)..]);
    }

    /// <summary>Names the asset of a package, which has the package's own name.</summary>
    /// <param name="package">Path of the package.</param>
    /// <returns>The asset's id.</returns>
    public ulong AddAsset(string package) => Add($"{package}.{package[(package.LastIndexOf('/') + 1)..]}");

    /// <summary>Names the class default of a class, from which its actors are spawned.</summary>
    /// <param name="type">Path of the class.</param>
    /// <returns>The id of the class default.</returns>
    public ulong AddClassDefault(string type) => Add(type.Insert(type.LastIndexOf('.') + 1, "Default__"));

    /// <summary>The exports of everything added so far.</summary>
    /// <returns>The exports.</returns>
    public ObjectExports Build() => new(_records);

    private ulong Record(ulong outer, string name)
    {
        ulong guid = firstGuid + (2 * (ulong)_records.Count);
        _records.Add(new StaticObjectExport(guid, outer, name, 0, false));
        return guid;
    }
}
