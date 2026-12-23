# Zones and map settings

Zones steer **ORBIT-controlled** movement. They do not spawn bots, create loot, rewrite navigation meshes or redirect bots that retain native behaviour.

## Draw and tune zones

Open the **Zone editor**, select the map and floor, then choose a native zone or **double-click the map** to add a custom one. Give custom zones clear names. Adjust position, radius, force, falloff, bot filters and floor selection, then save and test next raid.

- Positive force attracts eligible routing toward an area.
- Negative force repels it.
- Radius controls the influence area.
- Falloff controls how quickly influence fades with distance.
- **Kill mains** allows an eligible positive zone to host a Kills goal. It is not an order to instantly fight there.
- Bot filters limit which ORBIT categories see the zone. A native category is not taken over just because you select its name.

The editor's arrow preview helps show the combined field. A zone is a preference in routing, not a teleport or a hard command for every bot.

**Example: getting bots to a quest spot you are stuck on.** Double-click the spot, set a positive force and a radius that reaches the areas squads normally cross. Leave **Kill mains** ON if you want squads to hunt around it. Save and start a new raid.

Bot filters cover PMCs, Scavs, PlayerScavs, Raiders, Rogues, bosses, followers, Goons, Cultists, Bloodhounds, Black Division, RUAF and other bots.

## Floors

X/Z are horizontal world coordinates; Y is height. A top-down overlap does not prove that a stairway or door provides a route. Use floor filters for multi-storey buildings. Reserve, Customs and Interchange include their upper floors.

There is one entry per map. The 4.1 map-mod versions of Customs, Interchange and Lighthouse are the normal maps on 5.0, so their settings are merged into the normal entry. See [Coming from SPT 4.1](Installation-and-updating.md#coming-from-spt-41).

## Global field settings

**Zones and convergence** multiplies per-map radii, force and falloff. A force scale of zero disables that field contribution; a negative scale reverses attractions and repulsions.

**Attract scavs to active quest zones** is ON by default. When a human player in the raid has an unfinished kill-Scavs task for a place, nearby ORBIT-controlled Scav patrols within **700 m** drift toward it. Finished objectives stop attracting them.

**Player convergence is OFF by default.** When enabled for a map with convergence support, it adds a pull toward human positions. Ordinary main-objective selection does not know where you are; enabling convergence deliberately changes the movement field. A negative convergence force pushes away instead.

## Per-map behaviour

**Map settings** can override sleep/wake/hostile/scoped distances, ordinary and patrol guard durations, and Quest/Kills/Loot multipliers. Other settings remain global.

The inheritance order is **global -> map**. Resetting a map restores inheritance. This is different from setting a value to zero. Effective wake distance cannot exceed sleep distance, and minimum durations cannot exceed maximums.

## Technical deep dive

The map is divided into waypoint cells for practical routing and loot indexing. Native and custom zone definitions build an advection field, with independent scope information for bot types and floors. Radius and force are sampled from their configured ranges when that field is built. They are not a start-of-raid/end-of-raid timeline. Several influences, including a main objective and optional convergence, contribute to dispatch.

Shared `ZoneScope` treats a missing/null bot-type list as all categories, and an empty list as none. Floor membership uses map-specific vertical extents and, where needed, X/Z bounds. This is more precise than applying one universal Y height to every building.

Behaviour override resolution happens once per raid. Field attraction still needs a valid candidate and reachable route; no force can join disconnected NavMesh islands.

Zone packs use `orbit-zones/1` and include map definitions. The export can also carry `RushPoints`, so [captured doors](Door-capture.md) travel with the zone side of an addon. See [Presets and addons](Presets-and-addons.md).

## Source references

These are the files behind this page.

- [Orbit/Systems/WaypointSystem.cs](../Orbit/Systems/WaypointSystem.cs)
- [Shared/ZoneScope.cs](../Shared/ZoneScope.cs)
- [Shared/FloorCatalog.cs](../Shared/FloorCatalog.cs)
- [Shared/BehaviorSettings.cs](../Shared/BehaviorSettings.cs)
- [Orbit.Server/Zones/ZoneModels.cs](../Orbit.Server/Zones/ZoneModels.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
