using System.Text.Json;
using Ares.Common.Game.Content;
using Ares.Common.GameData;
using Ares.Common.Testing;
using Ares.Host.Services.Inventory;
using Ares.Structs.Backend;
using Ares.Structs.Backend.Progression;
using Ares.Structs.Game;
using Ares.Structs.Game.Inventory;

namespace Ares.Host.Tests;

/// <summary>
/// Tiny made-up game data and content that Host runs on, for tests that need no real items: the synthetic game data
/// (<see cref="SyntheticGameData"/>) with every item <see cref="ItemTechnicalNames"/> names (stacks of up to 1000), loadout frames of seven
/// branches and the augment structures, and content files written to a folder (so they load as operator overrides) with
/// a two-tier stash, the standard frame, one recycling yield, one offer, one quality level, loot settings that spawn and
/// fill nothing, and a cosmetic seed owning the synthetic cosmetic parts. Values are invented.
/// </summary>
internal static class SyntheticHost
{
    private static readonly string[] s_seedOwned = ["DA_OI_Synthetic_Part", "DA_OI_Synthetic_CompanionPart"];

    /// <summary>Asset id of the synthetic stash slot; the tiers, content slot and frame slot follow.</summary>
    private const long StashSlot = 4_000_001;

    internal const long FirstTier = 4_000_002;

    private const long SecondTier = 4_000_003;

    /// <summary>Asset id of the synthetic Bonus stash slot; its two tiers follow.</summary>
    private const long BonusSlot = 4_000_005;

    private const long FirstBonusTier = 4_000_006;

    private const long SecondBonusTier = 4_000_007;

    private const long FrameSlot = 4_000_010;

    /// <summary>Coin price of the synthetic stash upgrade.</summary>
    internal const long UpgradeCoins = 100;

    /// <summary>Asset id of the synthetic offer.</summary>
    internal const long OfferId = 5_000_001;

    private const int BranchCount = 7;

    private static readonly Lazy<GameDataSet> s_data = new(BuildData, LazyThreadSafetyMode.ExecutionAndPublication);

    private static readonly double[] s_waspCenterOfMass = [0, 0, 0];

    private static readonly double[] s_waspInertia = [190800, 222700, 357600];

    private static readonly double[][] s_waspThrusters = [[20, -30, 0], [20, 30, 0], [-40, -30, 0], [-40, 30, 0]];

    // The rings and heights of the points an engaged ARC looks from.
    private static readonly double[] s_vantageRadii = [400, 700, 1100, 1600, 2200];
    private static readonly double[] s_vantageHeights = [150, 300, 550, 900];

    private static readonly string[] s_waspThrusterBones = ["Thruster_L_01", "Thruster_R_01", "Thruster_L_02", "Thruster_R_02"];

    /// <summary>The synthetic game data.</summary>
    internal static GameDataSet Data => s_data.Value;

