using System.Collections;

namespace Ares.Raid.World.Players;

/// <summary>A diagnostic log of at most a fixed number of entries, oldest first: a new entry drops the oldest once full.</summary>
internal sealed class BoundedLog : IReadOnlyList<string>
{
    private readonly int _capacity;
    private readonly List<string> _entries = [];

    /// <summary>Creates a bounded log.</summary>
    /// <param name="capacity">Most entries kept; must be positive.</param>
    public BoundedLog(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        _capacity = capacity;
    }

    /// <summary>Entries kept.</summary>
    public int Count => _entries.Count;

    /// <summary>Whether the log holds as many entries as it keeps.</summary>
    public bool IsFull => _entries.Count >= _capacity;

    /// <summary>An entry, oldest first.</summary>
    /// <param name="index">Place in the log.</param>
    public string this[int index] => _entries[index];

    /// <summary>Adds an entry, dropping the oldest when the log is full.</summary>
    /// <param name="entry">The entry.</param>
    public void Add(string entry)
    {
        if (_entries.Count == _capacity)
        {
            _entries.RemoveAt(0);
        }

        _entries.Add(entry);
    }

    /// <summary>A copy for speculative packet processing.</summary>
    /// <returns>The copy.</returns>
    public BoundedLog Copy()
    {
        BoundedLog copy = new(_capacity);
        copy._entries.AddRange(_entries);
        return copy;
    }

    /// <inheritdoc />
    public IEnumerator<string> GetEnumerator() => _entries.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
