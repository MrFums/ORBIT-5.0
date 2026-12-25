// SPT 5.0 port test double for Orbit.OrbitSingleton<T>. On 4.1, ORBIT kept its own singletons (BotRoster, OrbitManager)
// in Comfort.Common.Singleton<T>, and the harnesses set them there. The port moved them to OrbitSingleton<T> (the IL2CPP
// Singleton<T> can't hold managed types). In tests both are managed, so this double reads and writes the harness's own
// Comfort.Common.Singleton<T> double when it has one: harness setup stays exactly as on 4.1.
using System;
using System.Reflection;

namespace Orbit
{
    internal static class OrbitSingleton<T> where T : class
    {
        private static readonly FieldInfo Field = Find();
        private static T _own;

        private static FieldInfo Find()
        {
            // The harness's Singleton<T> double: Comfort.Common's first, else one a harness put in its own namespace.
            Type open = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                open = asm.GetType("Comfort.Common.Singleton`1", false);
                if (open != null) break;
            }
            if (open == null)
            {
                foreach (var t in typeof(OrbitSingleton<>).Assembly.GetTypes())
                {
                    if (t.Name == "Singleton`1" && t.Namespace != null && t.Namespace.StartsWith("Orbit")) { open = t; break; }
                }
            }
            if (open == null) return null;
            try
            {
                var f = open.MakeGenericType(typeof(T)).GetField("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
                return f != null && typeof(T).IsAssignableFrom(f.FieldType) ? f : null;
            }
            catch (ArgumentException)
            {
                return null; // T doesn't meet the double's constraints
            }
        }

        internal static T Instance
        {
            get => Field != null ? (T)Field.GetValue(null) : _own;
            private set { if (Field != null) Field.SetValue(null, value); else _own = value; }
        }

        internal static bool Instantiated => Instance != null;
        internal static void Create(T instance) => Instance = instance;

        internal static void Release(T instance)
        {
            if (Orbit.Helpers.Same.Ref(Instance, instance)) Instance = null;
        }
    }
}
