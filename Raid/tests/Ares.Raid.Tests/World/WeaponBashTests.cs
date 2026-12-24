using System.Numerics;
using Ares.Common.Game.Skills;
using Ares.Common.Maps;
using Ares.Raid.Tests.World.Collision;
using Ares.Raid.World.Actors;
using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;

namespace Ares.Raid.Tests.World;

/// <summary>The bash of a gun in hand: when it runs, what it keeps its holder from, where it goes and what it hits.</summary>
public sealed class WeaponBashTests
{
    private const string Rifle = "DA_Item_AssaultRifle_LowTier_01";

    // The frame the bash is pressed on, long after the gun was drawn.
    private const uint Press = 100;

    // Ticks from the press to each phase of the rifle's bash (0.37, 0.1 and 0.4 seconds).
    private const uint Hits = 12;
    private const uint Back = 15;
    private const uint Over = 27;

    private const ulong Skill = 1UL << WeaponBashProtocol.SkillDownBit;

    private static readonly Vector3D s_ahead = new(1, 0, 0);

    [Fact]
    public void A_bash_winds_up_hits_once_and_the_next_one_starts_after_it()
    {
        RaidWeapons weapons = Armed(out _);
        Dictionary<uint, BashMovement?> movement = [];
        Dictionary<uint, (ulong, ulong, ulong)> nodes = [];
        List<uint> strokes = [];
        for (uint frame = FirearmRig.Drawn + 1; frame <= Press + Over + 5; frame++)
        {
            // Pressed again while it runs, and held.
            ulong flags = frame is Press or Press + 5 or Press + Over + 1 ? Skill : 0;
            weapons.Apply(new WeaponInput(frame, flags, 0, 0), bashAim: s_ahead);
            movement[frame] = weapons.TakeHeldItem().Bash;
            nodes[frame] = (FirearmRig.Read(weapons, WeaponBashProtocol.PhaseField, frame), FirearmRig.Read(weapons, WeaponBashProtocol.StartTimeField, frame),
                FirearmRig.Read(weapons, WeaponBashProtocol.HitTimeField, frame));
            if (weapons.TakeBash() is not { } stroke)
            {
                continue;
            }

            Assert.Equal((15.0, s_ahead), (stroke.Attack.Damage, stroke.Direction));
            Assert.Null(weapons.TakeBash());
            strokes.Add(frame);
            if (frame == Press + Hits + 1)
            {
                weapons.LandBash();
            }
        }

        Assert.Equal(new BashMovement(true, false, false, 0), movement[Press - 1]);
        Assert.Equal(new BashMovement(true, true, false, 20), movement[Press]);
        Assert.Equal(new BashMovement(false, true, false, 0), movement[Press + Hits - 1]);
        Assert.Equal(new BashMovement(false, true, true, 0), movement[Press + Hits]);
        Assert.Equal(new BashMovement(false, true, true, 0), movement[Press + Over - 1]);
        Assert.Equal(new BashMovement(false, false, false, 0), movement[Press + Over]);
        Assert.Equal(new BashMovement(true, true, false, 20), movement[Press + Over + 1]);
        // It hits nothing more once it has hit.
        Assert.Equal([Press + Hits, Press + Hits + 1], strokes);

        const ulong None = PawnSlideState.TimeBias - 1;
        const ulong Started = PawnSlideState.TimeBias + (Press * PawnBlackboard.TimePerTick);
        Assert.Equal(((ulong)MeleeAttackPhase.Idle, None, None), nodes[Press - 1]);
        Assert.Equal(((ulong)MeleeAttackPhase.WindUp, Started, None), nodes[Press]);
        Assert.Equal(((ulong)MeleeAttackPhase.Damage, Started, None), nodes[Press + Hits]);
        const ulong Hit = Started + ((Hits + 1) * PawnBlackboard.TimePerTick);
        Assert.Equal(((ulong)MeleeAttackPhase.Recovery, Started, Hit), nodes[Press + Back]);
        Assert.Equal(((ulong)MeleeAttackPhase.Idle, Started, Hit), nodes[Press + Over]);
    }

