# Troubleshooting

Start by checking the installed versions, the active preset and the logs. Loading successfully, owning a bot and successfully completing an objective are three different checks.

## Common symptoms

| Symptom | First checks |
|---|---|
| ORBIT is absent from F12 or the web UI | Check the package folders, required dependencies, server startup errors and duplicate DLLs. Client and server components do different jobs. |
| My changes have no effect | Confirm the active preset, save the change and start a new raid. Changes to Vanilla switches and personality names require a game restart. Check the effective map override too. |
| Scavs have no ORBIT main objectives | Scavs do not receive the PMC/PlayerScav main-objective sequence. Check their Vanilla switch and actual bot role. Native bots can still sleep and move in Ghost. |
| SAIN vanilla Scavs are not doing what I expected | SAIN's switch chooses its AI involvement. ORBIT's Vanilla switch chooses whether ORBIT directs them. Read [Bot control and factions](Bot-control-and-factions.md); do not infer ownership from the SAIN switch alone. |
| Every PMC behaves the same | Without SAIN, every PMC squad uses the Average personality. Install SAIN for varied squads. |
| ORBIT does nothing on Icebreaker, Terminal or the tutorial | Intended. Those maps are scripted and keep the game's own AI. |
| The lights went out on Labs | A squad took the lights-off objective. See [Multi-step operations](Multi-step-operations.md). |
| Too few bots spawn, or waves stop | ORBIT does not spawn bots. Check the spawn mod, its configuration and server errors. A comparison with ORBIT removed can help isolate an interaction, but the screenshot alone cannot identify the cause. |
| PMCs die too quickly | Determine whether deaths happen awake or in simulated Ghost combat. Awake aim/reactions/combat are handled elsewhere. Ghost frequency and lethality change simulated encounters globally, not just PMC survival. |
| A bot loops healing | Capture its timeline with Quiet OFF and every log level. Bot Healing Fixes is only guarded during native Ghost; awake healing still runs normally. |
| A group waits at an extract | Check native requirements, reachable approach, exit availability and special operation prerequisites. A no-backpack exit requires an actual backpack drop; a power exit needs the operation to succeed. |
| A rush never starts | Check bot type, personality chance, point weight, start window, candidate availability and path. Snipers also need a suitable weapon/optic. Random chances are not guarantees per raid. |
| Captured room point is wrong | White marks the door/approach; green marks the estimated loot area. Adjust Room loot X/Y/Z in the Rush UI and check the correct floor. |
| Capture shortcut does nothing | Enable Capture Rush door in F12. Aim at the door until its interaction menu appears. Check the shortcut and the status message. |
| A custom point is skipped | Confirm enabled state, map, category, weight, height, navigation access and any protected door rules. A coordinate inside a room does not prove it is reachable. |
| A distant bot is motionless | Check Ghost movement, native-Ghost support and its current native decision. Sleeping the body is different from having permission to simulate every possible native task. |
| Bots pause or animate oddly out of view | Isolate overlapping sleeping/animation mods, including the reported Smoothie combination. Keep logs and a reproducible example. |
| A zone I made on 4.1 looks out of place | Your own zones are never moved. Open the Zone editor and drag it, mainly on Customs, Interchange and Lighthouse. |
| A Fika client sees a closed door the host sees open | Verify the ORBIT version on every game instance, identify the bot owner and export both perspectives through the debug report. The bridge only covers supported interactions. |
| Loading stops at Starting local game / Deploying | Collect both client and server errors. This screen alone does not identify ORBIT as the cause. Do not repeatedly change unrelated settings before preserving the logs. |

## Check an installation

1. Stop the game and server before replacing their files.
2. Verify one matching ORBIT client/server pair and the required dependencies. Look for duplicate old DLLs in other plugin folders.
3. Start the server and inspect startup errors, then open its `/orbit` page.
4. Check the preset name, save state, map overrides and faction settings.
5. Start the game and check its startup log for missing dependencies, API binding failures or exceptions.
6. Reproduce with one controlled change. Keep the original preset backup.

See [Installation and updating](Installation-and-updating.md) for paths and rollback.

## Capture useful evidence

For a behaviour bug, set **Quiet logging OFF**, tick **all Log levels**, reproduce, then use **Create debug ZIP** in F12. For stutters, also enable **Performance logging before the raid**. These switches cannot reconstruct details from a previous run where they were disabled.

Include the map, approximate raid time, bot name if known, what you expected, what happened, and whether it was awake or in Ghost if known. In co-op, explain which game instance owned the bots. A short clip is useful for animation or geometry problems; the ZIP supplies the timeline. Full instructions: [Debug reports and Raid Review](Debug-reports-and-Raid-Review.md).

## What a code check can and cannot prove

The source can show whether a path exists, what its conditions are and how failure is handled. It cannot prove which conditions a specific bot encountered in your raid. Logs and a replay distinguish a bad setting, unavailable candidate, interrupted transaction, failed path, native behaviour and display-only issue. Avoid treating a plausible explanation as a confirmed diagnosis.

## Source references

These are the files behind this page.

- [Orbit/Plugin.cs](../Orbit/Plugin.cs)
- [Orbit/Brain/OrbitBrainLayer.cs](../Orbit/Brain/OrbitBrainLayer.cs)
- [Orbit/Helpers/DebugExport.cs](../Orbit/Helpers/DebugExport.cs)
- [Orbit/Helpers/DebugArchive.cs](../Orbit/Helpers/DebugArchive.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
