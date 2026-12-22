using System.Collections.Immutable;
using Ares.GameDataExtract.Blueprints;
using Ares.GameDataExtract.Enemies;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads what the quality levels of a weapon, the upgrades built into it and weapon mods change about it: each is a
/// Blueprint class with a function that changes the weapon's modifiers (see <see cref="WeaponModifierScript"/>). The cooked
/// classes also store a result of that function, but the game works it out again when it starts, and some stored results are
/// those of another class.
/// </summary>
internal sealed class WeaponModifierReader
{
    /// <summary>The quality levels of a weapon.</summary>
    public const int QualityLevels = 4;

    private const string QualitySetMember = "FixedWeaponQuailitySet";
    private const string UpgradesMember = "AppliedItemUpgrades";
    private const string UpgradeModMember = "WeaponMod";
    private const string QualityFunction = "ModifyAttributes";
    private const string ModFunction = "ModifyWeaponAttributes";
    private const string ModifiersStruct = "FWeaponModifiers";

    private readonly ItemSources _sources;
    private readonly ArcBlueprints _blueprints;
    private readonly Dictionary<string, ImmutableArray<WeaponModifiers>> _known = new(StringComparer.Ordinal);

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    /// <exception cref="InvalidDataException">The game's weapon modifiers have no member for a <see cref="WeaponStat"/>.</exception>
    public WeaponModifierReader(ItemSources sources)
    {
        _sources = sources;
        _blueprints = new ArcBlueprints(sources);
        HashSet<string> members = sources.Layouts.Type(ModifiersStruct).Members.Select(member => member.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (Enum.GetNames<WeaponStat>().FirstOrDefault(stat => !members.Contains(stat)) is { } missing)
        {
            throw new InvalidDataException($"{ModifiersStruct} has no member {missing}");
        }
    }

    /// <summary>What each quality level of the weapon class <paramref name="type"/> changes, from 0; empty when it names no quality set.</summary>
    /// <exception cref="InvalidDataException">The set's function cannot be read.</exception>
    public ImmutableArray<WeaponModifiers> Qualities(ItemClass type)
    {
        return _sources.Holder(type.DefaultObject, QualitySetMember) is ({ } own, { } package)
            && _sources.Packages.Reference(package, own.Get<ObjectReference>(QualitySetMember).Value) is { } set
            ? Changes(set, QualityFunction, QualityLevels)
            : [];
    }

    /// <summary>What each upgrade built into the weapon class <paramref name="type"/> changes, in order, less those that only name something.</summary>
    /// <exception cref="InvalidDataException">An upgrade or its function cannot be read.</exception>
    public ImmutableArray<WeaponModifiers> Upgrades(ItemClass type)
    {
        if (_sources.Holder(type.DefaultObject, UpgradesMember) is not ({ } own, { } package))
        {
            return [];
        }

        ImmutableArray<WeaponModifiers>.Builder upgrades = ImmutableArray.CreateBuilder<WeaponModifiers>();
        foreach (ObjectReference reference in own.Get<object[]>(UpgradesMember).Cast<ObjectReference>())
        {
            ExportRef upgrade = _sources.Packages.Reference(package, reference.Value) ?? throw new InvalidDataException($"{type.Path}: an upgrade cannot be resolved");
            if (_sources.Holder(upgrade, UpgradeModMember) is ({ } node, { } holder)
                && _sources.Packages.Reference(holder, node.Get<ObjectReference>(UpgradeModMember).Value) is { } mod)
            {
                upgrades.Add(Changes(mod, ModFunction, 1)[0]);
            }
        }

        return upgrades.ToImmutable();
    }

    /// <summary>What the weapon mod class <paramref name="type"/> changes.</summary>
    /// <exception cref="InvalidDataException">Its function cannot be read.</exception>
    public WeaponModifiers Mod(ItemClass type) => Changes(_blueprints.Export(type.Path), ModFunction, 1)[0];

    /// <summary>
    /// What the function <paramref name="function"/> of the class <paramref name="classExport"/>, or of the nearest parent
    /// class that has it, changes at each of the first <paramref name="levels"/> quality levels.
    /// </summary>
    private ImmutableArray<WeaponModifiers> Changes(ExportRef classExport, string function, int levels)
    {
        if (_known.TryGetValue(classExport.Path, out ImmutableArray<WeaponModifiers> known))
        {
            return known;
        }

        // A class without the function runs its script class's, which changes nothing.
        ImmutableArray<WeaponModifiers> changes = [.. Enumerable.Repeat(WeaponModifiers.None, levels)];
        if (_blueprints.Function(classExport, function) is { } found)
        {
            ImmutableArray<ScriptExpression> statements = BlueprintFunction.Read(found);
            PropertyBag defaults = _sources.Defaults.Resolve(ArcBlueprints.ClassDefault(classExport));
            changes = [.. Enumerable.Range(0, levels).Select(level => WeaponModifierScript.Run(found.Path, statements, reference => NameOf(found.Package, reference), defaults, level))];
        }

        return _known[classExport.Path] = changes;
    }

    /// <summary>The last part of the path of an object a function of <paramref name="package"/> refers to.</summary>
    private string NameOf(CookedPackage package, ScriptReference reference)
    {
        string path = _sources.Packages.Reference(package, reference.Value) is { } target ? target.Path
            : package.IsImportReference(reference.Value) ? _sources.Packages.ScriptPath(package.Header.Imports[-reference.Value - 1]) ?? ""
            : "";
        return path[(path.LastIndexOfAny(['.', ':', '/']) + 1)..];
    }
}
