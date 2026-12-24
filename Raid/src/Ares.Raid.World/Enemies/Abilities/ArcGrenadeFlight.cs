using System.Numerics;
using Ares.Common.Game.Enemies;
using Ares.Common.GameData;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Enemies.Movement;
using Ares.Structs.Core.Geometry;

namespace Ares.Raid.World.Enemies.Abilities;

/// <summary>
/// The way of a grenade a shell burst into (<see cref="ArcGrenade"/>): it bounces about the level, past players, hops a while
/// after it first touched something and explodes after that. One that never touches anything is gone in the end.
/// The push between the grenades of a shell (<see cref="ArcGrenade.RepelForce"/>) is left out.
/// </summary>
internal sealed class ArcGrenadeFlight : IArcMissileFlight
{
    private readonly ArcGrenade _grenade;
    private readonly ArcGrenadeProfile _profile;
    private readonly Random _random;
    private readonly BouncingBall _ball;
    private int _steps;
    private double _hopsAt = double.PositiveInfinity;
    private double _explodesAt = double.PositiveInfinity;

    /// <summary>Throws a grenade.</summary>
    /// <param name="grenade">What it does.</param>
    /// <param name="profile">How it bounces.</param>
    /// <param name="location">Where from, in world centimetres.</param>
    /// <param name="velocity">Its velocity, in centimetres per second.</param>
    /// <param name="collision">The map's collision; null for nothing to touch.</param>
    /// <param name="random">Draws how fast it goes on from its first touch and how long it waits.</param>
    public ArcGrenadeFlight(ArcGrenade grenade, ArcGrenadeProfile profile, Vector3D location, Vector3D velocity, CollisionWorld? collision, Random random)
    {
        (_grenade, _profile, _random) = (grenade, profile, random);
        _ball = new BouncingBall(location, velocity, profile.Radius, collision);
    }

    /// <inheritdoc />
    public Vector3D Location => _ball.Location;

    /// <inheritdoc />
    public Vector3D Velocity => _ball.Velocity;

    /// <summary>Whether it hopped.</summary>
    public bool Hopped { get; private set; }

    /// <inheritdoc />
    public MissileEnd? Advance(double seconds, IReadOnlyList<ArcSensedPlayer> players)
    {
        for (int due = BouncingBall.Steps(Math.Min(seconds, ArcWeaponDefaults.MissileLifetime)); _steps < due && _steps * BouncingBall.StepSeconds < _explodesAt; _steps++)
        {
            if (!Hopped && _steps * BouncingBall.StepSeconds >= _hopsAt)
            {
                Hopped = true;
                _ball.Push(_grenade.Hop);
            }

            _ball.Step(Touch);
        }

        return seconds >= _explodesAt ? new MissileEnd(_explodesAt, Location, new Vector3D(0, 0, 1), MissileEnding.Exploded)
            : seconds >= ArcWeaponDefaults.MissileLifetime ? new MissileEnd(ArcWeaponDefaults.MissileLifetime, Location, default, MissileEnding.Gone)
            : null;
    }

    // It bounces off; its first touch also slows it and starts its clock.
    private Vector3D? Touch(Vector3 normal)
    {
        Vector3D onward = BouncingBall.Bounced(_ball.Velocity, normal, _profile.Bounciness, _profile.Friction);
        if (double.IsFinite(_explodesAt))
        {
            return onward;
        }

        double wait = (_steps * BouncingBall.StepSeconds) + (_random.NextDouble() * _grenade.RandomSeconds);
        (_hopsAt, _explodesAt) = (wait + _grenade.HopSeconds, wait + _grenade.ExplodeSeconds);
        double kept = ArcHoverMath.Lerp(_grenade.MinKeptSpeed, _grenade.MaxKeptSpeed, _random.NextDouble());
        return new Vector3D(onward.X * kept, onward.Y * kept, onward.Z * kept);
    }
}
