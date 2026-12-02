using Ares.Common.GameData;
using Ares.Structs.Net.Replication;

namespace Ares.Raid.World.Actors;

/// <summary>
/// The projectile classes the ARCs' weapons fire, exported by name so that bullet and impact effects can name them. A
/// class the world already exports keeps its id.
/// </summary>
public sealed class ArcProjectiles
{
    // Static ids of the projectile classes and their packages: clear of the other static ranges.
    private const ulong FirstExportGuid = 0x3D0001;

    private readonly Dictionary<string, ulong> _classes = new(StringComparer.Ordinal);

    /// <summary>Exports the projectile classes of the ARC weapons.</summary>
    /// <param name="weapons">The ARC weapons.</param>
    /// <param name="imports">The world's static exports.</param>
    public ArcProjectiles(ArcWeapons weapons, WorldImports imports)
    {
        ArgumentNullException.ThrowIfNull(weapons);
        ArgumentNullException.ThrowIfNull(imports);
        Dictionary<ulong, ObjectExport> records = [];
        ulong next = FirstExportGuid;
        IEnumerable<string> paths = weapons.All.SelectMany(set => set.Weapons).Select(weapon => weapon.Ability.ProjectileClass).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal);
        foreach (string path in paths)
        {
            if (imports.Classes.TryGetValue(path, out ulong exported))
            {
                ObjectExport record = imports.Exports.Records[exported];
                records[record.Guid] = record;
                records[record.Outer] = imports.Exports.Records[record.Outer];
                _classes[path] = exported;
                continue;
            }

            int dot = path.LastIndexOf('.');
            StaticObjectExport package = new(next, 0, path[..dot], 0, false);
            StaticObjectExport projectile = new(next + 2, package.Guid, path[(dot + 1)..], 0, false);
            next += 4;
            records[package.Guid] = package;
            records[projectile.Guid] = projectile;
            _classes[path] = projectile.Guid;
        }

        Exports = new ObjectExports(records.Values);
    }

    /// <summary>The export records of the classes and their packages.</summary>
    public ObjectExports Exports { get; }

    /// <summary>The ids of the classes, to export with <see cref="Exports"/>.</summary>
    public IReadOnlyList<ulong> Classes => [.. _classes.Values.Order()];

    /// <summary>The id of a projectile class.</summary>
    /// <param name="path">The class path (<see cref="ArcProjectileAbility.ProjectileClass"/>).</param>
    /// <returns>Its id.</returns>
    public ulong Class(string path) => _classes[path];
}
