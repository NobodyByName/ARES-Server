# Codex

[All content files](README.md)

`codex.json` holds the entries of the Codex and what unlocks them, `codex-texts.json` their words. Items, ARCs, places and
quests appear as numeric ids, the way the game's backend names them.

An entry has one or more texts, and each text unlocks on its own. What a player unlocked in a raid stays, even when they die or
leave. The game itself shows the message about a new entry during the raid.

## Entries

`codex.json` has `categories`, each with `subCategories`, each with `entries`. What an entry leaves out has the game's default.

| Field | Meaning |
| --- | --- |
| `id` | The id of the category, subcategory, entry, block or text, each used only once. Accounts keep the ids of the texts they unlocked, so don't change those. |
| `humanId` | The name in the game's data. The `codex` command takes the names of entries. |
| `sortIndex` | Where a category stands in the menu. |
| `imageAssetId`, `secondaryImageAssetId`, `mediaAssetIds` | The pictures the menu shows. |
| `relatedEntries` | The entries it links to. |
| `blocks` | The paragraphs of an entry, each with its `textEntries`. |

A text unlocks in one of three ways. A text with none of them stays locked until an operator unlocks it.

| Field | Meaning |
| --- | --- |
| `unlockQuest` | The quest that unlocks it: `questId`, and `unlockOn` for whether accepting or completing it counts. |
| `unlockObjective` | What the player has to do in a raid: `type` and `parameters`, as in the goals of [quests](quests.md#goals). |
| `unlocked` | `true` for a text that every player has from the start. |

Texts of quests unlock from the player's quests, so an account that did the quest before gets them at once. Texts for owning an
item also unlock when the player has the item at sign-in.

## Texts

`codex-texts.json` holds the words by language, then by the id of the category, subcategory, entry or text: `title` and
`preview` for the first three, `text` for a text. Every title and every
text has to be there in English.

The file has the official texts in all of the game's languages: `en`, `de`, `es`, `fr`, `it`, `ja`, `ko-KR`, `pl`, `pt-BR`,
`ru`, `tr`, `uk`, `zh-Hans` and `zh-Hant`. Players get those of the language their game is in, from the next time they sign
in. What a language leaves out shows in English.

## Player stats

Host also keeps the numbers of the Codex's player stats: kills, damage, heals, revives, containers and more, summed over all
raids, the items crafted at stations, and the raids of the last 14 days, at most 50. They start with the update that brought them. There is
nothing to set.

The rank on that page is the player's rank in [Trials](trials.md), with their points of the week. It shows once Trials are
open to them, from player level 15 on, and while a season runs.

## Not like the official game

- 41 texts name no quest and nothing to do. Players are known to have 23 of them, each the first one of its entry, such as those about
  Speranza and Shani. So these are open from the start, which is a conclusion. Nobody is known to have the other 18, such as all of those
  about the Androids, the Hotel Panorama Azzurro and the ARC Reclaimer. They stay locked.
- The text about the Deforester waits for a clue at the deforestation zone of Blue Gate. The game knows the clue but has it on no map.
- 8 more texts wait for something ARES doesn't have or count yet: the Hydra, the Practice Range, the Frigate's cargo, a Supply Call Station and an item used against the Emperor.
- How the official game counts some of the stats is a guess: damage to raiders is health and shield together, without what hits
  those who are down, a container counts once a raid when it is opened, crafting counts the items made and not the crafts (two
  bandages from one craft are two), research points don't count as crafted items, and a raid that a server error ended isn't
  listed.

## Console commands

| Command | What it does |
| --- | --- |
| `codex <account> list` | Shows how much of each entry the player has unlocked. `list <entry>` shows its texts and what unlocks them. |
| `codex <account> unlock <entry>` | Unlocks an entry. It also takes the id of a single text, or `all`. |
| `codex <account> reset <entry>` | Locks it again, also with a text's id or `all`. What everybody has and what the player's quests unlock stays, and what their items unlock comes back at the latest at sign-in. |

An entry is named as in the game's data without `codex_entry_`, such as `alcantaradam`. The player sees the change when they
next return to the menu.
