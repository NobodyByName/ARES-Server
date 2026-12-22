# Players

[All content files](README.md)

- [Damage and death](#damage-and-death)
- [Experience](#experience)
- [Starting cosmetics](#starting-cosmetics)
- [Downed flare](#downed-flare)

## Damage and death

`player-damage.json` holds what the game data doesn't say. Weapon damage, each zone's multiplier and what shields cover come
from the game data.

| Field | Meaning |
| --- | --- |
| `damageMultiplier` | Multiplies all damage to players. |
| `lethal` | `true`: losing all health downs the player. `false`: health never drops below `healthFloor`. |
| `healthFloor` | The lowest health when `lethal` is `false`. |
| `hitZones.headTop` | Top share of the player's height that counts as the head. |
| `hitZones.legsBottom` | Bottom share that counts as the legs. The body is what's between. |

The hit zones are estimates: the server tests a simple capsule, not the character's bones.

The `downed` section only matters when `lethal` is `true`:

| Field | Meaning |
| --- | --- |
| `carryExcessDamage` | `true`: damage beyond the last health point also reduces the downed health. |
| `immunitySeconds` | How long a player can't be hurt after going down. |
| `bodyLifetimeSeconds` | How long a dead player's body stays. 0: until the raid ends. |
| `keepSafePocketOnDeath` | Whether a dead player keeps what's in their safe pocket. |

## Experience

`experience.json` sets what earns experience in a raid. Host adds it to the player's total when their raid ends,
extracted or not.

Levels grant no rewards or skill points yet. Quests, selling, crafting and buying give no experience.

| Field | Meaning |
| --- | --- |
| `levels` | Total experience each level needs, from level 1. Each must be higher than the one before. |
| `survivalPerSecond` | Experience per second in the raid. |
| `extractionBonus` | Bonus for extracting, as a share of everything else earned (0.2 = 20 %). |

Only the total is saved, so changing `levels` changes the level of every existing account.

**`raiders`**: fighting players outside the squad.

| Field | Meaning |
| --- | --- |
| `damagePerPoint` | Per point of damage. |
| `knockdown` | For downing someone. |
| `knockdownAssist` | For each squadmate who had damaged them. |
| `repeatKnockdownSeconds` | Downing the same player again within this time gives nothing. |

**`arcs`**: fighting each ARC, by name. An ARC that isn't listed gives nothing, but every ARC that ARES spawns must be listed.

| Field | Meaning |
| --- | --- |
| `damagePerPoint` | Per point of damage to its frame. |
| `kill` | For destroying it. |
| `killAssist` | For each squadmate who had damaged it. |

**`interactions`**: using objects, by the game's interaction name (`DA_InteractQuest_…`). One that isn't listed gives nothing.
When an object counts as several interactions, they add up.

| Field | Meaning |
| --- | --- |
| `amount` | Experience given. |
| `category` | Its line on the end-of-round screen: `explore` or `scavenge`. |
| `firstOnly` | `true`: only the first player to use an object earns it. Default `false`. |
| `repeats` | `true`: a player can earn it again from the same object. Default `false`. |

`DA_InteractQuest_BreachDoor` is breaching a door. `DA_InteractQuest_LootRaider` is searching a dead raider; the shipped file
doesn't list it. The interactions of each container and destroyed ARC are in the game data's `loot-container-classes.json`.

### Which values are guesses

The official value isn't known for:

- `damagePerPoint` of every ARC except the wasp, hornet, surveyor, leaper, bastion, bombardier, rocketeer and matriarch
- every `killAssist`
- `knockdown` and `knockdownAssist`
- the amount for breaching a door

### Console commands

| Command | What it does |
| --- | --- |
| `experience <account>` | Shows the player's total and level. |
| `experience <account> set <total>` | Replaces the total. The player sees it from their next sign-in or raid. |

## Starting cosmetics

`cosmetics-seed.json` sets what a new account's raider and Scrappy start with. Existing accounts don't change.

| Field | Meaning |
| --- | --- |
| `owned` | The cosmetics every new account owns, by technical name (`DA_OI_…`). |
| `look` | What each slot starts with: slot name → item name. |

- Every item in `look` must also be in `owned`, and fit that slot.
- A slot missing from `look` starts with the game's default, which must be in `owned` too.
- To give an item that goes on a skin, such as a colour, list the skin in `owned` as well.

## Downed flare

`downed-flare.json` sets how a downed player's flare flies. It climbs while drifting in a random direction, then falls until
its time is up. A ceiling stops it.

The shipped flight follows the official one: it climbs about 349 m in 9.5 seconds, drifts 39 to 65 m and falls at about
10 m/s.

| Field | Meaning |
| --- | --- |
| `lifetimeSeconds` | How long the flare exists. |
| `verticalSpeeds` | Climb speed over time, one value every `sampleSeconds`. Positive is up. |
| `sampleSeconds` | Time between those values. |
| `sideSpeedShares` | Drift over time, as shares of the peak drift speed. As many values as `verticalSpeeds`. |
| `peakSideSpeed` | The peak drift speed, drawn between `min` and `max`. |
| `fallSpeed` | Fall speed after the last value. |
| `updatesPerSecond` | How often players receive its position. |
| `cullDistance` | How far away players can see it. `null`: the whole raid. |
