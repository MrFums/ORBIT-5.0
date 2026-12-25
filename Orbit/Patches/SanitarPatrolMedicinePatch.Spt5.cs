using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using HarmonyLib;

namespace Orbit.Patches;

// Sanitar's reserve patrol scripts manufacture an injury to perform an ambient medical animation.
// Keep the patrol, including item drops, but leave treatment to his normal medical decisions.
internal static class SanitarPatrolMedicinePatch
{
    private const string PatchId = "orbit.sanitar.patrol-medicine";
    private static readonly HashSet<string> Reported = new();
    internal static bool Ready { get; private set; }

    // SPT 5.0: 4.1 replaced the medicine calls inside the two scripts' ManualUpdate with a transpiler, which only
    // sees the interop stub now. A prefix/finalizer scopes each script update to its bot, and prefixes on the
    // medicine methods skip them for Sanitar while that scope is open.
    [ThreadStatic] private static BotOwner _scope;
    [ThreadStatic] private static bool _scopeAllMedicine;

    internal static void Enable()
    {
        if (Ready) return;
        var harmony = new Harmony(PatchId);
        try
        {
            foreach (var type in new[] { typeof(DropItemAndHealReservWay), typeof(UseSurgeKitReservWay) })
                harmony.Patch(Require(AccessTools.Method(type, "ManualUpdate", new[] { typeof(BotOwner) }), type, "ManualUpdate"),
                    prefix: new HarmonyMethod(typeof(SanitarPatrolMedicinePatch), nameof(OpenScope)),
                    finalizer: new HarmonyMethod(typeof(SanitarPatrolMedicinePatch), nameof(CloseScope)));
            GuardMedicine(harmony, typeof(BotSurgicalKit), "SetRandomPartToHeal", Type.EmptyTypes, nameof(SurgeryGuard));
            GuardMedicine(harmony, typeof(BotSurgicalKit), "ApplyToCurrentPart", new[] { typeof(Il2CppSystem.Action) }, nameof(SurgeryGuard));
            GuardMedicine(harmony, typeof(BotFirstAid), "SetRandomPartToHeal", Type.EmptyTypes, nameof(MedicineGuard));
            GuardMedicine(harmony, typeof(BotFirstAid), "TryApplyToCurrentPart", new[] { typeof(Il2CppSystem.Nullable<int>), typeof(Il2CppSystem.Action) }, nameof(MedicineGuard));
            GuardMedicine(harmony, typeof(BotStimulators), "TryApply", new[] { typeof(bool), typeof(Il2CppSystem.Nullable<int>), typeof(Il2CppSystem.Action<bool>) }, nameof(MedicineGuard));
            Ready = true;
            Log.Info("SANITAR PATROL: scripted medicine guard ready");
        }
        catch (Exception e)
        {
            harmony.UnpatchSelf();
            Log.Warning($"SANITAR PATROL: scripted medicine guard unavailable: {e.Message}");
        }
    }

    private static MethodInfo Require(MethodInfo method, Type type, string name)
        => method ?? throw new MissingMethodException(type.FullName, name);

    private static void GuardMedicine(Harmony harmony, Type type, string name, Type[] args, string guard)
    {
        var method = Require(AccessTools.Method(type, name, args), type, name);
        // SPT 5.0: a target folded with other native methods would detour them all.
        if (Orbit.Helpers.NativeShare.SharedWith(method) != 0)
            throw new InvalidOperationException($"{type.Name}.{name} shares native code with other methods");
        harmony.Patch(method, prefix: new HarmonyMethod(typeof(SanitarPatrolMedicinePatch), guard));
    }

    internal static void Clear() => Reported.Clear();

    private static void OpenScope(AReserveWayAction __instance, BotOwner bot, out (BotOwner, bool) __state)
    {
        __state = (_scope, _scopeAllMedicine);
        _scope = bot?.Profile?.Info?.Settings?.Role == WildSpawnType.bossSanitar ? bot : null;
        // DropItemAndHeal only manufactures surgery; UseSurgeKit also first aid and stimulators (as in 4.1).
        _scopeAllMedicine = __instance is UseSurgeKitReservWay;
    }

    private static Exception CloseScope(Exception __exception, (BotOwner, bool) __state)
    {
        (_scope, _scopeAllMedicine) = __state;
        return __exception;
    }

    private static bool SurgeryGuard() => _scope == null || !Skip(_scope);

    private static bool MedicineGuard() => _scope == null || !_scopeAllMedicine || !Skip(_scope);

    private static bool Skip(BotOwner bot)
    {
        if (bot?.Profile?.Info?.Settings?.Role != WildSpawnType.bossSanitar) return false;
        if (Reported.Add(bot.ProfileId))
            Log.Info($"SANITAR PATROL: {bot.Profile.Nickname} ({bot.ProfileId}) skipped scripted medicine; normal medical treatment preserved");
        return true;
    }
}
