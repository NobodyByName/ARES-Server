namespace Ares.Structs.Game.Cosmetics;

/// <summary>The class of a cosmetic item data asset (<c>UCharacterVisual…OnlineItemDataAsset</c>, or a class derived from one).</summary>
public enum CosmeticKind
{
    /// <summary>A part (<c>UCharacterVisualPartOnlineItemDataAsset</c>): an option a slot holds, such as a colour or a toggle.</summary>
    Part,

    /// <summary>A skin (<c>UCharacterVisualSkinOnlineItemDataAsset</c>, a part): an item a slot holds that has slots of its own.</summary>
    Skin,

    /// <summary>A slot (<c>UCharacterVisualSlotOnlineItemDataAsset</c>): holds one of its children, its default when none is chosen.</summary>
    Slot,

    /// <summary>An archetype (<c>UCharacterVisualArchetypeOnlineItemDataAsset</c>, a slot): the root of a customization tree.</summary>
    Archetype,
}

/// <summary>
/// A cosmetic item: an item data asset of the character visual net registry, which a skin selection names by net index.
/// A customization tree alternates between items and slots: an archetype's or skin's children are slots, and a slot's
/// children are the parts and skins it can hold.
/// </summary>
/// <param name="AssetId">
/// The item's asset id: its <c>OverrideItemAssetId</c> when <c>bOverrideItemAssetId</c> is set, else its persistence
/// asset's.
/// </param>
/// <param name="TechnicalName">The item data asset's name.</param>
/// <param name="Kind">The item's class.</param>
/// <param name="Tags">The item's gameplay tags, in stored order.</param>
/// <param name="Children">
/// Asset ids of the items its <c>ItemsQuery</c> matches, in the order the game walks them: object path descending
/// (ordinal, case-sensitive). Reversed, it is the ascending object path order the game lists an archetype's or skin's
/// children in elsewhere. Empty when it has no query.
/// </param>
/// <param name="DefaultChild">
/// Asset id of the one item its <c>DefaultItemQuery</c> matches, one of <paramref name="Children"/>; null when it has no
/// default query.
/// </param>
/// <param name="DisplayName">
/// The name the game shows for the item, in English (the display name of its UI metadata item); null when it has none,
/// as for archetypes and the slots directly below them.
/// </param>
public sealed record CosmeticItem(
    long AssetId,
    string TechnicalName,
    CosmeticKind Kind,
    IReadOnlyList<string> Tags,
    IReadOnlyList<long> Children,
    long? DefaultChild,
    string? DisplayName)
{
    /// <summary>Item type of a cosmetic item's menu description.</summary>
    public const string ItemType = "CharacterItem";
}
