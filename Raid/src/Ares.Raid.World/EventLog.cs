using System.Collections;

namespace Ares.Raid.World;

/// <summary>
/// Things that happened in the raid and wait to be logged, oldest first. <see cref="Take"/> empties it, so a fight that
/// goes on for the whole raid fills no memory.
/// </summary>
/// <typeparam name="T">What an entry tells.</typeparam>
public sealed class EventLog<T> : IReadOnlyList<T>
{
    private List<T> _entries = [];

    /// <inheritdoc />
    public int Count => _entries.Count;

    /// <inheritdoc />
    public T this[int index] => _entries[index];

    /// <summary>The entries since the last call; the log starts again empty.</summary>
    /// <returns>The entries, oldest first.</returns>
    public IReadOnlyList<T> Take()
    {
        if (_entries.Count == 0)
        {
            return [];
        }

        List<T> taken = _entries;
        _entries = [];
        return taken;
    }

    /// <inheritdoc />
    public IEnumerator<T> GetEnumerator() => _entries.GetEnumerator();

    /// <inheritdoc />
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    internal void Add(T entry) => _entries.Add(entry);
}
