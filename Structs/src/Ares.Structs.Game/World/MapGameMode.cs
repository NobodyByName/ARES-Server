using Ares.Structs.Core.Assets;

namespace Ares.Structs.Game.World;

/// <summary>The game mode a map runs and the map's identity in it.</summary>
/// <param name="GameModeClass">Game mode class the map's world settings name (sent in Welcome).</param>
/// <param name="GameState">Game state class the game mode creates, and its class default object.</param>
/// <param name="LocationTag">Location tag of the map (its level script's <c>LocationTag</c>).</param>
public sealed record MapGameMode(string GameModeClass, ArchetypeClass GameState, string LocationTag)
{
    /// <summary>
    /// Packages of the data layers the game mode activates whatever the round is (<c>APioneerGameModeBase.DependentDataLayers</c>).
    /// A map need not have each of them.
    /// </summary>
    public IReadOnlyList<string> DataLayers { get; init; } = [];
}

/// <summary>Members of the game mode's script base class (<c>APioneerGameModeBase</c>).</summary>
public static class GameModeMembers
{
    /// <summary><c>DependentDataLayers</c>: the data layer assets the game mode activates.</summary>
    public const string DependentDataLayers = "DependentDataLayers";
}

/// <summary>
/// The native property chain of a map's world settings actor (<c>AEmbarkWorldSettings</c>, which declares no script
/// members): the members of <c>AEmbarkWorldSettingsBase</c>, then those of the engine's <c>AWorldSettings</c> up to
/// <see cref="DefaultGameMode"/>. Later members are not listed.
/// </summary>
public static class WorldSettingsMembers
{
    /// <summary>Name of the native world settings base class (the native super class of the world settings script class).</summary>
    public const string NativeBase = "AEmbarkWorldSettingsBase";

    /// <summary><c>AWorldSettings.DefaultGameMode</c> (the map's game mode): a class reference.</summary>
    public const string DefaultGameMode = "DefaultGameMode";

    private const int UnnamedFlags = 19;
    private const int IntVectorSize = 12;

    private static readonly StructSchema s_engine = new("AWorldSettings",
    [
        new PropertyField("VisibilityCellSize", PropertyType.Int32),
        new PropertyField("VisibilityAggressiveness", PropertyType.ByteEnum),

        // The engine's one-bit switches (world bounds checks, precomputed lighting, world composition and the like).
        .. Enumerable.Range(1, UnnamedFlags).Select(flag => new PropertyField($"UnknownFlag{flag}", PropertyType.Bool)),
        new PropertyField("AISystemClass", PropertyType.SoftObject),
        new PropertyField("LevelInstancePivotOffset", PropertyType.StructOf(EngineStructs.Vector)),
        new PropertyField("NavigationSystemConfig", PropertyType.Object),
        new PropertyField("NavigationSystemConfigOverride", PropertyType.Object),
        new PropertyField("WorldPartition", PropertyType.Object),
        new PropertyField("BaseNavmeshDataLayers", PropertyType.ArrayOf(PropertyType.Object)),
        new PropertyField("WorldToMeters", PropertyType.Float),
        new PropertyField("KillZ", PropertyType.Float),
        new PropertyField("KillZDamageType", PropertyType.Object),
        new PropertyField("WorldGravityZ", PropertyType.Float),
        new PropertyField("GlobalGravityZ", PropertyType.Float),
        new PropertyField("DefaultPhysicsVolumeClass", PropertyType.Object),
        new PropertyField("PhysicsCollisionHandlerClass", PropertyType.Object),
        new PropertyField(DefaultGameMode, PropertyType.Object),
    ]);

    /// <summary>The chain up to <see cref="DefaultGameMode"/>.</summary>
    public static StructSchema Schema { get; } = new(NativeBase,
    [
        new PropertyField("MaxWorldLimits", PropertyType.StructOf(EngineStructs.Vector)),
        new PropertyField("MinWorldLimits", PropertyType.StructOf(EngineStructs.Vector)),
        new PropertyField("FullChangeBitCountXYZ", PropertyType.Opaque(IntVectorSize)),
        new PropertyField("SmallChangeBitCountXYZ", PropertyType.Opaque(IntVectorSize)),
        new PropertyField("BitCountForSmallChangeRotation", PropertyType.Int32),
        new PropertyField("BitCountForFullChangeRotation", PropertyType.Int32),
        new PropertyField("DisableActorTransformReplicationForDestruction", PropertyType.Bool),
        new PropertyField("HighQualityFullChangeBitCountXYZ", PropertyType.Opaque(IntVectorSize)),
        new PropertyField("HighQualitySmallChangeBitCountXYZ", PropertyType.Opaque(IntVectorSize)),
        new PropertyField("HighQualityBitCountForSmallChangeRotation", PropertyType.Int32),
        new PropertyField("HighQualityBitCountForFullChangeRotation", PropertyType.Int32),
        new PropertyField("WorldSettingsExtensions", PropertyType.ArrayOf(PropertyType.Object)),
    ], s_engine);
}

/// <summary>Members of a map's level script class (<c>APioneerLevelScript</c>) and engine structs its Blueprint holds.</summary>
public static class LevelScriptMembers
{
    /// <summary><c>LevelLightingScenariosDataAsset</c>: the map's lighting lookup asset.</summary>
    public const string LevelLightingScenariosDataAsset = "LevelLightingScenariosDataAsset";

    /// <summary><c>LocationTag</c>: the map's location tag (a gameplay tag).</summary>
    public const string LocationTag = "LocationTag";

    /// <summary><c>RoundConfigurationLightingScenarios</c>: the asset of the round lighting groups.</summary>
    public const string RoundConfigurationLightingScenarios = "RoundConfigurationLightingScenarios";

    /// <summary>Script path of <c>FTimerHandle</c>.</summary>
    public const string TimerHandlePath = "/Script/Engine.TimerHandle";

    /// <summary><c>FTimerHandle</c>: a property block holding <c>Handle</c>.</summary>
    public static StructSchema TimerHandle { get; } = new("TimerHandle", [new PropertyField("Handle", PropertyType.UInt64)]);
}
