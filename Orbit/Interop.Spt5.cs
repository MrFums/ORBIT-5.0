// The names both versions share, as they are on SPT 5.0 (IL2CPP). The other half is Interop.Spt41.cs.
global using System.Text.Json;
global using System.Text.Json.Nodes;
global using System.Text.Json.Serialization;
global using SPTushonka.Reflection.Patching;
global using BepInEx.Unity.IL2CPP;
global using Il2CppInterop.Runtime.InteropTypes;
global using Il2CppInterop.Runtime.InteropTypes.Arrays;
global using RequestHandler = SPTushonka.Common.Http.RequestHandler;
global using GameTask = Il2CppSystem.Threading.Tasks.Task;
global using GameItems = Il2CppSystem.Collections.Generic.List<EFT.InventoryLogic.Item>;
global using NextAction = Il2CppSystem.Nullable<AICoreActionResult<BotLogicDecision, CoreActionResultParams>>;
