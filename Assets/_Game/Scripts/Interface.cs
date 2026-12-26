using System;
using System.Linq;
namespace Bablo {
public partial class Game {
 public int selected=-1,page,shop;
 bool Over(int x,int y,int w,int h)=>key.mouse.x>=x&&key.mouse.x<x+w&&key.mouse.y>=y&&key.mouse.y<y+h;
 bool Button(int x,int y,int w,int h,string text,bool hot=false,int s=1,bool enable=true){
  bool hover=enable&&Over(x,y,w,h);
  int bg=!enable?0x11181c:hover?White:hot?Yellow:Shade;
  int fg=!enable?Steel:hover||hot?Ink:White;
  R(x-1,y-1,w+2,h+2,Dark);R(x,y,w,h,bg);
  R(x,y,2,h,hover?Red:hot?White:enable?Steel:Shade);
  R(x+2,y+h-1,w-2,1,hover?Paper:hot?Golden:0x344649);
  C(x+w/2,y+(h-7*s)/2,text,fg,s,s==2?1:0);
  if(hover&&key.click){key.click=false;Sfx(0);return true;}return false;
 }
 void Card(int x,int y,int w,int h,string title){
  R(x+4,y+5,w,h,Dark);Box(x,y,w,h,Plum,Ink,2);Edge(x,y,w,h,Steel);
  R(x+1,y+1,w-2,34,Ink);R(x+1,y+1,4,34,Red);R(x+1,y+35,w-2,1,0x566367);
  for(int k=0;k<8;k++)L(x+w-120+k*8,y+7,x+w-130+k*8,y+25,0x1a2327,3);
  T(x+14,y+11,title,White,2,1);
 }
 void Modal(string title){
  Card(63,31,514,297,title);
  T(453,45,"ESC  BACK",Paper);
  if(Button(543,39,23,19,"X")){if(panel==Panel.Settings||panel==Panel.Guide){Open(back);files.Put(0,opt);}else Open(Panel.None);}
 }
 public void Draw(){
  ox=oy=0;
  if(view==View.Title)Title();
  else if(view==View.Home)Apartment();
  else if(view==View.Run)Battle();
  else Pages();
  if(panel!=Panel.None){
   if(panel!=Panel.Bag)Tint(0,0,640,360);
   switch(panel){
    case Panel.Bag:Bag();break;
    case Panel.Settings:Settings();break;
    case Panel.Setup:Loadout();break;
    case Panel.Mirror:Stats();break;
    case Panel.Shop:Store();break;
    case Panel.Locker:Locker();break;
    case Panel.Skills:Tree();break;
    case Panel.Pantry:case Panel.Showcase:Album();break;
    case Panel.Tasks:Jobs();break;
    case Panel.Pause:Pause();break;
    case Panel.Abandon:case Panel.Leave:Confirm();break;
    case Panel.Guide:Guide();break;
   }
  }
  if(files.Guest){
   if(view==View.Run&&panel==Panel.None)Tag(69,39,"GUEST / NO SAVE",Pink);
   else Tag(320,6,"GUEST / DISK UNAVAILABLE / PROGRESS LOST ON QUIT",Pink);
  }
  if(key.map&&view==View.Run&&panel==Panel.None){FloorMap();key.click=false;return;}
  if(noticeTTL>0){
   int y=view==View.Run&&panel==Panel.None&&room.npcs.Exists(a=>a.type>=7&&a.hp>0)?40:340;
   Tag(view==View.Run?347:320,y,notice,Yellow);
  }
  if(view==View.Run&&panel==Panel.None){
   int x=(int)key.mouse.x,y=(int)key.mouse.y;
   for(int i=-1;i<=1;i+=2){Box(x+i*7-2,y-1,5,2,White);Box(x-1,y+i*7-2,2,5,White);}
   R(x-1,y-1,3,3,Red);
  }
  key.click=false;
 }
 void Pages(){
  Skyline();Tint(0,0,640,360);
  if(view==View.Slots){
   Card(105,27,430,304,"Save slots");
   for(int i=0;i<5;i++){
    var s=slots[i];int y=77+i*41;
    if(Button(122,y,396,31,"",i+1==opt.last)){Pick(i+1);return;}
    int fg=i+1==opt.last||Over(122,y,396,31)?Ink:White;
    T(134,y+9,"0"+(i+1),fg,2);T(179,y+12,s==null?(notes[i]==""?"New game":notes[i]):"LV "+s.level+"   /   "+s.cash+" B   /   "+s.trips+" trips",fg);
    if(s!=null)T(416,y+12,s.trip!=""?"Recover":notes[i],fg);
   }
   if(Button(241,289,158,24,"Back"))view=View.Title;
  }else if(view==View.Intro){
   Card(63,42,514,272,"Sunday / 06:59");
   Human(145,245,0,false,0,0,false,4);Tool(192,219,2,1,2);
   T(228,105,"One loaf of bread.",Yellow,2,1);
   T(228,129,"In and out.",Yellow,2,1);
   T(228,166,"The discount siren goes off. Somewhere,");
   T(228,179,"a pensioner starts sprinting.");
   T(228,205,"Search shelves. Take what you can.");
   T(228,219,"Secure your bag or find an exit.",Mint);
   if(panel!=Panel.None)return;
   if(Button(228,256,186,31,"Let's go",true,2)||key.enter){p.seen=true;Home();Tell("Click the market door to start");}
   if(Button(425,256,126,31,"Controls")){back=Panel.None;Open(Panel.Guide);}
  }else{
   Card(92,23,456,314,result);
   C(320,73,Book.Names[p.hero]+"   /   Depth "+room.number+"   /   "+Timer()+"   /   "+slain+" K.O.",Paper);
   string[] rows={"Experience","Bablo gained","Cash penalty","Secured before leaving","Carried out","Left behind"};
   string[] values={"+"+xpGain+" XP   /   +"+(p.level-points)+" SP","+"+(p.cash+penalty-openingCash)+" B","-"+penalty+" B",secured.ToString(),salvaged.ToString(),lost.ToString()};
   for(int i=0;i<6;i++){
    int y=93+i*21;R(109,y,422,19,i%2==0?Shade:Ink);
    T(120,y+6,rows[i],White);T(386,y+6,values[i],i==2||i==5?Pink:Mint);
   }
   C(320,229,resultDetail,Yellow);
   C(320,246,loss==""?"No equipped items lost":"Lost / "+loss,Pink);
   if(Button(148,274,344,34,"Return home",true,2)||key.enter)Home();
   C(320,318,"Best combo  X"+bestCombo+"    /    Seed "+seed,Silver);
  }
 }
 void Pause(){
  Card(188,37,264,286,"Paused");
  if(Button(209,88,222,32,"Resume",true,2))Open(Panel.None);
  if(Button(209,130,222,29,"Controls")){back=Panel.Pause;Open(Panel.Guide);}
  if(Button(209,168,222,29,"Settings")){back=Panel.Pause;Open(Panel.Settings);}
  if(Button(209,206,222,29,view==View.Run?"Abandon trip":files.Guest?"Main menu":"Save and main menu")){
   if(view==View.Run)Open(Panel.Abandon);else if(Save()){view=View.Title;Open(Panel.None);}
  }
  if(Button(209,244,222,29,"Quit game")){if(view==View.Run){Open(Panel.Abandon);quitAfter=true;}else if(Save())quit=true;}
  C(320,291,files.Guest?"Guest / no saves on disk":view==View.Run?"Leaving forfeits loose loot.":"All progress is saved at home.",Silver);
 }
 void Confirm(){
  bool ok=panel==Panel.Leave;
  Card(119,100,402,161,ok?"Leave the market?":quitAfter?"Quit game?":"Abandon trip?");
  C(320,155,ok?"Bring your bag and equipped weapon home.":"Loose loot will be lost. You keep your gear.",Yellow);
  C(320,175,bag.Count+" loose   /   "+p.parcel.Count+" secured   /   "+p.cash+" B",White);
  if(Button(146,205,163,32,ok?"Check out":quitAfter?"Quit":"Leave",true,2)){bool close=quitAfter;End(ok?0:2);if(close&&files.error=="")quit=true;}
  if(Button(332,205,163,32,"Stay",false,2))Open(Panel.None);
 }
 void Guide(){
  Modal("Controls");
  string[] a={"WASD","Mouse","Left / Right","Space","E","Tab","Q / F / R","J / Enter","Esc / F11","Hold M"};
  string[] b={"Move","Aim at a shopper","Light / heavy attack. Hold to repeat.","Dodge toward movement or cursor","Search / collect / interact","Bag during a trip, wardrobe at home","Equip last weapon / heal / repair","Jobs / prepare trip at home","Pause or go back / fullscreen","Pause and preview adjacent rooms"};
  for(int i=0;i<a.Length;i++){T(91,80+i*18,a[i],Yellow);T(212,80+i*18,b[i]);}
  C(320,270,"Walk through doors. SAFE banks loot. EXIT ends your trip.",Mint);
  if(Button(231,291,178,22,"Back"))Open(back);
 }
 public static int[] widths={960,1280,1600,1920};
 void Settings(){
  Modal("Settings");
  for(int i=0;i<7;i++){
   int y=74+30*i;T(92,y+6,new[]{"Volume","Resolution","Fullscreen","Shake","Damage numbers","Cartoon gore","Effects"}[i],Paper,2);
   int w=widths[opt.res];
   string value=new[]{(opt.volume*10)+"%",w+" X "+w*9/16,opt.full?"ON":"OFF",opt.shake+"/3",opt.numbers?"ON":"OFF",opt.noBlood?"OFF":"ON",opt.lowFx?"LOW":"FULL"}[i];
   C(448,y+9,value,Mint);
   int d=Button(345,y,34,25,"<")?-1:Button(515,y,34,25,">")?1:0;
   if(d==0)continue;
   if(i==0)opt.volume=Math.Max(0,Math.Min(10,opt.volume+d));
   if(i==1){opt.res=(opt.res+d+4)%4;resize=true;}
   if(i==2){opt.full=!opt.full;resize=true;}
   if(i==3)opt.shake=(opt.shake+d+4)%4;
   if(i==4)opt.numbers=!opt.numbers;
   if(i==5)opt.noBlood=!opt.noBlood;
   if(i==6)opt.lowFx=!opt.lowFx;
   files.Put(0,opt);
  }
  if(Button(224,286,192,25,"Done",true))Open(back);
 }
 void Loadout(){
  Modal("Shopping list");
  for(int i=0;i<2;i++){
   int x=86+i*242;bool unlocked=i==0||p.gopnik;
   R(x,82,227,85,Ink);Human(x+32,156,i,false,0);
   T(x+61,96,Book.Names[i],i==p.hero?Yellow:White,2,1);
   T(x+61,120,i==0?"100 HP / +25% healing":"80 HP / Fast feet",Silver);
   if(Button(x+62,137,149,20,unlocked?i==p.hero?"Selected":"Select":"PC shop / 200 B",i==p.hero,1,unlocked))p.hero=i;
  }
  Tool(110,194,p.hand.id);T(136,189,p.hand.Label,White,2);
  if(Button(414,180,136,28,"Change gear"))Open(Panel.Locker);
  T(92,219,"Jewelry / "+Jewels(),Mint);T(92,236,"HP "+p.MaxHp+"    Stamina "+p.MaxSt+"    Repair kits "+p.kits,Paper);
  if(Button(91,254,455,39,"Enter market",true,2)||key.enter)StartRun(FreshSeed());
  C(320,305,"Death costs your weapon, one worn jewel and a share of your cash.",Pink);
 }
 string Jewels()=>p.worn.Count==0?"None":string.Join(" + ",p.worn.Select(g=>Book.Gem[g]));
 void Stats(){
  Modal("Mirror");
  Human(160,249,p.hero,false,0,0,false,4);
  C(160,268,Book.Names[p.hero],Yellow,2);
  string[] rows={"Level "+p.level+"     XP "+p.xp+" / "+p.Need,"Max HP "+p.MaxHp+"     Stamina "+p.MaxSt,"Damage "+(int)Math.Round(Book.W[p.hand.id].damage*p.Power)+"     Speed "+p.Speed+" px/s","Dodge "+p.Dodge+" ST     Kits "+p.kits,Jewels(),"Trips "+p.trips+"     Escapes "+p.escapes,"K.O. "+p.kills+"     Best depth "+p.best};
  for(int i=0;i<rows.Length;i++){R(241,93+i*29,301,25,Ink);T(252,102+i*29,rows[i],i==4?Mint:White);}
 }
 void Paging(int count,int size,int x,int y){
  int pages=Math.Max(1,(count+size-1)/size);
  if(key.scroll!=0)page+=Math.Sign(key.scroll);
  if(Button(x,y,29,20,"<",false,1,page>0))page--;
  if(Button(x+104,y,29,20,">",false,1,page+1<pages))page++;
  page=Math.Max(0,Math.Min(pages-1,page));C(x+66,y+7,(page+1)+" / "+pages,White);
 }
 void Bag(){
  Card(365,35,264,282,"Bag");
  T(460,48,"LIVE / TAB TO CLOSE",Yellow);
  if(Button(379,80,110,22,"Loose "+bag.Count,shop==0)){shop=0;page=0;}
  if(Button(501,80,114,22,"Safe "+p.parcel.Count,shop==1)){shop=1;page=0;}
  var list=shop==0?bag:p.parcel;
  Paging(list.Count,6,424,280);
  for(int i=0;i<6;i++){
   int at=page*6+i;if(at>=list.Count)break;
   var a=list[at];int y=110+i*23;
   R(379,y,236,21,Ink);T(386,y+7,a.Label);
   string action=a.id<=10?"Equip":a.id==21||a.id==22?"Use":a.id<=20?"Keep":"Sell";
   if(shop==0&&Button(565,y+1,48,18,action,false,1,wind<=0&&action!="Keep")){
    if(a.id<=10)Equip(at);else if(a.id<=22)Heal(at);else{Money(Profile.Value(a.id));bag.RemoveAt(at);}break;
   }
  }
  if(list.Count==0)C(496,168,"Nothing here yet",Silver);
  if(Button(379,252,116,20,"Use fists",false,1,wind<=0&&p.hand.id!=0))Equip(-1);
  if(Button(503,252,112,20,"Repair "+p.kits))Repair();
  C(497,305,"DMG +"+protein*10+"%    SPEED +"+Math.Min(boots*6,36)+"%",Mint);
 }
 void Locker(){
  Modal("Wardrobe");
  T(81,79,"ACTIVE / "+p.hand.Label,Yellow);T(344,79,"WORN  "+p.worn.Count+" / 2",Mint);
  Paging(p.locker.Count,5,145,250);
  for(int i=0;i<5;i++){
   int at=page*5+i;if(at>=p.locker.Count)break;
   int y=99+i*30;var a=p.locker[at];
   if(Button(82,y,196,25,a.Label)){Equip(at);break;}
   if(Button(286,y,39,25,"Sell")){p.cash+=Book.W[a.id].price/3;p.locker.RemoveAt(at);break;}
  }
  if(p.locker.Count==0){C(203,148,"No spare weapons",Silver);C(203,164,"Extract one from the market.",Silver);}
  for(int j=0;j<5;j++){
   int y=99+j*34;bool owns=p.gems.Contains(j),wear=p.Gem(j);
   if(Button(344,y,207,27,Book.Gem[j]+(wear?"  [ON]":owns?"":"  [PC]"),wear,1,owns)){
    if(wear)p.worn.Remove(j);else if(p.worn.Count<2)p.worn.Add(j);else Tell("Remove one jewel first");
   }
  }
  if(Button(82,286,119,24,"Use fists"))Equip(-1);
  if(Button(210,286,120,24,"Repair "+p.kits))Repair();
  if(Button(340,286,210,24,"Prepare trip",true))Open(Panel.Setup);
 }

