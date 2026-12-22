# Current server support

[Back to ARES-Server](../../README.md) · [Content map](README.md)

A stock client goes from a fresh launch through sign-in, the main menu and normal Dam matchmaking
into a raid hosted by ARES-Raid: Dam loads with its lighting, the player gets their Raider with the look
chosen in Customize,
moves (walk, sprint, crouch, slide, jump), climbs ladders, uses door buttons, breaches barricaded
doors and unlocks locked rooms with their key, searches loot containers, calls an extraction elevator
and descends with it, then leaves back to the main menu.

Host starts one ARES-Raid process per raid during matchmaking, up to a configured number at once,
and each process exits when its raid is over. Host persists each account's stash and selected
loadout. A raid's loadout stays locked until that raid is over; restarting Host ends its raids and
unlocks the loadout.

A raid holds up to `raid-players` players across its parties (default 16). A new party joins a
running raid that has room during that raid's first `raid-fill-seconds` (default 60); otherwise
Host starts another raid. Players in the same raid see each other's characters walk, crouch, hold
their gun and aim. Each player leaves on their own, and the raid ends when the last one leaves.

Players in the same raid can talk over the game's proximity voice chat. Host is the voice server:
signalling runs on Host's own port, and voice audio uses UDP `voice-port` (default 18081; 0 turns
voice chat off), which players must reach like the raid ports. The Host console's `voice` command
lists the voice rooms and their participants. A party also has its own voice channel, in the menu and in raids.

Players can send, accept, decline and cancel friend requests, remove friends, block and unblock players, and
see which friends are online. ARES-Launcher's Friends tab does the same for friends and requests (not blocks)
without starting the game. They can invite friends or recent players to a party, join, leave and kick; party
members see each other's look in the lobby, ready up and queue into the same raid together, each with their own
loadout. Restoring a party after a game restart is untested, and reporting a player is not implemented. Players can
play emotes in raids; other players see and hear them.

The standard player containers and rubber duck appear in the raid inventory, and whole-stack drag
moves between compatible slots are
validated by Raid. Inventory and map screens show their shared menu frame.
When a raid ends, Host saves what the player carries. Extracting by the elevator brings the whole
loadout home as it was at departure (augment, shield, both weapons, backpack, quick-use items and
Safe Pockets) with picked-up loot, split stacks, current amounts and durability. Rounds loaded in
guns are unloaded back into ammo stacks, or new stacks in free backpack slots; rounds with no room
are lost. Items left in the world, even in the elevator, are gone. Dying, surrendering, or disconnecting
and not returning (final after the reservation times out, about two minutes), brings home only the
Safe Pocket items; everything else, the augment included, is lost. A player who never got into the
raid keeps their original inventory. The menu shows the result at once. This works with one player.

Customize lists the player's owned character cosmetics (outfits, faces, hair, backpacks and their
attachments, Raider Tool skins) with their in-game names and descriptions, and equipping them saves the look.
Every account owns the game's default set; operators grant more from the Host console
(`inventory <account> add <item or name>`, or `inventory <account> cosmetics starter|all`). Raid shows each
player's saved look on their character. The character creator, the Scrappy screen, the store and the Reward Pass are not implemented.

Combat, Looting and Tactical/Utility Mk.1 augments support persistent menu selection, atomic
swaps, capacity validation and matching Raid frames. Raid initializes the carrying limit and
current weight from the selected loadout and updates the HUD weight whenever the carried weight changes. Carrying more than the limit does not slow the character yet. Higher tiers and
augment skills remain unsupported.

Light and Medium Shields support persistent menu selection, atomic swaps and Raid backpack/armor-slot moves.
In raids an equipped shield absorbs damage on the zones it covers, breaks when empty and is refilled by shield
rechargers, and loses durability from hits (untested). Repair, equip charge-up, the Heavy Shield and movement penalties remain future work. Shield support
has automated coverage; menu equipment, Raid shield bars and inventory display work in game.

Ferro I and Heavy Ammo have menu item definitions and persistent storage. Ferro I fits both
weapon slots and the backpack; Heavy Ammo stacks hold 1–60 rounds and move as whole stacks through
the stash, backpack and safe pocket. Raid accepts both, includes them in the carried weight and
validates whole-stack moves. In the menu and in Raid, stacks can also be split and merged up to their stack limit.
Every raider also holds the Raider Tool and empty hands.
The Ferro I shows its three empty mod slots (muzzle, underbarrel, stock) in the menu and in Raid.

