using System.Collections.Immutable;

namespace Ares.Structs.Game.Inventory;

/// <summary>
/// Verified cooked properties for an extracted gadget animation container in <c>/Game/Pioneer/Items/Animation/</c> batch 2.
/// Unresolved object import references and absent optional fields remain explicitly <c>null</c>.
/// </summary>
public sealed record ItemsAnimationBatch2ContainerDefinition(
    string Name,
    string DataAssetPackage,
    string? BasePose,
    string AnimationTag,
    int CombatLocomotionStyle,
    int RightHandItemShape,
    double RightHandItemSize,
    int? LeftHandItemShape,
    double? LeftHandItemSize,
    bool? ForceStrafe,
    string? ArchetypeLocoStateAsset);

/// <summary>
/// Extracted gadget/mod/weapon animation asset whose inner object references are unresolved (<c>null</c>).
/// </summary>
public sealed record ItemsAnimationBatch2AssetRefDefinition(
    string Name,
    string DataAssetPackage,
    string? UnresolvedAnimations);

/// <summary>
/// Verified keyframe in <c>DA_Animation_ThirdPersonLean.WorldOffsetLengthDistributionCurve</c>.
/// </summary>
public sealed record ItemsAnimationBatch2CurveKey(
    double Time,
    double Value,
    string Interpolation,
    double ArriveTangent,
    double LeaveTangent);

/// <summary>
/// Verified top-level transition and world-offset parameters for a lean state in <c>DA_Animation_ThirdPersonLean</c>.
/// </summary>
public sealed record ItemsAnimationBatch2LeanState(
    string StateName,
    double TransitionTime,
    double? WorldOffsetFrequency,
    double? WorldOffsetResponse);

/// <summary>
/// Verified cooked properties for <c>DA_Animation_ThirdPersonLean</c>.
/// </summary>
public sealed record ItemsAnimationBatch2ThirdPersonLeanDefinition(
    string Name,
    string DataAssetPackage,
    double MaxWorldOffset,
    ImmutableArray<ItemsAnimationBatch2CurveKey> WorldOffsetCurveKeys,
    ImmutableArray<ItemsAnimationBatch2LeanState> States);

/// <summary>
/// Animation container asset whose schema decode failed on an unknown struct layout; payload remains explicitly <c>null</c>.
/// </summary>
public sealed record ItemsAnimationBatch2UndecodedDefinition(
    string Name,
    string DataAssetPackage,
    string? DecodedData,
    string DecodeError);

/// <summary>
/// Final extracted item animation definitions (batch 2: 30 packages / 30 exports, 0 remaining in <c>/Game/Pioneer/Items/Animation/</c>)
/// from cooked Arc Raiders 2.3.0 (UE 5.7.4, CL1438640) assets. Undecoded and unresolved fields remain explicitly <c>null</c>.
/// </summary>
public static class ItemsAnimationBatch2FinalCatalog
{
    /// <summary>All 11 decoded gadget animation containers in batch 2.</summary>
    public static ImmutableArray<ItemsAnimationBatch2ContainerDefinition> AllGadgetContainers { get; } = ImmutableArray.Create<ItemsAnimationBatch2ContainerDefinition>(
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_Mushroom_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Mushroom_01", null, "Animation.Item.Gadget.Handheld.Food", 1, 1, 0d, null, 8d, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_Olives_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Olives_01", null, "Animation.Item.Gadget.Handheld.Food", 1, 2, 4d, null, 8d, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_PricklyPear_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_PricklyPear_01", null, "Animation.Item.Gadget.Handheld.Food", 1, 1, 7.5d, null, 8d, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_RemoteTrigger", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_RemoteTrigger", null, "Animation.Item.Gadget.Throwable.Grenade.Remote", 1, 1, 0.76d, null, null, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_Resin_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Resin_01", null, "Animation.Item.Gadget.Handheld.Bandage", 1, 1, 4d, null, null, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_SimpleDrink", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_SimpleDrink", null, "Animation.Item.Gadget.Handheld.Food", 1, 1, 7d, null, 8d, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_SimpleFood", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_SimpleFood", null, "Animation.Item.Gadget.Handheld.Food", 1, 1, 7d, null, 8d, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_SmallImpactGrenade_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_SmallImpactGrenade_01", null, "Animation.Item.Gadget.Throwable.Grenade", 1, 2, 4d, null, null, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_SnapHook_01", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_SnapHook_01", null, "Animation.Item.Gadget.Handheld.Snaphook", 1, 1, 2d, null, null, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_SnitchPart", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_SnitchPart", null, "Animation.Item.Gadget.Throwable.Grenade", 1, 1, 6d, null, null, null, null),
        new ItemsAnimationBatch2ContainerDefinition("DA_Animation_Container_Zipline", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Container_Zipline", null, "Animation.Item.Gadget.TwoHanded.Deployable.Zipline", 1, 1, 10.72d, 1, 4.5d, true, null)
    );

    /// <summary>All 11 gadget animation assets in batch 2.</summary>
    public static ImmutableArray<ItemsAnimationBatch2AssetRefDefinition> AllGadgetAnimations { get; } = ImmutableArray.Create<ItemsAnimationBatch2AssetRefDefinition>(
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_AIFriendifier_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_AIFriendifier_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_ArmorPack_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_ArmorPack_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_ArmorPack_Secondary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_ArmorPack_Secondary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_Defib_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_Defib_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_HealthPack_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_HealthPack_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_HealthPack_Secondary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_HealthPack_Secondary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_SimpleDrink_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_SimpleDrink_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_SimpleFood_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_SimpleFood_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_Snaphook_Primary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_Snaphook_Primary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_Snaphook_Secondary", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_Snaphook_Secondary", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Gadget_SynthesizedFuel", "/Game/Pioneer/Items/Animation/Gadgets/DA_Animation_Gadget_SynthesizedFuel", null)
    );

    /// <summary>All 5 mod and weapon animation assets in batch 2 (preserving verbatim <c>DA_Animation_HorizontalGlrip</c>).</summary>
    public static ImmutableArray<ItemsAnimationBatch2AssetRefDefinition> AllModAndWeaponAnimations { get; } = ImmutableArray.Create<ItemsAnimationBatch2AssetRefDefinition>(
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_AngledGrip", "/Game/Pioneer/Items/Animation/Mods/DA_Animation_AngledGrip", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_HorizontalGlrip", "/Game/Pioneer/Items/Animation/Mods/DA_Animation_HorizontalGlrip", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_VerticalGrip", "/Game/Pioneer/Items/Animation/Mods/DA_Animation_VerticalGrip", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Archetype_BasicMeleeWeapon_01", "/Game/Pioneer/Items/Animation/Weapons/BasicMeleeWeapon_01/DA_Animation_Archetype_BasicMeleeWeapon_01", null),
        new ItemsAnimationBatch2AssetRefDefinition("DA_Animation_Archetype_Default", "/Game/Pioneer/Items/Animation/Weapons/DA_Animation_Archetype_Default", null)
    );