 void Store(){
  Modal("Bablo shop");
  T(297,45,p.cash+" BABLO",Yellow);
  for(int j=0;j<3;j++)if(Button(83+j*161,79,151,23,new[]{"Weapons","Jewelry","Supplies"}[j],shop==j)){shop=j;page=0;}
  int first=shop==0?page*5:shop==1?10:15;
  for(int i=first;i<Math.Min(17,first+5);i++){
   int y=114+(i-first)*33;
   string name,info;int cost;bool available=true,owned=false;
   if(i<10){
    var w=Book.W[i+1];name=w.name;cost=w.price;info=w.damage+" DMG  /  "+w.reach+" RANGE  /  "+w.wear+" USES";available=p.known.Contains(i+1);
   }else if(i<15){name=Book.Gem[i-10];info=Book.Perk[i-10];cost=Book.Cost[i-10];owned=p.gems.Contains(i-10);}
   else if(i==15){name="Repair kit";info="Restores durability  /  Own "+p.kits;cost=16;}
   else{name="Gopnik";info="Unlock playable character";cost=200;owned=p.gopnik;}
   cost=p.Price(cost);
   R(82,y,474,29,Ink);T(119,y+11,name,White);T(218,y+11,available?info:"Extract this weapon first",Silver);
   if(i<10)Tool(98,y+14,i+1);else Coin(99,y+14);
   if(Button(459,y+4,89,21,owned?"Owned":!available?"Locked":cost+" B",true,1,!owned&&available&&p.cash>=cost)){
    if(p.Buy(i)){Tell(name+" purchased");Save();}
   }
  }
  if(shop==0)Paging(10,5,251,289);else C(320,299,shop==1?"Equip up to two jewels in the wardrobe.":"R uses a kit at home or during a trip.",Paper);
 }
 void Tree(){
  Modal("Skills");
  T(233,45,p.sp+" SP   /   "+p.spent+" OF 42 SP USED",Yellow);
  for(int i=0;i<5;i++){
   int y=84+i*32;
   T(79,y+9,Book.Branch[i],Paper);R(141,y+12,392,2,Steel);
   for(int j=0;j<4;j++){
    int k=i*4+j,x=149+j*102;
    if(Button(x,y,95,24,p.Has(k)?Book.Skill[k]+" +":Book.Skill[k],selected==k))selected=k;
    if(p.Has(k))R(x,y+21,95,3,Mint);
    else if(p.Allowed(k))R(x,y+21,95,3,Golden);
   }
  }
  R(80,251,480,63,Ink);
  if(selected<0){C(320,269,"Pick a skill to see its cost and effect.",White);C(320,290,"Spend up to 42 SP. Purchases are permanent.",Pink);return;}
  int n=selected;
  T(92,262,Book.Skill[n]+" / "+Book.Costs[n]+" SP",Yellow);T(92,280,Book.Effect[n]);
  T(92,297,n%4==0?"No prerequisite":"Requires "+Book.Skill[n-1],Silver);
  if(Button(418,267,130,30,p.Has(n)?"Learned":"Confirm",true,1,p.Allowed(n))){p.Learn(n);Save();}
 }
 void Album(){
  bool relic=panel==Panel.Pantry;var known=relic?p.relics:p.known;
  Modal(relic?"Pantry":"Weapon records");
  T(310,45,known.Count*10+"% COMPLETE",Mint);
  for(int i=0;i<10;i++){
   int x=83+242*(i/5),y=85+i%5*41;
   R(x,y,231,36,Ink);
   if(known.Contains(i+(relic?11:1))){
    if(!relic)Tool(x+23,y+17,i+1);else{Oval(x+20,y+18,11,11,goods[i%8]);C(x+20,y+14,(i+1).ToString(),Ink);}
    T(x+47,y+14,relic?Book.Relic[i]:Book.W[i+1].name,Yellow);
   }else{T(x+15,y+14,"?    Undiscovered",Silver);}
  }
  C(320,301,"Records stay here even when gear breaks or is sold.",Paper);
 }
 void Jobs(){
  Modal("Jobs");
  for(int i=0;i<5;i++){
   int y=81+i*32;
   R(82,y,470,28,Ink);T(93,y+11,Book.Tasks[i]);T(288,y+11,p.Count(i)+" / "+p.Target(i),Mint);
   bool paid=p.quests.Contains(i);
   if(Button(419,y+4,126,20,paid?"Claimed":"Claim "+(i+1)*25+" B",true,1,!paid&&p.Count(i)>=p.Target(i))){
    p.quests.Add(i);p.cash+=(i+1)*25;Tell("Reward collected");Save();
   }
  }
  T(89,254,"Secret achievements",Yellow);
  for(int i=0;i<3;i++)T(89+i*157,284,p.awards.Contains(i)?Book.Secrets[i]:"???",Paper);
 }
}
}
