using System.Collections.Immutable;

namespace Ares.Structs.Game.World;

/// <summary>
/// Verified cooked properties for an extracted <c>DA_InteractionQuest_*</c> asset under <c>/Game/Pioneer/Online/Quests/Release2_0/</c>
/// in batch 11.
/// </summary>
public sealed record OnlineQuestBatchElevenDefinition(
    string AssetName,
    string DataAssetPackage,
    string Name,
    bool? LimitInteractionToQuestHavers,
    string IdentifierTag,
    int AssetId);

/// <summary>
/// Verified online interaction quest definitions (batch 11) extracted from cooked Arc Raiders 2.3.0
/// (UE 5.7.4, CL1438640) assets. All twenty-five <c>DA_InteractionQuest_*</c> assets under <c>Release2_0/</c>
/// decoded with <c>schemaStatus: complete</c>; absent <c>bLimitInteractionToQuestHavers</c> on
/// <c>DA_InteractionQuest_Frigate_SpecialCargo_Loot</c> is preserved explicitly as <see langword="null"/>.
/// </summary>
public static class OnlineQuestsBatchElevenCatalog
{
    /// <summary><c>DA_InteractionQuest_Observatory1_2</c>.</summary>
    public static OnlineQuestBatchElevenDefinition Observatory12 { get; } = new(
        AssetName: "DA_InteractionQuest_Observatory1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Observatory1_2",
        Name: "Attached Surveyor Vault",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ObservatoryQuestline.1_2",
        AssetId: -12485265);

    /// <summary><c>DA_InteractionQuest_Observatory1_1</c>.</summary>
    public static OnlineQuestBatchElevenDefinition Observatory11 { get; } = new(
        AssetName: "DA_InteractionQuest_Observatory1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Observatory1_1",
        Name: "Attached Snitch Scanner",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.ObservatoryQuestline.1_1",
        AssetId: 1907609468);

