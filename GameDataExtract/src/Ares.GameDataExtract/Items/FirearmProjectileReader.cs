using System.Collections.Immutable;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads the projectile class a firearm names (<c>ProjectileOverride</c>): the effects it applies where it hits, on what it
/// hit or in a sphere, and the actor it leaves there.
/// </summary>
internal sealed class FirearmProjectileReader
{
    private const string AntiArcLauncherScriptClass = "UAntiArcLauncher";
    private const string HitTargetScript = "UPioneerHitResultTargetType";
    private const string ExplosiveDamageTag = "Attribute.Damage.Explosive";
    private const string ProjectileMember = "ProjectileOverride";
    private const string EffectsMember = "ImpactEffects";
    private const string ImpactItemMember = "ImpactWorldItem";
    private const string EffectMember = "GameplayEffect";
    private const string DudMember = "NonArcImpactProjectile";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly ArcExplosionReader _explosions;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    public FirearmProjectileReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        _explosions = new ArcExplosionReader(sources);
    }

    /// <summary>The projectile of the firearm class <paramref name="type"/> with the class defaults <paramref name="values"/>, or null when it names none.</summary>
    /// <exception cref="InvalidDataException">The projectile does not decode, or does something where it hits that this does not read.</exception>
    public FirearmProjectile? Read(ItemClass type, PropertyBag values)
    {
        if (_sources.Holder(type.DefaultObject, ProjectileMember) is not ({ } own, { } package)
            || _sources.Packages.Reference(package, own.Get<ObjectReference>(ProjectileMember).Value) is not { } projectile)
        {
            return null;
        }

        ExportRef defaults = ArcBlueprints.ClassDefault(projectile);
        return new FirearmProjectile(
            projectile.Path,
            Effects(defaults),
            ImpactItem(defaults),
            ArcDamageModelReader.Number(_blueprints.ScriptMembers(defaults), "TaggingTime", 0),
            _sources.Derives(type.ScriptClass, AntiArcLauncherScriptClass) ? Launched(type, values, projectile) : null);
    }

    private LaunchedProjectile Launched(ItemClass type, PropertyBag values, ExportRef projectile)
    {
        ExportRef movement = _blueprints.Component(projectile, "ProjectileMovement") ?? throw new InvalidDataException($"{projectile.Path} has no movement component");
        return new LaunchedProjectile(
            Number("BaseFirePower", WeaponItemDefaults.FirePower),
            ArcDamageModelReader.Number(_blueprints.ScriptMembers(movement), ItemAssetSchemas.ProjectileGravityScale, WeaponItemDefaults.ProjectileGravityScale),
            Number("BulletRadius", WeaponItemDefaults.LaunchedRadius),
            Number("BulletMaxRange", WeaponItemDefaults.LaunchedMaxRange),
            Number("NonArcImpactDamage", WeaponItemDefaults.DudDamage),
            _sources.Holder(type.DefaultObject, DudMember) is ({ } own, { } package) ? ClassPath(own.Get<ObjectReference>(DudMember), package) : null);

        double Number(string member, double fallback) => _sources.Number(values, type.ScriptClass, member, fallback);
    }

    private ImmutableArray<ProjectileEffect> Effects(ExportRef projectile)
    {
        return _blueprints.ScriptHolder(projectile, EffectsMember) is ({ } own, { } package)
            ? [.. own.Get<object[]>(EffectsMember).Cast<PropertyBag>().Select(effect => Effect(effect, projectile, package))]
            : [];
    }

    private ProjectileEffect Effect(PropertyBag effect, ExportRef projectile, CookedPackage package)
    {
        PropertyBag damage = effect.Get<PropertyBag>("DamageEffect");
        double explosive = 0;
        foreach (PropertyBag modifier in damage.Get<object[]>("Modifiers", []).Cast<PropertyBag>())
        {
            string tag = modifier.Get<PropertyBag>("SetByCaller").Get("TagName", CookedPackage.NoneName);
            explosive += tag == ExplosiveDamageTag ? ArcDamageModelReader.Number(modifier, "Magnitude", 0)
                : throw new InvalidDataException($"{projectile.Path} gives an effect {tag}, which is not read");
        }

        return new ProjectileEffect(ClassPath(damage.Get<ObjectReference>(EffectMember), package) ?? throw new InvalidDataException($"{projectile.Path} has an effect without a class"),
            explosive, Area(effect.Get<ObjectReference>("TargetType"), projectile, package));
    }

    // The sphere of a target type; none for the script class that gives only the target of the hit.
    private BlastArea? Area(ObjectReference target, ExportRef projectile, CookedPackage package)
    {
        if (_sources.Packages.Reference(package, target.Value) is not { } sphere)
        {
            return ClassPath(target, package) is { } script && _sources.Layouts.NameOf(script, "U") == HitTargetScript ? null
                : throw new InvalidDataException($"{projectile.Path} has an effect on targets that are not read");
        }

        try
        {
            return _explosions.Area(sphere);
        }
        catch (UnsupportedCapabilityException unsupported)
        {
            throw new InvalidDataException($"{projectile.Path}: {unsupported.Message}", unsupported);
        }
    }

    private string? ImpactItem(ExportRef projectile)
    {
        return _blueprints.ScriptHolder(projectile, ImpactItemMember) is ({ } own, { } package) ? ClassPath(own.Get<ObjectReference>(ImpactItemMember), package) : null;
    }

    /// <summary>The path of a class <paramref name="package"/> refers to, a Blueprint class's or a script class's; null for none.</summary>
    private string? ClassPath(ObjectReference reference, CookedPackage package)
    {
        return reference.Value == 0 ? null
            : _sources.Packages.Reference(package, reference.Value) is { } blueprint ? blueprint.Path
            : _sources.Packages.ScriptPath(package.Header.Imports[-reference.Value - 1]);
    }
}
