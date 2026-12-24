using Ares.Raid.World.Enemies;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.Tests.World;

/// <summary>Attacks with the Raider Tool and bashes with a gun as they come from the client's input, packet by packet.</summary>
public sealed class MeleeInputTests
{
    private const double ToolCost = 30;
    private const double BashCost = 20;

    // The tool hits from 15 ticks after its press on and the rifle from 12 on; both are done long before this many.
    private const int Done = 50;

    /// <summary>What ends a raider's attack.</summary>
    public enum Interruption
    {
        /// <summary>They go down.</summary>
        Down,

        /// <summary>They die at once.</summary>
        Death,

        /// <summary>A shock stuns them.</summary>
        Stun,

        /// <summary>An ARC holds on to them.</summary>
        Grab,
    }

    public static TheoryData<bool, Interruption> Interruptions
    {
        get
        {
            TheoryData<bool, Interruption> data = [];
            foreach (Interruption interruption in Enum.GetValues<Interruption>())
            {
                data.Add(false, interruption);
                data.Add(true, interruption);
            }

            return data;
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 3)]
    [InlineData(false, 8)]
    [InlineData(true, 0)]
    [InlineData(true, 3)]
    [InlineData(true, 8)]
    public void An_attack_costs_its_stamina_once_whatever_input_is_lost_after_it(bool bash, uint lost)
    {
        Fighter fighter = new(bash);
        double before = fighter.Stamina;
        uint pressed = fighter.Press();
        fighter.Step(lost);
        PaidOnce();

        if (lost != 3)
        {
            return;
        }

        // The lost frames arrive after all, so that their ticks run again.
        fighter.Session.Input(pressed, pressed + 3, position: fighter.Feet);
        fighter.Step();
        PaidOnce();
        return;

        // Some of it may have come back already; a second payment would come to more than the first.
        void PaidOnce()
        {
            double cost = bash ? BashCost : ToolCost;
            Assert.InRange(before - fighter.Stamina, cost / 2, cost + 1e-3);
        }
    }

