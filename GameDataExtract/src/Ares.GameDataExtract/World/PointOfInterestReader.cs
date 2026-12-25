using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Ares.Common.Maps;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Scripts;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>
/// Reads a map's points of interest (<see cref="PointOfInterest"/>): the <c>APioneerPointOfInterestVolume</c> actors of
/// the persistent level and the cells. The map marker component (<c>UPOIMapMarkerComponent</c>) gives the loot value
/// (<c>EnemyThreatLevel</c>, the value until a raid sets another one when <c>bDynamicThreatLevel</c> is set) and the loot
/// themes, the ping component (<c>UPingInfoComponent</c>) the string-table key of the area's name
/// (<c>PingInformation.PingDescription</c>), <c>ParentVolume</c> the enclosing area (of the same level), and the brush the
/// hulls (see <see cref="LootVolumeReader"/>; flat elements, which hold no point, are left out). A plain
/// <c>APointOfInterestVolume</c> has no map marker, so no loot value: it is no point of interest here, and an area inside
/// it gets the next one up as its parent. Read every level with <see cref="ReadCell"/>, then <see cref="Build"/>.
/// </summary>
internal sealed partial class PointOfInterestReader
{
    private const string VolumeClass = "APioneerPointOfInterestVolume";
    private const string PlainVolumeClass = "APointOfInterestVolume";
    private const string MarkerClass = "UPOIMapMarkerComponent";
    private const string PingClass = "UPingInfoComponent";
    private const string PingInformationStruct = "FPingInformation";
    private const string ThreatClass = "UDynamicThreaLevelActivityComponent";
    private const string LootValueEnum = "EPointOfInterestEnemyThreatLevel";
    private const int MaxLootThemes = 16;
    private const int MaxParentDepth = 16;
    private const sbyte StringTableHistory = 11;
    private const int PingInformationLeadingMembers = 2;

    private static readonly PackageObjectIndex s_volume = PackageObjectIndex.FromScriptPath("/Script/Angelscript.PioneerPointOfInterestVolume");
    private static readonly PackageObjectIndex s_plainVolume = PackageObjectIndex.FromScriptPath("/Script/Angelscript.PointOfInterestVolume");
    private static readonly PackageObjectIndex s_marker = PackageObjectIndex.FromScriptPath(PointOfInterestClasses.MarkerClass);
    private static readonly PackageObjectIndex s_ping = PackageObjectIndex.FromScriptPath("/Script/Angelscript.PingInfoComponent");
    private static readonly PackageObjectIndex s_threat = PackageObjectIndex.FromScriptPath("/Script/Angelscript.DynamicThreaLevelActivityComponent");
    private static readonly string[] s_threatMembers = ["bUseDefaultMapping", "ThreatLevelMapping", "FallbackThreatLevel"];

    private readonly SceneResolver _scenes;
    private readonly ScriptMemberChain _volume;
    private readonly ScriptMemberChain _marker;
    private readonly HashSet<int> _oneByteVolumeMembers;
    private readonly HashSet<int> _oneByteMarkerMembers;
    private readonly int _pingInformationMembers;
    private readonly StructSchema _plainVolume;
    private readonly StructSchema _threat;
    private readonly List<PointOfInterest> _areas = [];

    // The threat level components of the areas whose loot value a raid sets, by area actor.
    private readonly Dictionary<string, PropertyBag> _threats = new(StringComparer.Ordinal);

