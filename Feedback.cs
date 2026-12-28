using UnityEngine;
using Sonity.Internal;
namespace BeastPresets;
public sealed partial class Plugin {
 static bool AllowSound(SoundEventBase __0,Transform __2){
  #if TEST
  var allowed=Filter(__0,__2);
  if(__0!=null&&step>0)log.LogInfo((allowed?"Play ":"Skip ")+__0.name);
  return allowed;
  #else
  return Filter(__0,__2);
  #endif
 }
 static bool Filter(SoundEventBase __0,Transform __2){
  if(pending==null||lobby==null||__0==null)return true;
  var ui=UIManager.Instance;
  if(__0==ui.uiFocusSound||__0==ui.uiFocusMouseSound||__0==ui.uiConfirmTattooSound)return false;
  if(__0!=lobby.tattooBrandMaleSound&&__0!=lobby.tattooBrandFemaleSound)return true;
  foreach(var player in lobby.playerSlots){
   if(player!=null&&player.playerIndex==slot&&player.characterModel!=null&&player.characterModel.transform==__2)return false;
  }
  return true;
 }
 static void Sound(string kind){
  var ui=UIManager.Instance;
  if(ui==null)return;
  var sound=kind switch {
   "move"=>ui.uiFocusSound,"hover"=>ui.uiFocusMouseSound,"back"=>ui.uiBackSound,
   "done"=>ui.uiConfirmSound,"error"=>ui.uiNopeSound,_=>ui.uiClickSound
  };
  if(sound!=null)sound.Play2D();
 }
 static string Local(string term,string fallback){
  var name=I2.Loc.LocalizationManager.GetTranslation(term,true,0,true,false,null,null,true);
  return string.IsNullOrWhiteSpace(name)||name==term?fallback:name;
 }
 static string Colour(int id)=>id switch {0=>"Blue",1=>"Purple",2=>"Yellow",3=>"Pink",_=>"Unknown"};
}
