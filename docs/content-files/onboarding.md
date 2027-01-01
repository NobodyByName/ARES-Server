# A new player's first raid

[All content files](README.md) · [Content map](../content-map/README.md) (what works)

The game has a small raid that a new player goes through alone: a stormy night, a street, a gas station with a raider on its
roof, an ambush at a door and an elevator. After it the player makes their character. What lies in it is in
`loot-contents.json` ([loot](loot.md)).

Whoever goes down there doesn't lose the raid. They get up again 3.5 seconds later at the last checkpoint they reached, with full
health. Only giving up ends it, and it starts over the next time.

## The raider on the roof

The raider notices a player who walks up to the gas station, or who shoots them, and starts to shoot 3.2 seconds later. They
hit at most three times, for 15 damage each, and only shoot while they see the player. Players can shoot them. If they still live
after 12 seconds, a Wasp comes and kills them, which every player's game plays by itself.

`onboarding.json` sets the rest:

| Field | Meaning |
| --- | --- |
| `raiderShotSeconds` | Seconds from one shot of the raider to the next (0.1 to 60). |

## What is a guess

The game files hold the places, the times, the raider's health, their damage and how often they hit. These are ARES's guesses:

- How fast the raider shoots: as fast as their gun can.
- That they shoot no more once the Wasp comes for them.
- That their shots land on the player's body, never on the head or the legs.
