using System.Text.Json;
using Ares.Common.Game.Players;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Tests;

/// <summary>
/// The raider's health settings and the shield table: their JSON form and checks on made-up data, and the extracted values
/// (<see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class PlayerHealthDataTests
{
    private static readonly PlayerHealthDefinition s_health = new("/Game/Synthetic/BP_Raider.BP_Raider_C", 100, 175, 1, false,
        [new PlayerBoneModifier("head", 2, true), new PlayerBoneModifier("thigh_l", 0.75, false)], PlayerHealthDefaults.BoneArmorZones,
        SyntheticGameData.RaiderBones);

    private static readonly string[] s_raiderHitBones = ["head", "neck_01", "spine_03", "thigh_l", "calf_r", "ball_l", "hand_r"];

    [Fact]
    public void Health_settings_and_shields_read_back_from_their_json()
    {
        ShieldDefinition shield = new("/Game/Synthetic/BP_Shield.BP_Shield_C", 70, 0.425, 0.2, [ArmorZone.Body, ArmorZone.Legs], new ShieldChargeUp(2, 0.25, 1), 0.95, 0.9);

        PlayerHealthDefinition health = JsonSerializer.Deserialize(JsonSerializer.Serialize(s_health, GameDataJsonContext.Default.PlayerHealthDefinition),
            GameDataJsonContext.Default.PlayerHealthDefinition)!;
        ShieldDefinition read = JsonSerializer.Deserialize(JsonSerializer.Serialize(shield, GameDataJsonContext.Default.ShieldDefinition),
            GameDataJsonContext.Default.ShieldDefinition)!;

        Assert.Equal((175.0, s_health.BoneModifiers[0]), (health.MaxDbnoHealth, health.BoneModifiers[0]));
        Assert.Equal(s_health.BoneArmorZones, health.BoneArmorZones);
        Assert.Equal(s_health.Bones, health.Bones);
        Assert.Equal(shield.ArmorZones, read.ArmorZones);
        Assert.Equal(shield.EquipChargeUp, read.EquipChargeUp);
    }

    [Theory]
    [InlineData("health")]
    [InlineData("downed")]
    [InlineData("multiplier")]
    [InlineData("bone")]
    [InlineData("zone")]
    [InlineData("no bones")]
    [InlineData("rootless")]
    [InlineData("orphan")]
    [InlineData("bone twice")]
    public void Health_settings_out_of_range_or_with_a_bone_twice_are_refused(string fault)
    {
        PlayerHealthDefinition health = fault switch
        {
            "health" => s_health with { MaxHealth = 0 },
            "downed" => s_health with { MaxDbnoHealth = double.NaN },
            "multiplier" => s_health with { BoneModifiers = [new PlayerBoneModifier("head", -1, true)] },
            "bone" => s_health with { BoneModifiers = [new PlayerBoneModifier("head", 2, true), new PlayerBoneModifier("Head", 1, false)] },
            "zone" => s_health with { BoneArmorZones = [new PlayerBoneArmorZone("Head", (ArmorZone)3)] },
            "no bones" => s_health with { Bones = [] },
            "rootless" => s_health with { Bones = [new PlayerBone("pelvis", "root")] },
            "orphan" => s_health with { Bones = [new PlayerBone("root", null), new PlayerBone("calf_l", "thigh_l"), new PlayerBone("thigh_l", "root")] },
            _ => s_health with { Bones = [new PlayerBone("root", null), new PlayerBone("head", "root"), new PlayerBone("Head", "root")] },
        };

        GameDataException error = Assert.Throws<GameDataException>(() => new SyntheticGameData().With(content => content with { PlayerHealth = health }).Build());

        Assert.Contains(GameTables.PlayerHealth, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("head", ArmorZone.Head, 2)]
    [InlineData("HEAD", ArmorZone.Head, 2)]
    [InlineData("calf_l", ArmorZone.Legs, 0.75)]
    [InlineData("foot_r", ArmorZone.Legs, 1)]
    [InlineData("neck_01", ArmorZone.Body, 1)]
    [InlineData("root", ArmorZone.Body, 1)]
    [InlineData("hand_l", ArmorZone.Body, 1)]
    public void A_bone_hit_takes_the_zone_and_modifier_of_its_nearest_mapped_ancestor(string bone, ArmorZone zone, double multiplier)
    {
        PlayerHitZones zones = new(new PlayerDamageRules(true, 1, 1, 0.1, 0.3), s_health);

        PlayerHit hit = zones.BoneHit(ArcDamageType.Blunt, 10, bone, 0.5);

        Assert.Equal((zone, multiplier, 0.5), (hit.Zone, hit.BoneMultiplier, hit.Falloff));
    }

    [RealDataFact]
    public void The_extracted_raider_skeleton_puts_each_bone_in_its_ancestors_zone()
    {
        PlayerHitZones zones = new(new PlayerDamageRules(true, 1, 1, 0.1, 0.3), RealGameData.Data.PlayerHealth);

        Assert.Equal(
            [(ArmorZone.Head, 2.0), (ArmorZone.Body, 1.0), (ArmorZone.Body, 1.0), (ArmorZone.Legs, 0.75), (ArmorZone.Legs, 0.75), (ArmorZone.Legs, 0.75), (ArmorZone.Body, 1.0)],
            s_raiderHitBones.Select(bone => (zones.BoneZone(bone), zones.BoneMultiplier(bone))));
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
        Assert.Equal([(0.9, 0.9), (1.0, 1.0), (0.95, 0.95)], shields.Select(shield => (shield.RunSpeedMultiplier, shield.SprintSpeedMultiplier)));
    }
}