    /// <summary>Writes the synthetic content files to <paramref name="directory"/> (created when missing) and loads them.</summary>
    internal static AresContent Content(string directory)
    {
        Directory.CreateDirectory(directory);
        GameDataSet data = Data;
        long[] items = [.. data.Items.All.Select(item => item.AssetId)];
        long coins = data.Names.Coins.AssetId;
        long standard = data.Names.StandardLoadoutFrame.AssetId;
        long[] branches = [.. Branches(standard)];
        const long ContentSlot = 4_000_004;
        Write(directory, AresContent.StashFile, new
        {
            stashSlot = StashSlot,
            firstContainer = FirstTier,
            bonusStashSlot = BonusSlot,
            firstBonusContainer = FirstBonusTier,
            definitions = new[]
            {
                Structure(BonusSlot, new SingleItemSlot([FirstBonusTier, SecondBonusTier], true, FirstBonusTier)),
                Structure(FirstBonusTier, new ItemSlotArray(ContentSlot, 0)) with
                {
                    Upgrade = new ItemUpgradeDescription(SecondBonusTier, new OfferCostPackage([]),
                        new ItemScrapValueOfferCost([Asset(ItemTechnicalNames.MetalParts)], [], 1000), new ItemUpgradeRequirements([], [])),
                },
                Structure(SecondBonusTier, new ItemSlotArray(ContentSlot, 2)),
                Structure(StashSlot, new SingleItemSlot([FirstTier, SecondTier], true, FirstTier)),
                Structure(FirstTier, new ItemSlotArray(ContentSlot, 4)) with
                {
                    Upgrade = new ItemUpgradeDescription(SecondTier, new OfferCostPackage([new OfferCostItem(coins, UpgradeCoins, 1.0)]),
                        new ItemAmountsOfferCost([new ItemAssetAmount(coins, UpgradeCoins)]), new ItemUpgradeRequirements([], [])),
                },
                Structure(SecondTier, new ItemSlotArray(ContentSlot, 6)),
                Structure(ContentSlot, new SingleItemSlot(items, false, 0)),
            },
        });
        Write(directory, AresContent.LoadoutFile, new
        {
            frameSlot = FrameSlot,
            standardFrame = standard,
            branches = new
            {
                backpack = branches[0],
                quickUse = branches[1],
                safePockets = branches[2],
                mainWeapon = branches[3],
                secondaryWeapon = branches[4],
                shield = branches[5],
                melee = branches[6],
            },
            definitions = (ItemDescription[])
            [
                Structure(FrameSlot, new SingleItemSlot([standard, .. data.Menu.Augments.FrameAssetIds.Values], true, standard)),
                .. Frame(standard, items).Select(row => row.Description),
            ],
        });
        Write(directory, AresContent.RecyclingFile, new[]
        {
            new { gameAssetId = Asset(ItemTechnicalNames.RubberDuck), outputs = new[] { new ItemAssetAmount(Asset(ItemTechnicalNames.MetalParts), 2) } },
        });
        Write(directory, AresContent.TraderOffersFile, new[]
        {
            new OfferDescription(OfferId, "NPC", "Metal Parts", "", 6_000_001, 0, true, [],
                new OfferCostPackage([new OfferCostItem(coins, 10, 1.0)]), new ItemAmountsOfferCost([new ItemAssetAmount(coins, 10)]),
                new OfferRewardPackage([new OfferRewardedItem(Asset(ItemTechnicalNames.MetalParts), 1, 1.0, [], "", 0, false)]),
                1, OfferDescription.NoDate, OfferDescription.NoDate, new OfferLimit(0, 0)),
        });
        Write(directory, AresContent.EnvoyOffersFile, new { weeks = Array.Empty<EnvoyWeek>() });
        Write(directory, AresContent.QualityLevelsFile, new Dictionary<string, long> { [ItemTechnicalNames.RubberDuck] = 1 });
        Write(directory, AresContent.LootSpawnFile, new
        {
            chances = new Dictionary<string, double>(),
            areaMultipliers = new Dictionary<string, double>(),
            groupCaps = true,
            maxPerGroup = 2,
            limiters = true,
            limiterDefaults = new { shape = "Sphere", radius = 1000, unlimited = true, limit = 0 },
            spawnerClasses = Array.Empty<string>(),
            spawnerCount = 1,
            looseChances = new Dictionary<string, double>(),
        });
        Write(directory, AresContent.LootContentsFile, new
        {
            excludedDropTags = Array.Empty<string>(),
            tiers = new[] { new { name = "Other", weight = 1 } },
            firstStackTier = (string?)null,
            targetStacks = new[] { new { target = 1, weight = 1 } },
            tablePools = Array.Empty<object>(),
            extraStack = new { chance = 0, entries = Array.Empty<object>() },
            typePools = Array.Empty<object>(),
            profiles = Array.Empty<object>(),
            looseItems = new { tables = Array.Empty<string>(), amount = new { min = 1, max = 1 }, pools = Array.Empty<object>() },
        });
        Write(directory, AresContent.LootRulesFile, new { rules = Array.Empty<object>() });
        Write(directory, AresContent.ArcSpawnersFile, new { maps = new Dictionary<string, object[]>() });
        Write(directory, AresContent.ArcMovementFile, new Dictionary<string, object>
        {
            ["wasp"] = new
            {
                cruiseSpeed = 320,
                acceleration = 300,
                deceleration = 200,
                velocityBlend = 0.3,
                turnRate = 1.2,
                pitchPerSpeed = 5.3,
                bankPerTurnRate = 0.2,
                maxBank = 12,
                hoverHeight = 200,
                bodyRadius = 60,
                homePointSpacing = 1.4,
                minHomePointSpacing = 1000,
                replanSeconds = 10,
                probeDistance = 4000,
                probeAngles = new[] { -50, -25, 0, 25 },
                wanderShare = 0.3,
                minDwellSeconds = 1,
                maxDwellSeconds = 10,
                turnBackChance = 0.25,
                arriveDistance = 150,
                physics = new
                {
                    mass = 123.3,
                    centerOfMass = s_waspCenterOfMass,
                    inertia = s_waspInertia,
                    linearDamping = 1,
                    angularDamping = 4,
                    thrusters = s_waspThrusters,
                    speeds = new
                    {
                        verySlow = HoverSpeed(16, 2, 160),
                        slow = HoverSpeed(20, 2.5, 400),
                        normal = HoverSpeed(25, 3, 1000),
                        fast = HoverSpeed(25, 3.5, 2500),
                        veryFast = HoverSpeed(35, 4, 3500),
                    },
                    recoverySpeed = "normal",
                    recoveryPush = true,
                    hitMultipliers = new { verySmall = 6.4, small = 4.5, medium = 3.2, heavy = 2.25, veryHeavy = 1.6 },
                    calmSeconds = 8,
                    settledSpin = 20,
                    settledTilt = 5,
                    tiltResponse = 6,
                    tiltRateResponse = 4,
                    yawRateResponse = 5,
                    minLiftShare = 0.5,
                    thrusterResponse = 4,
                    minLookAhead = 200,
                    thrusterBones = s_waspThrusterBones,
                    maxThrusterForce = 120000,
                    downforceFactorAllow = 0.5,
                    destroyedThrusterUnstableFactor = 0.3,
                    omniDirectional = false,
                    brokenThrusterSpeedMultipliers = new[] { HoverSpeed(1, 1, 1), HoverSpeed(1, 1, 0) },
                    keptThrustShare = 0.6,
                },
                pathing = new
                {
                    heuristicWeight = 1.2,
                    clearanceCost = 1.5,
                    clearance = 40,
                    maxExpansions = 20000,
                    expansionsPerStep = 500,
                    cornerSeconds = 1.25,
                    detourMargin = 400,
                    lookAhead = 3000,
                    avoidBlockers = true,
                    blockerMargin = 40,
                    blockerCost = 10,
                },
                engagement = new
                {
                    noticeSeconds = 1,
                    acceleration = 800,
                    jerk = 3000,
                    arrivalResponse = 1.2,
                    hoverSpeed = "normal",
                    transitHoverSpeed = "fast",
                    transitSpeed = 1000,
                    transitDistance = 2500,
                    standOffDistance = 1500,
                    standOffSpread = 150,
                    minHeight = 200,
                    maxHeight = 1000,
                    probeAngles = new[] { 0, 15, -15 },
                    repositionSeconds = 0.5,
                    repositionSpeed = 350,
                    minStrafeSpeed = 10,
                    maxStrafeSpeed = 200,
                    strafeSeconds = 3,
                    dashDistance = 500,
                    minDashSpeed = 600,
                    maxDashSpeed = 1270,
                    maxClimbSpeed = 460,
                    maxYawRate = 45,
                    yawAcceleration = 120,
                    yawRateResponse = 20,
                    clearance = 50,
                    reactionSeconds = 0.3,
                    lookAroundSeconds = 4,
                    lookAroundAngle = 60,
                    vantageRadii = s_vantageRadii,
                    vantageHeights = s_vantageHeights,
                    vantageBearings = 24,
                    vantageChecksPerStep = 12,
                    vantageTravelWeight = 0.15,
                    vantageHeightWeight = 0.1,
                    vantageTurnWeight = 0.1,
                    stimulusLookSeconds = 1.5,
                    searchRadius = 1500,
                    searchProbes = 16,
                    searchSightRange = 3000,
                    searchDwellSeconds = 2,
                    pursuitLeadSeconds = 1.5,
                    leashDistance = 12000,
                    returnDistance = 300,
                    sightClearness = 0.8,
                },
            },
        });
        Write(directory, AresContent.BulletImpactsFile, new
        {
            @default = "verySmall",
            firearms = new Dictionary<string, string>(),
        });
        Write(directory, AresContent.CosmeticSeedFile, new
        {
            owned = s_seedOwned,
            look = new Dictionary<string, string> { ["DA_OI_Synthetic_Slot"] = "DA_OI_Synthetic_Part" },
        });
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.ArcDamageFile), Path.Combine(directory, AresContent.ArcDamageFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.VisibilityBlockersFile), Path.Combine(directory, AresContent.VisibilityBlockersFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.ArcAwarenessFile), Path.Combine(directory, AresContent.ArcAwarenessFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.ArcShootingFile), Path.Combine(directory, AresContent.ArcShootingFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.UnlockItemsFile), Path.Combine(directory, AresContent.UnlockItemsFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.PlayerDamageFile), Path.Combine(directory, AresContent.PlayerDamageFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.DownedFlareFile), Path.Combine(directory, AresContent.DownedFlareFile), overwrite: true);
        File.Copy(Path.Combine(ShippedContent.Directory, AresContent.ExperienceFile), Path.Combine(directory, AresContent.ExperienceFile), overwrite: true);
        return AresContent.Load(directory);
    }

    /// <summary>A catalogue of the synthetic game data and content, with the content's stash upgrade prices.</summary>
    internal static InventoryCatalog Catalog(string directory) => CatalogOf(Content(directory));

    /// <summary>A catalogue of the synthetic game data and <paramref name="content"/>, with the content's stash upgrade prices.</summary>
    internal static InventoryCatalog CatalogOf(AresContent content) => new(Data, content, StashUpgradePrices.Of(content.Stash));

    internal static long Asset(string technicalName) => Data.Items.ByTechnicalName[technicalName].AssetId;

    private static GameDataSet BuildData()
    {
        SyntheticGameData data = new();
        foreach (string name in ItemTechnicalNames.All)
        {
            _ = data.AddItem(name, item => item with { MaxStack = 1000 });
        }

        return data.With(content =>
        {
            LoadoutFrameDefinition[] frames =
            [
                .. content.LoadoutFrames.Select(frame => frame with { Containers = [.. Branches(frame.AssetId).Select((branch, type) => new LoadoutFrameContainer(type, branch))] }),
            ];
            long[] items = [.. content.UsableItems.Select(item => item.AssetId)];
            long[] augments = [.. content.Augments.Select(augment => augment.AssetId)];
            MenuItem[] structures = [.. content.MenuAugments.Where(row => !content.Augments.Any(augment => augment.TechnicalName == row.TechnicalName))];
            long slot = Named(GameNames.ItemStructures.AugmentSlot);
            long container = Named(GameNames.ItemStructures.AugmentContainer);
            long contentSlot = Named(GameNames.ItemStructures.AugmentContentSlot);
            return content with
            {
                LoadoutFrames = [.. frames],
                MenuAugments =
                [
                    .. content.MenuAugments.Where(row => content.Augments.Any(augment => augment.TechnicalName == row.TechnicalName)),
                    new MenuItem(GameNames.ItemStructures.AugmentSlot, Structure(slot, new SingleItemSlot([container], true, container))),
                    new MenuItem(GameNames.ItemStructures.AugmentContainer, Structure(container, new ItemSlotArray(contentSlot, 1))),
                    new MenuItem(GameNames.ItemStructures.AugmentContentSlot, Structure(contentSlot, new SingleItemSlot(augments, false, 0))),
                    .. content.Augments.SelectMany(augment => Frame(augment.FrameAssetId, items)),
                ],
            };

            long Named(string name) => structures.Single(row => row.TechnicalName == name).Description.GameAssetId;
        }).Build();
    }

    // The branch of each container type of a frame.
    private static IEnumerable<long> Branches(long frame) => Enumerable.Range(0, BranchCount).Select(type => (frame * 10) + type);

    // A frame, its branches, each branch's container and the container's content slot. Each container holds two items,
    // except the safe pockets, weapons and shield, which hold one.
    private static IEnumerable<MenuItem> Frame(long frame, long[] items)
    {
        long[] branches = [.. Branches(frame)];
        yield return new MenuItem($"Synthetic_Frame_{frame}", Structure(frame, new StructuralItemSlots(branches)));
        foreach ((long branch, int type) in branches.Select((branch, type) => (branch, type)))
        {
            long container = branch * 10;
            yield return new MenuItem($"Synthetic_Branch_{branch}", Structure(branch, new SingleItemSlot([container], true, container)));
            yield return new MenuItem($"Synthetic_Container_{container}", Structure(container, new ItemSlotArray(container + 1, type < 2 ? 2 : 1)));
            yield return new MenuItem($"Synthetic_Slot_{container + 1}", Structure(container + 1, new SingleItemSlot(items, false, 0)));
        }
    }

    private static ItemDescription Structure(long assetId, ItemSlotConfiguration slots) =>
        new(assetId, "InventoryStructure", 1, false, true, [], []) { SlotConfig = slots };

    // A hover movement speed as the ARC movement file names its fields.
    private static object HoverSpeed(double maxLean, double rotationSpeed, double additionalForce) => new { maxLean, rotationSpeed, additionalForce };

    private static void Write<T>(string directory, string file, T value) =>
        File.WriteAllText(Path.Combine(directory, file), JsonSerializer.Serialize(value, BackendJson.Options));
}
