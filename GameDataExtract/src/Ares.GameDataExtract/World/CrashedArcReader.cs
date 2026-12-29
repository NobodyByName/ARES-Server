using System.Collections.Immutable;
using Ares.GameDataExtract.Characters;
using Ares.GameDataExtract.Components;
using Ares.GameDataExtract.Items;
using Ares.GameDataExtract.Packages;
using Ares.Structs.Game.Characters;
using Ares.Structs.Game.Physics;
using Ares.Structs.Game.World;

namespace Ares.GameDataExtract.World;

/// <summary>Reads the kinds of ARCs that lie crashed on the maps (<see cref="CrashedArc"/>) from their Blueprints.</summary>
/// <param name="sources">The packages and script layouts.</param>
internal sealed class CrashedArcReader(MapRuleSources sources)
{
    private readonly HuskModelReader _models = new(sources, new ComponentReader(sources.Packages).Scenes);

    /// <summary>The kinds, in the order of <see cref="CrashedArcClasses.Blueprints"/>.</summary>
    /// <param name="items">The sources for the stun effect.</param>
    /// <exception cref="InvalidDataException">A Blueprint does not decode as expected.</exception>
    public ImmutableArray<CrashedArc> Read(ItemSources items)
    {
        const string Effect = "/Game/Pioneer/Items/_GENERATED_/ExplosionThrowable/StunGrenade/GE_StunGrenade_Stun_Players";
        GameplayEffectDefinition stun = new GameplayEffectReader(items).Read(sources.Export(Effect, ".GE_StunGrenade_Stun_Players_C"));
        return [.. CrashedArcClasses.Blueprints.Select(Kind)];

        CrashedArc Kind(string path)
        {
            CookedPackage package = sources.Load(path);
            CrashedArc wreck = Read(package);
            return HuskClasses.IsStunning(wreck.Husk.Class) ? wreck with { Shock = Discharge(package) } : wreck;
        }

        HuskShock Discharge(CookedPackage package)
        {
            ZenExport graph = package.Exports.Single(export => export.Name.StartsWith("ExecuteUbergraph_", StringComparison.Ordinal));
            List<float> delays = [];
            List<(double Radius, ForceMagnitude Force)> pushes = [];
            int end = CookedPackage.EndOf(graph);
            for (int at = CookedPackage.StartOf(graph); at + 11 < end; at++)
            {
                byte opcode = package.ReadByte(at);
                // EX_LocalVirtualFunction followed by an FName (index + number) for RadialPlayerKnockback.
                if (opcode == 0x45)
                {
                    uint nameIndex = package.ReadUInt32(at + 1);
                    uint nameNumber = package.ReadUInt32(at + 5);
                    if (nameNumber == 0 && nameIndex < package.Header.Names.Count
                        && package.Header.Names[(int)nameIndex].Equals("RadialPlayerKnockback", StringComparison.Ordinal))
                    {
                        // The location expression is followed by the radius (double/float), force byte, 0 byte, false, no object, self, self, end of arguments.
                        int limit = Math.Min(end, at + 64);
                        for (int i = at + 9; i + 10 < limit; i++)
                        {
                            byte kind = package.ReadByte(i);
                            if (kind is not (0x1E or 0x37))
                            {
                                continue;
                            }

                            bool single = kind == 0x1E;
                            int force = i + 1 + (single ? sizeof(float) : sizeof(double));
                            if (force + 9 > end || package.ReadByte(force) is not (0x24 or 0x2C)
                                || !package.Data.AsSpan(force + 2, 7).SequenceEqual((ReadOnlySpan<byte>)[0x24, 0x00, 0x28, 0x2A, 0x17, 0x17, 0x16]))
                            {
                                continue;
                            }

                            pushes.Add((single ? package.ReadSingle(i + 1) : package.ReadDouble(i + 1), (ForceMagnitude)package.ReadByte(force + 1)));
                            break;
                        }
                    }

                    continue;
                }

                // EX_CallMath or EX_FinalFunction followed by a package index for Delay.
                if (opcode is not (0x68 or 0x1C))
                {
                    continue;
                }

                int reference = package.ReadInt32(at + 1);
                if (!package.IsImportReference(reference))
                {
                    continue;
                }

                PackageObjectIndex import = package.Header.Imports[-reference - 1];
                string? function = import.Kind == PackageObjectKind.ScriptImport ? sources.Packages.ScriptPath(import) : null;
                if (function?.EndsWith(":Delay", StringComparison.Ordinal) == true && package.ReadByte(at + 5) == 0x17 && package.ReadByte(at + 6) == 0x1E)
                {
                    delays.Add(package.ReadSingle(at + 7));
                }
            }

            // In both graphs the third and fifth delays serve other actions.
            if (delays.Count != 5 || pushes.Count != 1 || !(delays[0] < delays[1] && delays[1] < delays[3]))
            {
                throw new InvalidDataException($"{package.Name}: unexpected discharge sequence ({delays.Count} delays, {pushes.Count} pushes)");
            }

            return new HuskShock(delays[0], delays[1], delays[3], pushes[0].Radius, pushes[0].Force, stun);
        }
    }

    /// <summary>The kind a Blueprint is.</summary>
    /// <param name="blueprint">The Blueprint's package.</param>
    /// <param name="breach">Where its hatch is breached, or null for where its interaction is. A wreck that is searched right away has none.</param>
    /// <exception cref="InvalidDataException">The Blueprint does not decode as expected.</exception>
    public CrashedArc Read(CookedPackage blueprint, HuskPlace? breach = null)
    {
        HuskModel model = _models.Read(blueprint);
        ImmutableArray<HuskPlace> searches = [.. model.Containers.Select(container => Place(container.Container.Interaction))];

        // An alarm is what a breach sets off, so a wreck without a breach has none, whatever components its Blueprint has.
        return model.Breach is null
            ? new CrashedArc(model, null, searches)
            : new CrashedArc(model, breach ?? Place(HuskClasses.BreachInteraction), searches) { Alarm = ProbeAlarmReader.Read(sources, blueprint) };

        HuskPlace Place(string component) => _models.Place(BeaconContainerReader.Component(blueprint, component));
    }
}
