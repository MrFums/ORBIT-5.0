# Settings reference

These are the **compiled defaults of ORBIT for SPT 5, 1.0.0**, not a recommendation to overwrite your active preset. The values were obtained by instantiating the versioned configuration classes. A preset, map override or addon can change them.

Use the web UI for routine changes. Each table gives a **JSON prefix** and exact field names: prefix `loot` plus field `detect_distance` means `loot.detect_distance`. Grouping them keeps the reference readable on a narrow screen. The UI can display a fractional probability as a percentage: `0.25` is 25%. Keys ending in `_pct` already store a percentage. Weights are relative, not guaranteed percentages. Durations are seconds unless stated otherwise; world distances are metres.

**Jump to:** [General](#general) | [Factions](#factions) | [Non-PMC movement](#non-pmc-movement) | [Loot and loot extraction](#loot-and-loot-extraction) | [PlayerScav goals](#playerscav-goals) | [Main objectives](#main-objectives) | [POI guard](#poi-guard) | [Zone multipliers](#zone-multipliers) | [Personalities and travel styles](#personalities-and-travel-styles) | [Rush and sniper styles](#rush-and-sniper-styles) | [Ambush, camping and airdrops](#ambush-camping-and-airdrops) | [Multi-step operations](#multi-step-operations) | [Ghost Mode](#ghost-mode) | [Map overrides](#map-overrides) | [Rush-point schema](#rush-point-schema) | [F12](#f12)

`config_version` defaults to `2`: this is the schema marker, not a mod version.

The legacy key `ai_limiter` is still used for Ghost Mode. Keep it when editing JSON. Saved fields for old Extract Camp durations remain in the schema but no longer set the final camp duration.

## General

Behaviour and technical explanation: [General](Squads-and-travel.md).

JSON prefix: `general`.

| Field | Default | Meaning / units |
|---|---|---|
| `squad_rally` | `true` | Let squadmates react to a member calling for support. |
| `emergency_extract_enabled` | `true` | Allow wounded emergency extraction. |

## Factions

Behaviour and technical explanation: [Factions](Bot-control-and-factions.md).

JSON prefix: `factions`.

| Field | Default | Meaning / units |
|---|---|---|
| `vanilla_scavs` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_goons` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_cultists` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_raiders` | `true` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_rogues` | `true` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_bloodhounds` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `scav_area_roaming_pct` | `20` | Chance in percent of wider area roaming for this category. |
| `goon_area_roaming_pct` | `100` | Chance in percent of wider area roaming for this category. |
| `bloodhound_area_roaming_pct` | `100` | Chance in percent of wider area roaming for this category. |
| `vanilla_black_division` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `vanilla_ruaf` | `false` | Leave this category with its native behaviour when true. Ghost policy is separate. |
| `black_division_area_roaming_pct` | `100` | Chance in percent of wider area roaming for this category. |
| `ruaf_area_roaming_pct` | `100` | Chance in percent of wider area roaming for this category. |

## Non-PMC movement

Behaviour and technical explanation: [Non-PMC movement](Squads-and-travel.md).

JSON prefix: `movement.sprint_by_type`.

| Field | Default | Meaning / units |
|---|---|---|
| `Scav` | `0` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `PlayerScav` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Raider` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Rogue` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Boss` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Follower` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Goons` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Cultist` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Bloodhound` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `RUAF` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `BlackDivision` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |
| `Other` | `0.5` | Non-PMC category sprint tendency, 0-1; does not change who controls the bot or override combat. |

## Loot and loot extraction

Behaviour and technical explanation: [Loot and loot extraction](Looting.md).

JSON prefix: `loot`.

| Field | Default | Meaning / units |
|---|---|---|
| `loot_pmc` | `true` | Enable ORBIT looting for this controlled category. |
| `loot_scav` | `true` | Enable ORBIT looting for this controlled category. |
| `loot_player_scav` | `true` | Enable ORBIT looting for this controlled category. |
| `loot_goons` | `false` | Enable ORBIT looting for this controlled category. |
| `detect_distance` | `80` | Ordinary loot detection range from the leader, in metres. Zero removes that ordinary limit; specialized searches have their own gates. |
| `corpse_requires_sight_or_squad_kill` | `true` | Require eligible corpse visibility or a squad kill before ordinary corpse looting. |
| `keep_spawn_weapons` | `false` | Keep initial weapons instead of replacing them through upgrades. |
| `extract_pmc` | `true` | Enable the corresponding loot-driven extraction category. |
| `extract_player_scav` | `true` | Enable the corresponding loot-driven extraction category. |
| `allow_no_backpack_exfils` | `true` | Allow supported no-backpack exits with an actual bag drop. |
| `solo_loot_extract_chance_pct` | `50` | One-time solo loot-extraction roll in percent. |
| `scav_loot_chance_pct` | `30` | Per-item pickup chance for regular Scavs, in percent; value-bypass items use separate rules. |
| `loot_black_division` | `false` | Enable ORBIT looting for this controlled category. |
| `loot_ruaf` | `false` | Enable ORBIT looting for this controlled category. |
| `reserve_magazine_on_swap` | `true` | Take a fitting magazine, or loose rounds, with a looted weapon. |
| `clean_magazines_on_swap` | `true` | After a weapon swap, clear out magazines no carried weapon accepts. |
| `loot_player_belt_contents` | `false` | Allow looting the contents of a dead player's Pack 'n' Strap belt. |

## PlayerScav goals

Behaviour and technical explanation: [PlayerScav goals](Objectives.md).

JSON prefix: `player_scav`.

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `main_count_min` | `1` | Minimum: Main-objective count. |
| `main_count_max` | `5` | Maximum: Main-objective count. |
| `main_mix_quest` | `0.1` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.3` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.6` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `time_extract_window_min` | `10` | Minimum: Percentage of total raid time remaining at the planned departure. |
| `time_extract_window_max` | `30` | Maximum: Percentage of total raid time remaining at the planned departure. |
| `extract_at_loot_value` | `200000` | PlayerScav looted-value target in roubles. |

## Main objectives

Behaviour and technical explanation: [Main objectives](Objectives.md).

JSON prefix: `main_objectives`.

| Field | Default | Meaning / units |
|---|---|---|
| `quest_weight_scale` | `1` | Multiplier for this ordinary main-objective type. |
| `kills_weight_scale` | `1` | Multiplier for this ordinary main-objective type. |
| `loot_weight_scale` | `1` | Multiplier for this ordinary main-objective type. |
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `enabled_for_pmc` | `true` | Give eligible PMCs a main-objective sequence. |
| `extract_on_all_completed` | `true` | Allow departure after completing the main-objective sequence. |
| `attraction_magnitude` | `4` | Routing attraction toward the active main objective. |
| `kills_roam_force_magnitude` | `3` | Local routing force used by Kills roaming. |
| `loot_value_timeout_seconds` | `300` | Loot-main timeout in seconds. |
| `combat_caller_grace_seconds` | `5` | Grace period for the combat caller, in seconds. |
| `roam_splinter_radius` | `50` | Nearby squad task/splinter radius in metres. |
| `same_floor_loot_y_tolerance` | `2.5` | Vertical tolerance for same-floor loot tasks, in metres. |
| `cross_floor_splinter_chance` | `0.1` | Chance, 0-1, of allowing a cross-floor splinter. |
| `time_extract_window_min` | `10` | Minimum: Percentage of total raid time remaining at the planned departure. |
| `time_extract_window_max` | `30` | Maximum: Percentage of total raid time remaining at the planned departure. |
| `pmc_loot_cell_cooldown_seconds` | `600` | Cooldown before revisiting a PMC loot cell. |
| `synthetic_visit_cooldown_seconds` | `180` | Cooldown before revisiting a virtual patrol point. |
| `opportunistic_corpse_scan_interval_seconds` | `2.5` | Interval between opportunistic corpse checks. |
| `full_loot_sweep_chance` | `0.2` | Chance, 0-1, of a LootValue objective becoming a full area search. |
| `include_modded_quests` | `true` | Allow quest locations added by mods. |
| `boost_active_player_quests` | `true` | Give extra weight to quests a human player in the raid still needs. |
| `active_player_quest_multiplier` | `4` | Selection weight multiplier for those quests. 1 has no effect. |

## POI guard

Behaviour and technical explanation: [POI guard](Squads-and-travel.md).

JSON prefix: `poi_guard`.

| Field | Default | Meaning / units |
|---|---|---|
| `guard_duration_min` | `60` | Minimum: Ordinary POI guard duration, in seconds. |
| `guard_duration_max` | `180` | Maximum: Ordinary POI guard duration, in seconds. |
| `synthetic_guard_duration_min` | `3.5` | Minimum: Virtual patrol-point guard duration, in seconds. |
| `synthetic_guard_duration_max` | `6.5` | Maximum: Virtual patrol-point guard duration, in seconds. |
| `guard_duration_cut_min` | `0.2` | Minimum: Remaining guard-time fraction after the squad arrives, 0-1. |
| `guard_duration_cut_max` | `0.5` | Maximum: Remaining guard-time fraction after the squad arrives, 0-1. |

## Zone multipliers

Behaviour and technical explanation: [Zone multipliers](Zones-and-map-settings.md).

JSON prefix: `zones`.

| Field | Default | Meaning / units |
|---|---|---|
| `zone_radius_scale` | `1` | Multiplier for zone influence radii. |
| `zone_force_scale` | `1` | Multiplier for zone attraction/repulsion; zero removes the contribution. |
| `zone_falloff_scale` | `1` | Multiplier for the field falloff exponent. |
| `convergence_enabled` | `false` | Enable player convergence where the selected map supports it. |
| `convergence_radius_scale` | `1` | Multiplier for player-convergence range. |
| `convergence_force_scale` | `1` | Multiplier for player-convergence force; a negative value repels. |
| `quest_scav_attraction` | `true` | Draw nearby controlled Scavs toward places where a player's active task needs Scav kills. |
| `quest_scav_radius` | `700` | Range of that attraction, in metres. |

## Personalities and travel styles

Behaviour and technical explanation: [Personalities and travel styles](Personalities.md).

### `personalities`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `timmy_extras_enabled` | `true` | Enable Timmy mistakes such as choosing a wrong cell or forgetting a goal. |
| `brains_timmy` | `"Timmy"` | Comma-separated SAIN personality names mapped to this ORBIT archetype; restart the game after changes. |
| `brains_cautious` | `"Rat, Coward, SnappingTurtle"` | Comma-separated SAIN personality names mapped to this ORBIT archetype; restart the game after changes. |
| `brains_average` | `"Normal"` | Comma-separated SAIN personality names mapped to this ORBIT archetype; restart the game after changes. |
| `brains_aggressive` | `"Wreckless, Chad"` | Comma-separated SAIN personality names mapped to this ORBIT archetype; restart the game after changes. |
| `brains_very_aggressive` | `"GigaChad"` | Comma-separated SAIN personality names mapped to this ORBIT archetype; restart the game after changes. |

### `personalities.timmy.travel`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `cover_preference` | `0.5` | Weight of exposed path length in route scoring. |
| `max_detour_ratio` | `1.3` | Maximum path-length ratio for a preferred covered detour. |
| `pause_chance` | `0.65` | Chance, 0-1, of a travel pause when eligible. |
| `pause_duration_min` | `1.5` | Minimum: Travel pause duration, in seconds. |
| `pause_duration_max` | `3.5` | Maximum: Travel pause duration, in seconds. |
| `pause_interval` | `22` | Travel pause-check interval in seconds. |
| `exposed_sprint_chance` | `0.35` | Chance, 0-1, of sprinting through exposed travel when eligible. |

### `personalities.timmy.squad_loot_wait`

| Field | Default | Meaning / units |
|---|---|---|
| `cover_chance` | `0.7` | Chance, 0-1, of providing cover while a squadmate loots. |
| `stay_behind_chance` | `0.45` | Conditional chance, 0-1, of staying behind after choosing to cover. |

### `personalities.timmy`

| Field | Default | Meaning / units |
|---|---|---|
| `main_mix_quest` | `0.29` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.29` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.42` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_count_min` | `1` | Minimum: Main-objective count. |
| `main_count_max` | `2` | Maximum: Main-objective count. |
| `extract_threshold_min` | `250000` | Minimum: Individual looted-value extraction target, in roubles. |
| `extract_threshold_max` | `500000` | Maximum: Individual looted-value extraction target, in roubles. |
| `loot_coverage_min` | `0.3` | Minimum: Fraction of the loot area to cover, 0-1. |
| `loot_coverage_max` | `0.5` | Maximum: Fraction of the loot area to cover, 0-1. |
| `sprint_propensity` | `0` | Ordinary sprint tendency, 0-1. Movement safety/stamina gates still apply. |
| `locked_door_chance` | `0.1` | Chance, 0-1, used for ordinary eligible locked-door behaviour; dedicated Rush/operation plans have their own logic. |
| `mini_loot_threshold` | `0` | Minimum ordinary item value per occupied slot, in roubles; some item classes bypass it. |
| `scavenge_sweep_radius` | `10` | Local scavenge sweep radius in metres. |
| `splinter_search_radius` | `30` | Individual nearby search radius in metres. |
| `kills_roam_duration_min` | `30` | Minimum: Kills roaming duration, in seconds. |
| `kills_roam_duration_max` | `150` | Maximum: Kills roaming duration, in seconds. |
| `top_loot_cells_max` | `10` | Number of top loot-cell candidates considered for this style. |

### `personalities.cautious.travel`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `cover_preference` | `1` | Weight of exposed path length in route scoring. |
| `max_detour_ratio` | `1.6` | Maximum path-length ratio for a preferred covered detour. |
| `pause_chance` | `0.35` | Chance, 0-1, of a travel pause when eligible. |
| `pause_duration_min` | `1` | Minimum: Travel pause duration, in seconds. |
| `pause_duration_max` | `2.5` | Maximum: Travel pause duration, in seconds. |
| `pause_interval` | `30` | Travel pause-check interval in seconds. |
| `exposed_sprint_chance` | `0.9` | Chance, 0-1, of sprinting through exposed travel when eligible. |

### `personalities.cautious.squad_loot_wait`

| Field | Default | Meaning / units |
|---|---|---|
| `cover_chance` | `0.9` | Chance, 0-1, of providing cover while a squadmate loots. |
| `stay_behind_chance` | `0.7` | Conditional chance, 0-1, of staying behind after choosing to cover. |

### `personalities.cautious`

| Field | Default | Meaning / units |
|---|---|---|
| `main_mix_quest` | `0.23` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.06` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.71` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_count_min` | `2` | Minimum: Main-objective count. |
| `main_count_max` | `4` | Maximum: Main-objective count. |
| `extract_threshold_min` | `400000` | Minimum: Individual looted-value extraction target, in roubles. |
| `extract_threshold_max` | `800000` | Maximum: Individual looted-value extraction target, in roubles. |
| `loot_coverage_min` | `0.85` | Minimum: Fraction of the loot area to cover, 0-1. |
| `loot_coverage_max` | `0.95` | Maximum: Fraction of the loot area to cover, 0-1. |
| `sprint_propensity` | `0.2` | Ordinary sprint tendency, 0-1. Movement safety/stamina gates still apply. |
| `locked_door_chance` | `0.1` | Chance, 0-1, used for ordinary eligible locked-door behaviour; dedicated Rush/operation plans have their own logic. |
| `mini_loot_threshold` | `5000` | Minimum ordinary item value per occupied slot, in roubles; some item classes bypass it. |
| `scavenge_sweep_radius` | `15` | Local scavenge sweep radius in metres. |
| `splinter_search_radius` | `18` | Individual nearby search radius in metres. |
| `kills_roam_duration_min` | `30` | Minimum: Kills roaming duration, in seconds. |
| `kills_roam_duration_max` | `150` | Maximum: Kills roaming duration, in seconds. |
| `top_loot_cells_max` | `10` | Number of top loot-cell candidates considered for this style. |

### `personalities.average.travel`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `cover_preference` | `0.35` | Weight of exposed path length in route scoring. |
| `max_detour_ratio` | `1.2` | Maximum path-length ratio for a preferred covered detour. |
| `pause_chance` | `0.12` | Chance, 0-1, of a travel pause when eligible. |
| `pause_duration_min` | `0.5` | Minimum: Travel pause duration, in seconds. |
| `pause_duration_max` | `1.5` | Maximum: Travel pause duration, in seconds. |
| `pause_interval` | `40` | Travel pause-check interval in seconds. |
| `exposed_sprint_chance` | `0.65` | Chance, 0-1, of sprinting through exposed travel when eligible. |

### `personalities.average.squad_loot_wait`

| Field | Default | Meaning / units |
|---|---|---|
| `cover_chance` | `0.7` | Chance, 0-1, of providing cover while a squadmate loots. |
| `stay_behind_chance` | `0.4` | Conditional chance, 0-1, of staying behind after choosing to cover. |

### `personalities.average`

| Field | Default | Meaning / units |
|---|---|---|
| `main_mix_quest` | `0.34` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.33` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.33` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_count_min` | `1` | Minimum: Main-objective count. |
| `main_count_max` | `5` | Maximum: Main-objective count. |
| `extract_threshold_min` | `500000` | Minimum: Individual looted-value extraction target, in roubles. |
| `extract_threshold_max` | `1000000` | Maximum: Individual looted-value extraction target, in roubles. |
| `loot_coverage_min` | `0.65` | Minimum: Fraction of the loot area to cover, 0-1. |
| `loot_coverage_max` | `0.75` | Maximum: Fraction of the loot area to cover, 0-1. |
| `sprint_propensity` | `0.5` | Ordinary sprint tendency, 0-1. Movement safety/stamina gates still apply. |
| `locked_door_chance` | `0.3` | Chance, 0-1, used for ordinary eligible locked-door behaviour; dedicated Rush/operation plans have their own logic. |
| `mini_loot_threshold` | `10000` | Minimum ordinary item value per occupied slot, in roubles; some item classes bypass it. |
| `scavenge_sweep_radius` | `10` | Local scavenge sweep radius in metres. |
| `splinter_search_radius` | `30` | Individual nearby search radius in metres. |
| `kills_roam_duration_min` | `60` | Minimum: Kills roaming duration, in seconds. |
| `kills_roam_duration_max` | `300` | Maximum: Kills roaming duration, in seconds. |
| `top_loot_cells_max` | `10` | Number of top loot-cell candidates considered for this style. |

### `personalities.aggressive.travel`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `cover_preference` | `0.12` | Weight of exposed path length in route scoring. |
| `max_detour_ratio` | `1.1` | Maximum path-length ratio for a preferred covered detour. |
| `pause_chance` | `0.04` | Chance, 0-1, of a travel pause when eligible. |
| `pause_duration_min` | `0.3` | Minimum: Travel pause duration, in seconds. |
| `pause_duration_max` | `1` | Maximum: Travel pause duration, in seconds. |
| `pause_interval` | `50` | Travel pause-check interval in seconds. |
| `exposed_sprint_chance` | `0.9` | Chance, 0-1, of sprinting through exposed travel when eligible. |

### `personalities.aggressive.squad_loot_wait`

| Field | Default | Meaning / units |
|---|---|---|
| `cover_chance` | `0.65` | Chance, 0-1, of providing cover while a squadmate loots. |
| `stay_behind_chance` | `0.2` | Conditional chance, 0-1, of staying behind after choosing to cover. |

### `personalities.aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `main_mix_quest` | `0.18` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.64` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.18` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_count_min` | `2` | Minimum: Main-objective count. |
| `main_count_max` | `4` | Maximum: Main-objective count. |
| `extract_threshold_min` | `1000000` | Minimum: Individual looted-value extraction target, in roubles. |
| `extract_threshold_max` | `1500000` | Maximum: Individual looted-value extraction target, in roubles. |
| `loot_coverage_min` | `0.5` | Minimum: Fraction of the loot area to cover, 0-1. |
| `loot_coverage_max` | `0.6` | Maximum: Fraction of the loot area to cover, 0-1. |
| `sprint_propensity` | `0.8` | Ordinary sprint tendency, 0-1. Movement safety/stamina gates still apply. |
| `locked_door_chance` | `0.45` | Chance, 0-1, used for ordinary eligible locked-door behaviour; dedicated Rush/operation plans have their own logic. |
| `mini_loot_threshold` | `15000` | Minimum ordinary item value per occupied slot, in roubles; some item classes bypass it. |
| `scavenge_sweep_radius` | `8` | Local scavenge sweep radius in metres. |
| `splinter_search_radius` | `39` | Individual nearby search radius in metres. |
| `kills_roam_duration_min` | `90` | Minimum: Kills roaming duration, in seconds. |
| `kills_roam_duration_max` | `450` | Maximum: Kills roaming duration, in seconds. |
| `top_loot_cells_max` | `5` | Number of top loot-cell candidates considered for this style. |

### `personalities.very_aggressive.travel`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `cover_preference` | `0` | Weight of exposed path length in route scoring. |
| `max_detour_ratio` | `1` | Maximum path-length ratio for a preferred covered detour. |
| `pause_chance` | `0` | Chance, 0-1, of a travel pause when eligible. |
| `pause_duration_min` | `0` | Minimum: Travel pause duration, in seconds. |
| `pause_duration_max` | `0` | Maximum: Travel pause duration, in seconds. |
| `pause_interval` | `60` | Travel pause-check interval in seconds. |
| `exposed_sprint_chance` | `1` | Chance, 0-1, of sprinting through exposed travel when eligible. |

### `personalities.very_aggressive.squad_loot_wait`

| Field | Default | Meaning / units |
|---|---|---|
| `cover_chance` | `0.45` | Chance, 0-1, of providing cover while a squadmate loots. |
| `stay_behind_chance` | `0.1` | Conditional chance, 0-1, of staying behind after choosing to cover. |

### `personalities.very_aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `main_mix_quest` | `0.06` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_kills` | `0.83` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_mix_loot_value` | `0.11` | Relative share of this ordinary main-goal type before global/map scales and eligible special goals. |
| `main_count_min` | `2` | Minimum: Main-objective count. |
| `main_count_max` | `5` | Maximum: Main-objective count. |
| `extract_threshold_min` | `1500000` | Minimum: Individual looted-value extraction target, in roubles. |
| `extract_threshold_max` | `3000000` | Maximum: Individual looted-value extraction target, in roubles. |
| `loot_coverage_min` | `0.3` | Minimum: Fraction of the loot area to cover, 0-1. |
| `loot_coverage_max` | `0.45` | Maximum: Fraction of the loot area to cover, 0-1. |
| `sprint_propensity` | `1` | Ordinary sprint tendency, 0-1. Movement safety/stamina gates still apply. |
| `locked_door_chance` | `0.6` | Chance, 0-1, used for ordinary eligible locked-door behaviour; dedicated Rush/operation plans have their own logic. |
| `mini_loot_threshold` | `20000` | Minimum ordinary item value per occupied slot, in roubles; some item classes bypass it. |
| `scavenge_sweep_radius` | `5` | Local scavenge sweep radius in metres. |
| `splinter_search_radius` | `45` | Individual nearby search radius in metres. |
| `kills_roam_duration_min` | `150` | Minimum: Kills roaming duration, in seconds. |
| `kills_roam_duration_max` | `750` | Maximum: Kills roaming duration, in seconds. |
| `top_loot_cells_max` | `3` | Number of top loot-cell candidates considered for this style. |

## Rush and sniper styles

Behaviour and technical explanation: [Rush and sniper styles](Rush-objectives.md).

### `rush`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `travel_timeout` | `600` | Maximum applicable approach time, in seconds. |
| `own_spawn_exclusion` | `80` | Own-spawn exclusion distance in metres, combined with the point radius. |
| `spawn_sectors` | `2` | Maximum sectors in a Spawn rush. |
| `spawn_deadline` | `300` | Spawn-rush deadline in raid seconds. |
| `sniper_min_zoom` | `4` | Minimum available suitable optic magnification. |
| `sniper_disengage_distance` | `60` | Close-threat distance in metres for the sniper post. |
| `sniper_combat_hold` | `true` | Allow the limited sniper post-retention combat integration. |
| `sniper_catalogue_version` | `1` | Internal catalogue migration marker, not a difficulty setting. |

### `rush.timmy`

| Field | Default | Meaning / units |
|---|---|---|
| `chance` | `0.05` | Opening Rush roll for this personality, expressed as 0-1. |
| `spawn_weight` | `0` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `boss_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `marked_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `custom_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_weight` | `2` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `sniper_hold_min` | `120` | Minimum: Sniper hold duration, in seconds. |
| `sniper_hold_max` | `240` | Maximum: Sniper hold duration, in seconds. |
| `spawn_start_window` | `120` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `boss_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `marked_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `custom_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `search_scale` | `1` | Multiplier for the Rush search duration. |

### `rush.cautious`

| Field | Default | Meaning / units |
|---|---|---|
| `chance` | `0.15` | Opening Rush roll for this personality, expressed as 0-1. |
| `spawn_weight` | `0` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `boss_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `marked_weight` | `3` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `custom_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_weight` | `6` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `sniper_hold_min` | `240` | Minimum: Sniper hold duration, in seconds. |
| `sniper_hold_max` | `480` | Maximum: Sniper hold duration, in seconds. |
| `spawn_start_window` | `120` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `boss_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `marked_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `custom_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `search_scale` | `1` | Multiplier for the Rush search duration. |

### `rush.average`

| Field | Default | Meaning / units |
|---|---|---|
| `chance` | `0.25` | Opening Rush roll for this personality, expressed as 0-1. |
| `spawn_weight` | `0` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `boss_weight` | `2` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `marked_weight` | `2` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `custom_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_weight` | `3` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `sniper_hold_min` | `180` | Minimum: Sniper hold duration, in seconds. |
| `sniper_hold_max` | `360` | Maximum: Sniper hold duration, in seconds. |
| `spawn_start_window` | `120` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `boss_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `marked_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `custom_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `search_scale` | `1` | Multiplier for the Rush search duration. |

### `rush.aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `chance` | `0.5` | Opening Rush roll for this personality, expressed as 0-1. |
| `spawn_weight` | `3` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `boss_weight` | `3` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `marked_weight` | `2` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `custom_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `sniper_hold_min` | `90` | Minimum: Sniper hold duration, in seconds. |
| `sniper_hold_max` | `180` | Maximum: Sniper hold duration, in seconds. |
| `spawn_start_window` | `120` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `boss_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `marked_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `custom_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `search_scale` | `1` | Multiplier for the Rush search duration. |

### `rush.very_aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `chance` | `0.8` | Opening Rush roll for this personality, expressed as 0-1. |
| `spawn_weight` | `5` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `boss_weight` | `3` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `marked_weight` | `2` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `custom_weight` | `1` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_weight` | `0.5` | Relative selection weight for this Rush type; zero disables that type for this style. |
| `sniper_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `sniper_hold_min` | `60` | Minimum: Sniper hold duration, in seconds. |
| `sniper_hold_max` | `120` | Maximum: Sniper hold duration, in seconds. |
| `spawn_start_window` | `120` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `boss_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `marked_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `custom_start_window` | `600` | Latest raid elapsed time in seconds at which this Rush type may be selected. |
| `search_scale` | `1` | Multiplier for the Rush search duration. |

## Ambush, camping and airdrops

Behaviour and technical explanation: [Ambush, camping and airdrops](Ambush-and-camping.md).

### `ambush`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `pmc` | `true` | Allow this feature for eligible PMCs. |
| `player_scav` | `true` | Allow eligible AI PlayerScavs; credential and objective restrictions still apply. |
| `require_cover` | `true` | Require valid cover for the applicable ambush formation; airdrops have a direct-loot fallback. |
| `check_interval` | `60` | Interval between ordinary ambush checks, in seconds. |
| `cooldown` | `300` | Ambush cooldown in seconds. |
| `travel_timeout` | `120` | Maximum applicable approach time, in seconds. |
| `member_spacing` | `4` | Spacing between formation members, in metres. |

### `ambush.hotspots`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `distance_min` | `10` | Minimum: Distance from the ambush target, in metres. |
| `distance_max` | `35` | Maximum: Distance from the ambush target, in metres. |
| `search_radius` | `200` | Candidate search range, in metres. |

### `ambush.extracts`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `distance_min` | `20` | Minimum: Distance from the ambush target, in metres. |
| `distance_max` | `45` | Maximum: Distance from the ambush target, in metres. |
| `search_radius` | `200` | Candidate search range, in metres. |

### `ambush.airdrops`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `distance_min` | `15` | Minimum: Distance from the ambush target, in metres. |
| `distance_max` | `40` | Maximum: Distance from the ambush target, in metres. |
| `search_radius` | `500` | Candidate search range, in metres. |

### `ambush.timmy`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.15` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.05` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `30` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `90` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.2` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `20` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `60` | Maximum: Airdrop hold duration, in seconds. |

### `ambush.cautious`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.65` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.25` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `120` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `300` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.65` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `90` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `180` | Maximum: Airdrop hold duration, in seconds. |

### `ambush.average`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.3` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.1` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `60` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `150` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.4` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `45` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `120` | Maximum: Airdrop hold duration, in seconds. |

### `ambush.aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.15` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.05` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `30` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `90` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.25` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `20` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `60` | Maximum: Airdrop hold duration, in seconds. |

### `ambush.very_aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.05` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.02` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `20` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `60` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.15` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `10` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `40` | Maximum: Airdrop hold duration, in seconds. |

### `ambush.player_scav_style`

| Field | Default | Meaning / units |
|---|---|---|
| `kill_ambush_chance` | `0.25` | Chance, 0-1, of an eligible Kills ambush. |
| `extract_main_chance` | `0.1` | Chance, 0-1, reserved for the final Extract Camp main. |
| `extract_duration_min` | `45` | Minimum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `extract_duration_max` | `120` | Maximum: Legacy extract hold field; final Extract Camp now waits for time-based departure. |
| `airdrop_chance` | `0.45` | Chance, 0-1, of an eligible airdrop response. |
| `airdrop_duration_min` | `30` | Minimum: Airdrop hold duration, in seconds. |
| `airdrop_duration_max` | `90` | Maximum: Airdrop hold duration, in seconds. |

## Multi-step operations

Behaviour and technical explanation: [Multi-step operations](Multi-step-operations.md).

### `multi_step`

| Field | Default | Meaning / units |
|---|---|---|
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `pmc` | `true` | Allow this feature for eligible PMCs. |
| `player_scav` | `true` | Allow eligible AI PlayerScavs; credential and objective restrictions still apply. |
| `step_timeout` | `600` | Timeout for an operation step, in seconds. |
| `loot_duration` | `90` | Operation loot duration in seconds. |
| `regroup_timeout` | `45` | Operation regroup wait in seconds. |
| `customs_extraction_multiplier` | `0.5` | Multiplier for the normal Customs operation-extraction roll. |
| `customs_nearby_exit_distance` | `50` | Distance in metres used for the Customs nearby-exit check. |
| `labs_blackout_chance` | `0.2` | Chance, 0-1, per Labs raid that turning the lights off is offered as an operation. |

### `multi_step.timmy`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.15` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0.25` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `0.8` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.cautious`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.4` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0.5` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `1` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.average`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.35` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0.5` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `0.65` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.5` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0.5` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `0.25` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.very_aggressive`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.6` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0.4` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `0.1` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.player_scav_style`

| Field | Default | Meaning / units |
|---|---|---|
| `loot_main_chance` | `0.25` | Chance, 0-1, of replacing an eligible Loot main with a multi-step operation. |
| `extraction_chance` | `0` | Normal operation-extraction chance, 0-1. Reserve has a separate no-usable-exit fallback. |
| `disable_alarm_chance` | `0.75` | Chance, 0-1, of the optional supported alarm-disabling step. |

### `multi_step.weights`

| Field | Default | Meaning / units |
|---|---|---|
| `kiba` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `ultra` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `object21ws` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `object14` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `saferoom-loot` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `saferoom-extract` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `d2` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `hermetic` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `zb013` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-main` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-med` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-hangar` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-collector` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-parking` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |
| `labs-lights` | `1` | Relative selection weight for this operation; zero removes it from weighted selection. |

## Ghost Mode

Behaviour and technical explanation: [Ghost Mode](Ghost-mode.md).

JSON prefix: `ai_limiter`.

| Field | Default | Meaning / units |
|---|---|---|
| `wake_for_spectators` | `true` | Wake bots when the remaining humans are spectators so the world stays visible to them. |
| `enabled` | `true` | Enable this section. Eligibility and other feature gates still apply. |
| `ghost_movement` | `true` | Continue supported ORBIT-controlled movement while bodies sleep. |
| `native_ghost_movement` | `true` | Continue supported native behaviour in Ghost for bots ORBIT does not control. |
| `ghost_fights_mode` | `"simulated"` | `simulated`, `real` or `off`. Real wakes encounters for physical combat. |
| `ghost_awake_behavior` | `"sleep_awake"` | `sleep_awake` or `wake_ghost`: how Ghost/awake bot contacts are handled. |
| `ghost_fight_sounds` | `true` | Play weapon audio for simulated Ghost fights. |
| `dormant_scavs` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_goons` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_bosses` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_cultists` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_raiders` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_bloodhounds` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_others` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `full_sleep` | `true` | Remove the standard-policy awake-population floor. |
| `min_awake_bots` | `6` | Background awake target when Full sleep is OFF; the effective target is capped by population. |
| `sleep_distance` | `250` | Standard-policy sleep distance from humans, in metres. |
| `wake_distance` | `200` | Wake radius around humans, in metres; also informs the tighter type policy. |
| `hostile_wake_distance` | `75` | Proximity wake threshold for relevant hostile contacts, in metres. |
| `wake_interval_ms` | `50` | Spacing of ordinary wake activations in milliseconds; urgent wakes can bypass it. |
| `ghost_looting` | `true` | Allow supported looting during Ghost activity. |
| `ghost_hearing` | `true` | Allow eligible Ghost groups to investigate gunfire. |
| `ghost_hearing_players_range` | `350` | Hearing distance in metres for this listener category and weapon sound type. |
| `ghost_hearing_players_suppressed_range` | `120` | Hearing distance in metres for this listener category and weapon sound type. |
| `ghost_hearing_vanilla_range` | `200` | Hearing distance in metres for this listener category and weapon sound type. |
| `ghost_hearing_vanilla_suppressed_range` | `80` | Hearing distance in metres for this listener category and weapon sound type. |
| `ghost_hearing_min_shots` | `4` | Minimum clustered shots for a hearing event. |
| `ghost_hearing_cooldown_seconds` | `150` | Cooldown between eligible investigation decisions. |
| `ghost_hearing_memory_seconds` | `45` | Lifetime of a remembered sound event. |
| `ghost_hearing_cluster_radius` | `60` | Radius in metres for grouping nearby shots. |
| `ghost_hearing_very_aggressive_pct` | `85` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_aggressive_pct` | `60` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_average_pct` | `30` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_cautious_pct` | `8` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_timmy_pct` | `3` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_player_scav_pct` | `20` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_scav_pct` | `30` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_goons_pct` | `75` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_bosses_pct` | `30` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_cultists_pct` | `0` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_raiders_pct` | `50` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_rogues_pct` | `50` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_bloodhounds_pct` | `50` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_hearing_black_division_pct` | `75` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |
| `ghost_fight_frequency` | `"normal"` | `rare`, `normal` or `frequent`: encounter odds and pair cooldown. |
| `ghost_fight_lethality` | `1` | Simulated casualty multiplier, 0.5-2. Affects both sides. |
| `scoped_wake` | `true` | Wake eligible visible distant bots through a supported optic. |
| `scoped_wake_max_distance` | `800` | Maximum scoped wake range in metres. |
| `dormant_black_division` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `dormant_ruaf` | `true` | Use the tighter default-dormant policy for this category; not a control switch. |
| `max_awake_bots` | `0` | Maximum awake bots. 0 means no limit. Takes priority over the minimum. |
| `ghost_hearing_ruaf_pct` | `50` | Base investigation chance in percent for this listener type; distance reduces the actual roll. |

## Map overrides

`map_overrides` is `{}` by default. Each map entry can contain the fields below. Every field defaults to `null`, meaning **inherit**, in the order global -> map. Empty and zero are not synonyms.

| Path inside `map_overrides.<map>` | Default | Meaning |
|---|---|---|
| `sleep_distance` | `null` | Standard-policy sleep distance from humans, in metres. |
| `wake_distance` | `null` | Wake radius around humans, in metres; also informs the tighter type policy. |
| `hostile_wake_distance` | `null` | Proximity wake threshold for relevant hostile contacts, in metres. |
| `scoped_wake_max_distance` | `null` | Maximum scoped wake range in metres. |
| `guard_duration_min` | `null` | Minimum: Ordinary POI guard duration, in seconds. |
| `guard_duration_max` | `null` | Maximum: Ordinary POI guard duration, in seconds. |
| `synthetic_guard_duration_min` | `null` | Minimum: Virtual patrol-point guard duration, in seconds. |
| `synthetic_guard_duration_max` | `null` | Maximum: Virtual patrol-point guard duration, in seconds. |
| `quest_weight_scale` | `null` | Multiplier for this ordinary main-objective type. |
| `kills_weight_scale` | `null` | Multiplier for this ordinary main-objective type. |
| `loot_weight_scale` | `null` | Multiplier for this ordinary main-objective type. |

Map override validation allows sleep 50-1,500 m, wake 25-1,500 m, hostile wake 0-150 m, scoped wake 200-1,500 m, guard durations 0-1,800 s and goal multipliers 0-5. Wake must not exceed sleep; minimum durations must not exceed maximums. These are schema limits, not claims that every extreme is a useful preset.

## Rush-point schema

`rush.maps` contains a complete point list per map. See the [built-in catalogue](Map-and-rush-catalogue.md). A new point starts with the schema defaults below; built-in or captured points override these values. A blank ID is not a valid saved point: every point needs a unique ID within its map.

| Field | New-object default | Meaning |
|---|---|---|
| `id` | `""` | Stable unique point ID within the map. |
| `name` | `"Rush point"` | Display name. |
| `kind` | `"Custom"` | Spawn, Boss, Marked, Custom or Sniper. Custom is shown as Other in the UI. |
| `enabled` | `true` | Allow selection when other conditions are satisfied. |
| `boss` | `""` | Resident boss role for a Boss point. |
| `door_id` | `""` | Exact scene door ID for Marked points. |
| `x` | `0` | Approach/post world X. |
| `y` | `0` | Approach/post world height. |
| `z` | `0` | Approach/post world Z. |
| `loot_x` | `0` | Room loot centre X. |
| `loot_y` | `0` | Room loot centre height. |
| `loot_z` | `0` | Room loot centre Z. |
| `radius` | `20` | Search/approach area radius, metres. |
| `search_seconds` | `25` | Base search duration, seconds. |
| `custom_mode` | `"Search"` | Other-point mode: Search, Camp, Loot or CampThenLoot. |
| `camp_seconds` | `60` | Other-point hold time, seconds. |
| `loot_radius` | `20` | Loot-area radius, metres. |
| `loot_seconds` | `120` | Loot phase time limit, seconds. |
| `weight` | `1` | Relative candidate selection weight. |
| `floor_id` | `null` | Optional floor filter. |
| `watch_yaw` | `0` | Sniper horizontal watch bearing, degrees. |
| `watch_arc` | `120` | Sniper horizontal watch cone, degrees. |
| `watch_distance` | `150` | Sniper sightline survey distance, metres. |
| `watch_pitch` | `-5` | Sniper vertical watch angle, degrees. |
| `elevated` | `false` | Allow an authored ground seed to search for a reachable roof 3-16 m higher. |

The catalogue supports up to 40 map entries and 256 points per map. Marked points need an exact door ID; Boss points need a supported resident role. Validation also checks finite coordinates, names, weights, radii and timers. Prefer [Door capture](Door-capture.md) and the UI over hand-writing a point from guessed coordinates.

## F12

These client-local controls are separate from the server preset. See [Configuration guide](Configuration-guide.md) and [Debug reports](Debug-reports-and-Raid-Review.md).

| Control | Default | Purpose |
|---|---|---|
| Quiet logging | ON | Suppress ordinary verbose messages, regardless of selected levels. |
| Log levels | Info, Warning, Error | Levels used when Quiet is OFF; enable all levels for a behaviour report. |
| Performance logging | OFF | Record slow frames and diagnostic captures. |
| Capture Rush door | OFF | Allow the authoring shortcut. Stored under the older key `Capture Marked Rush doors`. |
| Capture door shortcut | Left Ctrl + F8 | Capture the door whose interaction menu is visible. |
| Create debug ZIP | Action | Export available diagnostics; it is not a behaviour setting. |

The editor also includes preset metadata, zone geometry and import/export controls. Zone files use the `orbit-zones/1` contract rather than the snake_case behaviour schema. See [Zones and map settings](Zones-and-map-settings.md) and [Presets and addons](Presets-and-addons.md).

## Source references

These are the files behind this page.

- [Orbit.Server/Config/OrbitServerConfig.cs](../Orbit.Server/Config/OrbitServerConfig.cs)
- [Shared/BehaviorSettings.cs](../Shared/BehaviorSettings.cs)
- [Shared/TravelStyle.cs](../Shared/TravelStyle.cs)
- [Shared/SquadLootWaitStyle.cs](../Shared/SquadLootWaitStyle.cs)
- [Shared/AmbushSettings.cs](../Shared/AmbushSettings.cs)
- [Shared/MultiStepSettings.cs](../Shared/MultiStepSettings.cs)
- [Shared/RushSettings.cs](../Shared/RushSettings.cs)
- [Orbit/Plugin.cs](../Orbit/Plugin.cs)

---

[Guide home](README.md) | [Settings](Settings-reference.md) | [Troubleshooting](Troubleshooting.md) | [Report a problem](Debug-reports-and-Raid-Review.md) | [About ORBIT](About-ORBIT.md)
