using System.Collections.Immutable;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Common.GameData;

/// <summary>
/// The game's network tag list (<see cref="GameTables.GameplayTags"/>): the gameplay tags by network index, and the index
/// width the game sends them with.
/// </summary>
public sealed class GameplayTagTable
{
    private readonly Dictionary<string, ushort> _indices;

    /// <summary>Indexes the list.</summary>
    /// <param name="tags">The tags in network order.</param>
    /// <exception cref="GameDataException">The list is empty, too long, or names a tag twice (tag names ignore case).</exception>
    public GameplayTagTable(ImmutableArray<string> tags)
    {
        if (tags.IsDefaultOrEmpty || tags.Length > GameplayTagNetIndex.MaxTags)
        {
            throw new GameDataException(
                $"Game data table {GameTables.GameplayTags} needs 1 to {GameplayTagNetIndex.MaxTags} tags. Run the ARES-GameDataExtract of this ARES version again.");
        }

        Tags = tags;
        _indices = GameDataIndex.Unique(tags.Select((tag, index) => (tag, (ushort)index)), "gameplay tag", StringComparer.OrdinalIgnoreCase);
        NetIndexBits = GameplayTagNetIndex.BitsFor(tags.Length);
    }

    /// <summary>The tags, by network index.</summary>
    public ImmutableArray<string> Tags { get; }

    /// <summary>Index bits of a tag sent by network index.</summary>
    public int NetIndexBits { get; }

    /// <summary>A tag by name (ignoring case), or null when the list has no such tag.</summary>
    /// <param name="name">The tag's name.</param>
    public NetGameplayTag? Find(string name) => _indices.TryGetValue(name, out ushort index) ? new NetGameplayTag(index, NetIndexBits) : null;
}
