# ARES-Server

Independent replacement servers for ARC Raiders: the backend a stock game client signs in to, and
the game-session server that runs its raids. Players connect with
[ARES-Launcher](https://github.com/NobodyByName/ARES-Launcher) (a separate repository) and their own, unmodified game.
Operators can view and edit the loot content with [ARES-Editor](https://github.com/NobodyByName/ARES-Editor), also a separate repository.

> **Unofficial project.** ARES is independent and is not affiliated with, endorsed by or sponsored
> by Embark Studios. ARC Raiders and all related names and trademarks belong to their respective
> owners. ARES works only with an installed, unmodified copy of the game.

## Help wanted: multiplayer testers

Everything so far has been tested by one person on one PC, so parties, two players in the same
raid and PvP have never been tried with a real second player. If you have ARC Raiders and can
spare an evening, I'd love to play a few test raids with you. Say hi in the
[Matrix room](https://matrix.to/#/#ares-arc-raiders-emulation-server:matrix.org). No setup
knowledge needed: I host, you install
[ARES-Launcher](https://github.com/NobodyByName/ARES-Launcher) and join.

## Components

| Component | Role |
| --- | --- |
| [Host](Host/) | ARES-Host: backend for sign-in, the main menu, parties and matchmaking; starts a Raid server for each raid. |
| [Raid](Raid/) | ARES-Raid: independent game-session server that runs the raid. |
| [Structs](Structs/) | Standalone library of decoded ARC Raiders structures, wire formats and protocol for community projects. |
| [Common](Common/) | Shared server logic used by Host and Raid, and the map file format. |
| [GameDataExtract](GameDataExtract/) | ARES-GameDataExtract: operator tool that extracts the [game data](#game-data) from an installed game. |

## Content progress

[![ARES content map: individual maps, ARC enemies, items and equipment, world objects, objectives, skills, traders, furniture and appearance](docs/content-map/overview.svg)](https://nobodybyname.github.io/ARES-Server/content-map/)

[Interactive map](https://nobodybyname.github.io/ARES-Server/content-map/) · [Browse categories](docs/content-map/README.md) · [Current server support](docs/content-map/support.md)

Each cell is one content piece: **green** = done, **blue** = partial, **orange** = not implemented,
**gray** = not assessed. Group sizes are balanced for readability; internal names and
availability still need review.

## Requirements

- .NET 10 SDK to build from source (version in `global.json`). No game installation is needed to build or test.
- An operator-managed MongoDB replica set for Host persistence and integration tests (tested with MongoDB 8.0).
- The client target for this trial is **ARC Raiders 2.6.0, Steam build 26619995**. Players connect with
  an unmodified game and [ARES-Launcher](https://github.com/NobodyByName/ARES-Launcher).
  Connection and raid compatibility still need a stock-client test.
- Operators must supply the game's [archive keys](#archive-keys). ARES includes no game keys or game files.
- For this trial, extract the [game data](#game-data) from the 2.6.0 install. Its files still carry data build
  26439197, the build Host and Raid check for.
- Developed and tested on Linux. Support for every ARC Raiders platform is a goal; Windows has not been tested yet.

## Archive keys

Operators must provide the supported build's pak and container keys in `archive-keys.txt` beside
`ares-host.conf`, or select another file with `archive-keys-file`. Host requires matching keys at
startup and supplies them to ARES-Launcher to read each player's own game files. Keep the key file
private and out of Git.

## Game data

Host and Raid need the game's data: the item catalogue, loot tables, movement tuning, each map's world tables
(loot sockets, loose item sockets, doors, ladders, ziplines, player starts, extraction points…) and its collision (ground, walls,
buildings and other solid objects). ARES does not include it: like the map extractors of other server emulators,
ARES-GameDataExtract reads it from the operator's own game installation and writes ARES's game data files. The files are derived
from the game: keep them on your own servers and never distribute them.

The manifest and collision header identify the source game build. Run the extractor at first setup
and whenever the required **data build** changes. For the 2.6.0 client trial, run it on the 2.6.0 install (see
[Requirements](#requirements)); an extract made by an earlier ARES version does not load.

**What it needs:**

- **Game folder:** an installed copy of the game, 2.6.0 for this trial (the folder holding `PioneerGame/`).
  It is only read, never changed.
- **Archive keys file:** the same `archive-keys.txt` Host uses (see [Archive keys](#archive-keys)).
- **TOC key file:** the key of the game's archive index (the `.utoc` files). Only ARES-GameDataExtract needs
  it; Host does not. Operators must provide the supported build's TOC key in its own file, for example
  `toc-key.txt`: the key as 64 hex digits, optionally prefixed with `0x`. Whitespace is ignored and
  `#` starts a comment. Keep the file private and out of Git, like the archive keys.

**Run it** from this repository (the .NET SDK is the only other requirement):

```sh
dotnet run --project GameDataExtract/src/Ares.GameDataExtract -- extract \
  --game "/path/to/Arc Raiders" \
  --keys /path/to/archive-keys.txt \
  --toc-key /path/to/toc-key.txt \
  --out /path/to/gamedata
```

| Option | Meaning |
| --- | --- |
| `--game <dir>` | Game folder, the one holding `PioneerGame/`. |
| `--keys <file>` | Archive keys file (pak and container keys), the same file as Host's `archive-keys-file`. |
| `--toc-key <file>` | TOC key file. |
| `--out <dir>` | Folder for the game data; created when missing; must not be inside the game folder. |
| `--help`, `--version` | Show the usage, or the ARES version and supported game build. |

All four options are required. The run takes up to a minute and about 2 GB of memory. It writes the global
tables at the top of the output folder (items, menu item tables, item values, loot container types and classes, loot
tables, movement tables; JSON, one file per table), each supported map's files under `maps/<map>/` (currently
`TheDam_02_P`: the collision `TheDam_02_P.collision`, about 115 MB, the air navigation octrees flying ARCs path through
`TheDam_02_P.airnav`, about 5 MB, the places where bushes and tree canopies block AI sight `TheDam_02_P.blockers`, about
1 MB, and its JSON world tables, about 7 MB), then
`manifest.json`, which records the game build, the ARES version and the SHA-256 of every file. Each file replaces an
earlier one only once it is complete. It prints what it wrote. Exit code 0 means success, 1 that the game's files
could not be read, and 2 invalid options or inputs: a missing folder or file, keys for another game build, or a TOC
key that does not decrypt the game's archive index. The keys are never printed.

**Point Host at it:** set `game-data-dir` in `ares-host.conf` to the output folder (relative paths are
relative to the configuration file) and restart Host. It is required: Host loads the game data when it
starts and refuses to start (exit code 2, with the reason on standard error) when the setting is empty,
the folder or its `manifest.json` is missing, it was extracted from another game build, a file is missing,
malformed or changed after extraction, or a game name ARES needs (an item, a map, a gameplay tag…) is missing.
Extract again after updating ARES too, with the ARES-GameDataExtract of the same version. Host passes the folder
to every Raid it starts, and each Raid loads it the same way when it starts, so raids started after a new extraction
use the new data.

**Servers without the game:** the server that runs Host and Raid does not need the game. Run
ARES-GameDataExtract on any machine with the supported game build installed, copy the output folder to the
server, for example `scp -r gamedata user@server:/srv/ares/`, and set `game-data-dir` there.

**Check it worked:** at startup the Host log shows `"game_data": "loaded"` with the folder, game build,
item count and maps. When Host starts a raid, the Host log shows the Raid's same event and
`"map_collision": "loaded"` with its placement and height-field counts. Map collision stays optional:
`"map_collision": "unavailable"` comes with a `warning` that says why (the collision file is missing or
unusable), and raids then run without collision.

## ARES content

Some data ARES needs is not in the installed game: the stash and loadout structures, what recycling each
item gives, the trader offers, the Nomadic Envoys' weekly offers, the unlock items, item quality levels, how loot spawns and what it holds, the cosmetics a new account owns
and the look it starts with, and where ARCs spawn, how
they move, how they take damage, how they perceive players, how much bushes and tree canopies hide, and how players take damage. ARES ships it in
`content/` (`stash.json`, `loadout.json`, `item-recycling.json`, `trader-offers.json`, `envoy-offers.json`, `unlock-items.json`, `item-quality-levels.json`,
`loot-spawn.json`, `loot-contents.json`, `loot-rules.json`, `arc-spawners.json`, `arc-movement.json`, `bullet-impacts.json`,
`arc-damage.json`, `arc-awareness.json`, `arc-shooting.json`, `player-damage.json`, `visibility-blockers.json`, `cosmetics-seed.json`), as close to the official game as known, and copies it next to ARES-Host. That folder is
the server's content: to change it, edit its files and restart Host. `content-dir` in `ares-host.conf` names
the folder (default `content`). Host passes it to every Raid it starts (`--content-dir`), and each Raid loads
it when it starts. Host and Raid refuse to start (exit code 2, with the reason on standard error) when the
folder or one of its files is missing, a file is malformed, inconsistent or does not fit the game data, or
the folder holds another JSON file. Stash upgrade prices stay in `stash-upgrade-coins`, which needs one price per upgrade of the
content's stash.

`stash.json` also holds the Bonus stash, the Stash Expansion the Nomadic Envoys sell: its slot, its container tiers and
the upgrades between them. Every account owns its first tier, and its slots count as stash slots. Its upgrades are paid in
scrap value: the player hands over accepted items (`itemIds`, or items whose display tags lie under one of `itemTags`) worth
at least the upgrade's `value`, scaled by durability like a sale; value beyond it is not given back.
`bonus-stash-upgrade-value` overrides the values, one per upgrade of the content's Bonus stash chain.

### Trader offers

`trader-offers.json` lists every offer in the backend's own format. An offer with `limited.maxAmount` above zero sells that
many per `limited.refreshInterval` seconds (periods follow each other from 00:00 UTC on 1 January 1970, so a daily offer
restocks at 00:00 UTC); one with `refreshInterval` 0 sells that many for as long as it is on sale; one with `maxAmount` 0
sells without limit. An offer's `requiredItems` must be owned to buy it. An offer's cost is either item amounts or a scrap
value in accepted items, paid as described for the Bonus stash above.

`envoy-offers.json` holds the Nomadic Envoys' rotation: a list of weeks, each a list of offers in the same format, without
dates. Host sells one week at a time, in order, and starts again after the last: the week starting at
`envoy-rotation-start` (a Tuesday, 13:00 UTC by default) sells the first week, and each week lasts `envoy-rotation-days`
days. The client sees the current week's offers, with the week's start and end, and the next week's, which it shows once
they start. A stock without a refresh interval counts per week: an offer that comes back in a later round has its full
stock again. Rewards that are cosmetic parts or skins become owned like the customization items, not stash items.

`unlock-items.json` defines the unlock items those requirements name (the trader tiers), in the same format as the
backend's item definitions. Every account owns every unlock item: Host gives an account the ones it lacks each time it
signs in. Officially the player levels grant them, which ARES does not have yet. Host refuses to start when an unlock
item is not unique, stackable, more than 1 or a game data item too, or an offer requires an item it does not serve.

In the Host console, `offers <account>` lists the limited offers a player bought in their current period and when they
restock; `offers <account> reset [offer-id|title]` gives back the full stock of one limited offer, or of all of them. The
client reads its purchases when it signs in, so it shows a reset from its next launch.

### Loot

The game files say where loot containers can stand and what each loot table can give, but not how often
containers spawn or which tables fill which container, so all of that is content, shipped as close to the
official game as known:

- `loot-spawn.json`: the spawn chance per container tag (a tag without an entry uses its nearest parent's),
  a multiplier per area loot value (`Unknown` is outside every valued area), whether the game's per-group caps
  (`groupCaps`) and placement limiters (`limiters`) apply, the container classes dynamic spawners may place
  (`spawnerClasses`), and the chance per loose item socket tag (`looseChances`, nearest parent tag like `chances`;
  the area multipliers and limiters apply to loose items too). It also holds what the game data leaves unset (the
  game's own defaults are not in its files): the per-group cap of a container type that sets none (`maxPerGroup`,
  2), what a placement limiter and its caps use when the map leaves a member out (`limiterDefaults`: `shape`
  `Sphere`, `radius` 1000 cm, `unlimited` true, `limit` 0), and how many containers a dynamic spawner places per run
  when it sets no number (`spawnerCount`, 1).
- `loot-contents.json`: item drop tags no container gets, the item tiers (drop tag, weight, per-area
  multipliers; the tier without a drop tag takes every other item) and the tier of a container's first stack,
  the weighted number of stacks of a container whose pool sets none (`targetStacks`: 2 stacks with weight 2, 3 with
  weight 3), the loot tables each container category draws from (`tablePools`), the extra stack some containers get, and
  the item pools of containers without tables (`typePools`), and what loose item sockets hold (`looseItems`):
  one stack each, either an item of the listed `tables` whose own placement list accepts the socket's tag (by tier,
  `amount` per stack) or, for the tags a `pools` entry lists (with the tags below them), an item of its `entries`
  (drop tag, amount, weight) drawn against the table items' `tableWeight`.
  Its `profiles` change those defaults per container or loose item socket type: each profile names one `tag`
  (`Socket.LootContainer…` or `Socket.Loot…`; it also covers the tags below it) or one container `class`. A profile can
  keep `only` items matching a drop tag or item name, scale an item's pick weight (`weights`, `multiplier` 0 removes it),
  `add` items the tables do not offer (with an `amount` and optional `tier`; their own placement lists are not checked),
  scale tier weights (`tiers`), and for containers set `firstStackTier` (`null` turns it off), `stacks` and
  `extraStack` (`chance`, `entries`; setting it gives the extra stack even to pools without one). A container combines
  the profiles of its tag and every parent tag, then of its class, the nearer one winning for each setting; weights of
  several profiles multiply. A `loot-rules.json` contents list still replaces everything.
- `loot-rules.json`: per-container and per-loose-item-socket decisions, below.
- `arc-spawners.json`: the ARC spawners of each map (by world name): `id`, `label`, `class`, `location`, `yaw`, the
  `enemyTable` and the `enemyTypes` it can spawn, the `routes` (the map's spline paths) its ARCs keep to while idle,
  `groupSearchRadius` (how far they wander around each home point) and `spawnAreaRadius`. Every route must be a spline
  path of the map.
- `arc-movement.json`: how each ARC (`wasp`) moves while idle. It wanders from home point to home point along its
  spawner's route (flown as a smooth curve through the route's points) (home points `homePointSpacing` times the spawner's `groupSearchRadius` apart, at least
  `minHomePointSpacing`): every `replanSeconds` it probes `probeAngles` (degrees) `probeDistance` ahead and heads for a
  point `wanderShare` of the way from the home point to the clearest one, at up to `cruiseSpeed` (cm/s), gaining speed
  at up to `acceleration` and braking to a stop at `deceleration` (cm/s², both eased in), blending its velocity by `velocityBlend` each thirtieth of a second, turning at up to
  `turnRate` (rad/s), pitching `pitchPerSpeed` degrees nose-down per m/s, banking `bankPerTurnRate` degrees per °/s of
  turn (at most `maxBank` degrees) and keeping `hoverHeight` above the ground
  with a `bodyRadius` collision sphere. Within `arriveDistance` it pauses `minDwellSeconds` to `maxDwellSeconds`, then
  moves on to the next home point, turning back with `turnBackChance`. Its `physics` take over while it reacts to
  bullet hits: a rigid body (`mass` kg, `centerOfMass` and `thrusters` in cm in its own axes, `inertia` kg·cm²,
  `linearDamping` and `angularDamping` per second) under a hover controller with the game's `speeds`
  (`maxLean` degrees, `rotationSpeed` rad/s, `additionalForce` cm/s²; it recovers at `recoverySpeed`, with its extra
  push when `recoveryPush`, leaning fully once its aim is `minLookAhead` cm away) and its own `tiltResponse`,
  `tiltRateResponse`, `yawRateResponse`, `thrusterResponse` (how fast each thruster's force follows what the controller
  asks; all per second) and `minLiftShare`. A hit is an impulse at the impact point along the shot: the bullet's force class's force
  times `hitMultipliers` for that class. It holds where it was hit and flies its idle movement again once no hit came for `calmSeconds` and it turns slower than `settledSpin` (°/s)
  and tilts less than `settledTilt` (degrees). Its `pathing` sets how it paths through the map's air navigation octree:
  where its route runs through trees, buildings or the ground it flies a smooth detour around them (searched for when
  it comes within `lookAhead` cm, with `detourMargin` cm of route kept before and after), and off the route it follows a
  path to a point it cannot fly to straight. A search expands at most `maxExpansions` cells and `expansionsPerStep` per
  thirtieth of a second, weighs the straight-line distance by `heuristicWeight` and the cells next to geometry by
  `clearanceCost`; paths keep `clearance` cm around its body where they can and round their corners to arcs of radius
  speed times `cornerSeconds`. With `avoidBlockers` it also keeps `blockerMargin` cm around its body from the bushes and
  tree canopies of `visibility-blockers.json`, which have no collision: its route's stretches through them get detours,
  its paths weigh each centimetre inside them by `blockerCost` and go through only where there is no other way, and the
  points it pauses at lie outside them.
  Its `engagement` sets how it moves while it is aware of a player, on the same body and
  controller (so hits push it the same way). Its velocity changes by at most `acceleration` cm/s² and its acceleration by
  at most `jerk` cm/s³; it brakes to stop where it flies to, slowing to `arrivalResponse` times the distance left (per
  second) close to it, and climbs or sinks at most `maxClimbSpeed`. It turns at most `maxYawRate` °/s, changing its turn
  rate by at most `yawAcceleration` °/s², its yaw rate following what it wants at `yawRateResponse` per second (in place of
  its physics' `yawRateResponse`). Its controller speed is `hoverSpeed`, blending to `transitHoverSpeed` (both name one of
  its `speeds`) as it speeds up from `repositionSpeed` to `transitSpeed`. It keeps its body clear of the map's whole
  collision, trees and shrubs included, at all times: it flies straight only where its body with `clearance` cm more
  touches nothing (and its `pathing` blockers), else along a path; looking ahead along its velocity the distance it
  brakes in plus `reactionSeconds` of travel, it brakes and slides along what it would run into; and the points it flies
  to have that clearance. Noticing something it brakes and turns to it for `noticeSeconds`, then hovers facing what it
  senses. The points it looks from are vantage points: around the spot it wants to see, on rings `vantageRadii` cm out at
  `vantageHeights` cm above it and `vantageBearings` bearings around, in free air and not under a roof, it takes the one
  whose sight line to a player standing there (the `standing` and `crouched` target heights of `arc-awareness.json`) is at
  least `sightClearness` clear of bushes and blocked by nothing, scoring a clear sight 1 and taking off `vantageTravelWeight`
  per 10 m from it and from the spot, `vantageHeightWeight` per 10 m above the spot and `vantageTurnWeight` for the far
  side; its search spends `vantageChecksPerStep` sight lines and sweeps per thirtieth of a second, and a point it cannot
  reach gives way to the next.
  So it looks into a building through its door or a hole instead of hovering over its roof. To investigate a noise
  close enough it flies at up to `transitSpeed` to a vantage point that sees it and looks around (`lookAroundAngle`
  degrees either way over `lookAroundSeconds`). In combat it holds a point `standOffDistance` cm (± `standOffSpread`,
  drawn per fight) from its target horizontally and `minHeight` to `maxHeight` above its feet, facing it; every
  `repositionSeconds` it checks that point still sees its target and otherwise tries the bearings `probeAngles` (degrees)
  from its own. The point slides sideways at `minStrafeSpeed` to `maxStrafeSpeed` (cm/s, side and speed changing about
  every `strafeSeconds`); it flies to it at up to `repositionSpeed`, dashes at a top speed drawn from `minDashSpeed` to
  `maxDashSpeed` when it is more than `dashDistance` cm away, and flies at `transitSpeed` when it is more than
  `transitDistance` away. When no stand-off point sees its target it flies to the vantage point that sees it (or, with
  none, close around there). When it cannot see its target at all it pursues it at once, searching as below (without
  first looking at the noise) while it stays in combat, and takes up its stand-off again the moment it sees it. Having
  lost its target it first looks where the latest noise came from for `stimulusLookSeconds`, then searches: of
  `searchProbes` spots on the ground (indoors on the floor, not the roof) within `searchRadius` cm of where its target was
  headed (`pursuitLeadSeconds` of the target's last seen velocity ahead of where it last knew it to be), it takes the one
  it has yet to see nearest there (counting half its own way to the spot), flies to the vantage point that sees it and the
  most other unseen ones, faces it for `searchDwellSeconds` while it already seeks the point for the next, and so on; a
  spot counts as seen once it has a clear sight line to a crouched player there within `searchSightRange` cm, and once it
  has seen them all it lays them out again. Every point it flies to while engaged stays within `leashDistance` cm (horizontally) of the
  point of its route it left; once idle again it flies back there at `cruiseSpeed` and takes up its route within
  `returnDistance` cm of it.
- `bullet-impacts.json`: the force class (`verySmall`, `small`, `medium`, `heavy`, `veryHeavy` or `none`) of each
  firearm's bullets, by the firearm's technical name, and the `default` class of any firearm not listed.
- `arc-damage.json`: ARC damage rules the game files lack: resistances and damage propagation per resistance group, and
  per ARC the frame damage of each collision class and the stuck and upside-down self-destruct times of a damaged ARC.
- `arc-awareness.json`: per ARC, the sight cone clients draw (its length `sightRange` in cm and its half angle in each
  alertness, `sightHalfAngles`: `idle`, `alert`, `combat`, in degrees) and how it perceives players. It keeps an
  awareness of each player from 0 to 255 and looks at every player every `sight.interval` seconds: a player it sees
  gains the `perSecond` of the first of `sight.gains` whose `within` (cm) reaches them, in full within `frontHalfAngle`
  degrees of its heading (measured level) and times `peripheralFactor` out to the sight cone's half angle, times the
  player's visibility, times how little bush hides them. `sight.visibility` runs from `still` (at or below `stillSpeed`
  cm/s) to `moving` (at `speedRange` cm/s above it, along the square of the share); crouching or sliding multiplies it
  by `crouchedStill` or `crouchedMoving`, a downed player keeping still is unseen, and a player fades in over
  `spawnRampSeconds` after spawning (by the square of the share). Anything that blocks AI sight in the map's collision
  hides a player; `concealmentLength` cm of bushes and tree canopies along the sight line hides them, less in
  proportion. It looks at `targetHeights` above the feet (`standing`, or `crouched` for crouched, sliding or downed
  players). A player it sees in its sight cone within `instantIdentifyRadius` cm is identified at once (0 turns it off).
  Past the last band it gains nothing, but while alert or in combat it keeps seeing its target (in its cone, with a clear
  sight line) out to `trackRange` cm, which keeps the target located and its awareness from draining.
  `hearing.ranges` (cm) say how far steps carry while a player moves (`crouchWalk`, `walk`, `run`, `sprint`, one every
  `stepInterval` seconds), and how far a `slide`, a `landing` and a `gunshot` (from the shooter) carry; a bullet that
  passes within `nearMissRadius` cm of it is heard wherever it came from. Each noise gives it the noise's source to look
  at, which it may fly to within `investigateRange` cm (0 for never), adds `bump` to its awareness of the player, never
  past `maxAwareness` (below 255, so noises alone never bring it into combat), and makes the player its target when it has
  none; a shot (or near miss) from within `gunshotTargetRange` cm raises its awareness to at least `shotAwareness` (alert
  at once by default), and one from farther only makes it look. `hearing.worldNoises` (cm, 0 for never) say how far the
  loud things the world does carry: an extraction elevator from its call until its doors open (`elevatorCall`) and while
  its doors close as it leaves (`elevatorDeparture`), and a player breaching a door (`doorBreach`, from the player). One it
  hears makes it alert with nobody to target and it flies over to look and search around the source, until a player it
  heard to its alert awareness would have drained away since the last time it heard it. When a player's bullet hits
  another ARC (of any group) within `distress.range` cm (0 for never; no sight line needed), its awareness of the shooter
  rises to at least `distress.awareness` and it takes the shooter's location (or the hit ARC's, when unknown) to look at and
  as the shooter's last known location, so it comes over to help. A player it hears but has not
  seen is last known at the noise's source; once seen, at the last place it saw them, until its awareness drains away. It turns alert at `alertness.alertAwareness` and goes into combat on a player it identifies: at 255, when
  that player's bullet hits it, or within the instant radius. An awareness holds `holdSeconds` after the last thing it
  sensed of the player, then drops by `decayPerSecond`; combat ends when it starts dropping, alert when every awareness
  is gone, and it drops its target `targetClearSeconds` later. Every `targetInterval` seconds it picks its target: an
  identified player first (the nearest), else the one it is most aware of, the current target counting its awareness
  `targetStickiness` times higher and its distance as many times shorter. Every `groupShare.interval` seconds an ARC
  alert to its target tells the ARCs of its spawner within `groupShare.range` cm (0 for none; a spawner's ARCs wander its
  route apart, usually tens of metres): they turn alert, theirs rises toward its awareness at `fillPerSecond` while the
  news is younger than `maxAge` seconds, and they take the player's last known location unless they know something newer.
  Each change of an ARC's alertness or target is logged as a `raid_arc_alertness` event with its cause (`sight`,
  `instant`, `step-crouch`, `step-walk`, `step-run`, `step-sprint`, `slide`, `landing`, `gunshot`, `near-miss`, `group`,
  `distress`, `hit`, `world-elevator-call`, `world-elevator-departure`, `world-door-breach`, `forced` or `decay`), the
  player, distance, angle off its heading, sight clearness and awareness.
- `arc-shooting.json`: per ARC, when and how it fires its weapon at its target; the weapon itself (wind-up, wind-down,
  burst pattern, bullet speed, range and gravity, lead, muzzles) comes from the game data. In combat it starts its first
  pattern a random `start.firstDelaySeconds` (`min` to `max`) after entering combat and the next `reengageSeconds` after
  the previous one stopped, only while it sees its target when `sightRequired`, and not while tilted more than
  `maxTiltDegrees` from level. `timing.windUpExtraSeconds` and `windDownExtraSeconds` lengthen the weapon's wind-up and
  wind-down. Losing its target, its weapon (below the weapon's required intactness) or its life cuts a pattern short;
  losing sight of the target for `interrupt.sightLossGraceSeconds` does so while winding up (`onSightLossInWindUp`) or
  firing (`onSightLossInBurst`) when set (both off by default). It aims at `aim.height` cm above the target's feet
  (with lead while it sees a moving target), each bullet within `spreadDegrees` of the aim. Wound up, it locks its aim;
  with `trackInBurst` each shot aims anew instead, at the target while it sees it, else straight ahead along its heading
  at the height where it last knew the target to be. `stampPerSecond` is the rate of the turret aim's time stamp. A bullet whose path passes through
  the `target` capsule (`radius`, `halfHeight` cm around the aim height) before it hits the world hits that player when it
  arrives (its flight time at the bullet's speed, judged by where the player stood when it was fired) and leaves no world
  impact: it deals the weapon's damage on the zone at its height on the capsule (see `player-damage.json`), and the
  player's client shows the hit reaction, the damage, the health and the shield going down (and the shield breaking);
  other players see the hit reaction. A pattern is logged as a `raid_arc_shot` event with the shots whose path passed
  through the capsule. Clients within `audience.bulletEffectRange` cm
  of the muzzle see the bullets, and those within `impactEffectRange` cm of an impact see it.
- `player-damage.json`: how players take damage where the game data does not say. A player's health never drops below
  `healthFloor` unless `lethal` is set (then it can reach 0). `damageMultiplier` scales all damage to players. A hit on a
  player's capsule lands on the head in its top `hitZones.headTop` share of the height, on the legs in its bottom
  `legsBottom` share and on the body between (estimates: the server tests the capsule, not the character's bones). The
  game data gives the rest: each zone's damage multiplier (the head bone's for the head, the thighs' for the legs, the
  default for the body), the zones each shield covers, and the damage of each ARC weapon's bullets.
- `visibility-blockers.json`: the size of the bushes and tree canopies that block ARC sight and that flying ARCs keep clear
  of (see `pathing` above). The game data places each one (a tagged socket of its mesh) but not its shape: each is a
  sphere of the radius in cm of its tag in `radii` (the tag below `Socket.AIVisibilityBlocker`, for example `Sphere.Small`
  or `Bush_01_A`), or `defaultRadius`, times the largest part of its scale. Every key must be a tag the game data's
  blockers use.

`loot-rules.json` decides, for chosen loot containers and loose item sockets, whether they spawn and what they
hold; every other one follows the two files above. The shipped rules set how many doors of each server rack and
locker rack hold a container, as on the official game. A rule
covers the containers and loose item sockets it lists by id, every one whose tag (`Socket.LootContainer.*` for
containers, `Socket.Loot` / `Socket.Loot.*` for loose item sockets) is one of its tags or below it, or all of them
when it lists neither. It can set a spawn chance, a group fill, the contents, a reveal delay, or several of them:

```json
{
  "rules": [
    { "name": "More tech", "tags": ["Socket.LootContainer.Tech"], "spawnChance": 0.5 },
    {
      "name": "Armory",
      "containers": ["<cell>/<actor>/<component>/<socket>", "<cell>/<actor>"],
      "spawnChance": 1,
      "loot": {
        "stacks": { "min": 2, "max": 4 },
        "items": [
          { "item": "DA_Item_BattleRifle_BreachAction_01", "weight": 1 },
          { "item": "DA_Item_HeavyAmmo", "weight": 3, "amount": { "min": 10, "max": 30 } }
        ]
      }
    }
  ]
}
```

- **Container ids** (listed in `containers`) come from the game data's map tables: a prop socket is
  `cell/actor/component/socket` (`loot-sockets.json`), and so is a loose item socket (`loose-item-sockets.json`); a
  placed container or a dynamic loot spawner is `cell/actor` (`placed-loot.json`, `dynamic-loot-spawners.json`;
  every container a spawner places shares its id). The cell is empty for the map's persistent level. Raid logs each
  container's id when it is first opened.
- **`spawnChance`** (0 to 1) replaces the game's decision for the containers and loose item sockets the rule
  covers: no area value, group cap or limiter applies to them, and a spawner with a chance runs on it instead of its
  group's pick.
- **`groupFill`** (container sockets only) replaces the game's decision for a group of sockets: a weight for
  each number of filled sockets, such as `{"0": 6, "1": 4, "2": 9}`; each group draws a number (at most its
  sockets), then that many of its sockets at random get a container. The weights are those outside every area with a
  loot value: in an area, the weight of each number is multiplied by the area's `areaMultipliers` factor (from
  `loot-spawn.json`, taken at the group's first socket) to the power of that number, which multiplies every
  socket's odds by the factor and keeps the group's shape (with the shipped ×2 Medium, a locker rack's 32.6 % chance of
  2 filled doors and 2.6 % of 5 become 20.8 % and 13.3 %; ×3 High: 10.9 % and 23.4 %). The containers a rule lists form one group;
  otherwise each group is the game's own (the sockets of one placed prop with the same tag). Placed containers,
  spawners and loose item sockets ignore it.
- **`loot`** replaces the rolled contents: `stacks` (default: `targetStacks` of `loot-contents.json`, 2 or 3 as shipped, always capped by the
  container's slots) items drawn by `weight` (default 1; an item can come up more than once), each with an
  `amount` in its range (default 1, at most the item's stack size), at full durability. Items are named by
  technical name; any item players can carry in a raid is allowed. A loose item socket gets one stack instead
  (`stacks` does not apply): an item drawn by `weight` among the listed items that can lie in the world as a
  pickup (plain items, not weapons or shields), with its `amount`; with none of those it keeps its default roll.
- **`revealDelaySeconds`** (0 or more) replaces the container's own wait between the end of a first search's hold
  and the start of the reveal (the game's lid opening time, from the game data), after which the hidden items show
  one at a time. Loose item sockets ignore it.
- Rules apply in order: for each setting, the last rule that covers a container or loose item socket wins
  (`spawnChance` and `groupFill` count as one setting for container sockets). Raid's `raid_loot` log counts the
  loose item sockets a rule decided (`loose.decided_by_rule`).

Host and Raid refuse to start when a loot file names a tag, container, loose item socket, class, table, item or
drop tag the game data does not have.

[ARES-Editor](https://github.com/NobodyByName/ARES-Editor) shows a map's loot containers, loose item sockets and placement limiters in 3D, estimates
what each one holds, and edits these three files.

### Cosmetics

`cosmetics-seed.json` sets what a new account's raider and Scrappy start with:

- **`owned`**: technical names (`DA_OI_…`) of the cosmetic parts and skins every account owns. A listed item must sit
  in a slot of the raider's or Scrappy's tree or of a listed skin.
- **`look`**: the starting item of a slot, slot name → item name, both technical names. The item must be listed in
  `owned` and be one of that slot's items. A slot absent here starts with its game-data default, which must then
  be owned.

Host gives an account the seed the first time it signs in; changing the file later does not change existing
accounts. Host refuses to start when the file names an item or slot the game data does not have, or a slot would
start with an item that is not owned.

## Contributing

Contributions to the servers and standalone Structs library are welcome. See
[CONTRIBUTE.md](CONTRIBUTE.md) for architecture rules, workflow and development checks.

## License

ARES contributions in this repository are licensed under the GNU General Public License,
version 3 or (at your option) any later version (`GPL-3.0-or-later`). See [LICENSE](LICENSE).
Third-party material retains its applicable licenses and notices.
