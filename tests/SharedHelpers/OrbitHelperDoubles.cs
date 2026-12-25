// SPT 5.0 port test doubles for ORBIT helpers that wrap IL2CPP-only APIs. Managed equivalents with the 4.1 behaviour.
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Orbit.Helpers
{
    internal static class MainThread
    {
        internal static void Pump() { }
        internal static Task<T> Await<T>(Task<T> task) => task;
        internal static Task Await(Task task) => task;
    }

    internal static class Il2Cpp
    {
        // Managed <-> IL2CPP collection conversions: on 4.1 the managed value was passed as is.
        internal static T Enumerable<T>(T items) => items;
        internal static T Compounds<T>(T items) => items;
        internal static T Items<T>(T source) => source;

        // The rest wrap 1.3.5 API changes. Harness game doubles keep the 4.1 API, so call that (late-bound: each
        // harness has its own doubles for these game types).
        internal static void AcceptableItems<T>(dynamic controller, object slots, IList<T> into)
        {
            try
            {
                controller.GetAcceptableItemsNonAlloc<T>((dynamic)slots, (dynamic)into); // 4.1 call (optional args left out)
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                controller.GetAcceptableItemsNonAlloc<T>((dynamic)slots, (dynamic)into, null, null);
            }
        }

        internal static void ComponentsInChildren<T>(dynamic root, bool includeInactive, List<T> into)
        {
            into.Clear();
            try
            {
                root.GetComponentsInChildren<T>(includeInactive, into); // 4.1 list overload
            }
            catch (Microsoft.CSharp.RuntimeBinder.RuntimeBinderException)
            {
                root.gameObject.GetComponentsInChildren<T>(includeInactive, into); // double keeps it on GameObject
            }
        }

        internal static dynamic Decision(dynamic bot) => bot?.Brain?.LastDecision;
        internal static dynamic AliveBridge(dynamic world, string profileId) => world?.GetAlivePlayerBridgeByProfileID(profileId);
        internal static bool? GroupHostile(dynamic group, dynamic player) => group == null || player == null ? null : (bool?)group.IsPlayerEnemy(player);
        internal static dynamic Member(dynamic group, int i) => group?.Member(i);
    }
}
