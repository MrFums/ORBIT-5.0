# Ambush and camping

ORBIT can hold a kill hotspot or plan an extract camp. Both are available to eligible PMCs and AI PlayerScavs. Airdrop holds share this settings family but have their own [feature page](Airdrops.md).

## Kill ambush

A Kills main can roll an ambush instead of ordinary roaming. The squad searches for usable cover and sightlines around the hotspot, with spacing between members. It is still pursuing its Kills objective; holding cover does not automatically mean it is stuck.

Default kill-ambush chances are 15% Timmy, 65% Cautious, 30% Average, 15% Aggressive, 5% Very aggressive and 25% PlayerScav.

## Extract camp

An extract-camp main reserves a portion of ordinary objective rolls. A squad can have **at most one** and pursues it **after its other mains**. It then holds until its time-based extraction departure, while emergency departures remain possible.

Default chances are 5% Timmy, 25% Cautious, 10% Average, 5% Aggressive, 2% Very aggressive and 10% PlayerScav. These are selection chances, not a percentage of all extracts occupied at any instant.

Old `extract_duration_min` and `extract_duration_max` values remain in the saved schema for compatibility. **They do not set the current extract-camp hold length.** Use the time extraction window to understand departure.

## Position settings

The system defaults ON for both categories, with **Require cover ON**, **4 m member spacing**, **60 s check interval**, **300 s cooldown** and **120 s travel timeout**. Hotspot cover is searched at 10-35 m from its target; extract positions default to 20-45 m. The search radius and valid routes also constrain choices.

Turning cover requirements off can permit less convincing holds. Increasing search radius does not make blocked floors or closed access routes navigable.

## Technical deep dive

`AmbushDirector` checks whether the squad is available before planning: no conflicting rush/operation, extraction, combat, corpse escort or incompatible item work. Cover formations are searched incrementally under a shared budget. The plan assigns independent positions and tracks arrival, holding, interruptions and release.

Extract-camp eligibility and approach are separate from ordinary extraction. A camp is a place to wait near a useful exit, not permission to extract through any requirement. The main is moved to the end of the objective list, and the raid-time extraction check completes an active camp when its departure threshold arrives.

Ghost extract campers have a local encounter rule: hostile Ghost members within **30 m** can make contact as nearby heard activity even when the normal distant visual-contact path would not select them. This is local to the encounter; it is not global knowledge of players heading for an exit.

When investigating an idle squad, check whether its current objective is an ambush, a sniper hold, a POI guard or an actual navigation failure before changing timers.

## Source references

These are the files behind this page.

- [Shared/AmbushSettings.cs](../Shared/AmbushSettings.cs)
- [Orbit/Systems/AmbushDirector.cs](../Orbit/Systems/AmbushDirector.cs)
- [Orbit/Tasks/RaidTimeExtraction.cs](../Orbit/Tasks/RaidTimeExtraction.cs)
- [Orbit/Systems/CampPlan.cs](../Orbit/Systems/CampPlan.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
