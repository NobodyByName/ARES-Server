using Ares.Raid.World.Collision;

namespace Ares.Raid.World.Enemies.Movement.Trained;

/// <summary>What an ARC that learned to walk is told.</summary>
/// <param name="Place">Where it goes, in world centimetres.</param>
/// <param name="Focus">What it faces when it turns on the spot.</param>
/// <param name="Speed">How fast it goes, in cm/s; 0 to stay.</param>
/// <param name="Turning">Whether it turns on the spot.</param>
internal readonly record struct ArcWalkGoal(Double3 Place, Double3 Focus, double Speed, bool Turning);
