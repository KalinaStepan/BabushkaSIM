using System;
using System.Collections.Generic;
using System.Linq;
namespace Bablo {
public enum View {Title,Slots,Intro,Home,Run,Report}
public enum Panel {None,Setup,Mirror,Skills,Pantry,Locker,Showcase,Shop,Tasks,Pause,Settings,Bag,Leave,Abandon,Guide}
public struct InputFrame {
 public V move,mouse;
 public bool map,lmb,rmb,click,dodge,e,tab,esc,enter,repair,heal,quick,quests,fullscreen;
 public int scroll;
}
public class Fx {
 public V pos,vel; public float ttl; public int color; public string label;
}
public partial class Game {
 public Saves files;
 public Profile p=new Profile();
 public Options opt;
 public View view;
 public Panel panel;
 Panel back;
 public InputFrame key;
 public Random rng=new Random();
 public Room room;
 public readonly Room[] branches=new Room[4];

 int lastSeed;
 public int FreshSeed(){
  int n;
  do n=BitConverter.ToInt32(Guid.NewGuid().ToByteArray(),0)&int.MaxValue;while(n==lastSeed);
  return lastSeed=n;
 }
 public float elapsed,clock,hp,st,stDelay,dodge,invul,shake,freeze,walk,rest,hit,cd,wind,slash,noticeTTL,sale,nextSale,combat;
 public V player,aim,direction,dash;
 public int seed,xpGain,openingCash,oldRelics,oldKnown,slain,secured,salvaged,lost,penalty,points,boots,protein;
 bool quitAfter;
 public bool heavy,walking,second,quit,resize,exiting;
 public string notice="",result="",loss="",resultDetail="";
 public List<Item> bag=new List<Item>();
 public List<Fx> fx=new List<Fx>();
 public Action<int> Sound;
 public int music=>view!=View.Run?0:room.npcs.Any(a=>a.type>=7&&a.hp>0)?3:elapsed>=480||sale>0?2:combat>0?1:0;
 public bool Live=>panel==Panel.None||panel==Panel.Bag;
 public void Sfx(int id){Sound?.Invoke(id);}
 public Game(string root){files=new Saves(root);opt=files.Settings();CacheSlots();}
 Profile[] slots=new Profile[5];string[] notes=new string[5];
 public void CacheSlots(){for(int i=0;i<5;i++)slots[i]=files.Load(i+1,out notes[i]);}
 public void Tell(string s){notice=s;noticeTTL=1.65f;}
 public void Pop(V at,string text,int color){fx.Add(new Fx{pos=at,vel=new V(0,-39),label=text,color=color,ttl=.65f});}
 void Burst(V at,int color){
  for(int k=0;k<8;k++)fx.Add(new Fx{pos=at,vel=V.Polar(k*.785f)*rng.Next(30,98),color=color,ttl=.19f});
 }
 public void Open(Panel v){panel=v;quitAfter=false;page=0;selected=-1;shop=0;key.click=false;}
 public void FocusLost(){if((view==View.Run||view==View.Home)&&Live)Open(Panel.Pause);}
 public bool Save(){if(files.Save(p))return true;Tell("Save failed / "+files.error);return false;}
 public void Pick(int slot){
  Profile profile=files.Load(slot,out string message);
  if(profile==null&&message!=""){Tell("Save damaged. Try another slot.");return;}
  p=profile??new Profile{slot=slot};
  if(!string.IsNullOrEmpty(p.trip)){p.Deposit(p.parcel);p.parcel.Clear();p.trip="";message="Saved bag recovered";}
  opt.last=slot;files.Put(0,opt);Home();
  if(message!="")Tell(message);
  if(!p.seen)view=View.Intro;
 }
 public void Home(){
  view=View.Home;Open(Panel.None);player=new V(320,214);hp=p.MaxHp;st=p.MaxSt;
  walking=false;hit=dodge=shake=wind=slash=invul=0;passage=null;aim=new V(1,0);fx.Clear();room=null;Array.Clear(branches,0,4);noticeTTL=0;Save();
 }
 public void StartRun(int runSeed){
  seed=runSeed;p.trip=Guid.NewGuid().ToString("N");p.trips++;p.parcel.Clear();
  if(!Save()){p.trip="";p.trips--;return;}
  view=View.Run;Open(Panel.None);bag.Clear();fx.Clear();room=null;
  openingCash=p.cash;oldKnown=p.known.Count;oldRelics=p.relics.Count;
  points=p.level;hp=p.MaxHp;st=p.MaxSt;slain=xpGain=secured=salvaged=lost=penalty=boots=protein=0;
  elapsed=stDelay=dodge=invul=shake=freeze=rest=hit=cd=wind=slash=sale=combat=noticeTTL=0;
  second=exiting=false;nextSale=13+rng.Next(12);loss="";
  passage=null;origin=new V();ResetShow();
  EnterRoom(new Room(seed,1,0),-1);
 }
 void EnterRoom(Room next,int side){
  passage=null;
  if(room!=null&&room.surface!=null)decks.Push(room.surface);
  foreach(var candidate in branches)if(candidate!=null&&candidate!=next&&candidate.surface!=null)decks.Push(candidate.surface);
  room=next;
  while(room.npcs.Count(m=>m.type<7)<room.Population(elapsed))room.AddShopper(elapsed);
  Array.Clear(branches,0,4);
  foreach(var b in room.doors)branches[b.id]=room.Follow(seed,b,elapsed);
  if(side<0){player=Room.Cell(room.entry);invul=.53f;walking=false;}
  else invul=Math.Max(invul,.32f);
  shake=freeze=0;fx.Clear();ClearRoomFx();
  p.best=Math.Max(p.best,room.number);
  if(room.boss!=0)Tell(Book.Names[room.boss]+" / "+(room.boss==8?"Defeat to advance":"Mini boss"));
  else if(room.number==1)Tell("E  Grab weapon    Q  Equip");
  else Tell(Room.Plans[room.plan]+" / "+Room.Routes[room.route]);
  Sfx(4);
 }
 public bool Secure(Prop safe){
  if(view!=View.Run||safe==null||safe.kind!=Kind.Safe||safe.done||!room.props.Contains(safe)||(player-safe.pos).Len>46)return false;
  if(bag.Count==0){Tell("Bag empty / equipped gear stays out");return false;}
  int bonus=p.Has(15)?5:0;
  p.parcel.AddRange(bag);p.cash+=bonus;
  if(!Save()){p.cash-=bonus;p.parcel.RemoveRange(p.parcel.Count-bag.Count,bag.Count);return false;}
  safe.done=true;Reward(safe.pos,Mint);Tell(bag.Count+" items safe at home");bag.Clear();Sfx(5);return true;
 }
 public void End(int reason){
  if(view!=View.Run||exiting)return;
  exiting=true;
  secured=p.parcel.Count;salvaged=reason==0?bag.Count:0;lost=reason>0?bag.Count:0;
  result=reason==0?"Checked out":reason==1?"Knocked out":"Left early";
  if(reason==1){
   penalty=p.cash/(p.Has(19)?4:2);p.cash-=penalty;
   if(p.hand.id!=0)loss=p.hand.Label;
   p.hand=new Item(0);
   if(p.worn.Count>0){
    int g=p.worn[rng.Next(p.worn.Count)];p.worn.Remove(g);p.gems.Remove(g);
    loss+=(loss==""?"":" + ")+Book.Gem[g];
   }
  }
  if(reason==0){
   if(p.hand.id==0&&slain==0)Award(1);
   if(elapsed>=600)Award(2);
   p.escapes++;p.Discover(p.hand.id);p.Deposit(bag);
  }
  p.Deposit(p.parcel);p.parcel.Clear();bag.Clear();p.trip="";
  resultDetail=(p.known.Count-oldKnown)+" new weapons   /   "+(p.relics.Count-oldRelics)+" new keepsakes";
  view=View.Report;Open(Panel.None);noticeTTL=0;Save();Sfx(reason==1?7:5);
 }
 public void Close(){if(view==View.Run)End(2);else if(view==View.Home||view==View.Report)Save();}
 public void Award(int i){if(!p.awards.Contains(i)){p.awards.Add(i);Tell("Secret / "+Book.Secrets[i]);Sfx(5);}}
 public void Equip(int i){
  var src=view==View.Run?bag:p.locker;
  if(i>=src.Count||i>=0&&src[i].id>10)return;
  Item old=p.hand;p.hand=i<0?new Item(0):src[i];
  if(i>=0)src.RemoveAt(i);
  if(old.id>0)src.Add(old);
  Tell("Equipped / "+p.hand.Label);Sfx(1);
 }
 public void Repair(){
  if(p.hand.id==0||p.hand.hp>=Book.W[p.hand.id].wear){Tell("Equip a damaged weapon first");return;}
  if(p.kits<1){Tell("Buy repair kits at the PC");return;}
  if(!p.Has(13)||rng.Next(100)>=40)p.kits--;
  p.hand.hp=Book.W[p.hand.id].wear;Sfx(5);Tell("Repaired / "+p.hand.Label);
 }
 public void Heal(int i){
  if(i<0){Tell("No food or medkit");return;}
  if(hp>=p.MaxHp){Tell("Already at full health");return;}
  float before=hp;
  hp=Math.Min(p.MaxHp,hp+(bag[i].id==21?23:50)*(p.hero==0?1.25f:1)*(p.Has(6)?1.3f:1));
  bag.RemoveAt(i);Pop(player-new V(0,49),"+"+(int)(hp-before),Mint);Sfx(1);
 }
 public void Money(int a){if(p.Has(16))a=(int)Math.Ceiling(1.3*a);p.cash+=a;CoinRush(player,a);Sfx(1);}
 public void Collect(int id){
  if(id==25)protein++;else if(id==26)boots++;
  else if(id==27){hp=Math.Min(hp+12,p.MaxHp);st=p.MaxSt;}
  else bag.Add(new Item(id));
  Reward(player,Yellow);Tell(Book.Name(id)+(id==25?" / +10% damage":id==26?" / +6% speed":id==27?" / Refreshed":id<=10?" / Q to equip":" / In bag"));Sfx(1);
 }
 int Loot(bool fancy){
  Random r=room.loot;int roll=r.Next(100)-(p.Gem(3)?20:0)-(p.Has(14)?17:0)-(fancy?14:0);
  return roll<9?r.Next(11,21):roll<36?r.Next(1,11):roll<59?r.Next(21,23):roll<78?r.Next(25,28):r.Next(23,25);
 }
 public Prop Nearby(){
  if(passage!=null)return null;
  Prop chosen=null;float best=46;
  foreach(Prop b in room.props){
   if(b.done||b.kind==Kind.Box||b.kind==Kind.Wall||b.kind==Kind.Next)continue;
   V d=player-b.pos;d.x=Math.Max(0,Math.Abs(d.x)-(b.cells-1)*15.5f);
   float dist=d.Len+(b.kind==Kind.Rack?5:0);
   if(dist<best){best=dist;chosen=b;}
  }
  return chosen;
 }
 public void Interact(){
  var b=Nearby();if(b==null)return;
  switch(b.kind){
   case Kind.Next:return;
   case Kind.Exit:Open(Panel.Leave);return;
   case Kind.Safe:Secure(b);return;
   case Kind.Till:Money(room.loot.Next(8,21));break;
   case Kind.Coin:Money(4);break;
   case Kind.Pickup:Collect(b.id);break;
   case Kind.Chest:Collect(Loot(true));Collect(room.loot.Next(1,11));break;
   default:Collect(Loot(false));break;
  }
  b.done=true;
 }
 public void Step(float dt,InputFrame input){
  key=input;clock+=dt;noticeTTL-=dt;
  if(key.fullscreen){opt.full=!opt.full;resize=true;files.Put(0,opt);}
  if(key.esc){
   if(panel==Panel.Settings||panel==Panel.Guide){Open(back);files.Put(0,opt);}
   else if(panel==Panel.Abandon)Open(Panel.Pause);
   else if(panel!=Panel.None)Open(Panel.None);
   else if(view==View.Slots)view=View.Title;
   else if(view==View.Home||view==View.Run)Open(Panel.Pause);
   else if(view==View.Intro){p.seen=true;Home();}
   else if(view==View.Report)Home();
   key.click=false;return;
  }
  if(view==View.Home&&panel==Panel.None)HubStep(Math.Min(.05f,dt));
  if(view!=View.Run||!Live)return;
  if(key.tab)Open(panel==Panel.Bag?Panel.None:Panel.Bag);
  if(key.map&&panel==Panel.None)return;
  elapsed+=dt;sale-=dt;combat-=dt;
  TickShow(dt);
  if(elapsed>=nextSale){sale=12;nextSale=elapsed+24+rng.Next(16);Tell("Flash sale! Pensioners unleashed");Sfx(6);p.sales++;if(p.sales>=3)Award(0);}
  if(key.dodge)dashBuffer=.105f;
  if(key.e&&panel==Panel.None)useBuffer=.12f;
  if(freeze>0){freeze-=dt;return;}
  if(useBuffer>0&&panel==Panel.None){useBuffer=0;Interact();if(!Live||view!=View.Run)return;}
  if(key.repair)Repair();
  if(key.quick&&wind<=0){int i=bag.FindLastIndex(a=>a.id<=10);if(i>=0)Equip(i);else Tell("No weapon in bag");}
  if(key.heal)Heal(bag.FindIndex(a=>a.id==21||a.id==22));
  float left=Math.Min(.1f,dt);
  while(left>0&&view==View.Run){
   float t=Math.Min(.01666667f,left);left-=t;
   Tick(t);key.dodge=false;
  }
 }
}
}
