using Ares.Common.Game.Content;
using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Raid.World.Inventory;

/// <summary>
/// The item rules and item facts of a raid server: the shared item definitions and traits, the items the raid handles
/// by name, and the carried items by usable index. Built once from the loaded game data and the ARES content and passed
/// to what needs it.
/// </summary>
public sealed class RaidItems
{
    /// <summary>Builds the item rules from loaded game data and ARES content.</summary>
    /// <param name="data">The game data.</param>
    /// <param name="content">The ARES content.</param>
    /// <exception cref="AresContentException">The content does not fit the game data.</exception>
    public RaidItems(GameDataSet data, AresContent content)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(content);
        ResolvedGameNames names = data.Names;
        Definitions = content.ItemDefinitions(data);
        LoadoutBranches = content.Loadout.Branches;
        Traits = new ItemTraitsTable(data, Definitions);
        Unarmed = names.Unarmed;
        RaiderTool = names.RaiderTool;
        FerroI = names.FerroI;
        FerroIFirearm = names.FerroIFirearm;
        HeavyAmmo = names.HeavyAmmo;
        SnapHook = names.SnapHook;
        Shields = data.Items.All.Where(item => data.Items.ShieldsByClass.ContainsKey(item.ItemClass))
            .ToDictionary(item => checked((ushort)item.UsableIndex), item => data.Items.ShieldsByClass[item.ItemClass]);
        UnarmedIndex = checked((ushort)Unarmed.UsableIndex);
        RaiderToolIndex = checked((ushort)RaiderTool.UsableIndex);
        FerroIIndex = checked((ushort)FerroI.UsableIndex);
        HeavyAmmoIndex = checked((ushort)HeavyAmmo.UsableIndex);
        SnapHookIndex = checked((ushort)SnapHook.UsableIndex);
        RubberDuckIndex = checked((ushort)Definitions.UsableIndex(Definitions.AssetIds[ItemTechnicalNames.RubberDuck]));
        HeldItemClasses = Traits.All.Where(traits => traits.HeldClass is not null)
            .ToDictionary(traits => checked((ushort)traits.UsableIndex), traits => traits.HeldClass!);
        HealingItems = Traits.All.Where(traits => traits.Healing is not null)
            .ToDictionary(traits => checked((ushort)traits.UsableIndex), traits => traits.Healing!);
        Carried = Definitions.CarriedItems.ToDictionary(item => checked((ushort)item.UsableIndex));
        UnitWeights = Definitions.CarriedItems.ToDictionary(item => checked((ushort)item.UsableIndex), item => item.Weight);
        MaxAmounts = Definitions.CarriedItems.ToDictionary(item => checked((ushort)item.UsableIndex), item => checked((int)Definitions.ByAsset[item.AssetId].MaxAmount));
        AssetIds = Definitions.CarriedItems.ToDictionary(item => checked((ushort)item.UsableIndex), item => item.AssetId);
        Mods = data.Items.WeaponModsByTechnicalName;

        // The reserve-array slot of each ammunition item, by its usable index.
        Dictionary<string, int> reserveSlots = new(StringComparer.Ordinal)
        {
            [ItemTechnicalNames.LightAmmo] = WeaponProtocol.LightAmmoIndex,
            [ItemTechnicalNames.MediumAmmo] = WeaponProtocol.MediumAmmoIndex,
            [ItemTechnicalNames.HeavyAmmo] = WeaponProtocol.HeavyAmmoIndex,
            [ItemTechnicalNames.EnergyAmmo] = WeaponProtocol.EnergyAmmoIndex,
            [ItemTechnicalNames.ShotgunAmmo] = WeaponProtocol.ShotgunAmmoIndex,
            [ItemTechnicalNames.LauncherAmmo] = WeaponProtocol.LauncherAmmoIndex,
        };
        Dictionary<int, int> reserves = [];
        foreach ((string name, int slot) in reserveSlots)
        {
            if (data.Items.ByTechnicalName.TryGetValue(name, out ItemDefinition? round))
            {
                reserves[round.UsableIndex] = slot;
            }
        }

        AmmoReserveIndex = reserves;

