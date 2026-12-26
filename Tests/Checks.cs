using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Bablo;
class Checks {
 static string temp=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"check-"+DateTime.Now.Ticks);
 static void Assert(bool ok,string s){if(!ok)throw new Exception(s);}
 static void Shot(Game g,string name){
  g.Draw();
  using(var b=new Bitmap(640,360,PixelFormat.Format32bppArgb)){
   var d=b.LockBits(new Rectangle(0,0,640,360),ImageLockMode.WriteOnly,b.PixelFormat);
   Marshal.Copy(g.frame,0,d.Scan0,g.frame.Length);b.UnlockBits(d);
   b.Save(Path.Combine(temp,name+".png"),ImageFormat.Png);
  }
 }
 static int Main(){
  try{Directory.CreateDirectory(temp);Console.WriteLine(temp);Run();Console.WriteLine("OK");return 0;}
  catch(Exception e){Console.WriteLine(e);return 1;}
 }
 static void Walk(Game g,Prop door,bool check=false){
  var old=g.room;var dir=Room.Out[door.id];
  g.player=door.pos-dir*14;g.wind=g.freeze=g.dodge=0;
  bool locked=old.Locked;
  g.Interact();Assert(old==g.room&&!g.InPassage,"E cannot transfer");
  int frames=0;
  while(g.room==old&&frames++<62){
   V before=g.WorldPosition,camera=g.CameraPosition;
   g.Step(.016f,new InputFrame{move=dir});
   Assert((g.WorldPosition-before).Len<4.4f&& (g.CameraPosition-camera).Len<30,"no position jump");
   if(locked){Assert(!g.InPassage,"boss blocks walking");break;}
   if(check&&frames==19){
    Assert(g.InPassage,"inside passage");Shot(g,"Corridor"+door.id);
    V stopped=g.WorldPosition;
    g.Step(.07f,new InputFrame{e=true});
    Assert(g.InPassage&&(g.WorldPosition-stopped).Len<.01f,"can stand in passage");
    for(int i=0;i<20;i++)g.Step(.016f,new InputFrame{move=dir*(-1)});
    Assert(g.room==old&&!g.InPassage,"reverse walk");
    Walk(g,door);return;
   }
  }
  if(!locked)Assert(g.room!=old&&frames>25&&frames<60,"finite walk "+frames);
 }
 static void Run(){
  var g=new Game(temp);
  g.key.mouse=new V(270,181);Shot(g,"Main");
  g.Pick(1);Shot(g,"Intro");g.p.seen=true;g.Home();Shot(g,"Home");
  foreach(Panel v in new[]{Panel.Setup,Panel.Skills,Panel.Locker,Panel.Settings,Panel.Guide,Panel.Shop,Panel.Tasks,Panel.Pantry,Panel.Showcase,Panel.Mirror}){
   g.Open(v);Shot(g,v.ToString());
  }
  g.StartRun(224);g.key.mouse=new V(234,197);Shot(g,"Run");g.Interact();Assert(g.bag.Count==1,"first weapon");g.Equip(0);g.Open(Panel.Bag);Shot(g,"Bag");g.Open(Panel.None);
  g.Step(.05f,new InputFrame{map=true});Assert(g.elapsed==0,"map pause");Shot(g,"Map");
  g.End(0);Shot(g,"Report");
  for(int s=1;s<=5;s++){g.Pick(s);g.p.seen=true;g.p.cash=s*55;Assert(g.Save(),"write "+g.files.error);}
  for(int s=1;s<=5;s++){g.Pick(s);Assert(g.p.cash==55*s,"separate profiles");}
  g.p.cash=101;g.p.hand=new Item(3);g.p.gems.Add(2);g.p.worn.Add(2);g.StartRun(999);
  var safe=g.room.props.Find(b=>b.kind==Kind.Safe);g.player=safe.pos;g.bag.Add(new Item(2));
  g.p.Earn(45);Assert(g.Secure(safe),"secure");Assert(!g.Secure(safe)&&g.bag.Count==0&&g.p.parcel.Count==1,"no duplicate");
  g.bag.Add(new Item(4));g.End(1);g.End(1);g.Pick(5);
  Assert(g.p.known.SequenceEqual(new[]{2})&&g.p.hand.id==0&&g.p.gems.Count==0&&g.p.cash==51&&g.p.locker.Count==1&&g.p.level==2,"death penalties");
  g.StartRun(876);g.player=(safe=g.room.props.Find(b=>b.kind==Kind.Safe)).pos;g.bag.Add(new Item(8));g.Secure(safe);
  g.bag.Add(new Item(9));g=new Game(temp);g.Pick(5);g.Pick(5);
  Assert(g.p.locker.Count==2&&g.p.known.Contains(8)&&!g.p.known.Contains(9)&&g.p.cash==51,"recover");
  File.WriteAllText(g.files.FileAt(5),"corrupt");g.Pick(5);
  Assert(g.p.locker.Count==2&&g.p.cash==51,"backup");
  Console.WriteLine("Save, death, exit, recovery and backup OK");
  Assert(!g.p.Buy(0)&&!g.p.Buy(1),"locked / insufficient");g.p.cash=201;Assert(g.p.Buy(1)&&g.p.cash==136,"buy");
  Assert(!g.p.Learn(2)&&g.p.Learn(0)&&!g.p.Learn(0),"skill prerequisites");g.p.Earn(2000000);Assert(g.p.level==500,"level cap");
  for(int i=1;i<20;i++)g.p.Learn(i);Assert(g.p.spent<=42&&g.p.skills.Count<20,"SP budget");
  Console.WriteLine("Shop, XP and skills OK");
  int[] walls=new int[8],freq=new int[8],empty=new int[8];
  for(int k=0;k<2000;k++){
   var room=new Room(k,1+k%30,k%900);Assert(room.Valid(),"map "+k);
   for(int i=0;i<152;i++)if(!room.closed[i])Assert(room.CanStand(Room.Cell(i)),"geometry "+i);
   int cells=room.props.Where(b=>b.kind==Kind.Wall).Sum(b=>b.cells);
   walls[room.plan]+=cells;freq[room.plan]++;if(cells==0)empty[room.plan]++;
   if(k%900>=600)Assert(room.npcs.All(m=>m.mad),"aggression");
   if(room.number==1)Assert(room.props.Any(b=>b.kind==Kind.Safe),"guaranteed checkout");
  }
  Console.WriteLine("2000 maps OK");
  for(int i=0;i<8;i++)Console.WriteLine(Room.Plans[i]+" wall cells "+(walls[i]/freq[i])+" empty "+empty[i]+"/"+freq[i]);
  g.Pick(4);g.StartRun(17);g.room.npcs.Clear();
  g.st=0;g.Step(.02f,new InputFrame{dodge=true});Assert(g.dodge<=0,"dodge denied");g.st=100;g.invul=0;
  g.Step(.02f,new InputFrame{move=new V(0,1),dodge=true});Assert(g.dodge>0&&g.st==75&&g.invul>0&&g.player.y<=311,"dodge");
  g.Step(.1f,new InputFrame());g.Step(.04f,new InputFrame());Assert(g.dodge>0&&g.invul<=0,"iframes");
  g.StartRun(123);g.room.npcs.Clear();g.room.Spawn(6,123,0,0);var mob=g.room.npcs[0];
  for(int i=0;i<15;i++)g.Step(.01f,new InputFrame{mouse=mob.pos-new V(0,20),lmb=true});
  Assert(mob.mad&&mob.hp==mob.max-10,"witness and one strike "+mob.hp);
  g.p.hand=new Item(4);g.p.hand.hp=4;g.Repair();Assert(g.p.hand.hp==14&&g.p.kits==0,"repair");
  g.p.hand.hp=1;g.cd=0;mob.pos=Room.Cell(123);
  for(int i=0;i<15;i++)g.Step(.01f,new InputFrame{mouse=mob.pos-new V(0,20),lmb=true});
  Assert(g.p.hand.id==0,"break");
  g.room.Spawn(3,10,0,0);g.sale=10;g.Brain(g.room.npcs.Last(),.01f);Assert(g.room.npcs.Last().mad,"sale");
  g.StartRun(123);
  while(!g.room.Locked){g.room.npcs.Clear();Walk(g,g.room.doors[0]);}
  int n=g.room.number;Walk(g,g.room.doors[0]);Assert(g.room.number==n,"gate");g.Draw();Shot(g,"Boss");
  g.room.npcs.Clear();Walk(g,g.room.doors[0]);Assert(g.room.number==n+1,"gate unlock");
  g.elapsed=600;g.Step(.01f,new InputFrame());Assert(g.room.npcs.All(m=>m.mad),"600s");
  Console.WriteLine("Combat, sale, boss and late aggression OK");
  var guest=new Game(null);guest.Pick(1);guest.p.seen=true;guest.Home();guest.StartRun(105);guest.Interact();
  var checkout=guest.room.props.Find(x=>x.kind==Kind.Safe);guest.player=checkout.pos;
  Assert(guest.files.Guest&&guest.Secure(checkout),"guest checkout");guest.Pick(1);guest.Pick(1);
  Assert(guest.p.locker.Count==1,"guest recovery");
  guest.StartRun(76);int sides=0;int choices=0;int plans=0;
  for(int j=0;j<1000;j++){
   var old=guest.room;int count=old.doors.Count;
   if((plans&(1<<old.plan))==0){guest.noticeTTL=0;Shot(guest,"Plan"+old.plan);}
   choices|=1<<count;plans|=1<<old.plan;
   Assert(old.Valid()&&count>=2&&count<=3&&old.doors.All(a=>a.id!=old.entrySide),"sealed entrance "+j);
   Assert(old.doors.Select(a=>a.nextSeed).Distinct().Count()==count&&old.doors.Select(a=>a.art).Distinct().Count()==count,"distinct routes");
   foreach(var b in old.doors){
    var r=guest.branches[b.id];int side=(b.id+2)%4;
    Assert(r.seed==b.nextSeed&&r.route==b.art&&r.theme==b.area&&side==r.entrySide&&r.entry==Room.Port(side,Room.Offset(b.id,old.Index(b.pos))),"alignment "+j);
   }
   var gate=old.doors[j%count];var child=guest.branches[gate.id];
   old.npcs.Clear();
   Walk(guest,gate,(sides&(1<<gate.id))==0);
   Assert(guest.room==child&&child.CanStand(guest.player)&&guest.room.number==j+2,"gate "+j);
   sides|=1<<gate.id;
  }
  Assert(sides==15&&choices==12&&plans==255,"generation diversity");
  Console.WriteLine("1000 linked rooms, all 4 directions, 8 plans, 2/3-way branches, previews, walk, reverse, no E travel and guest saves OK");
  g.Pick(4);g.StartRun(224);
  foreach(var side in new[]{1,3,0}){
   g.StartRun(224);var b=g.room.doors.Find(d=>d.id==side);var dir=Room.Out[side];
   g.room.npcs.Clear();g.player=b.pos-dir*15;
   g.Step(.05f,new InputFrame{move=dir});
   Assert(g.InPassage,"start crossing");var prev=g.WorldPosition;
   g.Step(.05f,new InputFrame{move=dir,dodge=true});
   Assert((g.WorldPosition-prev).Len>33&&g.st==75,"dash in passage");
   for(int f=0;f<18&&g.InPassage;f++)g.Step(.02f,new InputFrame{move=dir});
   Assert(!g.InPassage&&g.room.number==2&&g.room.CanStand(g.player),"exit during sprint");
  }
  g.StartRun(224);g.room.npcs.Clear();
  var east=g.room.doors.Find(d=>d.id==1);g.player=east.pos-new V(13,0);
  g.room.Spawn(6,g.room.Index(east.pos)-2,0,0);var chaser=g.room.npcs.Last();chaser.mad=true;
  float initial=chaser.pos.x;
  for(int f=0;f<19;f++)g.Step(.016f,new InputFrame{move=new V(1,0),mouse=new V(576,165)});
  Assert(g.InPassage&&chaser.pos.x>initial+10,"pursuit during passage");Shot(g,"Passage");
  for(int f=0;f<40;f++)g.Step(.016f,new InputFrame{move=new V(1,0)});
  Assert(g.room.number==2,"passage completed");
  g.StartRun(224);g.room.npcs.Clear();g.player=Room.Cell(123);g.p.hand=new Item(2);
  g.room.Spawn(6,125,0,0);g.room.npcs[0].hp=30;g.noticeTTL=0;g.combo=4;g.chainTime=1.6f;
  int before=g.p.cash;g.st=65;
  for(int i=0;i<21;i++)g.Step(.01f,new InputFrame{rmb=true,mouse=new V(460,245)});
  Assert(g.bestCombo==5&&g.slain==1&&g.p.cash>=before+13&&g.st>=79,"fifth hit payout");
  Shot(g,"Splat");
  for(int i=0;i<14;i++)g.Step(.01f,new InputFrame{mouse=new V(460,245)});
  Shot(g,"Gore");
  for(int i=0;i<26;i++)g.Step(.1f,new InputFrame());
  Assert(g.combo==0&&g.bestCombo==5,"combo timeout");
  Console.WriteLine("Heavy attack, knockout, combo payout, stamina and timeout OK");
  Soundtrack audio=new Soundtrack();float[] wave=new float[1024];for(int i=0;i<20;i++){audio.Play(i);audio.mood=i%4;audio.Mix(wave,2,44100);}
  Assert(wave.Any(a=>a!=0)&&wave.All(a=>Math.Abs(a)<1),"audio");
  var watch=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<600;i++){
   g.Step(.01666f,new InputFrame{mouse=new V(340,44),lmb=true,move=V.Polar(i*.013f)});g.Draw();
   if(g.view==View.Report){g.Home();g.StartRun(i);}
  }
  Console.WriteLine("600 simulation + render frames, ms "+watch.ElapsedMilliseconds);
 }
}
