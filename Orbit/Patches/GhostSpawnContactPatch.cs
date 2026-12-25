using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using Orbit.Core;

namespace Orbit.Patches;

// Record preparation separately from the first Active state. PostActivate also runs on wakes.
public class GhostSpawnRegistrationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => AccessTools.Method(typeof(BotOwner), nameof(BotOwner.PreActivate));
    [PatchPrefix]
    public static void Prefix(BotOwner __instance)
    {
        Orbit.Helpers.PerformanceJournal.Event("spawn-preactivate", __instance?.ProfileId);
        Orbit.Helpers.SpawnDeathDiagnostics.Register(__instance);
        OrbitSingleton<OrbitManager>.Instance?.DormancySystem.RegisterSpawn(__instance);
    }
}

public class GhostSpawnActivationPatch : ModulePatch
{
    // SPT 5.0: the BotState setter is inlined into its callers on 1.3.5 (never fires). BotOwner.Activate()
    // (4.1 method_10, CallerCount 1) is where a bot goes Active; RegisterFirstActivation is idempotent.
    protected override MethodBase GetTargetMethod()
#if SPT5
        => AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Activate), System.Type.EmptyTypes);

    [PatchPostfix]
    public static void Postfix(BotOwner __instance)
#else
        => AccessTools.PropertySetter(typeof(BotOwner), nameof(BotOwner.BotState));

    [PatchPrefix]
    public static void Prefix(BotOwner __instance, EBotState value)
#endif
    {
#if SPT5
        if (__instance != null && __instance.BotState == EBotState.Active)
#else
        if (value == EBotState.Active)
#endif
        {
            Orbit.Helpers.PerformanceJournal.Event("body-active", __instance?.ProfileId);
            Orbit.Helpers.SpawnDeathDiagnostics.Register(__instance, active: true);
            OrbitSingleton<OrbitManager>.Instance?.DormancySystem.RegisterFirstActivation(__instance);
        }
    }
}

public class GhostSpawnContactPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
#if SPT5
        => AccessTools.PropertySetter(typeof(BotMemory), "GoalEnemy") /* 4.1 read BotOwner.Memory's field type */;
#else
        => AccessTools.PropertySetter(AccessTools.Field(typeof(BotOwner), nameof(BotOwner.Memory)).FieldType, "GoalEnemy");
#endif

    [PatchPrefix]
    public static bool Prefix(EnemyInfo value)
        => value == null || OrbitSingleton<OrbitManager>.Instance?.DormancySystem.DeferSpawnContact(value) != true;

#if SPT5
    // SPT 5.0 [2026-12-17, diagnostics only]: the game's own setter (or a goal-change handler such as
    // BirdEyeHoldLayer.OnGoalEnemyChanged) threw an NRE on Shoreline and Woods, both with the Goons in the raid.
    // Name the bot once per bot; the exception passes on unchanged.
    private static readonly System.Collections.Generic.HashSet<string> _reported = new();

    [PatchFinalizer]
    public static System.Exception Finalizer(BotMemory __instance, EnemyInfo value, System.Exception __exception)
    {
        if (__exception == null) return null;
        try
        {
            var owner = __instance?._owner;
            var id = owner?.Profile?.Id ?? "?";
            if (_reported.Add(id))
            {
                var agent = owner == null ? null : OrbitSingleton<BotRoster>.Instance?.GetAgent(owner);
                Log.Warning($"GOAL ENEMY SETTER THREW: bot={owner?.Profile?.Info?.Nickname} role={owner?.Profile?.Info?.Settings?.Role} "
                    + $"dead={owner?.IsDead} agent={(agent == null ? "none" : agent.ToString())} dormant={agent?.IsDormant} "
                    + $"layer={owner?.Brain?.BaseBrain?.CurLayerInfo?.Name()} enemy={value?.Person?.Profile?.Info?.Nickname} "
                    + $"enemyRole={value?.Person?.Profile?.Info?.Settings?.Role} error={__exception.GetType().Name}");
            }
        }
        catch { }
        return __exception;
    }
#endif
}

// Also cover direct visibility writes before SetVisible marks the contact seen and
// synchronously calls CalcGoalForBot. SAIN normally reaches the CheckLookEnemy guard.
public class GhostSpawnFirstSightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
        => AccessTools.Method(typeof(EnemyInfo), nameof(EnemyInfo.SetVisible), new[] { typeof(bool) });

    [PatchPrefix]
    public static bool Prefix(EnemyInfo __instance, bool value)
    {
        if (!value || OrbitSingleton<OrbitManager>.Instance?.DormancySystem
                .DeferSpawnContact(__instance, firstSight: true, source: "first-sight") != true) return true;
        __instance.SetCanShoot(false);
        return false;
    }
}
