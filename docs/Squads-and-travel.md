# Squads and travel

ORBIT assigns a shared direction while allowing members to do useful nearby work. It does not force every squadmate to stand on the leader's exact position.

## Waiting at ordinary points

**POI guard** controls how long a squad holds a regular quest or cover spot: 60-180 seconds by default. Virtual patrol points use a much shorter 3.5-6.5 seconds. When the whole squad has arrived at a loot or quest point, the guard wait is cut to a random fraction, 20-50% by default. These ordinary waits are separate from a Sniper hold, an ambush timer or waiting until raid-time extraction at an extract camp.

## Squad behaviour

- The leader advances the main plan; followers can spread to loot or cover.
- Same-floor loot is preferred. Default same-floor height tolerance is **2.5 m**, with a **10% cross-floor splinter chance**.
- **Squad rally**, ON by default, directs members toward a squadmate in combat. SAIN, or the game's AI without it, handles the actual fighting.
- When one member loots a body, the group can follow, take nearby escort cover or hold cover behind the looter.
- Own-kill and valuable dead-squadmate recovery can create corpse detours.
- Squads spread out and check their flanks and rear while moving.
- Bots can use first aid while walking. For surgery they find cover and stop first.
- Shared claims prevent ordinary duplicate assignments, while personal value-skip memory lets a less selective member revisit loot another member rejected.

## Loot-wait choices

The personality profile has **Cover chance** and **Stay behind chance**. These are sequential rolls. First choose cover or ordinary follow. If cover wins, choose hold-behind or escort-cover.

For the default Average profile, cover chance is 70% and stay-behind chance is 40%. That gives approximately 30% Follow, 42% EscortCover and 28% HoldCover when the decision is eligible. Geometry and valid cover still decide whether a formation can be used.

## Travel styles

PMC personality travel can prefer cover, accept a limited detour, pause to observe and sprint through exposed segments. Cautious squads accept more cover-seeking detours; Very aggressive squads default to direct travel with no observation pauses. Exposure is measured from geometry, not hidden knowledge of an unseen enemy or the player.

## Technical deep dive

Agents and squads are held in separate datasets. Strategies choose squad tasks, while actions handle an individual bot's work. Claims, completed-point memory and personal skip lists prevent task assignment from becoming a simple nearest-item race.

Corpse escort stores one looter and independent waiting slots for the other members. In-flight transfers are recognized so a strategy change does not abandon an inventory operation halfway through. Combat releases or suspends the formation, then the normal plan can resume.

The travel planner compares a baseline path with cover-oriented candidates. Its cost is:

```text
route cost = path length + cover preference * 4 * exposed distance
```

A candidate must also stay within the configured maximum detour ratio and improve cost by more than 0.5. This keeps a slightly sheltered route from becoming an unlimited trip around the map. Travel-style planning is skipped for short legs and wounded emergency departures.

Awake sprint control requires a stable direction and sufficient distance. It waits for **0.35 s** of stable alignment before starting a sprint and slows down again near the end of the route. A detector for repeated very short sprints can temporarily walk for two seconds before retrying. Native jumps, vaults and landings retain control of the body.

See [Doors and navigation](Doors-and-navigation.md) for path failures and recovery, and [Personalities](Personalities.md) for travel defaults.

## Source references

These are the files behind this page.

- [Orbit/Core/Registries.cs](../Orbit/Core/Registries.cs)
- [Orbit/Systems/CorpseEscort.cs](../Orbit/Systems/CorpseEscort.cs)
- [Orbit/Systems/MovementSystem.Travel.cs](../Orbit/Systems/MovementSystem.Travel.cs)
- [Orbit/Systems/SprintControl.cs](../Orbit/Systems/SprintControl.cs)
- [Shared/TravelStyle.cs](../Shared/TravelStyle.cs)
- [Shared/SquadLootWaitStyle.cs](../Shared/SquadLootWaitStyle.cs)
- [Orbit.Server/Web/Pages/PoiGuard.razor](../Orbit.Server/Web/Pages/PoiGuard.razor)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
