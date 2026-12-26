using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.World;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Tests;

/// <summary>What door Blueprints do when their doors are unlocked, read from made-up Blueprints.</summary>
public sealed class DoorUnlockEventReaderTests
{
    private const string Door = "/Game/Doors/BP_Gate";
    private const string Child = "/Game/Doors/BP_GateChild";

    // Export indices of the Blueprint: its class, its event and its event graph.
    private const int EventExport = 1;
    private const int GraphExport = 2;

    // Name-map indices: the package path and the exports' names come first.
    private const int Open = 4;
    private const int SetEnabled = 5;
    private const int Exterior = 6;
    private const int Interior = 7;

    private static readonly PackageObjectIndex s_function = PackageObjectIndex.FromScriptPath("/Script/CoreUObject.Function");
    private static readonly PackageObjectIndex s_blueprint = PackageObjectIndex.FromScriptPath("/Script/Engine.BlueprintGeneratedClass");

    [Theory]
    [InlineData(true, true, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void A_door_opens_for_good_when_its_event_opens_it_and_turns_both_buttons_off(bool opens, bool bothButtons, bool forGood)
    {
        FunctionBytes[] body = [.. opens ? [CallOpen()] : (FunctionBytes[])[], TurnOff(Exterior), .. bothButtons ? [TurnOff(Interior)] : (FunctionBytes[])[]];

        Assert.Equal(forGood, OpensForGood(Door, body));
    }

    [Fact]
    public void A_blueprint_does_what_the_one_it_derives_from_does() =>
        Assert.True(OpensForGood(Child, [CallOpen(), TurnOff(Exterior), TurnOff(Interior)]));

    [Fact]
    public void A_button_that_is_turned_on_still_works() =>
        Assert.False(OpensForGood(Door, [CallOpen(), Turn(Exterior, ScriptToken.False), Turn(Interior, ScriptToken.True)]));

    [Fact]
    public void What_comes_after_a_decision_is_not_followed()
    {
        // Whether the door opens then depends on something the event does not say.
        FunctionBytes decision = FunctionBytes.Of(ScriptToken.JumpIfNot, FunctionBytes.Int32(0), FunctionBytes.Local(Exterior));

        Assert.False(OpensForGood(Door, [decision, CallOpen(), TurnOff(Exterior), TurnOff(Interior)]));
    }

    [Fact]
    public void A_blueprint_without_the_event_changes_nothing()
    {
        CookedPackage package = CookedPackage.Parse(SyntheticArchives.Package(Door, [("BP_Gate_C", PackageObjectIndex.Null, s_blueprint, 1, [])]));

        Assert.False(new DoorUnlockEventReader(new PackageCache(_ => null, _ => null)).OpensForGood(new ExportRef(package, package.Exports[0])));
    }

    private static FunctionBytes CallOpen() => FunctionBytes.Of(ScriptToken.LocalVirtualFunction, FunctionBytes.Name(Open), FunctionBytes.Of(ScriptToken.EndFunctionParameters));

    private static FunctionBytes TurnOff(int button) => Turn(button, ScriptToken.False);

    // button.SetEnabled_Server(enabled, false)
    private static FunctionBytes Turn(int button, ScriptToken enabled) =>
        FunctionBytes.Of(ScriptToken.Context, FunctionBytes.Of(ScriptToken.InstanceVariable, FunctionBytes.Field(button)), FunctionBytes.Int32(0), FunctionBytes.Field(),
            FunctionBytes.Of(ScriptToken.VirtualFunction, FunctionBytes.Name(SetEnabled), FunctionBytes.Of(enabled), FunctionBytes.Of(ScriptToken.False), FunctionBytes.Of(ScriptToken.EndFunctionParameters)));

    // Reads the Blueprint, or one that derives from it, whose event graph jumps back to the body from the place the event enters it at.
    private static bool OpensForGood(string type, FunctionBytes[] body)
    {
        FunctionBytes first = FunctionBytes.Of(ScriptToken.Nothing);
        FunctionBytes[] end = FunctionBytes.End;
        int entry = first.InMemory + body.Sum(statement => statement.InMemory) + end[0].InMemory;
        FunctionBytes[] graph = [first, .. body, end[0], FunctionBytes.Of(ScriptToken.Jump, FunctionBytes.Int32(first.InMemory)), end[1]];
        FunctionBytes call = FunctionBytes.Of(ScriptToken.LocalFinalFunction, FunctionBytes.Object(GraphExport + 1),
            FunctionBytes.Of(ScriptToken.IntConstant, FunctionBytes.Int32(entry)), FunctionBytes.Of(ScriptToken.EndFunctionParameters));
        FunctionBytes argument = FunctionBytes.Of(ScriptToken.LetValueOnPersistentFrame, FunctionBytes.Field(Open), FunctionBytes.Local(Open));
        PackageObjectIndex owner = PackageObjectIndex.FromExport(0);
        CookedPackage door = CookedPackage.Parse(SyntheticArchives.Package(Door,
            [
                ("BP_Gate_C", PackageObjectIndex.Null, s_blueprint, 1, []),
                (DoorUnlockEvent.LockStateChanged, owner, s_function, 0, FunctionBytes.Export([], [argument, call, .. end])),
                ("ExecuteUbergraph_BP_Gate", owner, s_function, 0, FunctionBytes.Export([], graph)),
            ],
            extraNames: [DoorUnlockEvent.Open, DoorUnlockEvent.SetEnabled, .. DoorClasses.InteractionComponents]));
        Assert.Equal(DoorUnlockEvent.LockStateChanged, door.Exports[EventExport].Name);
        CookedPackage child = CookedPackage.Parse(SyntheticArchives.Package(Child, [("BP_GateChild_C", PackageObjectIndex.Null, s_blueprint, 2, [])],
            importedPackages: [Door], importedHashes: [1], supers: new Dictionary<int, PackageObjectIndex> { [0] = SyntheticLevels.Import(0) }));
        CookedPackage read = type == Door ? door : child;
        return new DoorUnlockEventReader(new PackageCache(path => path == Door ? door : null, _ => null)).OpensForGood(new ExportRef(read, read.Exports[0]));
    }
}
