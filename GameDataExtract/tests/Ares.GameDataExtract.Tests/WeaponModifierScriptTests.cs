using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Tests;

public sealed class WeaponModifierScriptTests
{
    private const string FunctionPath = "/Game/Weapons/BP_Grip.BP_Grip_C:ModifyWeaponAttributes";
    private const string LevelsMember = "DamageByQuality";
    private const string Add = "ModifierAdd";
    private const string AddMultiply = "ModifierAddMult";
    private const string Multiply = "ModifierMultiply";
    private const string AiNoise = "FiringNoiseAI";
    private const string ModifierStruct = "WeaponStatModifier";

    /// <summary>The functions and structs the scripts refer to; a reference is an index here.</summary>
    private static readonly string[] s_objects =
    [
        Add, AddMultiply, Multiply, "ConvertArrayType", "GetModifierFromFloatArray", "Add_DoubleDouble", "Multiply_DoubleDouble", ModifierStruct, "FiringModeOverride",
        "BlockSprintOverride", "ShotOverride",
    ];

    [Theory]
    [InlineData(Add, 5f, 5.0, 1.0, 1.0)]
    [InlineData(AddMultiply, 0.15f, 0.0, 1.15, 1.0)]
    [InlineData(Multiply, 0.8f, 0.0, 1.0, 0.8)]
    public void A_change_adds_to_its_stat_or_to_one_of_its_ratios(string function, float number, double add, double addMultiply, double multiply)
    {
        WeaponModifiers changes = Run([Change("PhysicalDamage", function, Float(number))]);

        Assert.Equal(new KeyValuePair<WeaponStat, WeaponStatModifier>(WeaponStat.PhysicalDamage, new WeaponStatModifier(add, addMultiply, multiply)), Assert.Single(changes.Stats));
        Assert.Equal((null, null, 0.0), (changes.FiringMode, changes.BlocksSprint, changes.AiNoise));
    }

    [Fact]
    public void Several_changes_of_a_stat_combine_and_leave_other_stats_alone()
    {
        const string Result = "CallFunc_ModifierAdd_ReturnValue";
        WeaponModifiers changes = Run(
        [
            Let(Local(Result), Call(Add, Stat("ClipSize"), Float(5))),
            Let(Stat("ClipSize"), Local(Result)),
            Change("ClipSize", Add, Float(3)),
            Change("ClipSize", AddMultiply, Float(0.15f)),
            Change("ClipSize", AddMultiply, Float(0.1f)),
            Change("ClipSize", Multiply, Float(0.8f)),
            Change("ClipSize", Multiply, Float(0.5f)),
            Change("ReloadTime", Multiply, Float(0.9f)),
        ]);

        Assert.Equal([WeaponStat.ReloadTime, WeaponStat.ClipSize], changes.Stats.Keys);
        Assert.Equal(new WeaponStatModifier(8, 1.25, 0.4), changes.Stats[WeaponStat.ClipSize]);
        Assert.Equal(new WeaponStatModifier(0, 1, 0.9), changes.Stats[WeaponStat.ReloadTime]);
    }

    [Theory]
    [InlineData(0, 1.5)]
    [InlineData(1, 2.8)]
    [InlineData(2, 5.0)]
    public void A_quality_set_looks_its_numbers_up_by_quality_level(int quality, double expected) =>
        Assert.Equal(new WeaponStatModifier(expected, 1, 1), QualitySet(quality).Stats[WeaponStat.PhysicalDamage]);

    [Fact]
    public void A_quality_level_past_the_numbers_changes_nothing() => Assert.Empty(QualitySet(3).Stats);

    [Fact]
    public void The_firing_mode_and_the_sprint_block_can_be_overridden()
    {
        WeaponModifiers changes = Run(
        [
            CallByName("OverrideFiringMode", Local("Stats"), Expression(ScriptToken.ByteConstant, (int)FiringMode.Auto)),
            CallByName("OverrideBlockSprint", Local("Stats"), Expression(ScriptToken.False, false)),
        ]);

        Assert.Equal((FiringMode.Auto, false), (changes.FiringMode, changes.BlocksSprint));
        Assert.Empty(changes.Stats);
    }

