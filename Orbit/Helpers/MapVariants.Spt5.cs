namespace Orbit.Helpers;

// On 5.0 the reworked layouts are the maps themselves, so there's one entry per map (on 4.1 they came from map mods:
// MapVariants.Spt41.cs).
public static class MapVariants
{
    // the map key of the 1.0 Interchange layout
    internal const string NewInterchange = "Interchange";

    public static string Detect(string mapId) => "";

    public static string ZoneKey(string mapId, string variant) => mapId;
}
