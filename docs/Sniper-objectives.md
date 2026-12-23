# Sniper objectives

A Sniper rush places one suitable PMC at a firing post while the rest of the squad takes nearby guard positions. Several squads can choose the same site.

## Eligibility and settings

The squad needs an eligible PMC weapon with an optic whose **available maximum magnification is at least 4x** by default. Supported weapon classes include sniper rifles, marksman rifles, assault rifles, assault carbines and machine guns. Simply carrying an unrelated scope in a bag does not qualify the held weapon.

The sniper category must also pass the rush chance, category weight, start window and valid-post checks. Edit the point's position, floor, post search radius, watch direction, arc, distance and elevation under **Rush objectives > Sniper**.

| Archetype | Default time at post |
|---|---|
| Timmy | 2-4 min |
| Cautious | 4-8 min |
| Average | 3-6 min |
| Aggressive | 1.5-3 min |
| Very aggressive | 1-2 min |

The timer starts when the member reaches the post. Existing presets retain saved durations. Built-in posts are on Customs, Reserve, Shoreline and the Interchange roof. **Prefer staying at the post...** defaults ON; **Resume ordinary combat for threats closer than** defaults to **60 m**.

## Combat behaviour

SAIN, or the game's AI without it, still handles visibility, aim and shooting. ORBIT's integration helps a sniper retain a useful post after distant noise or safe ranged contact. It is not an aimbot or a global combat rewrite.

Incoming fire, recent wounds, suppression, grenades, close known threats, visible enemies where the relevant guard must release, squad orders and self-care can release post protection. After the alert, an active sniper objective can return to its post with its original remaining time.

## Technical deep dive

The equipment check inspects the active weapon, or the Ghost's selected weapon while dormant, and its installed sight components. Post planning checks reachability and the authored watch area. Some authored seeds allow the planner to search for a reachable elevated post rather than using ground-level coordinates directly.

During a hold, the sniper can try a nearby reposition roughly every **45-75 s** if enough hold time remains. Cover/sightline searches use a shared work budget. Every path corner, including the final movement-queue path, must remain within **12 m** of the original occupied post and within **0.75 m** of its height. A failed move is abandoned instead of resetting the hold clock or teleporting to a roof.

With SAIN installed, its bridge constrains particular alert movement while the post is owned, and releases it for genuine threat conditions. It preserves combat ownership rather than replacing SAIN's shooting logic. Followers retain separate guard positions. Return-to-post recovery has its own bounded checks.

Use `SNIPER ALERT` diagnostics to distinguish a rejected local route, safety release, ordinary combat and a resumed hold. A sniper who leaves because of a nearby threat is not automatically a failed objective.

## Source references

These are the files behind this page.

- [Shared/SniperDefaults.cs](../Shared/SniperDefaults.cs)
- [Orbit/Systems/SniperEquipment.cs](../Orbit/Systems/SniperEquipment.cs)
- [Orbit/Systems/SniperPlan.cs](../Orbit/Systems/SniperPlan.cs)
- [Orbit/Systems/SniperPlan.Reposition.cs](../Orbit/Systems/SniperPlan.Reposition.cs)
- [Orbit/Systems/SniperCombat.cs](../Orbit/Systems/SniperCombat.cs)
- [Orbit/Patches/SniperSainDecisionPatch.cs](../Orbit/Patches/SniperSainDecisionPatch.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
