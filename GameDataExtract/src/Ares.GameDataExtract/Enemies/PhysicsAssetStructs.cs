using Ares.Structs.Core.Assets;

namespace Ares.GameDataExtract.Enemies;

/// <summary>The property chains of the objects of a skeletal mesh's physics asset, as far as the readers need them.</summary>
internal static class PhysicsAssetStructs
{
    /// <summary>Members every shape element ends with.</summary>
    private static readonly PropertyField[] s_shape =
    [
        Field("RestOffset", PropertyType.Float), Field("Name", PropertyType.Name), Field("bContributeToMass", PropertyType.Bool), Field("CollisionEnabled", PropertyType.ByteEnum),
    ];

    private static readonly StructSchema s_convexElement = new("KConvexElem",
    [
        Field("VertexData", PropertyType.ArrayOf(PropertyType.StructOf(EngineStructs.Vector))),
        Field("IndexData", PropertyType.ArrayOf(PropertyType.Int32)),
        Field("ElementBox", PropertyType.Opaque(49)),
        Field("Transform", PropertyType.StructOf(EngineStructs.Transform)),
        .. s_shape,
    ]);

    private static readonly StructSchema s_sphereElement = new("KSphereElem", [Field("Center", PropertyType.StructOf(EngineStructs.Vector)), Field("Radius", PropertyType.Float), .. s_shape]);

    private static readonly StructSchema s_boxElement = new("KBoxElem",
    [
        Field("Center", PropertyType.StructOf(EngineStructs.Vector)), Field("Rotation", PropertyType.StructOf(EngineStructs.Rotator)), Field("X", PropertyType.Float), Field("Y", PropertyType.Float),
        Field("Z", PropertyType.Float), .. s_shape,
    ]);

    private static readonly StructSchema s_capsuleElement = new("KSphylElem",
    [
        Field("Center", PropertyType.StructOf(EngineStructs.Vector)), Field("Rotation", PropertyType.StructOf(EngineStructs.Rotator)), Field("Radius", PropertyType.Float),
        Field("Length", PropertyType.Float), .. s_shape,
    ]);

    // The other kinds of shapes are not known: a body that has any is refused.
    private static readonly StructSchema s_aggregate = new("KAggregateGeom",
    [
        Field("SphereElems", PropertyType.ArrayOf(PropertyType.StructOf(s_sphereElement))), Field("BoxElems", PropertyType.ArrayOf(PropertyType.StructOf(s_boxElement))),
        Field("SphylElems", PropertyType.ArrayOf(PropertyType.StructOf(s_capsuleElement))), Field("ConvexElems", PropertyType.ArrayOf(PropertyType.StructOf(s_convexElement))),
    ]);

    private static readonly StructSchema s_responseChannel = new("ResponseChannel", [Field("Channel", PropertyType.Name), Field("Response", PropertyType.ByteEnum)]);

    private static readonly StructSchema s_walkableSlope = new("WalkableSlopeOverride", [Field("WalkableSlopeBehavior", PropertyType.ByteEnum), Field("WalkableSlopeAngle", PropertyType.Float)]);

    private static readonly StructSchema s_bodyInstanceCore = new("BodyInstanceCore",
        Flags("bSimulatePhysics", "bOverrideMass", "bEnableGravity", "bUpdateKinematicFromSimulation", "bGyroscopicTorqueEnabled", "bAutoWeld", "bStartAwake", "bGenerateWakeEvents",
            "bUpdateMassWhenScaleChanges"));

