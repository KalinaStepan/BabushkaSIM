using System;
namespace Bablo {
public partial class Room {
 // Lazily cached floor. At most the current room and its candidates own one.
 public int[] surface;
}
public partial class Game {
 static int Ch(int v)=>v<0?0:v>255?255:v;
 static int Hue(int c,int r,int g,int b)=>Ch(((c>>16)&255)+r)*65536+Ch(((c>>8)&255)+g)*256+Ch((c&255)+b);
 static int Lift(int c,int value)=>Hue(c,value,value,value);
 static int MixColor(int a,int b,int amount){
  int t=256-amount;
  return unchecked((int)0xff000000)|(((a&0xff00ff)*t+(b&0xff00ff)*amount)>>8&0xff00ff)|(((a&0xff00)*t+(b&0xff00)*amount)>>8&0xff00);
 }
 void Pool(int x,int y,int rx,int ry,int col,int strength){
  x+=ox;y+=oy;
  int limX=Math.Min(639,x+rx),limY=Math.Min(359,y+ry);
  for(int j=Math.Max(0,y-ry);j<=limY;j++){
   int a=256-(j-y)*(j-y)*256/(ry*ry);
   if(a<=0)continue;
   int end=(int)Math.Sqrt(a*rx*rx/256);
   int high=Math.Min(x+end,limX);
   for(int i=Math.Max(0,x-end);i<=high;i++){
    int t=a-(i-x)*(i-x)*256/(rx*rx);
    int index=j*640+i;
    frame[index]=MixColor(frame[index],col,t*t*strength>>16);
   }
  }
 }
 void Scar(int x,int y,int w,int h,int count,int tone,int salt){
  uint n=unchecked((uint)(salt*17989+x*1331+y*1297+77));
  for(int i=0;i<count;i++){
   n=unchecked(n*1664525u+1013904223u);int xx=(int)((n>>11)%w);
   n=unchecked(n*1664525u+1013904223u);int yy=(int)((n>>12)%h);
   R(x+xx,y+yy,1+(int)((n>>13)&3),1,tone);
  }
 }
 void Stripes(int x,int y,int w,int h,int a,int b){
  R(x,y,w,h,a);
  for(int j=0;j<h;j++)for(int i=x;i<x+w-9;i+=12)R(i+h-j,y+j,5,1,b);
 }
 readonly System.Collections.Generic.Stack<int[]> decks=new System.Collections.Generic.Stack<int[]>(4);
 void PrepareDeck(){
  if(room.surface==null||InPassage||view!=View.Run||!Live)return;
  // Build one nearby floor early, before the camera starts moving across the doorway.
  foreach(var door in room.doors){
   var other=branches[door.id];
   if(other==null||other.surface!=null||(player-door.pos).Len>124)continue;
   var current=room;room=other;
   BakeDeck();room=current;break;
  }
 }
 void BakeDeck(){
  int sx=ox,sy=oy;ox=oy=0;
  var r=new Random(room.seed);
  int pat=room.plan,col=pat==2?0x465d62:pat==4?0x625448:pat==5?0x404b50:pat==0?0x475254:0x575955;
  R(0,0,640,360,col);
  int tw=pat==0||pat==5?62:31,th=pat==4?56:28;
  for(int y=54;y<=324;y+=th)for(int x=-5;x<640;x+=tw){
   int value=Lift(col,r.Next(-7,8));
   R(x,y,tw,th,Lift(value,-24));R(x+1,y+1,tw-1,th-1,value);
   R(x+1,y+1,tw-1,1,Lift(value,14));R(x+1,y+1,1,th-1,Lift(value,6));
   if(pat==5||pat==0||pat==6){
    for(int k=0;k<4;k++)R(x+3+k%2*(tw-7),y+3+k/2*(th-7),2,2,Plum);
    if(r.Next(3)==0)for(int k=0;k<tw-14;k+=5)L(x+6+k,y+15,x+10+k,y+12,Lift(value,-14));
   }
   for(int k=0;k<r.Next(3,10);k++){
    int u=r.Next(tw),v=r.Next(th);
    R(x+u,y+v,r.Next(1,6),1,Lift(value,r.Next(-15,12)));
   }
   if(r.Next(11)==0){
    int u=x+r.Next(8,tw-7),v=y+2;
    for(int k=0;k<5;k++){int a=r.Next(-5,5);L(u,v,u+a,v+4,Lift(value,-27));u+=a;v+=4;}
   }
  }
  for(int j=0;j<21;j++){
   int x=r.Next(14,626),y=r.Next(92,310),n=r.Next(6,39);
   Pool(x,y,n*2,n,0x151b17,r.Next(25,92));
   for(int a=0;a<7;a++)R(x+r.Next(-n,n),y+r.Next(-n/2,n/2),r.Next(1,5),1,Lift(col,-30));
  }
  for(int j=0;j<11;j++){
   int x=r.Next(35,605),y=r.Next(96,310);
   R(x+2,y+2,9,6,0x303636);R(x,y,8,7,0x9e9a80);R(x+1,y+1,5,1,0x585443);R(x+1,y+3,4,1,Steel);
  }
  if(pat==4||pat==0||pat==5||pat==6){
   for(int n=0;n<2;n++){
    int y=167+n*72;
    R(12,y,616,2,0xa37c45);R(12,y+4,616,1,0x8c704a);
    for(int x=23;x<606;x+=23)R(x,y+7,11,2,0xb4915d);
    Scar(15,y,607,9,185,col,n);
   }
  }else{
   Ring(320,199,78,53,Lift(col,16));Ring(320,199,73,49,Lift(col,12));
   C(320,180,room.number.ToString("00"),Lift(col,21),5,2);Scar(271,175,95,43,165,col,3);
  }
  for(int x=50;x<638;x+=134){
   Pool(x,148,114,182,pat==2?0xb5e0dc:0xe9eace,65);
   for(int i=0;i<45;i++){
    int dy=r.Next(120,310);int q=r.Next(-23,23)+(dy-120)/5;
    R(x+q,dy,r.Next(1,8),1,Lift(col,r.Next(20,46)));
   }
  }
  uint noise=(uint)room.seed;
  for(int j=32;j<325;j++)for(int i=0;i<640;i++){
   noise=unchecked(noise*1664525u+1013904223u);
   int n=j*640+i;
   int grain=(int)(noise>>28)-8;
   int light=grain-((i-320)*(i-320)/7800)-(j-174)*(j-174)/1200;
   if(j<110)light-=Math.Min(26,110-j);
   if(i<37||i>603)light-=Math.Max(0,Math.Abs(i-320)-283)/2;
   frame[n]=unchecked((int)0xff000000)|Hue(frame[n],light-4,light,light+1);
  }
  room.surface=decks.Count==0?new int[640*293]:decks.Pop();Array.Copy(frame,32*640,room.surface,0,room.surface.Length);
  ox=sx;oy=sy;
 }
 void Deck(){
  if(room.surface==null)BakeDeck();
  if(ox==0&&oy==0)Array.Copy(room.surface,0,frame,32*640,room.surface.Length);
  else{
   int l=Math.Max(0,-ox);
   for(int i=0;i<293;i++)Array.Copy(room.surface,640*i+l,frame,(i+32+oy)*640+ox+l,640-Math.Abs(ox));
  }
 }
 void Bulkwall(int x,int y,int w,int h,int c){
  R(x,y,w,h,Ink);R(x+1,y+2,w-2,h-4,c);R(x+1,y+2,w-2,1,Lift(c,29));
  R(x+1,y+h-5,w-2,3,Lift(c,-17));Scar(x+2,y+4,w-5,h-8,w/3,Lift(c,-13),x);
 }
 void Lamp(int x,int y,int w,int c){
  Box(x-2,y-2,w+4,7,0x344246,Ink,2);R(x,y,w,3,c);R(x+1,y,w-2,1,Snow);
  Pool(x+w/2,y+1,w,18,c,49);
 }
}
}
