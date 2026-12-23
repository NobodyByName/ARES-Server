using System.Collections.Frozen;

namespace Ares.Structs.Net.Replication;

/// <summary>
/// The engine's built-in names (<c>EName</c>) that the network sends as their index instead of their text. Any name that
/// happens to be one goes that way, a bone called <c>Core</c> for example.
/// </summary>
internal static class BuiltInNames
{
    /// <summary>Runs of names with consecutive indices, each with the index of its first name.</summary>
    private static readonly (uint First, string[] Names)[] s_runs =
    [
        (0,
        [
            "None", "ByteProperty", "IntProperty", "BoolProperty", "FloatProperty", "ObjectProperty", "NameProperty", "DelegateProperty", "DoubleProperty",
            "ArrayProperty", "StructProperty", "VectorProperty", "RotatorProperty", "StrProperty", "TextProperty", "InterfaceProperty", "MulticastDelegateProperty",
        ]),
        (18,
        [
            "LazyObjectProperty", "SoftObjectProperty", "Int64Property", "Int32Property", "Int16Property", "Int8Property", "UInt64Property", "UInt32Property",
            "UInt16Property",
        ]),
        (28, ["MapProperty", "SetProperty", "Core", "Engine", "Editor", "CoreUObject", "EnumProperty", "OptionalProperty", "Utf8StrProperty", "AnsiStrProperty"]),
        (50,
        [
            "Cylinder", "BoxSphereBounds", "Sphere", "Box", "Vector2D", "IntRect", "IntPoint", "Vector4", "Name", "Vector", "Rotator", "SHVector", "Color", "Plane",
            "Matrix", "LinearColor", "AdvanceFrame", "Pointer", "Double", "Quat", "Self", "Transform", "Vector3f", "Vector3d", "Plane4f", "Plane4d", "Matrix44f",
            "Matrix44d", "Quat4f", "Quat4d", "Transform3f", "Transform3d", "Box3f", "Box3d", "BoxSphereBounds3f", "BoxSphereBounds3d", "Vector4f", "Vector4d",
            "Rotator3f", "Rotator3d", "Vector2f", "Vector2d", "Box2D", "Box2f", "Box2d", "IntVector", "IntVector4", "UintVector", "UintVector4",
        ]),
        (100,
        [
            "Object", "Camera", "Actor", "ObjectRedirector", "ObjectArchetype", "Class", "ScriptStruct", "Function", "Pawn", "VerseClass", "VerseStruct", "VerseEnum",
        ]),
        (150,
        [
            "Int32Vector", "Int64Vector", "Uint32Vector", "Uint64Vector", "Int32Vector4", "Int64Vector4", "Uint32Vector4", "Uint64Vector4", "IntVector2",
            "Int32Vector2", "Int64Vector2", "UintVector2", "Uint32Vector2", "Uint64Vector2", "UintPoint", "Int32Point", "Int64Point", "Uint32Point", "Uint64Point",
            "Ray", "Ray3f", "Ray3d", "Sphere3f", "Sphere3d",
        ]),
        (200,
        [
            "State", "TRUE", "FALSE", "Enum", "Default", "Skip", "Input", "Package", "Groups", "Interface", "Components", "Global", "Super", "Outer", "Map", "Role",
            "RemoteRole", "PersistentLevel", "TheWorld", "PackageMetaData", "InitialState", "Game", "SelectionColor", "UI", "ExecuteUbergraph", "DeviceID", "RootStat",
            "MoveActor",
        ]),
        (230,
        [
            "All", "MeshEmitterVertexColor", "TextureOffsetParameter", "TextureScaleParameter", "ImpactVel", "SlideVel", "TextureOffset1Parameter",
            "MeshEmitterDynamicParameter", "ExpressionInput", "Untitled", "Timer", "Team", "Low", "High", "NetworkGUID", "GameThread", "RenderThread", "OtherChildren",
            "Location", "Rotation", "BSP", "EditorSettings", "AudioThread", "ID", "UserDefinedEnum", "Control", "Voice", "Zlib", "Gzip", "LZ4", "Mobile", "Oodle",
            "TrashedPackage", "MetaData",
        ]),
        (280,
        [
            "DGram", "Stream", "GameNetDriver", "PendingNetDriver", "BeaconNetDriver", "FlushNetDormancy", "DemoNetDriver", "GameSession", "PartySession", "GamePort",
            "BeaconPort", "MeshPort", "MeshNetDriver", "LiveStreamVoice", "LiveStreamAnimation", "DataStream",
        ]),
        (300, ["Linear", "Point", "Aniso", "LightMapResolution"]),
        (311, ["UnGrouped", "VoiceChat"]),
        (320, ["Playing"]),
        (322, ["Spectating"]),
        (325, ["Inactive"]),
        (350, ["PerfWarning", "Info", "Init", "Exit", "Cmd", "Warning", "Error"]),
        (400,
        [
            "FontCharacter", "InitChild2StartBone", "SoundCueLocalized", "SoundCue", "RawDistributionFloat", "RawDistributionVector", "InterpCurveFloat",
            "InterpCurveVector2D", "InterpCurveVector", "InterpCurveTwoVectors", "InterpCurveQuat",
        ]),
    ];

    /// <summary>The names by index.</summary>
    public static FrozenDictionary<uint, string> ByIndex { get; } =
        s_runs.SelectMany(run => run.Names.Select((name, offset) => KeyValuePair.Create(run.First + (uint)offset, name))).ToFrozenDictionary();

    /// <summary>The indices by name.</summary>
    public static FrozenDictionary<string, uint> ByText { get; } = ByIndex.ToFrozenDictionary(pair => pair.Value, pair => pair.Key, StringComparer.Ordinal);
}
