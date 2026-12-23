# Presets and addons

A preset stores behaviour configuration and map zones together. This lets you change a whole setup without manually replacing many files.

## Personal presets

Use **Presets > Save as new preset** to make a named personal copy. You can select configuration, zones or both when applying a preset. Selecting only one part creates a Custom copy and keeps the other part of your current setup.

Default and addon sources are protected. Editing them automatically creates a personal Custom copy. Switching saves the previous working edits. Check the active preset name and Save state before starting a raid or using door capture.

You can rename a personal preset. A preset must be inactive before you delete it. For a full backup, keep the whole server ORBIT folder, especially `presets/library.json`; exporting the active preset does not export every personal preset in the library.

## Share an addon

Use **Export preset ZIP**, choose configuration, zones or both, and provide a stable name. The export has the correct game-root layout:

```text
SPT_Runtime/user/mods/ORBIT/addon/MyPreset/
  config.json
  zones.json
```

Extract that ZIP into the game root, then select the addon in the web UI. **Refresh addons** can rescan the folder. Only include the files for the parts you intend to share.

Keep the folder name and JSON filenames unchanged between updates. Put version numbers in the ZIP filename instead. The export UI rejects numbers in the stable preset/folder name; use its separate version field.

Partial addons supply only their included settings/maps and retain unspecified parts of the current setup. This is useful, but means the same partial addon can produce different complete results depending on the starting preset. Export both parts when you want a reproducible full setup.

## Where do captured Rush rooms go?

Rush point catalogues are part of the **zones** side of an addon export. The ZIP's `config.json` omits those point lists; `zones.json` includes them under `RushPoints` with the maps. Therefore a config-only export is not the right way to share newly captured room points.

Older zone packs without `RushPoints` leave existing rush catalogues unchanged. An explicitly supplied empty point list clears that map's catalogue. These are different operations.

## Updates and older configurations

An active untouched addon can refresh when its source files change. Personal copies keep their own edits instead of being overwritten by the author's update. A missing or incomplete update keeps the last valid version and reports a problem.

Older configuration imports are normalized with current defaults for missing fields. A future unsupported schema is rejected. Presets, zone packs and addons made for SPT 4.1 load too: entries for the old map variants are merged into the normal map, and the previous library is kept as `library.json.before-map-merge.bak`.

## Technical deep dive

`PresetService` keeps saved snapshots in `presets/library.json`, uses detached working copies and persists before publishing new state. It writes `config.json` and `zones/<map>.json` as mirrors for runtime consumers. Direct edits to those mirrors can be overwritten by the selected preset.

Addon discovery scans subfolders, normalizes supported JSON formats and identifies revisions. Its merge preserves unspecified configuration and maps. Source protection is enforced when edits are tracked; capturing a door uses the same service rather than bypassing it with a direct file write.

Export deliberately splits point catalogues from global Rush settings. That lets a zones-only addon share doors and destinations without replacing every user's personality chance and timing choices. Stable source names are important because update identity comes from the addon structure, not just the visible ZIP version.

## Source references

These are the files behind this page.

- [Orbit.Server/Presets/PresetService.cs](../Orbit.Server/Presets/PresetService.cs)
- [Orbit.Server/Presets/PresetArchive.cs](../Orbit.Server/Presets/PresetArchive.cs)
- [Orbit.Server/Config/ConfigService.cs](../Orbit.Server/Config/ConfigService.cs)
- [Orbit.Server/Zones/ZoneModels.cs](../Orbit.Server/Zones/ZoneModels.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
