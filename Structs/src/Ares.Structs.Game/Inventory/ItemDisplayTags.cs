namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The display tags of an item's menu metadata (<c>UIGameplayItemMetaDataItem.DisplayTags</c>): the categories menus
/// filter and group items by, such as <c>UI.ItemClassification.Category.Firearm</c>. Trades that accept items by
/// category match these tags.
/// </summary>
/// <param name="AssetId">The item's asset id.</param>
/// <param name="Tags">The tag names, in metadata order.</param>
public sealed record ItemDisplayTags(long AssetId, IReadOnlyList<string> Tags);
