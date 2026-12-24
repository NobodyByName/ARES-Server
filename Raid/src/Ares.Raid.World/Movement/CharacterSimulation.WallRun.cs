using Ares.Raid.World.Collision;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Movement;

namespace Ares.Raid.World.Movement;

/// <summary>Running up a wall (<see cref="WallRunMovement"/>).</summary>
public sealed partial class CharacterSimulation
{
    private static readonly int s_wallRunExitTicks = (int)Math.Round(WallRunParameters.ExitBlendSeconds / PawnBlackboard.TickSeconds);

    // Ticks of the blend from a wall run into ground movement taken by a tick of ground movement, that tick included.
    private int WallRunExitTicks => State.WallRun is { Finished: true } ? 1
        : State.WallRunExitTicks > 0 && State.WallRunExitTicks + 1 < s_wallRunExitTicks ? State.WallRunExitTicks + 1
        : 0;

    // The first tick of a run the client asks for: a character with the skill sprints through the air at a wall.
    private CharacterState? StartWallRun(CharacterInput input, MovementInput movement, double yaw, double pitch, double seconds,
        VaultDefinitionSet? vaults, bool electrified, double runScale) =>
        _skills.WallRun && !State.Exhausted && _world is not null && State.Body is { Airborne: true, Touching: false } body
            && (input.Flags & (1UL << WallRunParameters.RequestBit)) != 0 && movement.Buttons.HasFlag(MovementButtons.Sprint)
            && State is { Vault: null, WallRun: null, Roll: null, Ram: null, Slide: null, Zipline: null, HeavyLandingTicks: 0 }
            && WallRunMovement.Start(_world, Center(body), _vaultCapsule, body.FallVelocity, FlatGroundMovement.Direction(movement, yaw)) is { } run
                ? StepWallRun(input, movement, run, body, _world, yaw, pitch, seconds, vaults, electrified, runScale)
                : null;

    // A tick of the run under way, if any.
    private CharacterState? StepWallRun(CharacterInput input, MovementInput movement, double yaw, double pitch, double seconds,
        VaultDefinitionSet? vaults, bool electrified, double runScale) =>
        _world is not null && State is { WallRun: { Finished: false } run, Body: { } body }
            ? StepWallRun(input, movement, run, body, _world, yaw, pitch, seconds, vaults, electrified, runScale)
            : null;

