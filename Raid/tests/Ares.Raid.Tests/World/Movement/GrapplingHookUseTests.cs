using System.Numerics;
using Ares.Raid.World.Collision;
using Ares.Raid.World.Movement;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Pendulum;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World.Movement;

/// <summary>
/// The Grappling Hook in a player's movement: the aim, the throw, the rope and the swing on it, following a scripted client
/// that says of its hook what the game's client says.
/// </summary>
public sealed class GrapplingHookUseTests
{
    private const uint Start = 30;
    private const uint Press = Start + 10;
    private const uint Release = Press + 10;
    private const double Ceiling = 900;
    private const double Rise = 4;

    // Ticks from the start of a hook's way back until it is in hand: the delay and the way itself.
    private static readonly uint s_back = (uint)Math.Round((GrapplingHookParameters.RetractDelay + GrapplingHookParameters.RetractDuration) / PawnBlackboard.TickSeconds);

    // A floor, with and without a ceiling to hook on to.
    private static readonly (Vector3D Center, Vector3 HalfExtents) s_floor = (new Vector3D(0, 0, -10), new Vector3(3000, 3000, 10));
    private static readonly CollisionWorld s_hall = ScriptedClient.World(s_floor, (new Vector3D(0, 0, Ceiling + 10), new Vector3(3000, 3000, 10)));
    private static readonly CollisionWorld s_field = ScriptedClient.World(s_floor);

    // When the client's hook is in which state: it aims from the press to the release and swings from Climb to Jump.
    private sealed record Plan(uint Attach, uint Back, uint? Climb = null, uint? Jump = null, uint? Secondary = null, uint LetGo = Release)
    {
        public uint Stowed => Back + s_back;
    }

