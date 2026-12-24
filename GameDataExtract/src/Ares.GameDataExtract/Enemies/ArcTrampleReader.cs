using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies;

/// <summary>
/// Reads what the feet of the giants do to those near them, from the component of their class that lets feet hurt. Values no
/// object stores take <see cref="ArcTrampleDefaults"/>.
/// </summary>
internal sealed class ArcTrampleReader
{
    private const string ServiceClass = "/Script/Angelscript.ProceduralGaitLegKnockbackService";
    private const string LandingEffect = "ShockwaveTargetEffect";
    private const string DamageEffect = "DamageEffect";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcExplosionReader _explosions;
    private readonly DamageEffectReader _damage;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public ArcTrampleReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _explosions = new ArcExplosionReader(sources);
        _damage = new DamageEffectReader(sources);
    }

    /// <summary>What the feet of an ARC do.</summary>
    /// <param name="classExport">The ARC's class.</param>
    /// <returns>It, or null for an ARC without the component.</returns>
    /// <exception cref="InvalidDataException">The component names no effect or its data does not decode.</exception>
    public ArcTrample? Read(ExportRef classExport)
    {
        if (_blueprints.Template(classExport, ServiceClass) is not { } service)
        {
            return null;
        }

        if (_blueprints.ScriptHolder(service, LandingEffect) is not ({ } holder, { } package))
        {
            throw new InvalidDataException($"{service.Path} has no {LandingEffect}");
        }

        PropertyBag landing = holder.Get<PropertyBag>(LandingEffect);
        ExportRef effect = Reference(landing, DamageEffect, package);
        PropertyBag values = _blueprints.ScriptMembers(service);
        ArcFootSwing swing = ArcTrampleDefaults.Swing;
        return new ArcTrample(
            effect.Path,
            _damage.Scale(effect, new ArcAttackDamage(ArcDamageType.Blunt, ArcDamageModelReader.Number(values, "PlantShockwaveMaxDamage", ArcTrampleDefaults.Damage))),
            _explosions.Area(Reference(landing, "TargetType", package)),
            ArcDamageModelReader.Number(values, "MinimumVelocityForPlantEffect", ArcTrampleDefaults.MinimumSpeed),
            BlastPush.Even(ArcDamageModelReader.Number(values, "PlantingPlayerKnockbackRange", ArcTrampleDefaults.PushRadius),
                BlastPushReader.Strength(values, "PlantingMaximumPlayerKnockbackAmount", ArcTrampleDefaults.HardestPush),
                BlastPushReader.Strength(values, "PlantingMinimumPlayerKnockbackAmount", ArcTrampleDefaults.WeakestPush)),
            new ArcFootSwing(
                ArcDamageModelReader.Number(values, "RadiusForLegSwingKnockbackSphere", swing.Radius),
                ArcDamageModelReader.Number(values, "MinimumVelocityForSwingEffect", swing.MinimumSpeed),
                ArcDamageModelReader.Number(values, "VelocityForMaximumSwingEffect", swing.FullSpeed),
                BlastPushReader.Strength(values, "MinimumLegSwingVelocityKnockback", swing.Weakest),
                BlastPushReader.Strength(values, "MaximumLegSwingVelocityKnockback", swing.Hardest),
                ArcDamageModelReader.Number(values, "MinLegSwingDamage", swing.LeastDamage),
                ArcDamageModelReader.Number(values, "MaxLegSwingDamage", swing.MostDamage),
                ArcDamageModelReader.Number(values, "LegSwingDamageCooldown", swing.ImmuneSeconds)));
    }

    private ExportRef Reference(PropertyBag values, string member, CookedPackage package) =>
        values.Get<ObjectReference?>(member, null) is { Value: not 0 } reference && _sources.Packages.Reference(package, reference.Value) is { } export
            ? export
            : throw new InvalidDataException($"{package.Name} sets no {member}");
}