Carried items can be dropped from the Raid inventory and picked up again. A dropped stack appears about a
metre ahead of the player at chest height, a dropped amount merges into a nearby pile of the same item, and
pressing interact takes the stack back; if the backpack is full, the rest stays on the ground. Dropping and
picking up Heavy Ammo and the Ferro I works with one player. Dropped items float where
they appear, because there is no physics yet; merging piles, partial pickups and a second player seeing
the items are untested.

Dam raids have loot containers: drawers, lockers, cabinets, car trunks, crates and the other containers
on the map's props, plus free-standing weapon cases and the placed machine doors. Each raid rolls which
of them appear, with chances per container category raised in the map's medium- and high-value areas and
limited per area and per prop (server and locker racks fill as many doors as on the official
game), so a raid has a few hundred of them. Players search a container (holding
interact, with the Raider Tool where the game breaches it), see its contents and take items into their
own inventory; an opened container stays open for every player. After the lid opens, the items a player
has not seen in that container yet are revealed one at a time, one per second, with the game's search
sounds; a closed and reopened container reveals only the rest, and items a player put in show at once.
The wait before the first reveal comes from the container's lid animation and can be set per container
or tag in `loot-rules.json`. A container being searched or open is held by that player until they close
it (two-player use untested). Each container is filled when the raid
creates it, usually with two or three stacks drawn from the game's loot tables for its category; rarer
items are more likely in the medium- and high-value areas, and a container sometimes holds one more
ammo or healing stack. Weapon cases hold weapon mods and ammo, medical bags hold healing
items, and the other free-standing containers follow their type. Loose items also lie on tables, shelves,
consoles, car seats, trolleys and under trees: at the start of each raid a couple of hundred of the map's
loose item spots get one stack each (salvage, trinkets, and ammo or healing on cabinets, consoles, racks,
medical beds and tables), picked up like dropped items; fruit and other nature items rest on the ground
below their spot when the raid has collision (untested). How much loot each area gets and the
chances for ammo, grenades, mods and blueprints are ARES defaults, so drop rates are provisional.
All of it is operator content (`content/loot-spawn.json`, `loot-contents.json`, `loot-rules.json`):
spawn chances, pools and tiers, and per-container or per-group rules that set whether a container
spawns and exactly what it holds (rules can also cover loose item spots by tag or id). The shipped content places no weapons; a rule can put any weapon or
shield in containers, where players take, carry and bring them home (automated coverage only). In the Raid inventory, stacks can also be split and merged up
to their stack limit. Searching several kinds of containers, taking items, splitting and bringing the
loot home by extraction work with one player.

Operators can steer running raids from the Host console: `raid list` shows the running raids, and
`raid <raid-id> <command>` sends `players`, `teleport`, `teleport-to-loot`, `spawn-loot`, `spawn-item`, `spawn-arc`,
`spawn-arc-at`, `despawn-arcs`, `arc-break`, `arc-kill`, `arc-alert`, `arc-shoot`, `vanish`, `extract`, `damage`, `heal`,
`down`, `kill` or `revive` to one of them (see `help`); each raid's answer appears in the Host log. The raid id
is also shown in the game's bottom-right corner. These are development tools.

