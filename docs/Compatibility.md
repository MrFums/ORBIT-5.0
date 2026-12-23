# Compatibility

This page describes integrations present in **ORBIT for SPT 5, 1.0.0**. A code integration is not proof that every version, map and combination has been tested in a live raid. Keep a backup and change one overlapping system at a time when investigating a problem.

## Required components

| Component | Role |
|---|---|
| SPT 5.0.x | This release targets the 5.0 server API. Use dependency builds for your exact SPT version. |
| BigBrain 2.0.0 | Registers ORBIT's behaviour layer. Use the official release. |
| Pathing Fixes | Supplies door links, padlock rules and the navigation support ORBIT expects. |
| ORBIT server component | Supplies the configuration, presets, zones, web UI and report relay. Install it with the matching client. |

Use the links and package layout in [Installation and updating](Installation-and-updating.md).

## Other mods and systems

| Mod or category | Integration or practical advice |
|---|---|
| SAIN | Optional. Supplies combat AI and personalities. Without it, bots fight with the game's AI, every PMC squad uses the Average profile and sniper post retention is limited to ORBIT's own hold. Disable SAIN extraction when ORBIT is responsible for extraction. SAIN's vanilla Scav switch and ORBIT's vanilla Scav switch have different purposes. See [bot control](Bot-control-and-factions.md). |
| Bot Healing Fixes | An explicit compatibility guard skips its medicine routine while a bot is in native Ghost. Awake healing remains the mod's responsibility. An unrecognized API must not be assumed supported. See below. |
| Satellite | Optional. A live map and raid history in your browser, useful for watching what squads do off-screen. |
| Raid Review | Optional. The debug ZIP still includes Raid Review data when a compatible build is installed. This has not been tested on 5.0. |
| Fika | Built in, no separate addon. Use the same ORBIT version on every game instance involved. A co-op raid with two or more players has not been tested yet. See [Fika](Fika.md). The ordinary server process is not a bot host. |
| PiP Disabler | Optional integration reads its active optic, zoom and freelook state for scoped waking. It uses known API members and falls back to normal reads if they are unavailable. Remote scope views go through the built-in Fika support. |
| Pack 'n' Strap | Recognizes the mod's searchable belt in the corpse's armband slot so its contents can be considered during corpse looting. This is a targeted integration, not a replacement for that mod. |
| ABPS and other spawn/loadout mods | ORBIT starts managing eligible bots after they exist. It does not create spawn waves or pick initial loadouts. A spawn problem needs spawn-mod/server evidence. |
| Mods adding new bot factions | Not supported yet. Black Division and RUAF are covered because they are in the base game. |
| Modded quests | Their locations are used for Quest goals by default. Turn off **Main objectives > Include modded quests** to ignore them. |
| External AI limiters, including AILimit | Do not let two systems independently sleep or reactivate the same bots. Disable the overlapping limiter or ORBIT Ghost Mode. |
| Questing Bots / Looting Bots / Phobos | Objective, movement and looting ownership can overlap. Avoid having both systems direct the same bots; also disable overlapping sleeping. ORBIT has its own objectives and looting and does not require these mods. |
| DoorDash | Not an ORBIT requirement. ORBIT implements the door interactions needed for its own routes and operations. An additional door mod still needs testing for ownership conflicts. |
| Smoothie | Users, including ORBIT's author, have reported off-screen movement/animation pauses with the combination. It is not recommended with ORBIT until isolated tests establish that the installed versions work together. This is a reported interaction, not a claim that every Smoothie setting or version is broken. |
| Map mods | The 5.0 versions of Customs, Interchange and Lighthouse are the normal maps. A mod that changes geometry, moves doors or cuts paths still needs suitable points and navigation data. |
| Fog and graphics mods | Ghost visibility reads gameplay weather and supported AI vision information. It does not sample every visual fog volume or rendered pixel. A visual mod looking darker or foggier does not prove identical Ghost vision. |
| Mods changing awake aim, reactions or healing | Those behaviours remain with SAIN or native AI and the respective mods. ORBIT does not globally rebalance awake combat. |

## Bot Healing Fixes: exact boundary

The compatibility code looks for the known asynchronous medicine method and guards it before it touches a sleeping native bot. A compatible blocked call completes without running that body's medicine work. When the bot is awake, ORBIT lets the original routine run.

If the required hook cannot be installed, the native Ghost system avoids assuming that sleeping with that integration is safe. This is deliberately narrower than disabling Bot Healing Fixes for the entire raid. A bot stuck healing while awake still needs a timeline and logs to identify the cause. [Create a debug report](Debug-reports-and-Raid-Review.md) with Quiet logging OFF and all log levels enabled before reproducing it.

## Compatibility decisions in the code

ORBIT combines explicit BepInEx dependencies, optional plugin detection, guarded reflection and bot-role policies. Required dependencies fail visibly at startup. Optional integrations should either bind to the known interface or leave a fallback, rather than scan every loaded assembly during each bot update.

The main boundary is **who owns the bot right now**: native AI, ORBIT travel, a loot transaction, a special operation, combat, or Ghost. Good compatibility preserves that boundary. A mod being loaded successfully is only the first check; movement, interruption, wake and raid cleanup also matter.

## Source references

These are the files behind this page.

- [Orbit/Plugin.cs](../Orbit/Plugin.cs)
- [Orbit/Brain/OrbitBrainLayer.cs](../Orbit/Brain/OrbitBrainLayer.cs)
- [Orbit/Patches/BotHealingFixesCompat.cs](../Orbit/Patches/BotHealingFixesCompat.cs)
- [Orbit/Interop/PipDisablerCompat.cs](../Orbit/Interop/PipDisablerCompat.cs)
- [Orbit/Looting/PackNStrapCompat.cs](../Orbit/Looting/PackNStrapCompat.cs)
- [Orbit/Systems/GhostVisibility.cs](../Orbit/Systems/GhostVisibility.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
