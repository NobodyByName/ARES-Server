using Ares.Common.GameData;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Geometry;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>
/// Reads how a mortar's shell bursts into grenades: when, from the class default of its Blueprint, into how many and which
/// way, from its scatter component, and what a grenade does, from the grenade's own Blueprint. What none of them sets is
/// <see cref="ArcScatterDefaults"/>.
/// </summary>
/// <param name="sources">The game's assets.</param>
internal sealed class ScatterReader(ItemSources sources)
{
    private const string ShellScript = "ATarragonScatterWorldItem";
    private const string GrenadeScript = "ATarragonBouncingGrenadeWorldItem";
    private const string ScatterComponent = "UScatterWorldItemComponent";
    private const string GrenadeClass = "ScatterActorClass";
    private const string Pattern = "ScatterPattern";

    // EScatterWorldItemComponentPatterns.ForwardConeRandom: around the way the shell flies.
    private const byte AroundItsWay = 1;
    private const string AroundItsWayName = "EScatterWorldItemComponentPatterns::ForwardConeRandom";

    private readonly ArcBlueprints _blueprints = new(sources);

    /// <summary>How a shell bursts, with the Blueprint of its grenades; null for a shell that does not burst.</summary>
    /// <param name="shell">The shell's Blueprint class.</param>
    /// <exception cref="UnsupportedCapabilityException">It bursts in a way this reader does not read.</exception>
    /// <exception cref="InvalidDataException">Its data is malformed.</exception>
    public (ArcScatter Scatter, ExportRef Grenade)? Read(ExportRef shell)
    {
        IReadOnlyList<ExportRef> components = _blueprints.Components(shell, ScatterComponent);
        if (components.Count == 0 && !Derives(shell, ShellScript))
        {
            return null;
        }

        if (components is not [var component] || !Derives(shell, ShellScript) || _blueprints.ScriptHolder(component, GrenadeClass) is not ({ } holder, { } package))
        {
            throw new UnsupportedCapabilityException($"{shell.Path} scatters in a way of its own");
        }

        PropertyBag values = _blueprints.ScriptMembers(component);
        if (!values.Get("bInheritSpeedFromOwner", false) || !values.Get("bFirstScatterInheritDirection", false) || !values.Get("bUniformMaxSpread", false)
            || values.Get<object?>(Pattern, null) is not (AroundItsWay or AroundItsWayName))
        {
            throw new UnsupportedCapabilityException($"{shell.Path} does not scatter in a ring around the way it flies, at its own speed");
        }

        ExportRef grenade = sources.Packages.Reference(package, holder.Get<ObjectReference>(GrenadeClass).Value)
            ?? throw new InvalidDataException($"{package.Name}: {GrenadeClass} cannot be resolved");
        PropertyBag trigger = _blueprints.ScriptMembers(ArcBlueprints.ClassDefault(shell));
        double widest = ArcDamageModelReader.Number(values, "MaxScatterAngleDegrees", ArcScatterDefaults.MaxDegrees);
        return (new ArcScatter(
            ArcDamageModelReader.Number(trigger, "MinTimeBeforeTrigger", ArcScatterDefaults.MinSeconds),
            ArcDamageModelReader.Number(trigger, "MaxTimeBeforeTrigger", ArcScatterDefaults.MaxSeconds),
            ArcDamageModelReader.Number(trigger, "DistFromImpactToTrigger", ArcScatterDefaults.Distance),
            values.Get("ScatterAmount", ArcScatterDefaults.Count),
            ArcDamageModelReader.Number(values, "MinimumInitialSpeedFromOwner", ArcScatterDefaults.MinSpeed),
            widest * ArcDamageModelReader.Number(values, "MinScatterAngleDegreesFraction", ArcScatterDefaults.MinDegreesShare),
            widest,
            values.Get("Server_InitialSpawnOffset", 0),
            Grenade(grenade)), grenade);
    }

    private ArcGrenade Grenade(ExportRef grenade)
    {
        if (!Derives(grenade, GrenadeScript))
        {
            throw new UnsupportedCapabilityException($"{grenade.Path} is no grenade that hops");
        }

        PropertyBag values = _blueprints.ScriptMembers(ArcBlueprints.ClassDefault(grenade));
        double[] kept = values.Get("bApplyArtificialFrictionOnFirstImpact", true)
            ? values.Get<double[]>("ArtificialFrictionVelocityMultiplierRange", [ArcScatterDefaults.MinKeptSpeed, ArcScatterDefaults.MaxKeptSpeed])
            : [1, 1];
        bool repels = values.Get("bRepelOtherTarragonGrenades", true);
        return new ArcGrenade(
            grenade.Path,
            ArcDamageModelReader.Number(values, "ImpactToSelfImpulseDelay", ArcScatterDefaults.HopSeconds),
            ArcDamageModelReader.Number(values, "ImpactToExplosionDelay", ArcScatterDefaults.ExplodeSeconds),
            ArcDamageModelReader.Number(values, "RandomDelayMaxOffset", ArcScatterDefaults.RandomSeconds),
            values.Get("SelfImpulse", new Vector3D(0, 0, ArcScatterDefaults.HopUp)),
            kept[0],
            kept[1],
            repels ? ArcDamageModelReader.Number(values, "RepelMaxForce", ArcScatterDefaults.RepelForce) : 0,
            repels ? ArcDamageModelReader.Number(values, "RepelMaxDistance", ArcScatterDefaults.RepelDistance) : 0);
    }

    private bool Derives(ExportRef blueprint, string script) =>
        sources.Layouts.NameOf(_blueprints.ScriptClass(blueprint), "A") is { } name && sources.Derives(name, script);
}
