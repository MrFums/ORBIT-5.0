# Objectives

An ORBIT-controlled PMC or AI PlayerScav squad receives a raid plan. Smaller jobs, such as opening a container or taking a cover point, support that plan.

## Ordinary main objectives

| Type | Destination and completion |
|---|---|
| Quest | Visit a reachable EFT quest trigger location. This is bot activity, not progression of the human player's quest. |
| Kills | Search or hold an eligible hotspot for a sampled duration. The bot does not receive the player's live position from this goal. |
| LootValue | Work a rich loot cell and nearby loot until completion or the engaged-time limit. Some become a full area search. |
| Extract camp | Pursue after the other mains, then hold until the time-based departure. |

Special [rush objectives](Rush-objectives.md) can occupy the first main slot. A LootValue roll can become a [multi-step loot operation](Multi-step-operations.md). Airdrops and gunfire can create temporary detours.

Regular Scavs, bosses, Goons, Raiders, Cultists, Bloodhounds, Black Division and RUAF do not receive the full PMC/PlayerScav main-objective list. Eligible ORBIT-controlled categories still use ordinary dispatch and category-specific movement.

## Settings

**Main objectives** has the master switch and a PMC switch. AI PlayerScavs have their own enable switch, count and mix. Turning off mains leaves ordinary dispatch; it does not disable ORBIT completely.

Global and map-specific Quest/Kills/Loot multipliers adjust the personality mix before normalization. All three effective weights at zero fall back to loot. A zero Kills multiplier does not disable every other source of fighting or all rush goals.

### Quest selection

Squads favour quests suited to the bot's level. **Favor active player quests** is ON by default: a quest with a reachable step that a human player in the raid still needs gets **4x** its usual selection weight. Set the multiplier to 1x, or turn the switch off, if you do not want your own quests to matter. Locations from modded quests are included unless you turn them off.

### Full area search

A LootValue objective has a **20% chance** to become a full search. The squad then checks every eligible container and loose item it can reach in the area, with no objective timer. Item filters still apply.

### Timers

The default LootValue engaged-time limit is **300 s**. Loot-cell revisit cooldown is **600 s** and patrol-point cooldown **180 s**. These limit repeated visits; they do not delete loot from the world. Lower corpse-scan intervals make fresh-body detection more responsive at a CPU cost.

## Technical deep dive

The plan is generated after the squad's role and personality are known. Quest candidates come from map trigger data, kill anchors from eligible positive-force zones, and loot anchors from the high-value cell pool. The generator never uses the human player's location. The player's unfinished quests only raise the weight of matching quest locations, as described above.

The sequence is:

1. Check the global/category gates and resolve the objective count.
2. Build effective ordinary weights from the profile and map/global multipliers.
3. Roll an eligible PMC rush and reserve the first slot if successful.
4. For remaining slots, reserve extract-camp chance, then divide the remaining roll among Quest, Kills and LootValue.
5. Try a multi-step operation when a LootValue roll and its operation chance qualify.
6. Fall back to a rich loot area if a requested ordinary anchor cannot be produced.
7. Avoid duplicate cells/operations within the squad where possible and move the single extract camp to the end.

Different squads may intentionally select the same location. This creates encounters without directing them at the player. Quest reachability checks are queued across frames and reuse results for identical trigger positions.

Movement toward a main uses smaller approach points and member assignments. Completion, failure and extraction update the state rather than simply leaving an old target attached. Combat can interrupt work; bounded timeouts and failure memory keep an unreachable destination from being retried forever.

## Limits

Quest visits do not prove the bot has a full quest inventory or simulates the whole EFT quest economy. Zone attraction cannot make a disconnected floor reachable.

## Source references

These are the files behind this page.

- [Orbit/Sain/MainObjectiveBuilder.cs](../Orbit/Sain/MainObjectiveBuilder.cs)
- [Orbit/Systems/WaypointMainGeneration.cs](../Orbit/Systems/WaypointMainGeneration.cs)
- [Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs](../Orbit/Tasks/Strategies/GotoObjectiveStrategy.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