    // A tick of a run: it follows the wall, unless the character jumps off it, falls off it, reaches the ground or vaults.
    private CharacterState StepWallRun(CharacterInput input, MovementInput movement, WallRunState run, BodyState body, CollisionWorld world, double yaw,
        double pitch, double seconds, VaultDefinitionSet? vaults, bool electrified, double runScale)
    {
        if (State.Zipline is not null)
        {
            return EndWallRun(run, State.Velocity);
        }

        if (WallRunMovement.Follow(world, Center(body), _vaultCapsule, run) is not { } next)
        {
            return EndWallRun(run, WallRunMovement.FallOff(run, State.Velocity));
        }

        Vector3D direction = FlatGroundMovement.Direction(movement, yaw);
        if (_skills.VaultSpring && JumpOffs.Count > 0 && (direction.X * next.Normal.X) + (direction.Y * next.Normal.Y) > 0)
        {
            if (next.JumpReleased && movement.JumpPressed)
            {
                // The game plays the jumps from the top of a vault, from where the feet are.
                VaultState left = new(JumpOffs[(int)VaultJumpOffClip.SpringForwards].Clip, VaultKind.Onto, body.Position, yaw, 1, 0, default)
                {
                    Asked = new VaultJumpRequest(WallRunMovement.JumpDirection(next, direction), Spring: true) { OffWallRun = true },
                };
                return StepVaultJump(input, movement, left, body, yaw, seconds, electrified, runScale);
            }

            next = next with { JumpReleased = next.JumpReleased || !movement.Buttons.HasFlag(MovementButtons.Jump) };
        }

        if (next.LostTicks > WallRunParameters.LostWallTicks)
        {
            return EndWallRun(next, WallRunMovement.FallOff(next, State.Velocity));
        }

        if (body.Ground.Carries && body.Position.Z - body.Ground.Height <= WallRunParameters.LandingHeight)
        {
            return EndWallRun(next, State.Velocity);
        }

        // The client asks for the vaults on its way, which start as from the ground.
        if (vaults is not null && VaultDetection.Requested(input) && FindVault(vaults, body with { Airborne = false }, InputDirection.Forward, yaw, pitch) is { } vault)
        {
            vault = run.Ticks > 0 ? vault with { EntryBlendSeconds = WallRunParameters.VaultBlendSeconds } : vault;
            return StepVaultPath(input, movement, vault, VaultNode.Of(_data, world, vault, vaults), body, yaw, seconds, electrified, runScale);
        }

        next = next with { Ticks = next.Ticks + 1 };
        Vector3D velocity = WallRunMovement.Velocity(next, State.Velocity, seconds);
        return State.Velocity.Z < 0
            ? EndWallRun(next, WallRunMovement.FallOff(next, velocity))
            : MoveAlongWall(next, velocity, run.Ticks == 0 ? WallRunNodeStep.Start : WallRunNodeStep.Running);

        // A run that ends on its first tick has no node.
        CharacterState EndWallRun(WallRunState ended, Vector3D leaving) =>
            MoveAlongWall(ended with { Finished = true }, leaving, run.Ticks == 0 ? WallRunNodeStep.None : WallRunNodeStep.Exit);

        CharacterState MoveAlongWall(WallRunState stepped, Vector3D moving, WallRunNodeStep node)
        {
            // The velocity holds the tick's fall already, which the move adds. The game also turns the character to the wall
            // meanwhile; the heading here stays the control's, as during a vault.
            BodyState moved = BodyMotion.Move(world, body with
            {
                Velocity = moving with { Z = moving.Z + (AirMovementParameters.FallAcceleration * seconds) },
                Airborne = true,
                Jumping = false,
                JumpRequestedAt = null,
                Landing = false,
            }, moving, seconds);
            Step(input, moved.Position, electrified);
            bool sprintsOn = AdvanceNodes(movement, State.SimulationSeconds + seconds, runScale, wallRun: node, ran: WallRunNode.Of(stepped));
            State = WithoutOtherMoves(State) with
            {
                Body = moved,
                Velocity = moved.Velocity,
                Yaw = yaw,
                SimulationSeconds = State.SimulationSeconds + seconds,
                Stance = CharacterStance.InAir,
                Locomotion = LocoMode.Running,
                MovementStance = CharacterStance.InAir,
                MovementLocomotion = sprintsOn ? LocoMode.Sprinting : LocoMode.Running,
                JumpAirTicks = 0,
                CrouchBlockTicks = Math.Max(0, State.CrouchBlockTicks - 1),
                CrouchLatched = false,
                RecoveryPressedAt = RecoveryPressedAt(movement, State.SimulationSeconds + seconds),
                Vault = null,
                VaultFinished = false,
                WallRun = stepped,
                Unsettled = true,
            };
            return State;
        }
    }

    // The first ticks after a wall run: ground movement takes over in equal steps from the share of the speed the run hands over.
    private (BodyState Body, Vector3D Velocity) LeaveWall(BodyState body, Vector3D velocity, double seconds)
    {
        int ticks = WallRunExitTicks;
        if (ticks == 0)
        {
            return (body, velocity);
        }

        double share = ticks / (double)s_wallRunExitTicks;
        Vector3D handed = (Double3.From(State.Velocity) * WallRunParameters.HandOverShare).ToVector3D();
        double fall = AirMovementParameters.FallAcceleration * seconds;
        double vertical = body.Airborne ? (handed.Z * (1 - share)) + ((body.Velocity.Z - fall) * share) + fall : body.Velocity.Z;
        return (body with { Velocity = body.Velocity with { Z = vertical } }, Blend(handed, velocity, share));
    }

    private Vector3D Center(BodyState body) => body.Position with { Z = body.Position.Z + _vaultCapsule.HalfHeight };
}
