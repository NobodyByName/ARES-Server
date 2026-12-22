namespace Ares.Structs.Game.Enemies;

/// <summary>What an ARC spawner can spawn: one of several groups, drawn by weight.</summary>
/// <param name="Name">The table's asset name.</param>
/// <param name="Groups">Its groups, those of every round difficulty together.</param>
public sealed record EnemyTable(string Name, IReadOnlyList<EnemyGroup> Groups);

/// <summary>A group of enemies that spawn together.</summary>
/// <param name="Weight">Its weight among the groups of its table.</param>
/// <param name="Kinds">What it is made of.</param>
public sealed record EnemyGroup(double Weight, IReadOnlyList<EnemyGroupKind> Kinds);

/// <summary>One kind of enemy in an <see cref="EnemyGroup"/>.</summary>
/// <param name="EnemyType">The enemy type's asset name.</param>
/// <param name="Min">Fewest of it.</param>
/// <param name="Max">Most of it.</param>
public sealed record EnemyGroupKind(string EnemyType, int Min, int Max);

/// <summary>What an ARC takes of a raid's spawn budget while it lives.</summary>
/// <param name="ArcClass">The ARC's class path.</param>
/// <param name="Cost">Its cost.</param>
public sealed record ArcSpawnCost(string ArcClass, int Cost);