    [Theory]
    [MemberData(nameof(Interruptions))]
    public void An_attack_ends_without_a_hit_when_its_owner_goes_down_dies_is_stunned_or_held(bool bash, Interruption interruption)
    {
        Fighter fighter = new(bash);
        // Around the character, so that an attack meets it whichever way it goes.
        ArcHealth arc = fighter.Arc(fighter.Feet with { Z = fighter.Feet.Z + 150 });
        fighter.Press();
        fighter.Steps(5);
        Assert.True(fighter.Attacking);

        RaidPlayer member = fighter.Session.Member;
        double now = fighter.Session.Raid.WorldSeconds(fighter.Now);
        Assert.True(interruption switch
        {
            Interruption.Down => member.Vitals.Down(),
            Interruption.Death => member.Vitals.Kill(),
            Interruption.Stun => member.Electrification.Electrify(now),
            Interruption.Grab => member.Grabs.Grab(1, now),
            _ => false,
        });
        fighter.Step();
        Assert.False(fighter.Attacking);
        fighter.Steps(Done);
        Assert.False(fighter.Attacking);
        Assert.Equal(0, Taken(arc));
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(false, 3)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    [InlineData(true, 3)]
    public void An_attack_hits_the_player_and_the_arc_it_reaches_the_way_the_character_looks(bool bash, int turn)
    {
        double yaw = turn * Math.PI / 2;
        Fighter fighter = new(bash, yaw);
        ScriptedPlayer ahead = fighter.Other(43, fighter.Ahead(110));
        ScriptedPlayer behind = fighter.Other(44, fighter.Ahead(-110));
        ScriptedPlayer beyond = fighter.Other(45, fighter.Ahead(500));
        fighter.Attack();

        Assert.Single(ahead.Member.Hits.Since(0));
        Assert.Empty(behind.Member.Hits.Since(0));
        Assert.Empty(beyond.Member.Hits.Since(0));

        Fighter hunter = new(bash, yaw);
        (ArcHealth near, ArcHealth back, ArcHealth far) = (Arc(120), Arc(-200), Arc(700));
        hunter.Attack();
        Assert.True(Taken(near) > 0);
        Assert.Equal((0.0, 0.0), (Taken(back), Taken(far)));
        return;

        ArcHealth Arc(double distance)
        {
            Vector3D at = hunter.Ahead(distance);
            return hunter.Arc(at with { Z = at.Z + 100 });
        }
    }

    [Fact]
    public void One_attack_hits_every_target_it_reaches_once()
    {
        Fighter fighter = new(bash: false);
        ScriptedPlayer first = fighter.Other(43, fighter.Ahead(110));
        ScriptedPlayer second = fighter.Other(44, fighter.Ahead(130));
        ArcHealth arc = fighter.Arc(fighter.Ahead(120) with { Z = fighter.Feet.Z + 100 });
        fighter.Attack();

        PlayerHitReport[] hits = [Assert.Single(first.Member.Hits.Since(0)), Assert.Single(second.Member.Hits.Since(0))];
        Assert.All(hits, hit => Assert.Equal(25, hit.Outcome.RawDamage));
        double resistance = TestGameData.Raid.ArcDamage.Resistance(arc.Model.Parts[arc.Model.FramePartId].ResistanceGroup, ArcDamageType.Melee);
        Assert.Equal(25 * (1 - resistance), Taken(arc), 1e-3);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void An_attack_misses_a_player_who_leaves_while_it_winds_up(bool bash, bool extracts)
    {
        Fighter fighter = new(bash);
        ScriptedPlayer target = fighter.Other(43, fighter.Ahead(110));
        fighter.Press();
        fighter.Steps(5);
        if (extracts)
        {
            Assert.Equal(AdminRefusal.None, target.Channels.Extract());
            target.Service(fighter.Now);
            Assert.True(target.Member.Departed);
        }
        else
        {
            fighter.Move(target, fighter.Ahead(500));
        }

        fighter.Steps(Done);
        Assert.Empty(target.Member.Hits.Since(0));
    }

    private static double Taken(ArcHealth health) => health.Model.Parts[health.Model.FramePartId].MaxHealth - health.Health[health.Model.FramePartId];

    // A raider with the Raider Tool or a rifle in hand, and the skill to bash with it.
    private sealed class Fighter
    {
        private const ulong Allowed = 1UL << WeaponProtocol.AllowPrimaryBit;

        private readonly bool _bash;
        private readonly Dictionary<ScriptedPlayer, uint> _others = [];
        private uint _frame;

        public Fighter(bool bash, double yaw = 0)
        {
            _bash = bash;
            Session = new ScriptedPlayer(loadout: WeaponTests.WithWeapons() with { Skills = [PlayerSkillTests.Highest(PlayerSkillTests.Skill(GameNames.SkillTags.FirearmBash))] }) { Yaw = yaw };
            Session.Possess();
            Feet = Session.Member.Spawn.Location;
            // The client can ask for an item only once it has the item's object.
            (_frame, Now) = Session.Settle(30, 100, Feet);
            RaidInventory inventory = Session.Member.Inventory;
            int slot = bash ? InventoryBlackboard.Firearm1Slot : InventoryBlackboard.MeleeSlot;
            Session.Equip(_frame + 1, Session.Player.HeldItems[inventory.Containers[inventory.Loadout].Items[slot]!.Id], 1);
            for (int step = 0; step < 30; step++)
            {
                Step(2);
            }

            Assert.Equal(bash, Session.Member.Weapons.HeldItem.Melee is null);
        }

        public ScriptedPlayer Session { get; }

        public Vector3D Feet { get; }

        public double Now { get; private set; }

        public double Stamina => Session.Channels.SimulatedCharacter!.Value.Stamina.Stamina;

        public bool Attacking => _bash ? Session.Member.Weapons.HeldItem.Bash is { Running: true } : Session.Member.Weapons.Swing.Phase != MeleeAttackPhase.Idle;

        public Vector3D Ahead(double distance) => Feet with { X = Feet.X + (distance * Math.Cos(Session.Yaw!.Value)), Y = Feet.Y + (distance * Math.Sin(Session.Yaw!.Value)) };

        public ArcHealth Arc(Vector3D at) => Session.Raid.Arcs.Health(Session.Raid.Arcs.Spawn(Arcs.Wasp, at, default)!)!;

        public ScriptedPlayer Other(long id, Vector3D feet)
        {
            ScriptedPlayer other = new(Session, id);
            other.Possess();
            (_others[other], _) = other.Settle(30, Now, feet);
            return other;
        }

        public void Move(ScriptedPlayer other, Vector3D feet)
        {
            for (int step = 0; step < 2; step++)
            {
                other.Input(_others[other], _others[other] + 3, position: feet);
                _others[other] += 3;
            }
        }

        // The control of the attack goes down with the next frame, which the raid applies with the one after it.
        public uint Press()
        {
            Send(_frame + 1, _bash ? 1UL << WeaponBashProtocol.SkillDownBit : Allowed | (1UL << WeaponProtocol.FirePressedBit) | (1UL << WeaponProtocol.FireDownBit));
            return _frame;
        }

        // Presses, and lets the attack run to its end.
        public void Attack()
        {
            Press();
            Steps(Done);
        }

        public void Steps(int count)
        {
            for (int step = 0; step < count; step++)
            {
                Step();
            }
        }

        // A packet, which carries at most the last three frames: the ones before them are lost.
        public void Step(uint lost = 0) => Send(_frame + (lost == 0 ? 1 : lost + 3), Allowed);

        // The raid's clock goes on by at least the time the frames take.
        private void Send(uint latest, ulong flags)
        {
            Session.AcknowledgeSent();
            Session.Input(_frame, latest, position: Feet, weaponFlags: flags);
            Session.Service(Now += Math.Max(0.05, (latest - _frame) * PawnBlackboard.TickSeconds));
            _frame = latest;
        }
    }
}
