using System.Collections.Immutable;
using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads what a door Blueprint does when the door is unlocked: its event (<see cref="DoorUnlockEvent.LockStateChanged"/>)
/// starts the Blueprint's event graph at one place, and the statements from there are followed as long as nothing decides
/// between them.
/// </summary>
/// <param name="packages">The game's packages.</param>
internal sealed class DoorUnlockEventReader(PackageCache packages)
{
    private const int MaxClassDepth = 32;
    private const int MaxStatements = 64;

    /// <summary>Whether a door of the Blueprint class <paramref name="blueprint"/> opens by itself once it is unlocked and then has no open/close buttons any more.</summary>
    /// <exception cref="InvalidDataException">The event or its graph does not decode.</exception>
    public bool OpensForGood(ExportRef blueprint)
    {
        ExportRef? type = blueprint;
        for (int depth = 0; depth < MaxClassDepth && type is { } current; depth++)
        {
            if (current.Package.Child(current.Export.Index, DoorUnlockEvent.LockStateChanged) is { } found)
            {
                return OpensForGood(Statements(new ExportRef(current.Package, found)));
            }

            type = packages.Resolve(current.Package, current.Export.Super);
        }

        return type is null ? false : throw new InvalidDataException($"{blueprint.Path}: the class chain is too long");
    }

    private static bool OpensForGood(IReadOnlyList<ScriptExpression> statements)
    {
        return statements.Any(statement => IsCall(statement, DoorUnlockEvent.Open))
            && DoorClasses.InteractionComponents.All(button => statements.Any(statement => Disables(statement, button)));
    }

    private static bool IsCall(ScriptExpression expression, string function) =>
        expression.Token is ScriptToken.VirtualFunction or ScriptToken.LocalVirtualFunction && expression.Value is string name && name == function;

    // button.SetEnabled_Server(false, …)
    private static bool Disables(ScriptExpression statement, string button)
    {
        return statement is { Token: ScriptToken.Context, Operands: [{ Token: ScriptToken.InstanceVariable, Value: string variable }, { } call] }
            && variable == button && IsCall(call, DoorUnlockEvent.SetEnabled) && call.Operands is [{ Token: ScriptToken.False }, ..];
    }

    /// <summary>What the event <paramref name="function"/> runs in the event graph, up to the first statement that decides something.</summary>
    private ImmutableArray<ScriptExpression> Statements(ExportRef function)
    {
        (int Graph, int Entry) call = BlueprintFunction.Read(function)
            .Select(statement => statement is { Token: ScriptToken.LocalFinalFunction, Value: ScriptReference graph, Operands: [{ Token: ScriptToken.IntConstant, Value: int entry }, ..] }
                ? (graph.Value, entry)
                : (0, 0))
            .FirstOrDefault(found => found.Item1 != 0);
        ExportRef graph = packages.Reference(function.Package, call.Graph) ?? throw new InvalidDataException($"{function.Path} does not start an event graph");
        ImmutableArray<ScriptExpression> script = BlueprintFunction.Read(graph);
        ImmutableArray<ScriptExpression>.Builder run = ImmutableArray.CreateBuilder<ScriptExpression>();
        int at = call.Entry;
        for (int count = 0; count < MaxStatements; count++)
        {
            int index = script.Select(statement => statement.Offset).ToList().IndexOf(at);
            if (index < 0)
            {
                throw new InvalidDataException($"{graph.Path} has no statement at {at}");
            }

            ScriptExpression statement = script[index];
            switch (statement.Token)
            {
                case ScriptToken.Jump:
                    at = (int)statement.Value!;
                    continue;
                case ScriptToken.Return or ScriptToken.EndOfScript or ScriptToken.JumpIfNot or ScriptToken.ComputedJump
                    or ScriptToken.PushExecutionFlow or ScriptToken.PopExecutionFlow or ScriptToken.PopExecutionFlowIfNot:
                    return run.ToImmutable();
                default:
                    run.Add(statement);
                    at = script[index + 1].Offset;
                    break;
            }
        }

        throw new InvalidDataException($"{graph.Path}: the statements from {call.Entry} do not end");
    }
}
