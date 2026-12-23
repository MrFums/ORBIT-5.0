# Quick start

## A reliable first setup

1. Install both ORBIT parts and its [dependencies](Installation-and-updating.md).
2. If you use SAIN, disable its extraction and save the SAIN preset.
3. Start the SPT server and open **F12 > ORBIT > Open web config UI**.
4. On **Presets**, use Default or save a personal copy. Keep default behaviour for the first raid.
5. Leave **Ghost Mode**, **Ghost movement** and **Vanilla bot movement** enabled.
6. Check **Factions**. A checked **Vanilla** switch means ORBIT leaves that category on the game's own behaviour. It can still use Ghost Mode.
7. Click **Save**. Start a new raid. Restart the game first if you changed Vanilla switches or personality brain-name mappings.

ORBIT does not need a spawning mod to load. If you use one, it controls population and waves independently. [Satellite](https://sp-mod.com/mod/3373/satellite) is optional but useful for understanding what happened off-screen, and Fika's freecam lets you follow the bots around.

## What to look for

- PMCs travel to different goals instead of all following the same route.
- A squad can spread near a destination and regroup or cover a looter.
- Bodies can carry loot gathered during the raid and upgraded equipment.
- Distant gunfire can come from a simulated Ghost encounter.
- Some bots keep native behaviour by design. A boss holding its usual area is not automatically stuck.

Not every squad rolls a rush, sniper post, ambush or multi-step operation. Chance, equipment, time windows, map objects and path availability all matter.

## Simple tuning recipes

| Goal | Start with |
|---|---|
| Keep more distant bots alive | **Ghost fights: Simulated**, **Frequency: Rare**, lower **Lethality**, for example 0.5x. This affects both sides, not only PMCs. |
| Reduce off-screen combat CPU cost | Use Simulated rather than Real fights. Keep Ghost Mode enabled. |
| Leave a faction alone | Turn its **Vanilla** switch ON; keep **Vanilla bot movement** enabled so it still moves in Ghost. |
| Send bots to a place you need, such as a quest spot | Open the [Zone editor](Zones-and-map-settings.md), double-click the spot and give the zone a positive force. |
| Cap how many bots are awake | Set **Ghost Mode > Maximum awake bots**. 0 means no limit. |
| Stop the Labs lights going out | Set **Multi-step objectives > Labs blackout** to 0%. |
| Keep regular Scavs local | Lower **Scavs area roaming**. This is different from the Vanilla switch. |
| Make PMCs search more carefully | Adjust personality loot coverage and value thresholds. Coverage is not a global search-speed setting. |
| Make squads stay longer | Review completion, loot and time extraction triggers together. Disabling wounded emergency extraction alone does not disable the others. |
| Bring more travel toward the player | Enable **Player convergence** deliberately. It is OFF by default. |
| Add a custom locked or unlocked room | Use [Door capture](Door-capture.md), review the point and test it next raid. |

These are starting points, not guaranteed FPS or survival presets. Change one system at a time and keep a copy of the previous preset.

## A short first test

Use a familiar map, normal raid duration and a known population. Play long enough for objectives and extraction triggers to run. For an ordinary test, leave Quiet logging ON. For a problem reproduction, follow [Debug reports](Debug-reports-and-Raid-Review.md) before entering the raid.

If bots do not spawn, check the server and spawning mod first. If bots spawn but stop, identify whether they are awake or Ghost and whether ORBIT or another layer controls them. That distinction makes a report much more useful.

## Source references

These are the files behind this page.

- [Orbit.Server/Config/OrbitServerConfig.cs](../Orbit.Server/Config/OrbitServerConfig.cs)
- [Orbit/Plugin.cs](../Orbit/Plugin.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
