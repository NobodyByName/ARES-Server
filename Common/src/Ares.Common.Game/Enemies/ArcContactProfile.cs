namespace Ares.Common.Game.Enemies;

/// <summary>
/// How a flying ARC meets other ARCs: how it steers around them, the size of its body against theirs, and what a contact
/// does to it when they collide anyway. Its mass is that of its <see cref="ArcPhysicsProfile"/>.
/// </summary>
/// <param name="Radius">Radius of the sphere other ARCs collide with, in centimetres; two ARCs stay their radii apart.</param>
/// <param name="AvoidRadius">Room, in centimetres, it keeps around itself when it steers around other ARCs; two ARCs keep the sum of theirs. 0 when it never gives way.</param>
/// <param name="AvoidLookAhead">How far ahead on its way, in centimetres, it looks for ARCs to steer around, at least.</param>
/// <param name="AvoidSeconds">It looks at least its speed times this many seconds ahead.</param>
/// <param name="UpBias">Share (0 to 1) by which it flies over another ARC rather than past its side.</param>
/// <param name="Bounciness">Share of the speed two ARCs meet at that they part with (0 to 1).</param>
/// <param name="KnockSpeed">
/// A contact that changes the velocity of an idle ARC by this much, in centimetres per second, knocks it off its idle
/// movement as a hit does; a gentler one only pushes it.
/// </param>
public sealed record ArcContactProfile(double Radius, double AvoidRadius, double AvoidLookAhead, double AvoidSeconds, double UpBias, double Bounciness, double KnockSpeed)
{
    /// <summary>Room, in centimetres, others keep around it when they steer around it: never less than its body takes.</summary>
    public double Clearance => Math.Max(Radius, AvoidRadius);

    /// <summary>The contacts of an ARC that names no settings of its own: its body's sphere, with the shipped Wasp's other values.</summary>
    /// <param name="bodyRadius">Radius of the sphere that collides with the world, in centimetres.</param>
    /// <returns>The settings.</returns>
    public static ArcContactProfile For(double bodyRadius) => new(bodyRadius, 100, 400, 1.5, 0.42, 0.2, 200);
}
