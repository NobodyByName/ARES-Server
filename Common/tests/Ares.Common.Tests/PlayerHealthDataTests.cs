using System.Text.Json;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Tests;

/// <summary>
/// The raider's health settings and the shield table: their JSON form and checks on made-up data, and the extracted values
/// (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class PlayerHealthDataTests
{
    private static readonly PlayerHealthDefinition s_health = new("/Game/Synthetic/BP_Raider.BP_Raider_C", 100, 175, 1, false,
        [new PlayerBoneModifier("head", 2, true)], PlayerHealthDefaults.BoneArmorZones);

    [Fact]
    public void Health_settings_and_shields_read_back_from_their_json()
    {
        ShieldDefinition shield = new("/Game/Synthetic/BP_Shield.BP_Shield_C", 70, 0.425, 0.2, [ArmorZone.Body, ArmorZone.Legs], new ShieldChargeUp(2, 0.25, 1));

        PlayerHealthDefinition health = JsonSerializer.Deserialize(JsonSerializer.Serialize(s_health, GameDataJsonContext.Default.PlayerHealthDefinition),
            GameDataJsonContext.Default.PlayerHealthDefinition)!;
        ShieldDefinition read = JsonSerializer.Deserialize(JsonSerializer.Serialize(shield, GameDataJsonContext.Default.ShieldDefinition),
            GameDataJsonContext.Default.ShieldDefinition)!;

        Assert.Equal((175.0, s_health.BoneModifiers[0]), (health.MaxDbnoHealth, health.BoneModifiers[0]));
        Assert.Equal(s_health.BoneArmorZones, health.BoneArmorZones);
        Assert.Equal(shield.ArmorZones, read.ArmorZones);
        Assert.Equal(shield.EquipChargeUp, read.EquipChargeUp);
    }

    [Theory]
    [InlineData("health")]
    [InlineData("downed")]
    [InlineData("multiplier")]
    [InlineData("bone")]
    [InlineData("zone")]
    public void Health_settings_out_of_range_or_with_a_bone_twice_are_refused(string fault)
    {
        PlayerHealthDefinition health = fault switch
        {
            "health" => s_health with { MaxHealth = 0 },
            "downed" => s_health with { MaxDbnoHealth = double.NaN },
            "multiplier" => s_health with { BoneModifiers = [new PlayerBoneModifier("head", -1, true)] },
            "bone" => s_health with { BoneModifiers = [new PlayerBoneModifier("head", 2, true), new PlayerBoneModifier("Head", 1, false)] },
            _ => s_health with { BoneArmorZones = [new PlayerBoneArmorZone("Head", (ArmorZone)3)] },
        };

        GameDataException error = Assert.Throws<GameDataException>(() => new SyntheticGameData().With(content => content with { PlayerHealth = health }).Build());

        Assert.Contains(GameTables.PlayerHealth, error.Message, StringComparison.Ordinal);
    }

    [RealDataFact]
    public void The_extracted_raider_has_its_cooked_health_and_headshot_multiplier()
    {
        PlayerHealthDefinition health = RealGameData.Data.PlayerHealth;

        Assert.Equal(PlayerClasses.Pawn.Class, health.CharacterClass);
        Assert.Equal((100.0, 175.0, 1.0, false), (health.MaxHealth, health.MaxDbnoHealth, health.DefaultDamageMultiplier, health.DefaultCritical));
        Assert.Equal(
            [new PlayerBoneModifier("head", 2, true), new PlayerBoneModifier("thigh_l", 0.75, false), new PlayerBoneModifier("thigh_r", 0.75, false)],
            health.BoneModifiers);
        Assert.Equal(PlayerHealthDefaults.BoneArmorZones, health.BoneArmorZones);
    }

    [RealDataFact]
    public void The_extracted_shields_cover_every_zone_with_their_cooked_values()
    {
        ShieldDefinition[] shields = [.. RealGameData.Data.Items.Shields];

        Assert.Equal(["HeavyBody", "LightBody", "MediumBody"], shields.Select(shield => shield.ItemClass.Split('_')[^2]));
        Assert.Equal([(90.0, 0.525, 0.15), (40.0, 0.4, 0.2), (70.0, 0.425, 0.2)],
            shields.Select(shield => (shield.MaxArmorHealth, shield.DamageMitigationPerPlate, shield.DurabilityLossFromArmorDamage)));
        Assert.All(shields, shield => Assert.Equal([ArmorZone.Body, ArmorZone.Head, ArmorZone.Legs], shield.ArmorZones));
        Assert.All(shields, shield => Assert.Equal(new ShieldChargeUp(2, 0.25, 1), shield.EquipChargeUp));
    }
}
