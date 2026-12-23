using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>One tick of a melee attack that hits: the way the sphere that hits goes with it.</summary>
/// <param name="Attack">The attack.</param>
/// <param name="StartedAt">When the attack started (<see cref="MeleeSwing.StartedAt"/>): its ticks share it, and hit each target once.</param>
/// <param name="From">Where the sphere was, in centimetres from the character's feet with X forward (<see cref="MeleeAttackDefinition.SwingPositions"/>).</param>
/// <param name="To">Where it is.</param>
public readonly record struct MeleeStroke(MeleeAttackDefinition Attack, long StartedAt, Vector3D From, Vector3D To);
