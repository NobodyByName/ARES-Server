using Ares.Common.GameData;
using Ares.GameDataExtract.Characters;
using Ares.GameDataExtract.Enemies.Abilities;
using Ares.GameDataExtract.Items;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.GameDataExtract.Tests;

/// <summary>The rules behind the damage tables: ARC weapon damage from balancing sections, armor zones and bone map merges.</summary>
public sealed class DamageReaderTests
{
    private static readonly string[] s_rifle = ["Part.Decorator.ID.Weapon.Rifle", "Part.Decorator.Group.Indestructible"];

    [Fact]
    public void A_weapon_takes_the_damage_section_matching_its_parts_or_the_script_fallback()
    {
        (GameplayTagQuery, ArcAttackDamage)[] sections =
        [
            (Query("Part.Decorator.ID.Weapon"), new ArcAttackDamage(ArcDamageType.Blunt, 2.5)),
            (Query("Part.Decorator.Group.Explosive"), new ArcAttackDamage(ArcDamageType.Explosive, 30)),
        ];

        Assert.Equal(new ArcAttackDamage(ArcDamageType.Blunt, 2.5), TraceProjectileReader.AttackDamage([s_rifle, s_rifle], sections));
        Assert.Equal(new ArcAttackDamage(ArcWeaponDefaults.DamageType, ArcWeaponDefaults.Damage), TraceProjectileReader.AttackDamage([["Part.Decorator.ID.Frame"]], sections));
    }

    [Fact]
    public void Parts_that_get_different_damages_are_unsupported()
    {
        (GameplayTagQuery, ArcAttackDamage)[] sections = [(Query("Part.Decorator.ID.Weapon"), new ArcAttackDamage(ArcDamageType.Blunt, 2.5))];
        (GameplayTagQuery, ArcAttackDamage)[] twice = [.. sections, (Query("Part.Decorator.ID.Weapon.Rifle"), new ArcAttackDamage(ArcDamageType.Blunt, 3))];

        Assert.Throws<UnsupportedCapabilityException>(() => TraceProjectileReader.AttackDamage([s_rifle, ["Part.Decorator.ID.Frame"]], sections));
        Assert.Throws<UnsupportedCapabilityException>(() => TraceProjectileReader.AttackDamage([s_rifle], twice));
    }

    [Fact]
    public void Armor_zones_read_from_their_names_or_values()
    {
        Assert.Equal(ArmorZone.Legs, ItemDefinitionReaders.Zone("EArmorZone::Legs"));
        Assert.Equal(ArmorZone.Head, ItemDefinitionReaders.Zone((byte)0));
        Assert.Throws<InvalidDataException>(() => ItemDefinitionReaders.Zone("EArmorZone::MAX"));
        Assert.Throws<InvalidDataException>(() => ItemDefinitionReaders.Zone((byte)3));
        Assert.Throws<InvalidDataException>(() => ItemDefinitionReaders.Zone("Legs"));
    }

    [Fact]
    public void A_stored_bone_map_replaces_or_adds_entries_by_name_ignoring_case()
    {
        Dictionary<string, ArmorZone> zones = new(StringComparer.OrdinalIgnoreCase) { ["Head"] = ArmorZone.Head, ["thigh_l"] = ArmorZone.Legs };

        PlayerHealthReader.Merge(zones, [new KeyValuePair<object, object>("head", "EArmorZone::Body"), new KeyValuePair<object, object>("spine_01", (byte)1)], ItemDefinitionReaders.Zone);

        Assert.Equal([("Head", ArmorZone.Body), ("spine_01", ArmorZone.Body), ("thigh_l", ArmorZone.Legs)],
            zones.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => (pair.Key, pair.Value)));
        Assert.Throws<InvalidDataException>(() => PlayerHealthReader.Merge(zones, [new KeyValuePair<object, object>(1, (byte)1)], ItemDefinitionReaders.Zone));
    }

    /// <summary>A query holding only <c>ANY(tag)</c>.</summary>
    private static GameplayTagQuery Query(string tag) => new([tag], [0, 1, 1, 1, 0]);
}
