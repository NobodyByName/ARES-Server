using System.Collections.Immutable;
using Ares.GameDataExtract.Animations;
using Ares.GameDataExtract.Packages;
using Ares.GameDataExtract.Properties;
using Ares.GameDataExtract.Scripts;
using Ares.Structs.Core.Assets;
using Ares.Structs.Game.Movement;
using Ares.Structs.Game.Scripts;

namespace Ares.GameDataExtract.Movement;

/// <summary>
/// Reads the interaction animation containers the character graph's interact node supports: the supported interaction
/// list of the local simulation logic's root export (<see cref="MovementAssets.SimulationLogicPackage"/>), read up to that
/// member (the native members after it have no known layout), then each container's alignment and animations, with each
/// animation sequence's play length (<see cref="RootTrackReader.PlayLength"/>, null when the sequence does not store it
/// there) and the start of its first branch-tag window that raises <see cref="ExitState"/>.
/// </summary>
internal static class InteractNodeReader
{
    private const string LogicClass = "UPioneerCharacterLocalSimLogic";
    private const string ContainerClass = "UInteractionAnimationContainer";
    private const string PossibleInteractions = "PossibleInteractions";
    private const string AllContainers = "AllInteractionContainers";
    private const string Animations = "InteractionAnimations";
    private const string AlignmentType = "AttachmentAlignmentType";
    private const string AnimationType = "AnimationType";
    private const string Sequence = "SimpleAnimationSequence";
    private const string Validations = "SimpleValidations";
    private const string TimeThreshold = "TimeThreshold";
    private const string ValidationEnum = "EInteractionValidationType::";

    /// <summary>The transient state a branch tag raises to let the character leave the interact node.</summary>
    private const byte ExitState = 3;

    /// <summary>Reads the supported containers, in list order.</summary>
    /// <param name="packages">The game's packages.</param>
    /// <param name="layouts">The script layouts.</param>
    /// <returns>The containers.</returns>
    /// <exception cref="InvalidDataException">The list, a container or an animation is missing or does not decode as expected.</exception>
    public static ImmutableArray<InteractNodeContainer> Read(PackageCache packages, ScriptLayouts layouts)
    {
        ArgumentNullException.ThrowIfNull(packages);
        ArgumentNullException.ThrowIfNull(layouts);
        ScriptTypeSchemas schemas = layouts.Schemas();
        CookedPackage logic = MovementPackages.Load(packages, MovementAssets.SimulationLogicPackage);
        ZenExport root = MovementPackages.Named(logic, MovementPackages.ShortName(MovementAssets.SimulationLogicPackage));
        StructSchema full = schemas.Of(LogicClass);
        int last = full.Members.Select((member, index) => (member, index)).FirstOrDefault(entry => entry.member?.Name == PossibleInteractions, (null, -1)).index;
        if (last < 0)
        {
            throw new InvalidDataException($"{LogicClass} has no {PossibleInteractions} member");
        }

        StructSchema prefix = new(full.Name, [.. full.Members.Select((member, index) => index <= last ? member : null)], full.Super);
        PropertyBag values = PropertyReader.ReadPrefix(logic, CookedPackage.StartOf(root), prefix, out _);
        object[] listed = values.Contains(PossibleInteractions) ? values.Get<PropertyBag>(PossibleInteractions).Get<object[]>(AllContainers, []) : [];
        return listed.Length == 0
            ? throw new InvalidDataException($"{logic.Name}: the supported interaction list is empty")
            : [.. listed.Select(entry => Container(packages, schemas, logic, (ObjectReference)entry))];
    }

    private static InteractNodeContainer Container(PackageCache packages, ScriptTypeSchemas schemas, CookedPackage logic, ObjectReference reference)
    {
        ExportRef container = packages.Reference(logic, reference.Value) ?? throw new InvalidDataException($"{logic.Name}: a supported container names nothing");
        PropertyBag values = PropertyReader.ReadExport(container.Package, container.Export, schemas.Of(ContainerClass), MovementPackages.Trailer);
        byte alignment = values.Contains(AlignmentType) ? values.Get<byte>(AlignmentType) : (byte)InteractionAnimationContainerDefaults.AttachmentAlignmentType;
        if (!Enum.IsDefined((InteractionAlignment)alignment))
        {
            throw new InvalidDataException($"{container.Path}: alignment {alignment} is unknown");
        }

        return new InteractNodeContainer(container.Path, (InteractionAlignment)alignment,
            [.. values.Get<object[]>(Animations, []).Cast<PropertyBag>().Select(animation => Animation(packages, container, animation))]);
    }

    private static InteractNodeAnimation Animation(PackageCache packages, ExportRef container, PropertyBag animation)
    {
        byte type = animation.Get(AnimationType, (byte)InteractionAnimationType.Attachment);
        if (!Enum.IsDefined((InteractionAnimationType)type))
        {
            throw new InvalidDataException($"{container.Path}: animation type {type} is unknown");
        }

        InteractionValidation[] validations = [.. animation.Get<object[]>(Validations, []).Select(value => Validation(container, value))];
        float threshold = SingleRounding.ToSingle(animation.Get(TimeThreshold, 0.0));
        if (!animation.Contains(Sequence) || packages.Reference(container.Package, animation.Get<ObjectReference>(Sequence).Value) is not { } sequence)
        {
            return new InteractNodeAnimation((InteractionAnimationType)type, validations, threshold, "", null, null);
        }

        float? length;
        try
        {
            length = SingleRounding.ToSingle(RootTrackReader.PlayLength(MovementPackages.Bytes(sequence.Package, sequence.Export), MovementAssets.AnimationSampleRate, null, 0));
        }
        catch (InvalidDataException)
        {
            length = null;
        }

        float? exit = BranchWindowReader.Read(sequence.Package, sequence.Export, MovementAssets.BranchTagExportPrefix, MovementAssets.BranchTagStateIndex)
            .Where(window => window.State == ExitState).Select(window => (float?)window.Start).FirstOrDefault();
        return new InteractNodeAnimation((InteractionAnimationType)type, validations, threshold, sequence.Export.Name, length, exit);
    }

    // A validation as the property block stores it: the enum entry's qualified name.
    private static InteractionValidation Validation(ExportRef container, object value) =>
        value is string name && name.StartsWith(ValidationEnum, StringComparison.Ordinal)
        && Enum.TryParse(name[ValidationEnum.Length..], out InteractionValidation validation) && Enum.IsDefined(validation)
            ? validation
            : throw new InvalidDataException($"{container.Path}: validation {value} is unknown");
}
