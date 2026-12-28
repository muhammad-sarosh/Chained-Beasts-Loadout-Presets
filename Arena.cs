using System;
using UnityEngine;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
namespace BeastPresets;

public sealed partial class Plugin {
 static Sprite arena;
 static Sprite Backdrop(){
  if(arena!=null)return arena;
  const int w=948,h=678;
  var pixels=new Color32[w*h];
  var rng=new System.Random(591);
  // Paint once in panel coordinates, then let Unity batch the background as one sprite.
  void Dot(int x,int y,int r,int g,int b){
   if(x<0||y<0||x>=w||y>=h)return;
   pixels[(h-1-y)*w+x]=new Color32((byte)r,(byte)g,(byte)b,255);
  }
  for(int y=0;y<h;y++)for(int x=0;x<w;x++){
   double t=y/445.0,dx=x-235,dy=y-392;
   double halo=Math.Max(0,1-Math.Sqrt(dx*dx+dy*dy)/375);
   double r=39+27*t+52*halo*halo,g=35+10*t+13*halo,b=61+18*t;
   // Long wind-swept clouds and the last light above the terraces.
   double air=y+.13*x+4*Math.Sin(x*.025)+2*Math.Sin(x*.07);
   double cloud=Math.Sin(air*.045)+.45*Math.Sin(air*.19)+.4*Math.Sin(x*.022);
   if(cloud>.67){r-=8;g-=6;b-=8;}
   if(dx*dx+dy*dy<60*60){r=151;g=94;b=88;}
   if(cloud>1.25||Math.Abs(air-405)<3){r*=.82;g*=.84;b*=.92;}
   double slope=390+.10*x+24*Math.Sin(x*.018)+9*Math.Sin(x*.061)+3*Math.Cos(x*.2);
   if(y>slope){r=69;g=48;b=76;}
   // Curved upper rim and two tiers of vaulted openings.
   double u=(x-474)/474.0;
   double v=y+175*u*u+1.4*Math.Sin(.18*x)+.7*Math.Cos(.4*x);
   double q=474+474*(u-.13*u*u*u);
   if(v>426){
    double a=v-426;
    int tier=a<63?0:1;
    double z=tier==0?a:a-63;
    double pitch=tier==0?42:73;
    double col=Math.Abs((q+10)%pitch-pitch*.5);
    double radius=pitch*.315;
    double arch=radius*radius-(z-radius-13)*(z-radius-13)-col*col;
    bool gap=col<radius&&(arch>0||z>radius+13)&&z<pitch*1.41;
    r=45;g=35;b=57;
    if(gap){r=25;g=23;b=39;}
    else if(z<3||z>10&&z<13||z>radius+10&&z<radius+13){r=86;g=53;b=70;}
    else if(z<10||z>pitch*1.41){r=33;g=27;b=48;}
    else if(col>pitch*.42){r=57;g=42;b=69;}
    if(a>175){r=31;g=26;b=44;}
   }
   if(v>420&&v<=426){r=108;g=62;b=73;}
   double shade=1-.22*Math.Pow(Math.Abs(u),3)-.15*Math.Max(0,(y-510)/168.0);
   if(x>430)shade*=1-.19*Math.Min(1,(x-430)/115.0);
   Dot(x,y,(int)(r*shade),(int)(g*shade),(int)(b*shade));
  }
  // Ragged standards on the skyline.
  foreach(int x in new[]{31,103,386,559,776,892}){
   double u=(x-474)/474.0;
   int foot=(int)(425-175*u*u),top=foot-rng.Next(66,116);
   for(int y=top-11;y<foot;y++)for(int k=0;k<3;k++)Dot(x+k,y,33,25,46);
   for(int k=0;k<44;k++){
    int crest=top+(int)(4*Math.Sin(k*.12)-.2*k);
    for(int j=0;j<28-k/5-rng.Next(3);j++)
     if(k<32||j<7||j>17)Dot(x+k,crest+j,72,32,54);
   }
  }
  // Foreground chains enter from the corners.
  for(int side=0;side<2;side++)for(int link=0;link<13;link++){
   int cx=side==0?link*13:w-link*13,cy=189-link*17;
   for(int i=-18;i<=18;i++)for(int j=-18;j<=18;j++){
    double along=(side==0?i:-i)*.607-j*.795;
    double across=(side==0?i:-i)*.795+j*.607;
    double d=Math.Pow(Math.Max(0,Math.Abs(along)-8),2)+across*across;
    if(d<68&&(d>16||link%2==1&&Math.Abs(across)<2))
     Dot(cx+i,cy+j,25,22,41);
   }
  }
  for(int i=0;i<95;i++){
   int x=rng.Next(w),y=rng.Next(430,670);
   Dot(x,y,137,71,66);Dot(x,y-1,97,52,64);
  }
  for(int i=0;i<pixels.Length;i++){
   var c=pixels[i];int n=rng.Next(-3,4);
   pixels[i]=new Color32((byte)(c.r+n),(byte)(c.g+n),(byte)(c.b+n),255);
  }
  var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
  tex.SetPixels32(new Il2CppStructArray<Color32>(pixels));
  tex.Apply(false,true);
  arena=Sprite.Create(tex,new Rect(0,0,w,h),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect);
  return arena;
 }
}
