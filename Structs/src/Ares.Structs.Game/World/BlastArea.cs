using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.World;

/// <summary>The sphere a blast reaches (a Blueprint deriving from <c>UPioneerSphereTargetType</c>).</summary>
/// <param name="TargetClass">Class path of the target type.</param>
/// <param name="Radius">The sphere's radius, in centimetres (<c>Radius</c>).</param>
/// <param name="Falloff">
/// Share of the damage by distance over <paramref name="Radius"/>, 0 to 1 (<c>DamageFalloffCurve</c>); empty when the share
/// drops evenly from 1 at the centre to 0 at the radius.
/// </param>
/// <param name="Occluded">Whether what stands behind the world's collision is spared (<c>bAffectedByOcclusion</c>).</param>
public sealed record BlastArea(string TargetClass, double Radius, IReadOnlyList<FloatCurveKey> Falloff, bool Occluded);
