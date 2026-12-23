using System.Collections.Immutable;
using System.Globalization;
using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Runs the Blueprint function in which a weapon quality set, upgrade or mod changes a weapon's modifiers, and gives what
/// it changed. Such a function takes the modifiers as <c>Stats</c>, changes their members one after the other and returns
/// them; a quality set's also takes the quality level and looks its numbers up by it. A statement of another kind is refused
/// rather than left out.
/// </summary>
internal sealed class WeaponModifierScript
{
    private const string StatsParameter = "Stats";
    private const string QualityParameter = "WeaponQuality";
    private const string ResultParameter = "ReturnValue";
    private const string ModifierStruct = "WeaponStatModifier";
    private const string FiringModeMember = "FiringModeOverride";
    private const string BlockSprintMember = "BlockSprintOverride";
    private const string AiNoiseMember = "FiringNoiseAI";

    private static readonly ImmutableDictionary<string, object> s_noChange = ImmutableDictionary.Create<string, object>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The members of the modifiers that are no stat and that <see cref="WeaponModifiers"/> does not hold: they may only be reset.</summary>
    private static readonly string[] s_unsupported = ["ShotOverride", "FireRateOverride"];

    private readonly string _path;
    private readonly Func<ScriptReference, string> _nameOf;
    private readonly PropertyBag _defaults;
    private readonly Dictionary<string, object> _locals = new(StringComparer.Ordinal);
    private readonly Dictionary<string, object> _members = new(StringComparer.Ordinal);

    private WeaponModifierScript(string path, Func<ScriptReference, string> nameOf, PropertyBag defaults, int quality)
    {
        _path = path;
        _nameOf = nameOf;
        _defaults = defaults;
        _locals[StatsParameter] = s_noChange;
        _locals[QualityParameter] = quality;
    }

    /// <summary>What <paramref name="statements"/> change about modifiers that change nothing.</summary>
    /// <param name="path">The function's path, for messages.</param>
    /// <param name="statements">The function (see <see cref="BlueprintFunction"/>).</param>
    /// <param name="nameOf">The name of an object the function refers to: a function it calls, a struct.</param>
    /// <param name="defaults">The class default the function reads its numbers from.</param>
    /// <param name="quality">The weapon's quality level, from 0; only a quality set's function reads it.</param>
    /// <exception cref="InvalidDataException">The function does something this does not run.</exception>
    public static WeaponModifiers Run(string path, ImmutableArray<ScriptExpression> statements, Func<ScriptReference, string> nameOf, PropertyBag defaults, int quality = 0)
    {
        WeaponModifierScript script = new(path, nameOf, defaults, quality);
        foreach (ScriptExpression statement in statements)
        {
            script.Execute(statement);
        }

        return script._locals.GetValueOrDefault(ResultParameter) is ImmutableDictionary<string, object> changes ? script.Modifiers(changes)
            : throw new InvalidDataException($"{path} does not return the modifiers");
    }

    private void Execute(ScriptExpression statement)
    {
        switch (statement.Token)
        {
            case ScriptToken.Let:
                Assign(statement.Operands[0], Value(statement.Operands[1]));
                break;
            case ScriptToken.LocalVirtualFunction when statement.Value is "OverrideFiringMode":
                Assign(Member(statement, FiringModeMember), Value(statement.Operands[1]));
                break;
            case ScriptToken.LocalVirtualFunction when statement.Value is "OverrideBlockSprint":
                Assign(Member(statement, BlockSprintMember), Value(statement.Operands[1]));
                break;
            case ScriptToken.Return or ScriptToken.EndOfScript:
                break;
            default:
                throw Unsupported(statement);
        }

        return;

        static ScriptExpression Member(ScriptExpression call, string member) => new(ScriptToken.StructMember, call.Offset, member, [call.Operands[0]]);
    }

    private void Assign(ScriptExpression target, object value)
    {
        switch (target.Token)
        {
            case ScriptToken.LocalVariable or ScriptToken.LocalOutVariable:
                _locals[(string)target.Value!] = value;
                break;
            case ScriptToken.InstanceVariable:
                _members[(string)target.Value!] = value;
                break;
            case ScriptToken.StructMember when target.Operands[0] is { Token: ScriptToken.LocalVariable } owner && Value(owner) is ImmutableDictionary<string, object> stats:
                _locals[(string)owner.Value!] = stats.SetItem((string)target.Value!, value);
                break;
            default:
                throw Unsupported(target);
        }
    }

