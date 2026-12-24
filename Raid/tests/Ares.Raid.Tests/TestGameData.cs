using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Loot;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests;

/// <summary>
/// The real-data tier of the Raid tests: the game data in <see cref="RealGameData.DirectoryVariable"/>, with the raid rules
/// built from it once per test run. Every accessor skips the calling test when no directory is configured, so a test
/// that touches the Dam's data is a real-data test; read it from test bodies or constructors, never from static fields.
/// </summary>
internal static class TestGameData
{
    private static readonly Lazy<RaidGameData> s_raid = new(() => new RaidGameData(RealGameData.Data, RealGameData.Dam, ShippedContent.Value), LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>The loaded game data.</summary>
    public static GameDataSet Data => RealGameData.Require();

    /// <summary>The raid rules built from <see cref="Data"/>, shared by the tests.</summary>
    public static RaidGameData Raid
    {
        get
        {
            _ = RealGameData.Require();
            return s_raid.Value;
        }
    }

    /// <summary>What the raids build an ARC from.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its profile and its own game data.</returns>
    public static ArcBuild Arc(ArcClass arc) => Raid.ArcBuilds[arc];

    /// <summary>The loadout structure of the default ARES content.</summary>
    public static LoadoutContent Loadout => ShippedContent.Value.Loadout;

    /// <summary>The rubber duck, the plain item the tests carry.</summary>
    public static ItemDefinition RubberDuck => Data.Items.ByTechnicalName[ItemTechnicalNames.RubberDuck];

    /// <summary>The Dam's data.</summary>
    public static MapData Dam => Data.Map(GameNames.Maps.Dam);

    /// <summary>The raid's item rules.</summary>
    public static RaidItems Items => Raid.Items;

    /// <summary>The loot definitions.</summary>
    public static LootData Loot => Data.Loot;

    /// <summary>The candidate container classes of a Dam socket.</summary>
    /// <param name="socket">The socket.</param>
    /// <returns>The classes, or none when no container type has the socket's tag.</returns>
    public static IReadOnlyList<ArchetypeClass> Candidates(LootSocket socket) => LootSocketClasses.Candidates(Loot, socket, Dam.LootSocketMeshes);

    /// <summary>The candidate container classes of a Dam socket that the server can serve.</summary>
    /// <param name="socket">The socket.</param>
    /// <returns>The classes.</returns>
    public static IReadOnlyList<ArchetypeClass> Supported(LootSocket socket) =>
        [.. Candidates(socket).Where(candidate => LootSocketClasses.Served(Loot, candidate.Class) is not null)];

    /// <summary>The Dam's loot placement limiters with the shipped spawn settings' defaults for what they leave unset.</summary>
    public static IReadOnlyList<LootLimiter> DamLimiters => [.. Dam.LootLimiters.Select(Raid.LootSpawn.LimiterDefaults.Apply)];

    /// <summary>The most containers per group of a container tag's type, with the shipped spawn settings' default.</summary>
    /// <param name="tag">The container tag.</param>
    /// <returns>The group cap.</returns>
    public static int GroupCap(string tag) => Loot.FindContainerType(tag)!.MaxPerGroup ?? Raid.LootSpawn.MaxPerGroup;

    /// <summary>The graph state tag bits.</summary>
    public static GraphTagBits Tags => Data.Names.GraphTags;

    /// <summary>The graph state flag groups.</summary>
    public static GraphStateFlags Flags => Data.Names.GraphFlags;

    /// <summary>What the Dam's elevators share.</summary>
    public static ExtractionPointModel Elevator => Dam.ExtractionModels[ExtractionPointKind.Elevator];

    /// <summary>Seconds from a press on an elevator's call button to its arrival (<see cref="ExtractionCall.EndsAt"/>).</summary>
    public static double CallSeconds => new ExtractionCall(CallButton, 0, 0).EndsAt(Elevator);

    /// <summary>An elevator's call button, as an index in its buttons.</summary>
    public static int CallButton { get; } = ExtractionClasses.Of(ExtractionPointKind.Elevator).Buttons.ToList().FindIndex(button => button.Role == ExtractionButtonRole.Summon);

    /// <summary>Extraction points of one kind with made-up places, named by the kind and their index.</summary>
    /// <param name="model">What they share.</param>
    /// <param name="count">How many.</param>
    /// <returns>The extraction points.</returns>
    public static IReadOnlyList<ExtractionPoint> ExtractionPoints(ExtractionPointModel model, int count)
    {
        ulong stride = (ulong)model.Buttons.Length + 1;
        return [.. Enumerable.Range(0, count).Select(index => new ExtractionPoint(index, 1 + (2 * stride * (ulong)index),
            [.. model.Buttons.Select((_, button) => 3 + (2 * ((stride * (ulong)index) + (ulong)button)))], [.. model.Buttons.Select(_ => 0UL)],
            new ExtractionPointPlacement(model.Kind, Dam.MapPackage, $"{model.Kind}_{index}", "", "", "", "", default, default), model))];
    }

    /// <summary>The menu asset id of a catalogue item, for theory data that names items by their technical name.</summary>
    /// <param name="technicalName">The item's technical name, or null.</param>
    /// <returns>Its asset id, or null for null.</returns>
    public static long? AssetId(string? technicalName) => technicalName is null ? null : Data.Items.ByTechnicalName[technicalName].AssetId;

    /// <summary>The bit mask of a graph state tag in its tag word, for theory data that names tags.</summary>
    /// <param name="tag">The tag name (<see cref="Structs.Game.GameNames.GraphTags"/>), or null for none.</param>
    /// <returns>The mask, or 0 for null.</returns>
    public static ulong TagMask(string? tag) => tag is null ? 0 : Data.Movement.FindGraphTag(tag)!.Value.Mask;
}
