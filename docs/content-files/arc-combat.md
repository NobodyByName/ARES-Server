# ARC combat

[All content files](README.md) · [ARC movement](arc-movement.md) · [ARC awareness](arc-awareness.md)

- [Shooting](#shooting): when and how ARCs fire
- [Self-destruct](#self-destruct): when a Pop blows itself up
- [Damage to ARCs](#damage-to-arcs)
- [Bullet force](#bullet-force): how hard your bullets push them

Each ARC ARES can spawn has its own file: `arcs/wasp.json`, `arcs/hornet.json` and `arcs/pop.json`. A Pop doesn't shoot: it
[blows itself up](#self-destruct).

## Shooting

`shooting` in an ARC's file sets when it fires and how well it aims. The weapon itself (damage, single shot or burst, bullet
speed and range) comes from the game data. To change how much damage players take, use `damageMultiplier` in
[`player-damage.json`](players.md#damage-and-death).

**To make ARCs easier to fight:** raise `aim.spreadDegrees` or `start.reengageSeconds`.

| Field | Meaning |
| --- | --- |
| `start.firstDelaySeconds` | Wait before the first burst of a fight, drawn between `min` and `max`. |
| `start.reengageSeconds` | Wait between bursts. |
| `start.sightRequired` | `true`: only starts a burst while it sees its target. |
| `start.maxTiltDegrees` | Doesn't start a burst while tilted more than this. |
| `start.maxDistance` | Doesn't start a burst on a target farther than this. |
| `timing.windUpExtraSeconds` | Added to the weapon's wind-up. |
| `timing.windDownExtraSeconds` | Added to the weapon's wind-down. |
| `aim.height` | Height above the target's feet it aims at. |
| `aim.spreadDegrees` | How far bullets stray from the aim. 0 is perfect. |
| `aim.trackInBurst` | `true`: aims every shot anew. `false`: the whole burst goes where it first aimed. |
| `aim.stampPerSecond` | Technical: rate of the turret aim's time stamp. Leave it. |
| `target.radius`, `target.halfHeight` | Size of the capsule around the target that counts as a hit. |
| `audience.bulletEffectRange` | Players this close to the muzzle see the bullets. |
| `audience.impactEffectRange` | Players this close to an impact see it. |

A burst always stops when the ARC dies or loses its target or weapon. `interrupt` can also stop it when the target gets out
of sight:

| Field in `interrupt` | Meaning |
| --- | --- |
| `onSightLossInWindUp` | Stop while still winding up. |
| `onSightLossInBurst` | Stop while firing. |
| `sightLossGraceSeconds` | How long the target must be out of sight first. |

Bullets take time to arrive and drop on the way, so a slow one can be dodged. They hit the first player in their path, not
only the one they were fired at. A Hornet's bolt also stuns: 1 second without shooting, reloading, jumping or using items,
then 3 seconds during which another bolt can't stun.

Raid logs each burst as a `raid_arc_shot` event, with the shots aimed right at where the target stood.

## Self-destruct

`selfDestruct` in `arcs/pop.json` sets when a Pop stops beside its target and blows up. The explosion itself (damage, reach
and wind-up) comes from the game data. It hurts players and other ARCs. A Pop shot dead first doesn't explode.

| Field | Meaning |
| --- | --- |
| `triggerDistance` | It starts when its target is this close. |
| `sensedSeconds` | Only on a target it saw or heard at most this long ago. |
| `windUpExtraSeconds` | Added to the explosion's wind-up. Raise it to leave players more time. |
| `carryOnWithoutTarget` | `true`: once started, it explodes even if its target gets away. `false`: it stops, and may start again. |

## Damage to ARCs

`arc-damage.json` holds the damage rules the game files lack. Every ARC part belongs to a resistance group: `normal`,
`armor`, `sturdy`, `weak`, `critical` or `fragile`.

| Field | Meaning |
| --- | --- |
| `resistances` | Share of `physical`, `fire`, `electric` and `melee` damage each group ignores. 0.6 blocks 60 %, −0.5 adds 50 %. |
| `explosive` | Explosive resistance, worked out from the physical one: `1 − (1 − physical × factor) × scale`. |
| `propagation` | Share of a part's damage passed on to the `frame` and to the `parent` part, per group. |
| `preferParentPropagation` | The same, for parts the game marks as preferring their parent. Armor keeps its own values. |
| `ineffectiveShare` | A hit counts as ineffective when at most this share of its damage gets through. |
| `maxFalloff` | Highest multiplier a firearm's distance curve can give. |

Per ARC, `damage` in its own file:

| Field | Meaning |
| --- | --- |
| `collisionDamage` | Frame damage from crashing, by how hard: `verySmall` to `veryHeavy`. |
| `stuckSelfDestructSeconds` | A broken ARC stuck on the ground destroys itself after this long. |
| `upsideDownSelfDestructSeconds` | The same for an ARC lying upside down. |

## Bullet force

`bullet-impacts.json` sets how hard each firearm's bullets push an ARC. It doesn't change damage.

| Field | Meaning |
| --- | --- |
| `firearms` | Force by firearm technical name: `verySmall`, `small`, `medium`, `heavy`, `veryHeavy` or `none`. |
| `default` | Force of any firearm not listed. |

How much an ARC reacts to each force is [`physics.hitMultipliers`](arc-movement.md#physics) in its own file.
