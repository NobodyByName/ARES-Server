namespace Ares.Structs.Game.World;

/// <summary>
/// A node of a map's activity tree that leads to ARC spawners. A raid walks the tree from its roots (the nodes no other
/// node lists): of a node's subnodes whose tags fit the raid's round, it activates a random number, and every activated
/// node picks spawners from each of its containers.
/// </summary>
/// <param name="Name">The node's object path in its activity area (the names of the nodes it is an object of, then its own, by dots), unique in the table.</param>
/// <param name="Title">Its title, or its name when it has none.</param>
/// <param name="ContentTags">The round configurations it applies to, as gameplay tags; a round's content query tests them.</param>
/// <param name="ActivationEvent">
/// The raid event that activates it (the value name of <c>ESessionEvent</c>), or null when it is active from the
/// raid's start. The nodes under it wait for the same event, unless they name one themselves or are active at once.
/// </param>
/// <param name="ActiveAtOnce">Whether it is active from the raid's start even under a node that waits for an event.</param>
/// <param name="SubnodesMin">Fewest subnodes it activates.</param>
/// <param name="SubnodesMax">Most subnodes it activates.</param>
/// <param name="Weighted">Whether it draws its subnodes by <paramref name="Weight"/>; otherwise each is as likely.</param>
/// <param name="Weight">Its own weight among its parent's subnodes.</param>
/// <param name="Subnodes">Its subnodes, as indices in the table.</param>
/// <param name="Containers">Its groups of ARC spawners.</param>
public sealed record ArcSpawnNode(
    string Name,
    string Title,
    IReadOnlyList<string> ContentTags,
    string? ActivationEvent,
    bool ActiveAtOnce,
    int SubnodesMin,
    int SubnodesMax,
    bool Weighted,
    double Weight,
    IReadOnlyList<int> Subnodes,
    IReadOnlyList<ArcSpawnContainer> Containers);

/// <summary>A group of ARC spawners an <see cref="ArcSpawnNode"/> picks from: a random number of them, each as likely.</summary>
/// <param name="Min">Fewest spawners it picks.</param>
/// <param name="Max">Most spawners it picks.</param>
/// <param name="Spawners">The spawners' actor names.</param>
public sealed record ArcSpawnContainer(int Min, int Max, IReadOnlyList<string> Spawners);