    [Fact]
    public void A_hook_thrown_at_the_ceiling_holds_on_is_climbed_and_comes_back_after_a_jump_off_its_rope()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 41, attach + 10, attach + 40);
        Dictionary<uint, CharacterState> states = Play(plan, s_hall);

        Assert.False(states[Press - 1].GrapplingHook.Busy);
        Assert.All(Between(states, Press, Release - 1), state => Assert.Equal((true, false), (state.GrapplingHook.Used, state.GrapplingHook.Hook.Thrown)));
        // The hook leaves on the tick the primary use is let go, and flies on that tick already.
        GrappleHookState thrown = states[Release].GrapplingHook.Hook;
        Assert.Equal((true, (int)Release), (thrown.Thrown, thrown.CreatedTick));
        Assert.True(thrown.Position.Z > PlayerStartCapsule.Group.HalfHeight + GrapplingHookParameters.ThrowHeight + 50);
        Assert.All(Between(states, Release, attach - 1), state => Assert.Equal((true, false), (state.GrapplingHook.Hook.Committed, state.GrapplingHook.Hook.Attached)));

        // It holds on just under the ceiling; the raider stands on until they climb.
        Assert.True(states[attach].GrapplingHook.Hook.Attached);
        Assert.Equal(Ceiling - GrapplingHookParameters.SurfaceOffset, states[attach].GrapplingHook.Hook.Position.Z, 1);
        Assert.Equal(Ceiling - GrapplingHookParameters.RopeAnchorOffset, states[attach].GrapplingHook.Rope.Pivot.Z, 1);
        Assert.All(Between(states, attach, plan.Climb!.Value - 1), state => Assert.Equal((null, CharacterStance.Stand), (state.GrapplingHook.Swing, state.MovementStance)));

        List<CharacterState> swing = Between(states, plan.Climb.Value, plan.Jump!.Value - 1);
        ulong swinging = TestGameData.Data.Names.GraphFlags.Swinging;
        Assert.All(swing, state =>
        {
            Assert.NotNull(state.GrapplingHook.Swing);
            Assert.Equal(swinging, state.GraphFlags(TestGameData.Data) & swinging);
            Assert.Equal((SwingParameters.ActionStance, SwingParameters.ActionLocomotion), (state.Stance, state.Locomotion));
        });
        // The client's reports carry the raider up; the rope gets shorter with them.
        Assert.Equal(Report(plan, plan.Jump.Value).Z, swing[^1].Position.Z, 0);
        Assert.True(swing[^1].GrapplingHook.RopeLength < swing[0].GrapplingHook.RopeLength - 50);

        CharacterState jumped = states[plan.Jump.Value];
        Assert.Null(jumped.GrapplingHook.Swing);
        Assert.True(jumped.GrapplingHook is { LetGo: true, Hook.Attached: true });
        Assert.Equal(0UL, states[plan.Jump.Value + 1].GraphFlags(TestGameData.Data) & swinging);

        // The hook comes back from the next tick on, and counts as used once when it is in hand.
        Assert.Equal(0, states[plan.Stowed].GrapplingHook.Detaches);
        Assert.All(Between(states, plan.Back, plan.Stowed - 1), state => Assert.True(state.GrapplingHook.Hook.Retracting));
        Assert.All(Between(states, Press, plan.Stowed - 1), state => Assert.True(state.GrapplingHook.Busy));
        Assert.False(states[plan.Stowed + 1].GrapplingHook.Busy);
        Assert.Equal(1, states[plan.Stowed + 1].GrapplingHook.Detaches);
    }

    [Fact]
    public void A_raider_who_drops_to_the_ground_on_the_rope_lands_heavily_and_swings_no_more()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 200, attach + 10, attach + 199);
        const double Top = 800;
        uint dropped = plan.Climb!.Value + 40;
        List<CharacterState> states = Fall(Movement(s_hall));

        CharacterState landed = states.First(state => state.Landing is not null);
        Assert.NotNull(states.Single(state => state.Frame == landed.Frame - 1).GrapplingHook.Swing);
        Assert.Null(landed.GrapplingHook.Swing);
        Assert.InRange(landed.Landing!.Value.FallHeight, Top - 100, Top + 100);
        Assert.InRange(states.Count(state => state.Landing is not null), 10, 60);

        // Told a little later that the fall was fatal, the same landing plays out with the raider down.
        PlayerMovement told = Movement(s_hall);
        List<CharacterState> fatal = Fall(told, packet => SnapHookUseTests.TellFatal(told, packet, landed.Frame + 3, landed.Frame));
        CharacterState down = fatal.Single(state => state.Frame == landed.Frame);
        Assert.True(down is { Landing.Fatal: true, GrapplingHook.Swing: null });
        Assert.Equal(CharacterStance.Dbno, down.Stance);
        Assert.DoesNotContain(fatal, state => state.Downed?.Stage == DownedStage.Dying);
        return;

        List<CharacterState> Fall(PlayerMovement movement, Action<uint>? delivered = null) => ScriptedClient.Deliver(movement,
            frame => Frame(new Vector3D(0, 0, Height(frame)), Controls(plan, frame)), ScriptedClient.InOrder(Start + 3, dropped + 60), delivered, heldItems: Held(Press, plan.Climb));

        double Height(uint frame)
        {
            double fallen = frame <= dropped ? 0 : AirMovementParameters.FallAcceleration * PawnBlackboard.TickSeconds * PawnBlackboard.TickSeconds * (frame - dropped) * (frame - dropped + 1) / 2;
            double climbed = frame <= plan.Climb!.Value ? 0 : Math.Min((frame - plan.Climb.Value) * Top / 40, Top);
            return Math.Max(0, climbed - fallen);
        }
    }

    [Fact]
    public void Throws_whose_frames_arrive_late_are_simulated_again_into_the_same_states()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 41, attach + 10, attach + 40);
        Dictionary<uint, CharacterState> inOrder = Play(plan, s_hall);
        List<uint> packets = [.. ScriptedClient.InOrder(Start + 3, Release - 1), Release + 3, Release + 4, Release + 5, Release, Release + 1, Release + 2,
            .. ScriptedClient.InOrder(Release + 6, plan.Stowed + 10)];
        Dictionary<uint, CharacterState> late = Play(plan, s_hall, packets: packets);
        Assert.All(Between(late, Release, plan.Stowed), state => Assert.Equal(inOrder[state.Frame].GrapplingHook, state.GrapplingHook));
    }

    [Fact]
    public void A_secondary_use_cancels_an_aim_without_a_throw()
    {
        const uint Cancel = Press + 5;
        Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(Movement(s_hall), frame => Frame(default, frame switch
        {
            Press => Weapon(true, false, WeaponProtocol.FireDownBit, WeaponProtocol.FirePressedBit),
            > Press and < Cancel => Weapon(true, true, WeaponProtocol.FireDownBit),
            Cancel => Weapon(true, true, WeaponProtocol.FireDownBit, WeaponProtocol.SecondaryDownBit),
            > Cancel and < Release => Weapon(true, false, WeaponProtocol.FireDownBit),
            _ => Weapon(true, false),
        }), ScriptedClient.InOrder(Start + 3, Release + 20), heldItems: Held(Press)).ToDictionary(state => state.Frame);

        Assert.True(states[Cancel - 1].GrapplingHook.Used);
        Assert.All(Between(states, Cancel, Release + 15), state => Assert.False(state.GrapplingHook.Busy));
        Assert.Equal(0, states[Release + 15].GrapplingHook.Detaches);
    }

    [Fact]
    public void A_worn_out_hook_is_neither_aimed_nor_thrown()
    {
        Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(Movement(s_hall),
            frame => Frame(default, frame is >= Press and < Release ? Weapon(false, false, WeaponProtocol.FireDownBit) : Weapon(false, false)),
            ScriptedClient.InOrder(Start + 3, Release + 20), heldItems: Held(Press, usable: false)).ToDictionary(state => state.Frame);
        Assert.All(states.Values, state => Assert.False(state.GrapplingHook.Busy));
    }

    [Fact]
    public void A_hook_that_finds_nothing_comes_back_without_wear()
    {
        // Straight up it stays within the rope and falls back until its longest flight is over.
        uint miss = Release + (uint)Math.Ceiling(GrapplingHookParameters.MaxFlightDuration / PawnBlackboard.TickSeconds);
        Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(Movement(s_field), frame => Frame(default, frame switch
        {
            Press => Weapon(true, false, WeaponProtocol.FireDownBit, WeaponProtocol.FirePressedBit),
            < Press => Weapon(true, false),
            < Release => Weapon(true, true, WeaponProtocol.FireDownBit),
            Release => Weapon(true, true),
            _ when frame <= miss => Weapon(false, true),
            _ when frame <= miss + s_back => Weapon(false, false),
            _ => Weapon(true, false),
        }), ScriptedClient.InOrder(Start + 3, miss + 30), heldItems: Held(Press)).ToDictionary(state => state.Frame);

        uint back = states.Keys.Order().First(frame => states[frame].GrapplingHook.Hook.Retracting);
        Assert.InRange(back, miss - 1, miss + 1);
        // It comes back at once: only a hook that is called back waits first.
        uint stowed = states.Keys.Order().First(frame => frame > back && !states[frame].GrapplingHook.Hook.Thrown);
        Assert.Equal((uint)Math.Round(GrapplingHookParameters.RetractDuration / PawnBlackboard.TickSeconds), stowed - back);
        Assert.All(states.Values, state => Assert.Equal((false, 0), (state.GrapplingHook.Hook.Attached, state.GrapplingHook.Detaches)));
    }

    [Fact]
    public void A_secondary_use_calls_back_a_hook_that_holds_on()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 20, Secondary: attach + 20);
        Dictionary<uint, CharacterState> states = Play(plan, s_hall);
        Assert.Equal((true, 0), (states[plan.Back - 1].GrapplingHook.Hook.Attached, states[plan.Back - 1].GrapplingHook.Detaches));
        Assert.True(states[plan.Back].GrapplingHook.Hook.Retracting);
        Assert.Equal((false, 1), (states[plan.Stowed + 1].GrapplingHook.Busy, states[plan.Stowed + 1].GrapplingHook.Detaches));
        Assert.All(states.Values, state => Assert.Null(state.GrapplingHook.Swing));
    }

    [Fact]
    public void The_hook_follows_a_client_whose_hook_holds_on_to_something_the_server_does_not_know()
    {
        // The client hooks on to something that moves, in a level that has nothing there.
        const uint Attach = Release + 8;
        Plan plan = new(Attach, Attach + 40);
        Dictionary<uint, CharacterState> states = Play(plan, s_field);
        Assert.False(states[Attach + 1].GrapplingHook.Hook.Attached);
        CharacterState followed = states[Attach + 3];
        Assert.True(followed.GrapplingHook.Hook.Attached);
        Assert.InRange(followed.GrapplingHook.Hook.Position.Z, 700, 1300);
        Assert.All(Between(states, Attach + 3, plan.Back + 1), state => Assert.True(state.GrapplingHook.Hook.Attached));

        // The client called it back for a reason of its own.
        Assert.True(states[plan.Back + 3].GrapplingHook.Hook.Retracting);
        Assert.Equal((false, 1), (states[plan.Stowed + 6].GrapplingHook.Busy, states[plan.Stowed + 6].GrapplingHook.Detaches));
    }

    [Fact]
    public void The_hook_is_gone_once_the_item_leaves_the_hand()
    {
        uint attach = Attached();
        uint away = attach + 15;
        Plan plan = new(attach, attach + 60);
        Func<uint, HeldItemInput> held = Held(Press);
        Dictionary<uint, CharacterState> states = Play(plan, s_hall, frame => frame < away ? held(frame) : new HeldItemInput(HeldItemMovementParameters.Default));
        Assert.True(states[away - 1].GrapplingHook.Hook.Attached);
        Assert.All(Between(states, away, plan.Stowed), state => Assert.Equal((false, null, 1), (state.GrapplingHook.Busy, state.GrapplingHook.Swing, state.GrapplingHook.Detaches)));
    }

    [Fact]
    public void A_hook_the_server_ended_stays_gone_while_the_client_does_not_know_yet()
    {
        // The client learns that its hook is gone from a frame, and says until then that it holds on.
        GrapplingHookUse use = HeldOn().End();
        Assert.Equal((false, 1), (use.Busy, use.Detaches));
        uint second = (uint)Math.Round(1 / PawnBlackboard.TickSeconds);
        use = Run(use, 200, 200 + second - 1, GrappleReport.Holding, state => Assert.False(state.Busy));

        // One that still says so after a second did not have it ended: what it says counts again.
        GrapplingHookUse late = Run(use, 200 + second, 210 + second, GrappleReport.Holding);
        Assert.True(late.Hook.Attached);

        // One that knows starts anew.
        use = Run(use, 200 + second, 200 + second, GrappleReport.Stowed);
        Assert.Equal((false, 1), (use.Busy, use.Detaches));
    }

    [Fact]
    public void A_hook_the_server_lost_while_the_clients_holds_wears_the_item_once()
    {
        // The client allows no use for a moment, as if the hook came back, then holds on as before.
        GrapplingHookUse use = Run(HeldOn(), 200, 205, GrappleReport.Retracting);
        Assert.True(use.Hook.Retracting);
        use = Run(use, 206, 230, GrappleReport.Holding);
        Assert.Equal((true, 0), (use.Hook.Attached, use.Detaches));
        use = Run(use, 231, 246, GrappleReport.Retracting);
        use = Run(use, 247, 260, GrappleReport.Stowed);
        Assert.Equal((false, 1), (use.Busy, use.Detaches));
    }

    [Fact]
    public void A_rope_that_reaches_further_than_any_does_neither_breaks_nor_wears_the_item()
    {
        // The client's hook moves with something and takes the raider along; the server's stays where it was.
        GrapplingHookUse use = Run(HeldOn(), 200, 260, GrappleReport.Holding, state => Assert.Equal((true, 0), (state.Hook.Attached, state.Detaches)),
            at: new Vector3D(GrapplingHookParameters.BreakLength * 2, 0, 0));
        Assert.Equal(1, Run(use, 261, 270, GrappleReport.Stowed).Detaches);
    }

    [Fact]
    public void Climbing_a_rope_the_server_lost_is_no_aim_and_its_end_no_throw()
    {
        GrapplingHookUse use = Run(HeldOn(), 200, 220, GrappleReport.Retracting);
        Assert.False(use.Hook.Thrown);
        // The hook is found again where it was, not thrown anew when the primary use is let go.
        Vector3D held = HeldOn().Hook.Position;
        use = Run(use, 221, 222, GrappleReport.Holding, state => Assert.False(state.Used), fire: true, started: true);
        use = Run(use, 223, 230, GrappleReport.Holding, fire: true);
        Assert.True(use.Hook.Attached);
        Assert.Equal(held.Z, use.Hook.Position.Z, 5.0);
        use = Run(use, 231, 240, GrappleReport.Holding);
        Assert.Equal((true, 0), (use.Hook.Attached, use.Detaches));
    }

    [Fact]
    public void A_hook_that_holds_on_only_for_the_server_wears_nothing()
    {
        // The client's hook flies on past the ceiling and comes back with nothing.
        GrapplingHookUse use = Run(Thrown(), Release + 1, Release + 40, GrappleReport.Flying);
        Assert.True(use.Hook.Attached);
        use = Run(use, Release + 41, Release + 56, GrappleReport.Retracting);
        use = Run(use, Release + 57, Release + 70, GrappleReport.Stowed);
        Assert.Equal((false, 0), (use.Busy, use.Detaches));
    }

    [Fact]
    public void A_push_and_a_restart_elsewhere_end_the_hook_and_count_it()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 60);
        PlayerMovement pushed = Movement(s_hall);
        uint at = attach + 10;
        Dictionary<uint, CharacterState> states = ScriptedClient.Deliver(pushed, frame => Frame(default, Controls(plan, frame)),
            ScriptedClient.InOrder(Start + 3, at + 20), packet =>
            {
                if (packet == at)
                {
                    pushed.KnockBack(at, new Push(ForceMagnitude.Heavy, new Vector3D(1, 0, 0)));
                }
            }, heldItems: Held(Press)).ToDictionary(state => state.Frame);
        Assert.True(states[at - 1].GrapplingHook.Hook.Attached);
        Assert.All(Between(states, at, at + 10), state => Assert.Equal((false, 1), (state.GrapplingHook.Busy, state.GrapplingHook.Detaches)));

        PlayerMovement moved = Movement(s_hall);
        Assert.True(ScriptedClient.Deliver(moved, frame => Frame(default, Controls(plan, frame)), ScriptedClient.InOrder(Start + 3, at), heldItems: Held(Press))[^1]
            .GrapplingHook.Hook.Attached);
        moved.Restart(moved.Frame, new Vector3D(1000, 0, 0), 0);
        Assert.Equal((false, 1), (moved.Latest.GrapplingHook.Busy, moved.Latest.GrapplingHook.Detaches));
    }

    // A hook the client threw and says holds on to the ceiling.
    private static GrapplingHookUse HeldOn()
    {
        GrapplingHookUse use = Run(Thrown(), Release + 1, Attached(), GrappleReport.Flying);
        use = Run(use, Attached() + 1, Attached() + 5, GrappleReport.Holding);
        Assert.Equal((true, 0), (use.Hook.Attached, use.Detaches));
        return use;
    }

    private static GrapplingHookUse Thrown()
    {
        GrapplingHookUse use = Run(GrapplingHookUse.None, Press, Press, GrappleReport.Stowed, fire: true, started: true);
        use = Run(use, Press + 1, Release - 1, GrappleReport.Holding, fire: true);
        return Run(use, Release, Release, GrappleReport.Holding);
    }

    // Item ticks alone, for a raider who stands still and looks up.
    private static GrapplingHookUse Run(GrapplingHookUse use, uint from, uint to, GrappleReport report, Action<GrapplingHookUse>? each = null, Vector3D at = default,
        bool fire = false, bool started = false)
    {
        CharacterState character = new(from, at, false);
        GrapplingHookControls controls = new(new GrapplingHookInHand(true, started), fire, false, report, default, 0, Math.PI / 2);
        for (uint frame = from; frame <= to; frame++)
        {
            use = use.StepItem(controls, frame, character, s_hall);
            each?.Invoke(use);
        }

        return use;
    }

    [Fact]
    public void The_item_node_shows_the_aim_the_flight_the_hold_and_the_way_back()
    {
        uint attach = Attached();
        Plan plan = new(attach, attach + 41, attach + 10, attach + 40);
        Dictionary<uint, CharacterState> states = Play(plan, s_hall);

        Assert.Equal(0UL, Value(states[Press - 1], GrapplingHookNodeFields.BitsField));
        Assert.Equal(1UL << GrapplingHookNodeFields.ItemBeingUsedBit, Value(states[Press], GrapplingHookNodeFields.BitsField));
        Assert.Equal(GrapplingHookNodeFields.Time(SnapHookUse.Time(Press)), Value(states[Press], GrapplingHookNodeFields.UseStartTimeField));
        const ulong Out = 1UL << GrapplingHookNodeFields.HookThrownBit;
        Assert.Equal(Out, Value(states[Release], GrapplingHookNodeFields.BitsField));
        Assert.Equal(GrapplingHookNodeFields.Time(SnapHookUse.Time(Release)), Value(states[Release], GrapplingHookNodeFields.HookCreatedTimeField));
        Assert.Equal(GrapplingHookNodeFields.Number(states[Release].GrapplingHook.Hook.Position.Z), Value(states[Release], GrapplingHookNodeFields.HookPositionXField + 2));

        const ulong Holds = Out | (1UL << GrapplingHookNodeFields.HookAttachedBit) | (1UL << GrapplingHookNodeFields.HasTargetBit);
        Assert.Equal(Holds, Value(states[attach], GrapplingHookNodeFields.BitsField));
        Assert.Equal(GrapplingHookNodeFields.Number(-1), Value(states[attach], GrapplingHookNodeFields.AttachmentNormalXField + 2));
        Assert.Equal(Out | (1UL << GrapplingHookNodeFields.SecondaryBeingUsedBit), Value(states[plan.Back], GrapplingHookNodeFields.BitsField));
        Assert.Equal(GrapplingHookNodeFields.Time(SnapHookUse.Time(plan.Back)), Value(states[plan.Back], GrapplingHookNodeFields.RetractStartTimeField));
        Assert.Equal(0UL, Value(states[plan.Stowed + 1], GrapplingHookNodeFields.BitsField));

        // Every value fits its field, and a node laid out after the use knows nothing of it.
        IReadOnlyList<PendulumField> fields = PendulumRegistry.Descriptors[GrapplingHookNodeFields.Descriptor].Fields;
        Assert.All(states.Values.SelectMany(state => state.GrapplingHook.ItemNodeValues(Start)),
            value => Assert.True(fields[value.Field] is not PendulumScalarField scalar || value.Value <= scalar.Maximum));
        Assert.Single(states[Press].GrapplingHook.ItemNodeValues(Press + 1));
    }

    [Fact]
    public void Nodes_hold_numbers_and_times_the_way_the_client_reads_them()
    {
        // 24 bits over a million either way; the middle is zero.
        Assert.Equal(GrapplingHookNodeFields.Number(-1), ((PendulumScalarField)PendulumRegistry.Descriptors[GrapplingHookNodeFields.Descriptor]
            .Fields[GrapplingHookNodeFields.HeldRopeLengthField]).Default);
        Assert.Equal(0UL, GrapplingHookNodeFields.Number(-GrapplingHookNodeFields.NumberRange));
    }

    // The tick a hook thrown straight up reaches the ceiling.
    private static uint Attached()
    {
        double height = PlayerStartCapsule.Group.HalfHeight + GrapplingHookParameters.ThrowHeight;
        double speed = GrapplingHookParameters.MaxLaunchVelocity + GrapplingHookParameters.ThrowUpwardVelocity;
        for (uint tick = Release; tick < Release + 60; tick++)
        {
            speed -= AirMovementParameters.FallAcceleration * GrapplingHookParameters.HookGravityScale * PawnBlackboard.TickSeconds;
            height += speed * PawnBlackboard.TickSeconds;
            if (height >= Ceiling)
            {
                return tick;
            }
        }

        throw new InvalidOperationException("The hook does not reach the ceiling.");
    }

    private static PlayerMovement Movement(CollisionWorld world) => new(TestGameData.Data, TestGameData.Dam, Start, default, 0, world, double.PositiveInfinity);

    private static Dictionary<uint, CharacterState> Play(Plan plan, CollisionWorld world, Func<uint, HeldItemInput>? held = null, IEnumerable<uint>? packets = null) =>
        ScriptedClient.Deliver(Movement(world), frame => Frame(Report(plan, frame), Controls(plan, frame)),
            packets ?? ScriptedClient.InOrder(Start + 3, plan.Stowed + 10), heldItems: held ?? Held(Press, plan.Climb)).ToDictionary(state => state.Frame);

    private static ScriptedFrame Frame(Vector3D position, (ulong Flags, MovementButtons Buttons) controls) =>
        new(position, Buttons: controls.Buttons, WeaponFlags: controls.Flags, Pitch: Math.PI / 2);

    // What the client sends: its hook's state after the tick before decides which uses it allows.
    private static (ulong Flags, MovementButtons Buttons) Controls(Plan plan, uint frame)
    {
        (bool primary, bool secondary) = frame switch
        {
            <= Press => (true, false),
            _ when frame <= plan.LetGo => (true, true),
            _ when frame <= plan.Attach => (false, true),
            _ when frame <= plan.Back => (true, true),
            _ when frame <= plan.Stowed => (false, false),
            _ => (true, false),
        };
        List<int> bits = [];
        if ((frame >= Press && frame < plan.LetGo) || (frame >= plan.Climb && frame < plan.Jump))
        {
            bits.Add(WeaponProtocol.FireDownBit);
        }

        if (frame == Press || frame == plan.Climb)
        {
            bits.Add(WeaponProtocol.FirePressedBit);
        }

        if (frame == plan.Secondary)
        {
            bits.Add(WeaponProtocol.SecondaryDownBit);
        }

        return (Weapon(primary, secondary, [.. bits]).Flags, frame == plan.Jump ? MovementButtons.Jump : MovementButtons.None);
    }

    // Standing until the climb, then up the rope, and level after the jump: only the hook is looked at from there on.
    private static Vector3D Report(Plan plan, uint frame) =>
        new(0, 0, plan.Climb is { } climb && frame > climb ? (Math.Min(frame, plan.Jump!.Value) - climb) * Rise : 0);

    private static (ulong Flags, MovementButtons Buttons) Weapon(bool primary, bool secondary, params int[] bits) =>
        (bits.Aggregate((primary ? 1UL << WeaponProtocol.AllowPrimaryBit : 0) | (secondary ? 1UL << FirearmProtocol.AllowSecondaryBit : 0), (flags, bit) => flags | (1UL << bit)),
            MovementButtons.None);

    private static Func<uint, HeldItemInput> Held(uint press, uint? again = null, bool usable = true) =>
        frame => new HeldItemInput(HeldItemMovementParameters.Default) { GrapplingHook = new GrapplingHookInHand(usable, frame == press || frame == again) };

    private static List<CharacterState> Between(Dictionary<uint, CharacterState> states, uint first, uint last) =>
        [.. states.Values.Where(state => state.Frame >= first && state.Frame <= last).OrderBy(state => state.Frame)];

    private static ulong Value(CharacterState state, int field) => state.GrapplingHook.ItemNodeValues(Start).Single(value => value.Field == field).Value;
}
