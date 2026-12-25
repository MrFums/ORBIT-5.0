namespace Orbit.Helpers
{
    // 4.1 has no padlocks
    internal static class PadlockBridge
    {
        internal static bool IsPadlocked(object target) => false;
        internal static bool HasThroughLink(object target) => false;
    }
}
