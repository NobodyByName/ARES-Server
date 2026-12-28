namespace Ares.Structs.Game.World;

/// <summary>
/// Extracted definition for the <c>RemoteTrap_FireworkBox</c> deployable trap and its firework sub-projectile.
/// Only properties verified directly from <c>deployables-batch-2.json</c> (and raw export IEEE-754 bytes for
/// <c>GE_Init_RemoteTrap_FireworkBox</c> / <c>GE_Init_RemoteTrap_Firework</c>) are populated; undecoded fields
/// remain explicitly null.
/// </summary>
/// <param name="AssetPath">Full package path of the trap data asset.</param>
/// <param name="MaxStackCount">Maximum stack count (<c>DA_Item_RemoteTrap_FireworkBox.MaxStackCount</c>).</param>
/// <param name="DamageAttribute">Gameplay attribute modified on detonation.</param>
/// <param name="ExplosionDamage">Initial explosive damage (<c>GE_Init_RemoteTrap_FireworkBox</c>).</param>
/// <param name="ExplosionRadius">Radial damage radius in centimetres (<c>GETT_RemoteTrap_FireworkBox.Radius</c>).</param>
/// <param name="FireworkDamage">Per-firework explosive damage (<c>GE_Init_RemoteTrap_Firework</c>).</param>
/// <param name="FireworkRadius">Per-firework radial damage radius in centimetres (<c>GETT_RemoteTrap_Firework.Radius</c>).</param>
/// <param name="DamageFalloffCurve">Shared radial damage falloff curve asset path.</param>
/// <param name="PersistenceDataAsset">UI metadata persistence asset path (<c>DA_UIMetaData_RemoteTrap_FireworkBox.PersistenceDataAsset</c>).</param>
/// <param name="ItemName">Localized item name (<c>DA_UIMetaData_RemoteTrap_FireworkBox.ItemName</c>), null when undecoded.</param>
/// <param name="QualityLevel">Item quality level (<c>BP_Item_RemoteTrap_FireworkBox.QualityLevel</c>), null when undecoded.</param>
/// <param name="SecondaryUseDuration">Secondary use duration in seconds (<c>BP_Item_RemoteTrap_FireworkBox.SecondaryUseDuration</c>), null when undecoded.</param>
/// <param name="RocketsToFire">Number of rockets fired (<c>BP_WItem_RemoteTrap_FireworkBox.RocketsToFire</c>), null when undecoded.</param>
/// <param name="GroundTraceDistance">Placement ground trace distance (<c>BP_Placement_RemoteTrap_FireworkBox.GroundTraceDistance</c>), null when undecoded.</param>
public sealed record RemoteTrapFireworkBoxDefinition(
    string AssetPath,
    int MaxStackCount,
    string DamageAttribute,
    double ExplosionDamage,
    double ExplosionRadius,
    double FireworkDamage,
    double FireworkRadius,
    string DamageFalloffCurve,
    string PersistenceDataAsset,
    string? ItemName = null,
    int? QualityLevel = null,
    double? SecondaryUseDuration = null,
    int? RocketsToFire = null,
    double? GroundTraceDistance = null);

/// <summary>
/// Extracted catalog entry for <c>RemoteTrap_FireworkBox</c>, grounded directly in
/// <c>deployables-batch-2.json</c>.
/// </summary>
public static class RemoteTrapFireworkBox
{
    /// <summary>Shared radial damage falloff curve used by both firework box and firework target types.</summary>
    public const string DamageFalloffCurvePath =
        "/Game/Pioneer/Items/Common/Curve_AOE_RadialDamageFalloff.Curve_AOE_RadialDamageFalloff";

    /// <summary>Verified extracted definition for <c>RemoteTrap_FireworkBox</c>.</summary>
    public static RemoteTrapFireworkBoxDefinition Default { get; } = new(
        AssetPath: "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_Item_RemoteTrap_FireworkBox",
        MaxStackCount: 3,
        DamageAttribute: "ExplosiveDamage",
        ExplosionDamage: 50.0,
        ExplosionRadius: 500.0,
        FireworkDamage: 5.0,
        FireworkRadius: 500.0,
        DamageFalloffCurve: DamageFalloffCurvePath,
        PersistenceDataAsset: "/Game/Pioneer/Items/Deployables/RemoteTrap_FireworkBox/DA_Persistence_RemoteTrap_FireworkBox.DA_Persistence_RemoteTrap_FireworkBox");
}
