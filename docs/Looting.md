# Looting

ORBIT uses its own loot selection and session logic on top of EFT's inventory APIs. Bots take real items from containers, loose loot and corpses. Those items can later be found on the bot or its body.

## Settings and item choice

PMCs, regular Scavs and AI PlayerScavs loot by default; the separate Goons, Black Division and RUAF loot switches default OFF. These switches apply to ORBIT's loot handling, not every native or third-party looting system.

Default detection distance is **80 m from the squad leader** for normal loot selection. The UI describes 0 as no ordinary limit; use a positive distance when testing special cases such as opportunistic airdrop discovery, which has its own checks.

PMCs judge value per inventory slot:

```text
value per slot = item value / occupied inventory area
```

A one-slot key worth 50k therefore scores 50k per slot, while an eight-slot item worth 60k scores 7.5k per slot. Personality pickup thresholds decide whether the item is attractive. Handbook/server-backed prices are used; this is not a live flea-market trading simulation. The rounds in an ammo box and the attachments on a gun count toward its value.

Regular Scavs instead use a **30% per-item chance** by default. AI PlayerScavs use the PMC-style value path, with fallback values rather than a PMC SAIN archetype. Money, fragmentation grenades and dogtags bypass the value/chance gate, but still need valid inventory space and a successful transfer.

**Corpse requires line of sight or squad kill** is ON by default. This prevents ordinary corpse dispatch from acting as global knowledge of every death. Boss Rush has its own local body-discovery rule, explained under [Rush objectives](Rush-objectives.md).

## Search and squad memory

A looter lies down or crouches beside a body and holds still while searching. While one bot searches, a squadmate can check a nearby item or container on the same floor, then take a turn at the same body for whatever is left.

Coverage makes a squad miss some opportunities; it is separate from the value decision for an item it actually evaluates. A rejected container is not always marked finished for everyone. A high-threshold bot can reject low-value items while a lower-threshold squadmate still gets a chance to collect them.

Containers and corpses are drained progressively. Nested contents are handled before their carrying container when appropriate. Secure containers are excluded, and PMC corpse melee equipment is preserved. Normal inventory limits remain meaningful.

A bot with a full backpack can rearrange its gear or drop cheaper items to fit a more valuable find. It keeps compatible magazines and ammo, grenades, medicine, keys, dogtags and quest items. Bots short on medical supplies can pick up medicine below their usual value threshold.

Padlocked crates can be looted once the padlock is shot off. See [Doors and navigation](Doors-and-navigation.md).

Nearby sweeps can continue after a pickup. Own-kill corpse collection and [squad cover](Squads-and-travel.md) can take priority over ordinary wandering. [Equipment upgrades](Equipment-upgrades.md) use additional scoring beyond the loot-value gate.

## Technical deep dive

The task layer first claims a loot waypoint and brings the bot into interaction range. `LootContainerAction` owns the task state; `OrbitLootHandler` runs the asynchronous search and transfer session. Sessions use cancellation/lifecycle guards so a removed bot, interrupted task or new owner cannot keep mutating a stale inventory.

The pickup pipeline checks the item, price/chance rules and free placement, then submits a native inventory transaction. Stats record successful gains, rather than granting a virtual value merely because the bot walked near a container. Those gains feed [loot extraction triggers](Extraction.md).

Work budgeting spreads item enumeration and transfers across frames. Claims and skip lists prevent repeated useless searches. A session that finds no acceptable value is different from one that is empty, inaccessible or interrupted. In-flight operations receive special handling before the parent objective can finish.

A bot that wakes halfway through looting starts the search animation again instead of having items jump into its bag. Ghost looting operates on the same real inventory while avoiding body-dependent interaction work. It is not an extra copy of the loot pool. Disabling **Ghost looting** stops ORBIT sleepers collecting along their routes; it does not replenish items already taken, and it is not a global switch for another mod's native loot behaviour.

## If a bot seems stuck looting

Check the active behaviour, whether it is awake, the target type and the time of the stall. Reproduce with Quiet OFF and all log levels selected, then export a [debug ZIP](Debug-reports-and-Raid-Review.md). A transfer, blocked approach, medical action and native loot patrol can all look like the same pause from a distance.

## Source references

These are the files behind this page.

- [Orbit/Looting/OrbitLootHandler.cs](../Orbit/Looting/OrbitLootHandler.cs)
- [Orbit/Tasks/Actions/LootContainerAction.cs](../Orbit/Tasks/Actions/LootContainerAction.cs)
- [Orbit/Systems/WaypointSystem.cs](../Orbit/Systems/WaypointSystem.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
