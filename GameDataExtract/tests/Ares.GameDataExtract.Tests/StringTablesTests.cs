using System.Text;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;

namespace Ares.GameDataExtract.Tests;

/// <summary>How localized texts resolve against cooked string tables.</summary>
public sealed class StringTablesTests
{
    private const string PackagePath = "/Game/Localization/ST_Skins";
    private const string TableId = PackagePath + ".ST_Skins";
    private const string StringTableClass = "/Script/Engine.StringTable";

    [Fact]
    public void A_table_entry_resolves_to_its_source_string_and_other_texts_to_their_own()
    {
        StringTables tables = Tables(Table(("ID_OUTFIT_BANDIT", PropertyBlocks.String("Nessuno")), ("ID_OUTFIT_ACCENT", Utf16("Señora")), ("ID_EMPTY", PropertyBlocks.String(""))));

        Assert.Equal("Nessuno", tables.Text(new TextValue(TextHistory.StringTableEntry, TableId, "ID_OUTFIT_BANDIT", "")));
        Assert.Equal("Señora", tables.Text(new TextValue(TextHistory.StringTableEntry, TableId, "ID_OUTFIT_ACCENT", "")));
        Assert.Null(tables.Text(new TextValue(TextHistory.StringTableEntry, TableId, "ID_EMPTY", "")));
        Assert.Equal("Literal", tables.Text(new TextValue(TextHistory.Base, "ns", "key", "Literal")));
        Assert.Null(tables.Text(TextValue.Empty));
    }

    [Fact]
    public void Missing_tables_keys_and_duplicate_keys_are_refused()
    {
        StringTables tables = Tables(Table(("ID_A", PropertyBlocks.String("A"))));

        Assert.Throws<InvalidDataException>(() => tables.Text(new TextValue(TextHistory.StringTableEntry, TableId, "ID_B", "")));
        Assert.Throws<InvalidDataException>(() => tables.Text(new TextValue(TextHistory.StringTableEntry, "/Game/Localization/ST_Other.ST_Other", "ID_A", "")));
        StringTables duplicated = Tables(Table(("ID_A", PropertyBlocks.String("A")), ("ID_A", PropertyBlocks.String("B"))));
        Assert.Throws<InvalidDataException>(() => duplicated.Text(new TextValue(TextHistory.StringTableEntry, TableId, "ID_A", "")));
    }

    private static StringTables Tables(CookedPackage package) =>
        new(new PackageCache(path => path == PackagePath ? package : null, index => index == PackageObjectIndex.FromScriptPath(StringTableClass) ? StringTableClass : null));

    // A string table export: an empty property block, no object guid, the namespace, the entries, then one entry's metadata.
    private static CookedPackage Table(params (string Key, byte[] Source)[] entries)
    {
        byte[] payload =
        [
            .. PropertyBlocks.Header(),
            .. BitConverter.GetBytes(0),
            .. PropertyBlocks.String("ST_Skins"),
            .. BitConverter.GetBytes(entries.Length),
            .. entries.SelectMany(entry => (byte[])[.. PropertyBlocks.String(entry.Key), .. entry.Source]),
            .. BitConverter.GetBytes(1),
            .. PropertyBlocks.String(entries[0].Key),
            .. BitConverter.GetBytes(0),
        ];
        return CookedPackage.Parse(SyntheticArchives.Package(PackagePath,
            [("ST_Skins", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(StringTableClass), 0, payload)]));
    }

    // A length-prefixed UTF-16 string with its terminating zero (a negative length counts code units).
    private static byte[] Utf16(string text) => [.. BitConverter.GetBytes(-(text.Length + 1)), .. Encoding.Unicode.GetBytes(text + "\0")];
}
