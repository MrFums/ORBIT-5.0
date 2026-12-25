using System.Text.Json;
using System.Text.Json.Nodes;
using Orbit.Server.Zones;
using Orbit.Zones;

namespace Orbit.Server.Config;

/// <summary>SPT 4.1 keeps an entry per map version, so nothing is merged here. See LegacyMaps.Spt5.cs.</summary>
public static class LegacyMaps
{
    public static readonly string[] FileIds = ZoneStoreService.MapIds;

    public static bool IsVariant(string id) => false;
    public static string BaseOf(string id) => id;

    public static Dictionary<string, MapZoneModel> UpgradeZones(Dictionary<string, MapZoneModel> maps, JsonElement? config,
        ZoneStoreService zones) => maps;

    public static void UpgradeRush(ZonePackModel pack) { }
    public static void UpgradeConfig(JsonObject config) { }
    public static bool NeedsUpgrade(JsonElement config) => false;
}
