using System.Runtime.CompilerServices;

namespace Orbit.Helpers;

// On SPT 5.0 one game object can have two C# wrappers (Same.Spt5.cs). On 4.1 it's the object itself.
internal static class Same
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool Ref(object a, object b) => ReferenceEquals(a, b);
}
