namespace Ares.Raid.World.Movement;

/// <summary>
/// What a client's frame says of the ground under its character when that is an object that can move, such as a platform or an
/// ARC. A character on the level's own ground says nothing of it.
/// </summary>
/// <param name="PoseTime">Which moment's pose of the object the character stands on, in seconds of the raid's world time; 0 when the client does not say.</param>
/// <param name="Yaw">The character's heading in the world, in degrees; 0 when the client does not say.</param>
/// <param name="Object">An object named with the movement input, or 0. That it is the ground is not confirmed.</param>
public readonly record struct ReportedGround(double PoseTime, double Yaw, ulong Object);
