using System.Collections.Immutable;
using Ares.Structs.Game.Movement;

namespace Ares.Common.GameData;

/// <summary>
/// The ids of the character graph's nodes the server names in blackboard variables, from the game's node list
/// (<see cref="GameTables.CharacterGraph"/>, laid out as <see cref="CharacterGraphLayout"/> describes). Every id is
/// returned as stored: <see cref="CharacterGraphLayout.IdBias"/> plus the node's index in the list.
/// </summary>
public sealed class CharacterGraph
{
    private readonly int _firstTransition;
    private readonly int[] _firstClips;
    private readonly int[] _clipCounts;

    /// <summary>Reads the ids from a node list.</summary>
    /// <param name="nodes">Each node's data class, in id order.</param>
    /// <exception cref="GameDataException">The list is not laid out as expected.</exception>
    public CharacterGraph(ImmutableArray<string> nodes)
    {
        if (CharacterGraphLayout.Validate(nodes) is { } problem)
        {
            throw new GameDataException($"{GameTables.CharacterGraph}: {problem}");
        }

        Nodes = nodes;
        _firstTransition = nodes.Length - CharacterGraphLayout.Transitions.Count;
        _firstClips = [.. Enum.GetValues<CharacterGraphClips>().Select(clips => CharacterGraphLayout.IndexOf(nodes, CharacterGraphLayout.ClipClass(clips)))];
        _clipCounts = [.. Enum.GetValues<CharacterGraphClips>().Select(clips => nodes.Count(node => node == CharacterGraphLayout.ClipClass(clips)))];
    }

    /// <summary>Each node's data class, in id order.</summary>
    public ImmutableArray<string> Nodes { get; }

    /// <summary>
    /// The stored id of the transition the interact node plays between two of its clips: the node right before its
    /// clip run.
    /// </summary>
    public ulong InteractClipTransition => Stored(_firstClips[(int)CharacterGraphClips.Interact] - 1);

    /// <summary>The stored id of a run's first clip.</summary>
    /// <param name="clips">The run.</param>
    /// <returns>The id.</returns>
    public ulong FirstClip(CharacterGraphClips clips) => Stored(_firstClips[(int)clips]);

    /// <summary>
    /// The stored id of the clip node of a ram's reaction: they follow the ram's own clip, as
    /// <see cref="CharacterGraphLayout.RamReactionStart"/> finds them in game data that has a ram.
    /// </summary>
    /// <param name="reaction">The reaction.</param>
    /// <returns>The id.</returns>
    public ulong RamReactionClip(RamReaction reaction) => FirstClip(CharacterGraphClips.Ram) + 1 + (ulong)reaction;

    /// <summary>The stored id of the transition from the ram's own clip into a reaction's, which follows those.</summary>
    public ulong RamReactionTransition => FirstClip(CharacterGraphClips.Ram) + 1 + RamParameters.Reactions;

    /// <summary>The number of clips in a run.</summary>
    /// <param name="clips">The run.</param>
    /// <returns>The count.</returns>
    public int ClipCount(CharacterGraphClips clips) => _clipCounts[(int)clips];

    /// <summary>The stored id of a transition between fixed nodes.</summary>
    /// <param name="kind">The transition.</param>
    /// <returns>The id.</returns>
    public ulong Transition(CharacterGraphTransitionKind kind) => Stored(_firstTransition + CharacterGraphLayout.TransitionIndex(kind));

    private static ulong Stored(int id) => CharacterGraphLayout.IdBias + (ulong)id;
}
