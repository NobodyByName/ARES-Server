using Ares.Common.Game.Inventory;
using Ares.Common.Game.Players;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.Tests.World;

public sealed class PlayerVitalsTests
{
    private const string ArmorHealthKey = $"{PropertyNames.Armor}.{PropertyNames.Health}";
    private const string MaxArmorKey = $"{PropertyNames.Armor}.{PropertyNames.CurrentMaxArmor}";

    [Fact]
    public void The_join_creates_the_character_attributes_with_the_base_health_values()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        PlayerVitals vitals = session.Member.Vitals;
        Assert.Equal(TestGameData.Raid.PlayerVitals.MaxHealth, vitals.MaxHealth);
        Assert.Equal(TestGameData.Raid.PlayerVitals.DbnoMaxHealth, vitals.DbnoMaxHealth);
        Assert.Equal(vitals.MaxHealth, vitals.Health);
        Assert.Equal(vitals.DbnoMaxHealth, vitals.DbnoHealth);
        Dictionary<string, object?> attributes = InventoryTests.CharacterAttributes(session);
        AssertHealth(attributes, (float)vitals.MaxHealth, (float)vitals.MaxHealth, (float)vitals.DbnoMaxHealth, (float)vitals.DbnoMaxHealth);
    }

    [Fact]
    public void A_health_change_between_frames_replicates_the_health_attributes_once()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        Assert.Empty(InventoryTests.AttributeDeliveries(session));
        session.Service(at);
        Assert.Empty(InventoryTests.AttributeDeliveries(session));

        PlayerVitals vitals = session.Member.Vitals;
        vitals.SetHealth(vitals.MaxHealth - 25);
        vitals.SetDbnoHealth(vitals.DbnoMaxHealth / 2);
        int frames = session.Channels.BlackboardFrames;
        session.Service(at + 0.1);
        Assert.Equal(frames, session.Channels.BlackboardFrames);
        // Only the changed values go.
        Dictionary<string, object?> update = Assert.Single(InventoryTests.AttributeDeliveries(session));
        Assert.Equal((float)(vitals.MaxHealth - 25), update[$"{PropertyNames.Health}.{PropertyNames.CurrentValue}"]);
        Assert.Equal((float)(vitals.DbnoMaxHealth / 2), update[$"{PropertyNames.DbnoHealth}.{PropertyNames.BaseValue}"]);
        Assert.Equal(4, update.Count);

        // Unchanged health, or a change below float precision, sends nothing more.
        session.Service(at + 0.2);
        vitals.SetHealth(vitals.Health + 1e-9);
        session.Service(at + 0.3);
        Assert.Single(InventoryTests.AttributeDeliveries(session));

        // Health is limited to its range.
        vitals.SetHealth(-5);
        Assert.Equal(0, vitals.Health);
        vitals.SetHealth(vitals.MaxHealth * 2);
        Assert.Equal(vitals.MaxHealth, vitals.Health);
    }

    [Fact]
    public void Weight_and_health_changed_at_one_frame_go_out_in_one_attribute_update()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        RaidInventory inventory = session.Member.Inventory;
        double weight = inventory.Weight;
        (uint start, double at) = session.Settle(30, 100);
        session.Input(start, start + 1, position: session.Member.Spawn.Location, inventory: InventoryTests.Drop(inventory.Backpack, 3));
        session.Input(start + 1, start + 2, position: session.Member.Spawn.Location);
        Assert.NotEqual(weight, inventory.Weight);
        session.Member.Vitals.SetHealth(10);
        session.Service(at);
        Dictionary<string, object?> update = Assert.Single(InventoryTests.AttributeDeliveries(session));
        Assert.Equal((float)inventory.Weight, update[$"{PropertyNames.Weight}.{PropertyNames.CurrentValue}"]);
        Assert.Equal(10f, update[$"{PropertyNames.Health}.{PropertyNames.CurrentValue}"]);
        Assert.Equal(6, update.Count);
    }

    [Fact]
    public void Draining_the_shield_between_frames_resends_it_once()
    {
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield());
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        int sent = ShieldTests.ShieldDeliveries(session).Count;
        PlayerVitals vitals = session.Member.Vitals;
        Assert.Equal(new ShieldVitals(40, 40, TestGameData.Items.Shields[vitals.ShieldItem!.AssetIndex].DamageMitigationPerPlate), vitals.Shield);

        Assert.True(vitals.SetShieldHealth(12.5));
        session.Service(at);
        List<StableSubobjectContent> deliveries = ShieldTests.ShieldDeliveries(session);
        Assert.Equal(sent + 1, deliveries.Count);
        Dictionary<string, object?> shield = ShieldTests.ShieldProperties(session, deliveries[^1].Content);
        Assert.Equal(12.5, shield[ArmorHealthKey]);
        Assert.False(shield.ContainsKey(MaxArmorKey));

        session.Service(at + 0.1);
        Assert.Equal(sent + 1, ShieldTests.ShieldDeliveries(session).Count);
        Assert.True(vitals.SetShieldHealth(100));
        Assert.Equal(40, vitals.Shield.Health);
    }

    [Fact]
    public void Wearing_the_shield_to_zero_breaks_it_and_the_worn_shield_goes_home()
    {
        PlayerLoadout loadout = ShieldTests.WithShield();
        InventoryItem brought = loadout.Items.Single(item => item.GameAssetId == TestGameData.Data.Names.LightShield.AssetId);
        ScriptedPlayer session = new(loadout: loadout);
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        RaidInventory inventory = session.Member.Inventory;
        PlayerVitals vitals = session.Member.Vitals;
        uint version = inventory.Version;

        Assert.True(vitals.WearShield(0.2));
        Assert.Equal(0.3, inventory.Shield!.Durability, precision: 9);
        Assert.Equal(version + 1, inventory.Version);
        Assert.Equal(40, vitals.Shield.Health);
        InventoryItem home = inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.Shield).Item;
        Assert.Equal(brought.InstanceId, home.InstanceId);
        Assert.Equal(30, home.Durability, precision: 9);
        Assert.Equal(brought.MaxDurability, home.MaxDurability);

        Assert.True(vitals.WearShield(1));
        Assert.Equal(0, inventory.Shield!.Durability);
        Assert.Equal(default, vitals.Shield);
        Assert.False(vitals.WearShield(0.1));
        Assert.False(vitals.SetShieldHealth(10));
        session.Service(at);
        Dictionary<string, object?> shield = ShieldTests.ShieldProperties(session, ShieldTests.ShieldDeliveries(session)[^1].Content);
        Assert.Equal(0.0, shield[ArmorHealthKey]);
        Assert.Equal(0.0, shield[MaxArmorKey]);
        Assert.Equal(0, inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.Shield).Item.Durability);
    }

    [Fact]
    public void A_shield_keeps_its_health_while_unequipped()
    {
        RaidInventory inventory = new(TestGameData.Items, ShieldTests.WithShield(inBackpack: true));
        PlayerVitals vitals = new(TestGameData.Raid.PlayerVitals, TestGameData.Raid.PlayerDamage, inventory);
        Assert.Equal(default, vitals.Shield);
        Assert.False(vitals.SetShieldHealth(5));

        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, 5, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        Assert.Equal(0, vitals.Shield.Health);
        Assert.Equal(40, vitals.StoredShieldHealth);
        Assert.True(vitals.SetShieldHealth(15));
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 5)));
        Assert.Null(vitals.ShieldItem);
        Assert.Equal(default, vitals.Shield);

        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Backpack, 5, inventory.Loadout, InventoryBlackboard.ArmorSlot)));
        Assert.Equal(new ShieldVitals(0, 40, TestGameData.Items.Shields[vitals.ShieldItem!.AssetIndex].DamageMitigationPerPlate), vitals.Shield);
        Assert.Equal(15, vitals.StoredShieldHealth);
    }

    [Fact]
    public void The_base_vitals_come_from_the_game_data()
    {
        Assert.Equal(new PlayerBaseVitals(TestGameData.Data.PlayerHealth.MaxHealth, TestGameData.Data.PlayerHealth.MaxDbnoHealth), TestGameData.Raid.PlayerVitals);
    }

    [Fact]
    public void Wasp_bullets_drain_and_wear_a_light_shield_as_the_game_does_then_take_full_damage_and_the_shield_keeps_its_charge()
    {
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield());
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        RaidInventory inventory = session.Member.Inventory;
        PlayerVitals vitals = session.Member.Vitals;
        List<PlayerDamageOutcome> raised = [];
        vitals.Damaged += raised.Add;
        PlayerHit bullet = TestGameData.Raid.PlayerHitZones.ArcWeaponHit(TestGameData.Arc(Arcs.Wasp).Weapon!, 0.5)!;
        Assert.Equal(new PlayerHit(ArcDamageType.Blunt, 2.5, ArmorZone.Body), bullet);
        Assert.Equal((true, true, true, false), (vitals.HasShield, vitals.ShieldIsFull, vitals.IsFullHealth, vitals.IsDbno));

        PlayerDamageOutcome first = vitals.ApplyDamage(bullet);
        Assert.Equal(98.5, first.CurrentHealth, precision: 6);
        Assert.Equal(37.5, vitals.Shield.Health);
        Assert.Equal(37.5, inventory.Shield!.ArmorValue);
        Assert.Equal(0.4875, inventory.Shield.Durability, precision: 6);
        Assert.False(vitals.ShieldIsFull);
        session.Service(at);
        Assert.Equal(37.5, ShieldTests.ShieldProperties(session, ShieldTests.ShieldDeliveries(session)[^1].Content)[ArmorHealthKey]);

        for (int hit = 1; hit < 16; hit++)
        {
            vitals.ApplyDamage(bullet);
        }

        Assert.Equal(76, vitals.Health, precision: 5);
        Assert.Equal(0, vitals.Shield.Health);
        Assert.Equal(0.3, inventory.Shield.Durability, precision: 6);
        Assert.True(raised[^1].ShieldBroke);
        PlayerDamageOutcome unshielded = vitals.ApplyDamage(bullet);
        Assert.Equal(2.5, unshielded.HealthDealt, precision: 9);
        Assert.Equal(0.3, inventory.Shield.Durability, precision: 6);
        Assert.Equal(30, inventory.CarriedHome(RaidOutcomes.Extracted).Single(item => item.Place == CarriedPlaces.Shield).Item.Durability, precision: 6);
        Assert.Equal(17, raised.Count);

        // The charge stays with the item when it moves.
        vitals.SetShieldHealth(12);
        Assert.True(inventory.Apply(ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 5)));
        Assert.Equal(12, inventory.Containers[inventory.Backpack].Items[5]!.ArmorValue);
        Assert.False(vitals.HasShield);
    }

    [Fact]
    public void Damage_goes_through_the_raid_log_and_a_hit_without_damage_raises_nothing()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        PlayerVitals vitals = session.Member.Vitals;
        int raised = 0;
        vitals.Damaged += _ => raised++;

        vitals.ApplyDamage(new PlayerHit(ArcDamageType.Blunt, 0, ArmorZone.Body));
        PlayerHitSource shown = new(0, null, null, default, default, default, TestGameData.Raid.Data.Names.BulletDamageTag);
        PlayerDamageOutcome hit = session.Raid.PlayerDamage.Apply(session.Member, new PlayerHit(ArcDamageType.Thermal, 10, ArmorZone.Body), "operator", shown);

        Assert.Equal((1, 90.0), (raised, vitals.Health));
        Assert.Equal(10, hit.HealthDealt);
        Assert.Equal("raid_player_damage", PlayerDamageLog.EventName);
        Assert.Equal("player 42 hit by operator on Body with Thermal 10 (dominant Thermal): raw 10 health 100 -> 90 shield 0 -> 0 durability -0",
            Assert.Single(session.Raid.PlayerDamage.Events));

        // Damage is lethal: the last health downs the character.
        vitals.ApplyDamage(new PlayerHit(ArcDamageType.ArmorBypass, 500, ArmorZone.Head));
        Assert.Equal((0.0, PlayerStateStatus.Dbno), (vitals.Health, vitals.Status));
    }

    [Fact]
    public void Healing_stops_at_max_health_and_replicates_the_health_once()
    {
        ScriptedPlayer session = new(loadout: InventoryTests.StandardLoadout());
        session.Possess();
        (_, double at) = session.Settle(30, 100);
        PlayerVitals vitals = session.Member.Vitals;
        vitals.SetHealth(60);
        session.Service(at);
        int sent = InventoryTests.AttributeDeliveries(session).Count;

        Assert.Equal(25, vitals.Heal(25));
        Assert.Equal(15, vitals.Heal(50));
        Assert.Equal(0, vitals.Heal(10));
        Assert.True(vitals.IsFullHealth);
        Assert.Throws<ArgumentOutOfRangeException>(() => vitals.Heal(-1));
        session.Service(at + 0.1);
        Dictionary<string, object?> update = InventoryTests.AttributeDeliveries(session)[^1];
        Assert.Equal(sent + 1, InventoryTests.AttributeDeliveries(session).Count);
        Assert.Equal((float)vitals.MaxHealth, update[$"{PropertyNames.Health}.{PropertyNames.CurrentValue}"]);
    }

    private static void AssertHealth(Dictionary<string, object?> attributes, float health, float maxHealth, float dbnoHealth, float dbnoMaxHealth)
    {
        foreach ((string name, float value) in ((string, float)[])[
            (PropertyNames.Health, health),
            (PropertyNames.MaxHealth, maxHealth),
            (PropertyNames.DbnoHealth, dbnoHealth),
            (PropertyNames.DbnoMaxHealth, dbnoMaxHealth),
        ])
        {
            Assert.Equal(value, attributes[$"{name}.{PropertyNames.BaseValue}"]);
            Assert.Equal(value, attributes[$"{name}.{PropertyNames.CurrentValue}"]);
        }
    }
}
