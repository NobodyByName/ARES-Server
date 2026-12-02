using Ares.GameDataExtract.Archives;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Properties;

/// <summary>
/// Resolves localized texts (<see cref="TextValue"/>) to their source strings, the game's English text: a string-table
/// entry to the source string the cooked string table (<c>UStringTable</c>) holds for its key, any other text to the source
/// string it stores. Each table is read once, on first use.
/// </summary>
internal sealed class StringTables
{
    /// <summary>Script path of the string table class.</summary>
    private const string StringTableClass = "/Script/Engine.StringTable";

    private const int MaxEntries = 1 << 20;
    private const int GuidSize = 16;

    // A string table stores no properties of its own: an empty block precedes the table.
    private static readonly StructSchema s_stringTable = new("StringTable", []);

    private readonly PackageCache _packages;
    private readonly Dictionary<string, IReadOnlyDictionary<string, string>> _tables = new(StringComparer.Ordinal);

    /// <summary>Tables read from <paramref name="packages"/>.</summary>
    public StringTables(PackageCache packages) => _packages = packages;

    /// <summary>The source string of <paramref name="text"/>, or null when it is empty.</summary>
    /// <exception cref="InvalidDataException">The text names a string table that is missing or does not decode, or a key the table lacks.</exception>
    public string? Text(TextValue text)
    {
        string source = text.History == TextHistory.StringTableEntry
            ? Entries(text.Namespace).GetValueOrDefault(text.Key) ?? throw new InvalidDataException($"The string table {text.Namespace} has no entry {text.Key}")
            : text.Source;
        return source.Length > 0 ? source : null;
    }

    /// <summary>
    /// The entries (key → source string) of string table export <paramref name="export"/> of <paramref name="package"/>:
    /// after its empty property block, the object guid flag (and guid), the table namespace, then the entry count and each
    /// entry's key and source string. Per-entry metadata follows and is not read.
    /// </summary>
    /// <exception cref="InvalidDataException">The export does not decode as a string table.</exception>
    private static Dictionary<string, string> Read(CookedPackage package, ZenExport export)
    {
        PropertyReader.Read(package, CookedPackage.StartOf(export), s_stringTable, out int end);
        ByteReader reader = new(package.Data.AsSpan(0, CookedPackage.EndOf(export)), end);
        if (reader.ReadUInt32() != 0)
        {
            reader.Skip(GuidSize);
        }

        reader.ReadString();
        int count = reader.ReadCount(MaxEntries);
        Dictionary<string, string> entries = new(count, StringComparer.Ordinal);
        for (int index = 0; index < count; index++)
        {
            string key = reader.ReadString();
            if (!entries.TryAdd(key, reader.ReadString()))
            {
                throw new InvalidDataException($"{package.Name}: the string table lists {key} twice");
            }
        }

        return entries;
    }

    // The table with id tableId, its object path (for example /Game/UI/ST_Items.ST_Items).
    private IReadOnlyDictionary<string, string> Entries(string tableId)
    {
        if (_tables.TryGetValue(tableId, out IReadOnlyDictionary<string, string>? cached))
        {
            return cached;
        }

        int dot = tableId.LastIndexOf('.');
        string packageName = dot < 0 ? tableId : tableId[..dot];
        string tableName = dot < 0 ? tableId[(tableId.LastIndexOf('/') + 1)..] : tableId[(dot + 1)..];
        CookedPackage package = _packages.Load(packageName) ?? throw new InvalidDataException($"The string table {tableId} is not in the game archives");
        ZenExport export = package.Exports.SingleOrDefault(candidate => candidate.Name == tableName && candidate.Class.Kind == PackageObjectKind.ScriptImport
            && _packages.ScriptPath(candidate.Class) == StringTableClass) ?? throw new InvalidDataException($"{packageName} has no string table {tableName}");
        IReadOnlyDictionary<string, string> entries = Read(package, export);
        _tables[tableId] = entries;
        return entries;
    }
}
