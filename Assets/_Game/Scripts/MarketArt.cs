using System;
using System.Collections.Generic;
using System.Linq;
namespace Bablo {
public partial class Game {
 static int[] wall={0x345149,0x684533,0x385158,0x604441,0x2a4554,0x752d24,0x41494b,0x3c4656};
 static int[] goods={0xa23924,0xbd8635,0x646e47,0x80362c,0x416965,0x8c8170,0x98603c,0x365568};
 void Interior(){
  int theme=room.theme,w=wall[theme];
  R(-10,22,660,313,Ink);Deck();
  R(0,27,640,56,Ink);
  for(int x=0;x<640;x+=32){
   Bulkwall(x,37,32,43,w);
   R(x+3,41,1,29,Lift(w,13));
   for(int j=0;j<4;j++)R(x+6+6*j,49+(x+j)%7,1,11,Lift(w,-11));
   R(x+1,70,30,4,0x292f2f);
  }
  for(int j=0;j<2;j++){
   int y=32+j*5;
   R(0,y,640,4,0x394040);R(0,y,640,1,0x867967);
   for(int x=13;x<640;x+=48)R(x,y,4,4,Ink);
  }
  R(0,76,640,6,0x171f20);R(0,81,640,1,Steel);
  for(int k=0;k<2;k++){
   int x=k==0?0:623;
   R(x,32,17,292,Ink);
   for(int j=39;j<312;j+=33)Bulkwall(x+1,j,15,32,0x323d40);
   R(x+4,35,3,278,0x172327);R(x+7,35,1,278,0x765844);
  }
  for(int j=0;j<5;j++){
   int x=28+j*133;
   int tone=j==3&&(int)(clock*27)%109<3&&!opt.lowFx?Steel:0xc2e6d6;
   Lamp(x,43,47,tone);
   if(!opt.lowFx)for(int k=0;k<9;k++){
    int u=x+(int)(31*Math.Sin(x+k*19+clock*.45f))+26,v=52+((k*127+x+(int)(clock*11))%81);
    R(u,v,1,1,k%2==0?0xa9a691:0x9a8b65);
   }
  }
  Box(25,51,150,22,0x151d1f,0x6a7269);R(26,52,4,20,Red);
  T(36,56,"BABLO",White,2,1);T(104,55,"MARKET",Silver);T(104,64,"NO. "+(room.theme+1).ToString("00"),Yellow);
  for(int j=0;j<10;j++)R(145+2*j,55,1+(j%3==0?1:0),13,Silver);
  Box(470,51,144,22,sale>0?DarkRed:0x161e20,0x788079);
  C(542,55,sale>0?"FLASH SALE":Book.Dept[theme],White,2,1);
  R(14,314,612,11,0x141b1e);R(14,314,612,1,Steel);Stripes(16,317,608,5,0x262724,0x9d7339);
  if(!lookingAhead)DrawStains();
  Gate(room.entrySide,Room.Cell(room.entry),null);
  foreach(var d in room.doors)Gate(d.id,d.pos,d);
 }
 void Shelf(Prop b,int x,int y,bool active){
  int w=b.cells*31-3,u=x-w/2;
  Box(u,y-37,w,41,0x222826,Ink,2);
  R(u,y-37,w,7,0x465052);R(u,y-37,w,1,0x8c9690);
  Scar(u,y-36,w-3,5,w/4,0x343e3b,b.art);
  int seed=b.art+room.theme*19;
  for(int j=0;j<2;j++){
   int yy=y-15+16*j;
   R(u+2,yy-14,w-4,14,0x11191b);
   for(int i=0;i<(w-7)/7;i++){
    int px=u+4+i*7,k=(i/3+j*5+seed)%8,co=goods[k];
    if((i*3+seed+5*j)%13==0||b.done&&(i*5+j)%4!=0)continue;
    int h=6+(i/3*27+seed+j)%5;
    if(room.theme==0){
     R(px,yy-6,7,5,Wood);Oval(px+3,yy-6,3,3,co);R(px+2,yy-7,1,1,Paper);
     R(px,yy-4,7,2,0x825239);
    }else{
     R(px,yy-h,6,h,co);R(px+4,yy-h,2,h,Lift(co,-25));
     R(px,yy-h,5,1,Lift(co,38));R(px,yy-5,5,2,k%2==0?0xb9ac90:0xb89c5d);
     if(h<=8){R(px+1,yy-h-3,3,3,co);R(px+1,yy-h-4,3,1,Silver);}
     if(i%3==0)R(px,yy-3,1,2,0xddcdb3);
    }
   }
   R(u,yy,w,3,0x4c5856);R(u+1,yy,w-2,1,0x818579);R(u,yy+3,w,1,Ink);
   for(int i=5;i<w-9;i+=19){R(u+i,yy,7,3,i==5?Yellow:0xb0a992);R(u+i+1,yy+1,4,1,Wood);}
  }
  for(int d=0;d<2;d++){
   int a=u+d*(w-3);R(a,y-31,3,36,0x2b3536);R(a,y-31,1,33,Steel);
   for(int k=0;k<6;k++)R(a+1,y-29+k*5,1,2,Ink);
  }
  if(!b.done){R(u+4,y-35,12,3,0xd39844);R(u+6,y-34,6,1,Ink);}
  if(active)Edge(u-2,y-39,w+4,46,Yellow);
 }
 void ObjectArt(Prop b){
  int x=(int)b.pos.x,y=(int)b.pos.y;
  bool active=b==near;
  if(b.kind==Kind.Next)return;
  if(b.kind==Kind.Wall){Bulkhead(b,x,y);return;}
  if(b.done&&(b.kind==Kind.Coin||b.kind==Kind.Pickup||b.kind==Kind.Box))return;
  int line=active?Yellow:b.done?Ink:b.kind==Kind.Safe?Mint:b.kind==Kind.Exit?0xaffc85:Ink;
  int c=b.done?Steel:Mint;
  if(b.kind==Kind.Rack){
   int span=b.cells*16+8;
   if(!lookingAhead&&player.y<y&&player.y>y-46&&Math.Abs(player.x-x)<span)FadeShelf(b,x,y,active);
   else Shelf(b,x,y,active);
   return;
  }
  if(b.kind==Kind.Pickup||b.kind==Kind.Coin){
   y-=6+(int)(2*Math.Sin(clock*4+x));if(b.kind==Kind.Coin)Coin(x,y);else Tool(x,y,b.id);
   if((int)(clock*4+x)%4==0||active)Shine(x+11,y-11);return;
  }
  if(b.kind==Kind.Box||b.kind==Kind.Chest){
   bool crate=b.kind==Kind.Chest;
   Box(x-14,y-20,28,24,crate?Wood:0x805939,line,2);
   R(x-13,y-19,26,6,crate?Golden:0x987659);R(x-12,y-18,23,1,0xb69670);R(x-13,y-12,26,2,Wood);R(x-3,y-20,6,24,crate?Yellow:0x59402b);
   Scar(x-11,y-11,20,13,16,0x513922,b.art);if(crate){Box(x-5,y-11,10,8,Yellow);R(x-1,y-9,2,4,Ink);if(!b.done)Shine(x+9,y-20);else R(x-13,y-19,26,8,Plum);}
   else{R(x+4,y-8,7,6,Paper);R(x+5,y-6,4,1,Wood);}return;
  }
  if(b.kind==Kind.Exit){
   Box(x-17,y-39,34,43,Teal,line,2);R(x-14,y-26,28,27,Green);R(x-12,y-23,24,22,Dark);R(x-11,y-22,5,22,Mint);R(x-12,y-35,24,3,Mint);
   T(x-2,y-18,">",Yellow,2);return;
  }
  if(b.kind==Kind.Safe&&b.art>0){
   if(b.art==1){
    L(x-17,y-22,x-10,y-2,Ink,3);R(x-23,y-23,9,3,Red);
    Box(x-12,y-17,26,15,Teal,line,2);
    for(int i=-10;i<14;i+=5)R(x+i,y-15,2,11,c);
    R(x-13,y-10,27,2,c);Oval(x-8,y+3,3,3,Ink);Oval(x+8,y+3,3,3,Ink);
   }else{Box(x-7,y-28,14,12,Shade,line,2);Box(x-14,y-19,28,22,Teal,line,2);R(x-13,y-18,26,7,c);Box(x-3,y-14,6,6,Yellow);}
  }else{
   Box(x-14,y-21,28,25,Steel,line,2);Box(x-10,y-36,20,16,Plum,line,2);R(x-8,y-34,16,11,b.kind==Kind.Safe?c:Yellow);
   C(x,y-32,b.kind==Kind.Safe?"OK":"B",Ink);R(x-12,y-16,24,6,Ink);R(x-8,y-15,16,1,Red);R(x-10,y-6,20,4,Silver);
  }
  if(b.kind==Kind.Safe&&b.done)Tag(x,y-29,"USED",Silver);
 }
 readonly int[] under=new int[640*54];
 void FadeShelf(Prop b,int x,int y,bool active){
  int from=(y+oy-44)*640;
  Array.Copy(frame,from,under,0,under.Length);
  Shelf(b,x,y,active);
  for(int j=0;j<under.Length;j++)if(under[j]!=frame[from+j])
   frame[from+j]=unchecked((int)0xff000000)|(((under[j]&0xfcfcfc)>>2)*3+((frame[from+j]&0xfcfcfc)>>2));
 }
 Prop near;
 List<object> drawOrder=new List<object>();
 static float Depth(object obj)=>obj is Mob m?m.pos.y:obj is Prop b?b.pos.y+6:((Game)obj).player.y;
 void SceneLayer(bool passing){
  int n=!passing&&shake>0?(int)(opt.shake*shake*10):0;
  ox=(int)(Math.Sin(clock*141)*n);oy=(int)(Math.Sin(clock*181)*n);
  near=passing?null:Nearby();Interior();drawOrder.Clear();
  foreach(Prop b in room.props){
   if(!b.done&&b.kind!=Kind.Next){
    int w=b.kind==Kind.Rack||b.kind==Kind.Wall?b.cells*17+10:22;
    Pool((int)b.pos.x+5,(int)b.pos.y+4,w+7,16,0x020709,166);
   }
   drawOrder.Add(b);
  }
  foreach(Mob m in room.npcs){
   if(m.hp<=0)continue;
   if(m.wind>0){
    V center=m.type==8&&m.mode%2==1?m.target:m.pos;
    Ring((int)center.x,(int)center.y,m.reach,m.reach,DarkRed);Ring((int)center.x,(int)center.y,m.reach-2,m.reach-2,Red);
   }
   drawOrder.Add(m);
  }
  if(!passing){DrawTrail();drawOrder.Add(this);}drawOrder.Sort((a,b)=>Depth(a).CompareTo(Depth(b)));
  foreach(var obj in drawOrder){
   if(obj is Prop b){ObjectArt(b);continue;}
   if(obj is Mob m){
    int x=(int)m.pos.x,y=(int)m.pos.y,s=m.type>=7?3:2;
    Oval(x,y+1,s*10,5,0x191e20);if(m.flash>0)y-=(int)(m.flash*52);
    Human(x,y,m.type,m.face,m.walking?m.step:0,m.wind>0?1:0,m.flash>0,s);
    int h=Math.Max(48,y-29*s-6);
    if(m.type<7&&m.hp<m.max)Bar(x-16,h,32,3,(float)m.hp/m.max,Red);
    if(m.mad){
     int c=m.wind>0?Red:Yellow;
     L(x-4,h-9,x,h-5,Ink,4);L(x,h-5,x+4,h-9,Ink,4);
     L(x-4,h-9,x,h-5,c,2);L(x,h-5,x+4,h-9,c,2);
    }
   }else Hero();
  }
  if(!lookingAhead)DrawShow();
  foreach(var marker in room.props)if(!marker.done&&(marker.kind==Kind.Exit||marker.kind==Kind.Safe))
   Tag((int)marker.pos.x,(int)marker.pos.y-35,marker.kind==Kind.Exit?"EXIT":"SAFE",marker.kind==Kind.Exit?Yellow:Mint);
  if(near!=null&&panel==Panel.None){
   string hint="E  "+near.Label;
   Tag((int)Math.Max(108,Math.Min(532,player.x)),(int)player.y+7,hint,Yellow);
  }
  ox=oy=0;
 }
 void Battle(){
  PrepareDeck();
  if(InPassage)PassageView();else SceneLayer(false);
  if(hit>0)Edge(0,0,640,360,Red,4);
  Hud();ComboMeter();
 }
 void Hero(){
  int x=(int)player.x,y=(int)player.y;
  int sign=aim.x<0?-1:1;
  Oval(x,y+1,22,6,0x171b1b);
  if(view==View.Run){L(x-14,y+3,x,y+7,Yellow,2);L(x,y+7,x+14,y+3,Yellow,2);}
  if(dodge>0){for(int i=1;i<=3;i++)L(x-(int)(dash.x*30),y-6*i-(int)(dash.y*30),x,y-6*i,White,2);y-=6;}
  float swing=wind>0?.6f:slash>0?1:0;
  if(invul<=0||hit<=0||(int)(clock*30)%2==0)
   Human(x,y,p.hero,sign<0,walking?walk:0,swing,hit>0);
  if(view!=View.Run)return;
  if(wind>0||slash>0){
   Sweep(x,y,sign);
  }else if(p.hand.id>0)Tool(x+sign*21,y-20,p.hand.id,sign);
 }
 void Segments(int x,int y,int w,int h,float value,int c,int cuts){
  R(x,y,w,h,0x293334);int n=(int)(w*Math.Min(1,Math.Max(0,value)));
  R(x,y,n,h,c);R(x,y,n,1,Lift(c,37));
  for(int j=1;j<cuts;j++)R(x+w*j/cuts,y,1,h,Ink);
 }
 void Hud(){
  R(0,0,640,32,Ink);R(0,31,640,1,0x404c4d);
  R(12,6,3,9,Red);R(9,9,9,3,Red);L(10,25,14,18,Yellow,2);L(14,25,18,18,Yellow,2);
  Segments(25,6,108,8,hp/p.MaxHp,hp>p.MaxHp*.25f?Red:Pink,10);
  Segments(25,19,108,5,st/p.MaxSt,0x73ad9d,5);
  T(139,7,((int)Math.Ceiling(hp)).ToString(),White);T(139,18,((int)st).ToString(),Silver);
  R(167,5,1,21,Shade);T(177,6,"LVL "+p.level,Paper);Segments(177,19,58,4,(float)p.xp/p.Need,Golden,1);
  R(246,0,148,30,0x131e21);R(246,30,148,2,0x744132);
  if(InPassage){
   C(320,6,"TO "+Book.Dept[passage.area],Silver);C(320,18,Room.Routes[passage.art],routeColors[passage.art]);
  }else{
   C(320,5,"DEPTH "+room.number.ToString("00"),White);C(320,17,Timer(),Silver);
  }
  T(408,6,"CHAOS",Silver);T(471,6,Math.Min(100,(int)(elapsed/6))+"%",elapsed>=600?Pink:White);
  Segments(408,19,88,5,elapsed/600,Red,8);R(515,5,1,21,Shade);
  Coin(541,15);T(557,9,p.cash.ToString(),Yellow,p.cash<1000000?2:1,1);
  R(0,325,640,35,Ink);R(0,325,640,1,0x485453);R(0,326,3,34,Golden);
  R(9,329,27,27,Plum);Tool(22,342,p.hand.id);
  T(44,332,Book.W[p.hand.id].name,White);T(44,346,p.hand.id==0?"UNARMED":p.hand.hp+" / "+Book.W[p.hand.id].wear,p.hand.hp<5&&p.hand.id!=0?Red:Silver);
  R(128,331,1,23,Shade);T(139,332,"TAB   BAG "+bag.Count,Mint);T(139,346,"SAFE  "+p.parcel.Count,Silver);
  R(213,331,1,23,Shade);R(492,331,1,23,Shade);
  T(506,332,"Q EQUIP    F HEAL",Paper);T(506,346,"R REPAIR   KITS "+p.kits,Silver);
  var boss=room.npcs.Find(m=>m.type>=7&&m.hp>0);
  if(boss!=null){C(348,332,Book.Names[boss.type]+(boss.phase?" / PHASE 2":""),Pink);Segments(240,345,216,6,(float)boss.hp/boss.max,Red,6);}
  else if(noticeTTL<=0){
   if(InPassage){C(346,332,"WASD   MOVE THROUGH PASSAGE",White);C(346,346,"TURN BACK BEFORE THE NEXT ROOM",Silver);}
   else{C(346,332,"LMB STRIKE   RMB HEAVY   M MAP",White);C(346,346,"SPACE  DODGE    E  USE",Silver);}
  }
 }
 string Timer()=>((int)elapsed/60).ToString("00")+":"+((int)elapsed%60).ToString("00");
}
}
