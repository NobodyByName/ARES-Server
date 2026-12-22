using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability fires a projectile that is an actor of its own (it derives from the modified projectile
/// ability script). Everything a missile shares with a bullet is read the same way (see
/// <see cref="TraceProjectileReader"/>), but its range is what it flies in its lifetime. Its explosion is the ability's one
/// impact effect, whose target type is the sphere it reaches.
/// </summary>
/// <param name="sources">The game's assets.</param>
/// <param name="shared">Reads what missiles share with bullets.</param>
internal sealed class MissileReader(ItemSources sources, TraceProjectileReader shared) : IArcAbilityReader
{
    private const string MissileAbility = "UModifiedProjectileAbility";
    private const string ImpactEffects = "ImpactEffects";
    private const string TargetType = "TargetType";

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcExplosionReader _explosions = new(sources);

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && sources.Derives(script, MissileAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model)
    {
        ArcWeapon weapon = shared.Read(capability, model);
        return weapon with
        {
            Ability = weapon.Ability with { BulletRangeMultiplier = ArcWeaponDefaults.MissileLifetime },
            Missile = new ArcMissile(_explosions.Area(Sphere(capability.Ability!.Value))),
        };
    }

    private ExportRef Sphere(ExportRef abilityClass)
    {
        if (_blueprints.ScriptHolder(ArcBlueprints.ClassDefault(abilityClass), ImpactEffects) is not ({ } holder, { } package)
            || holder.Get<object[]>(ImpactEffects) is not [PropertyBag effect])
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} has not exactly one impact effect");
        }

        return effect.Get<ObjectReference?>(TargetType, null) is { Value: not 0 } reference
            ? sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: {TargetType} cannot be resolved")
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} explodes in no sphere");
    }
}
