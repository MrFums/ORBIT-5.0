global using Orbit.Tests.PortDoubles;
// SPT 5.0 port: ORBIT compares game objects by native pointer (x.Pointer == y.Pointer: one native object can have
// several C# wrappers). Harness doubles are plain managed objects, so give every object a Pointer that stands for its
// identity. Il2CppObjectBase's own Pointer property wins over this extension.
using System;
using System.Runtime.CompilerServices;

namespace Orbit.Tests.PortDoubles
{
    public static class PointerExtension
    {
        private static readonly ConditionalWeakTable<object, object> Ids = new();
        private static long _next;

        extension(object source)
        {
            public IntPtr Pointer => source == null ? IntPtr.Zero : (IntPtr)(long)Ids.GetValue(source, static _ => (object)System.Threading.Interlocked.Increment(ref _next));
        }
    }
}
