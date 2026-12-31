using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using State=GameServerLobby.eState;
namespace BeastPresets;
public sealed partial class Plugin {
 static IEnumerator<Func<bool>> pending;
 static float deadline;
 static ulong owner;
 static string waiting;
 static void Begin(Build b){
  var g=lobby;var c=client;int i=slot;
  var old=Build.Capture(g,i,"Current");
  if(old.Matches(b)){Sound("done");status="Already equipped";return;}
  if(b.Slots.Length!=old.Slots.Length||!Enum.IsDefined(b.Beast)||!Enum.IsDefined(b.Outfit)
   ||b.Variant<0||b.Variant>15||b.Colour<0||b.Colour>=g.ui.pages[0].colourOptions.Length||b.Gender<0||b.Gender>1)
   {status="Incompatible build";return;}
  for(int j=0;j<b.Slots.Length;j++){
   if(old.Slots[j]==b.Slots[j])continue;
   if(j>=g.GetUnlockedTattooSlotCount(c)||g.IsTattooSlotLocked(i,j)||
    (b.Slots[j]!=TattooType.None&&(!g.IsTattooUnlocked(c,b.Slots[j])||g.GetSortedTattoos(c).IndexOf(b.Slots[j])<0)))
    {status="Tattoo or slot unavailable";return;}
  }
  owner=c.LocalID;
  pending=Equip(g,c,i,old,b).GetEnumerator();
  status="Equipping...";
  Advance();
 }
 static void Advance(){
  if(!pending.MoveNext()){pending=null;Sound(status=="Equipped"?"done":"error");dirty=true;return;}
  deadline=Time.realtimeSinceStartup+3;
 }
 static IEnumerable<Func<bool>> Equip(GameServerLobby g,ClientIdentifier c,int i,Build old,Build b){
  GameServerLobby.UIState S()=>g.uiState;
  State Mode()=>S().GetState(i);
  if(old.Beast!=b.Beast||old.Variant!=b.Variant||old.WantsBetterEagle!=b.WantsBetterEagle){
   waiting="Beast";
   g.HandleNavigationCharacterSelectRpc(c);
   yield return ()=>Mode()==State.CHARACTER_NAVIGATE;
   g.HandleCharacterVariantFocusedRpc(c,(int)b.Beast,b.Variant);
   if(b.Beast==BeastType.Eagle)EagleRoster.Prepare(i,b.WantsBetterEagle);
   g.HandleCharacterVariantSelectedRpc(c,(int)b.Beast,b.Variant);
   yield return ()=>S().beastIndex[i]==(int)b.Beast&&S().beastVariantIndex[i]==b.Variant
     &&(b.Beast!=BeastType.Eagle||EagleRoster.Selected(i)==b.WantsBetterEagle);
  }
  if(S().genderIndex[i]!=b.Gender){
   waiting="Gender";g.HandleNavigationGenderRpc(c);
   yield return ()=>S().genderIndex[i]==b.Gender;
  }
  if(S().cosmeticIndex[i]!=(int)b.Outfit){
   waiting="Outfit";g.HandleNavigationCosmeticRpc(c);
   yield return ()=>Mode()==State.COSMETIC_NAVIGATE;
   g.HandleCosmeticHoverRpc(c,(int)b.Outfit);
   g.HandleCosmeticSelectedRpc(c,(int)b.Outfit);
   yield return ()=>S().cosmeticIndex[i]==(int)b.Outfit;
  }
  TattooType At(int j)=>S().GetEquippedTattoo(i,j);
  var changes=Enumerable.Range(0,b.Slots.Length).Where(j=>At(j)!=b.Slots[j]).ToArray();
  if(changes.Length>0){
   waiting="Tattoos";g.HandleNavigationTattooSelectRpc(c);
   yield return ()=>Mode()==State.TATTOO_NAVIGATE||Mode()==State.TATTOO_UNEQUIP;
   foreach(int j in changes){
    if(At(j)==TattooType.None)continue;
    g.HandleTattooSlotSelectedRpc(c,j);
    yield return ()=>At(j)==TattooType.None;
   }
   foreach(int j in changes){
    if(b.Slots[j]==TattooType.None)continue;
    int index=g.GetSortedTattoos(c).IndexOf(b.Slots[j]);
    if(index<0){status="Tattoo unavailable";yield break;}
    g.HandleTattooFocusedRpc(c,index);
    g.HandleTattooSelectedRpc(c,index);
    yield return ()=>Mode()==State.TATTOO_EQUIP;
    g.HandleTattooSlotSelectedRpc(c,j);
    yield return ()=>At(j)==b.Slots[j];
   }
   g.HandleNavigationTattooBackRpc(c);
   yield return ()=>Mode()==State.TATTOO_SELECT;
  }
  if(S().colorIndex[i]!=b.Colour){
   waiting="Colour";g.HandleNavigationColourSelectedRpc(c,b.Colour);
   yield return ()=>S().colorIndex[i]==b.Colour;
  }
  status=b.Matches(Build.Capture(g,i,"Check"))?"Equipped":"Check selections";
 }
}
