using Comfort.Common;

namespace Orbit;

// The game's own Singleton<T> works with ORBIT's classes on 4.1, and other mods may look there.
internal static class OrbitSingleton<T> where T : class
{
    internal static T Instance => Singleton<T>.Instance;
    internal static bool Instantiated => Singleton<T>.Instantiated;
    internal static void Create(T instance) => Singleton<T>.Create(instance);
    internal static void Release(T instance) => Singleton<T>.Release(instance);
}
