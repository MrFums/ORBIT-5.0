using System.Text.Json;
using System.Text.Json.Nodes;
using Orbit.Server.Config;
using Orbit.Server.Presets;
using Orbit.Server.Web;
using Orbit.Server.Zones;
using Orbit.Settings;
using Orbit.Zones;
using SPTarkov.Common.Models.Logging;

// Imports of SPT 4.1 configs, presets and zone packs into the 5.0 map list.
var checks = 0;
void Check(bool ok, string message) { if (!ok) throw new Exception(message); checks++; }
var snake = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
using var stream = new StreamReader(typeof(LegacyMaps).Assembly.GetManifestResourceStream("config-4.1.json")!);
var oldText = stream.ReadToEnd();
JsonObject Old() => JsonNode.Parse(oldText)!.AsObject();
JsonObject Points(JsonObject config) => config["rush"]!["maps"]!.AsObject();
Dictionary<string, List<RushPoint>> Import(JsonObject config) =>
    JsonNode.Parse(ConfigService.NormalizeJson(config.ToJsonString()))!["rush"]!["maps"].Deserialize<Dictionary<string, List<RushPoint>>>(snake)!;
string Key(List<RushPoint> points) => string.Join("\n", points.OrderBy(p => p.Id, StringComparer.Ordinal).Select(p => JsonSerializer.Serialize(p)));
JsonNode Node(RushPoint point) => JsonSerializer.SerializeToNode(point, snake)!;

// Nothing left of the removed layouts.
Check(ZoneStoreService.MapIds.All(id => !id.Contains('@') && MapViews.Views.ContainsKey(id) && FloorCatalog.For(id) != null), "Every map has a view and floors");
Check(ZoneStoreService.MapLabels.Count == ZoneStoreService.MapIds.Length && ZoneStoreService.MapLabels.Values.All(l => !l.Contains("rework") && !l.Contains("Fums")), "Plain map names");
Check(RushDefaults.Create().Keys.All(ZoneStoreService.MapIds.Contains), "Rush defaults only use real maps");
Check(ZoneBotTypes.Keys.Contains("BlackDivision") && ZoneBotTypes.Keys.Contains("RUAF") && !ZoneBotTypes.Keys.Contains("UNTAR"), "Base-game factions only");

foreach (var (map, points) in RushDefaults.Create())
    foreach (var p in points.Where(p => !p.Elevated && !string.IsNullOrEmpty(p.FloorId)))
        Check(FloorCatalog.Matches(map, p.FloorId, p.X, p.Y, p.Z), $"{map} {p.Name} stands on its floor {p.FloorId}");
foreach (var map in ZoneStoreService.MapIds)
    foreach (var zone in NativeFloorDefaults.ByMap[map].Keys)
        Check(map == "Labyrinth" || BuiltinZonePositions.TryGet(map, zone, out _), $"{map} {zone} has a position");
Check(FloorCatalog.Matches("Interchange", "2nd-floor", 0, 28, 0) && !FloorCatalog.Matches("Interchange", "2nd-floor", 300, 28, 0), "Mall floors keep their bounds");

// An untouched 4.1 config becomes exactly the 5.0 defaults.
var defaults = RushDefaults.Create();
var fresh = Import(Old());
foreach (var map in defaults.Keys) Check(Key(fresh[map]) == Key(defaults[map]), "Untouched 4.1 list equals the 5.0 default on " + map);
Check(fresh.Count == defaults.Count, "No leftover maps");

// Only the plain entry was edited: that edit survives.
var mine = Node(new RushPoint { Id = "mine", Name = "Mine", X = 5 });
var plain = Old(); Points(plain)["Interchange"]!.AsArray().Add(mine.DeepClone());
Check(Import(plain)["Interchange"].Any(p => p.Id == "mine"), "Edited plain entry kept over an untouched variant");
// The variant was edited: it was the layout in use, so it wins.
var variant = Old(); Points(variant)["Interchange"]!.AsArray().Add(mine.DeepClone());
Points(variant)["Interchange@rework"]!.AsArray().Add(Node(new RushPoint { Id = "rework", Name = "Rework" }));
Check(Import(variant)["Interchange"].Any(p => p.Id == "rework") && Import(variant)["Interchange"].All(p => p.Id != "mine"), "Edited variant wins");
var cleared = Old(); Points(cleared)["Lighthouse@rework"] = new JsonArray();
Check(Import(cleared)["Lighthouse"].Count == 0, "A list emptied on purpose stays empty");
// A 5.0 config never used its variant entry.
var five = (JsonObject)variant.DeepClone(); five["multi_step"]!["labs_blackout_chance"] = 0.2;
Check(Import(five)["Interchange"].Any(p => p.Id == "mine") && Import(five)["Interchange"].All(p => p.Id != "rework"), "5.0 config keeps the entry it used");

// Old spawn sectors: moved ones are the user's, disabled ones stay disabled, deleted ones stay deleted, and it runs once.
var shoreline = Old(); var list = Points(shoreline)["Shoreline"]!.AsArray();
list.First(p => (string)p!["id"]! == "spawn-1")!["x"] = -900;
list.Remove(list.First(p => (string)p!["id"]! == "spawn-4"));
foreach (var p in list) if ((string)p!["kind"]! == "Spawn" && (string)p["id"]! != "spawn-1") p["enabled"] = false;
var moved = Import(shoreline)["Shoreline"];
Check(moved.Single(p => p.Id == "spawn-1").X == -900, "Moved sector kept");
Check(moved.All(p => p.Id != "spawn-4"), "Deleted sector not restored");
Check(moved.Where(p => p.Kind == "Spawn" && p.Id != "spawn-1").All(p => !p.Enabled) && moved.Count(p => p.Kind == "Spawn") > 15, "New sectors follow the disabled state");
var again = JsonNode.Parse(ConfigService.NormalizeJson(shoreline.ToJsonString()))!.AsObject();
Points(again)["Shoreline"]!.AsArray().RemoveAt(Points(again)["Shoreline"]!.AsArray().Count - 1);
Check(Import(again)["Shoreline"].Count == moved.Count - 1 && !LegacyMaps.NeedsUpgrade(JsonSerializer.SerializeToElement(again)), "Upgrade runs once");
Check(fresh["Lighthouse"].Any(p => p.DoorId.Contains("EFT-58431")) && fresh["Lighthouse"].All(p => p.DoorId != "door_Lighthouse_Complex_00009" && p.Boss != "bossGluhar"), "Lighthouse marked room is the substation");