    /// <summary>A reader with the member chains of <paramref name="layouts"/>.</summary>
    /// <exception cref="InvalidDataException">A class, struct or enum the reader needs changed.</exception>
    public PointOfInterestReader(SceneResolver scenes, ScriptLayouts layouts)
    {
        _scenes = scenes;
        _volume = ScriptMemberChain.Of(layouts, VolumeClass, PointOfInterestClasses.Marker, "AreaAnnouncementComponent");
        ScriptMemberChain.ExpectReflected(layouts, PlainVolumeClass, "PingInfo", "bDebug", "ParentPointOfInterest", "bConsiderForLocationPing");
        ScriptMemberChain.ExpectReflected(layouts, "AHierarchicalAreaVolume", "ParentVolume", "CachedHierarchyDepth");
        _marker = ScriptMemberChain.Of(layouts, MarkerClass, "MarkerVisibilityType", "MapLayer", "LootThemes", "bCenterMapMarkerInVolume", "bDynamicThreatLevel",
            "EnemyThreatLevel", "LocationImage", "DialogueTag");
        ScriptMemberChain.ExpectReflected(layouts, "UClientMapMarkerComponent", "Tag", "bIsVisible");
        ScriptMemberChain ping = ScriptMemberChain.Of(layouts, PingClass, "PingInformation", "PingVisible_Server", "bAlwaysAttachToRoot", "bSkipPingAttachment",
            "bKeepRelativePositionWhenAttachingToRoot", "FluffyTrackedPrimitiveComponent");
        if (ping.Index("PingInformation") != 0)
        {
            throw new InvalidDataException($"{PingClass}.PingInformation is not the first member");
        }

        string[] information = [.. layouts.Type(PingInformationStruct).Members.Select(member => member.Name)];
        _pingInformationMembers = information.Length;
        information = information[..Math.Min(information.Length, PingInformationLeadingMembers)];
        if (!information.SequenceEqual(["DescriptionCategory", "PingDescription"], StringComparer.Ordinal))
        {
            throw new InvalidDataException($"{PingInformationStruct} members are ({string.Join(", ", information)})");
        }

        ScriptMemberChain.ExpectReflected(layouts, ThreatClass, s_threatMembers);
        ScriptTypeSchemas schemas = layouts.Schemas();
        _threat = schemas.Of(ThreatClass);
        _plainVolume = schemas.Of(PlainVolumeClass);
        ScriptMemberChain.ExpectEnum(layouts, LootValueEnum, nameof(PointOfInterestLootValue.Unknown), nameof(PointOfInterestLootValue.Low),
            nameof(PointOfInterestLootValue.Medium), nameof(PointOfInterestLootValue.High));
        if (_volume.Count != _volume.Index("CachedHierarchyDepth") + 1)
        {
            throw new InvalidDataException($"The {VolumeClass} chain has script members after AHierarchicalAreaVolume");
        }

        _oneByteVolumeMembers = [_volume.Index("bDebug"), _volume.Index("bConsiderForLocationPing")];
        _oneByteMarkerMembers = [_marker.Index("MarkerVisibilityType"), _marker.Index("MapLayer"), _marker.Index("bCenterMapMarkerInVolume"), _marker.Index("bDynamicThreatLevel"),
            _marker.Index("EnemyThreatLevel")];
    }

    /// <summary>Reads the points of interest placed in <paramref name="cell"/>.</summary>
    /// <exception cref="InvalidDataException">A volume, its components or its brush do not decode as expected, or a data layer streams them.</exception>
    public void ReadCell(MapCell cell, CookedPackage level)
    {
        List<(string Actor, string? Name, string? Parent, Marker Marker)> rows = [];
        foreach (ZenExport export in level.Exports.Where(export => export.Class == s_volume))
        {
            string actor = ExportChains.PlacedActorName(level, export) ?? throw new InvalidDataException($"{level.Header.ExportPath(export.Index)} is not a placed actor");
            try
            {
                (ZenExport marker, ZenExport? ping, string? parent) = ReadVolume(level, export);
                Marker shown = ReadMarker(level, marker);
                rows.Add((actor, ping is null ? null : ReadPingName(level, ping), parent, shown));
                if (shown.Dynamic && level.ChildrenOf(export.Index).FirstOrDefault(child => child.Class == s_threat) is { } threat)
                {
                    _threats[actor] = SchemaPrefix.Read(level, threat, _threat, s_threatMembers);
                }
            }
            catch (InvalidDataException error)
            {
                throw new InvalidDataException($"{actor}: {error.Message}", error);
            }
        }

        if (rows.Count == 0)
        {
            return;
        }

        if (MapCells.DataLayer(cell) is { } layer)
        {
            throw new InvalidDataException($"{level.Name}: points of interest in the data layer {layer}");
        }

        HashSet<string> actors = [.. rows.Select(row => row.Actor)];
        if (rows.FirstOrDefault(row => row.Parent is not null && !actors.Contains(row.Parent)) is { Actor: { } orphan })
        {
            throw new InvalidDataException($"{orphan}: the parent volume is not a point of interest");
        }

        IReadOnlyDictionary<string, LootVolumeHulls> volumes = LootVolumeReader.Read(_scenes, level, actors, skipFlat: true);
        _areas.AddRange(rows.Select(row => new PointOfInterest(
            cell.PackageName,
            row.Actor,
            row.Name,
            row.Parent,
            row.Marker.Value,
            row.Marker.Themes,
            volumes[row.Actor].Hulls is { Length: > 0 } hulls ? hulls : throw new InvalidDataException($"{row.Actor}: no hull with volume"),
            row.Marker.Dynamic)));
    }

