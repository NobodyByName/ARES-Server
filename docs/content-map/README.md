# ARES content map

[Back to ARES-Server](../../README.md) · [Current server support](support.md)

![ARES content overview](overview.svg)

Each small cell is one content piece, coloured by [status](#statuses). Group sizes are balanced for readability.

## Explore content

- [Core mechanics](categories/core-mechanics.md)
- [Maps](categories/maps.md)
- [ARC enemies](categories/arc-enemies.md)
- [Weapons & gear](categories/weapons-gear.md)
- [Items](categories/items.md)
- [Blueprints](categories/blueprints.md)
- [Workshop](categories/workshop.md)
- [Outpost](categories/outpost.md)
- [Skill tree & levels](categories/skill-tree-levels.md)
- [Projects](categories/projects.md)
- [Quests](categories/quests.md)
- [Events](categories/events.md)
- [Codex](categories/codex.md)
- [Traders & NPCs](categories/traders-npcs.md)
- [World objects](categories/world-objects.md)
- [Appearance](categories/appearance.md)
- [Store & Reward Pass](categories/store-reward-pass.md)

## Statuses

An entry is judged on what it does itself. Mechanics that many entries share (crafting, PvP, quests…) are entries of their own under Core mechanics, and an entry that only waits on them names them.

| Status | Meaning |
| --- | --- |
| Not assessed | Nobody has checked it yet. |
| Not implemented | Checked; nothing works yet. |
| Present | The server knows and handles it, but it does nothing yet (an item can be held and carried, but not used). |
| Working | Its main behaviour works; some of its own parts are missing. |
| Almost complete | Everything it does itself works; what is left waits on other entries, which it names. |
| Done | Nothing is left. |

What an entry does itself, by kind:

| Kind | Its own behaviour |
| --- | --- |
| Material, trinket, key, study item | Held, stacked, weighed, valued and sold, carried in raids, found in loot, brought home; a key also opens its door. |
| Consumable, gadget, throwable | The above, plus its effect in a raid. |
| Weapon | The above, plus drawing, firing, reloading and damage. |
| Shield, augment | The above, plus equipping it and its protection or loadout frame. |
| Blueprint | The above, plus learning it. |
| Map | Loading in, moving, looting and extracting on it. |
| ARC | Spawning, moving, noticing players, attacking, taking damage and dying. |
| Mechanic | The behaviour it names. |

## Interactive view

Open the [interactive view](https://nobodybyname.github.io/ARES-Server/content-map/), or open `index.html` in a browser from a checkout, to use zoomable groups, content selection and direct links to entries. All required scripts and styles are included; no server or external downloads are needed locally.

## Updating the map

Edit the labels, statuses, notes and `waitingOn` ids in `content.js` (an entry another one waits on carries an `id`), then run:

```sh
node tools/render-content-map.mjs
node tools/render-content-map.mjs --check
```

The interactive view, README image and category pages use the same content tree.
