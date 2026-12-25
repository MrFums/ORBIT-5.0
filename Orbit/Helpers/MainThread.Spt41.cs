using System.Threading.Tasks;

namespace Orbit.Helpers;

// Unity brings every await back to the main thread on 4.1, and the game's tasks are plain ones.
internal static class MainThread
{
    internal static Task<T> Await<T>(Task<T> task) => task;
}
