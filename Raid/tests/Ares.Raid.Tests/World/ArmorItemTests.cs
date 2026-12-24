using Ares.Common.Game.Players;
using Ares.Raid.World.Healing;
using Ares.Raid.World.Inventory;
using Ares.Raid.World.Players;
using Ares.Structs.Core.Serialization;
using Ares.Structs.Game.Enemies;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;
using Ares.Structs.Net.Session;

namespace Ares.Raid.Tests.World;

/// <summary>The equipped shield's item object: its creation on the player controller's channel, its equipped-armor reference and its resent values.</summary>
public sealed class ArmorItemTests
{
    private const int ControllerChannel = 2;
    private const int PawnChannel = 6;

    [Fact]
    public void Joining_with_a_shield_creates_its_item_object_owned_by_the_character_with_its_values()
    {
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        Linked(session, frame, at);
        ContainerItem? shield = session.Member.Inventory.Shield;
        Assert.NotNull(shield);
        ulong armor = Assert.NotNull(session.Channels.ArmorItemObject);
        string shieldClass = session.Raid.Imports.ShieldItemClasses[shield.AssetIndex];
        Assert.Equal(TestGameData.Items.Shields[shield.AssetIndex].ItemClass, shieldClass);
        StaticObjectExport export = Assert.Single(session.Sent.Where(bunch => bunch.PackageExports)
            .SelectMany(bunch => ObjectExports.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Exports.Records.Values.OfType<StaticObjectExport>()),
            record => record.Guid == session.Raid.Imports.Classes[shieldClass]);
        Assert.Equal(ArmorItemProperties.ExportChecksum, export.Checksum);

        // The shield's object is created last in the bunch that creates the held items' objects: its creation, then its
        // durability and armor value.
        List<(ChannelBunch Bunch, DynamicSubobjectContent Item)> blocks = session.ItemObjectBlocks();
        Assert.Equal([.. session.Player.HeldItems.Values, armor, armor], blocks.Select(block => block.Item.Guid));
        Assert.Single(blocks.Select(block => block.Bunch).Distinct());
        DynamicSubobjectContent created = blocks[^2].Item;
        Assert.Equal((session.Raid.Imports.Classes[shieldClass], session.Player.Pawn), (created.ClassGuid, created.OuterGuid));
        Dictionary<string, object?> values = Codec(session, [armor]).Decode(new PropertyLayout(GameReplication.Catalog, ClassPaths.ItemBase), created.Content);
        Assert.Equal(shield.Id.ToString("N"), string.Concat(((string[])[PropertyNames.A, PropertyNames.B, PropertyNames.C, PropertyNames.D])
            .Select(name => unchecked((uint)Assert.IsType<int>(values[$"{PropertyNames.Id}.{name}"])).ToString("x8", System.Globalization.CultureInfo.InvariantCulture))));
        Assert.Equal(shield.Durability, values[PropertyNames.DurabilityVal]);
        DynamicSubobjectContent initial = blocks[^1].Item;
        Assert.Equal((armor, created.ClassGuid, session.Player.Pawn), (initial.Guid, initial.ClassGuid, initial.OuterGuid));
        Assert.Equal(new ArmorItemProperties(shield.Durability, session.Member.Vitals.Shield.MaxHealth), ArmorItemProperties.Read(initial.Content));

        (ulong Equipped, IReadOnlyList<object?> Known) references = Assert.Single(References(session, armor));
        Assert.Equal(armor, references.Equipped);
        Assert.Equal([.. session.Player.HeldItems.Values.Select(guid => (object?)guid), armor], references.Known);
    }

    [Fact]
    public void Damage_to_the_shield_resends_the_items_armor_value_and_its_worn_durability()
    {
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        (frame, at) = Linked(session, frame, at);
        ulong armor = Assert.NotNull(session.Channels.ArmorItemObject);

        session.Sent.Clear();
        Assert.Equal(AdminRefusal.None, session.Channels.Damage(10, ArcDamageType.Blunt, out PlayerDamageOutcome? outcome));
        session.Service(at);
        ContainerItem? shield = session.Member.Inventory.Shield;
        Assert.NotNull(shield);
        Assert.True(outcome!.CurrentShieldHealth < session.Member.Vitals.Shield.MaxHealth);
        Assert.Equal(0.5 - (TestGameData.Items.Shields[shield.AssetIndex].DurabilityLossFromArmorDamage * 10 / 40), shield.Durability, precision: 9);
        Assert.Equal(new ArmorItemProperties(shield.Durability, outcome.CurrentShieldHealth), Values(Assert.Single(Bunches(session, armor))));

        // The health component's shield goes out as before.
        Assert.Contains(ShieldTests.ShieldDeliveries(session), content => content.Content.HasRepLayout && ShieldTests.ShieldProperties(session, content.Content)
            .TryGetValue($"{PropertyNames.Armor}.{PropertyNames.Health}", out object? health) && Equals(health, outcome.CurrentShieldHealth));

        // Nothing changed: nothing is resent.
        session.Sent.Clear();
        session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
        session.Service(at + 0.1);
        Assert.Empty(Bunches(session, armor));
    }

    [Fact]
    public void A_shield_item_is_usable_on_a_drained_shield_and_its_charge_is_resent_on_the_item()
    {
        HealingItemDefinition item = TestGameData.Data.Items.HealingItems.First(candidate => candidate is { Kind: HealingEffectKind.Shield, OverTime: false, InfiniteUses: false });
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield());
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        (frame, at) = Linked(session, frame, at);
        ulong armor = Assert.NotNull(session.Channels.ArmorItemObject);
        PlayerHealing healing = session.Member.Healing;
        Assert.Equal(HealingRefusal.ShieldFull, HealingRules.CanUse(item, healing.Vitals, double.PositiveInfinity));

