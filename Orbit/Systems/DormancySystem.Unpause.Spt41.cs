using EFT;

namespace Orbit.Systems;

public partial class DormancySystem
{
    // 5.0's Unpause can throw (DormancySystem.Unpause.Spt5.cs).
    private static void UnpausePatrol(BotOwner bot) => bot.PatrollingData.Unpause();
}
