using System.Collections.Generic;
using EFT.InventoryLogic;

namespace Orbit.Helpers;

// What Il2Cpp.Spt5.cs has to convert, 4.1 takes as it is.
internal static class Il2Cpp
{
    internal static IEnumerable<T> Enumerable<T>(IEnumerable<T> items) => items;

    internal static IEnumerable<CompoundItem> Compounds<T>(IEnumerable<T> items) where T : CompoundItem => items;

    internal static void AcceptableItems<T>(InventoryController controller, EquipmentSlot[] slots, IList<T> into) where T : Item
        => controller.GetAcceptableItemsNonAlloc<T>(slots, into);

    internal static void ComponentsInChildren<T>(UnityEngine.Component root, bool includeInactive, List<T> into) where T : UnityEngine.Component
        => root.GetComponentsInChildren(includeInactive, into);

    internal static BotLogicDecision? Decision(EFT.BotOwner bot) => bot?.Brain?.LastDecision;

    internal static NextAction NoAction() => null;

    internal static NextAction Action(AICoreActionResult<BotLogicDecision, CoreActionResultParams> action) => action;

    internal const ReserveWayResult Stay = ReserveWayResult.stay;

    internal static EFT.IObserverToPlayerBridge AliveBridge(EFT.GameWorld world, string profileId)
        => world?.GetAlivePlayerBridgeByProfileID(profileId);

    internal static EFT.BotOwner Member(BotsGroup group, int i) => group.Member(i);
}
