# Equipment upgrades

Bots can improve their equipment during a raid instead of only putting expensive items in a bag. The decision is based on usefulness and valid inventory operations.

## What can change

ORBIT includes weapon, armour, rig, backpack and headset scoring/swap logic. Regular Scavs do not perform the same upgrade swaps as PMCs: they can fill eligible empty slots. A swap does not create infinite carrying capacity.

For rigs and backpacks, the existing carried contents must transfer successfully. If the proposed replacement cannot contain the carry, the swap is cancelled. Weapons can be stripped for useful parts, and the old equipment can remain available on the source corpse. Armour and helmets are compared by the plates in them.

When a bot takes a gun from a body, it also takes a fitting magazine, or loose rounds if no magazine fits. After a swap it clears out magazines none of its guns can use. Both are ON by default and have their own switches under **Looting**.

Turn **Looting > Bots keep their spawn weapons ON** to prevent equipping found weapons, including filling an empty weapon slot. Bots can still collect or strip weapons as loot and collect ammunition for their original guns. This is a useful isolation setting when investigating a modded weapon that causes bad hand or reload state.

Bots reload between fights when a magazine is getting low, and do not switch back to an empty main gun they have no ammo for.

## Weapon scoring

The score considers usable ammunition, its quality, ergonomics, recoil, sighting range and a small price tie-breaker. It does not simply choose the most expensive gun.

| Map profile | Maps | Bias |
|---|---|---|
| Long range | Woods, Lighthouse | More weight on range and ammunition quality. |
| Balanced | Customs, Reserve, Streets, Shoreline, Interchange | Mixed use. |
| Close quarters | Factory day/night, Labs, Ground Zero | More ergonomics/recoil emphasis. |

Unknown maps use a balanced fallback unless the location identifier matches an existing profile. These weights are implementation defaults, not web sliders.

## Technical deep dive

The weapon comparison is built from:

```text
ammo count term = log(1 + min(usable rounds, 200)) * 8
ammo quality = penetration * 3 + damage * 0.5
stats = ergonomics * map weight
      - recoil * map weight * weapon-class factor
      + sighting range * map weight
score = ammo count term + stats + weighted ammo quality
      - low-penetration penalty + small price tie-breaker
```

The class factor reduces the recoil penalty for shotguns and semi-automatic weapons. A weapon with no usable rounds receives a strong score reduction. Ammo in an incompatible magazine does not count as immediately usable merely because its calibre matches. Quality normally reflects the loaded round, with a fallback when the loaded supply is empty.

Each equipment category has its own scorer and swapper. The swap code checks placement and native operation results, then refreshes weapon/hand state. Lifecycle and transaction guards prevent the old loot session from continuing after control changes. Ghost weapon visuals are synchronized when the physical bot returns.

This is a practical equipment comparison, not a full simulation of player weapon preference or a promise that every custom weapon mod exposes valid stats. When reporting a failed swap, include the source/candidate weapons and the debug ZIP.

## Source references

These are the files behind this page.

- [Orbit/Looting/OrbitLootHandler.cs](../Orbit/Looting/OrbitLootHandler.cs)
- [Orbit/Looting/WeaponSwap/WeaponScorer.cs](../Orbit/Looting/WeaponSwap/WeaponScorer.cs)
- [Orbit/Looting/WeaponSwap/MapWeaponWeights.cs](../Orbit/Looting/WeaponSwap/MapWeaponWeights.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
