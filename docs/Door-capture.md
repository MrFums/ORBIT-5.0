# Door capture

The integrated authoring tool creates a prefilled **Marked Rush** point in your active preset. It works with supported **locked and unlocked doors**. It is OFF by default.

## Capture a room

1. Save or discard pending changes in the web editor.
2. Enter a raid with the matching ORBIT client and server version.
3. In **F12 > ORBIT > Authoring tools**, enable **Capture Rush door**.
4. Close menus and face the door **until the game's interaction menu/prompt is visible**.
5. Press **Left Ctrl + F8**, or your configured **Capture door shortcut**.
6. Read the confirmation at the **top of the screen**. The door ID is also copied to the clipboard.
7. In the web UI, open **Rush objectives > Marked** on the correct map and review the saved point.

The capture toggle and key binding are in **F12**, not a second web toggle. **Last door capture** in F12 retains the status. The on-screen notice lasts about 12 seconds.

## Review the two markers

The selected **white marker** is the captured door approach. The **green area** is the room loot area. The door ID comes from the actual interaction target, but automatic room geometry can be uncertain.

Check the green area carefully, especially for corridors, adjacent rooms or different floors. Adjust **Room loot X**, **Room loot Z** and **Room loot height** in the lower editor fields if needed. The capture does not guarantee every interior is inferred perfectly. There is no separate freehand drag workflow for the overlapping loot marker.

If room placement is uncertain, the point is saved **disabled** for review. Correct it and enable it deliberately. Rename the point to something recognizable. Save and test in a **new raid**.

## What capture does and does not change

- It saves the exact scene door ID, approach position, loot centre and radius.
- Capturing the same door/map again preserves the existing point's settings instead of duplicating it.
- Editing Default or an addon through capture creates a personal copy.
- It does not open the door, force a current squad to select it or create loot.
- Powered access chains and already-excluded rooms cannot be bypassed with this tool.
- Export **zones or both preset parts** to share the point in an addon.

## Technical deep dive

The tool reads the player's current `InteractableObject`, including resolved door proxies. It does not choose the nearest door through a wall. It checks a live local player, interaction proximity and the supported-door policy, then samples a same-floor approach.

At the explicit key press, it searches linked audio portals for a suitable indoor room. It samples a valid room interior where possible; otherwise it creates a nearby fallback and marks placement for review. There is no recurring scene scan while the tool is idle.

The client first requests active-preset context, then submits the capture with that expected preset ID. The server rejects a switched preset or pending unsaved editor changes, validates map/coordinates/door fields, deduplicates by map and door and persists through `PresetService` before confirming success.

If the ID was copied but the save was not confirmed, check the message. Copying to the clipboard is not proof that the server saved anything. Retrying is safe for existing matching points. A mismatched server build reports that it needs updating.

## Source references

These are the files behind this page.

- [Orbit/Helpers/DoorCaptureTool.cs](../Orbit/Helpers/DoorCaptureTool.cs)
- [Orbit.Server/Routers/DoorCaptureRouter.cs](../Orbit.Server/Routers/DoorCaptureRouter.cs)
- [Orbit.Server/Presets/PresetService.cs](../Orbit.Server/Presets/PresetService.cs)
- [Orbit.Server/Web/Pages/RushObjectives.razor](../Orbit.Server/Web/Pages/RushObjectives.razor)
- [Orbit/Plugin.cs](../Orbit/Plugin.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
