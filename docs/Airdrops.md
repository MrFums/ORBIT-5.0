# Airdrops

ORBIT reacts to airdrops that the game or another system creates. It does not schedule the plane or create the loot.

## What happens

1. When the plane releases a crate, eligible nearby squads roll to pursue its estimated landing area.
2. They approach and try to establish a cover formation.
3. They hold for their personality's airdrop duration.
4. After both the hold and landing conditions are satisfied, one member loots while the others cover.
5. The squad resumes its previous goals.

Several squads can pursue the same drop. If a usable cover formation cannot be formed but the fallback approach succeeds, the squad can approach and loot after landing without the ambush hold, with others guarding nearby. If the drop itself cannot be reached, the squad gives up on it and goes back to its raid.

Later checks allow a squad to reconsider a drop after it enters range or leaves combat. A bot can also discover a landed crate opportunistically through a separate nearby visible-loot path.

## Settings

Use **Ambush & camping > Airdrops**. The default search radius is **500 m** and cover distance **15-40 m**.

| Profile | Chance | Hold duration |
|---|---|---|
| Timmy | 20% | 20-60 s |
| Cautious | 65% | 90-180 s |
| Average | 40% | 45-120 s |
| Aggressive | 25% | 20-60 s |
| Very aggressive | 15% | 10-40 s |
| PlayerScav | 45% | 30-90 s |

A high chance cannot override combat, extraction, an active rush/operation, loot work or missing navigation. Do not increase every timer to compensate for a drop that was never selected.

## Technical deep dive

Separate release and landing patches register the event. Release selection is cheap; expensive approach and formation work is queued. The squad remembers the temporary plan and its previous mission so it can return after looting.

Landed crates are registered once and their loot waypoint is created when a valid NavMesh position is available. They are deliberately kept out of the ordinary global loot grid. Opportunistic awake discovery checks range, visible sector, obstruction and a complete path, plus the bot's current activity and claims. Thus a crate's existence is not immediate universal loot knowledge.

`CampPlan`, `AirdropApproach` and the normal loot task coordinate arrival, landing, hold and collection. A member's transfer must settle before releasing its claim. Diagnostics such as `AIRDROP DECISION` explain rejection by range, combat, cooldown or chance; `AIRDROP LOOT` confirms registration of a landed crate.

## Source references

These are the files behind this page.

- [Orbit/Patches/AirdropReleasedPatch.cs](../Orbit/Patches/AirdropReleasedPatch.cs)
- [Orbit/Patches/AirdropLandedPatch.cs](../Orbit/Patches/AirdropLandedPatch.cs)
- [Orbit/Systems/WaypointAirdrops.cs](../Orbit/Systems/WaypointAirdrops.cs)
- [Orbit/Systems/AirdropApproach.cs](../Orbit/Systems/AirdropApproach.cs)
- [Shared/AmbushSettings.cs](../Shared/AmbushSettings.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