    /// <summary>Decoded <c>DA_Animation_ThirdPersonLean</c> properties.</summary>
    public static ItemsAnimationBatch2ThirdPersonLeanDefinition ThirdPersonLean { get; } = new(
        Name: "DA_Animation_ThirdPersonLean",
        DataAssetPackage: "/Game/Pioneer/Items/Animation/ThirdPerson/DA_Animation_ThirdPersonLean",
        MaxWorldOffset: 0d,
        WorldOffsetCurveKeys: ImmutableArray.Create<ItemsAnimationBatch2CurveKey>(
            item1: new ItemsAnimationBatch2CurveKey(0d, 0d, "Linear", 0d, 0d),
            item2: new ItemsAnimationBatch2CurveKey(0.5d, 0.6d, "Cubic", 1.1993d, 1.1993d),
            item3: new ItemsAnimationBatch2CurveKey(1d, 1d, "Cubic", 0d, 0d)
        ),
        States: ImmutableArray.Create<ItemsAnimationBatch2LeanState>(
            new ItemsAnimationBatch2LeanState("Spam", 1d, null, 0d),
            new ItemsAnimationBatch2LeanState("Start", 1d, 4d, null),
            new ItemsAnimationBatch2LeanState("Default", 1d, 4d, 0d),
            new ItemsAnimationBatch2LeanState("Sprint", 1d, 4d, 0d)
        ));

    /// <summary>The 2 weapon animation container exports whose <c>BWABlendSettings</c> struct layout is undecoded (<c>null</c>).</summary>
    public static ImmutableArray<ItemsAnimationBatch2UndecodedDefinition> UndecodedAssets { get; } = ImmutableArray.Create<ItemsAnimationBatch2UndecodedDefinition>(
        new ItemsAnimationBatch2UndecodedDefinition("DA_Animation_Container_BasicMeleeWeapon_01", "/Game/Pioneer/Items/Animation/Weapons/BasicMeleeWeapon_01/DA_Animation_Container_BasicMeleeWeapon_01", null, "error: /Game/Pioneer/Items/Animation/Weapons/BasicMeleeWeapon_01/DA_Animation_Container_BasicMeleeWeapon_01: WeaponItemAnimationContainer.WeaponLocoStates at offset 1570: Struct BWABlendSettings has no known layout"),
        new ItemsAnimationBatch2UndecodedDefinition("DA_Animation_Container_DefaultRifle", "/Game/Pioneer/Items/Animation/Weapons/DA_Animation_Container_DefaultRifle", null, "error: /Game/Pioneer/Items/Animation/Weapons/DA_Animation_Container_DefaultRifle: WeaponItemAnimationContainer.WeaponLocoStates at offset 760: Struct BWABlendSettings has no known layout")
    );
}
