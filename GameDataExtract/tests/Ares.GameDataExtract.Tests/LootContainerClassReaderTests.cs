using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Collision;
using B = Ares.Structs.Game.Loot.LootContainerBlueprintMembers;

namespace Ares.GameDataExtract.Tests;

/// <summary>The interactions a container class lists, read from made-up container Blueprints.</summary>
public sealed class LootContainerClassReaderTests
{
    private const string Child = "/Game/Synthetic/BP_SalvageContainer_Child";
    private const string GeneratedClass = "/Script/Engine.BlueprintGeneratedClass";
    private const string SearchContainer = "DA_InteractQuest_SearchContainer";
    private const string LootCars = "DA_InteractQuest_LootCars";
    private const string SearchNature = "DA_InteractQuest_SearchNature";
    private const ulong ClassHash = 1;

    // Exports of a synthetic container Blueprint: the class, its class default, then the component templates.
    private const int ClassDefaultExport = 1;
    private const int MeshExport = 2;

    private static readonly string s_scriptActor = ScriptLayouts.ScriptPackage + B.ScriptActor[1..];

    [Fact]
    public void A_class_lists_the_interactions_its_quest_component_stores_in_order()
    {
        LootContainerClassReader reader = Reader(Blueprint(B.BaseBlueprint, null, [SearchContainer, LootCars]), Blueprint(Child, B.BaseBlueprint, [SearchNature]));

        Assert.Equal([SearchContainer, LootCars], reader.Read(ClassPath(B.BaseBlueprint)).Interactions);
        Assert.Equal([SearchNature], reader.Read(ClassPath(Child)).Interactions);
    }

    [Fact]
    public void A_class_that_stores_no_interactions_inherits_its_parent_Blueprints()
    {
        LootContainerClassReader reader = Reader(Blueprint(B.BaseBlueprint, null, [SearchContainer, LootCars]), Blueprint(Child, B.BaseBlueprint, null));

        Assert.Equal([SearchContainer, LootCars], reader.Read(ClassPath(Child)).Interactions);
    }

    private static LootContainerClassReader Reader(params CookedPackage[] packages)
    {
        ScriptLayouts layouts = SyntheticLootScripts.Layouts();
        Dictionary<PackageObjectIndex, string> scripts = new[]
        {
            s_scriptActor, GeneratedClass, B.InteractionClassPath, B.ItemContainerClassPath, B.QuestClassPath, StaticMeshComponentMembers.ClassPath,
        }.ToDictionary(PackageObjectIndex.FromScriptPath);
        return new LootContainerClassReader(
            new PackageCache(path => packages.SingleOrDefault(package => package.Name == path), scripts.GetValueOrDefault),
            layouts,
            layouts.Schemas(new Dictionary<string, StructSchema>(StringComparer.Ordinal)));
    }

    private static string ClassPath(string package) => $"{package}.{Leaf(package)}_C";

    private static string Leaf(string package) => package[(package.LastIndexOf('/') + 1)..];

    /// <summary>
    /// A container Blueprint below <paramref name="parent"/> (the script actor when <see langword="null"/>), whose quest
    /// component stores <paramref name="interactions"/> (nothing when <see langword="null"/>).
    /// </summary>
    private static CookedPackage Blueprint(string path, string? parent, string[]? interactions)
    {
        string[] quests = [.. (interactions ?? []).Select(name => $"/Game/Synthetic/{name}")];
        PackageObjectIndex super = parent is null ? PackageObjectIndex.FromScriptPath(s_scriptActor) : Import(quests.Length);
        PackageObjectIndex classDefault = PackageObjectIndex.FromExport(ClassDefaultExport);

        // The interaction is attached to the root: member 7 on are the scene component's.
        byte[] interaction = parent is null
            ? [.. PropertyBlocks.Header(7 + SceneComponentMembers.AttachParent), .. BitConverter.GetBytes(MeshExport + 1), .. new byte[B.ScriptComponentTrailer]]
            : Empty();
        byte[] quest = interactions is null
            ? Empty()
            :
            [
                .. PropertyBlocks.Header(1), .. BitConverter.GetBytes(quests.Length), .. Enumerable.Range(0, quests.Length).SelectMany(i => BitConverter.GetBytes(-(i + 2))),
                .. new byte[B.ScriptComponentTrailer],
            ];
        byte[] blueprintClass = [.. PropertyBlocks.Header(), 0, 0, 0, 0, .. BitConverter.GetBytes(-1), .. new byte[16]];
        return CookedPackage.Parse(SyntheticArchives.Package(path,
            [
                ($"{Leaf(path)}_C", PackageObjectIndex.Null, PackageObjectIndex.FromScriptPath(GeneratedClass), ClassHash, blueprintClass),
                ($"Default__{Leaf(path)}_C", PackageObjectIndex.Null, PackageObjectIndex.FromExport(0), 0, [.. PropertyBlocks.Header(), 0, 0, 0, 0]),
                (B.RootComponent, classDefault, PackageObjectIndex.FromScriptPath(StaticMeshComponentMembers.ClassPath), 0, []),
                (B.SocketMeshComponent, classDefault, PackageObjectIndex.FromScriptPath(StaticMeshComponentMembers.ClassPath), 0, []),
                (B.InteractionComponent, classDefault, PackageObjectIndex.FromScriptPath(B.InteractionClassPath), 0, interaction),
                (B.ItemContainerComponent, classDefault, PackageObjectIndex.FromScriptPath(B.ItemContainerClassPath), 0, Empty()),
                (B.QuestComponent, classDefault, PackageObjectIndex.FromScriptPath(B.QuestClassPath), 0, quest),
            ],
            importedPackages: [.. quests, .. parent is null ? Array.Empty<string>() : [parent]],
            importedHashes: [ClassHash],
            imports: [super, .. Enumerable.Range(0, quests.Length).Select(Import)],
            supers: new Dictionary<int, PackageObjectIndex> { [0] = super }));
    }

    /// <summary>A component template that stores no member.</summary>
    private static byte[] Empty() => [.. PropertyBlocks.Header(), .. new byte[B.ScriptComponentTrailer]];

    /// <summary>The first public export hash of imported package <paramref name="package"/>.</summary>
    private static PackageObjectIndex Import(int package) => new(((ulong)PackageObjectKind.PackageImport << 62) | ((ulong)package << 32));
}
