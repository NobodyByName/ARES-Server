using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Movement;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Inventory;
using Ares.Structs.Game.Movement;

namespace Ares.GameDataExtract.Items;

/// <summary>
/// Reads how weapons spread and kick: the profiles their classes name (<c>DispersionProfile</c>, <c>RecoilProfile</c>), and
/// the profile and blend curves the character's simulation shares between all items. A member an asset leaves out has its
/// struct's default.
/// </summary>
internal sealed class WeaponHandlingReader(ItemSources sources)
{
    private const string LogicClass = "UPioneerCharacterLocalSimLogic";
    private const string SharedMember = "DispersionBase";
    private const string CurvesMember = "DispersionBlendCurves";
    private const string ZoomCurveMember = "ZoomDispersionBlendCurve";
    private const string SpreadMember = "DispersionProfile";
    private const string RecoilMember = "RecoilProfile";
    private const string SpreadStruct = "FDispersionBaseStateSettings";
    private const string ModeStruct = "FDispersionBaseMode";
    private const string RecoilStruct = "FRecoilProfile";

    /// <summary>The spread of the weapon class <paramref name="type"/>; the struct's defaults when its class chain names no profile.</summary>
    /// <exception cref="InvalidDataException">The profile cannot be resolved or read.</exception>
    public SpreadProfile Spread(ItemClass type) => Profile(type, SpreadMember) is { } asset ? Spread(asset) : SpreadProfile.Default;

    /// <summary>The recoil of the weapon class <paramref name="type"/>; the struct's defaults when its class chain names no profile.</summary>
    /// <exception cref="InvalidDataException">The profile cannot be resolved or read.</exception>
    public RecoilProfile Recoil(ItemClass type)
    {
        RecoilProfile defaults = RecoilProfile.Default;
        if (Profile(type, RecoilMember) is not { } asset || Values(asset).Get<PropertyBag?>("Profile", null) is not { } values)
        {
            return defaults;
        }

        return new RecoilProfile(
            Curve(asset.Package, values, "RecoilCurveYaw"),
            Range("YawProceduralRange", defaults.YawRange),
            Curve(asset.Package, values, "RecoilCurvePitch"),
            Range("PitchProceduralRange", defaults.PitchRange),
            Number("ProceduralSwingSpeed", defaults.SwingSpeed),
            Number("RecoverySpeed", defaults.RecoverySeconds),
            Number("RecoveryDelay", defaults.RecoveryDelaySeconds),
            Number("AdsGainMultiplier", defaults.ZoomGainMultiplier),
            Number("LerpSpeed", defaults.LerpSpeed),
            sources.Integer(values, RecoilStruct, "SampleCount", defaults.Samples));

        double Number(string member, double fallback) => sources.Number(values, RecoilStruct, member, fallback);

        RecoilRange Range(string member, RecoilRange fallback) => values.Get<double[]?>(member, null) is { } range ? new RecoilRange(range[0], range[1]) : fallback;
    }

    /// <summary>The profile and blend curves of the character's simulation.</summary>
    /// <exception cref="InvalidDataException">They cannot be found or read.</exception>
    public SpreadSettings Settings()
    {
        CookedPackage logic = MovementPackages.Load(sources.Packages, MovementAssets.SimulationLogicPackage);
        ZenExport root = MovementPackages.Named(logic, MovementPackages.ShortName(MovementAssets.SimulationLogicPackage));
        PropertyBag values = SchemaPrefix.Read(logic, root, sources.Layouts.Schemas().Of(LogicClass), [SharedMember, CurvesMember]);
        ExportRef curves = Referenced(logic, values, CurvesMember);
        PropertyBag blend = Values(curves);
        return new SpreadSettings(
            Spread(Referenced(logic, values, SharedMember)),
            new SpreadCurves(Blend("Crouching"), Blend("Standing"), Blend("Moving"), Blend("Sprinting"), Blend("Falling"), Blend("Uncontrollable"),
                ZoomCurve(curves.Package, blend)));

        IReadOnlyList<FloatCurveKey> Blend(string state) => Curve(curves.Package, blend, $"{state}BlendCurve");
    }

