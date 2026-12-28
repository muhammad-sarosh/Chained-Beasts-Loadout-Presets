using System;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;
namespace BeastPresets;
[BepInPlugin("chainedbeasts.presets","Beast Presets","1.0.0")]
public sealed partial class Plugin:BasePlugin {
 static BepInEx.Logging.ManualLogSource log;
 public override void Load(){
 log=Log;
 var h=new Harmony("chainedbeasts.presets");
 h.Patch(AccessTools.Method(typeof(GameServerLobby),"Update"),postfix:new HarmonyMethod(typeof(Plugin),nameof(Tick)));
#if TEST
 h.Patch(AccessTools.Method(typeof(GameManager),"Update"),postfix:new HarmonyMethod(typeof(Plugin),nameof(StartTest)));
#endif
 }
 static void Tick(GameServerLobby __instance){
 var g=__instance;
 if(g.uiState==null||g.ui==null||!NetworkSession.InstanceExists)return;
 try{
#if TEST
 Probe(g);
#endif
 }catch(Exception e){log.LogError(e);}
 }
}