    [Fact]
    public void Every_gun_s_node_has_the_bash_at_its_own_fields()
    {
        foreach (FirearmNodeLayout layout in FirearmNodes.ByScriptClass.Values)
        {
            IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[layout.Descriptor].Fields;
            Assert.IsType<PendulumQuaternionField>(fields[layout.Field(WeaponBashProtocol.DirectionField)]);
            Assert.Equal((PawnSlideState.TimeBias - 1, PawnSlideState.TimeBias - 1, (ulong)MeleeAttackPhase.Idle),
                (Default(fields, layout, WeaponBashProtocol.StartTimeField), Default(fields, layout, WeaponBashProtocol.HitTimeField), Default(fields, layout, WeaponBashProtocol.PhaseField)));
        }
    }

    private static ulong Default(IReadOnlyList<PendulumField> fields, FirearmNodeLayout layout, int plain) => ((PendulumScalarField)fields[layout.Field(plain)]).Default;

    [Fact]
    public void The_bash_in_the_node_goes_the_way_of_the_aim_but_while_it_hits()
    {
        RaidWeapons weapons = Armed(out _);
        FirearmRig.Run(weapons, FirearmRig.Drawn + 1, Press - 1, 0);
        Vector3D aside = new(0, 1, 0);
        for (uint frame = Press; frame <= Press + Back; frame++)
        {
            weapons.Apply(new WeaponInput(frame, frame == Press ? Skill : 0, 0, 0), bashAim: frame >= Press + Hits ? aside : s_ahead);
            Assert.Equal(frame >= Press + Back ? Math.PI / 2 : 0, Yaw(frame), 0.01);
        }

        return;

        double Yaw(uint frame)
        {
            PendulumVariable node = weapons.ObservedVariables(frame, SnapHookUse.None).Single(variable => variable.Slot == WeaponProtocol.FirstWeaponSlot);
            PendulumQuaternionField field = (PendulumQuaternionField)PendulumRegistry.Descriptors[node.DescriptorId].Fields[WeaponBashProtocol.DirectionField];
            byte[] value = PendulumCodec.Default.Value(node.DescriptorId, node.Values);
            return PendulumRotations.Yaw(PendulumCodec.Quaternion(field, value), field);
        }
    }

    [Fact]
    public void Only_a_character_with_the_skill_bashes_and_only_while_nothing_keeps_it_from_it()
    {
        RaidWeapons unskilled = Armed(out _, skilled: false);
        RaidWeapons blocked = Armed(out _);
        for (uint frame = FirearmRig.Drawn + 1; frame <= Press + 5; frame++)
        {
            WeaponInput input = new(frame, frame == Press ? Skill : 0, 0, 0);
            unskilled.Apply(input, bashAim: s_ahead);
            blocked.Apply(input, mood: new MoodInput { FireBlocked = true }, bashAim: s_ahead);
            Assert.Null(unskilled.HeldItem.Bash);
            Assert.Equal(new BashMovement(false, false, false, 0), blocked.HeldItem.Bash);
        }
    }

    [Fact]
    public void A_gun_that_bashes_neither_fires_nor_aims_and_one_that_fires_does_not_bash()
    {
        RaidWeapons weapons = Armed(out _);
        FirearmRig.Run(weapons, FirearmRig.Drawn + 1, Press - 1, 0);
        for (uint frame = Press; frame <= Press + Over; frame++)
        {
            ulong trigger = frame < Press + 5 ? 0 : FirearmRig.Fire | (frame == Press + 5 ? FirearmRig.Pressed : 0);
            weapons.Apply(new WeaponInput(frame, trigger | (frame == Press ? Skill : 0), 0, 0), bashAim: s_ahead);
            Assert.Equal(0, weapons.ShotsFired);
            Assert.Equal(frame == Press, weapons.HeldItem.ZoomAllowed);
        }

        RaidWeapons firing = Armed(out _);
        FirearmRig.Run(firing, FirearmRig.Drawn + 1, Press - 1, 0);
        firing.Apply(new WeaponInput(Press, FirearmRig.Fire | FirearmRig.Pressed, 0, 0), bashAim: s_ahead);
        firing.Apply(new WeaponInput(Press + 1, FirearmRig.Fire | Skill, 0, 0), bashAim: s_ahead);
        Assert.Equal(1, firing.ShotsFired);
        Assert.Equal(new BashMovement(false, false, false, 0), firing.HeldItem.Bash);
    }