    [Fact]
    public void The_noise_of_a_shot_adds_up_from_zero()
    {
        ScriptExpression quieter = Change(AiNoise, "Add_DoubleDouble", Expression(ScriptToken.DoubleConstant, -12.5));
        ScriptExpression louder = Change(AiNoise, "Add_DoubleDouble", Expression(ScriptToken.DoubleConstant, 2.0));

        Assert.Equal(-12.5, Run([quieter]).AiNoise);
        Assert.Equal(-10.5, Run([quieter, louder]).AiNoise);
        Assert.Empty(Run([quieter, louder]).Stats);
    }

    [Fact]
    public void The_firing_mode_and_the_noise_can_come_from_the_class_defaults()
    {
        const string Mode = "Mode";
        const string Noise = "Noise";
        WeaponModifiers changes = Execute(
            [
                CallByName("OverrideFiringMode", Local("Stats"), Expression(ScriptToken.InstanceVariable, Mode)),
                Let(Stat(AiNoise), Expression(ScriptToken.InstanceVariable, Noise)),
                .. Returned(),
            ],
            new Dictionary<string, object> { [Mode] = (byte)FiringMode.Auto, [Noise] = -12.5f },
            0);

        Assert.Equal((FiringMode.Auto, -12.5), (changes.FiringMode, changes.AiNoise));
    }

    [Fact]
    public void Fractional_additions_leave_no_rounding_error() =>
        Assert.Equal(new WeaponStatModifier(0.3, 1, 1), Run([Change("FireRate", Add, Float(0.1f)), Change("FireRate", Add, Float(0.2f))]).Stats[WeaponStat.FireRate]);

    [Fact]
    public void A_stat_set_to_a_plain_number_is_refused() =>
        Assert.Contains("sets FireRate", Refused([Let(Stat("FireRate"), Float(5))]), StringComparison.Ordinal);

    [Fact]
    public void Members_reset_to_their_defaults_leave_no_entry()
    {
        WeaponModifiers changes = Run(
        [
            Change("FireRate", AddMultiply, Float(0.2f)),
            Let(Stat("FireRate"), Constant(ModifierStruct, Float(0), Float(1), Float(1))),
            Let(Stat("ZoomSpeed"), Constant(ModifierStruct, Float(0), Float(1), Float(1))),
            CallByName("OverrideFiringMode", Local("Stats"), Expression(ScriptToken.ByteConstant, (int)FiringMode.Burst)),
            Let(Stat("FiringModeOverride"), Constant("FiringModeOverride")),
            Let(Stat("BlockSprintOverride"), Constant("BlockSprintOverride")),
            Let(Stat("ShotOverride"), Constant("ShotOverride")),
        ]);

        Assert.Empty(changes.Stats);
        Assert.Equal((null, null, 0.0), (changes.FiringMode, changes.BlocksSprint, changes.AiNoise));
    }

    [Fact]
    public void A_single_precision_number_gives_its_shortest_decimal()
    {
        WeaponModifiers changes = Run([Let(Stat("EquipTime"), Constant(ModifierStruct, Float(0.1f), Float(1.3f), Float(0.8f)))]);

        Assert.NotEqual(0.8, 0.8f);
        Assert.Equal(new WeaponStatModifier(0.1, 1.3, 0.8), changes.Stats[WeaponStat.EquipTime]);
    }

    [Fact]
    public void Stats_match_whatever_their_case_and_those_the_server_does_not_keep_are_left_out()
    {
        WeaponModifiers changes = Run([Change("AIWeakSpotDamageMultiplier", Multiply, Float(1.5f)), Change("HorizontalRecoil", Multiply, Float(0.5f))]);

        Assert.Equal(new KeyValuePair<WeaponStat, WeaponStatModifier>(WeaponStat.AiWeakSpotDamageMultiplier, new WeaponStatModifier(0, 1, 1.5)), Assert.Single(changes.Stats));
    }

