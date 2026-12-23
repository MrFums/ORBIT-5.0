# Ghost Mode

Ghost Mode is ORBIT's built-in CPU limiter. It sleeps distant bots' expensive physical bodies while supported behaviour continues outside that body. It is ON by default.

An ORBIT-controlled Ghost can continue its route, objectives and enabled looting. A native Ghost can continue supported native behaviour through adapters. Sleeping is not despawning: the bot retains its identity, equipment and raid state.

## Main controls

| Setting | Default | Meaning |
|---|---|---|
| Enable Ghost Mode | ON | Master switch. |
| Ghost movement | ON | Sleepers continue supported routes; OFF holds them in place. |
| Vanilla bot movement | ON | Keeps bots ORBIT does not control moving while asleep. Requires Ghost movement. |
| Ghost looting | ON | ORBIT-controlled sleepers continue looting. |
| Let everyone sleep | ON | No permanent awake population floor. |
| Maximum awake bots | 0 | No limit at 0. Otherwise caps how many individual bots are awake, nearest squads first. It takes priority over the minimum. |
| Minimum awake bots | 6 | Used only when Let everyone sleep is OFF, with a small-population cap. |
| Sleep distance | 250 m | Standard-policy distance beyond every relevant human before sleep is considered. |
| Wake distance | 200 m | Player proximity wake distance. |
| Hostile wake distance | 75 m | Nearby awake hostile encounter range, subject to the encounter policy. |
| Wake interval | 50 ms | Pacing after ordinary activation completes. Urgent wakes can bypass it. |
| Scoped wake | ON, max 800 m | Extends waking ahead of a magnified optic. |
| Wake bots for spectating | ON | Wakes the map when no human remains actively playing. |

Distance alone does not force a bot to sleep. Combat, damage, targeting, medical/body operations and unsupported native actions can keep it awake.

## Bot-type switches

Scavs, Goons, bosses/followers, Cultists, Raiders/Rogues, Bloodhounds, Black Division, RUAF and Others have default-dormant toggles, all ON in a fresh config. They use a tighter sleep policy and do not occupy the standard awake-population floor.

Turning a category's dormant toggle OFF has two effects depending on control: an ORBIT-controlled member falls back to the standard policy; a native member of that category is left outside this native sleep handling. This is not the same as the **Vanilla** switches on Factions.

The BTR is excluded. See [Native Ghost behaviour](Native-ghost-behaviour.md) for supported native activities.

## Maximum awake bots

If crowded raids are hard on your CPU, set a maximum. Nearby squads get priority and stay together. Visible bots, close encounters and ongoing fights can still take you over the limit for a while.

## Encounters and scopes

**Ghost meets awake bot** defaults to putting the awake group into Ghost when it can safely sleep. Otherwise the Ghost wakes. Choosing **Wake the Ghost group** uses that approach directly. Player distance, combat and other protections still apply.

Scoped wake widens the active area in front of a magnified view. It uses a cone wider than the visible scope and obstruction checks to reduce obvious pop-in. It does not wake every bot within 800 m in every direction. PiP Disabler has a dedicated optional integration; see [Compatibility](Compatibility.md) and [Fika](Fika.md).

## Technical deep dive

The dormancy system evaluates sleep/wake policy at **0.5 s intervals** and keeps per-raid registries of sleeping profile IDs and brain/mover state. ORBIT's manager, strategy and navigation data remain outside the bot GameObject. Deactivation removes much of EFT/SAIN's body cost while ORBIT's lighter route work continues.

Standard sleep and wake distances provide spatial hysteresis. Default-dormant sleep distance is derived as `max(wake * 1.1, wake + 15)`, which is 220 m for the default 200 m wake distance. Temporal guards prevent immediate sleep/wake oscillation. A minimum awake population, when enabled, applies only to standard-policy bots and caps itself for small populations.

The lifecycle is roughly:

```text
Awake -> eligible for sleep -> prepare native/ORBIT state -> Ghost
Ghost -> movement, objectives and supported simulation
Ghost -> wake requested -> validate ground/body placement -> activate -> Awake
```

Wake restores activation state, movement ownership and door-collision handling. Placement checks stay on the current floor and look for nearby safe lateral positions if necessary. A blocked member can be retried without preventing other members from waking. Corpses are reactivated during removal so they do not remain hidden in a sleeping object.

Ordinary wakes share an activation budget. The cooldown begins after the activation completes; it is not a sleep that blocks the game thread. Urgent reasons such as damage or actual threat can bypass the ordinary queue. Increasing the interval cannot remove all activation stalls without affecting wake timing.

When the last active human dies or extracts, spectator mode suspends Ghost activity and wakes bots after confirming the empty-player state. A headless host is not counted as an active human. A freecam on the PC hosting the raid is: bots near the camera wake up as they would near a player. The system avoids this during initial loading before it has observed a player, and can resume if a human returns.

## Source references

These are the files behind this page.

- [Orbit/Systems/DormancySystem.cs](../Orbit/Systems/DormancySystem.cs)
- [Orbit/Systems/GhostWakeBudget.cs](../Orbit/Systems/GhostWakeBudget.cs)
- [Orbit/Systems/GhostBodyTransition.cs](../Orbit/Systems/GhostBodyTransition.cs)
- [Orbit/Systems/BotGroundPlacement.cs](../Orbit/Systems/BotGroundPlacement.cs)
- [Orbit/Systems/DormancySystem.Spectators.cs](../Orbit/Systems/DormancySystem.Spectators.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