        // Every firearm the raid can draw and fire, by usable index, with the ammunition it loads.
        Dictionary<ushort, FirearmSpec> firearms = [];
        foreach (ItemDefinition item in Definitions.CarriedItems)
        {
            if (data.Items.FirearmsByClass.TryGetValue(item.ItemClass, out FirearmDefinition? firearm)
                && Traits.Of(item.UsableIndex).Ammunition is { } ammo)
            {
                firearms[checked((ushort)item.UsableIndex)] = new FirearmSpec(firearm, item, ammo, AmmoReserveIndex.GetValueOrDefault(ammo, WeaponProtocol.HeavyAmmoIndex));
            }
        }

        Firearms = firearms;
    }

    /// <summary>The reserve-array slot of each ammunition item, by its usable index; the client's HUD reads it.</summary>
    /// <remarks>Only the Heavy slot (2) is verified against the build; the others follow the ammo family order and are
    /// adjustable once a running client confirms them. The chamber is server-authoritative regardless of this mapping.</remarks>
    public IReadOnlyDictionary<int, int> AmmoReserveIndex { get; }

    /// <summary>The shared item definitions.</summary>
    public LoadoutDefinitions Definitions { get; }

    /// <summary>The standard loadout frame's branch of each equipment place.</summary>
    public LoadoutBranches LoadoutBranches { get; }

    /// <summary>The traits of the handled items.</summary>
    public ItemTraitsTable Traits { get; }

    /// <summary>The empty-handed item.</summary>
    public ItemDefinition Unarmed { get; }

    /// <summary>The Raider Tool.</summary>
    public ItemDefinition RaiderTool { get; }

    /// <summary>The Ferro I.</summary>
    public ItemDefinition FerroI { get; }

    /// <summary>The Ferro I's firearm class.</summary>
    public FirearmDefinition FerroIFirearm { get; }

    /// <summary>Heavy Ammo, the Ferro's ammunition.</summary>
    public ItemDefinition HeavyAmmo { get; }

    /// <summary>The Snap Hook.</summary>
    public ItemDefinition SnapHook { get; }

    /// <summary>The shield class of each shield item, by usable index.</summary>
    public IReadOnlyDictionary<ushort, ShieldDefinition> Shields { get; }

    /// <summary>Usable index of the empty-handed item.</summary>
    public ushort UnarmedIndex { get; }

    /// <summary>Usable index of the Raider Tool.</summary>
    public ushort RaiderToolIndex { get; }

    /// <summary>Usable index of the Ferro I.</summary>
    public ushort FerroIIndex { get; }

    /// <summary>Usable index of Heavy Ammo.</summary>
    public ushort HeavyAmmoIndex { get; }

    /// <summary>Usable index of the Snap Hook.</summary>
    public ushort SnapHookIndex { get; }

    /// <summary>Usable index of the rubber duck, the placeholder of a container that drew nothing.</summary>
    public ushort RubberDuckIndex { get; }

    /// <summary>Rounds the Ferro I's magazine holds.</summary>
    public int FerroClipSize => (int)FerroIFirearm.ClipSize;

    /// <summary>The Ferro I's full reload time, in seconds: its base reload time with the modifier of quality 0.</summary>
    public double FerroReloadSeconds => FerroIFirearm.BaseReloadSeconds + FerroIFirearm.ReloadModifierSeconds[0];

    /// <summary>Number of mod slots on the Ferro I.</summary>
    public int FerroModSlotCount => FerroIFirearm.ModSlots.Count;

    /// <summary>Gameplay classes of the items a character can hold, by usable index, in the order the raid exports them.</summary>
    public IReadOnlyDictionary<ushort, string> HeldItemClasses { get; }

    /// <summary>The use values of each healing item, by usable index.</summary>
    public IReadOnlyDictionary<ushort, HealingItemDefinition> HealingItems { get; }

    /// <summary>The items players can carry in a raid (and so drop), by usable index.</summary>
    public IReadOnlyDictionary<ushort, ItemDefinition> Carried { get; }

    /// <summary>The firearms the raid draws and fires, by usable index, each with its ammunition and reserve slot.</summary>
    public IReadOnlyDictionary<ushort, FirearmSpec> Firearms { get; }

    /// <summary>The firearm spec of an item, or null when it is not a firearm the raid handles.</summary>
    /// <param name="assetIndex">Index of the item in the usable item table.</param>
    public FirearmSpec? Spec(ushort assetIndex) => Firearms.GetValueOrDefault(assetIndex);

    /// <summary>The authored server-side stat modifiers of each weapon mod, by technical name; empty when the game data predates the weapon-mod table.</summary>
    public IReadOnlyDictionary<string, WeaponModDefinition> Mods { get; }

    /// <summary>
    /// A firearm's authored values with installed mods applied: the magazine grows by the mods' added rounds, the fire
    /// rate, reload time and physical damage take the mods' multipliers. Mods the game data does not list (or mods with
    /// no server-side effect, such as recoil and dispersion mods) change nothing. The values are the game's baked
    /// modifiers, read by the extract; recoil, spread, zoom and equip modifiers are the client's own presentation.
    /// </summary>
    /// <param name="firearm">The firearm's authored values.</param>
    /// <param name="modNames">Technical names of the installed mods.</param>
    /// <returns>The firearm with the mods applied, or the same values when no mod changes a server stat.</returns>
    public FirearmDefinition WithMods(FirearmDefinition firearm, IEnumerable<string> modNames)
    {
        double clipAdd = 0, clipMul = 1, rateMul = 1, reloadMul = 1, damageAdd = 0, damageMul = 1;
        foreach (string name in modNames)
        {
            if (!Mods.TryGetValue(name, out WeaponModDefinition? mod))
            {
                continue;
            }

            clipAdd += mod.ClipSize.Add;
            clipMul *= mod.ClipSize.Multiplier;
            rateMul *= mod.FireRate.Multiplier;
            reloadMul *= mod.ReloadTime.Multiplier;
            damageAdd += mod.PhysicalDamage.Add;
            damageMul *= mod.PhysicalDamage.Multiplier;
        }

        return clipAdd == 0 && clipMul == 1 && rateMul == 1 && reloadMul == 1 && damageAdd == 0 && damageMul == 1
            ? firearm
            : firearm with
            {
                ClipSize = Math.Round((firearm.ClipSize + clipAdd) * clipMul),
                FireRate = firearm.FireRate * rateMul,
                BaseReloadSeconds = firearm.BaseReloadSeconds * reloadMul,
                BasePhysicalDamage = (firearm.BasePhysicalDamage + damageAdd) * damageMul,
            };
    }

    /// <summary>Unit weight of each carried item, by usable index.</summary>
    public IReadOnlyDictionary<ushort, double> UnitWeights { get; }

    /// <summary>Maximum stack size of each carried item, by usable index; items without one, such as hand items, never stack.</summary>
    public IReadOnlyDictionary<ushort, int> MaxAmounts { get; }

    /// <summary>
    /// Asset id of each carried item by its usable index (quality 0 for an item with quality levels), for reporting items
    /// new in the raid as Host item records.
    /// </summary>
    public IReadOnlyDictionary<ushort, long> AssetIds { get; }

    /// <summary>The maximum stack size of an item; 0 for items that never stack or leave the inventory, such as hand items.</summary>
    /// <param name="assetIndex">Index of the item in the usable item table.</param>
    /// <returns>The maximum amount of one stack.</returns>
    public int MaxAmount(ushort assetIndex) => MaxAmounts.GetValueOrDefault(assetIndex);
}

/// <summary>One firearm the raid handles: its authored class values, its item row, the ammunition it loads and the
/// reserve-array slot the client's HUD reads that ammunition from.</summary>
/// <param name="Firearm">The firearm class's authored values.</param>
/// <param name="Item">The firearm's usable-item row (equip times, weight, technical name).</param>
/// <param name="AmmoUsableIndex">Usable index of the ammunition item the firearm loads.</param>
/// <param name="ReserveIndex">The reserve-array slot of that ammunition.</param>
public sealed record FirearmSpec(FirearmDefinition Firearm, ItemDefinition Item, int AmmoUsableIndex, int ReserveIndex)
{
    /// <summary>Rounds the magazine holds.</summary>
    public int ClipSize => (int)Firearm.ClipSize;

    /// <summary>The full reload time, in seconds: the base reload time with the modifier of quality 0, when it has one.</summary>
    public double ReloadSeconds => Firearm.BaseReloadSeconds + (Firearm.ReloadModifierSeconds.Count > 0 ? Firearm.ReloadModifierSeconds[0] : 0);

    /// <summary>Number of mod slots on the firearm.</summary>
    public int ModSlotCount => Firearm.ModSlots.Count;
}
