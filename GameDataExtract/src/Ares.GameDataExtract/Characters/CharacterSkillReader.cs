using System.Collections.Immutable;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Registry;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Skills;

namespace Ares.GameDataExtract.Characters;

/// <summary>
/// Reads the character skills (<see cref="CharacterSkillDefinition"/>): every <c>UCharacterSkillDataAsset</c> the asset
/// registry lists, the gameplay effect Blueprint it names and its name in the menu.
/// </summary>
internal sealed class CharacterSkillReader
{
    private const string EffectMember = "GameplayEffect";
    private const string LevelTagMember = "LevelableGameplayValue";
    private const string LevelValuesMember = "ValuePerLevelData";
    private const string ModifiersMember = "Modifiers";
    private const string MetaDataAssetClass = "/Script/EmbarkUI.UIMetaDataAsset";
    private const string PersistenceMember = "PersistenceDataAsset";
    private const string DisplayNameMember = "DisplayName";

    private readonly ItemSources _sources;
    private readonly GameplayEffectReader _effects;
    private readonly Dictionary<long, string> _names;

    /// <summary>A reader over <paramref name="sources"/>.</summary>
    /// <exception cref="InvalidDataException">Two menu entries name one skill differently.</exception>
    public CharacterSkillReader(ItemSources sources)
    {
        _sources = sources;
        _effects = new GameplayEffectReader(sources);
        _names = DisplayNames(sources);
    }

    /// <summary>Every character skill, ordered by asset name (ordinal).</summary>
    /// <exception cref="InvalidDataException">A skill, its effect or a menu entry cannot be read.</exception>
    public ImmutableArray<CharacterSkillDefinition> Read() =>
        [.. _sources.AssetsOf(CharacterSkillAssets.DataAssetClass).OrderBy(asset => asset.AssetName, StringComparer.Ordinal).Select(Skill)];

    /// <summary>The skill a data asset's stored members and its effect make; members the asset does not store take the script defaults.</summary>
    /// <param name="name">The asset's name.</param>
    /// <param name="assetId">The asset's id.</param>
    /// <param name="displayName">The skill's name in the menu, or null.</param>
    /// <param name="values">The asset's stored members.</param>
    /// <param name="effect">The skill's effect.</param>
    /// <param name="levels">The effect's level tag and values.</param>
    /// <exception cref="InvalidDataException">The asset's category is unknown.</exception>
    internal static CharacterSkillDefinition Definition(string name, long assetId, string? displayName, PropertyBag values, GameplayEffectDefinition effect,
        (string? Tag, IReadOnlyList<double> Values) levels)
    {
        CharacterSkillCategory category = (CharacterSkillCategory)values.Get("SkillCategory", (byte)CharacterSkillCategory.Conditioning);
        return Enum.IsDefined(category)
            ? new CharacterSkillDefinition(name, assetId, displayName, category, values.Get("MaxLevel", CharacterSkillAssets.DefaultMaxLevel),
                values.Get("BelongsToSkillTreeVersion", CharacterSkillAssets.FirstTreeVersion), effect, levels.Tag, levels.Values)
            : throw new InvalidDataException($"{name}: unknown skill category {category}");
    }

    /// <summary>The level tag and values of a levelable skill effect; no tag and no value for a skill that is on or off.</summary>
    /// <param name="effectPath">The effect's class path.</param>
    /// <param name="levelable">Whether the effect derives from the levelable skill effect class.</param>
    /// <param name="values">The members the effect's class default object stores.</param>
    /// <exception cref="InvalidDataException">A levelable effect has no tag, or a modifier takes its magnitude from another tag.</exception>
    internal static (string? Tag, IReadOnlyList<double> Values) Levels(string effectPath, bool levelable, PropertyBag values)
    {
        string? tag = levelable ? values.Get<PropertyBag?>(LevelTagMember, null)?.Get("TagName", "") : null;
        if (levelable && string.IsNullOrEmpty(tag))
        {
            throw new InvalidDataException($"{effectPath} has no {LevelTagMember}");
        }

        foreach (PropertyBag magnitude in values.Get<object[]>(ModifiersMember, []).Cast<PropertyBag>()
            .Select(modifier => modifier.Get<PropertyBag?>("ModifierMagnitude", null)).OfType<PropertyBag>()
            .Where(magnitude => magnitude.Get("MagnitudeCalculationType", (byte)0) == (byte)GameplayMagnitudeKind.SetByCaller))
        {
            string set = magnitude.Get<PropertyBag?>("SetByCallerMagnitude", null)?.Get<PropertyBag?>("DataTag", null)?.Get("TagName", "") ?? "";
            if (tag is null || set != tag)
            {
                throw new InvalidDataException($"{effectPath}: a modifier takes its magnitude from {(set.Length > 0 ? set : "no tag")} instead of the skill's {tag ?? "level value"}");
            }
        }

        return (tag, levelable ? [.. values.Get<object[]>(LevelValuesMember, []).Select(value => (double)(float)value)] : []);
    }

    private CharacterSkillDefinition Skill(RegistryAsset asset)
    {
        CookedPackage package = _sources.Package(asset);
        PropertyBag values = _sources.ReadAsset(asset);
        ExportRef effectClass = _sources.Packages.Reference(package, values.Get(EffectMember, new ObjectReference(0)).Value)
            ?? throw new InvalidDataException($"{asset.PackageName} names no gameplay effect");
        long assetId = _sources.PersistenceId(package, values);
        bool levelable = _effects.BaseClass(effectClass) == CharacterSkillAssets.LevelableEffectClass;
        PropertyBag stored = _effects.Stored(effectClass, levelable ? [LevelTagMember, LevelValuesMember, ModifiersMember] : [ModifiersMember]);
        return Definition(asset.AssetName, assetId, _names.GetValueOrDefault(assetId), values, _effects.Read(effectClass), Levels(effectClass.Path, levelable, stored));
    }

    /// <summary>{asset id: name in the menu} of every skill with a menu entry.</summary>
    private static Dictionary<long, string> DisplayNames(ItemSources sources)
    {
        StringTables tables = new(sources.Packages);
        Dictionary<long, string> names = [];
        foreach (RegistryAsset asset in sources.AssetsOf(MetaDataAssetClass))
        {
            if (sources.Packages.Load(asset.PackageName) is not { } package)
            {
                continue;
            }

            foreach (ZenExport export in package.Exports.Where(export => export.Class.Kind == PackageObjectKind.ScriptImport
                && sources.Packages.ScriptPath(export.Class) == CharacterSkillAssets.MetaDataItemClass))
            {
                PropertyBag values = PropertyReader.ReadPrefix(package, CookedPackage.StartOf(export), sources.ChainOf(new ExportRef(package, export)), out _);
                if (values.Get(PersistenceMember, new ObjectReference(0)) is not { IsNull: false } persistence
                    || sources.PersistenceIdOf(ItemSources.ImportedPackage(package, persistence)) is not { } assetId
                    || tables.Text(values.Get(DisplayNameMember, TextValue.Empty)) is not { } name)
                {
                    continue;
                }

                if (names.TryGetValue(assetId, out string? known) && known != name)
                {
                    throw new InvalidDataException($"{asset.PackageName}: the name {name} of skill {assetId} differs from {known}");
                }

                names[assetId] = name;
            }
        }

        return names;
    }
}
