using System.Collections.Immutable;

namespace Ares.Structs.Game.SessionModifiers;

/// <summary>
/// Verified cooked persistence properties for an extracted <c>SessionModifier</c> data asset
/// (<c>DA_Persistence_SessionMod_*</c>) in batch 1.
/// </summary>
public sealed record SessionModifiersBatchOneDefinition(
    string Name,
    string DataAssetPackage,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified session modifier persistence definitions (batch 1) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five assets decoded with <c>schemaStatus: complete</c>.
/// </summary>
public static class SessionModifiersBatchOneCatalog
{
    /// <summary><c>DA_Persistence_SessionMod_BleedOutRate</c>.</summary>
    public static SessionModifiersBatchOneDefinition BleedOutRate { get; } = new(
        Name: "DA_Persistence_SessionMod_BleedOutRate",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_BleedOutRate",
        IdentifierTag: "Online.SessionMod.BleedOutRate",
        AssetId: -144893881);

    /// <summary><c>DA_Persistence_SessionMod_BleedOutRate_Less</c>.</summary>
    public static SessionModifiersBatchOneDefinition BleedOutRateLess { get; } = new(
        Name: "DA_Persistence_SessionMod_BleedOutRate_Less",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_BleedOutRate_Less",
        IdentifierTag: "Online.SessionMod.BleedOutRate.Less",
        AssetId: 1133767821);

    /// <summary><c>DA_Persistence_SessionMod_BleedOutRate_More</c>.</summary>
    public static SessionModifiersBatchOneDefinition BleedOutRateMore { get; } = new(
        Name: "DA_Persistence_SessionMod_BleedOutRate_More",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_BleedOutRate_More",
        IdentifierTag: "Online.SessionMod.BleedOutRate.More",
        AssetId: 624307541);

    /// <summary><c>DA_Persistence_SessionMod_CeasefireLoot</c> (tag differs from asset name).</summary>
    public static SessionModifiersBatchOneDefinition CeasefireLoot { get; } = new(
        Name: "DA_Persistence_SessionMod_CeasefireLoot",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_CeasefireLoot",
        IdentifierTag: "Online.SessionMod.Loot.Ceasefire",
        AssetId: -1043806019);

    /// <summary><c>DA_Persistence_SessionMod_DamageDealt_Enemies_Less</c>.</summary>
    public static SessionModifiersBatchOneDefinition DamageDealtEnemiesLess { get; } = new(
        Name: "DA_Persistence_SessionMod_DamageDealt_Enemies_Less",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_DamageDealt_Enemies_Less",
        IdentifierTag: "Online.SessionMod.DamageDealt.Enemies.Less",
        AssetId: 350904612);

    /// <summary><c>DA_Persistence_SessionMod_DamageDealt_Enemies_More</c>.</summary>
    public static SessionModifiersBatchOneDefinition DamageDealtEnemiesMore { get; } = new(
        Name: "DA_Persistence_SessionMod_DamageDealt_Enemies_More",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_DamageDealt_Enemies_More",
        IdentifierTag: "Online.SessionMod.DamageDealt.Enemies.More",
        AssetId: 344757279);

    /// <summary><c>DA_Persistence_SessionMod_DamageDealt_Player</c>.</summary>
    public static SessionModifiersBatchOneDefinition DamageDealtPlayer { get; } = new(
        Name: "DA_Persistence_SessionMod_DamageDealt_Player",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_DamageDealt_Player",
        IdentifierTag: "Online.SessionMod.DamageDealt.Player",
        AssetId: -1029797162);

    /// <summary><c>DA_Persistence_SessionMod_DamageTaken_Enemies</c>.</summary>
    public static SessionModifiersBatchOneDefinition DamageTakenEnemies { get; } = new(
        Name: "DA_Persistence_SessionMod_DamageTaken_Enemies",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_DamageTaken_Enemies",
        IdentifierTag: "Online.SessionMod.DamageTaken.Enemies",
        AssetId: -762720056);

    /// <summary><c>DA_Persistence_SessionMod_DamageTaken_Player</c>.</summary>
    public static SessionModifiersBatchOneDefinition DamageTakenPlayer { get; } = new(
        Name: "DA_Persistence_SessionMod_DamageTaken_Player",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_DamageTaken_Player",
        IdentifierTag: "Online.SessionMod.DamageTaken.Player",
        AssetId: 97330743);

    /// <summary><c>DA_Persistence_SessionMod_HealthRegen_Player</c>.</summary>
    public static SessionModifiersBatchOneDefinition HealthRegenPlayer { get; } = new(
        Name: "DA_Persistence_SessionMod_HealthRegen_Player",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_HealthRegen_Player",
        IdentifierTag: "Online.SessionMod.HealthRegen.Player",
        AssetId: 2000053193);

    /// <summary><c>DA_Persistence_SessionMod_Health_Player</c>.</summary>
    public static SessionModifiersBatchOneDefinition HealthPlayer { get; } = new(
        Name: "DA_Persistence_SessionMod_Health_Player",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Health_Player",
        IdentifierTag: "Online.SessionMod.Health.Player",
        AssetId: 289911296);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmount { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount",
        IdentifierTag: "Online.SessionMod.LootDropAmount",
        AssetId: -3369041);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount_Box</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmountBox { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount_Box",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount_Box",
        IdentifierTag: "Online.SessionMod.LootDropAmount.Box",
        AssetId: -1780836047);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount_Box_Less</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmountBoxLess { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount_Box_Less",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount_Box_Less",
        IdentifierTag: "Online.SessionMod.LootDropAmount.Box.Less",
        AssetId: 264088327);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount_Enemy</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmountEnemy { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount_Enemy",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount_Enemy",
        IdentifierTag: "Online.SessionMod.LootDropAmount.Enemy",
        AssetId: -218730300);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount_Enemy_Less</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmountEnemyLess { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount_Enemy_Less",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount_Enemy_Less",
        IdentifierTag: "Online.SessionMod.LootDropAmount.Enemy.Less",
        AssetId: -378402281);

    /// <summary><c>DA_Persistence_SessionMod_LootDropAmount_Enemy_More</c>.</summary>
    public static SessionModifiersBatchOneDefinition LootDropAmountEnemyMore { get; } = new(
        Name: "DA_Persistence_SessionMod_LootDropAmount_Enemy_More",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootDropAmount_Enemy_More",
        IdentifierTag: "Online.SessionMod.LootDropAmount.Enemy.More",
        AssetId: 1947563061);

    /// <summary><c>DA_Persistence_SessionMod_LootValue_050</c> (tag differs from asset name).</summary>
    public static SessionModifiersBatchOneDefinition LootValue050 { get; } = new(
        Name: "DA_Persistence_SessionMod_LootValue_050",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_LootValue_050",
        IdentifierTag: "Online.SessionMod.Loot.ModValue050",
        AssetId: -495957097);

    /// <summary><c>DA_Persistence_SessionMod_PowerRechargeRate</c>.</summary>
    public static SessionModifiersBatchOneDefinition PowerRechargeRate { get; } = new(
        Name: "DA_Persistence_SessionMod_PowerRechargeRate",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_PowerRechargeRate",
        IdentifierTag: "Online.SessionMod.PowerRechargeRate",
        AssetId: 655004794);

    /// <summary><c>DA_Persistence_SessionMod_Respawn_Forever</c>.</summary>
    public static SessionModifiersBatchOneDefinition RespawnForever { get; } = new(
        Name: "DA_Persistence_SessionMod_Respawn_Forever",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Respawn_Forever",
        IdentifierTag: "Online.SessionMod.Respawn.Forever",
        AssetId: 2013661866);

    /// <summary><c>DA_Persistence_SessionMod_Respawn_None</c>.</summary>
    public static SessionModifiersBatchOneDefinition RespawnNone { get; } = new(
        Name: "DA_Persistence_SessionMod_Respawn_None",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Respawn_None",
        IdentifierTag: "Online.SessionMod.Respawn.None",
        AssetId: -1564332261);

    /// <summary><c>DA_Persistence_SessionMod_VSMode_PvE</c>.</summary>
    public static SessionModifiersBatchOneDefinition VsModePvE { get; } = new(
        Name: "DA_Persistence_SessionMod_VSMode_PvE",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_VSMode_PvE",
        IdentifierTag: "Online.SessionMod.VSMode.PvE",
        AssetId: 2108620904);

    /// <summary><c>DA_Persistence_SessionMod_Weather_BuriedCity_BuriedDay</c>.</summary>
    public static SessionModifiersBatchOneDefinition WeatherBuriedCityBuriedDay { get; } = new(
        Name: "DA_Persistence_SessionMod_Weather_BuriedCity_BuriedDay",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_BuriedDay",
        IdentifierTag: "Online.SessionMod.Weather.BuriedDay",
        AssetId: -726003101);

    /// <summary><c>DA_Persistence_SessionMod_Weather_BuriedCity_Frigate_Overcast</c> (tag differs from asset name).</summary>
    public static SessionModifiersBatchOneDefinition WeatherBuriedCityFrigateOvercast { get; } = new(
        Name: "DA_Persistence_SessionMod_Weather_BuriedCity_Frigate_Overcast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_Frigate_Overcast",
        IdentifierTag: "Online.SessionMod.Weather.frigate.BuriedCity",
        AssetId: 1058991542);

    /// <summary><c>DA_Persistence_SessionMod_Weather_BuriedCity_GoldenOvercast</c>.</summary>
    public static SessionModifiersBatchOneDefinition WeatherBuriedCityGoldenOvercast { get; } = new(
        Name: "DA_Persistence_SessionMod_Weather_BuriedCity_GoldenOvercast",
        DataAssetPackage: "/Game/Pioneer/SessionModifiers/DA_Persistence_SessionMod_Weather_BuriedCity_GoldenOvercast",
        IdentifierTag: "Online.SessionMod.Weather.GoldenOvercast",
        AssetId: -965589385);

    /// <summary>All twenty-five extracted session modifier persistence definitions in batch 1.</summary>
    public static ImmutableArray<SessionModifiersBatchOneDefinition> All { get; } = [
        BleedOutRate,
        BleedOutRateLess,
        BleedOutRateMore,
        CeasefireLoot,
        DamageDealtEnemiesLess,
        DamageDealtEnemiesMore,
        DamageDealtPlayer,
        DamageTakenEnemies,
        DamageTakenPlayer,
        HealthRegenPlayer,
        HealthPlayer,
        LootDropAmount,
        LootDropAmountBox,
        LootDropAmountBoxLess,
        LootDropAmountEnemy,
        LootDropAmountEnemyLess,
        LootDropAmountEnemyMore,
        LootValue050,
        PowerRechargeRate,
        RespawnForever,
        RespawnNone,
        VsModePvE,
        WeatherBuriedCityBuriedDay,
        WeatherBuriedCityFrigateOvercast,
        WeatherBuriedCityGoldenOvercast,
    ];
}
