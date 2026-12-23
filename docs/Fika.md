# Fika

ORBIT can run where Fika owns the bots: on the hosting player's game or on a headless game client. Fika support is **built into ORBIT** and synchronizes additional ORBIT activity with joining players. There is no separate addon. If you still have an old `Orbit.Fika.dll`, delete it.

**What has been tested:** raids on a Fika headless. **What has not:** a co-op raid with two or more players. If you play one, a report is welcome, whether it worked or not.

## Install in the right places

| Machine / process | What belongs there |
|---|---|
| SPT server | ORBIT server mod and shared configuration. A standalone server executable does not load BepInEx plugins. |
| Player hosting the bots | ORBIT client, its required dependencies and Fika. |
| Headless game client, when used | The same required client-side pieces. This is the bot owner instead of the player host. |
| Joining players | The same ORBIT version and dependencies, plus Fika. |

Installing a client DLL on a machine that only runs the SPT server does not make it execute. The number of physical computers is less important than which game instance owns the bots.

## Freecam

Fika's freecam counts as a player for Ghost Mode, so bots near the camera wake up and you can watch them. This only works on the PC hosting the raid. On a joining client the camera does not wake anything, because the bots live on the host.

## What is synchronized

- **Ghost gunfire:** simulated fights resolved by the bot owner produce positional sounds for other players, using their own listener position. Shot schedules and stop notifications prevent obsolete bursts continuing after the fight ends.
- **ORBIT door operations:** supported doors touched by ORBIT can reconcile their state independently of whether a remote bot's animation was seen.
- **Multi-step interactions:** supported switches/readers/doors used by special operations are included in the interaction bridge.
- **Scope views:** supported remote optic/FOV information, including PiP Disabler, helps the bot owner apply scoped waking for joining players.

This is not a global replacement for Fika's bot, corpse, inventory or door replication. It does not promise to repair every invisible corpse or unrelated door desynchronization.

## Technical deep dive

The bot owner resolves Ghost fights once. Remote clients replay the sound plan; the owner does not play a second copy of its own plan. Stop events remove queued or ongoing obsolete audio, and network teardown clears pending state.

Door synchronization tracks the relevant live scene objects. State updates use identity, revisions and acknowledgements so an older ORBIT operation cannot overwrite a newer native interaction. Reconnect synchronization reconciles supported objects that still exist. Locally owned interactions and unsupported objects are not treated as unrestricted remote commands.

Scope information is rate limited to four updates per second and expires after 1.5 seconds without an update. Capability negotiation avoids sending new scope packets to peers that do not support them. Stale or missing scope data must not become a permanent wake request.

## Debug ZIPs in co-op

The core ORBIT debug relay uses the SPT server transport and is separate from the Fika synchronization. A player's report can request the matching host-side report, including the bot owner's diagnostics when available. The ZIP records missing, cached and failed parts instead of pretending they were collected.

For a door issue, include the map, door location, who hosted the bots, ORBIT versions on each game instance, and whether the door was opened by a bot or player. Capture the report soon after the problem. See [Debug reports and Raid Review](Debug-reports-and-Raid-Review.md).

## Source references

These are the files behind this page.

- [Orbit.Fika/README.md](../Orbit.Fika/README.md)
- [Orbit.Fika/OrbitFikaPlugin.cs](../Orbit.Fika/OrbitFikaPlugin.cs)
- [Orbit.Fika/DoorSyncBridge.cs](../Orbit.Fika/DoorSyncBridge.cs)
- [Orbit.Fika/ScopeSyncBridge.cs](../Orbit.Fika/ScopeSyncBridge.cs)
- [Orbit/Helpers/DebugRelayTransfer.cs](../Orbit/Helpers/DebugRelayTransfer.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