    /// <summary>The points of interest ordered by actor name (ordinal).</summary>
    /// <exception cref="InvalidDataException">Two of them share an actor name.</exception>
    public ImmutableArray<PointOfInterest> Build() =>
        _areas.GroupBy(area => area.Actor, StringComparer.Ordinal).FirstOrDefault(group => group.Count() > 1) is { } repeated
            ? throw new InvalidDataException($"Several points of interest are named {repeated.Key}")
            : [.. _areas.OrderBy(area => area.Actor, StringComparer.Ordinal)];

    /// <summary>
    /// The loot value a read point of interest gets when an activity sets <paramref name="value"/> on it: the level its
    /// threat level component (<c>UDynamicThreaLevelActivityComponent</c>) maps the value to, else with
    /// <c>bUseDefaultMapping</c> the level of that number, else <c>FallbackThreatLevel</c>.
    /// </summary>
    /// <param name="actor">The actor name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The loot value; null for an actor that is no point of interest whose loot value a raid sets.</returns>
    public PointOfInterestLootValue? LootValueOf(string actor, int value)
    {
        if (!_threats.TryGetValue(actor, out PropertyBag? threat))
        {
            return null;
        }

        byte level = threat.Get<KeyValuePair<object, object>[]>("ThreatLevelMapping", []).FirstOrDefault(entry => (int)entry.Key == value).Value is byte mapped ? mapped
            : threat.Get("bUseDefaultMapping", true) && value is >= 0 and <= (int)PointOfInterestLootValue.High ? (byte)value
            : threat.Get("FallbackThreatLevel", (byte)PointOfInterestLootValue.High);
        return level <= (byte)PointOfInterestLootValue.High ? (PointOfInterestLootValue)level : throw new InvalidDataException($"{actor}: loot value {level}");
    }

    /// <summary>The marker and ping components and the parent volume of a volume actor.</summary>
    private (ZenExport Marker, ZenExport? Ping, string? Parent) ReadVolume(CookedPackage level, ZenExport export)
    {
        UnversionedHeader header = UnversionedHeader.Read(level.Data, CookedPackage.StartOf(export));
        PlacedActorValues values = new(level, export, header);
        Dictionary<int, int> stored = [];
        foreach (UnversionedMember member in header.Members.Where(member => member.Index < _volume.Count))
        {
            stored[member.Index] = !member.IsNonZero ? 0 : _oneByteVolumeMembers.Contains(member.Index) ? values.Byte() : values.Int32();
        }

        int markerValue = stored.GetValueOrDefault(_volume.Index(PointOfInterestClasses.Marker));
        if (markerValue == 0)
        {
            throw new InvalidDataException("no map marker component");
        }

        string? parent = ParentVolume(level, stored.GetValueOrDefault(_volume.Index("ParentVolume")), "ParentVolume");
        if (ParentVolume(level, stored.GetValueOrDefault(_volume.Index("ParentPointOfInterest")), "ParentPointOfInterest") != parent)
        {
            throw new InvalidDataException("ParentPointOfInterest differs from ParentVolume");
        }

        ZenExport marker = OwnExport(level, markerValue, s_marker, PointOfInterestClasses.Marker);
        int pingValue = stored.GetValueOrDefault(_volume.Index("PingInfo"));
        return (marker, pingValue != 0 ? OwnExport(level, pingValue, s_ping, "PingInfo") : null, parent);
    }

