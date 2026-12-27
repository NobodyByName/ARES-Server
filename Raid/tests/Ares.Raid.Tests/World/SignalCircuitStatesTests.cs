using System.Collections.Immutable;
using Ares.Raid.World.Actors;
using Ares.Structs.Game.Replication;
using Ares.Structs.Game.World;

namespace Ares.Raid.Tests.World;

/// <summary>Signal drop zones, triple relay (Ancient Fort) and standalone multi drop zone.</summary>
public sealed class SignalCircuitStatesTests
{
    private const string Cell = "/Game/Map/Cell";
    private const long Player = 42;

    private static readonly BunkerInteraction s_press = new(StandardInteractionType.Press, 0, 0.5, null);

    private static readonly ImmutableArray<DoorPlacement> s_doors =
    [
        new(Cell, "RootCellar") { StartAsSealed = true, StartAsPowered = false },
        new(Cell, "StandaloneDoor") { StartAsSealed = true, StartAsPowered = false },
    ];

    private static readonly ImmutableArray<SignalCircuit> s_circuits =
    [
        new(
            null,
            new SignalRelayPlacement(Cell, "TripleRelay", ClassPaths.BpSignalRelayTripleC, 3),
            [
                new SignalDropzonePlacement(Cell, "Box1", ClassPaths.BpSignalDropzoneC, new DropBox(default, s_press, ["Carryable.FuelCell"], "/Game/FuelCell.FuelCell"), 1),
                new SignalDropzonePlacement(Cell, "Box2", ClassPaths.BpSignalDropzoneC, new DropBox(default, s_press, ["Carryable.FuelCell"], "/Game/FuelCell.FuelCell"), 1),
                new SignalDropzonePlacement(Cell, "Box3", ClassPaths.BpSignalDropzoneC, new DropBox(default, s_press, ["Carryable.FuelCell"], "/Game/FuelCell.FuelCell"), 1),
            ],
            [new PoweredDoor(Cell, "RootCellar", true)]),
        new(
            null,
            null,
            [
                new SignalDropzonePlacement(Cell, "MultiBox", ClassPaths.BpSignalMultiDropzoneC, new DropBox(default, s_press, ["Carryable.MultiPowerStation"], "/Game/Crate.Crate"), 1),
            ],
            [new PoweredDoor(Cell, "StandaloneDoor", true)]),
    ];

    [Fact]
    public void Triple_relay_powers_root_cellar_only_after_all_three_dropzones_activate()
    {
        DoorStates doors = new(s_doors, []);
        SignalCircuitStates circuits = SignalCircuitStates.Of(s_circuits, s_doors, doors, [], static (_, _) => true)!;

        // Device indices: 0=Box1, 1=Box2, 2=Box3, 3=MultiBox, 4=TripleRelay.
        Assert.Equal(5, circuits.Count);
        Assert.Equal((0, 3, SignalState.Inactive), (circuits.Get(4).Progress, circuits.Get(4).Required, circuits.Get(4).State));

        for (int box = 0; box < 2; box++)
        {
            double at = (box + 1) * 10;
            Assert.True(circuits.Hold(box, Player, at));
            circuits.Advance(at + 0.5);
            Assert.True(circuits.Get(box).Satisfied);
            Assert.Equal(SignalState.Active, circuits.Get(box).State);
            Assert.Equal(box + 1, circuits.Get(4).Progress);
            Assert.Equal(SignalState.Inactive, circuits.Get(4).State);
            Assert.Equal(DoorPowerState.Unpowered, doors.Get(0).State.Power);
        }

        Assert.True(circuits.Hold(2, Player, 30));
        circuits.Advance(30.5);
        Assert.Equal((3, true, SignalState.Active, 30.5),
            (circuits.Get(4).Progress, circuits.Get(4).Satisfied, circuits.Get(4).State, circuits.Get(4).ChangedAt));
        Assert.Equal(DoorPowerState.Powered, doors.Get(0).State.Power);
        Assert.False(circuits.Hold(4, Player, 40));
    }

    [Fact]
    public void Standalone_signal_dropzone_powers_its_door_directly()
    {
        DoorStates doors = new(s_doors, []);
        SignalCircuitStates circuits = SignalCircuitStates.Of(s_circuits, s_doors, doors, [], static (_, _) => true)!;

        Assert.True(circuits.Hold(3, Player, 10));
        circuits.Advance(10.5);
        Assert.True(circuits.Get(3).Satisfied);
        Assert.Equal(SignalState.Active, circuits.Get(3).State);
        Assert.Equal(DoorPowerState.Powered, doors.Get(1).State.Power);
    }
}
