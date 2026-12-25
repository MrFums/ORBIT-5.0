using System.Text.Json.Serialization;

namespace Orbit.Server.Web;

/// <summary>Which SPT this build is for, for the pages: Razor markup can't use #if.</summary>
public static class Spt
{
#if SPT5
    public static bool Is5 => true;
    internal const JsonIgnoreCondition On5 = JsonIgnoreCondition.Never;
    internal const JsonIgnoreCondition On41 = JsonIgnoreCondition.Always;
#else
    public static bool Is5 => false;
    internal const JsonIgnoreCondition On5 = JsonIgnoreCondition.Always;
    internal const JsonIgnoreCondition On41 = JsonIgnoreCondition.Never;
#endif
}
