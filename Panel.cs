using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using Il2CppInterop.Runtime;
using Object=UnityEngine.Object;
namespace BeastPresets;

public sealed partial class Plugin {
 static GameObject root;
 static TMP_Text caret;
 static float blinkStart;
 static int lastHover=-1;
 static GameServerLobby lobby;
 static ClientIdentifier client;
 static int slot,seat,count,page,selected;
 static int focus=-1;
 static RectTransform pointer;
 static string Words(string s)=>System.Text.RegularExpressions.Regex.Replace(s,@"(?<=[a-z])(?=[A-Z])"," ");
 static bool dirty,open;
 static string status="",edit="",draft="";
 static List<Build> items;
 static Sprite plate,frame,bar,focusedBar;
 static Keyboard keyboard;
 static Il2CppSystem.Action<char> listener;
 static bool AllowInput()=>!open||root==null;
 static void Close(){
  open=false;dirty=true;edit="";status="";pending=null;
  if(keyboard!=null&&listener!=null)keyboard.remove_onTextInput(listener);
  keyboard=null;controller=null;
 }
 static Gamepad controller;
 static readonly HashSet<int> heldSticks=new();
 static bool SelectSeat(int start,int attempts){
  var locals=NetworkSession.Instance.LocalClients;
  for(int j=0;j<attempts;j++){
   int index=(start+j)%count;
   var id=locals[index];
   int player=(int)id.PlayerIndex;
   var s=lobby.uiState;
   if(player<0||player>=s.connected.Length||!s.connected[player]||s.GetState(player)==GameServerLobby.eState.READY)continue;
   seat=index;client=id;slot=player;
   return true;
  }
  return false;
 }
 static void OpenFrom(InputDevice device,Gamepad pad=null){
  if(open){Sound("back");Close();return;}
  var locals=NetworkSession.Instance.LocalClients;
  int target=-1;
  for(int i=0;i<count;i++){
   var assigned=GameInput.GetClientDevice(locals[i]);
   if(assigned==null)continue;
   if(assigned.Pointer==device.Pointer){target=i;break;}
   if(pad==null&&(assigned.Pointer==Keyboard.current?.Pointer||assigned.Pointer==Mouse.current?.Pointer))target=i;
  }
  if(target<0&&pad!=null){
   if(count==1)target=0;
   else{
    var mapped=GameInput.GetDeviceClient(pad);
    for(int i=0;i<count;i++){
     var id=locals[i];
     if((mapped!=null&&id.LocalID==mapped.LocalID&&id.NetworkID==mapped.NetworkID)||
        GameInput.GetClientInput(id)?.Device?.Pointer==pad.Pointer){target=i;break;}
    }
   }
   if(target<0){log.LogWarning("R3: no local seat assigned to "+pad.name);return;}
  }
  if(!SelectSeat(target<0?0:target,target<0?count:1))return;
  if(pad!=null)log.LogInfo($"R3: {pad.name} opened presets for P{slot+1}");
  controller=pad;
  Sound("click");Toggle();
 }
 static void Toggle(){
  if(open){Close();return;}
  items=Library.Read();selected=0;page=0;open=true;dirty=true;
  keyboard=Keyboard.current;
  listener??=(Il2CppSystem.Action<char>)(Action<char>)(ch=>{
   if((edit=="New"||edit=="Rename")&&!char.IsControl(ch)&&draft.Length<26){draft+=ch;dirty=true;}
  });
  keyboard?.add_onTextInput(listener);
 }
 static void Edit(string mode){
  edit=mode;draft=mode=="Rename"?items[selected].Name:"";status="";
 }
 static void Confirm(){
  var copy=new List<Build>(items);
  string name=draft.Trim();
  if((edit=="New"||edit=="Rename")&&name==""){status="Enter a name";return;}
  switch(edit){
   case "Delete":copy.RemoveAt(selected);break;
   case "New":copy.Insert(0,Build.Capture(lobby,slot,name));break;
   case "Replace":copy[selected]=Build.Capture(lobby,slot,items[selected].Name);break;
   case "Rename":
    var prior=copy[selected].Name;
    copy[selected].Name=name;
    try{Library.Write(copy);}catch{copy[selected].Name=prior;throw;}
    edit="";status="Renamed";return;
  }
  Library.Write(copy);items=copy;
  selected=edit=="New"?0:Math.Max(0,Math.Min(selected,items.Count-1));
  page=selected/5;edit="";status="Saved";
 }
 static void ControllerAccept(){
  dirty=true;
  if(Current.StartsWith("row",StringComparison.Ordinal)){
   selected=int.Parse(Current.Substring(3));
   Begin(items[selected]);
   return;
  }
  buttons[focus].action();
 }
 static void Frame(GameServerLobby g){
  if(root==null||lobby!=g){Close();lobby=g;seat=0;Setup(g);}
  var locals=NetworkSession.Instance.LocalClients;
  int n=locals.Cast<Il2CppSystem.Collections.Generic.ICollection<ClientIdentifier>>().Count;
  if(n!=count){Close();seat=0;count=n;}
  if(n==0||g.IsGameLaunching||g.uiState.isRestoringCheckpoint||g.uiState.gameStarting){
   if(root.activeSelf){Close();root.SetActive(false);}return;
  }
  client=locals[seat];slot=(int)client.PlayerIndex;
  if(slot<0||slot>=g.uiState.connected.Length||!g.uiState.connected[slot]||g.uiState.GetState(slot)==GameServerLobby.eState.READY){
   if(open)Close();
   if(n>1){seat=(seat+1)%n;dirty=true;}
   root.SetActive(false);return;
  }
  root.SetActive(true);
  if(pending!=null){
   if(client.LocalID!=owner){Close();return;}
   if(pending.Current())Advance();
   else if(Time.realtimeSinceStartup>deadline){pending=null;status=waiting+" unavailable. Check build";dirty=true;}
  }
  var k=Keyboard.current;
  if(k!=null&&pending==null){
   if(k.f6Key.wasPressedThisFrame)OpenFrom(k);
   else if(open&&k.escapeKey.wasPressedThisFrame){Sound("back");if(edit=="")Close();else Edit("");dirty=true;}
   else if(edit!=""){
    if(k.backspaceKey.wasPressedThisFrame&&draft.Length>0){draft=draft[..^1];dirty=true;}
    if(k.enterKey.wasPressedThisFrame&&edit!="Delete"){Sound("click");Confirm();dirty=true;}
   }
  }
  if(pending==null){
   var pads=Gamepad.all;
   for(int i=0;i<pads.Count;i++){
    var pad=pads[i];
    if(!pad.enabled)continue;
    var stick=pad.rightStickButton;
    if(!stick.isPressed&&!stick.wasPressedThisFrame){heldSticks.Remove(pad.deviceId);continue;}
    if(!heldSticks.Add(pad.deviceId)||pad.leftStickButton.isPressed)continue;
    log.LogInfo($"R3 detected on {pad.name}, {count} local players");
    if(!open||controller?.Pointer==pad.Pointer)OpenFrom(pad,pad);
    break;
   }
   if(open&&controller!=null&&controller.enabled){
    var pad=controller;
    if(pad.buttonEast.wasPressedThisFrame){Sound("back");if(edit=="")Close();else Edit("");dirty=true;}
    else if(!dirty&&buttons.Count>0){
     Navigate(pad);
     if(pad.buttonSouth.wasPressedThisFrame&&focus>=0){ControllerAccept();return;}
     if(dirty)return;
    }
   }
  }
  if(caret!=null)caret.maxVisibleCharacters=(Time.unscaledTime-blinkStart)%1f<.54f?int.MaxValue:draft.Length;
  if(dirty){Draw();dirty=false;return;}
  if(pending!=null)return;
  if(open&&edit==""&&k!=null){
   if(k.tabKey.wasPressedThisFrame){focus=(focus+1)%buttons.Count;Sound("move");}
   else if(k.upArrowKey.wasPressedThisFrame)Move(-2);
   else if(k.downArrowKey.wasPressedThisFrame)Move(2);
   else if(k.leftArrowKey.wasPressedThisFrame)Move(-1);
   else if(k.rightArrowKey.wasPressedThisFrame)Move(1);
   if(dirty)return;
   if(k.enterKey.wasPressedThisFrame&&focus>=0){dirty=true;buttons[focus].action();return;}
  }
  var m=Mouse.current;
  if(m!=null&&m.delta.ReadValue().sqrMagnitude>0)focus=-1;
  var pos=m==null?new Vector2(-500,-500):m.position.ReadValue();
  float scale=Math.Min(Screen.width/1920f,Screen.height/1080f);
  var point=new Vector2(960+(pos.x-Screen.width*.5f)/scale,540-(pos.y-Screen.height*.5f)/scale);
  if(open&&pointer!=null){
   pointer.gameObject.SetActive(!Cursor.visible&&focus<0);
   pointer.anchoredPosition=new Vector2(point.x-960,540-point.y);
  }

  int hovered=-1,index=-1;
  foreach(var b in buttons){
   index++;
   bool hover=focus<0?b.bounds.Contains(point):buttons[focus].image==b.image;
   if(hover&&focus<0)hovered=index;
   if(b.image.sprite!=null&&focusedBar!=null){
    var sprite=hover?focusedBar:bar;
    if(b.image.sprite!=sprite){
     b.image.sprite=sprite;
     FitBar(b.image,b.bounds,hover);
    }
   }else b.image.color=hover?new Color32(169,66,93,255):b.normal;
   if(b.bounds.Contains(point)&&m!=null&&m.leftButton.wasPressedThisFrame){dirty=true;b.action();break;}
  }
  if(hovered>=0&&hovered!=lastHover&&!dirty&&m!=null&&m.delta.ReadValue().sqrMagnitude>0)Sound("hover");
  lastHover=hovered;
 }
 static TMP_Text sample;
 static RectTransform layer;
 static readonly List<(Rect bounds,Image image,Color normal,Action action)> buttons=new();
 static Color Ink=new Color32(17,18,30,255), Cream=new Color32(244,237,219,255),
 Purple=new Color32(48,34,75,255), Red=new Color32(219,68,96,255), Gold=new Color32(255,207,108,255);
 static RectTransform Node(string name,Transform parent){
  var go=new GameObject(name,new Il2CppSystem.Type[]{Il2CppType.Of<RectTransform>()});
  var rt=go.GetComponent<RectTransform>();
  rt.SetParent(parent,false);
  return rt;
 }
 static RectTransform Place(string name,float x,float y,float w,float h){
  var r=Node(name,layer);
  r.sizeDelta=new Vector2(w,h);
  r.anchoredPosition=new Vector2(x-960,540-y);
  return r;
 }
 static Image Box(float x,float y,float w,float h,Color color,Sprite sprite=null){
  var img=Place("Backing",x,y,w,h).gameObject.AddComponent<Image>();
  img.color=color;
  img.sprite=sprite;
  return img;
 }
 static TMP_Text Label(string text,float x,float y,float w,float h,float size,Color color){
  var t=Place("Label",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
  t.font=sample.font;
  t.raycastTarget=false;
  t.richText=false;
  t.alignment=TextAlignmentOptions.Center;
  t.enableWordWrapping=false;
  t.enableAutoSizing=true;
  t.fontSizeMax=size;t.fontSizeMin=14;
  t.overflowMode=TextOverflowModes.Ellipsis;
  t.color=color;t.text=text;return t;
 }
 // Fight uses the same top edge in both states. Only the hanging chains extend below it.
 static void FitBar(Image image,Rect bounds,bool active){
  float height=Math.Min(bounds.height,Math.Max(44,bounds.width*82/484));
  float extra=active?height*32/82:0;
  var rt=image.rectTransform;
  rt.sizeDelta=new Vector2(bounds.width,height+extra);
  rt.anchoredPosition=new Vector2(bounds.center.x-960,540-bounds.center.y-extra/2);
 }
 static void Button(string title,float x,float y,float w,float h,Action press){
  var col=Ink;
  if(bar!=null)col=Color.white;
  var bg=Box(x,y,w,h,col,bar);
  FitBar(bg,new Rect(x-w/2,y-h/2,w,h),false);
  keys.Add(title.StartsWith("PLAYER ")?"seat":title);
  bool launcher=title.StartsWith("PRESETS ");
  Label(title,launcher?x+12:x,y,launcher?w*.52f:w-18,h,28,Cream);
  buttons.Add((new Rect(x-w/2,y-h/2,w,h),bg,col,()=>{
   if(title=="CANCEL"||title=="CLOSE")Sound("back");
   else if(title!="EQUIP"&&open)Sound("click");
   press();
  }));
 }
 static void Setup(GameServerLobby g){
  sample=g.ui.pages[0].displayName;
  foreach(var a in g.ui.pages[0].GetComponentsInChildren<Image>(true)){
   switch(a.sprite?.name){
    case "CB_Lobby_NamePlate":plate=a.sprite;break;
    case "CB_Lobby_Player_Beast_DescBox":frame=a.sprite;break;
    case "CB_Lobby_ReadySelect_Button_Static":bar=a.sprite;break;
    case "CB_Lobby_ReadySelect_Button_Select":focusedBar=a.sprite;break;
   }
  }
  root=Node("Beast presets",null).gameObject;
  var canvas=root.AddComponent<Canvas>();
  canvas.renderMode=RenderMode.ScreenSpaceOverlay;
  var scaler=root.AddComponent<CanvasScaler>();
  scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
  scaler.referenceResolution=new Vector2(1920,1080);
  scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
  canvas.sortingOrder=23000;
  root.AddComponent<GraphicRaycaster>();
  layer=Node("Panel",root.transform);
  layer.sizeDelta=new Vector2(1920,1080);
  dirty=true;
 }
 static bool focusFirstRow;
 static void ChangePage(int direction){
  page+=direction;
  selected=page*5;
  status="";
  focusFirstRow=true;
  dirty=true;
 }
 static void Draw(){
  for(int i=layer.childCount-1;i>=0;i--)Object.Destroy(layer.GetChild(i).gameObject);
  var previous=focusFirstRow?"row"+selected:Current;
  focusFirstRow=false;
  buttons.Clear();keys.Clear();caret=null;
  focus=controller!=null&&open?0:-1;
  if(!open){Button("PRESETS   F6 / R3",1685,55,368,66,()=>OpenFrom(Mouse.current));return;}
  Box(960,540,6000,6000,new Color(0.04f,.03f,.1f,.68f));
  Box(960,545,1030,770,Color.white,frame);
  // The original Fight artwork shares the frame's near-black fill.
  Box(960,550,948,678,Color.white,Backdrop()).raycastTarget=false;
  Box(960,196,460,104,Color.white,plate);
  Label("BUILD PRESETS",960,195,385,70,42,Cream);
  pointer=Box(-100,-100,15,15,Gold).rectTransform;
  pointer.localEulerAngles=new Vector3(0,0,45);
  pointer.GetComponent<Image>().raycastTarget=false;
  Label(status,960,866,800,44,26,Gold);
  if(edit!=""){
   Label(edit=="New"?"Save current build":edit+" preset?",960,387,760,80,42,Cream);
   if(edit=="New"||edit=="Rename"){
    Box(960,490,640,86,Ink);
    caret=Label(draft+"|",960,490,600,70,36,Gold);
    blinkStart=Time.unscaledTime;
   }else{
    Label(items[selected].Name,960,490,730,70,38,Gold);
   }
   Button("CANCEL",790,650,270,72,()=>Edit(""));
   Button(edit=="Delete"?"DELETE":"SAVE",1130,650,270,72,Confirm);
   if(edit=="Delete")focus=controller!=null?0:-1;
   else if(keys.Contains(previous))focus=keys.IndexOf(previous);
   pointer.SetAsLastSibling();return;
  }
  if(count>1)Button("PLAYER "+(slot+1)+"  >",663,293,315,62,()=>{SelectSeat(seat+1,count);status="";});
  else Label("PLAYER "+(slot+1),676,293,300,60,26,Gold);
  Button("+ NEW PRESET",1190,293,360,66,()=>Edit("New"));
  if(items.Count==0){
   Label("Save your current build to use it again.",960,522,810,84,34,Cream);
  }else{
   for(int j=0;j<5&&page*5+j<items.Count;j++){
    int idx=page*5+j;
    float y=384+70*j;
    bool pick=idx==selected;
    var color=pick?Purple:Ink;
    var bg=Box(738,y,397,62,color);
    if(pick)Box(542,y,6,62,Red);
    Label(items[idx].Name,738,y,363,55,30,pick?Gold:Cream);
    keys.Add("row"+idx);
    buttons.Add((new Rect(540,y-31,397,62),bg,color,()=>{Sound("click");selected=idx;status="";}));
   }
   var b=items[selected];
   var beastName=Local(StringManager.GetBeastSkillName(b.Beast,b.Variant),Words(b.Beast.ToString()));
   Label(((b.WantsBetterEagle?"Better ":"")+beastName).ToUpperInvariant(),1174,378,420,60,40,Gold);
   Label(Local(StringManager.GetCosmeticName(b.Outfit),Words(b.Outfit.ToString().Replace("Cosmetic_",""))),1174,427,410,44,29,Cream);
   Label((b.Gender==0?"Male":"Female")+"    /    "+Colour(b.Colour),1174,465,380,38,23,Cream);
   Label("TATTOOS",1174,506,380,40,24,Gold);
   for(int j=0;j<b.Slots.Length;j++){
    var tattoo=b.Slots[j];float y=549+j*45;
    Box(1025,y,39,39,Purple);
    if(tattoo!=TattooType.None&&PlayerTattoos.Library.TattooDict.ContainsKey(tattoo))
     Box(1025,y,37,37,Cream,PlayerTattoos.Library.TattooDict[tattoo].Sprite);
    Label(tattoo==TattooType.None?"Empty":Local(StringManager.GetTattooName(tattoo),Words(tattoo.ToString())),1213,y,303,41,22,Cream).alignment=TextAlignmentOptions.Left;
   }
   Button("EQUIP",1174,704,350,72,()=>Begin(b));
   if(page>0)Button("<",600,733,96,53,()=>ChangePage(-1));
   Label((page+1)+" / "+((items.Count+4)/5),738,733,130,48,24,Cream);
   if((page+1)*5<items.Count)Button(">",876,733,96,53,()=>ChangePage(1));
   Button("RENAME",641,800,205,59,()=>Edit("Rename"));
   Button("REPLACE",852,800,205,59,()=>Edit("Replace"));
   Button("DELETE",1063,800,205,59,()=>Edit("Delete"));
  }
  Button("CLOSE",1274,800,205,59,Toggle);
  if(keys.Contains(previous))focus=keys.IndexOf(previous);
  pointer.SetAsLastSibling();
 }
}
