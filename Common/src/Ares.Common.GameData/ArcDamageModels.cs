using System.Collections.Immutable;
using Ares.Structs.Game.Enemies;

namespace Ares.Common.GameData;

/// <summary>The damage models of the ARC classes, checked for consistency: part ids, parents, groups and thresholds.</summary>
public sealed class ArcDamageModels
{
    internal ArcDamageModels(GameDataContent content)
    {
        All = content.ArcDamageModels;
        foreach (ArcDamageModel model in All)
        {
            Check(model);
        }

        ByClass = GameDataIndex.Unique(All.Select(model => (model.ArcClass, model)), "ARC damage model of class", StringComparer.Ordinal);
    }

    /// <summary>Every model, ordered by ARC class path.</summary>
    public ImmutableArray<ArcDamageModel> All { get; }

    /// <summary>The models by ARC class path (<see cref="ArcDamageModel.ArcClass"/>).</summary>
    public IReadOnlyDictionary<string, ArcDamageModel> ByClass { get; }

    private static void Check(ArcDamageModel model)
    {
        string where = $"The ARC damage model of {model.ArcClass}";
        int parts = model.Parts.Count;
        if (parts == 0 || model.FramePartId < 0 || model.FramePartId >= parts)
        {
            throw Invalid($"{where} has no parts or a frame part outside them");
        }

        for (int id = 0; id < parts; id++)
        {
            ArcDamagePart part = model.Parts[id];
            if (part.PartId != id || part.ParentPartId < -1 || part.ParentPartId >= parts || part.ParentPartId == id
                || !double.IsFinite(part.MaxHealth) || part.MaxHealth < 0)
            {
                throw Invalid($"{where}: part {part.Bone} needs part id {id}, a parent among the parts and a finite health of zero or more");
            }
        }

        if (model.HealthGroups.Count == 0 || model.HealthGroups[0].ParentGroupId != -1)
        {
            throw Invalid($"{where} needs a base group (group 0, without a parent)");
        }

        for (int id = 0; id < model.HealthGroups.Count; id++)
        {
            ArcHealthGroup group = model.HealthGroups[id];
            if ((id > 0 && (group.ParentGroupId < 0 || group.ParentGroupId >= model.HealthGroups.Count || group.ParentGroupId == id))
                || group.PartIds.Any(part => part < 0 || part >= parts) || !double.IsFinite(group.DestructionMaxLevel) || !(group.DestructionDamage >= 0 && double.IsFinite(group.DestructionDamage)))
            {
                throw Invalid($"{where}: health group {id} needs a parent group, parts among the parts, a finite destruction level and a finite damage of zero or more");
            }
        }

        if (model.Collisions.Zip(model.Collisions.Skip(1)).Any(pair => pair.First.Threshold >= pair.Second.Threshold)
            || model.Collisions.Any(collision => !double.IsFinite(collision.Threshold)))
        {
            throw Invalid($"{where}: collision thresholds must be finite and increasing");
        }
    }

    private static GameDataException Invalid(string problem) => new($"{problem}. Run the ARES-GameDataExtract of this ARES version again.");
}
