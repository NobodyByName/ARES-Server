using Ares.Common.GameData;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads the damage a gameplay effect Blueprint deals through its damage calculation: its class default's executions
/// (<c>UGameplayEffect.Executions</c>), whose modifiers each set one captured damage attribute to a fixed amount.
/// Modifiers of another kind are refused rather than misread.
/// </summary>
internal sealed class DamageEffectReader
{
    private const string Executions = "Executions";
    private const string CalculationModifiers = "CalculationModifiers";
    private const string CapturedAttribute = "CapturedAttribute";

    /// <summary><c>FGameplayEffectExecutionScopedModifierInfo</c>: a change to an attribute only its calculation sees.</summary>
    private static readonly StructSchema s_scopedModifier = new("GameplayEffectExecutionScopedModifierInfo",
    [
        new PropertyField(CapturedAttribute, PropertyType.StructOf(GameplayEffectSchemas.AttributeCaptureDefinition)),
        new PropertyField("TransientAggregatorIdentifier", PropertyType.StructOf(EngineStructs.GameplayTag)),
        new PropertyField("AggregatorType", PropertyType.ByteEnum),
        new PropertyField("ModifierOp", PropertyType.ByteEnum),
        new PropertyField("ModifierMagnitude", PropertyType.StructOf(GameplayEffectSchemas.ModifierMagnitude)),
        new PropertyField("EvaluationChannelSettings", PropertyType.StructOf(GameplayEffectSchemas.EvaluationChannelSettings)),
        new PropertyField("SourceTags", PropertyType.StructOf(GameplayEffectSchemas.TagRequirements)),
        new PropertyField("TargetTags", PropertyType.StructOf(GameplayEffectSchemas.TagRequirements)),
    ]);

    /// <summary><c>FConditionalGameplayEffect</c>: an effect that follows when the source has the tags.</summary>
    private static readonly StructSchema s_conditionalEffect = new("ConditionalGameplayEffect",
    [
        new PropertyField("EffectClass", PropertyType.Object),
        new PropertyField("RequiredSourceTags", PropertyType.StructOf(EngineStructs.GameplayTagContainer)),
    ]);

    /// <summary><c>FGameplayEffectExecutionDefinition</c>: a calculation the effect runs and what it passes in.</summary>
    private static readonly StructSchema s_execution = new("GameplayEffectExecutionDefinition",
    [
        new PropertyField("CalculationClass", PropertyType.Object),
        new PropertyField("PassedInTags", PropertyType.StructOf(EngineStructs.GameplayTagContainer)),
        new PropertyField(CalculationModifiers, PropertyType.ArrayOf(PropertyType.StructOf(s_scopedModifier))),
        new PropertyField("ConditionalGameplayEffects", PropertyType.ArrayOf(PropertyType.StructOf(s_conditionalEffect))),
    ]);

    /// <summary><c>UGameplayEffect</c> up to its executions.</summary>
    private static readonly StructSchema s_effect = new(GameplayEffectSchemas.GameplayEffect.Name,
        [.. GameplayEffectSchemas.GameplayEffect.Members, new PropertyField(Executions, PropertyType.ArrayOf(PropertyType.StructOf(s_execution)))]);

    /// <summary>The damage type each attacker attribute deals.</summary>
    private static readonly Dictionary<string, ArcDamageType> s_types = new(StringComparer.Ordinal)
    {
        ["PhysicalDamage"] = ArcDamageType.Blunt,
        ["ExplosiveDamage"] = ArcDamageType.Explosive,
        ["FireDamage"] = ArcDamageType.Thermal,
        ["ElectricDamage"] = ArcDamageType.Shock,
        ["MeleeDamage"] = ArcDamageType.Melee,
    };

    private readonly ItemSources _sources;
    private readonly ClassSchemas _classes;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public DamageEffectReader(ItemSources sources)
    {
        _sources = sources;
        _classes = new ClassSchemas(sources.Packages, path => path == GameplayEffectSchemas.GameplayEffectClass ? s_effect : null);
    }

    /// <summary>The damage of each type the effect class <paramref name="effectClass"/> (a Blueprint class export) deals, in stored order.</summary>
    /// <exception cref="UnsupportedCapabilityException">The effect deals no damage, or damage that is no fixed amount of a damage attribute.</exception>
    /// <exception cref="InvalidDataException">The class does not derive from <c>UGameplayEffect</c> itself, or its executions cannot be read.</exception>
    public IReadOnlyList<ArcAttackDamage> Read(ExportRef effectClass)
    {
        if (effectClass.Export.Super.Kind != PackageObjectKind.ScriptImport
            || _sources.Packages.ScriptPath(effectClass.Export.Super) != GameplayEffectSchemas.GameplayEffectClass)
        {
            throw new InvalidDataException($"{effectClass.Path} does not derive from {GameplayEffectSchemas.GameplayEffectClass} itself");
        }

        ExportRef defaults = ArcBlueprints.ClassDefault(effectClass);
        PropertyBag values = SchemaPrefix.Read(defaults.Package, defaults.Export, _classes.ForObject(defaults), [Executions]);
        ArcAttackDamage[] damage =
        [
            .. values.Get<object[]>(Executions, []).Cast<PropertyBag>()
                .SelectMany(execution => execution.Get<object[]>(CalculationModifiers, []).Cast<PropertyBag>())
                .Select(modifier => Damage(effectClass, modifier)),
        ];
        return damage.Length > 0 ? damage : throw new UnsupportedCapabilityException($"{effectClass.Path} deals no damage");
    }

    private static ArcAttackDamage Damage(ExportRef effectClass, PropertyBag modifier)
    {
        string attribute = modifier.Get<PropertyBag?>(CapturedAttribute, null)?.Get<PropertyBag?>("AttributeToCapture", null)?.Get("AttributeName", "") ?? "";
        if (!s_types.TryGetValue(attribute, out ArcDamageType type))
        {
            throw new UnsupportedCapabilityException($"{effectClass.Path} changes {(attribute.Length > 0 ? attribute : "no attribute")}, which is no known damage");
        }

        // An ARC's attributes hold no damage of their own, so replacing one and adding to it come to the same.
        bool sets = (GameplayModifierOperation)modifier.Get("ModifierOp", (byte)GameplayModifierOperation.AddBase) is GameplayModifierOperation.AddBase or GameplayModifierOperation.Override;
        PropertyBag? magnitude = modifier.Get<PropertyBag?>("ModifierMagnitude", null);
        bool fixedAmount = (magnitude?.Get("MagnitudeCalculationType", (byte)GameplayMagnitudeKind.ScalableFloat) ?? 0) == (byte)GameplayMagnitudeKind.ScalableFloat;
        PropertyBag? amount = magnitude?.Get<PropertyBag?>("ScalableFloatMagnitude", null);
        bool scaled = amount?.Get<PropertyBag?>("Curve", null)?.Get("CurveTable", new ObjectReference(0)).Value is not (null or 0);
        return sets && fixedAmount && !scaled
            ? new ArcAttackDamage(type, amount is null ? 0 : ArcDamageModelReader.Number(amount, "Value", 0))
            : throw new UnsupportedCapabilityException($"{effectClass.Path} does not set {attribute} to a fixed amount");
    }
}
