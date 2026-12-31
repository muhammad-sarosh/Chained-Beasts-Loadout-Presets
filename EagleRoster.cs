using System;
using System.Reflection;
using BepInEx.Unity.IL2CPP;

namespace BeastPresets;

// Better Eagle 0.3.5 has no public API. Resolve its optional roster state once,
// after all BepInEx plugins have loaded. Never alter Chosen or send custom messages.
internal static class EagleRoster {
 const BindingFlags Fields=BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
 static readonly bool[] chosen,focus;
 internal static readonly bool Merged;
 internal static bool Available=>chosen!=null;
 static EagleRoster(){
  try{
   if(!IL2CPPChainloader.Instance.Plugins.TryGetValue("chainedbeasts.bettereagle",out var info)
      ||info.Instance==null)return;
   var plugin=info.Instance.GetType();
   var picker=plugin.Assembly.GetType("BetterEagle.Picker");
   if(plugin.GetField("Chosen",Fields)?.GetValue(null) is not bool[] choices||
      picker?.GetField("focus",Fields)?.GetValue(null) is not bool[] highlights||
      plugin.GetField("Replace",Fields)?.GetValue(null) is not bool merged||
      choices.Length<4||highlights.Length<4){
    Plugin.RosterWarning("Unsupported Better Eagle roster. Using standard beast selection.");
    return;
   }
   chosen=choices;focus=highlights;Merged=merged;
  }catch(Exception e){Plugin.RosterWarning("Better Eagle integration unavailable: "+e.Message);}
 }
 internal static bool Selected(int player)=>Available&&(uint)player<chosen.Length&&chosen[player];
 internal static bool Resolve(bool saved)=>Available&&(Merged||saved);
 internal static void Prepare(int player,bool better){
  // StartChoice resets focus to the old choice. Set the desired column immediately
  // before the selection RPC so Picker.Select commits and synchronizes it.
  if(Available&&!Merged&&(uint)player<focus.Length)focus[player]=better;
 }
}