    [Theory]
    [InlineData(Rifle)]
    // Loads its rounds one by one.
    [InlineData("DA_Item_Shotgun_PumpAction_01")]
    public void A_bash_cancels_a_reload(string name)
    {
        RaidWeapons weapons = Armed(out RaidInventory inventory, name);
        ContainerItem gun = inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!;
        Assert.True(inventory.SetChamber(gun.Id, 0, consumeReserve: false));
        FirearmRig.Run(weapons, FirearmRig.Drawn + 1, Press - 4, 0);
        FirearmRig.Run(weapons, Press - 3, Press - 1, FirearmRig.Reload);
        Assert.True(weapons.HeldItem.Reloading);

        weapons.Apply(new WeaponInput(Press, Skill, 0, 0), bashAim: s_ahead);

        Assert.False(weapons.HeldItem.Reloading);
        Assert.True(weapons.HeldItem.Bash is { Running: true });
        FirearmRig.Run(weapons, Press + 1, Press + Over, 0);
        Assert.Equal(0, FirearmRig.Loaded(inventory, gun).AmmoInClip);
    }

    [Theory]
    // The camera behind and above the shoulder: the point ahead of it is as far as the bash reaches from where it starts.
    [InlineData(0, 0)]
    [InlineData(90, 30)]
    [InlineData(-45, -60)]
    // Steeper than the bash follows.
    [InlineData(0, 89)]
    [InlineData(0, -89)]
    public void A_bash_goes_to_what_the_camera_looks_at(double yaw, double pitch)
    {
        const double Origin = 142;
        Vector3D camera = new(-150, 60, 170);
        Vector3D direction = WeaponAim.Bash(camera, Origin, double.DegreesToRadians(yaw), double.DegreesToRadians(pitch));

        // From where the bash starts to the camera, and on to the point it looks at.
        Vector3D eye = new Rotator(0, yaw, 0).Rotate(camera with { Z = camera.Z - Origin });
        Vector3D facing = new Rotator(Math.Clamp(pitch, -80, 70), yaw, 0).Rotate(s_ahead);
        double reach = 150 + Length(eye);
        Vector3D target = new(eye.X + (facing.X * reach), eye.Y + (facing.Y * reach), eye.Z + (facing.Z * reach));
        double length = Length(target);
        AssertNear(new Vector3D(target.X / length, target.Y / length, target.Z / length), direction);
        // A camera where the bash starts leaves the aim.
        AssertNear(s_ahead, WeaponAim.Bash(new Vector3D(0, 0, Origin), Origin, 0, 0));
        return;

        static double Length(Vector3D vector) => Math.Sqrt((vector.X * vector.X) + (vector.Y * vector.Y) + (vector.Z * vector.Z));

        static void AssertNear(Vector3D expected, Vector3D actual)
        {
            Assert.Equal(expected.X, actual.X, 1e-6);
            Assert.Equal(expected.Y, actual.Y, 1e-6);
            Assert.Equal(expected.Z, actual.Z, 1e-6);
        }
    }

    [Theory]
    [InlineData(80, 180, true)]
    [InlineData(140, 90, false)]
    public void A_bash_hits_the_nearest_target_only(double player, double arc, bool playerHit)
    {
        ScriptedPlayer session = Raid();
        Vector3D feet = new(0, 0, 30000);
        MeleePose pose = new(feet, Low: false, Yaw: 0, Pitch: 0);
        BashStroke bash = new(Attack(), s_ahead);
        Assert.False(session.Raid.MeleeHits.Bash(session.Member, bash, pose));

        ScriptedPlayer victim = new(session, 43);
        victim.Possess();
        victim.Settle(30, 100, feet with { X = player });
        ArcHealth health = Arc(session, feet with { X = arc, Z = feet.Z + 142 });
        Assert.True(session.Raid.MeleeHits.Bash(session.Member, bash, pose));
        Assert.Equal((playerHit ? 1 : 0, !playerHit), (victim.Member.Hits.Since(0).Count, Taken(health) > 0));
        // Neither is behind the attacker.
        Assert.False(session.Raid.MeleeHits.Bash(session.Member, bash with { Direction = new Vector3D(-1, 0, 0) }, pose));
    }

