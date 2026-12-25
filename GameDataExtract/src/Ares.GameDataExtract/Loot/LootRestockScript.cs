using System.Collections.Immutable;
using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Loot;

namespace Ares.GameDataExtract.Loot;

/// <summary>
/// Finds how long a container stays empty in the event graph of its Blueprint. The few containers that fill again draw new
/// contents there (<see cref="LootContainerBlueprintMembers.SpawnLoot"/>), then wait before anyone can search them.
/// </summary>
internal static class LootRestockScript
{
    // The wait's arguments: the object that waits, then the seconds.
    private const int SecondsArgument = 1;

    /// <summary>The wait in the event graph of <paramref name="type"/>, a container class of <paramref name="package"/>.</summary>
    /// <returns>The seconds, or the name of the variable that holds them; null when the class has no graph that draws contents.</returns>
    /// <exception cref="InvalidDataException">The graph draws contents without exactly one wait of a constant or a variable.</exception>
    public static object? Wait(PackageCache packages, CookedPackage package, ZenExport type)
    {
        // The other containers' graphs only play effects.
        if (!package.Header.Names.Contains(LootContainerBlueprintMembers.SpawnLoot) || package.ChildrenOf(type.Index)
                .FirstOrDefault(export => export.Name.StartsWith(LootContainerBlueprintMembers.EventGraphPrefix, StringComparison.Ordinal)) is not { } graph)
        {
            return null;
        }

        ImmutableArray<ScriptExpression>[] waits =
            [.. BlueprintFunction.Read(new ExportRef(package, graph)).SelectMany(Flat).Where(IsWait).Select(wait => wait.Operands)];
        if (waits is not [{ Length: > SecondsArgument } arguments])
        {
            throw new InvalidDataException($"{package.Name}: {waits.Length} waits before the container is given back");
        }

        return arguments[SecondsArgument] is { Token: ScriptToken.InstanceVariable or ScriptToken.DoubleConstant or ScriptToken.FloatConstant, Value: { } seconds }
            ? seconds
            : throw new InvalidDataException($"{package.Name}: the container waits for a {arguments[SecondsArgument].Token}");

        bool IsWait(ScriptExpression expression) =>
            expression is { Token: ScriptToken.CallMath or ScriptToken.FinalFunction, Value: ScriptReference { Value: < 0 } function } && package.IsImportReference(function.Value)
            && packages.ScriptPath(package.Header.Imports[-function.Value - 1]) is { } path
            && path[(path.LastIndexOfAny(['.', ':', '/']) + 1)..] == LootContainerBlueprintMembers.Delay;
    }

    private static IEnumerable<ScriptExpression> Flat(ScriptExpression expression) => expression.Operands.SelectMany(Flat).Prepend(expression);
}
