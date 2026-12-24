using Ares.Raid.World.Collision;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>Leaving a vault for the air (<see cref="VaultJumpMovement"/>).</summary>
public sealed partial class CharacterSimulation
{
    private static readonly int s_dropBlockTicks = (int)Math.Round(VaultJumpParameters.DropBlockSeconds / PawnBlackboard.TickSeconds);

    // The jumps off a vault. The game only defines them with the vaults without a weapon and takes those for every vault.
    private IReadOnlyList<VaultJumpOff> JumpOffs => _data.Movement.UnarmedVaults.JumpOffs;

    // The way off a vault its tick's presses ask for, unless one was asked for before.
    private VaultJumpRequest? AskedOff(VaultState vault, MovementInput movement, double yaw) =>
        vault.Asked ?? (JumpOffs.Count > 0 ? VaultJumpMovement.Press(vault, movement, yaw, _skills.VaultSpring) : null);

    // Whether the tick jumps off the vault, or the character already has.
    private static bool JumpsOffVault(VaultState vault, double yaw) => vault.Jump is not null || VaultJumpMovement.Leaves(vault, yaw);

    // A tick of the jump off a vault: along its animation's root path, then flying until the feet land or the animation is over.
    private CharacterState StepVaultJump(CharacterInput input, MovementInput movement, VaultState vault, BodyState body, double yaw, double seconds,
        bool electrified, double runScale)
    {
        CollisionWorld world = _world ?? throw new InvalidOperationException("A vault needs the level's collision.");
        VaultJumpState jump = vault.Jump
            ?? VaultJumpMovement.Begin(vault, JumpOffs, body.Position, State.Velocity, yaw, _skills.WallLeapSpeedMultiplier);
        VaultJumpStep step = VaultJumpMovement.Step(vault, jump, body.Position, State.Velocity, seconds);
        BodyState moved = step.Position is { } place
            ? BodyMotion.Start(world, place, step.Velocity)
            // The step's velocity holds the tick's fall already, which the move adds.
            : BodyMotion.Move(world, body with
            {
                Velocity = step.Velocity with { Z = step.Velocity.Z + (AirMovementParameters.FallAcceleration * seconds) },
                Airborne = true,
                Jumping = false,
                JumpRequestedAt = null,
                Landing = false,
            }, step.Velocity, seconds);
        moved = moved with { Airborne = true, Jumping = false };
        bool flying = step.State.Launched;
        bool landed = flying && moved is { Touching: true, FallVelocity.Z: < -VaultJumpParameters.DropSpeed };
        bool finished = step.Finished || landed;
        Step(input, moved.Position, electrified);
        bool sprintsOn = AdvanceNodes(movement, State.SimulationSeconds + seconds, runScale,
            jump.Path.Ticks == 0 ? VaultNodeStep.JumpOff : landed ? VaultNodeStep.Land : finished ? VaultNodeStep.Exit : VaultNodeStep.Vaulting,
            jumped: vault.Asked is { } asked ? VaultJumpNode.Of(_data.Movement.Graph, asked, step.State) : null);
        State = WithoutOtherMoves(State) with
        {
            Body = moved,
            Velocity = moved.Velocity,
            Yaw = yaw,
            SimulationSeconds = State.SimulationSeconds + seconds,
            Stance = flying ? CharacterStance.InAir : CharacterStance.Uncontrolled,
            Locomotion = VaultParameters.ActionLocomotion,
            MovementStance = flying ? CharacterStance.InAir : CharacterStance.Crouch,
            MovementLocomotion = sprintsOn ? LocoMode.Sprinting : VaultParameters.ActionLocomotion,
            CrouchBlockTicks = Math.Max(0, State.CrouchBlockTicks - 1),
            CrouchLatched = false,
            RecoveryPressedAt = RecoveryPressedAt(movement, State.SimulationSeconds + seconds),
            Vault = vault with { Jump = step.State },
            VaultFinished = finished,
        };
        return State;
    }

    // The state without the moves a vault takes the place of.
    private static CharacterState WithoutOtherMoves(CharacterState state) => state with
    {
        Shuffling = false,
        SlideStartedAt = null,
        Slide = null,
        SlideExitTicks = 0,
        Roll = null,
        RollFinished = false,
        RollExitTicks = 0,
        Ram = null,
        HeavyLandingTicks = 0,
        Landing = null,
        LandingFinished = false,
        LandingBlend = default,
        Ladder = null,
        LadderFollowedTicks = 0,
        VaultMissed = false,
        VaultFollowedTicks = 0,
        WallRun = null,
        WallRunExitTicks = 0,
        Unsettled = false,
    };
}
