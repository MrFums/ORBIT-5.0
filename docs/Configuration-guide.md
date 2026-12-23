# Configuration guide

ORBIT has two settings surfaces. **The server web UI controls behaviour. F12 controls local tools and logging.**

## Web UI pages

| Page | What to configure |
|---|---|
| General | Squad rally. |
| Factions | Vanilla opt-outs, area roaming and non-PMC sprint propensity. |
| Looting | Who loots, detection distance, regular-Scav item chances, corpse discovery, weapon retention and magazine handling. |
| Extraction | Who may leave, wounded emergencies, solo loot departures and time windows. |
| Main objectives | Goal switches, objective mix, quest selection, full area searches, cooldowns and spread. |
| PlayerScav | AI PlayerScav objective count and mix. Extraction settings also appear on Extraction. |
| SAIN personalities | Brain-name mapping and five ORBIT archetype profiles. |
| POI guard | Time spent holding visited places and short patrol stops. |
| Ambush & camping | Kill ambushes, extract camps and airdrop approaches. |
| Multi-step objectives | Special access chains, their selection odds and timers, and the Labs blackout chance. |
| Rush objectives | Spawn, Boss, Marked, Sniper and Other point catalogues. |
| Ghost Mode | Sleeping, the awake limit, wakes, encounters, hearing and distant activity. |
| Zones and convergence | Global zone strength/radius multipliers, Scav attraction to active quest zones and optional player pull. |
| Zone editor | Individual map zones, floors, bot filters and exports. |
| Map settings | Selected behaviour overrides for one map. |
| Presets | Save, select, duplicate, export and manage combined settings and zones. |
| Updates | What changed in each version. |

The [settings reference](Settings-reference.md) lists compiled defaults and JSON names. Feature pages explain how the values interact.

## Saving and application time

The editor keeps a working copy and shows unsaved differences. Save writes the selected configuration; Discard restores the saved baseline. Check the active preset name before editing. Editing Default or an addon creates a personal copy.

Most behaviour changes apply **next raid**, not immediately to bots already in the current raid. Vanilla category switches and personality brain-name mappings require a **game restart**. On a setup where a different machine owns bots, restart the appropriate bot-running game process too.

Local F12 logging and authoring switches can be used during the current session. A captured door point is saved immediately, but squads use it from the next raid.

## How values work

- **Percentages:** `30` in a field labelled `%` means 30%. Some JSON probability fields instead use `0.30`; the UI converts them for display.
- **Weights:** divide the relative chances of eligible choices. They do not guarantee an event. Weight 0 removes a choice from that roll.
- **Ranges:** usually sample a value for a squad, objective or visit. They are not necessarily recalculated every frame.
- **Distances:** use metres in the game world. X and Z are horizontal; Y is height.
- **Time extraction windows:** use the percentage of total raid time **left**, not minutes or elapsed percentage.
- **Overrides:** an inherited field follows global settings. Explicit zero and inheritance are different.

For example, Quest/Kills/Loot weights of 1/2/1 produce a 25/50/25 mix for those eligible ordinary rolls. Extract-camp chance reserves its share first, and a rush can replace the first objective slot.

## F12 controls

| Control | Default | Purpose |
|---|---|---|
| Open web config UI | Button | Opens the actual SPT server address plus `/orbit`. |
| Quiet logging | ON | Suppresses ordinary verbose output, overriding the selected levels. |
| Log levels | Info, Warning, Error | Used when Quiet is OFF; enable all levels for a detailed bug report. |
| Performance logging | OFF | Records slow frames and detailed timings, independently of Quiet. |
| Create debug ZIP | Button | Collects the current/retained raid report. |
| Capture Rush door | OFF | Enables explicit door capture in raid. |
| Capture door shortcut | Left Ctrl + F8 | Captures the door currently shown by the interaction prompt. |
| Last door capture | Status | Shows the last capture result. |

The persistent config key for the capture toggle still says `Capture Marked Rush doors` for compatibility. Its displayed name is **Capture Rush door**. There is no separate capture toggle in the web UI.

**Diagnostics storage** in F12 controls how many raids of logs ORBIT keeps. The defaults are the 20 most recent raids and 5 GB, with older raids compressed first. See [Debug reports](Debug-reports-and-Raid-Review.md).

## Technical deep dive

`ConfigService` serializes behaviour keys in `snake_case`. Ghost Mode retains the older `ai_limiter` JSON key. `PresetService` owns the saved preset snapshots; `config.json` and map zone files are runtime mirrors. Hand-editing a mirror while the server is running is not a reliable way to change the active preset.

At raid creation, the client resolves configuration in this order: **global > map**. Only the explicitly supported map override fields participate. Validation checks finite values, supported ranges and min/max order. Unknown fields are ignored in the normal configuration merge; they do not create new features. Settings and points from a 4.1 configuration that used separate map variants are merged into the normal map once, on load.

## Source references

These are the files behind this page.

- [Orbit/Plugin.cs](../Orbit/Plugin.cs)
- [Orbit.Server/Config/ConfigService.cs](../Orbit.Server/Config/ConfigService.cs)
- [Orbit.Server/Presets/PresetService.cs](../Orbit.Server/Presets/PresetService.cs)
- [Shared/BehaviorSettings.cs](../Shared/BehaviorSettings.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