    [Theory]
    [InlineData(PlacementFlags.BlocksClimbable, false)]
    [InlineData(PlacementFlags.BlocksPawn, true)]
    public void A_bash_does_not_hit_through_a_wall(PlacementFlags flags, bool hits)
    {
        Vector3D feet = new(0, 0, 30000);
        MapCollisionBuilder builder = SyntheticMaps.Builder();
        int cell = builder.AddCell("/Game/Cell", []);
        CollisionBody box = SyntheticMaps.Body("wall", boxes: [SyntheticMaps.Box(new Vector3(2, 1000, 200))]);
        builder.AddPlacement(builder.AddBody(box), cell, SyntheticMaps.At(20, 0, feet.Z), flags);
        ScriptedPlayer session = new(collision: builder.Build());
        session.Possess();
        ArcHealth health = Arc(session, feet with { X = 140, Z = feet.Z + 142 });

        Assert.Equal(hits, session.Raid.MeleeHits.Bash(session.Member, new BashStroke(Attack(), s_ahead), new MeleePose(feet, false, 0, 0)));
        Assert.Equal(hits, Taken(health) > 0);
    }

    [Fact]
    public void A_bash_lands_from_the_client_s_input()
    {
        ScriptedPlayer session = Raid();
        Vector3D feet = session.Member.Spawn.Location;
        double now = 100;
        for (uint latest = 33; latest <= 39; latest += 3)
        {
            Step(latest - 3, latest, 0);
        }

        RaidInventory inventory = session.Member.Inventory;
        session.Equip(40, session.Player.HeldItems[inventory.Containers[inventory.Loadout].Items[InventoryBlackboard.Firearm1Slot]!.Id], 1);
        for (uint latest = 42; latest <= 120; latest += 3)
        {
            Step(latest - 3, latest, 0);
        }

        // Around the character, so that the bash meets it whichever way it goes.
        ArcHealth health = Arc(session, feet with { Z = feet.Z + 150 });
        Step(120, 121, Skill);
        for (uint frame = 122; frame <= 121 + Over; frame++)
        {
            // The raid applies an input with the one after it.
            Step(frame - 1, frame, 0);
            Assert.Equal(frame - 1 >= 121 + Hits, Taken(health) > 0);
        }

        double resistance = TestGameData.Raid.ArcDamage.Resistance(health.Model.Parts[health.Model.FramePartId].ResistanceGroup, ArcDamageType.Melee);
        Assert.Equal(15 * (1 - resistance), Taken(health), 1e-3);
        return;

        void Step(uint from, uint to, ulong flags)
        {
            session.AcknowledgeSent();
            session.Input(from, to, position: feet, weaponFlags: flags);
            session.Service(now += 0.05);
        }
    }

    private static RaidWeapons Armed(out RaidInventory inventory, string name = Rifle, bool skilled = true)
    {
        (inventory, _, _) = FirearmRig.Armed(name, 40);
        RaidWeapons weapons = new(inventory, TestGameData.Data) { CanBash = skilled };
        weapons.Apply(new WeaponInput(FirearmRig.Drawn, 0, 0, 0));
        return weapons;
    }

    private static ScriptedPlayer Raid()
    {
        SkillRank bash = PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.FirearmBash));
        ScriptedPlayer session = new(loadout: WeaponTests.WithWeapons() with { Skills = [bash] });
        session.Possess();
        return session;
    }

    private static MeleeAttackDefinition Attack() => TestGameData.Items.Bashes[checked((ushort)TestGameData.Data.Items.ByTechnicalName[Rifle].UsableIndex)];

    private static ArcHealth Arc(ScriptedPlayer session, Vector3D at) => session.Raid.Arcs.Health(session.Raid.Arcs.Spawn(Arcs.Wasp, at, default)!)!;

    private static double Taken(ArcHealth health) => health.Model.Parts[health.Model.FramePartId].MaxHealth - health.Health[health.Model.FramePartId];
}
