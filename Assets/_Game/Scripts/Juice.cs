using System;
using System.Collections.Generic;
namespace Bablo {
public partial class Game {
 public int combo,bestCombo;
 public float chainTime,dashBuffer,useBuffer;
 int swingHand=1;
 bool crit;
 float pulse,comboPunch,levelBanner,coinPunch,speedRush,trailTimer,wordTime;
 V impactSpot;
 Random visual=new Random(416);
 enum Bit {Drop,Chunk,Eye,Bone,Star,Chip,Spark,Money,Wave}
 struct Piece {
  public V p,v,origin;
  public float h,vh,age,life,angle;
  public int size,color,bounces;
  public Bit bit;
 }
 struct InkSpot {public int x,y,size,color;}
 struct Caption {public V p,v;public float age,life;public int color;public bool comic;public string text;}
 readonly Piece[] bitsFx=new Piece[520];
 readonly InkSpot[] stains=new InkSpot[460];
 readonly V[] trail=new V[8];
 readonly List<Caption> words=new List<Caption>(18);
 int firstBit,firstSpot,trailCount;
 static readonly int[] gore={0x6c140e,0xb32118,0xed2517,0xf44426,0x911d15};
 static string[] bangs={"BAM!","WHAM!","KRAK!","BONK!","POW!"};
 static string[] crush={"SPLAT!","KABOOM!","SMASH!","CRUNCH!"};
 void ResetShow(){combo=bestCombo=0;chainTime=levelBanner=coinPunch=comboPunch=0;visual=new Random(seed^0x2d99);ClearRoomFx();}
 void ClearRoomFx(){
  Array.Clear(bitsFx,0,bitsFx.Length);Array.Clear(stains,0,stains.Length);
  firstBit=firstSpot=trailCount=0;words.Clear();pulse=speedRush=wordTime=dashBuffer=useBuffer=0;
 }
 void Word(V pos,string msg,int col,bool balloon=true){
  if(words.Count>16)words.RemoveAt(0);
  words.Add(new Caption{p=pos,v=new V(visual.Next(-32,33),balloon?-44:-87),life=balloon?.5f:.54f,text=msg,color=col,comic=balloon});
 }
 void SpawnBit(Bit kind,V pos,V velocity,float ha,float va,int size,int color,float life){
  bitsFx[firstBit]=new Piece{bit=kind,p=pos,origin=pos,v=velocity,h=ha,vh=va,life=life,size=size,color=color,angle=(float)visual.NextDouble()*6.28f};
  firstBit=(firstBit+1)%bitsFx.Length;
 }
 void Paint(V pos,int radius,int c){
  if(opt.noBlood||pos.y<90||pos.y>311||pos.x<23||pos.x>618)return;
  stains[firstSpot]=new InkSpot{x=(int)pos.x,y=(int)pos.y,size=radius,color=c};
  firstSpot=(firstSpot+1)%stains.Length;
 }
 void Spill(V pos,V away,bool slam,bool kill){
  if(opt.noBlood)return;
  int n=(kill?33:slam?17:9)/(opt.lowFx?3:1);
  Paint(pos,kill?17:slam?9:5,gore[0]);
  for(int i=0;i<n;i++){
   V dir=V.Polar((float)visual.NextDouble()*6.28f),vel=(dir*(kill?1.15f:.77f)+away*.92f)*visual.Next(46,189);
   int col=gore[visual.Next(5)],size=visual.Next(1,kill?6:4);
   Paint(pos+vel*.12f,size+1,col);
   SpawnBit(Bit.Drop,pos,vel,visual.Next(10,32),visual.Next(12,kill?230:130),size,col,.83f);
  }
  if(kill)for(int i=0;i<(opt.lowFx?3:10);i++){
   V vel=V.Polar(i*2.39f)*visual.Next(57,163)+away*47;
   SpawnBit(i==0||i==4?Bit.Eye:i%3==0?Bit.Bone:Bit.Chunk,pos,vel,18,visual.Next(125,261),visual.Next(3,6),gore[visual.Next(1,5)],1.35f);
  }
 }
 void Impact(Mob m,int damage,bool credit){
  bool kill=m.hp<=0,slam=credit&&(heavy||crit);
  V away=credit?(m.pos-player).Unit:new V(0,-1);
  Spill(m.pos,away,slam,kill);
  V at=m.pos-new V(0,23);
  if(opt.numbers)Word(m.pos-new V(visual.Next(-20,21),55),damage.ToString()+(credit&&crit?"!":""),slam?Yellow:White,false);
  int count=(kill?19:slam?14:7)/(opt.lowFx?2:1);
  for(int i=0;i<count;i++){
   V v=V.Polar(i*2.399f)*visual.Next(72,slam?280:199);
   SpawnBit(i%4==0?Bit.Star:Bit.Spark,at,v,0,0,visual.Next(2,5),i%3==0?Snow:Yellow,i%4==0?.33f:.2f);
  }
  if(credit){
   impactSpot=at;pulse=kill?.175f:slam?.13f:.076f;
   if(kill){Sfx(9);freeze=Math.Max(freeze,m.type>=7?.065f:.033f);shake=Math.Max(shake,.19f);}
   else if(slam)Sfx(8);
   if((kill||slam||combo%4==0)&&wordTime<=0){
    var set=kill&&!opt.noBlood?crush:bangs;
    Word(at+new V(away.x>=0?43:-43,-17),credit&&crit?"CRIT!":set[visual.Next(set.Length)],kill?Yellow:Mint);
    wordTime=.23f;
   }
  }
 }
 void Chain(Mob m){
  combo++;chainTime=2.35f;comboPunch=.19f;bestCombo=Math.Max(bestCombo,combo);
  if(m.hp<=0){st=Math.Min(p.MaxSt,st+12);Sfx(20+Math.Min(combo/2,7));}
  if(combo%5!=0)return;
  int pay=Math.Min(combo*2,50);p.cash+=pay;st=Math.Min(p.MaxSt,st+22);
  CoinRush(m.pos,pay);Reward(player,Yellow);Sfx(20+Math.Min(7,combo/5+2));
  Tell("X"+combo+" combo    +"+pay+" B    +22 ST");
 }
 void Shatter(V at){
  for(int k=0;k<(opt.lowFx?4:14);k++)SpawnBit(Bit.Chip,at,V.Polar(k*2.38f)*visual.Next(40,140),12,visual.Next(30,170),4,k%2==0?Paper:Golden,.7f);
 }
 void Reward(V at,int c){
  SpawnBit(Bit.Wave,at,new V(),0,0,34,c,.25f);
  for(int j=0;j<(opt.lowFx?3:10);j++)SpawnBit(Bit.Star,at,V.Polar(j*.6283f)*visual.Next(42,100),19,0,3,j%2==0?c:Snow,.38f);
 }
 void CoinRush(V from,int value){
  coinPunch=.28f;
  for(int k=0;k<(opt.lowFx?1:Math.Min(8,2+value/5));k++)
   SpawnBit(Bit.Money,from,new V(visual.Next(-135,136),-visual.Next(75,163)),0,0,4,Yellow,.43f+.037f*k);
 }
 void StartDash(){
  speedRush=.22f;trailTimer=0;trailCount=0;
  SpawnBit(Bit.Wave,player,new V(),0,0,27,Mint,.2f);
 }
 void RecordTrail(float dt){
  trailTimer-=dt;if(trailTimer>0)return;trailTimer=.023f;
  if(trailCount>=trail.Length){Array.Copy(trail,1,trail,0,trail.Length-1);trailCount--;}
  trail[trailCount++]=player;
 }
 void TickShow(float dt){
  pulse-=dt;wordTime-=dt;comboPunch-=dt;levelBanner-=dt;coinPunch-=dt;speedRush-=dt;
  if((chainTime-=dt)<=0)combo=0;
  if(freeze<=0)dashBuffer=Math.Max(0,dashBuffer-dt);
  for(int i=words.Count-1;i>=0;i--){
   var w=words[i];w.age+=dt;
   if(w.age>w.life){words.RemoveAt(i);continue;}
   w.p+=w.v*dt;w.v.y+=98*dt;words[i]=w;
  }
  float d=Math.Min(.05f,dt);
  for(int i=0;i<bitsFx.Length;i++){
   ref Piece a=ref bitsFx[i];
   if(a.life==0)continue;
   a.age+=dt;if(a.age>=a.life){a.life=0;continue;}
   float t=a.age/a.life;
   if(a.bit==Bit.Money){
    float u=t*t; a.p=a.origin*(1-u)+new V(541,15)*u+a.v*(t*(1-t)*2.1f);
    continue;
   }
   a.p+=a.v*d;a.angle+=d*10;
   if(a.bit==Bit.Spark||a.bit==Bit.Wave||a.bit==Bit.Star)continue;
   a.h+=a.vh*d;a.vh-=750*d;
   if(a.h<0){
    if(a.bit==Bit.Drop){Paint(a.p,a.size,a.color);a.life=0;continue;}
    a.h=0;
    if(a.bounces++<2){a.vh*=-.39f;a.v=a.v*.61f;}
    else{a.vh=0;a.v=new V();}
   }
  }
 }
 void DrawStains(){
  if(opt.noBlood)return;
  foreach(var s in stains)if(s.size>0){
   Oval(s.x,s.y,s.size,(s.size+1)/2,s.color);
   if(s.size>5){Oval(s.x-2,s.y-2,s.size-4,(s.size-3)/3,gore[1]);R(s.x-4,s.y-3,4,1,0xf44b34);}
  }
 }
 void DrawTrail(){
  if(speedRush<=0||opt.lowFx)return;
  for(int j=0;j<trailCount;j++){
   V pt=trail[j];
   int x=(int)pt.x,y=(int)pt.y;
   for(int k=0;k<4;k++){
    int u=x+((j*7+k*11)%21)-10,v=y-8-k*12;
    L(u,v,u-(int)dash.x*25,v-(int)dash.y*25,k==1?White:Mint,2);
   }
   if((j&1)==0){Ring(x,y-38,13,12,Mint);Ring(x,y-16,9,10,Blue);}
  }
 }
 void OutlineText(int x,int y,string text,int color,int size){
  C(x-1,y,text,Ink,size);C(x+1,y,text,Ink,size);C(x,y-2,text,Ink,size);C(x,y+2,text,Ink,size);C(x,y,text,color,size);
 }
 void Comic(int x,int y,string text,int c,int s){
  int w=text.Length*s*3+7,h=s*4+3;
  for(int j=-h;j<=h;j++){
   int u=j/3,k=(j*31+41)%7;
   R(x-w-u-4-k,y+j,2*w+8+k,1,Ink);
   if(Math.Abs(j)<h-1)R(x-w-u,y+j,2*w+2+k,1,DarkRed);
   if(j%4==0)R(x-w-u-11,y+j,10,1,Red);
  }
  OutlineText(x,y-3*s-1,text,c,s);
 }
 void DrawShow(){
  if(pulse>0){
   float power=pulse/.175f;
   int x=(int)impactSpot.x,y=(int)impactSpot.y;
   for(int j=0;j<(opt.lowFx?4:15);j++){
    V dir=V.Polar(j*2.4f);
    V a=impactSpot+dir*((1-power)*22+6),b=a+dir*((j%3==0?48:26)*power);
    L((int)a.x,(int)a.y,(int)b.x,(int)b.y,j%3==0?Yellow:Snow,(int)(power*4)+1);
   }
   if(power>.54f){Oval(x,y,9,8,Yellow);Shine(x,y,3);}
  }
  foreach(var a in bitsFx){
   if(a.life<=0)continue;
   float t=a.age/a.life;
   int x=(int)a.p.x,y=(int)(a.p.y-a.h),r=a.size;
   if(x<0||x>640||y<30||y>320)continue;
   if(opt.noBlood&&a.bit<=Bit.Bone)continue;
   switch(a.bit){
    case Bit.Drop:
     L(x,y,x-(int)(a.v.x*.024f),y-(int)((a.v.y-a.vh)*.024f),a.color,r);
     Oval(x,y,r,r,a.color);if(r>=3)R(x-1,y-2,2,1,Pink);break;
    case Bit.Bone:
     V q=V.Polar(a.angle)*6;
     for(int k=3;k>=2;k--){
      int col=k==3?DarkRed:White;
      L(x-(int)q.x,y-(int)q.y,x+(int)q.x,y+(int)q.y,col,2*k-1);
      for(int end=-1;end<=1;end+=2)for(int side=-1;side<=1;side+=2)
       Oval(x+(int)(q.x*end+side*q.y*.36f),y+(int)(q.y*end-side*q.x*.36f),k,k,col);
     }break;
    case Bit.Eye:
     Oval(x,y,6,6,Ink);Oval(x,y,5,5,Snow);Oval(x+(int)(Math.Sin(a.angle)*2),y,3,3,Blue);Oval(x+1,y-1,2,2,Ink);R(x+1,y-2,1,1,Snow);break;
    case Bit.Chunk:
     Oval(x,y,r+2,r+1,gore[0]);Oval(x,y-1,r+1,r,a.color);R(x-2,y-3,r,2,Pink);R(x+1,y+1,3,2,DarkRed);break;
    case Bit.Chip:L(x,y,x+(int)(Math.Sin(a.angle)*7),y+(int)(Math.Cos(a.angle)*7),a.color,4);break;
    case Bit.Spark:
     L(x,y,x-(int)(a.v.x*.055f*(1-t)),y-(int)(a.v.y*.055f*(1-t)),a.color,t>.55f?1:3);break;
    case Bit.Star:
     int z=(int)(r*(1-t))+1;R(x-z,y,2*z+1,1,a.color);R(x,y-z,1,z*2+1,a.color);if(z>=3)R(x-1,y-1,3,3,Snow);break;
    case Bit.Money:
     int w=1+(int)(Math.Abs(Math.Sin(a.angle+12*t))*4);Oval(x,y,w+1,6,Ink);Oval(x,y,w,5,Yellow);R(x-1,y-3,2,5,White);break;
    case Bit.Wave:
     int rad=3+(int)(t*r);Ring(x,y,rad,rad/2,a.color);break;
   }
  }
  foreach(var a in words){
   int x=(int)Math.Min(580,Math.Max(60,a.p.x)),y=(int)Math.Max(58,a.p.y);
   if(a.comic){if(!opt.lowFx)Comic(x,y,a.text,a.color,a.age<.35?2:1);}
   else OutlineText(x,y-9,a.text,a.color,a.age<.12f?3:a.age<.39f?2:1);
  }
 }
 void Sweep(int x,int y,int sign){
  float angle=(float)Math.Atan2(direction.y,direction.x),arc=(strike.arc+(heavy?36:0))*.008727f;
  float reach=strike.reach+(heavy?18:5);
  float progress=wind>0?0:1-slash/(heavy?.155f:.117f);
  float head=wind>0?0:Math.Min(1,progress*1.65f+.14f);
  int tone=heavy?Golden:Green;
  for(int k=0;k<=68;k++){
   float t=k/68f;V radial=V.Polar(angle+swingHand*(arc*(2*t-1)));
   int u=x+(int)(radial.x*reach),v=y-16+(int)(radial.y*reach);
   if(wind>0){if(k%5==0)R(u,v,2,2,heavy?Yellow:White);continue;}
   if(t>head||t<progress-.24f)continue;
   int thickness=2+(int)((heavy?13:8)*(1-progress)*(.45+.55*Math.Sin(t*3.1416)));
   L(u,v,u-(int)(radial.x*thickness),v-(int)(radial.y*thickness),tone,3);
   R(u-1,v-1,4,4,heavy?Yellow:Mint);R(u,v,2,2,Snow);
   if(k%2==0&&heavy)R(u+(int)(radial.x*6),v+(int)(radial.y*6),2,2,White);
  }
  V d=V.Polar(angle+swingHand*arc*(head*2-1))*(reach*.72f);
  Tool(x+(int)d.x,y-17+(int)d.y,Array.IndexOf(Book.W,strike),sign);
 }
 void ComboMeter(){
  if(combo>=2&&!InPassage){
   int c=combo>=10?Pink:combo>=5?Yellow:Mint;
   Box(250,4,140,24,Plum,Ink,2);
   C(320,6,"X"+combo+" COMBO",c,2,comboPunch>.09f?1:0);
   Bar(257,23,126,3,chainTime/2.35f,c);
  }
  if(levelBanner>0)Tag(320,52,"LEVEL UP   +1 SP",Yellow);
  if(coinPunch>0){Ring(541,15,9+(int)(10*(1-coinPunch/.28f)),10,Yellow);Shine(548,8);}
 }
}
}
