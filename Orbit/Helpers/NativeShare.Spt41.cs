using System.Reflection;

namespace Orbit.Helpers;

// Methods that share one native body only exist in the IL2CPP game (NativeShare.Spt5.cs).
internal static class NativeShare
{
    internal static int SharedWith(ModulePatch patch) => 0;
    internal static int SharedWith(MethodBase method) => 0;
}
