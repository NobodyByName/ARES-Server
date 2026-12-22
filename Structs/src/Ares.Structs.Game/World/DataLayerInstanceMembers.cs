namespace Ares.Structs.Game.World;

/// <summary>
/// Members of a <c>UDataLayerInstanceWithAsset</c>, one runtime data layer of a World Partition map: a child of the
/// persistent level's world data layers actor, whose object name is the name runtime cells and the replicated layer
/// states use (<see cref="DataLayer.Name"/>).
/// </summary>
public static class DataLayerInstanceMembers
{
    /// <summary>Script path of the class.</summary>
    public const string ClassPath = "/Script/Engine.DataLayerInstanceWithAsset";

    /// <summary><c>DataLayerAsset</c>: the layer's data layer asset, an object reference (int32).</summary>
    public const int Asset = 0;

    /// <summary><c>InitialRuntimeState</c> (<see cref="DataLayerRuntimeState"/>), one byte; unloaded when absent.</summary>
    public const int InitialRuntimeState = 1;

    /// <summary>Unknown member the lighting layers store, after the members above.</summary>
    public const int Unknown4 = 4;
}
