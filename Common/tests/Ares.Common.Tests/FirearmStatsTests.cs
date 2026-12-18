using Ares.Common.Game.Inventory;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game.Inventory;

namespace Ares.Common.Tests;

/// <summary>
/// <see cref="FirearmStats"/> over made-up values, and the extracted ammunition and weapon mod tables (skipped without
/// <see cref="RealGameData.DirectoryVariable"/>).
/// </summary>
public sealed class FirearmStatsTests
{
    private const string LightMagazine = "DA_Item_WeaponMod_MagazineLight_Extended_01";
    private const string ActiveStabilizer = "DA_Item_WeaponMod_Stock_ActiveStabilizer_01";

    private static readonly FirearmDefinition s_rifle = ArcDamageCalculatorTests.FerroI with { ClipSize = 20, FireRate = 400, ReloadModifierSeconds = [0.5] };

    [Fact]
    public void A_bare_firearm_keeps_its_authored_values_with_the_quality_0_reload()
    {
        Assert.Equal(new FirearmStats(s_rifle, 20, 400, 3), FirearmStats.Of(s_rifle, []));
        Assert.Equal(2.5, FirearmStats.Of(s_rifle with { ReloadModifierSeconds = [] }, []).ReloadSeconds);
    }

    [Fact]
    public void Mod_additions_sum_and_ratios_multiply_with_an_unset_ratio_changing_nothing()
    {
        WeaponModDefinition magazine = Mod(clip: new WeaponStatModifier(5, 0, 0));
        WeaponModDefinition stock = Mod(fireRate: new WeaponStatModifier(0, 1.15, 0), reload: new WeaponStatModifier(0, 0.8, 0.5));
        FirearmStats stats = FirearmStats.Of(s_rifle, [magazine, Mod(clip: new WeaponStatModifier(3, 0, 0)), stock]);
        Assert.Equal(28, stats.ClipSize);
        Assert.Equal(460, stats.FireRate, precision: 9);
        Assert.Equal(1.2, stats.ReloadSeconds, precision: 9);
    }

    [Fact]
    public void A_fractional_magazine_rounds_up()
    {
        Assert.Equal(21, FirearmStats.Of(s_rifle, [Mod(clip: new WeaponStatModifier(0, 1.01, 0))]).ClipSize);
    }

    [RealDataFact]
    public void Every_firearm_loads_a_catalogue_ammunition_item_and_the_ferro_loads_heavy_ammo()
    {
        ItemCatalog items = RealGameData.Data.Items;
        Assert.All(items.Firearms, firearm => Assert.EndsWith("Ammo", items.ByTechnicalName[Assert.IsType<string>(firearm.AmmoType)].TechnicalName, StringComparison.Ordinal));
        Assert.Equal(ItemTechnicalNames.HeavyAmmo, items.FirearmsByClass[items.ByTechnicalName[ItemTechnicalNames.FerroI].ItemClass].AmmoType);
    }

    [RealDataFact]
    public void Extended_magazines_add_rounds_and_the_active_stabilizer_raises_the_fire_rate()
    {
        ItemCatalog items = RealGameData.Data.Items;
        FirearmDefinition light = items.Firearms.First(firearm => firearm.AmmoType == "DA_Item_LightAmmo");
        Assert.Equal(checked((int)light.ClipSize) + 5, FirearmStats.Of(light, [ModNamed(LightMagazine)]).ClipSize);
        Assert.Equal(light.FireRate * 1.15, FirearmStats.Of(light, [ModNamed(ActiveStabilizer)]).FireRate, precision: 4);
        Assert.Equal(items.All.Count(item => items.WeaponModsByClass.ContainsKey(item.ItemClass)), items.WeaponMods.Length);
    }

    /// <summary>
    /// <see cref="FirearmStats"/> adds before it multiplies; the order matters only for a stat one mod both adds to and
    /// scales, and no mod of the supported build does.
    /// </summary>
    [RealDataFact]
    public void No_mod_both_adds_to_and_scales_one_stat()
    {
        Assert.All(RealGameData.Data.Items.WeaponMods.SelectMany(mod => (WeaponStatModifier[])[mod.ClipSize, mod.FireRate, mod.ReloadTime]),
            modifier => Assert.False(modifier.Add != 0 && (modifier.AddMultiply != 0 || modifier.Multiply != 0)));
    }

    private static WeaponModDefinition ModNamed(string name) => RealGameData.Data.Items.WeaponModsByClass[RealGameData.Data.Items.ByTechnicalName[name].ItemClass];

    private static WeaponModDefinition Mod(WeaponStatModifier clip = default, WeaponStatModifier fireRate = default, WeaponStatModifier reload = default) =>
        new("/Game/Mods/BP_Mod.BP_Mod_C", clip, fireRate, reload);
}
