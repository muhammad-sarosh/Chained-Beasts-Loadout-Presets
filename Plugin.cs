using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
namespace BeastPresets;
[BepInPlugin("chainedbeasts.presets","Beast Presets","1.4.0")]
public sealed partial class Plugin:BasePlugin {
 static BepInEx.Logging.ManualLogSource log;
 public override void Load(){
 log=Log;
 var h=new Harmony("chainedbeasts.presets");
 foreach(var method in new[]{"HandleSubmit","HandleCancel","HandleNavigation","HandleGlobalCancel","HandleQuitOrDisconnect"})
  h.Patch(AccessTools.Method(typeof(GameServerLobby),method),prefix:new HarmonyMethod(typeof(Plugin),nameof(AllowInput)));
 h.Patch(AccessTools.Method(typeof(GameServerLobby),"OnNetworkDespawn"),prefix:new HarmonyMethod(typeof(Plugin),nameof(Reset)));
 h.Patch(AccessTools.Method(typeof(GameServerLobby),"Update"),postfix:new HarmonyMethod(typeof(Plugin),nameof(Tick)));
 h.Patch(AccessTools.Method(typeof(Sonity.Internal.SoundManagerInternals),"InternalPlay"),prefix:new HarmonyMethod(typeof(Plugin),nameof(AllowSound)));
#if TEST
 h.Patch(AccessTools.Method(typeof(Platforms.Steam),"WriteFile"),prefix:new HarmonyMethod(typeof(Plugin),nameof(NoSave)));
 h.Patch(AccessTools.Method(typeof(GameManager),"Update"),postfix:new HarmonyMethod(typeof(Plugin),nameof(StartTest)));
#endif
 }
 internal static void RosterWarning(string message)=>log.LogWarning(message);
 static float lastError;
 static void Reset(){Close();if(root!=null)UnityEngine.Object.Destroy(root);root=null;buttons.Clear();}
 static void Tick(GameServerLobby __instance){
 var g=__instance;
 if(g.uiState==null||g.ui==null||!NetworkSession.InstanceExists)return;
 try{
 Frame(g);
#if TEST
 Probe(g);
#endif
 }catch(Exception e){pending=null;status="Could not complete action";dirty=true;if(Time.realtimeSinceStartup>lastError){log.LogError(e);lastError=Time.realtimeSinceStartup+5;}}
 }
}
