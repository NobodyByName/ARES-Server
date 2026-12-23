# Core mechanics

[All content](../README.md)

![Core mechanics content map](core-mechanics.svg)

Each small cell is one content piece, coloured by [status](../README.md#statuses). Group sizes are balanced for readability.

<a id="content-root-0-0"></a>

## Movement

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-0-0"></a>Walking, sprinting, crouching, sliding, jumping | Working | Sprinting, jumping, sliding, rolling and vaulting use up stamina, which recharges and leaves an exhausted raider unable to sprint. The skills that change stamina are not yet shown in a live run. It is assumed that sprinting out of a heavy landing costs stamina from the same moment as out of a roll, and that a dead raider's stamina stands still. |
| <a id="content-root-0-0-1"></a>Climbing ladders | Done | Sprinting up a ladder now uses up stamina, which is untested in a live raid. |
| <a id="content-root-0-0-2"></a>Dodge rolls and vaults | Working | Exhausted raiders roll shorter and vault slower, and heavy loads do the same; both are untested in a live raid, and so is jumping or dropping off a vault. A vault the server does not find itself costs no stamina, which is an assumption. |
| <a id="content-root-0-0-3"></a>Riding ziplines | Working | Only the map's own ziplines; players can't place ziplines yet. |
| <a id="content-root-0-0-4"></a>Slowdown when over the weight limit | Working | How much it slows is a setting; the default is the official servers' value. Stamina also recharges more slowly, by the same amount for every value from 1 to 90; only 0 turns that off. The weight skills are applied, but not yet shown in a live run. |
| <a id="content-root-0-0-5"></a>Fall damage | Working | Crash pads and the fall-damage armor modifier are not applied. The fall skills are, but not yet shown in a live run. |

<a id="content-root-0-1"></a>

## Raid flow

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-1-0"></a>Matchmaking | Working | Only the Dam was played in live runs so far. |
| <a id="content-root-0-1-1"></a>Spawning in | Working | Party spawns need more testing. |
| <a id="content-root-0-1-2"></a>Map bounds | Working | The snap hook and ziplines at the edge are untested, and nothing happens to a player who gets past the walls. |
| <a id="content-root-0-1-3"></a>Extraction | Working | Elevators and Raider Hatches. Metros, airshafts and the MultiProbe capsules of Pendola Pass are not yet shown in a live run; broken elevators are missing. |
| <a id="content-root-0-1-4"></a>Surrender | Working | The character is killed where it stands and leaves a body. |
| <a id="content-root-0-1-5"></a>Disconnects | Working | Other players still see the leaver's animations running. A player dropped by an error in the server's own update of them (not in handling a packet they sent, nor for something that cannot be sent to them) keeps what they still carry of the items they brought in and everything in the Safe Pocket, unless they are downed; not yet shown in a live run. A second client of a player who is in the raid is refused until the first one has been silent for 5 seconds. |
| <a id="content-root-0-1-6"></a>Rejoining a raid | Not implemented |  |
| <a id="content-root-0-1-7"></a>Downed state and revives | Working | Downed players crawl, bleed out, fire their flare and can be knocked out, but letting go of the key doesn't cancel a knockout yet. Only operators revive; revives by squadmates and defibrillators are missing. |
| <a id="content-root-0-1-8"></a>Death | Working | The round ends as lost (the Safe Pocket is kept) and the body stays for other players to loot. The death screen doesn't show real loadouts yet. |
| <a id="content-root-0-1-9"></a>End-of-raid results | Not implemented |  |
| <a id="content-root-0-1-10"></a>Raid timer | Working | Counts the raid down with its voice lines, shuts the ways out down one by one and ends the raid. How long a called elevator holds off the end is a setting, not the game's own value. |
| <a id="content-root-0-1-11"></a>Distant landings | Working | The three big ARC landings of the last minutes and the smoke column on the horizon. The lights that cross the sky at the start and a few minutes later are in but not yet seen in a live run. |
| <a id="content-root-0-1-12"></a>Weather | Present | Raids draw one of their map's weathers; not yet checked in a live run. |
| <a id="content-root-0-1-13"></a>Map conditions | Not implemented |  |

<a id="content-root-0-2"></a>

## Combat

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-2-0"></a>Shooting | Working | Shown live with the Ferro and the Aphelion. Every other firearm draws, aims, fires and reloads with its own ammunition and way of firing, not yet shown in a live run. Raid works out recoil and spread as the client does, not yet shown in a live run, and does not check hits against them. |
| <a id="content-root-0-2-1"></a>Damaging ARCs | Working | Wasp, Hornet, Firefly, Snitch, Rocketeer and Pop. How far bullets push the flying ones still needs tuning. |
| <a id="content-root-0-2-2"></a>ARC attacks on players | Working | Wasp, Hornet, Firefly, Rocketeer and Pop; Turret, Sentinel, Fireball, Tick, Comet, Surveyor, Shredder, Spotter and Skulker are built but not yet seen in a live run. After downing its target an ARC stops instead of searching for others. |
| <a id="content-root-0-2-3"></a>ARC spawning | Working | Raids fill the map with the ARCs that ARES has. Killed groups come back and drop in from the sky. Operators can also place ARCs by command. |
| <a id="content-root-0-2-4"></a>Looting ARC wrecks | Working | Every ARC, one container per wreck. What they hold is a guess operators can edit. Without experience for searching. |
| <a id="content-root-0-2-5"></a>PvP damage | Present | Bullets hurt, down and kill other players, squadmates included; not yet shown in a live run. |
| <a id="content-root-0-2-6"></a>Melee | Not implemented |  |
| <a id="content-root-0-2-7"></a>Throwables | Not implemented |  |
| <a id="content-root-0-2-8"></a>Deployables and traps | Not implemented |  |
| <a id="content-root-0-2-9"></a>Gadgets | Working | Snap Hook only. |
| <a id="content-root-0-2-10"></a>Healing and shield recharging | Almost complete | Waiting on: [Downed state and revives](core-mechanics.md#content-root-0-1-7). |
| <a id="content-root-0-2-11"></a>Fitting weapon mods | Present | Mods are fitted in the menu, work in raids and come home; not yet shown in a live run. They can't be fitted in a raid. A dropped weapon keeps its mods, but they aren't drawn on it while it lies on the ground. |
| <a id="content-root-0-2-12"></a>Durability and repair | Present | Shields lose durability from hits, weapons from their shots, and gear is repaired in the Workshop or, with a skill, in raids; none of it is shown in a live run yet. |
| <a id="content-root-0-2-13"></a>Augment skills | Not implemented |  |

<a id="content-root-0-3"></a>

## Loot & inventory

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-3-0"></a>Loot containers | Done |  |
| <a id="content-root-0-3-1"></a>Loose loot | Done |  |
| <a id="content-root-0-3-2"></a>Dropping and picking up items | Working | Dropped items fall, bounce and come to rest on the ground. They do not collide with each other, and the weapon in hand cannot be dropped. |
| <a id="content-root-0-3-3"></a>Inventory management | Working | Whole-stack moves, splitting and merging only. A player who has carried more than 128 different guns, usable items and stacks of them in one raid, split ones included, can be dropped from it. |
| <a id="content-root-0-3-4"></a>Locked rooms and keys | Working | The anti-exploit jets burn raiders caught inside a room that is still locked. |

<a id="content-root-0-4"></a>

## Economy

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-4-0"></a>Traders | Almost complete | Waiting on: [Experience and levels](core-mechanics.md#content-root-0-5-0). |
| <a id="content-root-0-4-1"></a>Selling | Almost complete | Waiting on: [Experience and levels](core-mechanics.md#content-root-0-5-0), [Quests](core-mechanics.md#content-root-0-5-2). |
| <a id="content-root-0-4-2"></a>Recycling | Working | A full stash refuses it instead of overflowing. |
| <a id="content-root-0-4-3"></a>Recycling in raids | Present | A raider can take a whole stack apart in a raid for some of its materials, and gets mods and loaded rounds back; not yet shown in a live run. Repairs in raids need a skill. |
| <a id="content-root-0-4-4"></a>Crafting in raids | Present | Needs a skill, and more skills add recipes. The materials are taken when the craft is done, and only if there is room for the item; not yet shown in a live run. |
| <a id="content-root-0-4-5"></a>Crafting | Working | Players craft at their Workshop stations and learn blueprints. Recipes of the Research Station can't be used without an Outpost. |
| <a id="content-root-0-4-6"></a>Workshop upgrades | Working | Seven stations can be built and show up in the 3D workshop, and every one can be upgraded to its last level. Only the Gunsmith has been upgraded in the game so far, to level II. |
| <a id="content-root-0-4-7"></a>Scrappy | Present | He gathers materials during raids, eats what he is fed and can be upgraded. Collecting his finds and upgrading him are not yet shown in a live run. Food doesn't bring its extra random item. |
| <a id="content-root-0-4-8"></a>Stash upgrades | Working | The expedition and secret stashes are missing. |

<a id="content-root-0-5"></a>

## Progression

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-5-0"></a>Experience and levels | Working | Levels give skill points but no other rewards. Quests, selling, crafting and searching destroyed ARCs give no experience. |
| <a id="content-root-0-5-1"></a>Skill tree | Working | Points can be spent in the menu and taken back for coins, and skills go into raids. Taking points back and the effects in raids are not yet shown in a live run. In raids 42 of the tree's 48 skills have an effect; the others can be unlocked but do nothing yet. |
| <a id="content-root-0-5-2"></a>Quests | Not implemented |  |
| <a id="content-root-0-5-3"></a>Feats | Not implemented |  |
| <a id="content-root-0-5-4"></a>Amplified research | Not implemented |  |
| <a id="content-root-0-5-5"></a>Expeditions | Not implemented |  |
| <a id="content-root-0-5-6"></a>Outpost | Not implemented |  |
| <a id="content-root-0-5-7"></a>Projects | Not implemented |  |
| <a id="content-root-0-5-8"></a>Trials | Not implemented |  |

<a id="content-root-0-6"></a>

## Multiplayer

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-6-0"></a>Parties and squads | Working | Invites, joining, leaving, kicking, ready-up and queueing into one raid together work; restoring a party after a game restart is untested. |
| <a id="content-root-0-6-1"></a>Friends, blocking and online status | Working | Friend requests, accepting, declining, cancelling, removing, blocking and online status work, also from ARES-Launcher's Friends tab (except blocking); reporting a player is missing. |
| <a id="content-root-0-6-2"></a>Proximity voice | Working | Proximity voice in raids and party voice in the menu and in raids, through Host. |
| <a id="content-root-0-6-3"></a>Emotes | Working | Players play emotes with their sound, and other players see and hear them. A client that sends very many emotes at once is dropped from the raid. |

<a id="content-root-0-7"></a>

## Account

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-7-0"></a>Accounts and sign-in | Working | Operators create accounts; players sign in through ARES-Launcher. |
| <a id="content-root-0-7-1"></a>Customization | Working | No character creator. |
| <a id="content-root-0-7-2"></a>Store | Not implemented |  |
| <a id="content-root-0-7-3"></a>Reward Pass | Not implemented |  |
| <a id="content-root-0-7-4"></a>Codex | Not implemented |  |
| <a id="content-root-0-7-5"></a>Mail | Not implemented |  |

<a id="content-root-0-8"></a>

## Anti-cheat

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-0-8-0"></a>Movement validation | Not assessed |  |
| <a id="content-root-0-8-1"></a>Shot validation | Not assessed |  |
| <a id="content-root-0-8-2"></a>Connection security | Not assessed |  |
