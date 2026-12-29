using System.Collections.Immutable;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads what a ping on an item shows (<see cref="ItemPingInfo"/>): the name and icon of the item's menu metadata and the
/// tag its data asset gives the spoken line.
/// </summary>
internal static class ItemPingInfoReader
{
    private const string TagMember = "DialogueObjectTag";

    // The categories whose pings show a small icon of the item's kind.
    private static readonly string[] s_smallIconCategories =
    [
        "UI.ItemClassification.Category.RiflePayload",
        "UI.ItemClassification.Category.Armor",
        "UI.ItemClassification.Category.Utility.Key",
    ];

    /// <summary>Reads the items' ping information, by asset id. An item without menu metadata is left out.</summary>
    /// <param name="sources">The game's assets.</param>
    /// <param name="items">The usable items.</param>
    /// <returns>The ping information.</returns>
    /// <exception cref="InvalidDataException">A menu metadata item does not decode.</exception>
    public static ImmutableArray<ItemPingInfo> Read(ItemSources sources, IReadOnlyList<ItemAsset> items)
    {
        Dictionary<long, string> tags = [];
        foreach (ItemAsset item in items)
        {
            if (PingInfoReader.Tag(item.Values, TagMember) is not { } tag)
            {
                continue;
            }

            foreach (long id in (long[])[item.Row.AssetId, item.Row.BaseAssetId, .. item.Row.QualityAssetIds])
            {
                tags[id] = tag;
            }
        }

        SortedDictionary<long, ItemPingInfo> result = [];
        foreach ((_, long assetId, PropertyBag values) in UsableItemReader.MetaDataItems(sources))
        {
            result.TryAdd(assetId, new ItemPingInfo(assetId, PingInfoReader.Text(values, "ItemName"), Icon(values), tags.GetValueOrDefault(assetId)));
        }

        return [.. result.Values];
    }

    private static string? Icon(PropertyBag values)
    {
        string? icon = PingInfoReader.SoftPath(values, "Icon");
        return values.Get<string[]>("DisplayTags", []).Any(tag => s_smallIconCategories.Any(category => tag == category || tag.StartsWith(category + ".", StringComparison.Ordinal)))
            ? PingInfoReader.SoftPath(values, "TinyIcon") ?? icon
            : icon;
    }
}
