using System.Reflection;
using EFT.Interactive;

namespace Orbit
{
    // GameFields.cs for harnesses without Harmony
    internal static class DoorFieldDouble
    {
        extension(WorldInteractiveObject door)
        {
            internal WorldInteractiveObject.InteractionState _interaction => (WorldInteractiveObject.InteractionState)typeof(WorldInteractiveObject)
                .GetField("_interaction", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(door);
        }
    }
}
