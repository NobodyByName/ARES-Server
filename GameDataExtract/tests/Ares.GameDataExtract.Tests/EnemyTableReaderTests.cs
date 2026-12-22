using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>What ARC spawners spawn, and what an ARC takes of the spawn budget.</summary>
public sealed class EnemyTableReaderTests
{
    private const string Pawn = "/Script/Angelscript.PioneerConstructablePawn";
    private const string GeneratedClass = "/Script/Engine.BlueprintGeneratedClass";

    private static readonly RegistryAsset s_asset = new("/Game/Tables", "/Game/Tables/EGT_Test", "EGT_Test", "/Script/Angelscript.EnemyGroupTable", 0, 0);

    [Fact]
    public void A_table_pools_the_groups_of_its_lists_and_round_difficulties()
    {
        PropertyBag patrol = Bag(("Weight", 2.5), ("Kinds", new object[] { Kind("DA_Wasp", ("MinCount", 1), ("MaxCount", 3)), Kind("DA_Hornet", ("MaxCount", 1)) }));
        PropertyBag heavy = Bag(("Kinds", new object[] { Kind("DA_Heavy", ("MinCount", 1), ("MaxCount", 1)), Bag(("MinCount", 1), ("MaxCount", 1)) }));

        EnemyTable table = EnemyTableReader.Table(s_asset, Bag(
            ("GroupList", new object[] { Bag(("Groups", new object[] { patrol })), Bag() }),
            ("GroupListByRoundDifficulty", new[] { new KeyValuePair<object, object>("Hard", Bag(("Groups", new object[] { heavy }))) })));

        Assert.Equal("EGT_Test", table.Name);
        Assert.Equal([2.5, 1.0], table.Groups.Select(group => group.Weight));
        Assert.Equal([new EnemyGroupKind("DA_Wasp", 1, 3), new EnemyGroupKind("DA_Hornet", 0, 1)], table.Groups[0].Kinds);
        Assert.Equal([new EnemyGroupKind("DA_Heavy", 1, 1)], table.Groups[1].Kinds);
    }

    [Fact]
    public void A_table_without_groups_spawns_nothing() => Assert.Empty(EnemyTableReader.Table(s_asset, Bag()).Groups);

    [Fact]
    public void An_arc_costs_what_its_class_or_the_nearest_parent_class_sets()
    {
        CookedPackage parent = ArcClass("/Game/Parent", "Parent", PackageObjectIndex.FromScriptPath(Pawn), 16);
        CookedPackage child = ArcClass("/Game/Child", "Child", Import(0), null);
        CookedPackage own = ArcClass("/Game/Own", "Own", Import(0), 25);
        CookedPackage unset = ArcClass("/Game/Unset", "Unset", PackageObjectIndex.FromScriptPath(Pawn), null);
        Dictionary<string, CookedPackage> packages = new[] { parent, child, own, unset }.ToDictionary(package => package.Name, StringComparer.Ordinal);
        Dictionary<PackageObjectIndex, string> scripts = new[] { Pawn, GeneratedClass }.ToDictionary(PackageObjectIndex.FromScriptPath);
        ArcBlueprints blueprints = new(new ItemSources(new PackageCache(packages.GetValueOrDefault, scripts.GetValueOrDefault),
            AssetRegistry.Parse(SyntheticLootScripts.EmptyRegistry()), ScriptLayouts.Current));

        Assert.Equal([new ArcSpawnCost("/Game/Child.Child_C", 16), new ArcSpawnCost("/Game/Own.Own_C", 25)], ArcSpawnExtractor.Costs(blueprints, [Arc("Own"), Arc("Child")]));
        Assert.Throws<InvalidDataException>(() => ArcSpawnExtractor.Costs(blueprints, [Arc("Unset")]));
    }

    private static ArchetypeClass Arc(string name) => new($"/Game/{name}.{name}_C", $"/Game/{name}.Default__{name}_C");

    /// <summary>A Blueprint class of <paramref name="super"/> without members of its own, whose class default stores <paramref name="cost"/>, if any.</summary>
    private static CookedPackage ArcClass(string path, string name, PackageObjectIndex super, sbyte? cost)
    {
        bool derived = super.Kind == PackageObjectKind.PackageImport;
        byte[] type = [.. PropertyBlocks.Header(), 0, 0, 0, 0, .. BitConverter.GetBytes(-1), .. new byte[8 + sizeof(ulong)]];
        byte[] defaults = cost is { } value ? [.. PropertyBlocks.Header(CostMember()), (byte)value, 0, 0, 0, 0] : [.. PropertyBlocks.Header(), 0, 0, 0, 0];
        return CookedPackage.Parse(SyntheticArchives.Package(path,
            [
                ($"{name}_C", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(GeneratedClass), 1, type),
                ($"Default__{name}_C", PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), 2, defaults),
            ],
            importedPackages: derived ? ["/Game/Parent"] : null,
            importedHashes: derived ? [1, 2] : null,
            imports: [super],
            templates: derived ? new Dictionary<int, PackageObjectIndex> { [1] = Import(1) } : null,
            supers: new Dictionary<int, PackageObjectIndex> { [0] = super }));
    }

    /// <summary>The import of the export with public export hash number <paramref name="hash"/> of the only imported package.</summary>
    private static PackageObjectIndex Import(int hash) => new(((ulong)PackageObjectKind.PackageImport << 62) | (uint)hash);

    private static int CostMember()
    {
        StructSchema schema = ScriptLayouts.Current.Schemas(ItemAssetSchemas.Natives).ForPath(Pawn)!;
        return Enumerable.Range(0, schema.ChainLength).First(index => schema.At(index).Field?.Name == "SpawnBudgetCost");
    }

    private static PropertyBag Kind(string enemyType, params (string Name, object Value)[] values) =>
        Bag([("EnemyType", new SoftObjectPath($"/Game/Enemies/{enemyType}", enemyType, "")), .. values]);

    private static PropertyBag Bag(params (string Name, object Value)[] values) =>
        new(EngineStructs.GameplayTag, values.ToDictionary(value => value.Name, value => value.Value, StringComparer.Ordinal));
}
