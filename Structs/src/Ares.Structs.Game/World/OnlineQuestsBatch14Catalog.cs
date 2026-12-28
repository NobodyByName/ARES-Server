using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Cooked <c>DA_InteractionQuest_*</c> or <c>DA_QuestArea_*</c> entry from <c>next-batch-online-quests-14.json</c>.
/// Absent <c>Name</c> and <c>bLimitInteractionToQuestHavers</c> fields remain explicitly <see langword="null"/>.
/// </summary>
public sealed record OnlineQuestBatch14Definition(
    string Name,
    string DataAssetPath,
    string? DisplayName,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified catalog of all 25 cooked assets in <c>next-batch-online-quests-14.json</c>
/// (18 <c>DA_InteractionQuest_*</c>, 7 <c>DA_QuestArea_*</c>).
/// Absent fields on the 2 Frigate entries and all 7 quest areas are explicitly <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatch14Catalog
{
    /// <summary>All 18 interaction quest definitions in batch 14.</summary>
    public static ImmutableArray<OnlineQuestBatch14Definition> InteractionQuests { get; } =
    [
        new("DA_InteractionQuest_Frigate_SpecialCargo_Latch", "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Frigate_SpecialCargo_Latch", "Frigate Special Cargo Latch", null, "Online.Quest.Interact.Frigate.Interaction.SpecialCargoLatch", 1741645970),
        new("DA_InteractionQuest_Frigate_BreachableCore", "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Frigate_BreachableCore", "Frigate Breachable Core", null, "Online.Quest.Interact.Frigate.Interaction.BreachableCore", -344412526),
        new("DA_InteractionQuest_Encryptic1_3", "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Encryptic1_3", "Stella Security Footage", true, "Online.Quest.Interact.StellaMontis.Encryptic.Interaction3", -255912177),
        new("DA_InteractionQuest_Encryptic1_2", "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Encryptic1_2", "Stella Scan Final Android", true, "Online.Quest.Interact.StellaMontis.Encryptic.Interaction2", 223839397),
        new("DA_InteractionQuest_Encryptic1_1", "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Encryptic1_1", "Stella Scan Android", true, "Online.Quest.Interact.StellaMontis.Encryptic.Interaction1", 490749977),
        new("DA_InteractionQuest_ShoringUpDefenses1_4", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_ShoringUpDefenses1_4", "Shoring Up Defenses", true, "Online.Quest.Interact.RivenTides.ShoringUpDefenses.Interaction4", -2136345642),
        new("DA_InteractionQuest_ShoringUpDefenses1_3", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_ShoringUpDefenses1_3", "Shoring Up Defenses", true, "Online.Quest.Interact.RivenTides.ShoringUpDefenses.Interaction3", 1882053969),
        new("DA_InteractionQuest_ShoringUpDefenses1_2", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_ShoringUpDefenses1_2", "Shoring Up Defenses", true, "Online.Quest.Interact.RivenTides.ShoringUpDefenses.Interaction2", -889811250),
        new("DA_InteractionQuest_ShoringUpDefenses1_1", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_ShoringUpDefenses1_1", "Shoring Up Defenses", true, "Online.Quest.Interact.RivenTides.ShoringUpDefenses.Interaction1", 1981776177),
        new("DA_InteractionQuest_SafeHarbor1_3", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_SafeHarbor1_3", "Safe Harbor", true, "Online.Quest.Interact.RivenTides.SafeHarbor.Interaction3", 51507009),
        new("DA_InteractionQuest_SafeHarbor1_2", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_SafeHarbor1_2", "Safe Harbor", true, "Online.Quest.Interact.RivenTides.SafeHarbor.Interaction2", 1615869561),
        new("DA_InteractionQuest_SafeHarbor1_1", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_SafeHarbor1_1", "Safe Harbor", true, "Online.Quest.Interact.RivenTides.SafeHarbor.Interaction1", 1942269168),
        new("DA_InteractionQuest_RadioHorizon1_3", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_RadioHorizon1_3", "Radio Horizon", true, "Online.Quest.Interact.RivenTides.RadioHorizon.Interaction3", -361078240),
        new("DA_InteractionQuest_RadioHorizon1_2", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_RadioHorizon1_2", "Radio Horizon", true, "Online.Quest.Interact.RivenTides.RadioHorizon.Interaction2", 874985875),
        new("DA_InteractionQuest_RadioHorizon1_1", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_RadioHorizon1_1", "Radio Horizon", true, "Online.Quest.Interact.RivenTides.RadioHorizon.Interaction1", 971686484),
        new("DA_InteractionQuest_OceanWall1_2", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_OceanWall1_2", "Ocean Wall", true, "Online.Quest.Interact.RivenTides.OceanWall.Interaction2", -1248035817),
        new("DA_InteractionQuest_OceanWall1_1", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_OceanWall1_1", "Ocean Wall", true, "Online.Quest.Interact.RivenTides.OceanWall.Interaction1", 1104251299),
        new("DA_InteractionQuest_LineInTheSand1_4", "/Game/Pioneer/Online/Quests/Release1_6/DA_InteractionQuest_LineInTheSand1_4", "Line in the Sand", true, "Online.Quest.Interact.BuriedCity.LineInTheSand.Interaction4", 131200869),
    ];

    /// <summary>All 7 quest area definitions in batch 14.</summary>
    public static ImmutableArray<OnlineQuestBatch14Definition> QuestAreas { get; } =
    [
        new("DA_QuestArea_RivenTides_POI", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_RivenTides_POI", null, null, "Online.Quest.Area.RivenTides", 135905756),
        new("DA_QuestArea_RT_POI_Wave_Breaker_Compound", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_RT_POI_Wave_Breaker_Compound", null, null, "Online.Quest.Area.RivenTides.WaveBreakerCompound", -584349084),
        new("DA_QuestArea_RT_POI_Seabed", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_RT_POI_Seabed", null, null, "Online.Quest.Area.RivenTides.Seabed", -2013169557),
        new("DA_QuestArea_RT_POI_SafeHarbor_SecretDigSpot", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_RT_POI_SafeHarbor_SecretDigSpot", null, null, "Online.Quest.Area.RivenTides.SafeHarbor.SecretDigSpot", 239481356),
        new("DA_QuestArea_BC_POI_ResistanceHQ", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_BC_POI_ResistanceHQ", null, null, "Online.Quest.Area.BuriedCity.LineInTheSand.ResistanceHQ", 1598387754),
        new("DA_QuestArea_BC_POI_MarketRuins", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_BC_POI_MarketRuins", null, null, "Online.Quest.Area.BuriedCity.LineInTheSand.MarketRuins", -1341238710),
        new("DA_QuestArea_BC_POI_DerailedTrain", "/Game/Pioneer/Online/Quests/Release1_6/DA_QuestArea_BC_POI_DerailedTrain", null, null, "Online.Quest.Area.BuriedCity.LineInTheSand.DerailedTrain", 2071132591),
    ];
}