    [Fact]
    public void An_unsupported_call_or_statement_is_refused()
    {
        Assert.Contains("a CallMath", Refused([Change("FireRate", "Multiply_DoubleDouble", Float(2))]), StringComparison.Ordinal);
        Assert.Contains("a Jump (41)", Refused([Expression(ScriptToken.Jump, 41)]), StringComparison.Ordinal);
        Assert.Contains("a LocalVirtualFunction (OverrideShot)", Refused([CallByName("OverrideShot", Local("Stats"))]), StringComparison.Ordinal);
        Assert.Contains("a LocalVariable (Unset)", Refused([Let(Stat("FireRate"), Local("Unset"))]), StringComparison.Ordinal);
    }

    [Fact]
    public void An_override_the_modifiers_do_not_hold_is_refused() =>
        Assert.Contains("changes FireRateOverride", Refused([Let(Stat("FireRateOverride"), Expression(ScriptToken.IntConstant, 600))]), StringComparison.Ordinal);

    [Fact]
    public void A_function_that_returns_nothing_is_refused() =>
        Assert.Contains("does not return the modifiers",
            Assert.Throws<InvalidDataException>(() => Execute([Change("FireRate", Add, Float(5)), .. End()], [], 0)).Message, StringComparison.Ordinal);

    /// <summary>What a quality set changes at level <paramref name="quality"/> that adds one of three numbers of its class defaults to the damage.</summary>
    private static WeaponModifiers QualitySet(int quality)
    {
        ScriptExpression levels = Call("ConvertArrayType", Expression(ScriptToken.InstanceVariable, LevelsMember));
        Dictionary<string, object> defaults = new() { [LevelsMember] = new object[] { 1.5f, 2.8f, 5f } };
        return Execute([Change("PhysicalDamage", Add, Call("GetModifierFromFloatArray", levels, Local("WeaponQuality"))), .. Returned()], defaults, quality);
    }

    /// <summary>What <paramref name="statements"/> change in a function that then returns the modifiers.</summary>
    private static WeaponModifiers Run(ScriptExpression[] statements) => Execute([.. statements, .. Returned()], [], 0);

    private static string Refused(ScriptExpression[] statements) => Assert.Throws<InvalidDataException>(() => Run(statements)).Message;

    private static WeaponModifiers Execute(ScriptExpression[] statements, Dictionary<string, object> defaults, int quality) =>
        WeaponModifierScript.Run(FunctionPath, [.. statements], reference => s_objects[reference.Value], new PropertyBag(EngineStructs.GameplayTag, defaults), quality);

    private static ScriptExpression[] Returned() => [Let(Expression(ScriptToken.LocalOutVariable, "ReturnValue"), Local("Stats")), .. End()];

    private static ScriptExpression[] End() => [Expression(ScriptToken.Return, null, Expression(ScriptToken.Nothing, null)), Expression(ScriptToken.EndOfScript, null)];

    private static ScriptExpression Expression(ScriptToken token, object? value, params ScriptExpression[] operands) => new(token, 0, value, [.. operands]);

    private static ScriptExpression Local(string name) => Expression(ScriptToken.LocalVariable, name);

    private static ScriptExpression Float(float value) => Expression(ScriptToken.FloatConstant, (double)value);

    /// <summary>A member of the modifiers the function changes.</summary>
    private static ScriptExpression Stat(string member) => Expression(ScriptToken.StructMember, member, Local("Stats"));

    private static ScriptExpression Let(ScriptExpression target, ScriptExpression value) => Expression(ScriptToken.Let, target.Value, target, value);

    private static ScriptExpression Call(string function, params ScriptExpression[] arguments) => Expression(ScriptToken.CallMath, Reference(function), arguments);

    private static ScriptExpression CallByName(string function, params ScriptExpression[] arguments) => Expression(ScriptToken.LocalVirtualFunction, function, arguments);

    private static ScriptExpression Constant(string type, params ScriptExpression[] members) => Expression(ScriptToken.StructConstant, Reference(type), members);

    /// <summary>A stat set to what <paramref name="function"/> makes of it and <paramref name="number"/>.</summary>
    private static ScriptExpression Change(string stat, string function, ScriptExpression number) => Let(Stat(stat), Call(function, Stat(stat), number));

    private static ScriptReference Reference(string name) => new(Array.IndexOf(s_objects, name));
}
