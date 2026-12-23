# Performance

Ghost Mode saves work by sleeping distant physical bots while simpler ORBIT systems keep supported activity running. The benefit depends on the map, bot population, visible area, other mods and which bots are awake. There is no fixed FPS gain.

## Settings with the biggest tradeoffs

| Setting | Performance effect and gameplay tradeoff |
|---|---|
| Ghost Mode | Turning it off restores physical simulation for bots ORBIT would otherwise sleep. Useful for an isolated comparison, usually more CPU work. |
| Full sleep | ON removes the background awake-population floor. Bots near players still wake. OFF keeps a limited standard-policy population awake. |
| Maximum awake bots | The most direct limit for crowded raids. Low values keep more distant fights in the simulation. 0 means no limit. |
| Wake / sleep distances | Larger distances generally keep more bodies active. Smaller values reduce distant physical activity, but increase the importance of safe visibility and wake behaviour. Keep wake at or below sleep. |
| Scoped waking | A long-range optic can legitimately wake distant bots. This can change performance while aiming even if the ordinary wake radius is small. |
| Ghost fights = real | Wakes encounters to let the real AI fight. More expensive than a simulated encounter and a different gameplay result. |
| Ghost movement / looting / hearing | These still perform work. Disabling them changes how alive the distant raid feels; they are not free FPS switches with no consequences. |
| Map overrides | Let a demanding map use different ranges without changing every map. |
| Spawn-mod population | ORBIT does not set it. More bots still mean more records, decisions, inventory and potential wake work, even in Ghost. |

Changing textures or DLSS mostly addresses other rendering/memory costs. It does not directly remove expensive bot AI or a recurring main-thread scan in another mod. Measure the actual bottleneck before trading away image quality.

## Run a useful comparison

1. Keep the map, time/weather, route, resolution and spawn settings as similar as practical. Independent raids are not identical simulations.
2. Enable **Performance logging** under ORBIT in F12 before the raid.
3. Record the test's mod versions and the one setting you changed.
4. Compare a representative part of the raid, including the point where bots have populated the map. Separate loading/initialization from sustained gameplay.
5. Compare frame-time spikes and their frequency as well as average FPS. A slightly lower average can still feel smoother if long stalls are reduced.
6. Export a debug ZIP after the raid and keep the previous test for comparison.

For a performance-only baseline, Quiet logging can remain ON. For a behaviour bug, use Quiet OFF and all log levels. Note which logging setup was active: verbose logging itself has a cost.

## What the performance log means

ORBIT's performance logging records frames over a 60 FPS budget, **16.67 ms**, along with slow decisions, Ghost transitions and internal phases. It writes a journal during the raid and a summary at the end; larger stalls also produce detailed JSON captures under `BepInEx/ORBIT/diagnostics`.

A slow frame recorded by ORBIT is a **whole-game observation**, not proof that ORBIT caused that delay. Compare the frame duration with ORBIT's own recorded work, garbage collection, exception bursts and other events. A repeating 60-second spike, for example, needs evidence about what runs at that interval before blaming a mod.

## Technical deep dive

Sleeping disables the expensive physical bot body. ORBIT still owns bookkeeping, supported navigation, loot jobs, visibility checks and encounter simulation. Native Ghost uses supported native decisions rather than inventing ORBIT objectives for every sleeping bot.

Expensive work is split across staged navigation/search jobs, cached scene data, queues and throttled checks. Waking is also budgeted: ordinary activations are spread out, while urgent nearby or visible bots bypass the normal delay. A backlog cannot justify leaving a threatening visible bot asleep indefinitely.

This reduces peaks but cannot remove every cost of the first interaction with a system, a Unity allocation, inventory callback or another mod. A real-raid trace is required to verify a claimed improvement. See [Ghost Mode](Ghost-mode.md), [Doors and navigation](Doors-and-navigation.md), and [Debug reports](Debug-reports-and-Raid-Review.md).

## Source references

These are the files behind this page.

- [Orbit/Helpers/PerfMonitor.cs](../Orbit/Helpers/PerfMonitor.cs)
- [Orbit/Helpers/DiagnosticCapture.cs](../Orbit/Helpers/DiagnosticCapture.cs)
- [Orbit/Systems/DormancySystem.cs](../Orbit/Systems/DormancySystem.cs)
- [Orbit/Systems/GhostWakeBudget.cs](../Orbit/Systems/GhostWakeBudget.cs)
- [Orbit/Plugin.cs](../Orbit/Plugin.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
