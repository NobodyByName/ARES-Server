using System.Numerics;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Collision;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Physics;

namespace Ares.Raid.Tests.World;

/// <summary>
/// Flying ARCs squeezed between two walls closer together than their body is wide, over a floor and under a roof: whatever
/// pushes them, their body's centre stays on its side of each of these.
/// </summary>
public sealed class ArcSqueezedTests
{
    private const double Step = 1.0 / 30;
    private const ulong Target = 0x5151;

    // How deep the body is in each wall, and its room to the floor and the roof, in centimetres.
    private const double Squeeze = 30;
    private const double Room = 150;

    private static readonly Vector3D s_at = new(100000, 100000, 5000);

    public static TheoryData<string> Flying => [.. TestGameData.Raid.ArcMovement.Keys.Select(arc => arc.Name).Order(StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(Flying))]
    public void Fighting_and_hit_from_above_it_never_goes_through_a_wall_or_the_floor(string name)
    {
        Squeezed squeezed = new(name);
        squeezed.Fight();
        squeezed.Run(12, hits: true);

        Assert.DoesNotContain(squeezed.Entries(WorldArcs.InsideEventName), entry => entry.Contains("went through", StringComparison.Ordinal));
    }

    [Theory]
    [MemberData(nameof(Flying))]
    public void Its_wreck_falls_onto_the_floor_and_not_through_it(string name)
    {
        Squeezed squeezed = new(name);
        squeezed.Fight();
        squeezed.Run(0.2, hits: false);
        squeezed.Kill();
        squeezed.Run(12, hits: true);

        Assert.DoesNotContain(squeezed.Entries(WorldArcs.InsideEventName), entry => entry.Contains("went through", StringComparison.Ordinal));
    }

    [Fact]
    public void What_it_overlaps_is_logged_once_with_where_it_is()
    {
        Squeezed squeezed = new(Arcs.Rocketeer.Name);
        squeezed.Fight();
        squeezed.Run(6, hits: false);

        string entry = Assert.Single(squeezed.Entries(WorldArcs.InsideEventName));
        Assert.Contains("rocketeer", entry, StringComparison.Ordinal);
        Assert.Contains("at (100", entry, StringComparison.Ordinal);
        Assert.Contains("overlaps SM_Wall by 30 cm", entry, StringComparison.Ordinal);
    }

    private sealed class Squeezed
    {
        private readonly WorldArcs _arcs;
        private readonly WorldArc _arc;
        private int _frame;

        public Squeezed(string name)
        {
            ArcClass type = TestGameData.Raid.ArcMovement.Keys.Single(arc => arc.Name == name);
            CollisionWorld world = World(TestGameData.Raid.ArcMovement[type].BodyRadius);
            ScriptedPlayer session = new();
            _arcs = new WorldArcs(session.Raid.State.Replication, session.Raid.Imports, TestGameData.Raid.ArcMovement, world, TestGameData.Raid.ArcDamage, 0,
                TestGameData.Raid.ArcAwareness)
            {
                Players = () =>
                [
                    new ArcSensedPlayer(Target, s_at with { X = s_at.X + 1500 }, default, CharacterStance.Stand, false, LocoMode.Still, null) { Status = PlayerStateStatus.Alive },
                ],
            };
            _arc = _arcs.Spawn(type, s_at, default)!;
        }

        public void Fight() => Assert.True(_arcs.ForceAlertness(_arc, new ArcForcedAlertness(ArcAiState.Combat, Target)));

        public void Kill() => Assert.True(_arcs.Kill(_arc));

        public IReadOnlyList<string> Entries(string name) => [.. _arcs.DamageEvents.Where(entry => entry.Name == name).Select(entry => entry.Entry)];

        public void Run(double seconds, bool hits)
        {
            for (int end = _frame + (int)Math.Round(seconds / Step); _frame < end;)
            {
                _frame++;
                if (hits && _frame % 15 == 0)
                {
                    Vector3D at = _arcs.Pose(_arc).Location;
                    _arcs.ApplyBulletHit(_arc, at, new Vector3D(0.3, 0.3, -1), ForceMagnitude.VeryHeavy);
                }

                _arcs.Advance(_frame * Step);
            }
        }

        // The two walls beside it, the floor and the roof.
        private static CollisionWorld World(double radius)
        {
            MapCollisionBuilder builder = SyntheticMaps.Builder();
            int cell = builder.AddCell("/Game/Cell", []);
            const float Thin = 10;
            const float Wide = 3000;
            foreach (int side in (int[])[-1, 1])
            {
                Add("SM_Wall", new Vector3(Wide, Thin, Wide), s_at with { Y = s_at.Y + (side * (radius - Squeeze + Thin)) });
                Add(side < 0 ? "SM_Floor" : "SM_Roof", new Vector3(Wide, Wide, Thin), s_at with { Z = s_at.Z + (side * (radius + Room + Thin)) });
            }

            return new CollisionWorld(builder.Build());

            void Add(string name, Vector3 half, Vector3D at) =>
                builder.AddPlacement(builder.AddBody(SyntheticMaps.Body($"/Game/Test/{name}.{name}", boxes: [SyntheticMaps.Box(half)]) with { TraceFlag = CollisionTraceFlag.SimpleAsComplex }),
                    cell, SyntheticMaps.At(at.X, at.Y, at.Z), CollisionChannelMask.Of(GameCollisionChannels.Minion));
        }
    }
}
