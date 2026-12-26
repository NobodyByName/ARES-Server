using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Loot;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Loot;

namespace Ares.GameDataExtract.Tests;

/// <summary>How long a container stays empty, read from the event graph of a made-up Blueprint.</summary>
public sealed class LootRestockScriptTests
{
    private const string PackagePath = "/Game/Synthetic/BP_Pile";
    private const string Seconds = "Reset Duration";
    private const string DelayFunction = "/Script/Engine.KismetSystemLibrary:Delay";

    // Name-map indices: the package path and the names of the two exports come first.
    private const int SecondsName = 3;

    [Fact]
    public void The_graph_waits_for_a_number_of_seconds_or_for_those_of_a_variable()
    {
        Assert.Equal(3.0, Wait(Delay(FunctionBytes.Double(3))));
        Assert.Equal(Seconds, Wait(Delay(FunctionBytes.Of(ScriptToken.InstanceVariable, FunctionBytes.Field(SecondsName)))));
    }

    [Fact]
    public void Only_a_container_that_draws_new_contents_fills_again() => Assert.Null(Read([Seconds], Delay(FunctionBytes.Double(3))));

    [Fact]
    public void A_graph_with_another_number_of_waits_is_refused()
    {
        Assert.Contains("0 waits", Assert.Throws<InvalidDataException>(() => Wait()).Message, StringComparison.Ordinal);
        Assert.Contains("2 waits", Assert.Throws<InvalidDataException>(() => Wait(Delay(FunctionBytes.Double(3)), Delay(FunctionBytes.Double(4)))).Message, StringComparison.Ordinal);
    }

    private static object? Wait(params FunctionBytes[] statements) => Read([Seconds, LootContainerBlueprintMembers.SpawnLoot], statements);

    // What waits, for how long, and where the graph goes on after it.
    private static FunctionBytes Delay(FunctionBytes seconds) =>
        FunctionBytes.Call(-1, FunctionBytes.Of(ScriptToken.Nothing), seconds, FunctionBytes.Of(ScriptToken.SkipOffsetConstant, FunctionBytes.Int32(41)));

    private static object? Read(string[] names, params FunctionBytes[] statements)
    {
        PackageObjectIndex delay = PackageObjectIndex.FromScriptPath(DelayFunction);
        CookedPackage package = CookedPackage.Parse(SyntheticArchives.Package(PackagePath,
            [
                ("BP_Pile_C", PackageObjectIndex.Null, PackageObjectIndex.Null, 1, []),
                ($"{LootContainerBlueprintMembers.EventGraphPrefix}BP_Pile", PackageObjectIndex.FromExport(0), PackageObjectIndex.Null, 0, FunctionBytes.Export([], [.. statements, .. FunctionBytes.End])),
            ],
            imports: [delay], extraNames: names));
        return LootRestockScript.Wait(new PackageCache(_ => null, index => index == delay ? DelayFunction : null), package, package.Exports[0]);
    }
}
