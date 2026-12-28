#if TEST
using UnityEngine;
namespace BeastPresets;
public sealed partial class Plugin {
 static bool NoSave(ref Il2CppSystem.Threading.Tasks.Task __result){__result=Il2CppSystem.Threading.Tasks.Task.CompletedTask;return false;}
 static float next;
 static int step=-1;
 static void StartTest(GameManager __instance){
 if(step==-1&&__instance.State==GameManager.eState.MENU){step=0;next=Time.realtimeSinceStartup+2;}
 if(step==0&&Time.realtimeSinceStartup>next){step=1;next+=5;__instance.HostLocalServer();}
 if(Time.realtimeSinceStartup>70)Application.Quit();
 }
 static Build original,first;
 static void Probe(GameServerLobby g){
 if(step<1||Time.realtimeSinceStartup<next||pending!=null)return;
 if(step==1&&count<2){
 next=Time.realtimeSinceStartup+2;
 var device=count==0?(UnityEngine.InputSystem.InputDevice)UnityEngine.InputSystem.Keyboard.current:UnityEngine.InputSystem.InputSystem.AddDevice("Gamepad","PresetPad",null);
 NetworkManagerEx.Instance.Transport.AddLocalClient(device);
 return;
 }
 if(client==null)return;
 next=Time.realtimeSinceStartup+.7f;
 log.LogInfo("Stage "+step+" "+status+" "+g.uiState.GetState(slot));
 switch(step++){
 case 1:
 first=Build.Capture(g,0,"First");seat=1;dirty=true;step=8;break;
 case 8:step=2;original=Build.Capture(g,slot,"Original");
 ScreenCapture.CaptureScreenshot("closed.png");break;
 case 2:
 Toggle();Edit("New");draft="Arena champion";Confirm();
 Edit("New");draft="Gladiator";Confirm();dirty=true;break;
 case 3:ScreenCapture.CaptureScreenshot("panel.png");break;
 case 4:
 var b=Build.Capture(g,slot,"Test");
 b.Beast=BeastType.Eagle;b.Variant=0;b.Gender=1-b.Gender;b.Colour=(first.Colour+1)%4;b.Outfit=CosmeticType.Default;
 b.Slots[0]=TattooType.None;
 (b.Slots[1],b.Slots[2])=(b.Slots[2],b.Slots[1]);
 Begin(b);dirty=true;break;
 case 5:Begin(Library.Read()[0]);dirty=true;break;
 case 6:
 log.LogInfo("First unchanged "+first.Matches(Build.Capture(g,0,"Check")));
 log.LogInfo("Round trip "+original.Matches(Build.Capture(g,slot,"Check")));
 Edit("Rename");draft="Spare";Confirm();
 Edit("Delete");Confirm();Edit("Delete");Confirm();
 Close();break;
 default:Application.Quit();break;
 }
 }
}
#endif
