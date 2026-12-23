using Ares.Structs.Core.Geometry;

namespace Ares.Common.GameData;

/// <summary>The moving bodies of an ARC that walks on legs, and the joints between them.</summary>
/// <param name="ArcClass">The ARC's Blueprint class path.</param>
/// <param name="Bodies">Its moving bodies: the one the legs hang from first, then every other after its parent.</param>
public sealed record ArcWalker(string ArcClass, IReadOnlyList<ArcWalkerBody> Bodies);

/// <summary>One moving body of a walking ARC. Places are in centimetres in the body's own space unless said otherwise.</summary>
/// <param name="PartId">The part it moves (<see cref="Ares.Structs.Game.Enemies.ArcDamagePart.PartId"/>).</param>
/// <param name="Bone">The part's bone.</param>
/// <param name="Joint">The joint it hangs from; null for the first body.</param>
/// <param name="Rotation">How it is turned against its parent in the reference pose.</param>
/// <param name="Foot">Where the foot at its end is; null for a body without a foot.</param>
public sealed record ArcWalkerBody(int PartId, string Bone, ArcWalkerJoint? Joint, Quaternion Rotation, Vector3D? Foot);

/// <summary>
/// The joint between a body and its parent. Both ends have a frame, given by where it is and its first two axes: the joint
/// twists about the first, and swings about the third (swing 1) and the second (swing 2).
/// </summary>
/// <param name="ParentPartId">The parent's part.</param>
/// <param name="Child">The frame at the body.</param>
/// <param name="Parent">The frame at the parent.</param>
/// <param name="Swing1">Farthest swing 1, in degrees; 0 when it cannot.</param>
/// <param name="Swing2">Farthest swing 2, in degrees; 0 when it cannot.</param>
/// <param name="Twist">Farthest twist, in degrees; 0 when it cannot.</param>
public sealed record ArcWalkerJoint(int ParentPartId, ArcJointFrame Child, ArcJointFrame Parent, double Swing1, double Swing2, double Twist);

/// <summary>One end of a joint, in its body's space.</summary>
/// <param name="Location">Where it is, in centimetres.</param>
/// <param name="Primary">Its first axis.</param>
/// <param name="Secondary">Its second axis.</param>
public sealed record ArcJointFrame(Vector3D Location, Vector3D Primary, Vector3D Secondary);