    /// <summary><c>DA_InteractionQuest_NomadSideStory1_4</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadSideStory14 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadSideStory1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadSideStory1_4",
        Name: "Nomad Recording",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadRecordings.04",
        AssetId: 150931210);

    /// <summary><c>DA_InteractionQuest_NomadSideStory1_3</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadSideStory13 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadSideStory1_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadSideStory1_3",
        Name: "Nomad Recording",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadRecordings.03",
        AssetId: -1010983735);

    /// <summary><c>DA_InteractionQuest_NomadSideStory1_2</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadSideStory12 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadSideStory1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadSideStory1_2",
        Name: "Nomad Recording",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadRecordings.02",
        AssetId: 438788798);

    /// <summary><c>DA_InteractionQuest_NomadSideStory1_1</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadSideStory11 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadSideStory1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadSideStory1_1",
        Name: "Nomad Recording",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadRecordings.01",
        AssetId: -1097884586);

    /// <summary><c>DA_InteractionQuest_NomadQuestline3_optional</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadQuestline3Optional { get; } = new(
        AssetName: "DA_InteractionQuest_NomadQuestline3_optional",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadQuestline3_optional",
        Name: "Buried Cache",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadQuest.3_optional",
        AssetId: -790629496);

    /// <summary><c>DA_InteractionQuest_NomadQuestline3_3</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadQuestline33 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadQuestline3_3",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadQuestline3_3",
        Name: "Bilguun Stash",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadQuest.3_3",
        AssetId: 881772781);

    /// <summary><c>DA_InteractionQuest_NomadQuestline3_1</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadQuestline31 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadQuestline3_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadQuestline3_1",
        Name: "Trail Flag",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadQuest.3_1",
        AssetId: -195734347);

    /// <summary><c>DA_InteractionQuest_NomadQuestline1_2</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadQuestline12 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadQuestline1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadQuestline1_2",
        Name: "Cleanse Point",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadQuest.1_2",
        AssetId: 1872243874);

    /// <summary><c>DA_InteractionQuest_NomadQuestline1_1</c>.</summary>
    public static OnlineQuestBatchElevenDefinition NomadQuestline11 { get; } = new(
        AssetName: "DA_InteractionQuest_NomadQuestline1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_NomadQuestline1_1",
        Name: "Nomad Backpack",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.NomadQuest.1_1",
        AssetId: 265638770);

    /// <summary><c>DA_InteractionQuest_HomeToRoost_Key</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HomeToRoostKey { get; } = new(
        AssetName: "DA_InteractionQuest_HomeToRoost_Key",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HomeToRoost_Key",
        Name: "BG Secret Key Card",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.HomeToRoost.KeyCard",
        AssetId: 1411799401);

    /// <summary><c>DA_InteractionQuest_HomeToRoost_InspectSign</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HomeToRoostInspectSign { get; } = new(
        AssetName: "DA_InteractionQuest_HomeToRoost_InspectSign",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HomeToRoost_InspectSign",
        Name: "BG Find Secret Stash",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.HomeToRoost.InspectSign",
        AssetId: -924227674);

    /// <summary><c>DA_InteractionQuest_HomeToRoost1_4</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HomeToRoost14 { get; } = new(
        AssetName: "DA_InteractionQuest_HomeToRoost1_4",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HomeToRoost1_4",
        Name: "BG Transmit location",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.HomeToRoost.Interaction1_4",
        AssetId: 714478906);

    /// <summary><c>DA_InteractionQuest_HomeToRoost1_2</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HomeToRoost12 { get; } = new(
        AssetName: "DA_InteractionQuest_HomeToRoost1_2",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HomeToRoost1_2",
        Name: "BG Read records",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.HomeToRoost.Interaction1_2",
        AssetId: -350278265);

    /// <summary><c>DA_InteractionQuest_HomeToRoost1_1</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HomeToRoost11 { get; } = new(
        AssetName: "DA_InteractionQuest_HomeToRoost1_1",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HomeToRoost1_1",
        Name: "BG  Scan Android",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.BlueGate.HomeToRoost.Interaction1_1",
        AssetId: -318011125);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_StellaMontis_RepairGen</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerStellaMontisRepairGen { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_StellaMontis_RepairGen",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_StellaMontis_RepairGen",
        Name: "Stella Montis Repair",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.StellaMontis.RepairTheGenerator",
        AssetId: -1635839617);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_StellaMontis_Power_Failure</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerStellaMontisPowerFailure { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_StellaMontis_Power_Failure",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_StellaMontis_Power_Failure",
        Name: "Stella Montis Enable Power",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.StellaMontis.FailEnablePower",
        AssetId: 1184450929);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_StellaMontis_LootRepairItems</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerStellaMontisLootRepairItems { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_StellaMontis_LootRepairItems",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_StellaMontis_LootRepairItems",
        Name: "Stella Montis Repair items for objective",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.StellaMontis.SearchToolbag",
        AssetId: 717459559);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_StellaMontis_FrequencySignal</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerStellaMontisFrequencySignal { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_StellaMontis_FrequencySignal",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_StellaMontis_FrequencySignal",
        Name: "Stella Montis Frequency Signal",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.StellaMontisFrequencySignal",
        AssetId: -1829426366);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_StellaMontis_EnablePower</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerStellaMontisEnablePower { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_StellaMontis_EnablePower",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_StellaMontis_EnablePower",
        Name: "Stella Montis Enable Power",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.StellaMontis.EnablePower",
        AssetId: 335742219);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_Spaceport_MarkSphereLocation</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerSpaceportMarkSphereLocation { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_Spaceport_MarkSphereLocation",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_Spaceport_MarkSphereLocation",
        Name: "Spaceport Mark Sphere Location",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.Spaceport.MarkSphereLocation",
        AssetId: 495410294);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_BG_FrequencySignal</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerBGFrequencySignal { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_BG_FrequencySignal",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_BG_FrequencySignal",
        Name: "Blue Gate Frequency Signal",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.BlueGateFrequencySignal",
        AssetId: 258747908);

    /// <summary><c>DA_InteractionQuest_HiddenBunker_BG_AntennaBooster</c>.</summary>
    public static OnlineQuestBatchElevenDefinition HiddenBunkerBGAntennaBooster { get; } = new(
        AssetName: "DA_InteractionQuest_HiddenBunker_BG_AntennaBooster",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_HiddenBunker_BG_AntennaBooster",
        Name: "Blue Gate Antenna Booster",
        LimitInteractionToQuestHavers: true,
        IdentifierTag: "Online.Quest.Interact.HiddenBunker.Quest.BlueGateAntennaBooster",
        AssetId: 12327202);

    /// <summary><c>DA_InteractionQuest_Frigate_SpecialCargo_Loot</c>.</summary>
    public static OnlineQuestBatchElevenDefinition FrigateSpecialCargoLoot { get; } = new(
        AssetName: "DA_InteractionQuest_Frigate_SpecialCargo_Loot",
        DataAssetPackage: "/Game/Pioneer/Online/Quests/Release2_0/DA_InteractionQuest_Frigate_SpecialCargo_Loot",
        Name: "Frigate Special Cargo",
        LimitInteractionToQuestHavers: null,
        IdentifierTag: "Online.Quest.Interact.Frigate.Interaction.SpecialCargo",
        AssetId: 1107336078);

    /// <summary>All twenty-five extracted <c>DA_InteractionQuest_*</c> definitions in batch 11.</summary>
    public static ImmutableArray<OnlineQuestBatchElevenDefinition> All { get; } = [
        Observatory12,
        Observatory11,
        NomadSideStory14,
        NomadSideStory13,
        NomadSideStory12,
        NomadSideStory11,
        NomadQuestline3Optional,
        NomadQuestline33,
        NomadQuestline31,
        NomadQuestline12,
        NomadQuestline11,
        HomeToRoostKey,
        HomeToRoostInspectSign,
        HomeToRoost14,
        HomeToRoost12,
        HomeToRoost11,
        HiddenBunkerStellaMontisRepairGen,
        HiddenBunkerStellaMontisPowerFailure,
        HiddenBunkerStellaMontisLootRepairItems,
        HiddenBunkerStellaMontisFrequencySignal,
        HiddenBunkerStellaMontisEnablePower,
        HiddenBunkerSpaceportMarkSphereLocation,
        HiddenBunkerBGFrequencySignal,
        HiddenBunkerBGAntennaBooster,
        FrigateSpecialCargoLoot,
    ];
}
