namespace Orbit.Helpers
{
    // 5.0's extra factions aren't in 4.1
    internal static class RolesDouble
    {
        internal static bool IsBlackDivision(this EFT.WildSpawnType role) => false;
        internal static bool IsRuaf(this EFT.WildSpawnType role) => false;
    }
}
