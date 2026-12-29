namespace Ares.Structs.Game.World;

/// <summary>A text of the game: an entry of one of its string tables.</summary>
/// <param name="Table">Object path of the string table.</param>
/// <param name="Key">Key of the entry.</param>
public sealed record GameText(string Table, string Key);

/// <summary>
/// What a ping on an object of a class shows and how it holds on to the object (the class's <c>UPioneerPingInfoComponent</c>
/// and the <c>UPingInfoDataAsset</c> it names).
/// </summary>
/// <param name="Class">Path of the class.</param>
/// <param name="Title">The name the ping shows, or null for none.</param>
/// <param name="Icon">Object path of the ping's icon, or null for the icon of the ping's kind.</param>
/// <param name="ObjectTag">The tag the spoken line names the object by, or null.</param>
/// <param name="DialogueTag">The tag that adds to the spoken line, or null.</param>
/// <param name="VerticalOffset">How far above the object the ping floats, in centimetres.</param>
/// <param name="AttachToRoot">Whether the ping sits on the object's own place rather than where the player pointed.</param>
/// <param name="ResetPositionOnTick">Whether the ping keeps to that place as the object moves.</param>
/// <param name="SkipAttachment">Whether the ping stays where it was made instead of following the object.</param>
public sealed record PingInfo(
    string Class,
    GameText? Title,
    string? Icon,
    string? ObjectTag,
    string? DialogueTag,
    double VerticalOffset,
    bool AttachToRoot,
    bool ResetPositionOnTick,
    bool SkipAttachment);

/// <summary>What a ping on an item lying in the world shows.</summary>
/// <param name="AssetId">The item's asset id.</param>
/// <param name="Name">The item's name, or null for none.</param>
/// <param name="Icon">Object path of the item's icon, or null for the icon of the ping's kind.</param>
/// <param name="ObjectTag">The tag the spoken line names the item by, or null for that of any item.</param>
public sealed record ItemPingInfo(long AssetId, GameText? Name, string? Icon, string? ObjectTag);
