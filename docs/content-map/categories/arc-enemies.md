# ARC enemies

[All content](../README.md) · [Current server support](../support.md)

![ARC enemies content map](arc-enemies.svg)

Each small cell represents one content piece. Green: **Done**; blue: **Partial**; orange: **Not implemented**; gray: **Not assessed**. Group sizes are balanced for readability. Internal names and availability still need review.

| Content | Status | Details |
| --- | --- | --- |
| <a id="content-root-1-0"></a>Bull Crab | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-1"></a>Chonk | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-2"></a>Chonk Platform Mortar | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-3"></a>Courier | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-4"></a>Elite Drone Flamethrower | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-5"></a>Hornet | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. |
| <a id="content-root-1-6"></a>Roll Bot Flamethrower | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-7"></a>Heavy Drone Laser | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-8"></a>Heavy Drone Missile | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-9"></a>Kebab Gatling | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-10"></a>Wasp | Partial | Operators can place a stationary Wasp (raid spawn-arc) or one at a map spawner (raid spawn-arc-at) that flies its idle movement along the spawner's route, keeping clear of trees, bushes and buildings. Player bullets hit it: it is knocked and spun by each hit (force set per firearm in bullet-impacts.json), recovers with its thrusters and returns to its route; the recovery is close to the game's but not identical. It takes damage per part with the game's health and weapon damage values (falloff, resistances, damage passed to the frame), and the shooter sees hit markers. Shot-off thrusters break away: it flies on three, falls when two are gone, and dies when its frame runs out of health, also from collisions or when stuck or upside down after landing; its wreck stays until the raid ends. It sees and hears players (its sight cone, bushes and walls, footsteps, shots, loud world noises such as a called elevator), turns alert and into combat with the client's lights and sounds, holds a stand-off position, chases and searches for a player it lost, then returns to its route; nearby Wasps join in. In combat it shoots bursts at its target the way the game does (warning sound, laser, guns tracking the player, muzzle flashes, tracers and impacts), with the burst and cooldown timings in arc-shooting.json; its bullets do no damage yet. It does not spawn by itself, and wreck looting and drops are not implemented. |
| <a id="content-root-1-11"></a>Meerkat | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-12"></a>Peppermint | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-13"></a>Spearmint | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-14"></a>Monolith | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-15"></a>Pinger | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-16"></a>Roll Bot Pop | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-17"></a>Rollbot Boom | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-18"></a>Roll Bot | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-19"></a>Shredder | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. |
| <a id="content-root-1-20"></a>Sniper | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-21"></a>Snitch Drone | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-22"></a>Snitch Drone Onboarding | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-23"></a>Tarragon 01 | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-24"></a>Tick | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-25"></a>Rose | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
| <a id="content-root-1-26"></a>Turret Enemy | Not implemented | ARC type identified. Server AI, attacks, damage and drops are not implemented. Display uses the internal type name. |
