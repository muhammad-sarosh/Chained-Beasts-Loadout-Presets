#if TEST
using UnityEngine;
namespace BeastPresets;
public sealed partial class Plugin {
 static float next;
 static int step=-1;
 static void StartTest(GameManager __instance){
 if(step==-1&&__instance.State==GameManager.eState.MENU){step=0;next=Time.realtimeSinceStartup+2;}
 if(step==0&&Time.realtimeSinceStartup>next){step=1;next+=4;__instance.HostLocalServer();}
 if(Time.realtimeSinceStartup>48)Application.Quit();
 }
 static void Probe(GameServerLobby g){
 if(step<1||Time.realtimeSinceStartup<next)return;
 next=Time.realtimeSinceStartup+.45f;
 var s=g.uiState;var c=NetworkSession.Instance.LocalClients[0];
 log.LogInfo($"{step} {s.GetState(0)} B{s.beastIndex[0]} V{s.beastVariantIndex[0]} G{s.genderIndex[0]} C{s.colorIndex[0]} U{s.cosmeticIndex[0]} T{s.GetEquippedTattoo(0,0)} {s.equippedTattoos.Length}/{s.connected.Length} {g.GetUnlockedTattooSlotCount(c)}");
 switch(step++){
 case 1:ScreenCapture.CaptureScreenshot("before.png");break;
 case 2:g.HandleNavigationCharacterSelectRpc(c);break;
 case 3:g.HandleCharacterVariantSelectedRpc(c,1,0);break;
 case 4:g.HandleNavigationGenderRpc(c);break;
 case 5:g.HandleNavigationColourSelectedRpc(c,2);break;
 case 6:g.HandleNavigationCosmeticRpc(c);break;
 case 7:g.HandleCosmeticSelectedRpc(c,0);break;
 case 8:g.HandleNavigationTattooSelectRpc(c);break;
 case 9:g.HandleTattooSelectedRpc(c,0);break;
 case 10:g.HandleTattooSlotSelectedRpc(c,0);break;
 case 11:g.HandleTattooSlotSelectedRpc(c,0);break;
 case 12:g.HandleNavigationTattooBackRpc(c);break;
 default:Application.Quit();break;
 }
 }
}
#endif
