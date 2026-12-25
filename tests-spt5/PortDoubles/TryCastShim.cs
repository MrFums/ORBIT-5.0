// SPT 5.0 port test doubles: ORBIT downcasts game objects with Il2CppInterop's TryCast<T>() (C# type patterns can
// miss on interop wrappers in game). Harness doubles are plain managed objects, so TryCast is a plain `as` here.
// Il2CppObjectBase's own instance TryCast wins where a double derives from it.
public static class PortTryCastShim
{
    public static T TryCast<T>(this object value) where T : class => value as T;
}
