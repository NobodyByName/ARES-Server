namespace Ares.Structs.Game.Inventory;

/// <summary>Loot container sockets an item may spawn in.</summary>
/// <param name="SocketTag">Socket gameplay tag; sockets tagged with it or a tag under it match. Empty matches no socket.</param>
/// <param name="ExcludeTags">Tags under it whose sockets do not match.</param>
public sealed record LootPlacement(string SocketTag, IReadOnlyList<string> ExcludeTags);
