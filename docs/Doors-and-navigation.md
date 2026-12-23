# Doors and navigation

ORBIT uses the game's navigation data, [Pathing Fixes](https://github.com/MrFums/PathingFixes-SPT5) and its own planning/recovery layers. A target can be valid on the map but still require a longer route, stairs or a specific door approach.

## Ordinary doors

The system indexes map doors, tracks state changes and manages bot collision against the leaf. A closed door should block the bot; an opening/open leaf should not shove it. Eligible ordinary locked-door access depends on the relevant behaviour and personality rules.

**Padlocks.** Some doors and crates on 5.0 are shut with a padlock you have to shoot off. Bots can do it too, but only from the padlock side. From the far side they look for another way round. Padlocked crates can be looted.

After unlocking a door, bots go in and search the area behind it. They walk up to a door or switch before using it.

An authored Marked Rush and a powered multi-step operation have their own access paths. Native Ghost movement handles ordinary unlocked doors but wakes for unsupported special interaction. DoorDash is not an ORBIT dependency.

## Path planning and failure

Long-distance or partly reachable destinations can use intermediate connected approach legs. Floor-aware work avoids treating the point directly under an upstairs objective as arrival. Danger-area handling helps avoid known minefields and border hazards, but a modded map can introduce geometry the code does not know.

A bot pauses for legitimate work too: loot transfer, a door animation, regroup, camp, observation or combat. Recovery should not teleport it just because it has not moved during a valid activity.

## Technical deep dive

`NavJobExecutor`, frame search and objective queues pace expensive path/cover work. Strategies keep a destination; the movement system follows the current route and watches progress. Failed approaches are remembered to avoid selecting the same unusable point endlessly.

The ordinary no-progress watchdog can blacklist a destination after 30 seconds and release matching retained bot/squad targets for a new dispatch. Extraction uses separate eligibility/retry rules, so a failed route cannot silently remove spawn-side constraints.

Awake control and native movement handoff are explicit. ORBIT releases its mover hooks when another brain layer takes control, clears owned pauses and seeds/recoveries local navigation where supported. Native jump, vault, fall and landing states take priority over pose changes or new rescue attempts.

Squads give up on a rush, airdrop or objective they cannot reach and pick something else. Recovery progresses through local route/position checks. Some last-resort stuck recovery exists, but it is guarded against human visibility and unsafe placement. It is not normal travel, and a visible snap or persistent loop deserves a report. Ghost wake placement separately verifies ground and body clearance on the correct floor.

Door state uses events and a spatial index for nearby checks. Physical collisions are restored after wake because disabling colliders can lose Unity ignore-collision pairs. Multi-step interactions track ownership/revisions so delayed completion cannot overwrite a later human action. [Fika](Fika.md) adds network reconciliation for supported operations.

## Useful report details

Include the map, floor, door or landmark, bot name, approximate raid time, awake/Ghost state and whether it happened after combat. A replay plus performance/debug logs can distinguish expensive path search from an animation stall, unreachable floor or another controller still owning movement.

## Source references

These are the files behind this page.

- [Orbit/Systems/DoorSystem.cs](../Orbit/Systems/DoorSystem.cs)
- [Orbit/Systems/MovementSystem.cs](../Orbit/Systems/MovementSystem.cs)
- [Orbit/Navigation/NoBackpackExfil.cs](../Orbit/Navigation/NoBackpackExfil.cs)
- [Orbit/Systems/OperationInteraction.cs](../Orbit/Systems/OperationInteraction.cs)
- [Orbit/Systems/BotGroundPlacement.cs](../Orbit/Systems/BotGroundPlacement.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
