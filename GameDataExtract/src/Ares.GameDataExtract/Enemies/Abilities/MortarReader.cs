using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads the weapons whose ability derives from the mortar ability script. The turret timing, the muzzles and the damage are
/// read as those of a weapon that fires bullets (see <see cref="TraceProjectileReader"/>); how it aims comes from the
/// ability's <c>Parameters</c>, else <see cref="ArcMortarDefaults"/>. What a shell does where it hits is the damage component
/// of the shell's own Blueprint: the sphere it reaches, the effect it applies and whether it spares who fired it. A shell can
/// leave that effect to the ability that fires it. The effect multiplies the damage of the part that fired the shell, and
/// damage that the shell has itself is added to that. For a shell that bursts into grenades (<see cref="ScatterReader"/>), it is
/// the component of the grenade.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class MortarReader(ItemSources sources) : IArcAbilityReader
{
    private const string MortarAbility = "UMortarProjectileAbility";
    private const string DamageComponent = "UDamageWorldItemComponent";
    private const string Parameters = "Parameters";
    private const string ShellClass = "WorldItemClass";
    private const string TargetType = "Server_TargetType";
    private const string OwnDamage = "Server_AttributeInitEffect";
    private const string Effect = "Server_ModifierEffect";
    private const string MoreEffects = "Server_ModifierEffects";
    private const string EffectSource = "Server_InstigatorSource";
    private const string ImpactEffects = "ImpactEffects";

    // EEffectApplierWorldItemComponentInstigatorSources.ProvidedInstigator: the effect of the ability that fired it.
    private const byte FromAbility = 1;
    private const string FromAbilityName = "EEffectApplierWorldItemComponentInstigatorSources::ProvidedInstigator";

    private readonly ArcBlueprints _blueprints = new(sources);
    private readonly ArcBalancing _balancing = new(sources);
    private readonly ArcExplosionReader _explosions = new(sources);
    private readonly DamageEffectReader _effects = new(sources);
    private readonly ScatterReader _scatters = new(sources);
    private readonly TurretStateMachineReader _stateMachines = new(sources);
    private readonly TraceProjectileReader _weapons = new(sources);

    /// <inheritdoc/>
    public bool Reads(ArcCapability capability) => capability.AbilityScript is { } script && sources.Derives(script, MortarAbility);

    /// <inheritdoc/>
    public ArcWeapon Read(ArcCapability capability, ArcDamageModel model)
    {
        (ExportRef Mesh, IReadOnlyList<SkeletalSocket> Sockets) style = _weapons.Style(_blueprints.Export(capability.ArcClass));
        ArcAttackDamage damage = TraceProjectileReader.AttackDamage([.. capability.PartIds.Select(part => model.Parts[part].Tags)],
            TraceProjectileReader.DamageSections(_balancing.Entry(capability.ArcClass)));
        return Weapon(capability, damage, socket => [.. capability.PartIds.Select(part => TraceProjectileReader.Muzzle(model, part, socket, style))]);
    }

    /// <summary>The weapon of <paramref name="capability"/>, whose ability fires shells.</summary>
    /// <param name="capability">The capability.</param>
    /// <param name="damage">The damage its parts deal.</param>
    /// <param name="muzzles">The muzzles of its parts, by the name of the ability's muzzle socket.</param>
    /// <exception cref="UnsupportedCapabilityException">It has settings this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    internal ArcWeapon Weapon(ArcCapability capability, ArcAttackDamage damage, Func<string, IReadOnlyList<ArcMuzzle>> muzzles)
    {
        ExportRef abilityClass = capability.Ability ?? throw new ArgumentException("The capability grants no ability", nameof(capability));
        ExportRef machineClass = capability.StateMachine ?? throw new UnsupportedCapabilityException("it has no Blueprint state machine");
        if (_blueprints.ScriptHolder(ArcBlueprints.ClassDefault(abilityClass), Parameters) is not ({ } holder, { } package)
            || holder.Get<PropertyBag>(Parameters) is var values && !values.Contains(ShellClass))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} names no shell");
        }

        ExportRef shell = Resolve(package, values.Get<ObjectReference>(ShellClass), ShellClass);
        bool aims = values.Get("bAimWithWeapon", ArcMortarDefaults.AimsGun);
        double aside = Number("MaxDegreesFromWeaponForward", ArcMortarDefaults.MaxGunDegrees);
        if (aims ? aside >= 0 : aside < 0 || !values.Get("bFreeInPitch", false))
        {
            throw new UnsupportedCapabilityException($"{abilityClass.Path} neither turns its gun to its launch nor fires to the side of it at any pitch");
        }

        TurretTiming timing = _stateMachines.ReadTiming(machineClass);
        (ArcScatter Scatter, ExportRef Grenade)? burst = _scatters.Read(shell);
        ExportRef exploding = burst?.Grenade ?? shell;
        (BlastArea area, bool hurtsOwner, ExportRef? own, ArcAttackDamage? carried) = Blast(exploding);

        // Whether a shell hands the effect of its ability on to its grenades is not known.
        ExportRef effect = own ?? (burst is null ? Provided(abilityClass, values, package)
            : throw new UnsupportedCapabilityException($"{exploding.Path} applies the effect of what fired it, which came from a shell"));
        string socket = values.Get("MuzzleSocketName", ArcMortarDefaults.MuzzleSocketName);
        return new ArcWeapon(
            capability.Id,
            capability.Name,
            capability.PartIds,
            capability.RequiredIntactness,
            capability.RequireTargetToStart,
            machineClass.Path,
            timing.WindUpSeconds,
            timing.WindDownSeconds,
            timing.Locks,
            TraceProjectileReader.Pattern(timing.Pattern),
            new ArcProjectileAbility(
                abilityClass.Path,
                shell.Path,
                [effect.Path],
                Number("ProjectileMaxSpeed", ArcMortarDefaults.MaxSpeed),
                ArcWeaponDefaults.MissileLifetime,
                Number("ProjectileWorldGravityScale", ArcMortarDefaults.GravityScale),
                PredictTargetMovement: true,
                Number("VelocityPredictionMultiplier", ArcMortarDefaults.PredictionWeight),
                values.Get("bOnlyPredictVelocityWithSight", ArcMortarDefaults.OnlyPredictWithSight),
                aims ? ArcMortarDefaults.AimedDegrees : aside,
                Number("MuzzleForwardOffset", ArcMortarDefaults.MuzzleForwardOffset),
                socket),
            Together(exploding, _effects.Scale(effect, damage), carried),
            muzzles(socket))
        {
            Mortar = new ArcMortar(
                area,
                hurtsOwner,
                Number("ProjectileRadius", ArcMortarDefaults.ShellRadius),
                values.Contains("FiringAnglesSorted") ? [.. values.Get<object[]>("FiringAnglesSorted").Select(angle => Convert.ToDouble(angle, null))] : ArcMortarDefaults.Angles,
                Number("MaxAllowedAngle", ArcMortarDefaults.MaxDegrees),
                values.Get("bIncreaseAngleByTargetsAngle", ArcMortarDefaults.RaisesForHeight),
                values.Get("NumAllowedTracesPerTrajectory", ArcMortarDefaults.Traces),
                aims,
                values.Get("bOverrideLocationWithLastKnown", ArcMortarDefaults.UsesLastKnown))
            {
                Scatter = burst?.Scatter,
            },
        };

        double Number(string member, double otherwise) => ArcDamageModelReader.Number(values, member, otherwise);
    }

    // What the damage of the part that fired a shell and the damage the shell has itself add up to.
    private static ArcAttackDamage Together(ExportRef shell, ArcAttackDamage fired, ArcAttackDamage? carried)
    {
        ArcAttackDamage damage = carried is null ? fired
            : fired.Amount is 0 ? carried
            : fired.Type == carried.Type ? fired with { Amount = fired.Amount + carried.Amount }
            : throw new UnsupportedCapabilityException($"{shell.Path} deals damage of two types");
        return damage.Amount > 0 ? damage : throw new UnsupportedCapabilityException($"{shell.Path} deals no damage: neither it nor the part that fires it has any");
    }

    // Where a shell's explosion reaches, whether that includes who fired it, the effect it applies (null for the one its
    // ability gives it) and the damage it has itself. That damage does not count for an effect its ability gives it.
    private (BlastArea Area, bool HurtsOwner, ExportRef? Effect, ArcAttackDamage? Carried) Blast(ExportRef shell)
    {
        IReadOnlyList<ExportRef> components = _blueprints.Components(shell, DamageComponent);
        if (components is not [var component])
        {
            throw new UnsupportedCapabilityException($"{shell.Path} has {components.Count} damage components, expected one");
        }

        if (_blueprints.ScriptHolder(component, TargetType) is not ({ } target, { } package))
        {
            throw new UnsupportedCapabilityException($"{shell.Path} explodes in no sphere of its own");
        }

        PropertyBag values = _blueprints.ScriptMembers(component);
        ExportRef? effect = values.Get<object?>(EffectSource, null) is FromAbility or FromAbilityName ? null : OwnEffect(shell, component);
        ArcAttackDamage? carried = effect is not null && References(component, OwnDamage).ToArray() is [var given] ? _effects.Given(given) : null;
        return (_explosions.Area(Resolve(package, target.Get<ObjectReference>(TargetType), TargetType)), values.Get("bServer_CanDamageInstigator", false), effect, carried);
    }

    // The effect a shell's component applies itself. Each one it names is a hit of its own, and so is the script's own effect
    // unless the component sets another or none in its place; only a single hit is read.
    private ExportRef OwnEffect(ExportRef shell, ExportRef component)
    {
        if (_blueprints.ScriptHolder(component, Effect) is null)
        {
            throw new UnsupportedCapabilityException($"{shell.Path} applies the script's own damage effect");
        }

        ExportRef[] effects = [.. References(component, Effect).Concat(References(component, MoreEffects)).DistinctBy(effect => effect.Path)];
        return effects is [var only] ? only : throw new UnsupportedCapabilityException($"{shell.Path} applies {effects.Length} effects, expected one");
    }

    // The effect an ability gives its shell: that of its first impact effect.
    private ExportRef Provided(ExportRef abilityClass, PropertyBag values, CookedPackage package) =>
        values.Get<object[]>(ImpactEffects, []) is [PropertyBag first, ..] && first.Get<ObjectReference?>("DamageEffect", null) is { Value: not 0 } reference
            ? Resolve(package, reference, ImpactEffects)
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} gives its shell no effect to apply");

    // What a member that names one object or several names, by the package that sets it.
    private IEnumerable<ExportRef> References(ExportRef component, string member) =>
        _blueprints.ScriptHolder(component, member) is not ({ } holder, { } package) ? []
            : (holder.Get<object>(member) as object[] ?? [holder.Get<object>(member)]).Cast<ObjectReference>()
                .Where(reference => reference.Value != 0).Select(reference => Resolve(package, reference, member));

    private ExportRef Resolve(CookedPackage package, ObjectReference reference, string what) =>
        sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: {what} cannot be resolved");
}
