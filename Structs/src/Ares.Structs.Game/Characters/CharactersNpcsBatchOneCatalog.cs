namespace Ares.Structs.Game.Characters;

public sealed record NpcAnimationTagEntry(
    string TagName,
    IReadOnlyList<float> TransitionDurations);

public sealed record NpcVisimeEntry(
    string Description,
    IReadOnlyList<string> MatchingPhonemes,
    string CurveName,
    float CurveValue);

public sealed record CharactersNpcsTraderAnimationEntry(
    string FolderName,
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    string AnimationSetName,
    string? VisimeMappingPath,
    string? BaseIdleAnimationPath,
    IReadOnlyList<float> IdleVariationTransitionDurations,
    IReadOnlyList<float> EnterVariationTransitionDurations,
    IReadOnlyList<float> StillTalkingVariationTransitionDurations,
    IReadOnlyList<NpcAnimationTagEntry> TraderAnimations);

public sealed record CharactersNpcsVisimeMappingEntry(
    string AssetName,
    string PackagePath,
    string ExportPath,
    string ExportClass,
    int SerialSize,
    IReadOnlyList<NpcVisimeEntry> MappedVisimes);

public static class CharactersNpcsBatchOneCatalog
{
    public static CharactersNpcsVisimeMappingEntry VisimeMapping { get; } = new(
        "DA_Trader_VisimeMapping",
        "/Game/Pioneer/Characters/NPCs/DA_Trader_VisimeMapping",
        "/Game/Pioneer/Characters/NPCs/DA_Trader_VisimeMapping.DA_Trader_VisimeMapping",
        "ScriptImport:acd74307d40f42c",
        629,
        new NpcVisimeEntry[]
        {
            new("WideOpen", new[] { "EPhoneme::AA", "EPhoneme::AE", "EPhoneme::AH", "EPhoneme::AW", "EPhoneme::AY", "EPhoneme::EY" }, "WideOpen", 0.4f),
            new("NarrowOpen", new[] { "EPhoneme::AO", "EPhoneme::ER", "EPhoneme::OW", "EPhoneme::OY" }, "NarrowOpen", 0.4f),
            new("LipPucker", new[] { "EPhoneme::B", "EPhoneme::M", "EPhoneme::P" }, "LipPucker", 0.4f),
            new("WideClosed", new[] { "EPhoneme::CH", "EPhoneme::DH", "EPhoneme::D", "EPhoneme::EH", "EPhoneme::G", "EPhoneme::HH", "EPhoneme::IY", "EPhoneme::JH", "EPhoneme::N", "EPhoneme::NG", "EPhoneme::S", "EPhoneme::SH", "EPhoneme::T", "EPhoneme::TH", "EPhoneme::Y", "EPhoneme::Z", "EPhoneme::IH", "EPhoneme::L", "EPhoneme::R" }, "WideClosed", 0.3f),
            new("Closed", Array.Empty<string>(), "Closed", 0.2f),
            new("NarrowClosed", new[] { "EPhoneme::UH", "EPhoneme::UW", "EPhoneme::W", "EPhoneme::ZH", "EPhoneme::K" }, "NarrowClosed", 0.6f),
            new("LipBite", new[] { "EPhoneme::F", "EPhoneme::V" }, "LipBite", 0.5f),
        });

