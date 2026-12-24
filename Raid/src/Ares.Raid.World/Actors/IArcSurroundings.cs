using Ares.Common.GameData;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Enemies;

namespace Ares.Raid.World.Actors;

/// <summary>What the ability of an ARC (<see cref="IArcAbility"/>) finds around the ARC and does to it.</summary>
internal interface IArcSurroundings
{
    /// <summary>
    /// The raid's players, the same for every ARC whose ability of one kind asks within a tick: one that another ARC just
    /// killed is still among them.
    /// </summary>
    IReadOnlyList<ArcSensedPlayer> Players { get; }

    /// <summary>The map's collision, or null.</summary>
    CollisionWorld? Collision { get; }

    /// <summary>Works out whom an explosion or a charge reaches; null when they reach no one.</summary>
    ArcBlast? Blast { get; }

    /// <summary>Where an ARC is now.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>Its pose.</returns>
    ArcPose Pose(WorldArc arc);

    /// <summary>Whether an ARC is dead by now.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>True for a wreck.</returns>
    bool IsWreck(WorldArc arc);

    /// <summary>The players an ARC sees now. A target it lost sight of may be anywhere by now.</summary>
    /// <param name="arc">The ARC.</param>
    /// <returns>The players.</returns>
    IReadOnlyList<ArcSensedPlayer> SeenBy(WorldArc arc);

    /// <summary>A bullet or fragment of an ARC flies off.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="weapon">What fired it.</param>
    /// <param name="muzzle">Where it starts, in world centimetres.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="flight">How it flies.</param>
    void Launch(WorldArc arc, ArcWeapon weapon, Vector3D muzzle, double now, ArcBulletFlight flight);

    /// <summary>The players and the other ARCs an ARC's explosion reaches.</summary>
    /// <param name="arc">The ARC, which it does not reach.</param>
    /// <param name="explosion">The explosion.</param>
    /// <param name="origin">Where it goes off, in world centimetres.</param>
    /// <returns>Whom it reaches; null when explosions reach no one.</returns>
    ArcBlastHits? Reach(WorldArc arc, ArcExplosion explosion, Vector3D origin);

    /// <summary>An ARC's explosion hurts those it reached.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="explosion">The explosion.</param>
    /// <param name="origin">Where it went off, in world centimetres.</param>
    /// <param name="hits">Whom it reached (<see cref="Reach"/>).</param>
    /// <param name="now">Raid clock, in seconds.</param>
    /// <param name="type">The type of its damage.</param>
    void Hurt(WorldArc arc, ArcExplosion explosion, Vector3D origin, ArcBlastHits? hits, double now, ArcDamageType type);

    /// <summary>An ARC blows itself up: it hurts everyone it reaches and breaks. One that is dead already does not.</summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="explosion">Its explosion.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    void Explode(WorldArc arc, ArcExplosion explosion, double now);

    /// <summary>
    /// An ARC blows itself up once the abilities of this kind were moved on for every ARC, so that those that run out in the
    /// same tick do not depend on which comes first.
    /// </summary>
    /// <param name="arc">The ARC.</param>
    /// <param name="explosion">Its explosion.</param>
    void ExplodeLast(WorldArc arc, ArcExplosion explosion);

    /// <summary>An ARC's charge hits a player.</summary>
    /// <param name="landing">The hit.</param>
    void Land(ArcRamLanding landing);

    /// <summary>Logs what an ARC did.</summary>
    /// <param name="name">The name of the log line.</param>
    /// <param name="arc">The ARC.</param>
    /// <param name="what">What it did, as it follows the ARC's name.</param>
    /// <param name="now">Raid clock, in seconds.</param>
    void Log(string name, WorldArc arc, string what, double now);
}
