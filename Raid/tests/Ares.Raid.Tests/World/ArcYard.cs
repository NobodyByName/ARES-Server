using Ares.Common.Game.Enemies;
using Ares.Raid.World;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Loot;
using Ares.Raid.World.Navigation;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Builds the ARCs of a raid on their own, for tests that advance them by hand: with the shipped data of every ability, like
/// <see cref="RaidWorld"/> does it, so that a test names only what it wants different and where its hits go.
/// </summary>
internal sealed class ArcYard
{
    /// <summary>The raid rules the ARCs follow; the Dam's by default.</summary>
    public RaidGameData Game { get; init; } = TestGameData.Raid;

    /// <summary>What the ARCs collide with; nothing by default.</summary>
    public CollisionWorld? Collision { get; init; }

    /// <summary>Whether ARCs placed by hand move; without, they stay where they are and do not react to hits.</summary>
    public bool Moves { get; init; } = true;

    /// <summary>What finds the ways of ARCs on the ground, by body size (<see cref="RaidGameData.GroundPaths"/> for a real map); without, they go straight.</summary>
    public IReadOnlyDictionary<string, IGroundPaths>? Ways { get; init; }

    /// <summary>Whether ARCs sleep while no player is near.</summary>
    public bool Dormancy { get; init; }

    /// <summary>The players the ARCs can notice; none by default.</summary>
    public Func<IReadOnlyList<ArcSensedPlayer>>? Players { get; init; }

    /// <summary>How each ARC perceives players, instead of the shipped profiles.</summary>
    public IReadOnlyDictionary<ArcClass, ArcAwarenessProfile>? Awareness { get; init; }

    /// <summary>How ARCs take damage, instead of the shipped data.</summary>
    public ArcDamageData? Damage { get; init; }

    /// <summary>How ARCs shoot, instead of the shipped data.</summary>
    public ArcShootingData? Shooting { get; init; }

    /// <summary>What decides whom an ARC may grab; without, nobody is grabbed.</summary>
    public IArcGrabs? Grabs { get; init; }

    /// <summary>What wrecks hold; nothing by default.</summary>
    public ArcWreckLoot? WreckLoot { get; init; }

    /// <summary>Called for each bullet that hits a player.</summary>
    public Action<ArcBulletHit>? BulletLanded { get; init; }

    /// <summary>Called for each time a flame reaches a player.</summary>
    public Action<ArcFlameHit>? FlameLanded { get; init; }

    /// <summary>Called for each player a blast reaches.</summary>
    public Action<ArcBlastLanding>? BlastLanded { get; init; }

    /// <summary>Called for each player an ARC rams.</summary>
    public Action<ArcRamLanding>? RamLanded { get; init; }

    /// <summary>Called for each damage an ARC takes.</summary>
    public Action<ArcDamageTaken>? Damaged { get; init; }

    /// <summary>Builds the ARCs of a raid that has none yet.</summary>
    /// <param name="session">The raid whose ids they get; one of their own by default.</param>
    /// <returns>The raid's ARCs.</returns>
    public WorldArcs Build(ScriptedPlayer? session = null)
    {
        RaidWorld raid = (session ?? new ScriptedPlayer()).Raid;
        return new WorldArcs(raid.State.Replication, raid.Imports, Moves ? Game.ArcMovement : null, Collision, Damage ?? Game.ArcDamage, 0, Awareness ?? Game.ArcAwareness)
        {
            Players = Players,
            Dormancy = Dormancy,
            Shooting = Shooting ?? Game.ArcShooting,
            BulletLanded = BulletLanded,
            Flames = Game.ArcFlames,
            FlameLanded = FlameLanded,
            GroundData = new ArcGroundData(Game.ArcGround, Ways) { Walkers = Game.Data.ArcWalkers.ByClass },
            SelfDestructs = new ArcSelfDestructData(Game.ArcSelfDestruct, Game.Data.ArcExplosions.ByClass),
            Blast = new ArcBlast(Collision, PlayerStartCapsule.Group),
            BlastLanded = BlastLanded,
            Rams = new ArcRamData(Game.ArcRam, Game.Data.ArcRams.ByClass),
            RamLanded = RamLanded,
            Shrapnels = new ArcShrapnelData(Game.ArcShrapnel, Game.Data.ArcShrapnel.ByClass),
            Shockwaves = new ArcShockwaveData(Game.ArcShockwaves, Game.Data.ArcExplosions.ByClass),
            Jumps = new ArcJumpingData(Game.ArcJumps, Game.Data.ArcJumps.ByClass),
            Reinforcement = Game.ArcReinforcement,
            Pounces = Game.ArcPounce,
            Grabs = Grabs,
            WreckLoot = WreckLoot,
            Damaged = Damaged,
        };
    }
}
