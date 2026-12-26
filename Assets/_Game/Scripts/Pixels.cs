using System;
using System.Collections.Generic;
namespace Bablo {
public partial class Game {
 public const int Width=640,Height=360;
 public readonly int[] frame=new int[Width*Height];
 const int Ink=0x0b1115,Plum=0x172125,Shade=0x293638,Wood=0x65402c,Red=0xe53a27,DarkRed=0x8e211c,
  Pink=0xff7760,Yellow=0xf5b54d,Golden=0xb36a2d,White=0xf0ebd8,Paper=0xd5c7a6,Snow=0xffffef,
  Mint=0x8aceb7,Green=0x337560,Teal=0x213f43,Steel=0x58686a,Silver=0xa4afaa,Blue=0x76adbd,Dark=0x060b0e;
 int ox,oy;
 void R(int x,int y,int w,int h,int c){
  x+=ox;y+=oy;if(x<0){w+=x;x=0;}if(y<0){h+=y;y=0;}
  if(x+w>Width)w=Width-x;if(y+h>Height)h=Height-y;
  if(w<=0||h<=0)return;
  c|=unchecked((int)0xff000000);
  int end=(y+h)*Width+x;
  for(int j=y*Width+x;j<end;j+=Width)for(int i=j;i<j+w;i++)frame[i]=c;
 }
 void Edge(int x,int y,int w,int h,int c,int t=1){R(x,y,w,t,c);R(x,y+h-t,w,t,c);R(x,y,t,h,c);R(x+w-t,y,t,h,c);}
 void Box(int x,int y,int w,int h,int c,int line=Ink,int t=1){R(x-t,y-t,w+2*t,h+2*t,line);R(x,y,w,h,c);}
 void Oval(int x,int y,int rx,int ry,int c){
  if(ry<1){R(x-rx,y,2*rx+1,1,c);return;}
  for(int i=-ry;i<=ry;i++){int w=(int)(rx*Math.Sqrt(1-i*i/(float)(ry*ry))+.4);R(x-w,y+i,2*w+1,1,c);}
 }
 void Ring(int x,int y,int rx,int ry,int c){
  for(float a=0;a<6.284f;a+=.7f/rx)R(x+(int)(rx*Math.Cos(a)),y+(int)(ry*Math.Sin(a)),2,2,c);
 }
 void L(int x,int y,int x2,int y2,int c,int w=1){
  int steps=Math.Max(1,Math.Max(Math.Abs(y2-y),Math.Abs(x2-x)));
  for(int i=0;i<=steps;i++)R(x+(x2-x)*i/steps-w/2,y+(y2-y)*i/steps-w/2,w,w,c);
 }
 void Tint(int x,int y,int w,int h){
  for(int j=y;j<y+h;j++)for(int i=j*Width+x;i<j*Width+x+w;i++)frame[i]=unchecked((int)0xff080d0f)+((frame[i]&0xfcfcfc)>>2);
 }
 static readonly string alphabet="ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789.+-/!?%:<>#[]=,$*'()";
 static readonly string[] glyph={
 "0E11111F111111","1E11111E11111E","0F10101010100F","1E11111111111E","1F10101E10101F","1F10101E101010","0F10101711110F","1111111F111111","1F04040404041F","0702020212120C","11121418141211","1010101010101F","111B1515111111","11191513111111","0E11111111110E","1E11111E101010","0E11111115120D","1E11111E141211","0F10100E01011E","1F040404040404","1111111111110E","111111110A0A04","1111111515150A","11110A040A1111","11110A04040404","1F01020408101F",
 "0E11131519110E","040C140404041F","0E11010204081F","1E01010E01011E","02060A121F0202","1F10101E01011E","0F10101E11110E","1F010204080808","0E11110E11110E","0E11110F01011E","00000000000606","0004041F040400","0000001F000000","01010204081010","04040404040004","0E110102040004","19190204081313","00060600060600","02040810080402","08040201020408","0A0A1F0A1F0A0A","0E08080808080E","0E02020202020E","00001F001F0000","00000000040408","040F140E051E04","00150E1F0E1500","04040800000000","02040808080402","08040202020408"};
 static readonly byte[,] bits=Font();
 static byte[,] Font(){
  var f=new byte[128,7];
  for(int i=0;i<alphabet.Length;i++)for(int j=0;j<7;j++)f[alphabet[i],j]=Convert.ToByte(glyph[i].Substring(j*2,2),16);
  return f;
 }
 void T(int x,int y,string text,int color=White,int s=1,int bold=0){
  foreach(char raw in text){
   int ch=raw>='a'&&raw<='z'?raw-32:raw;
   if(ch<128)for(int j=0;j<7;j++){
    int mask=bits[ch,j];
    if(mask==0)continue;
    for(int k=0;k<5;k++)if((mask&(16>>k))!=0)R(x+k*s,y+j*s,s+bold,s,color);
   }
   x+=6*s;
  }
 }
 void C(int x,int y,string text,int c=White,int s=1,int bold=0)=>T(x-(text.Length*6-1)*s/2,y,text,c,s,bold);
 void Tag(int x,int y,string text,int c=White){
  int w=text.Length*6+10;R(x-w/2-1,y-4,w+2,15,Ink);C(x,y,text,c);
 }
 void Bar(int x,int y,int w,int h,float ratio,int fill){
  Box(x,y,w,h,Shade);int n=(int)(w*Math.Min(1,Math.Max(0,ratio)));R(x,y,n,h,fill);R(x,y,n,1,White);
 }
 void Shine(int x,int y,int k=1){R(x-3*k,y,7*k,k,White);R(x,y-3*k,k,7*k,White);R(x-k,y-k,3*k,3*k,White);}
 void Coin(int x,int y){
  Oval(x,y+1,7,7,Ink);Oval(x,y,6,6,0x7d4920);Oval(x,y-1,5,5,Yellow);
  R(x-3,y-5,5,1,Snow);R(x+2,y,2,3,Golden);T(x-2,y-4,"B",Wood);
 }
 void Doodle(int x,int y,int s,string[] map,int[] colors,bool flip=false){
  for(int j=0;j<map.Length;j++)for(int i=0;i<map[j].Length;i++){
   int c=map[j][i]-'a';if(c>=0)R(x+s*(flip?map[j].Length-1-i:i),y+j*s,s,s,colors[c]);
  }
 }
}
}