    /// <summary>The loot value (and whether a raid sets it) and the loot theme tags of a map marker component.</summary>
    private Marker ReadMarker(CookedPackage level, ZenExport export)
    {
        UnversionedHeader header = UnversionedHeader.Read(level.Data, CookedPackage.StartOf(export));
        PlacedActorValues values = new(level, export, header);
        int lootValue = 0;
        bool dynamic = false;
        string[] themes = [];
        int stop = _marker.Index("LocationImage");
        foreach (UnversionedMember member in header.Members.Where(member => member.IsNonZero))
        {
            if (member.Index >= stop)
            {
                break;
            }

            if (member.Index == _marker.Index("LootThemes"))
            {
                themes = values.GameplayTags(MaxLootThemes);
            }
            else if (_oneByteMarkerMembers.Contains(member.Index))
            {
                byte value = values.Byte();
                lootValue = member.Index == _marker.Index("EnemyThreatLevel") ? value : lootValue;
                dynamic |= member.Index == _marker.Index("bDynamicThreatLevel") && value != 0;
            }
        }

        return lootValue <= (int)PointOfInterestLootValue.High
            ? new Marker((PointOfInterestLootValue)lootValue, dynamic, themes)
            : throw new InvalidDataException($"loot value {lootValue}");
    }

    /// <summary>The string-table key of a ping component's <c>PingInformation.PingDescription</c>, or <see langword="null"/>.</summary>
    private string? ReadPingName(CookedPackage level, ZenExport export)
    {
        UnversionedHeader header = UnversionedHeader.Read(level.Data, CookedPackage.StartOf(export));
        if (!header.IsNonZero(0))
        {
            return null;
        }

        PlacedActorValues values = new(level, export, header);
        UnversionedHeader information = values.StructHeader(_pingInformationMembers);
        if (information.IsNonZero(0))
        {
            values.Byte();
        }

        if (!information.IsNonZero(1))
        {
            return null;
        }

        values.Int32();
        if ((sbyte)values.Byte() != StringTableHistory)
        {
            throw new InvalidDataException("the name is not a string-table text");
        }

        (uint table, uint number) = values.NameWords();
        string key = values.String();
        return number == 0 && table < level.Header.Names.Count && NameKey().IsMatch(key)
            ? key
            : throw new InvalidDataException($"unexpected name text {key}");
    }

    /// <summary>The nearest point of interest up from the area a stored parent reference names, past areas without a map marker.</summary>
    private string? ParentVolume(CookedPackage level, int value, string member)
    {
        for (int depth = 0; value != 0; depth++)
        {
            ZenExport? target = value > 0 && value <= level.Exports.Count ? level.Exports[value - 1] : null;
            if (target is null || depth > MaxParentDepth || ExportChains.PlacedActorName(level, target) is not { } name)
            {
                break;
            }

            if (target.Class == s_volume)
            {
                return name;
            }

            if (target.Class != s_plainVolume)
            {
                break;
            }

            value = SchemaPrefix.Read(level, target, _plainVolume, ["ParentVolume"]).Get("ParentVolume", default(ObjectReference)).Value;
        }

        return value == 0 ? null : throw new InvalidDataException($"{member} is not a point of interest volume of the level");
    }

    private static ZenExport OwnExport(CookedPackage level, int value, PackageObjectIndex type, string member)
    {
        ZenExport? target = value > 0 && value <= level.Exports.Count ? level.Exports[value - 1] : null;
        return target is not null && target.Class == type && target.Name == member ? target : throw new InvalidDataException($"{member} is not the expected export");
    }

    [GeneratedRegex("^[A-Z0-9_]{1,100}$", RegexOptions.CultureInvariant)]
    private static partial Regex NameKey();

    // What a map marker component gives: the loot value, whether a raid sets another one, and the loot themes.
    private sealed record Marker(PointOfInterestLootValue Value, bool Dynamic, string[] Themes);
}
