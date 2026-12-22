namespace Ares.Structs.Game.Inventory;

/// <summary>
/// The name the game shows for an item, in English: its menu metadata's <c>UIGameplayItemMetaDataItem.ItemName</c>
/// resolved to its source string.
/// </summary>
/// <param name="AssetId">The item's asset id.</param>
/// <param name="Name">The display name.</param>
public sealed record ItemDisplayName(long AssetId, string Name);
