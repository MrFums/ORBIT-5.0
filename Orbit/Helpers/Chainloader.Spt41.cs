using System.Collections.Generic;
using BepInEx;

namespace Orbit;

internal static class Chainloader
{
    internal static Dictionary<string, PluginInfo> PluginInfos => BepInEx.Bootstrap.Chainloader.PluginInfos;
}
