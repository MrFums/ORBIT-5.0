using System.Reflection;
using HarmonyLib;
using Orbit.Systems;

namespace Orbit.Patches;

public class NativeGhostDecisionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(AICoreStrategy<BotLogicDecision>), "Update");

    [PatchPostfix]
    public static void Postfix(AICoreStrategy<BotLogicDecision> __instance,
        ref NextAction __result)
    {
        NativeGhostSystem.RefreshPeacefulDecision(__instance, ref __result);
        NativeGhostSystem.GuardDecision(__instance, ref __result);
    }
}
