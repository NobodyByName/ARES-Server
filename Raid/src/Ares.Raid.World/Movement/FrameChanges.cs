namespace Ares.Raid.World.Movement;

/// <summary>
/// A value the character's simulation reads each tick that changes on input frames and holds until its next change, so
/// a tick that runs again reads what it read before.
/// </summary>
/// <typeparam name="T">The value.</typeparam>
/// <param name="initial">The value before the first change.</param>
internal sealed class FrameChanges<T>(T initial)
{
    private readonly SortedList<uint, T> _changes = [];

    private FrameChanges(FrameChanges<T> other)
        : this(other.Initial) =>
        _changes = new SortedList<uint, T>(other._changes);

    private T Initial { get; } = initial;

    /// <summary>An independent copy.</summary>
    /// <returns>The copy.</returns>
    public FrameChanges<T> Copy() => new(this);

    /// <summary>The value changes with a frame; a second change on the same frame replaces the first.</summary>
    /// <param name="frame">Input frame from which the value holds.</param>
    /// <param name="value">The value.</param>
    public void Set(uint frame, T value) => _changes[frame] = value;

    /// <summary>The value on a frame: that of the latest change at or before it.</summary>
    /// <param name="frame">Input frame.</param>
    /// <returns>The value.</returns>
    public T At(uint frame)
    {
        for (int index = _changes.Count - 1; index >= 0; index--)
        {
            if (_changes.Keys[index] <= frame)
            {
                return _changes.Values[index];
            }
        }

        return Initial;
    }

    /// <summary>Drops the changes no frame from the given one on reads: all before the latest at or before it.</summary>
    /// <param name="frame">The oldest frame still read.</param>
    public void ForgetBefore(uint frame)
    {
        while (_changes.Count > 1 && _changes.Keys[1] <= frame)
        {
            _changes.RemoveAt(0);
        }
    }
}
