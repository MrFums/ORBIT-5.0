// The names both versions share, as they are on SPT 4.1 (Mono). The other half is Interop.Spt5.cs.
global using Newtonsoft.Json;
global using RequestHandler = SPT.Common.Http.RequestHandler;
global using SPT.Reflection.Patching;
global using GameTask = System.Threading.Tasks.Task;
global using GameItems = System.Collections.Generic.List<EFT.InventoryLogic.Item>;
global using NextAction = AICoreActionResult<BotLogicDecision, CoreActionResultParams>?;
global using QuestStatusData = EFT.Quests.QuestDataClass;
global using EReserveWayResult = ReserveWayResult;