    private object Value(ScriptExpression expression) => expression.Token switch
    {
        ScriptToken.FloatConstant or ScriptToken.DoubleConstant => Shortest((double)expression.Value!),
        ScriptToken.IntConstant or ScriptToken.IntConstantByte or ScriptToken.ByteConstant or ScriptToken.IntZero or ScriptToken.IntOne
            or ScriptToken.True or ScriptToken.False => expression.Value!,
        ScriptToken.LocalVariable or ScriptToken.LocalOutVariable when _locals.TryGetValue((string)expression.Value!, out object? local) => local,
        ScriptToken.InstanceVariable => _members.TryGetValue((string)expression.Value!, out object? member) ? member : _defaults.Get<object>((string)expression.Value!),
        ScriptToken.StructMember when Value(expression.Operands[0]) is ImmutableDictionary<string, object> stats =>
            stats.GetValueOrDefault((string)expression.Value!, (string)expression.Value! == AiNoiseMember ? 0.0 : WeaponStatModifier.None),
        ScriptToken.StructConstant => Constant(expression),
        ScriptToken.CallMath => Call(expression),
        _ => throw Unsupported(expression),
    };

    // A modifier's three numbers, or one of the overrides at its default, which overrides nothing.
    private object Constant(ScriptExpression expression)
    {
        if (_nameOf((ScriptReference)expression.Value!) == ModifierStruct && expression.Operands.Length == 3)
        {
            return new WeaponStatModifier(Number(expression.Operands[0]), Number(expression.Operands[1]), Number(expression.Operands[2]));
        }

        return expression.Operands.IsEmpty ? NoOverride.Instance : throw Unsupported(expression);
    }

    private object Call(ScriptExpression call)
    {
        ImmutableArray<ScriptExpression> arguments = call.Operands;
        switch (_nameOf((ScriptReference)call.Value!))
        {
            case "ConvertArrayType":
                return Value(arguments[0]);
            case "GetModifierFromFloatArray":
                object[] levels = Value(arguments[0]) as object[] ?? throw Unsupported(call);
                int level = Value(arguments[1]) as int? ?? throw Unsupported(call);
                return level >= 0 && level < levels.Length ? NumberOf(levels[level], call) : 0.0;
            case "ModifierAdd":
                WeaponStatModifier added = Modifier(arguments[0]);
                return added with { Add = Shortest(added.Add + Number(arguments[1])) };
            case "ModifierAddMult":
                WeaponStatModifier raised = Modifier(arguments[0]);
                return raised with { AddMultiply = Shortest(raised.AddMultiply + Number(arguments[1])) };
            case "ModifierMultiply":
                WeaponStatModifier multiplied = Modifier(arguments[0]);
                return multiplied with { Multiply = Shortest(multiplied.Multiply * Number(arguments[1])) };
            case "Add_DoubleDouble":
                return Shortest(Number(arguments[0]) + Number(arguments[1]));
            default:
                throw Unsupported(call);
        }
    }

    private WeaponStatModifier Modifier(ScriptExpression expression) => Value(expression) as WeaponStatModifier? ?? throw Unsupported(expression);

    private double Number(ScriptExpression expression) => NumberOf(Value(expression), expression);

    private double NumberOf(object value, ScriptExpression source) => value switch
    {
        double number => Shortest(number),
        float number => Shortest(number),
        _ => throw Unsupported(source),
    };

    private WeaponModifiers Modifiers(ImmutableDictionary<string, object> changes)
    {
        if (s_unsupported.FirstOrDefault(member => changes.GetValueOrDefault(member) is not (null or NoOverride)) is { } other)
        {
            throw new InvalidDataException($"{_path} changes {other}");
        }

        SortedDictionary<WeaponStat, WeaponStatModifier> stats = [];
        foreach (WeaponStat stat in Enum.GetValues<WeaponStat>())
        {
            WeaponStatModifier modifier = changes.GetValueOrDefault(stat.ToString(), WeaponStatModifier.None) as WeaponStatModifier? ?? throw NotRead(stat.ToString());
            if (modifier != WeaponStatModifier.None)
            {
                stats[stat] = modifier;
            }
        }

        return new WeaponModifiers(
            stats,
            changes.GetValueOrDefault(FiringModeMember) switch
            {
                null or NoOverride => null,
                int mode => (FiringMode)mode,
                byte mode => (FiringMode)mode,
                _ => throw NotRead(FiringModeMember),
            },
            changes.GetValueOrDefault(BlockSprintMember) switch
            {
                null or NoOverride => null,
                bool blocks => blocks,
                _ => throw NotRead(BlockSprintMember),
            },
            changes.GetValueOrDefault(AiNoiseMember) switch
            {
                null => 0,
                double decibels => Shortest(decibels),
                float decibels => Shortest(decibels),
                _ => throw NotRead(AiNoiseMember),
            });

        InvalidDataException NotRead(string member) => new($"{_path} sets {member} to a value that is not read");
    }

    /// <summary>The shortest decimal a stored single-precision number stands for: 0.8, where its exact value is 0.800000011920929.</summary>
    private static double Shortest(double value) =>
        double.Parse(((float)value).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private InvalidDataException Unsupported(ScriptExpression expression) => new($"{_path} changes modifiers with a {expression.Token} ({expression.Value}) at {expression.Offset}, which is not read");

    /// <summary>An override that overrides nothing.</summary>
    private sealed class NoOverride
    {
        private NoOverride()
        {
        }

        public static NoOverride Instance { get; } = new();
    }
}
