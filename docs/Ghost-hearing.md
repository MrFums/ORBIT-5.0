# Ghost hearing

Eligible sleeping groups can investigate real gunfire and simulated Ghost fights. This creates off-screen reactions without giving every bot a permanent target on the human player.

## Controls

**Investigate gunfire while in Ghost** defaults ON. Both Ghost movement and the appropriate native movement support are needed for groups that must travel.

| Listener group | Unsuppressed range | Suppressed range |
|---|---|---|
| PMCs / PlayerScavs | 350 m | 120 m |
| All other bots, including Black Division and RUAF | 200 m | 80 m |

These ranges belong to the **listener category**, not the shooter. They are simulation eligibility ranges, separate from the player's audio volume settings.

Default rules are **4 real shots**, **150 s investigation cooldown**, **45 s gunfire memory** and **60 m grouping radius**. A simulated fight already counts as combat activity. Nearby real shots are grouped into a remembered event rather than producing a fresh roll for every bullet.

PMC base chances are 3% Timmy, 8% Cautious, 30% Average, 60% Aggressive and 85% Very aggressive. PlayerScavs default to 20%. Black Division defaults to 75% and RUAF to 50%. Other categories have their own controls in the [settings reference](Settings-reference.md).

Distance reduces the final chance to half of its base at the hearing limit. A configured 100% therefore does not guarantee investigation at every distance. Zero disables investigation for that category.

## Who keeps their post?

Sniper Scavs never investigate through this system. RUAF snipers keep theirs too. Existing rushes, operations, extraction and other committed activities can prevent a detour.

## Technical deep dive

The system hooks real gunfire and records bounded spatial noise events. It tracks source profiles, source squads, last-shot time and which groups already rolled. A group does not investigate its own fire, and it rolls once per remembered firefight whether it accepts or rejects.

The effective roll is approximately:

```text
chance = category/personality base chance * lerp(1, 0.5, distance / hearing range)
```

On success, an ORBIT squad gets a temporary noise position and expiry/cooldown state. Native groups use a separate detour adapter that can restore their original movement intent. The temporary target is the recorded noise area; it is not continuous tracking of an unseen shooter.

Category detection uses the bot's real role. Telemetry records the actual roll and reason, so a replay shows what happened rather than a second random result.

Use `GHOST HEARING` diagnostics and the replay hearing data to distinguish out-of-range, cooldown, category exclusion, a failed probability roll and a blocked route.

## Source references

These are the files behind this page.

- [Orbit/Systems/DormancySystem.Hearing.cs](../Orbit/Systems/DormancySystem.Hearing.cs)
- [Orbit/Systems/GhostHearingPolicy.cs](../Orbit/Systems/GhostHearingPolicy.cs)
- [Orbit/Systems/NativeGhostSystem.Hearing.cs](../Orbit/Systems/NativeGhostSystem.Hearing.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
