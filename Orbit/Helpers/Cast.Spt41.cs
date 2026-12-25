namespace Orbit;

// On SPT 5.0 a game object's C# wrapper doesn't know its real class, so shared code asks with TryCast<T>().
// On 4.1 that's a plain `as`.
internal static class CastExtensions
{
    internal static T TryCast<T>(this object value) where T : class => value as T;
}