// Per-map settings and removed factions.
var settings = Old();
settings["map_overrides"] = JsonNode.Parse("{\"Interchange\":{\"wake_distance\":120,\"sleep_distance\":200},\"Interchange@rework\":{\"sleep_distance\":300},\"bigmap@fums13\":{\"wake_distance\":90}}");
settings["movement"]!["sprint_by_type"]!["UNTAR"] = 0.9; settings["movement"]!["sprint_by_type"]!["RUAF"] = 0.25;
var config = JsonSerializer.Deserialize<OrbitServerConfig>(ConfigService.NormalizeJson(settings.ToJsonString()), snake)!;
Check(config.MapOverrides["Interchange"] is { WakeDistance: 120, SleepDistance: 300 } && config.MapOverrides["bigmap"].WakeDistance == 90 && config.MapOverrides.Count == 2, "Overrides merged");
Check(!config.Movement.SprintByType.ContainsKey("UNTAR") && config.Movement.SprintByType["RUAF"] == 0.25f, "Removed factions dropped, base ones kept");

// Startup on a copied 4.1 folder, then on a preset library with the old entries.
var dir = Directory.CreateTempSubdirectory("orbit-legacy-maps-");
try
{
    (PresetService Presets, ConfigService Config, ZoneStoreService Zones) Boot()
    {
        var configs = new ConfigService(new TestLogger<ConfigService>()) { ModDirectory = dir.FullName };
        var zones = new ZoneStoreService(new TestLogger<ZoneStoreService>()) { ModDirectory = dir.FullName };
        var presets = new PresetService(configs, zones, new EditHistoryService(configs, zones), new TestLogger<PresetService>());
        presets.Initialize();
        Check(presets.Error == null && presets.MirrorWarning == null, presets.Error ?? presets.MirrorWarning ?? "Startup");
        return (presets, configs, zones);
    }
    var zoneDir = dir.CreateSubdirectory("zones").FullName;
    File.WriteAllText(Path.Combine(dir.FullName, "config.json"), variant.ToJsonString());
    var edited = new MapZoneModel { CustomZones = [new() { Name = "Upper", FloorId = "3rd-floor", BotTypes = ["PMC", "UNTAR", "ISB"] }] };
    File.WriteAllText(Path.Combine(zoneDir, "bigmap@fums13.json"), JsonSerializer.Serialize(edited));
    var first = Boot();
    var customs = first.Zones.GetZones("bigmap").CustomZones.Single();
    Check(customs.Name == "Upper" && customs.BotTypes!.SequenceEqual(["PMC"]), "Variant zone file became the map's zones");
    Check(first.Config.Config.Rush.Maps["Interchange"].Any(p => p.Id == "rework"), "Variant rush list used");
    Check(File.Exists(Path.Combine(dir.FullName, "presets", "legacy-2.0", "zones", "bigmap@fums13.json")), "Original variant file backed up");
    Check(JsonNode.Parse(first.Presets.ZonesForGame())!.AsObject().All(p => !p.Key.Contains('@')), "The game only gets real maps");

    var libraryFile = Path.Combine(dir.FullName, "presets", "library.json");
    var library = JsonNode.Parse(File.ReadAllText(libraryFile))!;
    var snapshot = library["Presets"]![0]!["Snapshot"]!;
    snapshot["Config"] = variant.DeepClone();
    snapshot["Maps"]!["Lighthouse@rework"] = JsonSerializer.SerializeToNode(new MapZoneModel { CustomZones = [new() { Name = "Light" }] });
    File.WriteAllText(libraryFile, library.ToJsonString());
    var second = Boot();
    Check(second.Zones.GetZones("Lighthouse").CustomZones.Single().Name == "Light", "Preset library upgraded");
    Check(!File.ReadAllText(libraryFile).Contains("@rework") && File.ReadAllText(libraryFile + ".before-map-merge.bak").Contains("@rework"), "Library rewritten once, original kept");

    // A zone pack made for the rework.
    var pack = new ZonePackModel { Name = "Old", Maps = new() { ["Interchange@rework"] = edited },
        RushPoints = new() { ["Interchange@rework"] = [new() { Id = "p", Name = "p" }] } };
    var (applied, skipped) = second.Zones.ImportPack(JsonSerializer.Serialize(pack), second.Config.Config.Rush);
    Check(applied.SequenceEqual(["Interchange"]) && skipped.Count == 0 && second.Config.Config.Rush.Maps["Interchange"].Single().Id == "p", "Old zone pack imports");
    var addon = AddonDiscovery.Parse(JsonSerializer.Serialize(pack), "old.json", second.Zones);
    Check(addon.Maps.Keys.SequenceEqual(["Interchange"]) && addon.RushPoints.Keys.SequenceEqual(["Interchange"]), "Old addon loads");
}
finally { dir.Delete(true); }
Console.WriteLine($"PASS LegacyMapsRegression ({checks} checks)");