    private SpreadProfile Spread(ExportRef asset)
    {
        SpreadProfile defaults = SpreadProfile.Default;
        if (Values(asset).Get<PropertyBag?>("Settings", null) is not { } values)
        {
            return defaults;
        }

        return new SpreadProfile(
            [.. Enum.GetValues<SpreadState>().Select(state => Mode(values.Get<PropertyBag?>(state.ToString(), null)))],
            Curve(asset.Package, values, "FireDispersionGainPattern"),
            sources.Integer(values, SpreadStruct, "SampleCount", defaults.FireGainSamples),
            Number("FireDispersionMax", defaults.FireMaximum),
            Number("MaxDispersion", defaults.Maximum),
            Number("MinDispersion", defaults.Minimum),
            Number("RecoverySpeed", defaults.RecoverySeconds),
            sources.Flag(values, SpreadStruct, "bLinearRecovery", defaults.LinearRecovery),
            Number("ZoomDispersionScale", defaults.ZoomScale),
            Number("ZoomDuration", defaults.ZoomDuration),
            Number("ZoomRecoveryMultiplier", defaults.ZoomRecoveryMultiplier),
            Number("VelocityDispersionMax", defaults.VelocityMaximum),
            Number("VelocityDispersion", defaults.Velocity),
            Number("VelocityDispersionRecovery", defaults.VelocityRecovery),
            Number("DispersionPopMax", defaults.PopMaximum),
            Number("PopRecoverySpeed", defaults.PopSeconds));

        double Number(string member, double fallback) => sources.Number(values, SpreadStruct, member, fallback);
    }

    private SpreadMode Mode(PropertyBag? values)
    {
        SpreadMode defaults = SpreadMode.Default;
        if (values is null)
        {
            return defaults;
        }

        return new SpreadMode(
            Number("Dispersion", defaults.Amount),
            (SpreadModifierMode)sources.Byte(values, ModeStruct, "ModifierMode", (byte)defaults.ModifierMode),
            Number("FireDispersionMultiplier", defaults.FireMultiplier),
            sources.Flag(values, ModeStruct, "bOverrideRecoverySpeed", defaults.OverridesRecovery),
            Number("RecoverySpeed", defaults.RecoverySeconds),
            sources.Flag(values, ModeStruct, "bOverrideZoomDispersion", defaults.OverridesZoom),
            Number("ZoomDispersionScale", defaults.ZoomScale),
            Number("ZoomDuration", defaults.ZoomDuration),
            Number("ZoomRecoveryMultiplier", defaults.ZoomRecoveryMultiplier),
            Number("ZoomFireDispersionMultiplier", defaults.ZoomFireMultiplier));

        double Number(string member, double fallback) => sources.Number(values, ModeStruct, member, fallback);
    }

    /// <summary>The asset the most derived class of a weapon's chain names in <paramref name="member"/>, or null.</summary>
    private ExportRef? Profile(ItemClass type, string member)
    {
        return sources.Holder(type.DefaultObject, member) is ({ } own, { } package) && !own.Get<ObjectReference>(member).IsNull
            ? Referenced(package, own, member)
            : null;
    }

    private ExportRef Referenced(CookedPackage package, PropertyBag values, string member) =>
        sources.Packages.Reference(package, values.Get<ObjectReference>(member).Value) ?? throw new InvalidDataException($"{package.Name}: {member} cannot be resolved");

    private PropertyBag Values(ExportRef asset) => PropertyReader.ReadExport(asset.Package, asset.Export, sources.ChainOf(asset), ItemSources.ExportTrailer);

    /// <summary>The keys of a curve member: those of the curve asset it names, else its own; none when it has neither.</summary>
    private IReadOnlyList<FloatCurveKey> Curve(CookedPackage package, PropertyBag values, string member)
    {
        if (values.Get<PropertyBag?>(member, null) is not { } curve)
        {
            return [];
        }

        return CurveAsset(package, curve, member) is { } asset ? CurveKeyReader.ReadUnweighted(asset.Package, asset.Export)
            : curve.Get<PropertyBag?>("EditorCurveData", null)?.Get<object[]>("Keys", []) is { } keys ? [.. keys.Cast<FloatCurveKey>()]
            : [];
    }

    /// <summary>The keys of the aim's blend curve, a curve asset some of whose keys weight their tangents.</summary>
    private IReadOnlyList<WeightedCurveKey> ZoomCurve(CookedPackage package, PropertyBag values)
    {
        ExportRef asset = CurveAsset(package, values.Get<PropertyBag>(ZoomCurveMember), ZoomCurveMember)
            ?? throw new InvalidDataException($"{package.Name}: {ZoomCurveMember} names no curve asset");
        return
        [
            .. CurveKeyReader.ReadCubic(asset.Package, asset.Export)
                .Select(key => new WeightedCurveKey(key.Time, key.Value, key.ArriveTangent, key.ArriveWeight, key.LeaveTangent, key.LeaveWeight)),
        ];
    }

    private ExportRef? CurveAsset(CookedPackage package, PropertyBag curve, string member)
    {
        ObjectReference external = curve.Get("ExternalCurve", new ObjectReference(0));
        return external.IsNull ? null
            : sources.Packages.Reference(package, external.Value) ?? throw new InvalidDataException($"{package.Name}: the {member} curve cannot be resolved");
    }
}
