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
 if(Time.realtimeSinceStartup>105)Application.Quit();
 }
 static Build original,first,eagle;
 static void Require(bool ok,string test){
  if(!ok){step=99;throw new System.Exception("Eagle test failed: "+test+" ("+status+")");}
 }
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
 var fight=g.ui.pages[0].navCharacterConfirm;
 foreach(var a in fight.GetComponentsInChildren<UnityEngine.UI.Image>(true))
 log.LogInfo($"Fight {a.name} {a.sprite?.name} colour={a.color} parent={a.transform.parent.name} material={a.material?.name} rect={a.rectTransform.rect} pos={a.rectTransform.anchoredPosition}");
 log.LogInfo($"Groups {fight.unselectedVisual?.name} {fight.focusVisual?.name} {fight.hoverVisual?.name}");
 log.LogInfo("Labels "+StringManager.GetBeastSkillName(BeastType.Wolf,0)+" / "+StringManager.GetCosmeticName(BeastType.Wolf,0)+" / "+StringManager.GetTattooName(TattooType.HasteOnKill)+" / "+StringManager.GetCosmeticName(original.Outfit));
 foreach(var col in g.ui.pages[0].colourOptions)log.LogInfo("Colour "+col.selectionIndex+" "+col.colourImage.sprite.name);
 log.LogInfo("Term "+g.ui.pages[0].characterName.Term);
 log.LogInfo("Wolf "+Local(StringManager.GetBeastSkillName(BeastType.Wolf,0),"missing")+" "+Local(StringManager.GetBeastSkillName(BeastType.Wolf,1),"missing"));
 Toggle();Edit("New");draft="Arena champion";Confirm();
 Edit("New");draft="Gladiator";Confirm();dirty=true;break;
 case 3:
 for(int i=0;i<4;i++)items.Add(Build.Capture(g,slot,"Page check "+i));
 dirty=true;step=12;break;
 case 12:
 focus=keys.IndexOf(">");ControllerAccept();step=13;break;
 case 13:
 log.LogInfo($"Next page focus {Current} selected {selected} players {count}");
 focus=keys.IndexOf("<");ControllerAccept();step=14;break;
 case 14:
 log.LogInfo($"Previous page focus {Current} selected {selected} players {count}");
 items.RemoveRange(2,4);dirty=true;step=15;break;
 case 15:
 foreach(var key in new[]{"RENAME","DELETE","CLOSE","REPLACE","row0","row1"}){
  focus=keys.IndexOf(key);Move(key.StartsWith("row")?1:-2);
  log.LogInfo(key+" -> "+Current);
 }
 step=11;break;
 case 11:ScreenCapture.CaptureScreenshot("panel.png");step=4;break;
 case 4:Sound("back");Edit("New");dirty=true;step=9;break;
 case 9:ScreenCapture.CaptureScreenshot("save.png");step=10;break;
 case 10:Edit("");dirty=true;step=5;
 var b=Build.Capture(g,slot,"Test");
 b.Beast=BeastType.Eagle;b.Variant=0;b.Gender=1-b.Gender;b.Colour=(first.Colour+1)%4;b.Outfit=CosmeticType.Default;
 b.Slots[0]=TattooType.None;
 (b.Slots[1],b.Slots[2])=(b.Slots[2],b.Slots[1]);
 Begin(b);dirty=true;break;
 case 5:
 eagle=Build.Capture(g,slot,"Better Eagle");
 Require(eagle.Beast==BeastType.Eagle&&eagle.IsBetterEagle==EagleRoster.Merged,"regular Eagle");
 eagle.IsBetterEagle=true;
 Begin(eagle);
 step=20;break;
 case 20:
 var captured=Build.Capture(g,slot,"Saved Eagle");
 Require(captured.IsBetterEagle==EagleRoster.Available&&captured.Matches(eagle),"Better choice");
 var oldJson=System.Text.Json.JsonSerializer.Serialize(captured);
 var legacy=System.Text.Json.JsonSerializer.Deserialize<Build>(
  System.Text.RegularExpressions.Regex.Replace(oldJson,"\\\"IsBetterEagle\\\":(true|false),",""));
 Require(!legacy.IsBetterEagle,"legacy default");
 items.Add(EagleRoster.Available?captured:eagle);
 Library.Write(items);
 eagle=Library.Read()[items.Count-1];
 Require(eagle.IsBetterEagle,"saved flag");
 items.RemoveAt(items.Count-1);
 Library.Write(items);
 Begin(legacy);break;
 case 21:
 var normal=Build.Capture(g,slot,"Regular");
 Require(normal.Beast==BeastType.Eagle&&normal.IsBetterEagle==EagleRoster.Merged,"restore regular");
 Begin(eagle);break;
 case 22:
 var restored=Build.Capture(g,slot,"Restored");
 Require(restored.Matches(eagle)&&restored.IsBetterEagle==EagleRoster.Available&&eagle.IsBetterEagle,"restore saved");
 Require(first.Matches(Build.Capture(g,0,"Check")),"first seat");
 log.LogInfo($"Eagle checks passed available={EagleRoster.Available} merged={EagleRoster.Merged}");
 step=6;
 focus=keys.IndexOf("row1");
 buttons[focus].action();
 log.LogInfo("Preview only "+(pending==null&&selected==1));
 focus=keys.IndexOf("row0");
 ControllerAccept();
 log.LogInfo("A selected "+selected+" applying "+(pending!=null));break;
 case 6:
 log.LogInfo("First unchanged "+first.Matches(Build.Capture(g,0,"Check")));
 log.LogInfo("Round trip "+original.Matches(Build.Capture(g,slot,"Check")));
 Edit("Rename");draft="Spare";Confirm();
 Edit("Delete");dirty=true;step=16;break;
 case 16:
 log.LogInfo("Delete confirmation has no caret "+(caret==null));
 ScreenCapture.CaptureScreenshot("delete.png");step=17;break;
 case 17:
 Confirm();Edit("Delete");Confirm();
 Close();break;
 default:Application.Quit();break;
 }
 }
}
#endif
