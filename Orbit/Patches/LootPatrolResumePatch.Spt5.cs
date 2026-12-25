using System;
using EFT;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AI;

namespace Orbit.Patches;

// Unpause restores patrol bookkeeping but also submits a native route. That route can
// invoke BSG's failed-path teleport while ORBIT still owns this bot's movement.
internal static class LootPatrolResumePatch
{
    [ThreadStatic] private static BotOwner _resuming;
    internal static bool Ready { get; private set; }

    internal static void Enable()
    {
        if (Ready) return;
        var harmony = new Harmony("orbit.loot.patrol-resume");
        try
        {
            // SPT 5.0: 4.1 swapped the GoToPoint call inside PatrollingData.Unpause with a transpiler, which only
            // sees the interop stub now. A prefix on GoToPoint refuses the route while Resume is on the stack.
            var goToPoint = AccessTools.Method(typeof(BotOwner), nameof(BotOwner.GoToPoint),
                new[] { typeof(Vector3), typeof(bool), typeof(float), typeof(bool), typeof(bool), typeof(bool), typeof(bool), typeof(bool) })
                ?? throw new MissingMethodException(nameof(BotOwner), nameof(BotOwner.GoToPoint));
            harmony.Patch(goToPoint, prefix: new HarmonyMethod(typeof(LootPatrolResumePatch), nameof(GuardRoute)));
            Ready = true;
            Log.Info("LOOT PATROL: scoped resume guard ready");
        }
        catch (Exception e)
        {
            harmony.UnpatchSelf();
            Log.Warning($"LOOT PATROL: resume guard unavailable; loot cleanup will keep native patrol paused: {e.Message}");
        }
    }

    internal static void Resume(BotOwner bot)
    {
        if (!Ready || bot == null) return;
        // SPT 5.0: restore the patrol bookkeeping in C# instead of calling the native Unpause. Its body is
        // `if (Status == pause) { Status = _prevStatus; if (Status == go) _owner.GoToPoint(PointControl.PatrolPoint...); }`,
        // and the route is refused here anyway (GuardRoute). On 1.3.5 the native call threw a NullReferenceException
        // (no PointControl/PatrolPoint) for about 30 loot sessions a raid. Status's setter is native (private, public
        // in the interop), so its side effects still run.
        var data = bot.PatrollingData;
        if (data == null || data.Status != PatrolStatus.pause) return;
        var previous = _resuming;
        _resuming = bot;
        try { data.Status = data._prevStatus; }
        finally { _resuming = previous; }
    }

    private static bool GuardRoute(BotOwner __instance, ref NavMeshPathStatus __result)
    {
        if (!Orbit.Helpers.Same.Ref(_resuming, __instance)) return true;
        Log.Debug($"LOOT PATROL: {__instance.ProfileId} resumed patrol state without submitting a native route");
        __result = NavMeshPathStatus.PathInvalid;
        return false;
    }
}
