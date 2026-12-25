namespace Orbit.Helpers
{
    // BotTypeUtils.IsBotScav as it is on 4.1, for harnesses with their own Profile
    internal static class BotTypeUtils
    {
        internal static bool IsBotScav(EFT.Profile profile) => profile != null && profile.Side == EFT.EPlayerSide.Savage && !profile.WillBeAPlayerScav();
    }
}
