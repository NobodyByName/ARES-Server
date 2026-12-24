using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>What a shell does where it hits.</summary>
/// <param name="Area">Where its explosion reaches.</param>
/// <param name="HurtsOwner">Whether that includes who fired it.</param>
/// <param name="Effect">The effect it applies; null for the one the ability that fires it gives it.</param>
/// <param name="Carried">The damage it has itself, or null. That does not count for an effect its ability gives it.</param>
internal sealed record ShellBlast(BlastArea Area, bool HurtsOwner, ExportRef? Effect, ArcAttackDamage? Carried);

/// <summary>
/// Reads what a shell or grenade, a world item, does where it hits: the damage component of its Blueprint has the sphere it
/// reaches, the effect it applies and whether it spares who fired it. A shell can leave that effect to the ability that fires
/// it. The effect multiplies the damage of the part that fired the shell, and damage that the shell has itself is added to that.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class ShellReader(ItemSources sources)
{
    private const string DamageComponent = "UDamageWorldItemComponent";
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
    private readonly ArcExplosionReader _explosions = new(sources);
    private readonly DamageEffectReader _effects = new(sources);

    /// <summary>What the damage of the part that fired a shell and the damage the shell has itself add up to.</summary>
    /// <param name="shell">The shell.</param>
    /// <param name="effect">The effect it applies, which multiplies the damage of the part or sets one of its own.</param>
    /// <param name="part">The damage of the part.</param>
    /// <param name="carried">The damage the shell has itself, or null.</param>
    /// <returns>The damage.</returns>
    /// <exception cref="UnsupportedCapabilityException">It is none, or of two types.</exception>
    public ArcAttackDamage Damage(ExportRef shell, ExportRef effect, ArcAttackDamage part, ArcAttackDamage? carried)
    {
        if (_effects.Dealt(effect, () => part) is not [var fired])
        {
            throw new UnsupportedCapabilityException($"{effect.Path} deals damage of several types");
        }

        ArcAttackDamage damage = carried is null ? fired
            : fired.Amount is 0 ? carried
            : fired.Type == carried.Type ? fired with { Amount = fired.Amount + carried.Amount }
            : throw new UnsupportedCapabilityException($"{shell.Path} deals damage of two types");
        return damage.Amount > 0 ? damage : throw new UnsupportedCapabilityException($"{shell.Path} deals no damage: neither it nor the part that fires it has any");
    }

    /// <summary>What a shell does where it hits.</summary>
    /// <param name="shell">Its Blueprint class.</param>
    /// <returns>The blast.</returns>
    /// <exception cref="UnsupportedCapabilityException">It explodes in a way this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    public ShellBlast Blast(ExportRef shell)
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
        return new ShellBlast(_explosions.Area(Resolve(package, target.Get<ObjectReference>(TargetType), TargetType)), values.Get("bServer_CanDamageInstigator", false), effect, carried);
    }

    /// <summary>The effect an ability gives its shell: that of its first impact effect.</summary>
    /// <param name="abilityClass">The ability.</param>
    /// <param name="values">What holds its impact effects.</param>
    /// <param name="package">The package that stores them.</param>
    /// <returns>The effect class.</returns>
    /// <exception cref="UnsupportedCapabilityException">It gives none.</exception>
    public ExportRef Provided(ExportRef abilityClass, PropertyBag values, CookedPackage package) =>
        values.Get<object[]>(ImpactEffects, []) is [PropertyBag first, ..] && first.Get<ObjectReference?>("DamageEffect", null) is { Value: not 0 } reference
            ? Resolve(package, reference, ImpactEffects)
            : throw new UnsupportedCapabilityException($"{abilityClass.Path} gives its shell no effect to apply");

    /// <summary>The export a member names.</summary>
    /// <exception cref="InvalidDataException">It is not in the game files.</exception>
    public ExportRef Resolve(CookedPackage package, ObjectReference reference, string what) =>
        sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{package.Name}: {what} cannot be resolved");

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

    // What a member that names one object or several names, by the package that sets it.
    private IEnumerable<ExportRef> References(ExportRef component, string member) =>
        _blueprints.ScriptHolder(component, member) is not ({ } holder, { } package) ? []
            : (holder.Get<object>(member) as object[] ?? [holder.Get<object>(member)]).Cast<ObjectReference>()
                .Where(reference => reference.Value != 0).Select(reference => Resolve(package, reference, member));
}
