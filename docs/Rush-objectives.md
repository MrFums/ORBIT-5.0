# Rush objectives

A rush gives an eligible **PMC squad** an early special goal. It occupies the first main-objective slot when selected. AI PlayerScavs do not roll rush objectives.

The master switch defaults ON. Personality rush chances are **5% Timmy, 15% Cautious, 25% Average, 50% Aggressive and 80% Very aggressive**. That is the chance to try a rush, not a guarantee of a particular target.

## Rush types

| Type | What the squad does |
|---|---|
| Spawn | Searches configured spawn sectors, excluding its own nearby sector. It does not read a live list of human spawn positions to hunt the player. |
| Boss | Searches configured sites for a resident boss. It does not spawn that boss. |
| Marked | Reaches an exact door, opens it if supported and searches the room. It also works for ordinary unlocked doors. |
| Sniper | Sends a suitable scoped member to an authored firing site. See [Sniper objectives](Sniper-objectives.md). |
| Other | Visits a custom point to Search, Camp, Loot or Camp then loot. The JSON kind is `Custom`. |

Each category has a relative weight and start window per personality. The default spawn start window is **120 s**; the other categories default to **600 s**. A late-spawning squad can therefore be ineligible even with a high chance. A category with no eligible points cannot be selected.

## Spawn and boss behaviour

Spawn defaults use an **80 m own-spawn exclusion**, **two sectors** and a **300 s deadline**. The point's radius also contributes to the own-spawn exclusion check. Authored sectors are places to search, not guaranteed occupants. The built-in sectors come from the game's own PMC spawn points on 5.0.

Boss selection chooses a configured resident boss and can search that boss's multiple sites. A sighting can finish the search and let normal combat proceed. The squad remembers its own boss kill even if the killer dies. Discovering the boss body within **30 m**, with **2.5 m vertical tolerance**, also ends the search and offers an eligible survivor a bounded loot attempt. Combat and urgent extraction can interrupt collection.

Interchange includes Tagilla's sites, **OFF by default**. Turn them on under **Rush objectives > Boss** if you want squads to go for him. Gluhar only has sites on Reserve, because that is the only map he spawns on.

Sanitar has sites at the port, the greenhouses and the resort. In the unmodded game he only spawns at the port or the greenhouses on 5.0; the resort sites are for spawn mods that still put him there.

## Marked room behaviour

The point contains a door ID, approach coordinates, a loot centre and a radius. The squad opens an eligible door and searches the room, allowing another member to try remaining loot when the first cannot carry it. Room completion is not just a fixed short pause outside the doorway.

Built-in rooms are Dorms 314 on Customs, the three marked rooms on Reserve, the Abandoned factory on Streets and the **Substation marked room** in the Lighthouse water treatment plant. This is not limited to BSG's marked rooms. Custom rooms can be added with [Door capture](Door-capture.md). **Powered doors protected by a multi-step sequence cannot be bypassed** through Marked Rush. The Mysterious room is excluded because its special passages and exit are unsupported.

The room plan can unlock an ordinary eligible lock without requiring a physical inventory key. This is a bot behaviour rule, not proof that the corpse will contain the key. Generic incidental locked-door chance and an explicitly selected Marked Rush are different paths.

## Other point behaviours

- **Search:** patrol/search the point for its search duration.
- **Camp:** hold after arrival for the configured camp time.
- **Loot:** search the configured loot radius for up to the loot time limit.
- **Camp then loot:** perform both phases in that order.

Camp time starts after arrival and pauses during combat or own-kill detours. An inventory transfer already running can finish before the loot phase ends. Other members hold nearby positions. Existing older points default to Search.

## Technical deep dive

`RollRushMain` builds eligible point pools before choosing a category by weight. It checks map, enable/weight, start window, spawn exclusion, boss residency, door existence/protection and sniper equipment. It then selects a point by point weight; Boss can expand that choice to the selected boss's sites.

`RushPlan` owns travel, approach retries, search/room state, claims and cleanup. Default total travel timeout is **600 s**. Route searches use the shared objective budget and can look for stairs rather than accepting a point on the floor directly below the target. Failed paths, blocked interactions and missing targets produce bounded retries or a skip.

Marked room scope uses a suitable native indoor audio room when available, with the configured centre/radius as fallback. The actor must reach a valid interaction position and clear physical reach checks before operating a closed door. Open doors go directly to the room stage. No objective grants the player a quest, creates loot or creates a boss.

## Source references

These are the files behind this page.

- [Shared/RushSettings.cs](../Shared/RushSettings.cs)
- [Shared/RushDefaults.cs](../Shared/RushDefaults.cs)
- [Orbit/Systems/WaypointRush.cs](../Orbit/Systems/WaypointRush.cs)
- [Orbit/Systems/RushPlan.cs](../Orbit/Systems/RushPlan.cs)
- [Orbit/Systems/RushPlan.Custom.cs](../Orbit/Systems/RushPlan.Custom.cs)
- [Orbit/Systems/BossRushLoot.cs](../Orbit/Systems/BossRushLoot.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
