using Ares.Common.GameData;
using Ares.Structs.Game.Enemies;

namespace Ares.GameDataExtract.Enemies.Abilities;

/// <summary>Reads the weapons of one kind of ability; <see cref="ArcWeaponReader"/> lists the kinds.</summary>
internal interface IArcAbilityReader
{
    /// <summary>Whether the ability of <paramref name="capability"/> is of this kind.</summary>
    bool Reads(ArcCapability capability);

    /// <summary>The weapon <paramref name="capability"/> is, on an ARC with damage model <paramref name="model"/>.</summary>
    /// <exception cref="UnsupportedCapabilityException">The capability is well-formed, but a weapon cannot hold what it does.</exception>
    /// <exception cref="InvalidDataException">The capability's data is malformed.</exception>
    ArcWeapon Read(ArcCapability capability, ArcDamageModel model);
}

/// <summary>A well-formed capability is one the weapon readers do not support; the message is the reason alone.</summary>
internal sealed class UnsupportedCapabilityException(string message) : Exception(message);
