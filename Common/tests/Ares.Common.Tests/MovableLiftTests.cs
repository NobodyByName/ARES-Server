using System.Text.Json;
using Ares.Common.GameData;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.World;

namespace Ares.Common.Tests;

/// <summary>Contracts for lifts and other non-bridge moving platforms (<see cref="LiftGroup"/>).</summary>
public sealed class MovableLiftTests
{
    [Fact]
    public void Lift_classes_reuse_movable_platform_replication_and_exclude_spillway_bridges()
    {
        Assert.Equal(MovableBridgeClasses.BridgeClass, MovableLiftClasses.PlatformClass);
        Assert.Equal(MovableBridgeClasses.LeverClass, MovableLiftClasses.SwitchClass);
        Assert.Equal(MovableBridgeClasses.StateEnum, MovableLiftClasses.StateEnum);
        Assert.Equal(MovableBridgeClasses.NeverMoved, MovableLiftClasses.NeverMoved);
        Assert.Equal(MovableBridgeClasses.Animation, MovableLiftClasses.Animation);
        Assert.Equal(MovableBridgeClasses.StartState, MovableLiftClasses.StartState);
        Assert.Equal(MovableBridgeClasses.Levers, MovableLiftClasses.Switches);

        Assert.Contains("/Game/Pioneer/Interactables/MovingPlatforms/MastLift/BP_MovablePlatform_MastLift", MovableLiftClasses.Lifts);
        Assert.Contains("/Game/Pioneer/Interactables/MovingPlatforms/MastLift/BP_MovablePlatform_MastLift_Damaged", MovableLiftClasses.Lifts);
        Assert.Contains("/Game/Pioneer/Environment/Props/Interactables/Quests/Release2_0/BP_MovablePlatform_Cargo", MovableLiftClasses.Lifts);
        Assert.All(MovableBridgeClasses.Bridges, bridge => Assert.DoesNotContain(bridge, MovableLiftClasses.Lifts));
    }

    [Fact]
    public void Lift_table_path_and_json_round_trip()
    {
        Assert.EndsWith("lifts.json", MapTables.Lifts("MountainCompound_P"), StringComparison.Ordinal);

        LiftGroup original = new(
            DataLayer: null,
            StartState: MovablePlatformState.Start,
            MoveSeconds: 8.5,
            Lifts: [new MovableLift("/Game/Map/CellA", "BP_MovablePlatform_MastLift_C_1")],
            Switches:
            [
                new PowerSwitchPlacement(
                    "/Game/Map/CellA",
                    "BP_PowerSwitch_Breaker_2_C_1",
                    new Vector3D(100, 200, 300),
                    new BunkerInteraction(StandardInteractionType.Hold, 0, 0.5, null),
                    []),
            ]);

        string json = JsonSerializer.Serialize(original, GameDataJsonContext.Default.LiftGroup);
        LiftGroup? roundTripped = JsonSerializer.Deserialize(json, GameDataJsonContext.Default.LiftGroup);

        Assert.NotNull(roundTripped);
        Assert.Equal((original.DataLayer, original.StartState, original.MoveSeconds), (roundTripped.DataLayer, roundTripped.StartState, roundTripped.MoveSeconds));
        Assert.Equal(original.Lifts, roundTripped.Lifts);
        Assert.Equal(original.Switches[0].Actor, Assert.Single(roundTripped.Switches).Actor);
    }
}
