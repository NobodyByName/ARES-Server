using System.Collections.Frozen;
using System.Globalization;
using System.Text.Json.Serialization;
using Ares.Common.Game.Inventory;
using Ares.Common.Game.Loot;
using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;

namespace Ares.Common.Game.Content;

/// <summary><c>arc-loot.json</c>: searching destroyed ARCs.</summary>
/// <param name="Enabled">Whether wrecks can be searched.</param>
/// <param name="OpenSeconds">Seconds from the press until the wreck opens.</param>
/// <param name="RevealDelaySeconds">Seconds from a wreck's first opening until its first item starts to reveal.</param>
/// <param name="RemoveEmptiedSeconds">The step, in seconds since the ARC's death, at which emptied wrecks go.</param>
/// <param name="Default">What an ARC without a list of its own holds.</param>
/// <param name="Arcs">What each ARC holds, by enemy type.</param>
internal sealed record ArcLootDocument(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("openSeconds")] double OpenSeconds,
    [property: JsonPropertyName("revealDelaySeconds")] double RevealDelaySeconds,
    [property: JsonPropertyName("removeEmptiedSeconds")] double RemoveEmptiedSeconds,
    [property: JsonPropertyName("default")] ArcLootListDocument Default,
    [property: JsonPropertyName("arcs")] IReadOnlyDictionary<string, ArcLootListDocument> Arcs);

/// <summary>What an ARC's wreck holds.</summary>
/// <param name="Guaranteed">The stacks every wreck holds.</param>
/// <param name="ExtraStacks">How many stacks it gets on top.</param>
/// <param name="Extra">The items those are drawn from, each at most once.</param>
/// <param name="OtherParts">What each part but the first holds, for an ARC with several that are searched; null for the default.</param>
internal sealed record ArcLootListDocument(
    [property: JsonPropertyName("guaranteed")] IReadOnlyList<ArcLootStackDocument?> Guaranteed,
    [property: JsonPropertyName("extraStacks")] LootCountDocument ExtraStacks,
    [property: JsonPropertyName("extra")] IReadOnlyList<LootItemDocument?> Extra,
    [property: JsonPropertyName("otherParts")] ArcLootListDocument? OtherParts = null);

/// <summary>A stack every wreck holds.</summary>
/// <param name="Item">The item's technical name (<c>DA_Item_…</c>).</param>
/// <param name="Amount">Stack size range; defaults to 1.</param>
internal sealed record ArcLootStackDocument(
    [property: JsonPropertyName("item")] string Item,
    [property: JsonPropertyName("amount")] LootCountDocument? Amount = null);

/// <summary>Turns <c>arc-loot.json</c> into <see cref="ArcLootSettings"/>, refusing items and enemy types the game data does not have.</summary>
internal static class ArcLootContent
{
    // Longest time of any of the file's waits, in seconds.
    private const double LongestSeconds = 3600;

