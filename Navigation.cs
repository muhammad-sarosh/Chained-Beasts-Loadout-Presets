using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BeastPresets;
public sealed partial class Plugin {
 static readonly List<string> keys=new();
 static int heldDirection;
 static float repeatAt;
 static string Current=>focus>=0&&focus<keys.Count?keys[focus]:"";
 static void Move(int d){
  if(keys.Count==0)return;
  var from=Current;
  int row=keys.IndexOf("row"+selected);
  string chosen=row<0?"CLOSE":keys[row];
  string first=items.Count==0?"CLOSE":"RENAME";
  string top=keys.Contains("seat")?"seat":"+ NEW PRESET";
  string next=from;
  bool right=d==1,left=d==-1,up=d==-2,down=d==2;
  if(from=="")next=keys[0];
  else if(edit!="")next=keys[right||down?1:0];
  else if(from.StartsWith("row")){
   int idx=int.Parse(from.Substring(3));
   if(right)next="EQUIP";
   if(up)next=keys.Contains("row"+(idx-1))?"row"+(idx-1):top;
   if(down)next=keys.Contains("row"+(idx+1))?"row"+(idx+1):keys.Contains(">")?">":keys.Contains("<")?"<":first;
  }else if(from=="seat"||from=="+ NEW PRESET"){
   if(left)next=top;
   if(right)next="+ NEW PRESET";
   if(down)next=chosen;
  }else if(from=="EQUIP"){
   if(left)next=chosen;
   if(up)next="+ NEW PRESET";
   if(down)next="CLOSE";
  }else if(from=="<"||from==">"){
   if(up)next=chosen;
   if(down)next=first;
   if(left&&keys.Contains("<"))next="<";
   if(right)next=from=="<"&&keys.Contains(">")?">":"EQUIP";
  }else{
   if(up)next=items.Count==0?"+ NEW PRESET":"EQUIP";
   if(left&&from!=first)next=keys[focus-1];
   if(right&&from!="CLOSE")next=keys[focus+1];
  }
  if(next==from||!keys.Contains(next))return;
  focus=keys.IndexOf(next);
  if(next.StartsWith("row")){
   selected=int.Parse(next.Substring(3));status="";dirty=true;
  }
  Sound("move");
 }
 static void Navigate(Gamepad pad){
  var v=pad.leftStick.ReadValue();
  var cross=pad.dpad.ReadValue();
  if(cross.sqrMagnitude>.1f)v=cross;
  int dir=Math.Max(Math.Abs(v.x),Math.Abs(v.y))<(heldDirection==0?.55f:.38f)?0:
   Math.Abs(v.x)>Math.Abs(v.y)?(v.x>0?1:-1):(v.y>0?-2:2);
  if(dir==0){heldDirection=0;return;}
  if(dir==heldDirection&&Time.unscaledTime<repeatAt)return;
  repeatAt=Time.unscaledTime+(dir==heldDirection?.145f:.38f);
  heldDirection=dir;
  Move(dir);
 }
}
