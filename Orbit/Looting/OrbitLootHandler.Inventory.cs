namespace Orbit.Looting;

public partial class OrbitLootHandler
{
    internal void CheckInventoryForSession(System.Threading.CancellationToken ct)
    {
        if (OwnsSession(ct) && LootTaskRunning) EnsureInventoryAvailable(ct);
    }

    internal void EnsureInventoryAvailable(System.Threading.CancellationToken ct)
    {
        CheckSession(ct);
#if BOT_FIXES
        if (!InventoryBusy()) return;
#else
        var inventory = _player.InventoryController;
        bool blocked = inventory.IsInventoryBlocked();
        if (!blocked)
            foreach (var operation in inventory.SelectEvents<EFT.InventoryLogic.ItemEventArgs>()) { blocked = true; break; }
        if (!blocked) return;
#endif
        NeedsAwakeInventory |= DormantMode;
        ReportInventoryFailure(ct, true);
        throw new LootInventoryBusyException();
    }

#if BOT_FIXES
    private bool InventoryBusy()
    {
        var inventory = _player.InventoryController;
        if (inventory.IsInventoryBlocked()) return true;
        foreach (var operation in inventory.SelectEvents<EFT.InventoryLogic.ItemEventArgs>()) return true;
        return false;
#endif
    }

#if BOT_FIXES
    // SPT 5.0 [2026-12-08]: a sweep starts the next container a few frames after the last one closed, while the
    // last move is still settling. Aborting there cost a retry of several seconds (13 of 81 stops in a Customs
    // raid ended "inventory-pending" with nothing searched). Wait up to this long for it first.
    private const int InventorySettleWaitMs = 1500;

    internal async System.Threading.Tasks.Task WaitInventoryAvailableAsync(System.Threading.CancellationToken ct)
    {
        for (var waited = 0; waited < InventorySettleWaitMs && InventoryBusy(); waited += 100)
        {
            await System.Threading.Tasks.Task.Delay(100, ct);
            CheckSession(ct);
        }
        EnsureInventoryAvailable(ct);
    }

}
#endif
