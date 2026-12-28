using System.Collections.Immutable;

namespace Ares.Structs.Game.Characters;

/// <summary>
/// Decoded hero character XP persistence asset (<c>DA_Persistence_*_CharacterXP</c>) extracted from <c>/Game/Pioneer/Characters/Heroes/</c>.
/// </summary>
public sealed record CharactersHeroesBatch1Entry(
    string Name,
    string HeroFolder,
    string DataAssetPackage,
    int SerialSize,
    string IdentifierTagName,
    int AssetId);

/// <summary>
/// Verified catalog of all 5 remaining <c>DA_*</c> packages extracted from <c>/Game/Pioneer/Characters/Heroes/</c> (batch 1).
/// Covers all 5 exports (5 <c>complete</c>, 0 errors). Zero guessed constants.
/// Remaining unextracted count in <c>/Game/Pioneer/Characters/Heroes/</c>: <c>0</c>.
/// </summary>
public static class CharactersHeroesBatch1Catalog
{
    public const int PackageCount = 5;
    public const int ExportCount = 5;
    public const int CompleteExportCount = 5;
    public const int ErrorExportCount = 0;
    public const int RemainingUnextractedCount = 0;

    public static ImmutableArray<CharactersHeroesBatch1Entry> CharacterXpAssets { get; } =
        ImmutableArray.Create<CharactersHeroesBatch1Entry>(
            new("DA_Persistence_Bilguun_CharacterXP", "Bilguun", "/Game/Pioneer/Characters/Heroes/Bilguun/DA_Persistence_Bilguun_CharacterXP", 24, "Online.Bucket.CharacterXP.Character009", 1111130253),
            new("DA_Persistence_Celeste_CharacterXP", "Celeste", "/Game/Pioneer/Characters/Heroes/Celeste/DA_Persistence_Celeste_CharacterXP", 24, "Online.Bucket.CharacterXP.Character006", -1911953327),
            new("DA_Persistence_Kalika_CharacterXP", "Kalika", "/Game/Pioneer/Characters/Heroes/Kalika/DA_Persistence_Kalika_CharacterXP", 24, "Online.Bucket.CharacterXP.Character004", 799551165),
            new("DA_Persistence_Lance_CharacterXP", "Lance", "/Game/Pioneer/Characters/Heroes/Lance/DA_Persistence_Lance_CharacterXP", 24, "Online.Bucket.CharacterXP.Character007", -702564018),
            new("DA_Persistence_Tian_CharacterXP", "Tian", "/Game/Pioneer/Characters/Heroes/Tian/DA_Persistence_Tian_CharacterXP", 24, "Online.Bucket.CharacterXP.Character001", 1365594489));
}
