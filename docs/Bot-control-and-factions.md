# Bot control and factions

Two independent questions matter: **who chooses the bot's activity**, and **whether its body is awake**.

| State | Who chooses destinations? | Does it follow ORBIT zones? |
|---|---|---|
| ORBIT-controlled, awake | ORBIT outside combat; SAIN or native combat takes priority | Yes, where the objective uses zones |
| ORBIT-controlled, Ghost | ORBIT's objectives and movement | Yes |
| Native, awake | The game's AI | No |
| Native, Ghost | Supported native decisions, through ORBIT's Ghost adapters | No |

## Default control

ORBIT directs ordinary PMCs and eligible Scavs/PlayerScavs. Goons, Cultists and Bloodhounds have Vanilla opt-outs. **Vanilla raiders** and **Vanilla rogues** are ON by default, so those categories retain native behaviour.

**Black Division and RUAF are part of the base game on 5.0**, and ORBIT directs both by default. Each has a Vanilla switch, area roaming, looting, sprint, Ghost Mode and Ghost hearing settings, like the other categories. Some members always keep their native behaviour whatever the switch says: **Wedge**, who is treated as a boss, and **RUAF snipers**, who hold their posts like Sniper Scavs. Gluhar and his scout role are also explicitly excluded.

ORBIT directing a faction does not change its spawns, equipment or identity. It changes who directs its eligible non-combat activities. It does not turn every boss or faction bot into a full PMC objective user: main-objective generation is restricted to PMCs and AI PlayerScavs.

ORBIT stays off completely on **Icebreaker, Terminal and the tutorial**. Those maps are scripted, so every bot there keeps the game's own AI.

## Scavs, PlayerScavs and SAIN's Vanilla option

**Vanilla scavs in ORBIT** means ORBIT leaves regular bot Scavs to their original activity system. AI PlayerScavs are explicitly separate. **Vanilla Scavs in SAIN** controls SAIN's own participation. They are not the same switch, and SAIN not managing a Scav does not by itself prove that ORBIT cannot control it.

A native loot label such as `Go To Loot Point Node` can be correct for a native Scav. If an apparently eligible Scav never receives an ORBIT task, use a report to inspect its actual role, brain, layer changes and ORBIT registration. Do not diagnose this from the nickname or a single replay colour alone.

## Area roaming and sprint

Area roaming is rolled once per squad per raid. Defaults are **20% Scavs**, **100% Goons**, **100% Bloodhounds**, **100% Black Division** and **100% RUAF**. A failed roaming roll keeps a squad local; it does not disable ORBIT or freeze the squad.

Non-PMC sprint propensity defaults to **0 for Scavs** and **0.5 for the other listed categories**. It affects travel while ORBIT controls movement, not a fixed percentage of total raid time. PMC travel uses its personality settings. Native and SAIN combat movement retain their own rules.

Save and restart the game after changing Vanilla switches.

## Technical deep dive

`Plugin` registers `OrbitBrainLayer` at BigBrain priority **19** when SAIN is installed, below its combat layer at **20**. Without SAIN it uses **21**, just above the Scavs' native search layer, and yields to the game's own combat layers instead. The layer's constructor evaluates role exclusions before creating an ORBIT `Agent`. An excluded bot has no normal ORBIT objective agent, but the dormancy system can still track it as a native bot.

Role checks distinguish AI PlayerScavs from regular Scavs even when both use `assault`. Black Division and RUAF are recognised by their base-game roles, including squad leaders and followers. A role ORBIT does not know keeps its native behaviour.

When a higher-priority layer takes over, ORBIT releases its movement ownership and prepares the native mover to resume. The same physical bot is retained. A runtime brain recreation reuses its existing ORBIT agent instead of adding a second squad member.

See [Native Ghost behaviour](Native-ghost-behaviour.md) for the separate support rules used when bodies sleep.

## Source references

These are the files behind this page.

- [Orbit/Plugin.cs](../Orbit/Plugin.cs)
- [Orbit/Brain/OrbitBrainLayer.cs](../Orbit/Brain/OrbitBrainLayer.cs)
- [Orbit/Core/OrbitManager.cs](../Orbit/Core/OrbitManager.cs)
- [Orbit.Server/Config/OrbitServerConfig.cs](../Orbit.Server/Config/OrbitServerConfig.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
