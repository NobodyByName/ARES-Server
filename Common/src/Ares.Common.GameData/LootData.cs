using System.Collections.Immutable;
using Ares.Structs.Game.Loot;

namespace Ares.Common.GameData;

/// <summary>The loot definitions: container types and classes, value and skill loot tables, and the items breaches give.</summary>
public sealed class LootData
{
    private readonly Dictionary<string, LootContainerType> _typesByTag;
    private readonly Dictionary<string, LootContainerClass> _classesByPath;
    private readonly Dictionary<string, StaticValueLootTable> _valueTablesByName;
    private readonly Dictionary<string, BreachItemList> _breachItemListsByName;

    internal LootData(GameDataContent content)
    {
        ContainerTypes = content.LootContainerTypes;
        _typesByTag = GameDataIndex.Unique(ContainerTypes.Select(type => (type.Tag, type)), "loot container type", StringComparer.OrdinalIgnoreCase);
        ContainerClasses = content.LootContainerClasses;
        _classesByPath = GameDataIndex.Unique(ContainerClasses.Select(type => (type.Container.Class, type)), "loot container class", StringComparer.Ordinal);
        StaticValueTables = content.StaticValueLootTables;
        _valueTablesByName = StaticValueTables.GroupBy(table => table.Name, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() == 1)
            .ToDictionary(group => group.Key, group => group.Single(), StringComparer.OrdinalIgnoreCase);
        SkillTables = content.SkillLootTables;
        BreachItemLists = content.BreachItemLists;
        _breachItemListsByName = GameDataIndex.Unique(BreachItemLists.Select(list => (list.Name, list)), "breach item list", StringComparer.Ordinal);
    }

    /// <summary>The loot container types the game registers, ordered by tag.</summary>
    public ImmutableArray<LootContainerType> ContainerTypes { get; }

    /// <summary>
    /// Every loot container class that decodes, ordered by class path, including classes a server does not serve: filter
    /// with <c>LootContainerSupport.IsSupported</c> where that matters.
    /// </summary>
    public ImmutableArray<LootContainerClass> ContainerClasses { get; }

    /// <summary>The value loot tables, ordered by package.</summary>
    public ImmutableArray<StaticValueLootTable> StaticValueTables { get; }

    /// <summary>The skill loot tables, ordered by package.</summary>
    public ImmutableArray<SkillLootTable> SkillTables { get; }

    /// <summary>The lists of the items breaches give, ordered by package.</summary>
    public ImmutableArray<BreachItemList> BreachItemLists { get; }

    /// <summary>The container type of a socket tag (compared like the game compares tag names: ignoring case), or null.</summary>
    public LootContainerType? FindContainerType(string tag) => _typesByTag.GetValueOrDefault(tag);

    /// <summary>
    /// The container class with this class path, or null when it does not decode. It also finds classes a server does not
    /// serve (see <see cref="ContainerClasses"/>).
    /// </summary>
    public LootContainerClass? FindContainerClass(string classPath) => _classesByPath.GetValueOrDefault(classPath);

    /// <summary>
    /// The value loot table with an asset name, ignoring case; null when no table or more than one table (in different
    /// folders) has it.
    /// </summary>
    /// <param name="name">Asset name, such as <c>StaticValueLootTable_ElectricalAll</c>.</param>
    public StaticValueLootTable? FindStaticValueTable(string name) => _valueTablesByName.GetValueOrDefault(name);

    /// <summary>The breach item list with an asset name (<see cref="LootContainerClass.BreachItems"/>), or null when the game ships none.</summary>
    /// <param name="name">Asset name.</param>
    public BreachItemList? FindBreachItemList(string name) => _breachItemListsByName.GetValueOrDefault(name);
}