    /// <summary>Checks the file and resolves its items.</summary>
    /// <param name="document">The file.</param>
    /// <param name="data">The game data.</param>
    /// <param name="items">The item definitions.</param>
    /// <param name="invalid">Makes the error for a problem.</param>
    /// <returns>The settings.</returns>
    public static ArcLootSettings Resolve(ArcLootDocument document, GameDataSet data, LoadoutDefinitions items, Func<string, AresContentException> invalid)
    {
        CheckSeconds("openSeconds", document.OpenSeconds, document.OpenSeconds >= 0);
        CheckSeconds("revealDelaySeconds", document.RevealDelaySeconds, document.RevealDelaySeconds >= 0);
        CheckSeconds("removeEmptiedSeconds", document.RemoveEmptiedSeconds, document.RemoveEmptiedSeconds > 0);
        HashSet<string> enemyTypes = new(data.EnemyTables.Values.SelectMany(table => table.Groups).SelectMany(group => group.Kinds).Select(kind => kind.EnemyType)
            .Concat(Arcs.All.Select(arc => arc.EnemyType)), StringComparer.Ordinal);
        Dictionary<string, ItemDefinition> containerItems = items.ContainerItems.ToDictionary(item => item.TechnicalName, StringComparer.Ordinal);
        if (document.Arcs.Keys.FirstOrDefault(type => !enemyTypes.Contains(type)) is { } unknown)
        {
            throw invalid($"the game data has no enemy type {unknown}");
        }

        return new ArcLootSettings(document.Enabled, document.OpenSeconds, document.RevealDelaySeconds, document.RemoveEmptiedSeconds, List("default", document.Default),
            document.Arcs.ToFrozenDictionary(entry => entry.Key, entry => List(entry.Key, entry.Value), StringComparer.Ordinal));

        void CheckSeconds(string name, double seconds, bool inRange)
        {
            if (!inRange || !(seconds <= LongestSeconds))
            {
                throw invalid(string.Create(CultureInfo.InvariantCulture, $"{name} is out of range (at most {LongestSeconds} seconds)"));
            }
        }

        ArcLootList List(string name, ArcLootListDocument? list)
        {
            if (list is null || list.Guaranteed.Contains(null) || list.Extra.Contains(null))
            {
                throw invalid($"{name} must not hold null");
            }

            LootListItem[] guaranteed = [.. list.Guaranteed.OfType<ArcLootStackDocument>().Select(entry => Entry(name, entry.Item, 1, entry.Amount))];
            LootListItem[] extra = [.. list.Extra.OfType<LootItemDocument>().Select(entry => Entry(name, entry.Item, entry.Weight, entry.Amount))];
            if (guaranteed.Concat(extra).GroupBy(entry => entry.Item.TechnicalName, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } twice)
            {
                throw invalid($"{name} lists {twice.Key} twice");
            }

            LootRange stacks = new(list.ExtraStacks.Min, list.ExtraStacks.Max);
            if (stacks.Min < 0 || stacks.Max < stacks.Min || stacks.Max > extra.Length)
            {
                throw invalid(string.Create(CultureInfo.InvariantCulture, $"{name}: extraStacks must have 0 <= min <= max <= {extra.Length}, its number of extra items"));
            }

            int least = guaranteed.Length + stacks.Min;
            int most = guaranteed.Length + stacks.Max;
            return least >= 1 && most <= ArcLootList.MaxStacks
                ? new ArcLootList(guaranteed, stacks, extra) { OtherParts = list.OtherParts is null ? null : Others(name, list.OtherParts) }
                : throw invalid(string.Create(CultureInfo.InvariantCulture, $"{name} must give 1 to {ArcLootList.MaxStacks} stacks"));
        }

        ArcLootList Others(string name, ArcLootListDocument others) => others.OtherParts is null
            ? List($"{name}: otherParts", others)
            : throw invalid($"{name}: otherParts must not have otherParts of its own");

        LootListItem Entry(string name, string technicalName, double weight, LootCountDocument? count)
        {
            if (!containerItems.TryGetValue(technicalName, out ItemDefinition? item))
            {
                throw invalid(data.Items.ByTechnicalName.ContainsKey(technicalName)
                    ? $"{name}: {technicalName} cannot be put in a loot container yet"
                    : $"{name}: the game data has no item {technicalName}");
            }

            if (!(double.IsFinite(weight) && weight > 0))
            {
                throw invalid($"{name}: the weight of {technicalName} must be more than 0");
            }

            LootRange amount = count is null ? new LootRange(1, 1) : new LootRange(count.Min, count.Max);
            return amount.Min >= 1 && amount.Max >= amount.Min && amount.Max <= item.MaxStack
                ? new LootListItem(item, weight, amount)
                : throw invalid(string.Create(CultureInfo.InvariantCulture, $"{name}: the amount of {technicalName} must have 1 <= min <= max <= {item.MaxStack}"));
        }
    }
}