    private static readonly StructSchema s_bodyInstance = new("BodyInstance",
    [
        Field("PositionSolverIterationCount", PropertyType.Byte), Field("VelocitySolverIterationCount", PropertyType.Byte), Field("ProjectionSolverIterationCount", PropertyType.Byte),
        Field("ObjectType", PropertyType.ByteEnum), Field("CollisionEnabled", PropertyType.ByteEnum), Field("SleepFamily", PropertyType.ByteEnum), Field("DOFMode", PropertyType.ByteEnum),
        .. Flags("bUseCCD", "bUseMACD", "bAllowPartialIslandSleep", "bIgnoreAnalyticCollisions", "bNotifyRigidBodyCollision", "bSmoothEdgeCollisions", "bLockTranslation", "bLockRotation",
            "bLockXTranslation", "bLockYTranslation", "bLockZTranslation", "bLockXRotation", "bLockYRotation", "bLockZRotation", "bOverrideMaxAngularVelocity",
            "bOverrideMaxDepenetrationVelocity", "bOverrideWalkableSlopeOnInstance", "bOverrideIterationCounts", "bInterpolateWhenSubStepping", "bInertiaConditioning", "bOneWayInteraction",
            "bOverrideSolverAsyncDeltaTime"),
        Field("SolverAsyncDeltaTime", PropertyType.Float), Field("CollisionProfileName", PropertyType.Name),
        Field("CollisionResponses", PropertyType.StructOf(new StructSchema("CollisionResponse", [null, Field("ResponseArray", PropertyType.ArrayOf(PropertyType.StructOf(s_responseChannel)))]))),
        Field("MaxDepenetrationVelocity", PropertyType.Float), Field("MassInKgOverride", PropertyType.Float), Field("LinearDamping", PropertyType.Float), Field("AngularDamping", PropertyType.Float),
        Field("CustomDOFPlaneNormal", PropertyType.StructOf(EngineStructs.Vector)), Field("COMNudge", PropertyType.StructOf(EngineStructs.Vector)), Field("MassScale", PropertyType.Float),
        Field("GravityGroupIndex", PropertyType.Byte), Field("InertiaTensorScale", PropertyType.StructOf(EngineStructs.Vector)), Field("WalkableSlopeOverride", PropertyType.StructOf(s_walkableSlope)),
        Field("PhysMaterialOverride", PropertyType.Object), Field("MaxAngularVelocity", PropertyType.Float), Field("CustomSleepThresholdMultiplier", PropertyType.Float),
        Field("StabilizationThresholdMultiplier", PropertyType.Float), Field("PhysicsBlendWeight", PropertyType.Float),
    ], s_bodyInstanceCore);

    /// <summary>A body of a physics asset.</summary>
    public static StructSchema SkeletalBodySetup { get; } = new("SkeletalBodySetup",
        [Field("bSkipScaleFromAnimation", PropertyType.Bool), Field("PhysicalAnimationData", PropertyType.ArrayOf(PropertyType.StructOf(StructSchema.UnknownStruct("PhysicalAnimationProfile"))))],
        new StructSchema("BodySetup",
        [
            Field("AggGeom", PropertyType.StructOf(s_aggregate)),
            .. Enumerable.Range(1, 11).Select(index => Field($"Flag{index}", PropertyType.Bool)),
            Field("PhysMaterial", PropertyType.Object), Field("WalkableSlopeOverride", PropertyType.StructOf(s_walkableSlope)),
            Field("DefaultInstance", PropertyType.StructOf(s_bodyInstance)), Field("BuildScale3D", PropertyType.StructOf(EngineStructs.Vector)),
        ], new StructSchema("BodySetupCore",
            [Field("BoneName", PropertyType.Name), Field("PhysicsType", PropertyType.ByteEnum), Field("CollisionTraceFlag", PropertyType.ByteEnum), Field("CollisionReponse", PropertyType.ByteEnum)])));

    private static readonly StructSchema s_limitBase = new("ConstraintBaseParams",
    [
        Field("Stiffness", PropertyType.Float), Field("Damping", PropertyType.Float), Field("Restitution", PropertyType.Float), Field("ContactDistance", PropertyType.Float),
        Field("bSoftConstraint", PropertyType.Bool),
    ]);

    private static readonly StructSchema s_drive = new("ConstraintDrive",
    [
        Field("Stiffness", PropertyType.Float), Field("Damping", PropertyType.Float), Field("MaxForce", PropertyType.Float), Field("bEnablePositionDrive", PropertyType.Bool),
        Field("bEnableVelocityDrive", PropertyType.Bool),
    ]);

