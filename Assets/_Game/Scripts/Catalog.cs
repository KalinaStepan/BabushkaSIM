using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
namespace Bablo {
public sealed class Weapon {
 public readonly string name;
 public readonly int damage,reach,wear,price,arc;
 public readonly float delay,push;
 public Weapon(string n,int d,int r,int life,int cost,int angle,float period,float force){
  name=n; damage=d; reach=r; wear=life; price=cost; arc=angle; delay=period; push=force;
 }
}
public static class Book {
 public static readonly Weapon[] W={
  new Weapon("Fists",10,43,0,0,105,.34f,7),
  new Weapon("Pliers",13,45,46,33,96,.24f,6), new Weapon("Frying pan",26,58,39,65,136,.52f,29),
  new Weapon("Rolling pin",18,51,84,42,115,.39f,13), new Weapon("Baguette",24,65,14,18,115,.36f,14),
  new Weapon("Carp",21,46,34,32,158,.38f,12), new Weapon("Plunger",16,62,47,38,172,.41f,17),
  new Weapon("Umbrella",23,81,39,58,80,.42f,14), new Weapon("Broom",19,76,45,61,163,.52f,16),
  new Weapon("Handbag",18,54,51,40,130,.33f,13), new Weapon("Slipper",12,49,60,30,125,.21f,6)};
 public static string[] Gem={"Ruby ring","Amber","Bracelet","Earrings","Cursed chain"};
 public static string[] Perk={"+18% damage","+25 stamina","+20% speed (ATK)","+20% luck","+40% DMG / -25 HP"};
 public static int[] Cost={90,70,95,80,120};
 public static string[] Relic={"Old coupon","Porcelain cat","Matryoshka","Alarm clock","Enamel mug","Fridge magnet","Pioneer pin","Postcard","Mixtape","Fake medal"};
 public static string[] Branch={"Combat","Health","Stamina","Scavenging","Streetwise"};
 public static string[] Skill={"Power","Tempo","Crit","Heavy hand","Toughness","Armor","First aid","Second wind","Capacity","Recharge","Footwork","Recovery","Steel","Mechanic","Luck","Cashback","Loose change","Haggler","Sprint","Insurance"};
 public static int[] Costs={1,2,3,5,1,2,3,8,1,2,3,5,1,2,3,5,1,3,2,8};
 public static string[] Effect={"+15% damage","+16% attack speed","20% chance of double damage","+50% heavy damage","+25 max HP","Take 18% less damage","+30% healing","Revive once per trip with 35 HP","+25 stamina","+50% stamina regen","Dodge costs 7 less","Recover stamina 0.35s sooner","30% chance to save durability","40% chance to keep a repair kit","+17% rare loot chance","+5 Bablo per full checkout","+30% currency from loot","Shop items cost 20% less","+16% walking speed","Lose 25% of cash on death"};
 public static string[] Dept={"Produce","Bakery","Dairy","Housewares","Seafood","Discounts","Warehouse","Electronics"};
 public static string[] Names={"Babushka","Gopnik","Shopper","Pensioner","Grandpa","Clerk","Guard","Security","Moderator"};
 public static int[] Max={100,80,32,28,40,44,55,160,285};
 public static string[] Goods={"Pierogi","Medkit","Canned goods","Gold watch","Protein","Sneakers","Vitamins"};
 public static string Name(int id)=> id<=10? W[id].name : id<21?Relic[id-11]:Goods[id-21];
 public static string[] Tasks={"Drop 5 shoppers","Leave through an exit","Find 3 keepsakes","Beat Security","Beat Moderator"};
 public static string[] Secrets={"Black Friday","Travelling light","Last one standing"};
}
[Serializable] public class Item {
 public int id,hp;
 public Item(){}
 public Item(int i){id=i;hp=i<=10?Book.W[i].wear:0;}
 public string Label=>Book.Name(id)+(id>0&&id<=10?" "+hp:"");
}
[Serializable] public class Profile {
 public int version=1,slot,cash=65,level=1,xp,sp,hero,kits=1,kills,escapes,trips,security,mods,sales,best,spent;
 public bool gopnik,seen;
 public List<int> gems=new List<int>(), worn=new List<int>(), relics=new List<int>(), known=new List<int>(), skills=new List<int>(), awards=new List<int>(),quests=new List<int>();
 public List<Item> locker=new List<Item>();
 public Item hand=new Item(0);
 // A checkpoint is the profile plus this sealed parcel. The live bag stays in memory.
 public string trip="";
 public List<Item> parcel=new List<Item>();
 public int Need=>32+(level-1)*7;
 public bool Has(int skill)=>skills.Contains(skill);
 public bool Gem(int gem)=>worn.Contains(gem);
 public int MaxHp=>Book.Max[hero]+(Has(4)?25:0)-(Gem(4)?25:0);
 public int MaxSt=>100+(Has(8)?25:0)+(Gem(1)?25:0);
 public int Speed=>(int)((hero==0?268:308)*(Has(18)?1.16f:1));
 public float Power=>1+(Has(0)?.15f:0)+(Gem(0)?.18f:0)+(Gem(4)?.40f:0);
 public float Haste=>1+(Has(1)?.16f:0)+(Gem(2)?.2f:0);
 public int Dodge=>(hero==1?18:25)-(Has(10)?7:0);
 public int Price(int cost)=>Has(17)?cost*4/5:cost;
 public int Count(int i)=>new[]{kills,escapes,relics.Count,security,mods}[i];
 public int Target(int i)=>new[]{5,1,3,1,1}[i];
 public void Earn(int amount){
  xp+=amount;
  while(level<500 && xp>=Need){xp-=Need;level++;sp++;}
  if(level==500)xp=0;
 }
 public bool Allowed(int n)=>!Has(n)&&(n%4==0||Has(n-1)) && sp>=Book.Costs[n] && spent+Book.Costs[n]<=42;
 public bool Learn(int n){if(!Allowed(n))return false;sp-=Book.Costs[n];spent+=Book.Costs[n];skills.Add(n);return true;}
 public bool Buy(int index){
  if(index<0||index>=17)return false;
  if(index<10&&!known.Contains(index+1)||index>=10&&index<15&&gems.Contains(index-10)||index==16&&gopnik)return false;
  int cost=Price(index<10?Book.W[index+1].price:index<15?Book.Cost[index-10]:index==15?16:200);
  if(cash<cost)return false;
  cash-=cost;
  if(index<10) locker.Add(new Item(index+1));
  else if(index<15){gems.Add(index-10);if(worn.Count<2)worn.Add(index-10);}
  else if(index==15) kits++;else gopnik=true;
  return true;
 }
 public void Deposit(IEnumerable<Item> items){
  foreach(Item a in items) {
   if(a.id<=10){locker.Add(a);Discover(a.id);}
   else if(a.id<=20&&!relics.Contains(a.id))relics.Add(a.id);
   else cash+=Value(a.id);
  }
 }
 public void Discover(int id){if(id>0&&!known.Contains(id))known.Add(id);}
 public static int Value(int id)=>id==24?24:id==23?9:id<=20?14:4;
 public bool Valid(int s){
  return version==1 && slot==s && level>=1 && level<=500 && cash>=0 && hero>=0 && hero<=1 && hand!=null && hand.id>=0 && hand.id<=10
   && parcel!=null && locker!=null && locker.All(a=>a!=null&&a.id>0&&a.id<=10&&a.hp>0)
   && parcel.All(a=>a!=null&&a.id>0&&a.id<=24) && worn!=null && worn.Count<=2 && worn.All(a=>a>=0&&a<5)
   && gems!=null && relics!=null && known!=null && skills!=null && quests!=null && awards!=null && trip!=null;
 }
}
[Serializable] public class Options{public int volume=5,shake=2,res=1,last=1;public bool full=false,numbers=true,noBlood=false,lowFx=false;}
public class Saves {
 readonly string root;
 public string error="";
 readonly string[] memory=new string[6];
 public bool Guest=>string.IsNullOrEmpty(root);
 public Saves(string path){root=path??"";}
 public string FileAt(int slot)=>Path.Combine(root,slot==0?"settings.json":"slot-"+slot+".json");
 static string Pack<T>(T obj){
#if UNITY_5_3_OR_NEWER
  return UnityEngine.JsonUtility.ToJson(obj,true);
#else
  return new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(obj);
#endif
 }
 static T Read<T>(string text){
#if UNITY_5_3_OR_NEWER
  return UnityEngine.JsonUtility.FromJson<T>(text);
#else
  return new System.Web.Script.Serialization.JavaScriptSerializer().Deserialize<T>(text);
#endif
 }
 // A restricted Windows player can create and read files yet fail to rename them.
 // Keep a verified previous revision until the new bytes are safely on disk.
 static void CheckedWrite(string path,string content){
  File.WriteAllText(path,content);
  if(File.ReadAllText(path)!=content)throw new IOException("Incomplete save");
 }
 static void Commit<T>(string file,string temp,int slot){
  try{
   if(File.Exists(file))File.Replace(temp,file,file+".bak");else File.Move(temp,file);
   return;
  }catch(Exception e)when(e is UnauthorizedAccessException||e is IOException||e is NotSupportedException){
   if(!File.Exists(temp))throw;
  }
  string next=File.ReadAllText(temp);
  if(File.Exists(file)){
   string old=File.ReadAllText(file);
   bool valid=false;
   try{var prior=Read<T>(old);valid=prior!=null&&(!(prior is Profile p)||p.Valid(slot));}catch{}
   if(valid)CheckedWrite(file+".bak",old);
  }
  CheckedWrite(file,next);
  try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 public bool Put<T>(int slot,T value){
  try{
   if(Guest){memory[slot]=Pack(value);error="";return true;}
   if(!Directory.Exists(root))Directory.CreateDirectory(root);
   string file=FileAt(slot),temp=file+".new";
   File.WriteAllText(temp,Pack(value));
   T verify=Read<T>(File.ReadAllText(temp));
   if(verify==null||verify is Profile p&&!p.Valid(slot))throw new IOException();
   Commit<T>(file,temp,slot);
   error="";return true;
  }catch(Exception e){error=e.GetType().Name;return false;}
 }
 public Options Settings(){
  if(Guest)return memory[0]==null?new Options():Read<Options>(memory[0]);
  try{var o=Read<Options>(File.ReadAllText(FileAt(0)));if(o!=null&&o.last>=1&&o.last<=5&&o.res>=0&&o.res<4)return o;}catch{}
  return new Options();
 }
 public Profile Load(int slot,out string note){
  string file=FileAt(slot);note="";
  if(Guest)return memory[slot]==null?null:Read<Profile>(memory[slot]);
  foreach(string path in new[]{file,file+".bak"}){
   if(!File.Exists(path))continue;
   try{
    string raw=File.ReadAllText(path);
    var profile=Read<Profile>(raw);
    if(profile!=null && profile.Valid(slot) && raw.Contains("\"version\"")){
     if(path!=file)note="Backup restored";
     return profile;
    }
   }catch{}
   note="Unreadable save";
  }
  return null;
 }
 public bool Save(Profile p)=>Put(p.slot,p);
}
}