        Assert.Equal(AdminRefusal.None, session.Channels.Damage(30, ArcDamageType.Blunt, out PlayerDamageOutcome? outcome));
        session.Sent.Clear();
        session.Service(at);
        ArmorItemProperties drained = Values(Assert.Single(Bunches(session, armor)));
        Assert.Equal(outcome!.CurrentShieldHealth, drained.ArmorValue);
        Assert.True(drained.ArmorValue < session.Member.Vitals.Shield.MaxHealth);
        Assert.Equal(HealingRefusal.None, HealingRules.CanUse(item, healing.Vitals, double.PositiveInfinity));

        healing.Complete(new CompletedUse(item, Guid.Empty, frame), at, default);
        session.Sent.Clear();
        session.Service(at + 0.1);
        Assert.Equal(drained with { ArmorValue = session.Member.Vitals.Shield.MaxHealth }, Values(Assert.Single(Bunches(session, armor))));
    }

    [Fact]
    public void Equipping_a_shield_creates_its_object_and_removing_it_clears_the_equipped_armor()
    {
        ScriptedPlayer session = new(loadout: ShieldTests.WithShield(inBackpack: true));
        session.Possess();
        (uint frame, double at) = session.Settle(30, 100);
        (frame, at) = Linked(session, frame, at);
        Assert.Null(session.Channels.ArmorItemObject);
        RaidInventory inventory = session.Member.Inventory;

        // The join named the held items' objects with no equipped armor.
        Assert.Equal(0UL, Assert.Single(References(session, null)).Equipped);
        session.Sent.Clear();
        session.Input(frame, frame + 1, position: session.Member.Spawn.Location, inventory: ShieldTests.Swap(inventory.Backpack, 5, inventory.Loadout, InventoryBlackboard.ArmorSlot));
        (frame, at) = Linked(session, frame + 1, at);
        ulong armor = Assert.NotNull(session.Channels.ArmorItemObject);
        Assert.Single(Bunches(session, armor));
        Assert.Equal(armor, Assert.Single(References(session, armor)).Equipped);

        session.Sent.Clear();
        session.Input(frame, frame + 1, position: session.Member.Spawn.Location, inventory: ShieldTests.Swap(inventory.Loadout, InventoryBlackboard.ArmorSlot, inventory.Backpack, 5));
        Linked(session, frame + 1, at);
        Assert.Null(session.Channels.ArmorItemObject);
        Assert.Empty(Bunches(session, armor));
        (ulong Equipped, IReadOnlyList<object?> Known) cleared = Assert.Single(References(session, armor));
        Assert.Equal(0UL, cleared.Equipped);
        Assert.Equal(session.Player.HeldItems.Values.Select(guid => (object?)guid), cleared.Known);
    }

    // Standing inputs with services until the client has had a few more frames and services: the shield's object is created.
    private static (uint Frame, double At) Linked(ScriptedPlayer session, uint frame, double at)
    {
        for (int step = 0; step < 4; step++)
        {
            session.Input(frame, frame + 3, position: session.Member.Spawn.Location);
            session.Service(at);
            (frame, at) = (frame + 3, at + 0.1);
        }

        return (frame, at);
    }

    // The bunches on an item object, in the order they went out.
    private static List<ChannelBunch> Bunches(ScriptedPlayer session, ulong itemObject) =>
        [.. session.Sent.Where(bunch => bunch is { Channel: ControllerChannel, Opened: false, PackageExports: false, PayloadBits: > 2 } && Subobject(bunch) == itemObject)];

    private static ArmorItemProperties Values(ChannelBunch bunch) =>
        ArmorItemProperties.Read(DynamicSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits)).Content);

    // Deliveries on the character's channel setting the inventory's equipped armor: the armor and the known items.
    private static List<(ulong Equipped, IReadOnlyList<object?> Known)> References(ScriptedPlayer session, ulong? armor)
    {
        PropertyCodec codec = Codec(session, armor is { } item ? [item] : []);
        List<(ulong, IReadOnlyList<object?>)> found = [];
        foreach (ChannelBunch bunch in session.Sent.Where(bunch => bunch is { Channel: PawnChannel, Opened: false, PackageExports: false, PayloadBits: > 2 }
            && Subobject(bunch) == session.Player.Inventory))
        {
            StableSubobjectContent content = StableSubobjectContent.Read(new BitReader(bunch.Payload, bunch.PayloadBits));
            if (content.Content.HasRepLayout && codec.Decode(new PropertyLayout(GameReplication.Catalog, ClassPaths.InventoryComponent), content.Content)
                is { } values && values.TryGetValue(PropertyNames.EquippedArmor, out object? equipped))
            {
                found.Add(((ulong)equipped!, Assert.IsType<IReadOnlyList<object?>>(values[PropertyNames.KnownReplicatedItems], exactMatch: false)));
            }
        }

        return found;
    }

    private static PropertyCodec Codec(ScriptedPlayer session, IEnumerable<ulong> itemObjects)
    {
        Dictionary<ulong, string> objects = session.Raid.State.Objects([]);
        foreach (ulong guid in session.Player.HeldItems.Values.Concat(itemObjects))
        {
            objects[guid] = ClassPaths.ItemBase;
        }

        return new PropertyCodec(new ValueCodec(GameReplication.Catalog, [KnownEnums.NetRole], objects));
    }

    private static ulong Subobject(ChannelBunch bunch)
    {
        BitReader reader = new(bunch.Payload, bunch.PayloadBits);
        reader.ReadBit();
        return reader.ReadBit() ? 0 : NetGuid.Read(reader);
    }
}
