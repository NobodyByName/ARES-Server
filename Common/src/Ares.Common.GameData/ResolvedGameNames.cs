using System.Runtime.CompilerServices;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Cosmetics;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Loot;
using Ares.Structs.Game.Movement;
using Ares.Structs.Net.GameplayTags;

namespace Ares.Common.GameData;

/// <summary>
/// <see cref="GameNames"/> resolved against loaded game data: the rows the names stand for, from which their values
/// follow (for example the Ferro I's asset id is <c>FerroI.AssetId</c> and its clip size <c>FerroIFirearm.ClipSize</c>).
/// </summary>
public sealed class ResolvedGameNames
{
    // The member of GameNames.GraphTags naming each tag, for the error that lists missing names.
    private static readonly Dictionary<string, string> s_graphTagMembers = typeof(GameNames.GraphTags).GetFields()
        .ToDictionary(field => (string)field.GetRawConstantValue()!, field => $"GameNames.GraphTags.{field.Name}", StringComparer.Ordinal);

    internal ResolvedGameNames(GameDataSet data)
    {
        Resolver resolver = new();
        ItemCatalog items = data.Items;
        Unarmed = resolver.Item(items, GameNames.Items.Unarmed);
        RaiderTool = resolver.Item(items, GameNames.Items.RaiderTool);
        FerroI = resolver.Item(items, GameNames.Items.FerroI);
        HeavyAmmo = resolver.Item(items, GameNames.Items.HeavyAmmo);
        SnapHook = resolver.Item(items, GameNames.Items.SnapHook);
        GrapplingHook = resolver.Item(items, GameNames.Items.GrapplingHook);
        LightShield = resolver.Item(items, GameNames.Items.LightShield);
        Coins = resolver.Item(items, GameNames.Items.Coins);
        SkillPoints = resolver.Item(items, GameNames.Items.SkillPoints);
        CombatMk1 = resolver.Item(items, GameNames.Items.CombatMk1);
        LootingMk1 = resolver.Item(items, GameNames.Items.LootingMk1);
        TacticalMk1 = resolver.Item(items, GameNames.Items.TacticalMk1);
        Zipline = resolver.Item(items, GameNames.Items.Zipline);
        FerroIFirearm = resolver.Dependent("firearm class", FerroI, item => items.FirearmsByClass.GetValueOrDefault(item.ItemClass), "class of GameNames.Items.FerroI");
        LightShieldClass = resolver.Dependent("shield class", LightShield, item => items.ShieldsByClass.GetValueOrDefault(item.ItemClass), "class of GameNames.Items.LightShield");
        MuzzleModSlotAssetId = resolver.Structure(data.Menu.Weapons, GameNames.ItemStructures.MuzzleModSlot);
        UnderBarrelModSlotAssetId = resolver.Structure(data.Menu.Weapons, GameNames.ItemStructures.UnderBarrelModSlot);
        StockModSlotAssetId = resolver.Structure(data.Menu.Weapons, GameNames.ItemStructures.StockModSlot);
        AugmentSlotAssetId = resolver.Structure(data.Menu.Augments, GameNames.ItemStructures.AugmentSlot);
        AugmentContainerAssetId = resolver.Structure(data.Menu.Augments, GameNames.ItemStructures.AugmentContainer);
        AugmentContentSlotAssetId = resolver.Structure(data.Menu.Augments, GameNames.ItemStructures.AugmentContentSlot);
        StandardLoadoutFrame = resolver.One("loadout frame", GameNames.ItemStructures.StandardLoadoutFrame,
            items.LoadoutFrames.Where(frame => frame.TechnicalName == GameNames.ItemStructures.StandardLoadoutFrame));
        DoorBreachAnimation = resolver.One("interaction animation container", GameNames.InteractionAnimations.DoorBreach,
            data.Movement.InteractionAnimationContainers.Where(container => container.Path == GameNames.InteractionAnimations.DoorBreach));
        DoorBreachItems = resolver.One("breach item list", GameNames.BreachItemLists.Door, data.Loot.BreachItemLists.Where(list => list.Name == GameNames.BreachItemLists.Door));
        KnockoutAnimation = resolver.One("interaction animation container", GameNames.InteractionAnimations.Knockout,
            data.Movement.InteractionAnimationContainers.Where(container => container.Path == GameNames.InteractionAnimations.Knockout));
        CharacterCosmetics = resolver.One("cosmetic archetype", GameNames.CosmeticRoots.Character, Archetype(data.Cosmetics, GameNames.CosmeticRoots.Character));
        CompanionCosmetics = resolver.One("cosmetic archetype", GameNames.CosmeticRoots.Companion, Archetype(data.Cosmetics, GameNames.CosmeticRoots.Companion));
        AbilityEmoteTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.AbilityEmote);
        BulletDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageBullet);
        ElectricDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageElectric);
        ExplosiveDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageExplosive);
        BluntDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageBlunt);
        FallDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageFall);
        MeleeDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamageMelee);
        PoisonDamageTag = resolver.Tag(data.GameplayTags, GameNames.NetworkTags.GameplayCueDamagePoison);
        ThermalDamageTag = resolver.Tag(data.GameplayTags, GameNames.BurningTags.ThermalDamage);
        BiteDamageTag = resolver.Tag(data.GameplayTags, GameNames.GrabbedTags.BiteDamage);
        FreezingDamageTag = resolver.Tag(data.GameplayTags, GameNames.FreezingTags.Damage);
        MovementTuning movement = data.Movement;
        GraphTags = new GraphTagBits(tag => resolver.One("graph state tag", tag, movement.FindGraphTag(tag) is { } bit ? [bit] : Array.Empty<GraphTagBit>(),
            s_graphTagMembers[tag]));
        resolver.ThrowIfMissing(data.Source);
        try
        {
            GraphFlags = new GraphStateFlags(GraphTags);
        }
        catch (ArgumentException exception)
        {
            throw new GameDataException($"{(data.Source is null ? "The game data" : $"The game data in {data.Source}")} does not lay out the graph state "
                + $"tags as ARES expects: {exception.Message} If the game moved the tag, ARES needs an update.", exception);
        }
    }

    /// <summary>The empty-handed item.</summary>
    public ItemDefinition Unarmed { get; }

    /// <summary>The Raider Tool.</summary>
    public ItemDefinition RaiderTool { get; }

    /// <summary>The Ferro I.</summary>
    public ItemDefinition FerroI { get; }

    /// <summary>The Ferro I's firearm class.</summary>
    public FirearmDefinition FerroIFirearm { get; }

    /// <summary>Heavy Ammo.</summary>
    public ItemDefinition HeavyAmmo { get; }

    /// <summary>The Snap Hook.</summary>
    public ItemDefinition SnapHook { get; }

    /// <summary>The Grappling Hook.</summary>
    public ItemDefinition GrapplingHook { get; }

    /// <summary>The Light Shield.</summary>
    public ItemDefinition LightShield { get; }

    /// <summary>The Light Shield's shield class.</summary>
    public ShieldDefinition LightShieldClass { get; }

    /// <summary>Coins.</summary>
    public ItemDefinition Coins { get; }

    /// <summary>Skill points.</summary>
    public ItemDefinition SkillPoints { get; }

    /// <summary>The Combat Mk. 1 augment.</summary>
    public ItemDefinition CombatMk1 { get; }

    /// <summary>The Looting Mk. 1 augment.</summary>
    public ItemDefinition LootingMk1 { get; }

    /// <summary>The Tactical Mk. 1 augment.</summary>
    public ItemDefinition TacticalMk1 { get; }

    /// <summary>The Zipline deployable.</summary>
    public ItemDefinition Zipline { get; }

    /// <summary>Asset id of a firearm's muzzle mod slot.</summary>
    public long MuzzleModSlotAssetId { get; }

    /// <summary>Asset id of a firearm's under-barrel mod slot.</summary>
    public long UnderBarrelModSlotAssetId { get; }

    /// <summary>Asset id of a firearm's stock mod slot.</summary>
    public long StockModSlotAssetId { get; }

    /// <summary>Asset id of the loadout's augment slot.</summary>
    public long AugmentSlotAssetId { get; }

    /// <summary>Asset id of the augment container.</summary>
    public long AugmentContainerAssetId { get; }

    /// <summary>Asset id of the augment container's content slot.</summary>
    public long AugmentContentSlotAssetId { get; }

    /// <summary>The loadout frame without an augment.</summary>
    public LoadoutFrameDefinition StandardLoadoutFrame { get; }

    /// <summary>The door breach animation.</summary>
    public InteractionAnimationContainer DoorBreachAnimation { get; }

    /// <summary>The items a door breach draws from.</summary>
    public BreachItemList DoorBreachItems { get; }

    /// <summary>The default knockout animation of a downed raider.</summary>
    public InteractionAnimationContainer KnockoutAnimation { get; }

    /// <summary>The root of the raider's customization tree.</summary>
    public CosmeticItem CharacterCosmetics { get; }

    /// <summary>The root of the companion's customization tree.</summary>
    public CosmeticItem CompanionCosmetics { get; }

    /// <summary>The emote ability's tag (<see cref="GameNames.NetworkTags.AbilityEmote"/>).</summary>
    public NetGameplayTag AbilityEmoteTag { get; }

    /// <summary>The damage cue of a bullet hit (<see cref="GameNames.NetworkTags.GameplayCueDamageBullet"/>).</summary>
    public NetGameplayTag BulletDamageTag { get; }

    /// <summary>The damage cue of an electric shock (<see cref="GameNames.NetworkTags.GameplayCueDamageElectric"/>).</summary>
    public NetGameplayTag ElectricDamageTag { get; }

    /// <summary>The damage cue of an explosion (<see cref="GameNames.NetworkTags.GameplayCueDamageExplosive"/>).</summary>
    public NetGameplayTag ExplosiveDamageTag { get; }

    /// <summary>The damage cue of a heavy landing's fall damage (<see cref="GameNames.NetworkTags.GameplayCueDamageFall"/>).</summary>
    public NetGameplayTag FallDamageTag { get; }

    /// <summary>The damage cue of a melee hit (<see cref="GameNames.NetworkTags.GameplayCueDamageMelee"/>).</summary>
    public NetGameplayTag MeleeDamageTag { get; }

    /// <summary>The damage cue of a healing item's heal over time (<see cref="GameNames.NetworkTags.GameplayCueDamagePoison"/>).</summary>
    public NetGameplayTag PoisonDamageTag { get; }

    /// <summary>The damage cue of a burn's execution (<see cref="GameNames.BurningTags.ThermalDamage"/>).</summary>
    public NetGameplayTag ThermalDamageTag { get; }

    /// <summary>The damage cue of a blow that is no bullet (<see cref="GameNames.NetworkTags.GameplayCueDamageBlunt"/>).</summary>
    public NetGameplayTag BluntDamageTag { get; }

    /// <summary>The damage cue of a Tick's bite (<see cref="GameNames.GrabbedTags.BiteDamage"/>).</summary>
    public NetGameplayTag BiteDamageTag { get; }

    /// <summary>The cue of the damage a map condition's cold does (<see cref="GameNames.FreezingTags.Damage"/>).</summary>
    public NetGameplayTag FreezingDamageTag { get; }

    /// <summary>
    /// The bits of the graph state tags a server reads or sets.
    /// </summary>
    public GraphTagBits GraphTags { get; }

    /// <summary>
    /// The groups of graph state tags the character holds together.
    /// </summary>
    public GraphStateFlags GraphFlags { get; }

    private static IEnumerable<CosmeticItem> Archetype(CosmeticCatalog cosmetics, string name) =>
        cosmetics.ByName.TryGetValue(name, out CosmeticItem? item) && item.Kind == CosmeticKind.Archetype ? [item] : [];

    /// <summary>The error for a game name the data does not have.</summary>
    internal static GameDataException Missing(string kind, string name, string member) => new(
        $"The game data has no {kind} '{name}' ({member}), which ARES needs. Run the ARES-GameDataExtract of this ARES version on the supported game build; "
        + "if the game renamed or removed it, ARES needs an update.");

    /// <summary>Resolves names, collecting every problem so that one error lists them all.</summary>
    internal sealed class Resolver
    {
        private readonly List<string> _problems = [];

        /// <summary>The only row a name stands for; records a problem and returns null when there is none or more than one.</summary>
        public T One<T>(string kind, string name, IEnumerable<T> candidates, [CallerArgumentExpression(nameof(name))] string member = "")
        {
            T[] found = [.. candidates.Take(2)];
            if (found.Length == 1)
            {
                return found[0];
            }

            _problems.Add(found.Length == 0 ? $"{kind} '{name}' ({member}) is missing" : $"{kind} '{name}' ({member}) is ambiguous");
            return default!;
        }

        /// <summary>
        /// The row an item's class names; records a problem and returns null when there is none. When the item itself is
        /// missing (null), that is the problem already recorded.
        /// </summary>
        public T Dependent<T>(string kind, ItemDefinition? item, Func<ItemDefinition, T?> find, string member)
            where T : class
        {
            if (item is null)
            {
                return null!;
            }

            if (find(item) is { } found)
            {
                return found;
            }

            _problems.Add($"{kind} '{item.ItemClass}' ({member}) is missing");
            return null!;
        }

        public ItemDefinition Item(ItemCatalog items, string name, [CallerArgumentExpression(nameof(name))] string member = "") =>
            One("usable item", name, items.All.Where(item => item.TechnicalName == name), member);

        public NetGameplayTag Tag(GameplayTagTable tags, string name, [CallerArgumentExpression(nameof(name))] string member = "") =>
            One("gameplay tag", name, tags.Find(name) is { } tag ? [tag] : Array.Empty<NetGameplayTag>(), member);

        public long Structure(MenuTable table, string name, [CallerArgumentExpression(nameof(name))] string member = "") =>
            One<MenuItem?>("inventory structure", name, table.Items.Where(item => item.TechnicalName == name), member)?.Description.GameAssetId ?? 0;

        public void ThrowIfMissing(string? source)
        {
            if (_problems.Count == 0)
            {
                return;
            }

            string where = source is null ? "The game data" : $"The game data in {source}";
            throw new GameDataException($"{where} does not have every game name ARES needs: {string.Join("; ", _problems)}. "
                + "Run the ARES-GameDataExtract of this ARES version on the supported game build; if the game renamed or removed them, ARES needs an update.");
        }
    }
}