    public static IReadOnlyList<CharactersNpcsTraderAnimationEntry> TraderAnimations { get; } = new CharactersNpcsTraderAnimationEntry[]
    {
        new(
            "Apollo",
            "DA_TraderAnimation_Apollo",
            "/Game/Pioneer/Characters/NPCs/Apollo/DA_TraderAnimation_Apollo",
            "/Game/Pioneer/Characters/NPCs/Apollo/DA_TraderAnimation_Apollo.DA_TraderAnimation_Apollo",
            "ScriptImport:25acb189af84d407",
            305,
            "Apollo",
            null,
            null,
            Array.Empty<float>(),
            new[] { 0f, 0f, 0f },
            Array.Empty<float>(),
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.Greet", new[] { 0.5f }),
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 0.5f, 0.5f, 0.5f, 0.5f }),
                new("Animation.Frontend.Banter", new[] { 0.5f }),
                new("Animation.Frontend.SwitchTab", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 0.5f }),
                new("Animation.Frontend", new[] { 0.5f }),
            }),
        new(
            "Celeste",
            "DA_TraderAnimation_Celeste",
            "/Game/Pioneer/Characters/NPCs/Celeste/DA_TraderAnimation_Celeste",
            "/Game/Pioneer/Characters/NPCs/Celeste/DA_TraderAnimation_Celeste.DA_TraderAnimation_Celeste",
            "ScriptImport:25acb189af84d407",
            400,
            "Celeste",
            null,
            null,
            new[] { 1f, 1f, 1f },
            new[] { 1f, 0f, 0f },
            new[] { 0.5f, 0.5f },
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 0.6f, 0.6f, 0.6f }),
                new("Animation.Frontend.Banter", new[] { 1f, 1f, 1f }),
                new("Animation.Frontend.QuestAction.ExamineQuest", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 0.5f, 0.5f, 0.5f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 0.5f }),
                new("Animation.Frontend", new[] { 0.5f }),
            }),
        new(
            "Juanito",
            "DA_TraderAnimation_MysteriousTrader2_00",
            "/Game/Pioneer/Characters/NPCs/Juanito/DA_TraderAnimation_MysteriousTrader2_00",
            "/Game/Pioneer/Characters/NPCs/Juanito/DA_TraderAnimation_MysteriousTrader2_00.DA_TraderAnimation_MysteriousTrader2_00",
            "ScriptImport:25acb189af84d407",
            351,
            "MysteriousTrader",
            null,
            null,
            new[] { 1f, 1f },
            new[] { 0f, 0f, 0f },
            Array.Empty<float>(),
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.Greet.ToQuests", new[] { 1f }),
                new("Animation.Frontend.Greet", new[] { 1f }),
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 1f, 1f, 1f }),
                new("Animation.Frontend.Banter", new[] { 1f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 1f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 1f }),
                new("Animation.Frontend.QuestAction.ExamineQuest", new[] { 1f }),
                new("Animation.Frontend", new[] { 1f }),
            }),
        new(
            "Lance",
            "DA_TraderAnimation_Lance",
            "/Game/Pioneer/Characters/NPCs/Lance/DA_TraderAnimation_Lance",
            "/Game/Pioneer/Characters/NPCs/Lance/DA_TraderAnimation_Lance.DA_TraderAnimation_Lance",
            "ScriptImport:25acb189af84d407",
            226,
            "Lance",
            null,
            null,
            Array.Empty<float>(),
            new[] { 0f, 0f },
            Array.Empty<float>(),
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.Greet", new[] { 0.5f }),
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 0.5f }),
                new("Animation.Frontend.Banter", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 0.5f }),
                new("Animation.Frontend", new[] { 0.5f }),
            }),
        new(
            "Shani",
            "DA_TraderAnimation_Shani",
            "/Game/Pioneer/Characters/NPCs/Shani/DA_TraderAnimation_Shani",
            "/Game/Pioneer/Characters/NPCs/Shani/DA_TraderAnimation_Shani.DA_TraderAnimation_Shani",
            "ScriptImport:25acb189af84d407",
            275,
            "Shani",
            null,
            null,
            Array.Empty<float>(),
            new[] { 0f, 0f, 0f, 0f, 0f },
            Array.Empty<float>(),
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.Greet", new[] { 0.5f }),
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 0.5f, 0.5f, 0.5f }),
                new("Animation.Frontend.Banter", new[] { 1f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 0.5f }),
                new("Animation.Frontend", new[] { 0.5f }),
            }),
        new(
            "Tian",
            "DA_TraderAnimation_Tian",
            "/Game/Pioneer/Characters/NPCs/Tian/DA_TraderAnimation_Tian",
            "/Game/Pioneer/Characters/NPCs/Tian/DA_TraderAnimation_Tian.DA_TraderAnimation_Tian",
            "ScriptImport:25acb189af84d407",
            284,
            "Tian",
            null,
            null,
            new[] { 1f, 1f },
            new[] { 0f, 0f },
            Array.Empty<float>(),
            new NpcAnimationTagEntry[]
            {
                new("Animation.Frontend.Greet", new[] { 0.5f }),
                new("Animation.Frontend.TradeAction.BuyItem", new[] { 0.5f, 0.5f, 0.5f }),
                new("Animation.Frontend.Banter", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.AcceptQuest", new[] { 0.5f }),
                new("Animation.Frontend.QuestAction.CompleteQuest", new[] { 0.5f }),
                new("Animation.Frontend", new[] { 0.5f }),
            }),
    };
}