With [game data](../../README.md#game-data) configured, each raid loads the map's collision when it
starts, and Raid simulates each player's movement on it: walking, crouching, sprinting, sliding, dodge
rolls, jumps and landings, vaults and ladder climbs. Players ride the map's ziplines. Stamina is not simulated yet:
sprinting never runs out, and exhausted or overweight rolls and vaults never happen.

In Raid the slot-1 gun starts drawn, and equipped guns start loaded from their own carried ammunition.
Switching between guns, the Raider Tool and empty hands plays the put-away and draw
animations; the Ferro I fires at its semi-automatic cadence and reloads one round at a time from
carried Heavy Ammo. These work with the Ferro I, with known issues. Every other gun with a plain firearm class
(rifles, shotguns, pistols, SMGs, the LMG and others) draws, fires in its own mode (semi-automatic, automatic, burst or
bolt action) and reloads with its own ammunition and magazine; this is untested. Beam, railgun, charged-burst,
adjustable energy shotgun, double-action and launcher weapons cannot be drawn yet. Magazine, fire-rate and reload mods
on a gun apply; burst-size, cooldown and firing-mode mods do not. Raid registers the hits the client reports; a hit on a Wasp
knocks it around and damages it (see below). Mods are fitted
and removed in the menu, count toward the carried weight in raids and come home with their weapon; selling, recycling or
paying with a weapon returns its mods to the stash. This is untested in a live raid. Mods cannot be fitted during a raid,
and upgrades remain future work.

Wasp bullets damage players: the shield first, then health, per hit zone, with the game's hit reactions and
HUD updates. Other players' bullets, squadmates' included, do the same with the gun's damage over the distance
and the hit bone's multiplier. This is untested in a live raid. Heavy landings deal the game's fall damage, which the shield does not stop. Losing the last health downs
the player: they crawl and bleed out (faster while crawling) unless revived, and a fall that takes the last health
leaves them downed where they land. A downed player fires their flare, can use elevators and can give up; players
outside their squad can knock them out. A dead player's round ends as lost and their character stays where it died, as
a body other players can loot. ARCs leave downed and dead players alone. `lethal` in `player-damage.json` turns going
down and dying off (health then stops at 1). Healing items and shield rechargers work in raids, with their use times,
effects over time and slowed movement.

Invisible walls keep players inside the map, with the game's warning at its edge. Nothing happens yet to a player who
gets past them.

The Snap Hook fits the quick-use slots and returns with the loadout. In Raid, drawing it puts the
held item away; its throw aims at the crosshair against the map's complex collision, pulls the player
to where the hook lands and costs gadget power, which recharges over time. These work with one player; other players
see the throw and pull, which is untested. Durability loss, repair and value remain future work.

Every usable item without attachment slots (materials, recyclables, trinkets, consumables, grenades and
other throwables, deployables, gadgets, ammo, weapon mods, blueprints and recipes) can be kept in
Storage, carried in a raid with its weight, taken from loot containers, brought home by extraction and
granted with `inventory add`. Using them in a raid is not implemented yet, except for
the items described above.

Every other weapon (each quality level, and the Amplified variants), the Medium and Heavy Shields, the higher-tier
augments and the Zipline can also be kept in Storage, carried in a raid with their weight, brought home by
extraction and granted with `inventory add`; loot rules can put weapons and shields in containers. Drawing and
firing them is described above; equipping augments other than the Mk. 1 and placing the Zipline
are not implemented. Workshop stations, the Outpost, experience, skills, research and currencies other than coins
are progression systems rather than items, listed in their own content map categories; they are not implemented yet.

Assorted Seeds, seven basic materials (Metal Parts, Plastic Parts, Rubber Parts, Chemicals, Fabric,
Sheet Metal and Planks) and thirteen uncommon materials (Wires, Battery, Steel Spring, Duct Tape, Oil,
Canister, Magnet, Durable Cloth, Mechanical Components, Electrical Components, Simple Gun Parts, Crude
Explosives and ARC Alloy) are stackable items in the menu and in Raid, with their stack limits and weights.
The trader Celeste lists all 30 of her offers for Assorted Seeds: seven basic materials in any quantity, and
23 daily-limited materials and parts whose stock restocks at 00:00 UTC. Buying takes the seeds from the stash and
puts the items there, all in one saved change, and refuses a purchase beyond the day's stock. The limited offers need
a trader tier unlock; every account owns all three tiers, since player levels, which grant them officially, are not
implemented. Buying works in the menu.

Apollo, Shani, Tian Wen and Lance list all their offers too (18, 11, 30 and 22). Juanito's Nomadic Envoys tab
lists a weekly rotation with limited lifetime stock and sells the Bonus stash upgrade (12 more slots per tier, two
tiers) for high-tier parts by scrap value. The Zipline and higher-tier augments bought there are carried but
cannot be used or equipped yet; weapons bought there are used as described above.

Every supported item shows its value in the menu, and right-clicking it in Storage sells all or part of
the stack for coins, which collect in one stack shown as the wallet. The price is the item's game value
scaled by its durability, never below a tenth of it. Selling works in the menu,
including a stack split off just before.

Recycling from Storage breaks an item into the game's materials for it, times the stack size, whatever
its durability: the uncommon materials, the Mk. 1 augments, the Light Shield and the Ferro can be
recycled. The materials go to the stash, topping up existing stacks first, all in one saved change; with
no room left the stash refuses the whole recycle. An item is offered for recycling only when every
material it gives is supported. Recycling works in the menu.

The stash starts at 64 slots and the Storage screen offers its eleven upgrades, up to 328 slots. Each
upgrade takes its price in coins and keeps every stored item in place. Operators set the prices with
`stash-upgrade-coins` in `ares-host.conf`; the defaults follow the official game. Upgrading works in the menu.

To grant menu test items from the Host console before a fresh client launch:

```text
inventory add DA_Item_BattleRifle_BreachAction_01
inventory add DA_Item_HeavyAmmo 60
inventory add DA_Item_SnapHook
inventory add DA_Item_Salvage_Seeds 100
inventory add DA_Item_GrindCurrency 5000
```

`inventory add <technical-name> [quantity]` adds a new stack; quantity defaults to one and must
fit that item's stack limit. Existing stacks remain unchanged. Full stashes and raid reservations
reject grants. Starter provisioning still supplies only one rubber duck. Clients at the main menu show granted items
within 15 seconds without a restart while `client-feature-flags` in `ares-host.conf` turns on `periodic_sync_of_inventory`
(the default).

Limitations:

- Players see each other's movement, aim, held item, interactions, emotes and hit reactions; shields
  are not shared yet, and every player is sent to everyone whatever the distance. Dam only.
- A disconnected player's animations keep running for the other players. A player who does not return is killed where
  they stand and leaves a body, as one who surrenders (untested in a live raid for a disconnect).
- Accounts are made by the operator on the Host console; players sign in through ARES-Launcher.
  Experience and quests are not recorded yet.
- Movement is still trusted from the client: where Raid's simulation and the client disagree, Raid
  follows the client's position, and it does not reject any movement yet.
- A locked room's anti-exploit jets fire but do no damage, and the one Dam locked door without a key
  cannot be unlocked yet. A cancelled breach starts over instead of keeping its progress.
- No end-of-round results screen yet, and no rejoin after leaving a raid. Downed players are revived only by the
  operator's `revive`: revives by squadmates and defibrillators are not implemented. Letting go of the key does not
  cancel a knockout yet. Only ARC bullets and falls damage players.
- ARCs do not spawn by themselves. Operators can place a stationary Wasp (`spawn-arc`), or one at a
  map spawner (`spawn-arc-at`) that flies its idle movement along the spawner's route, around trees, bushes and buildings
  on the map's air navigation. Bullets knock a
  Wasp around and it recovers with its thrusters before returning to its route; the recovery is close to the
  game's, not identical, and the force per firearm is set in `bullet-impacts.json`. Bullets also damage it per part
  with the game's values: thrusters break away, it flies on three and falls when two are gone, and it dies when its
  frame runs out of health (also from collisions, or when stuck or upside down after landing). Its wreck stays until
  the raid ends but cannot be searched yet. A Wasp sees players (by distance, angle, movement, crouching, walls and
  bushes) and hears steps, landings, gunshots, called and leaving elevators and door breaches (`arc-awareness.json`); its
  light, cone and sounds turn alert and combat, a close shot, a hit on a Wasp nearby or an alert from its group turns
  it alert, it turns to noises and investigates close ones, holds a stand-off position in combat, pursues a target it
  loses sight of at once (looking into buildings through doors, windows and holes), searches where it lost a player
  (where the noise came from first, then behind cover around where they were headed) and returns to its route, keeping
  clear of trees and buildings as it flies; the timings are close estimates, not the game's own values. In combat it
  shoots bursts at its target with the game's warning sound, laser, gun tracking, muzzle flashes, tracers and impacts
  (`arc-shooting.json`); its bullets damage the player they target. It forgets a player who goes down or dies at once
  and stops shooting at them.
- Loot drop rates are provisional, and a weapon found in a raid cannot be equipped in that raid. Plants and other nature
  containers, ARC wrecks, weapon racks (they need the Security Breach skill) and keycard rooms are not
  supported, and containers are only in Dam.
- Broken-elevator repair and other extraction types are not implemented.
- Other weapons and equipment, higher augment tiers, using consumables other than healing items, throwables, deployables and
  gadgets other than the Snap Hook, fitting weapon mods in a raid, and inventory operations beyond whole-stack
  moves, drops, pickups, splitting and merging are not implemented yet.
- Crafting is not implemented, and trader tier unlocks come with every account instead of player levels. A full stash refuses recycling instead of overflowing, and
  recycling in raids (field salvaging) is not implemented. Selling gives no experience or quest progress
  yet.
- The Bonus stash grows two tiers only, and the expedition stash and the secret stash are not implemented.
- Dropped items have no physics, never expire, and a dropped weapon loses its mods; dropping the weapon in hand is not handled.
- Plain HTTP between the game and ARES-Host; connection trust is not verified.
- Tested on one PC and over the internet with players on Linux and Windows.