    private static readonly StructSchema s_profile = new("ConstraintProfileProperties",
    [
        .. new[]
        {
            "ProjectionLinearTolerance", "ProjectionAngularTolerance", "ProjectionLinearAlpha", "ProjectionAngularAlpha", "ShockPropagationAlpha", "LinearBreakThreshold",
            "LinearPlasticityThreshold", "AngularBreakThreshold", "AngularPlasticityThreshold", "ContactTransferScale",
        }.Select(name => Field(name, PropertyType.Float)),
        Field("LinearLimit", PropertyType.StructOf(new StructSchema("LinearConstraint",
            [Field("Limit", PropertyType.Float), Field("XMotion", PropertyType.ByteEnum), Field("YMotion", PropertyType.ByteEnum), Field("ZMotion", PropertyType.ByteEnum)], s_limitBase))),
        Field("ConeLimit", PropertyType.StructOf(new StructSchema("ConeConstraint",
        [
            Field("Swing1LimitDegrees", PropertyType.Float), Field("Swing2LimitDegrees", PropertyType.Float), Field("Swing1Motion", PropertyType.ByteEnum),
            Field("Swing2Motion", PropertyType.ByteEnum),
        ], s_limitBase))),
        Field("TwistLimit", PropertyType.StructOf(new StructSchema("TwistConstraint", [Field("TwistLimitDegrees", PropertyType.Float), Field("TwistMotion", PropertyType.ByteEnum)], s_limitBase))),
        .. Flags("bDisableCollision", "bParentDominates", "bEnableShockPropagation", "bEnableProjection", "bEnableMassConditioning", "bUseLinearJointSolver", "bAngularBreakable",
            "bAngularPlasticity", "bLinearBreakable", "bLinearPlasticity"),
        Field("LinearDrive", PropertyType.StructOf(new StructSchema("LinearDriveConstraint",
        [
            Field("PositionTarget", PropertyType.StructOf(EngineStructs.Vector)), Field("VelocityTarget", PropertyType.StructOf(EngineStructs.Vector)), Field("XDrive", PropertyType.StructOf(s_drive)),
            Field("YDrive", PropertyType.StructOf(s_drive)), Field("ZDrive", PropertyType.StructOf(s_drive)), Field("bAccelerationMode", PropertyType.Bool),
        ]))),
        Field("AngularDrive", PropertyType.StructOf(new StructSchema("AngularDriveConstraint",
        [
            Field("TwistDrive", PropertyType.StructOf(s_drive)), Field("SwingDrive", PropertyType.StructOf(s_drive)), Field("SlerpDrive", PropertyType.StructOf(s_drive)),
            Field("OrientationTarget", PropertyType.StructOf(EngineStructs.Rotator)), Field("AngularVelocityTarget", PropertyType.StructOf(EngineStructs.Vector)),
            Field("AngularDriveMode", PropertyType.ByteEnum), Field("bAccelerationMode", PropertyType.Bool),
        ]))),
        Field("LinearPlasticityType", PropertyType.ByteEnum),
    ]);

    /// <summary>The instance of a joint between two bodies: which they are, its frame in each, and its limits.</summary>
    private static readonly StructSchema s_constraintInstance = new("ConstraintInstance",
    [
        Field("JointName", PropertyType.Name), Field("ConstraintBone1", PropertyType.Name), Field("ConstraintBone2", PropertyType.Name),
        .. new[] { "Pos1", "PriAxis1", "SecAxis1", "Pos2", "PriAxis2", "SecAxis2" }.Select(name => Field(name, PropertyType.StructOf(EngineStructs.Vector))),
        Field("AngularRotationOffset", PropertyType.StructOf(EngineStructs.Rotator)), Field("bScaleLinearLimits", PropertyType.Bool), Field("ProfileInstance", PropertyType.StructOf(s_profile)),
    ]);

    /// <summary>A joint of a physics asset. Its other profiles are not read.</summary>
    public static StructSchema ConstraintTemplate { get; } = new("PhysicsConstraintTemplate", [Field("DefaultInstance", PropertyType.StructOf(s_constraintInstance)), null, null]);

    private static PropertyField Field(string name, PropertyType type) => new(name, type);

    private static PropertyField[] Flags(params string[] names) => [.. names.Select(name => Field(name, PropertyType.Bool))];
}
