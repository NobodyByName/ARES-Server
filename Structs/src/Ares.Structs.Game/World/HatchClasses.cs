using System.Collections.Immutable;
using Ares.Structs.Core.Geometry;
using Ares.Structs.Game.Replication;
using Ares.Structs.Net.Replication;

namespace Ares.Structs.Game.World;

/// <summary>An interaction of a raider hatch, as its settings asset makes the server set it up.</summary>
/// <param name="HoldSeconds">Seconds the button is held, after its alignment (0 for a press).</param>
/// <param name="AlignmentSeconds">Seconds the character lines up with the button before the interaction (or its hold) succeeds.</param>
/// <param name="AnimationContainer">Package of the interaction animation container, or <see langword="null"/>.</param>
public readonly record struct HatchInteraction(double HoldSeconds, double AlignmentSeconds, string? AnimationContainer)
{
    /// <summary>Server world time the interaction succeeds.</summary>
    /// <param name="pressedAt">Server world time of the press, in seconds.</param>
    /// <returns>The time, after the alignment and the hold.</returns>
    public double EndsAt(double pressedAt) => pressedAt + AlignmentSeconds + HoldSeconds;
}

/// <summary>What the raider hatches share: their two interactions and the items that unlock one.</summary>
/// <param name="ExtractionType">Gameplay tag naming the extraction type of the hatches.</param>
/// <param name="Unlock">The interaction that unlocks and opens the hatch.</param>
/// <param name="UnlockItems">The items the unlock interaction asks for.</param>
/// <param name="Extract">The interaction that leaves the raid through the open hatch.</param>
public sealed record ExtractionHatch(string ExtractionType, HatchInteraction Unlock, ImmutableArray<DoorUnlockItem> UnlockItems, HatchInteraction Extract);

/// <summary>
/// A raider hatch of a map: one its levels place, or a game mode location marker where the server spawns one (clients do not
/// load the markers).
/// </summary>
/// <param name="Cell">Package of the level that places the hatch itself, or null where the server spawns it.</param>
/// <param name="Actor">Actor name of the hatch or of the marker.</param>
/// <param name="DataAsset">Object path of the extraction data asset of the hatch.</param>
/// <param name="Location">World location, in centimetres.</param>
/// <param name="Rotation">World rotation, in degrees.</param>
public readonly record struct HatchPlacement(string? Cell, string Actor, string DataAsset, Vector3D Location, Rotator Rotation);

/// <summary>The raider hatch class, its components and the script members the tables read.</summary>
public static class HatchClasses
{
    /// <summary>Package of the hatch Blueprint.</summary>
    public const string Package = "/Game/Pioneer/Core/GameModes/Scavenge/BP_SalvageExtractionPoint_Hatch";

    /// <summary>Hatch Blueprint, with its class default.</summary>
    public static ArchetypeClass Blueprint { get; } = new(
        Package + ".BP_SalvageExtractionPoint_Hatch_C",
        Package + ".Default__BP_SalvageExtractionPoint_Hatch_C");

    /// <summary>Class whose replication layout the hatch uses: its own script classes add no replicated member.</summary>
    public const string ActorClass = ClassPaths.SalvageExtractionPoint;

    /// <summary>Class of the data asset a hatch names.</summary>
    public const string DataAssetClass = "/Script/Angelscript.ExtractionPointDataAsset";

    /// <summary>
    /// The content filter tag of the hatches: a round whose content query leaves it out has them shut down from the start. The
    /// other extraction points have no such tag, so every round has them.
    /// </summary>
    public const string ContentTag = RoundConfigurationAssets.ContentTagFamily + "Extraction.Hatch";

    /// <summary>The interaction that unlocks the hatch.</summary>
    public const string UnlockComponent = "UnlockInteraction";

    /// <summary>The interaction that extracts a player through the open hatch.</summary>
    public const string ExtractionComponent = "ExtractionInteraction";

    /// <summary>The mesh both interactions are attached to.</summary>
    public const string MeshComponent = "Mesh";

    /// <summary>Class of both interactions.</summary>
    public const string InteractionClass = ClassPaths.StandardInteractionComponent;

    /// <summary>Class of the mesh.</summary>
    public const string MeshClass = ClassPaths.StaticMeshComponent;

    /// <summary>Script class of the hatch settings asset.</summary>
    public const string SettingsClass = "USalvageExtractionPointSettingsDataAsset_Minor";

    /// <summary><c>MyRepCollisionEnabled</c> of a hatch: query and physics.</summary>
    public const ulong CollisionEnabled = 3;

    /// <summary>The collision enum (<c>ECollisionEnabled</c>) as replication needs it; six values need three bits.</summary>
    public static EnumDefinition CollisionEnum { get; } = new(EnumPaths.ECollisionEnabled, 6,
        ["NoCollision", "QueryOnly", "PhysicsOnly", "QueryAndPhysics", "ProbeOnly", "QueryAndProbe"]);

    /// <summary>The interaction-type enum (<see cref="StandardInteractionType"/>) as replication needs it.</summary>
    public static EnumDefinition InteractionTypeEnum { get; } = new(EnumPaths.EStandardInteractionType, 3, Enum.GetNames<StandardInteractionType>());
}

/// <summary>Script members the raider hatch tables read, by name.</summary>
public static class HatchMembers
{
    /// <summary>Class of the level actors that mark where the hatches go.</summary>
    public const string MarkerClass = "/Script/Angelscript.GameModeLocationMarker";

    /// <summary>The marker's component that names the extraction data asset.</summary>
    public const string ProxyComponent = "ExtractionPointProxyData";

    /// <summary>The marker's root component.</summary>
    public const string RootComponent = "DefaultSceneRoot";

    /// <summary><c>UExtractionPointProxyDataComponent.ExtractionDA</c>: the extraction data asset.</summary>
    public const string ExtractionAsset = "ExtractionDA";

    /// <summary><c>ASalvageExtractionPoint_Minor.SettingsDataAsset</c>: the hatch's settings asset.</summary>
    public const string SettingsDataAsset = "SettingsDataAsset";

    /// <summary><c>UnlockHoldDuration</c> of the settings asset: the hold time of the unlock interaction.</summary>
    public const string UnlockHoldDuration = "UnlockHoldDuration";

    /// <summary><c>ExtractionHoldDuration</c> of the settings asset: the hold time of the extraction interaction.</summary>
    public const string ExtractionHoldDuration = "ExtractionHoldDuration";

    /// <summary><c>UStandardInteractionComponent.RequiredItems</c>: the items an interaction asks for.</summary>
    public const string RequiredItems = "RequiredItems";
}
