using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>Cooked <c>DA_Animation_Container_*</c> entry from <c>next-batch-items-animation-1.json</c>.</summary>
public sealed record ItemsAnimationBatch1ContainerDefinition(
    string Name,
    string DataAssetPath,
    string AnimationTag,
    int BasePoseImport,
    string? BasePosePath,
    int? PrimaryUseAnimationsImport,
    string? PrimaryUseAnimationsPath,
    int? SecondaryUseAnimationsImport,
    string? SecondaryUseAnimationsPath,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    double? RightHandItemSize,
    int? LeftHandItemShape,
    double? LeftHandItemSize);

/// <summary>
/// Verified catalog of all 25 cooked <c>DA_Animation_Container_*</c> assets (25 <c>complete</c> exports)
/// in <c>next-batch-items-animation-1.json</c> from <c>/Game/Pioneer/Items/Animation/</c>.
/// All absent optional fields and unresolved object import references remain explicitly <see langword="null"/>.
/// </summary>
public static class ItemsAnimationBatch1Catalog
{
    /// <summary>All 25 item animation container definitions in batch 1.</summary>
    public static ImmutableArray<ItemsAnimationBatch1ContainerDefinition> Containers { get; } =
    [
        new("DA_Animation_Container_ARCPowercell_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_ARCPowercell_01", "Animation.Item.Gadget.Handheld", -1, null, -5, null, -6, null, 1, 1, null, null, null),
        new("DA_Animation_Container_Agave_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Agave_01", "Animation.Item.Gadget.Handheld.Food", -1, null, -5, null, -6, null, 1, 1, null, null, 8),
        new("DA_Animation_Container_Apricot_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Apricot_01", "Animation.Item.Gadget.Handheld.Food", -1, null, -5, null, -6, null, 1, 2, 8, null, 8),
        new("DA_Animation_Container_ArmorPack_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_ArmorPack_01", "Animation.Item.Gadget.Handheld", -1, null, -5, null, -6, null, 1, 1, 4, null, 4),
        new("DA_Animation_Container_Barricade_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Barricade_01", "Animation.Item.Gadget.TwoHanded.Deployable.Barricade", -3, null, -8, null, null, null, 1, 3, 11, 3, 11),
        new("DA_Animation_Container_BisonPart", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_BisonPart", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 1, 6, null, null),
        new("DA_Animation_Container_BloatedTuna_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_BloatedTuna_01", "Animation.Item.Gadget.Handheld.Food", -1, null, -5, null, -6, null, 1, 1, null, null, 8),
        new("DA_Animation_Container_CarryObject_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_CarryObject_01", "Animation.Item.Gadget.TwoHanded.Deployable.Barricade", -3, null, null, null, null, null, 1, 3, 11, 3, 11),
        new("DA_Animation_Container_CarryObject_HuskSmallPowerCore", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_CarryObject_HuskSmallPowerCore", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 1, 12.8, 2, 10.4),
        new("DA_Animation_Container_Carry_Battery", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Carry_Battery", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 3, 11, 3, 11),
        new("DA_Animation_Container_Carry_FuelCell_Generic", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Carry_FuelCell_Generic", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 1, 1.7, 1, 1.7),
        new("DA_Animation_Container_Carry_ThermalStone", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Carry_ThermalStone", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 3, 10.231994, 3, 13.176013),
        new("DA_Animation_Container_CarryableAED", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_CarryableAED", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 1, 2, 1, 2),
        new("DA_Animation_Container_Carryable_Helmet", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Carryable_Helmet", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 1, null, 1, 4),
        new("DA_Animation_Container_Carryable_MultiPowerStation", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Carryable_MultiPowerStation", "Animation.Item.Gadget.TwoHanded", -3, null, null, null, null, null, 1, 1, 2, 3, 15.904001),
        new("DA_Animation_Container_DoorBlocker_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_DoorBlocker_01", "Animation.Item.Gadget.TwoHanded.Deployable.Barricade", -3, null, -8, null, null, null, 1, 3, 6, 3, 11),
        new("DA_Animation_Container_ExpiredPasta_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_ExpiredPasta_01", "Animation.Item.Gadget.Handheld.Food", -1, null, -5, null, -6, null, 1, 1, 2.7, null, 8),
        new("DA_Animation_Container_ExplosiveMine_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_ExplosiveMine_01", "Animation.Item.Gadget.TwoHanded.Deployable", -3, null, -8, null, null, null, 1, 3, 3, 3, 3),
        new("DA_Animation_Container_FireballPart_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_FireballPart_01", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 1, null, null, null),
        new("DA_Animation_Container_GrenadeBlaze_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_GrenadeBlaze_01", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 2, 2, null, null),
        new("DA_Animation_Container_GrenadeHealth_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_GrenadeHealth_01", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 1, 4.5, null, null),
        new("DA_Animation_Container_GrenadeStaminaDOT", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_GrenadeStaminaDOT", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 1, 4.1, null, null),
        new("DA_Animation_Container_HealthPack_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_HealthPack_01", "Animation.Item.Gadget.Handheld.Inject", -1, null, -5, null, -6, null, 1, 1, 3, null, null),
        new("DA_Animation_Container_HornetPart", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_HornetPart", "Animation.Item.Gadget.Throwable.Grenade", -1, null, -5, null, null, null, 1, 1, 6, null, null),
        new("DA_Animation_Container_Lemon_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Lemon_01", "Animation.Item.Gadget.Handheld.Food", -1, null, -5, null, -6, null, 1, 2, 8, null, 8),
    ];
}
