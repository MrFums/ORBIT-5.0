# Personalities

SAIN assigns a personality. ORBIT maps its name to one of five simpler archetypes and uses that profile for activities outside combat and some Ghost simulation decisions.

**SAIN is optional on 5.0. Without it, every PMC squad uses the Average archetype**, so the other four profiles have no effect.

| ORBIT archetype | Default SAIN names | Typical style |
|---|---|---|
| Timmy | Timmy | Short plans, low pickup threshold, irregular choices. |
| Cautious | Rat, Coward, SnappingTurtle | More looting, cover and careful searching. |
| Average | Normal; also the fallback for unlisted names | Balanced goals. |
| Aggressive | Wreckless, Chad | More kill goals, selective loot and faster travel. |
| Very aggressive | GigaChad | Strong kill focus, very selective loot and short holds. |

Brain-name matching is case-insensitive. Preserve SAIN's spelling, including `Wreckless`. Changing these name lists needs a game restart. Numeric tuning normally applies next raid.

## Important defaults

| Archetype | Ordinary Quest / Kills / Loot mix | Main count | Pickup minimum per slot | Individual loot extract threshold | Loot coverage |
|---|---|---|---|---|---|
| Timmy | 29 / 29 / 42 | 1-2 | 0 roubles | 250k-500k | 30-50% |
| Cautious | 23 / 6 / 71 | 2-4 | 5k | 400k-800k | 85-95% |
| Average | 34 / 33 / 33 | 1-5 | 10k | 500k-1m | 65-75% |
| Aggressive | 18 / 64 / 18 | 2-4 | 15k | 1m-1.5m | 50-60% |
| Very aggressive | 6 / 83 / 11 | 2-5 | 20k | 1.5m-3m | 30-45% |

These are fresh defaults, not values forced onto an existing custom preset. Global or map objective multipliers change the mix. Rush and extract-camp selection also affect the final list.

## What you can tune

Each archetype controls objective weights/count, loot coverage, pickup threshold, loot extraction range, locked-door chance, sprint propensity, nearby loot sweep radius, member spread, kill-area duration and the number of rich loot cells considered. It also has [travel style and squad loot-wait settings](Squads-and-travel.md).

Ambush, rush, sniper and multi-step probabilities have additional personality tables on their own pages. Ghost hearing also has personality-based probabilities.

**Timmy erratic extras** adds a 20% wrong-adjacent-cell choice and a 5% chance to ignore the completed-point blacklist for a pick. The switches control these quirks; they are not aim penalties.

ORBIT does not redistribute SAIN personalities or edit combat difficulty. If a SAIN preset produces almost all Chads, changing Cautious values in ORBIT will not create Rats. Change assignment rules in SAIN if you want a different distribution.

## Technical deep dive

The client reads SAIN's bot manager by reflection. The personality component can arrive after the bot spawns, so squad setup defers resolution and has an Average/fallback path. Reflection metadata is cached, while live bot and personality values are still read from the current raid. A cached manager is invalidated when `GameWorld` changes.

The squad profile is primarily based on its leader and samples ranges once for stable raid behaviour. Individual pickup and extraction thresholds can resolve each member's own SAIN archetype, so a mixed Rat/Chad squad does not simply apply the leader's loot threshold to everyone. The extraction total sums the living members' resolved thresholds.

Scavs and AI PlayerScavs do not use these PMC profiles. PlayerScavs have their own goal and extraction settings. Disabling ORBIT's personality switch uses fallback behaviour; it does not remove SAIN from the installation. When SAIN is not installed at all, the Average profile is used at once instead of waiting for a personality.

## Source references

These are the files behind this page.

- [Orbit/Sain/SainPersonality.cs](../Orbit/Sain/SainPersonality.cs)
- [Orbit/Sain/PersonalityProfile.cs](../Orbit/Sain/PersonalityProfile.cs)
- [Orbit.Server/Config/OrbitServerConfig.cs](../Orbit.Server/Config/OrbitServerConfig.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
