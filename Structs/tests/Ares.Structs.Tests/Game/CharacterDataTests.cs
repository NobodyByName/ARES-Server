using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Tests.Game;

public sealed class CharacterDataTests
{
    private static ReplicationCatalog Catalog => GameReplication.Catalog;

    [Fact]
    public void Attribute_defaults_name_replicated_attributes()
    {
        Assert.Equal(3, CharacterDefaults.AttributeSets.Count);
        foreach (AttributeSetDefaults set in CharacterDefaults.AttributeSets)
        {
            HashSet<string> attributes = [.. Catalog.Records(set.Class).Select(record => Catalog.Property(record.Property).Name)];
            Assert.All(set.Defaults, attribute => Assert.Contains(attribute.Name, attributes));
        }
    }

    [Fact]
    public void Ability_system_and_appearance_use_known_component_classes()
    {
        Assert.True(Catalog.Classes.ContainsKey(CharacterDefaults.AbilitySystem.Class));
        DefaultAppearance appearance = CharacterDefaults.Appearance;
        Assert.True(Catalog.IsA(appearance.ComponentClass, ClassPaths.ActorComponent));
        Assert.All(appearance.SlotSelections, index =>
            Assert.True(index == DefaultAppearance.DefaultSelection || index < appearance.RegistryCount));
    }

    [Fact]
    public void Default_abilities_are_distinct()
    {
        Assert.Equal(12, DefaultAbilities.Raider.Select(grant => (grant.Package, grant.ClassName)).Distinct().Count());
    }

    [Fact]
    public void Added_effect_is_written_as_a_member_stream()
    {
        BitWriter writer = new();
        ActiveGameplayEffects.WriteAdded(writer, 4, 0, [new ActiveEffect(1, 4403, SpawnInEffect.Seconds, 160.9f)]);
        Assert.Equal(
            ("0900000000000000000000000400000004000000143823220000003000000004420000000050000000fc61e810020000402200000080020000c0a20000300000000034e0000000f0303307190200", 619),
            (Convert.ToHexStringLower(writer.ToArray()), writer.Length));
    }

    [Fact]
    public void An_effect_a_character_applies_to_itself_names_it_in_its_context_and_leaves_out_its_empty_arrays()
    {
        BitWriter writer = new();
        ActiveGameplayEffects.WriteAdded(writer, 338, 337,
        [
            new ActiveEffect(59, 5867, 10.1f, 1111.1001f)
            {
                Period = 1,
                Instigator = 18382,
                EffectCauser = 18382,
                Level = ActiveGameplayEffects.DefaultLevel,
                SendsEmptyArrays = false,
            },
        ]);
        Assert.Equal(
            ("a5020000a20200000000000004000000ec00000014b8d632d0cc0c0942000000fc51000000fc61e85022000000c0a2000c3a3f043a3f04300000007f34f0a01957240200", 539),
            (Convert.ToHexStringLower(writer.ToArray()), writer.Length));
    }

    [Fact]
    public void An_effect_with_modifiers_sends_each_magnitude_as_an_array_element()
    {
        ActiveEffect slow = new(2, 4403, 3, 10) { SendsEmptyArrays = false };
        BitWriter plain = new();
        ActiveGameplayEffects.WriteAdded(plain, 2, 1, [slow]);
        BitWriter writer = new();
        ActiveGameplayEffects.WriteAdded(writer, 2, 1, [slow with { ModifierMagnitudes = [0.2f] }]);

        // Up to the stack count both are the same: the list's header, the id, the class, four numbers and two empty tag lists.
        const int Header = 1 + (4 * 32) + 1;
        const int Before = Header + 32 + 1 + (8 + 16) + (3 * 40) + (2 * 9);
        BitReader expected = new(plain.ToArray(), plain.Length);
        BitReader actual = new(writer.ToArray(), writer.Length);
        Assert.Equal(expected.ReadBitArray(Before), actual.ReadBitArray(Before));
        Assert.Equal((8u, 1UL, 1u), (actual.ReadPacked(), actual.ReadBits(16), actual.ReadPacked()));
        Assert.Equal((0.2f, 0u), (BitConverter.UInt32BitsToSingle((uint)actual.ReadBits(32)), actual.ReadPacked()));
        Assert.Equal(expected.ReadBitArray(expected.Remaining), actual.ReadBitArray(actual.Remaining));
    }

    [Fact]
    public void An_electric_shock_stuns_slows_and_leaves_an_immunity()
    {
        Assert.Equal((1, 3, 3), (ElectrifiedEffects.Stun.Duration, ElectrifiedEffects.Slow.Duration, ElectrifiedEffects.Immunity.Duration));
        GameplayEffectModifier slow = Assert.Single(ElectrifiedEffects.Slow.Modifiers);
        Assert.Equal((PropertyNames.MaxSpeedModifier, GameplayModifierOperation.Override, 0.2f), (slow.Attribute, slow.Operation, (float)slow.Magnitude(1)));
        Assert.Empty(ElectrifiedEffects.Slow.GrantedTags);
        Assert.Contains("Status.Electrified", ElectrifiedEffects.Stun.GrantedTags);
        Assert.Equal(["Status.Immunity.Electrified"], ElectrifiedEffects.Immunity.GrantedTags);
    }

    [Fact]
    public void Removed_effect_is_written_by_replication_id()
    {
        BitWriter writer = new();
        ActiveGameplayEffects.WriteRemoved(writer, 21, 19, [1]);
        Assert.Equal(("2b0000002600000004000000000000000400000000", 162), (Convert.ToHexStringLower(writer.ToArray()), writer.Length));
    }

    [Fact]
    public void Effect_lists_reject_invalid_elements()
    {
        Assert.Throws<InvalidPacketException>(() => ActiveGameplayEffects.WriteAdded(new BitWriter(), 2, 0, []));
        Assert.Throws<InvalidPacketException>(() => ActiveGameplayEffects.WriteAdded(new BitWriter(), 2, 0, [new ActiveEffect(1, 4402, 4, 0)]));
        Assert.Throws<InvalidPacketException>(() => ActiveGameplayEffects.WriteAdded(new BitWriter(), 2, 0, [new ActiveEffect(1, 4403, float.NaN, 0)]));
        Assert.Throws<InvalidPacketException>(() => ActiveGameplayEffects.WriteRemoved(new BitWriter(), 3, 2, []));
    }
}
