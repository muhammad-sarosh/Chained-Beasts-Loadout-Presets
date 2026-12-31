using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using BepInEx;

namespace BeastPresets;
public sealed class Build {
 public string Name {get;set;}
 public BeastType Beast {get;set;}
 public bool IsBetterEagle {get;set;}
 [JsonIgnore] public bool WantsBetterEagle=>Beast==BeastType.Eagle&&EagleRoster.Resolve(IsBetterEagle);
 public int Variant {get;set;}
 public int Gender {get;set;}
 public int Colour {get;set;}
 public CosmeticType Outfit {get;set;}
 public TattooType[] Slots {get;set;}
 public static Build Capture(GameServerLobby g,int i,string name){
  var s=g.uiState;
  return new Build{Name=name, Beast=(BeastType)s.beastIndex[i],
   IsBetterEagle=(BeastType)s.beastIndex[i]==BeastType.Eagle&&EagleRoster.Selected(i),
   Variant=s.beastVariantIndex[i],Gender=s.genderIndex[i],Colour=s.colorIndex[i],
   Outfit=(CosmeticType)s.cosmeticIndex[i],
   Slots=Enumerable.Range(0,s.equippedTattoos.Length/s.connected.Length).Select(j=>s.GetEquippedTattoo(i,j)).ToArray()};
 }
 public bool Matches(Build b)=>Beast==b.Beast&&WantsBetterEagle==b.WantsBetterEagle&&Variant==b.Variant&&Gender==b.Gender&&Colour==b.Colour&&Outfit==b.Outfit&&Slots.SequenceEqual(b.Slots);
}
static class Library {
 static readonly JsonSerializerOptions options=new(){WriteIndented=true,Converters={new JsonStringEnumConverter()}};
#if TEST
 static string FileName=>Path.Combine(Paths.ConfigPath,"presets.test.json");
#else
 static string FileName=>Path.Combine(Paths.ConfigPath,"chainedbeasts.presets.v1.json");
#endif
 public static List<Build> Read(){
  var items=File.Exists(FileName)?JsonSerializer.Deserialize<List<Build>>(File.ReadAllText(FileName),options):new();
  if(items==null||items.Any(x=>string.IsNullOrWhiteSpace(x?.Name)||x.Slots==null))throw new InvalidDataException("Invalid preset library");
  return items;
 }
 public static void Write(List<Build> items){
  var path=FileName;
  File.WriteAllText(path+".tmp",JsonSerializer.Serialize(items,options));
  if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
  else File.Move(path+".tmp",path);
 }
}
