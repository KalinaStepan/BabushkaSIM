using System;
namespace Bablo {
public partial class Game {
 // All actors use a 64-pixel skeleton. Elbows, knees and shoulders follow the stride.
 static readonly int[] jackets={0x384343,0x26373e,0x814029,0x4d4647,0x5b5944,0x955129,0x344653,0x263740,0x302c33};
 static readonly int[] clothHi={0x758380,0x546674,0xbc6c44,0x837075,0x85836c,0xcc8140,0x536e76,0x51616a,0x635459};
 void Human(int x,int y,int type,bool left,float step,float attack=0,bool flash=false,int s=2){
  bool boss=type>=7,grandma=type==0||type==3,uniform=type>=6;
  int sign=left?-1:1;
  int stride=(int)(Math.Sin(step)*6),bounce=(int)(Math.Abs(Math.Sin(step))*2);
  int top=y-32*s-bounce*s/2+(grandma?2:0);
  int U(int i)=>x+sign*i*s/2;
  int Vv(int i)=>top+i*s/2;
  int K(int i)=>Math.Max(1,i*s/2);
  void A(int u,int v,int w,int h,int color){R(U(left?u+w:u),Vv(v),K(w),K(h),color);}
  void Pen(int u,int v,int xx,int yy,int width,int c){L(U(u),Vv(v),U(xx),Vv(yy),c,K(width));}
  void O(int a,int b,int w,int h,int c){Oval(U(a),Vv(b),K(w),K(h),c);}
  int baseColor=flash?Paper:jackets[type],shine=flash?Snow:clothHi[type],shadow=flash?Silver:Lift(baseColor,-24);
  int skin=flash?Snow:type==2?0xb67550:0xcf936d,lit=flash?Snow:type==2?0xd89865:0xe9ba8a,skinLow=flash?Paper:0x794736;
  int waist=boss?12:type==2||type==4?9:7,shoulder=boss?14:grandma?8:9;
  int headX=grandma?4:2;
  for(int j=-1;j<=1;j+=2){
   int hip=4*j,knee=hip+2+j*stride/2,toe=j*6+j*stride;
   int heel=61+bounce-Math.Max(0,j*stride)/2;
   Pen(hip,36,knee,49,10,Ink);Pen(knee,49,toe,heel,8,Ink);
   Pen(hip,37,knee,49,7,j<0?0x1b2629:0x323d40);Pen(knee,48,toe,heel-3,5,j<0?Ink:0x273033);
   Pen(hip+3,39,knee+3,49,1,j<0?0x424e50:0x627073);
   if(type==1)Pen(knee+2,49,toe+2,heel-3,1,Silver);
   A(toe-4,heel-2,9,5,Ink);A(toe+3,heel,4,3,Ink);A(toe-2,heel-2,5,2,0x413731);
   A(toe+1,heel,4,1,0x7d6956);
  }
  // Weighted shoulder, coat hem and side light.
  for(int v=15;v<=40;v++){
   int half=v<21?shoulder-((21-v)*(21-v))/6:waist+(v<25?1:0);
   int shift=(28-v)/5;
   A(shift-half-1,v,half*2+3,1,Ink);
   if(v>15&&v<40){
    A(shift-half,v,2*half+1,1,shadow);A(shift-half/2,v,half+half/2+1,1,baseColor);
    A(shift+half-1,v,2,1,shine);
   }
  }
  if(grandma){
   for(int v=33;v<52;v++){
    int half=8+(v-33)/4;
    A(-half-2,v,half*2+2,1,Ink);
    if(v<50){A(-half-1,v,half*2,1,shadow);A(-half+4,v,half+4,1,baseColor);}
   }
   for(int q=-8;q<8;q+=4)Pen(q,37,q-2,49,1,0x232e31);
   Pen(-4,20,2,31,2,shine);Pen(7,22,2,30,1,0x8e998a);
   A(1,29,1,17,0x161d21);for(int a=0;a<4;a++)A(2,30+4*a,1,1,Paper);
   A(-11,46,19,1,0x646e60);A(-8,39,5,2,0x18272a);
   Pen(-7,21,6,36,3,0x271f1a);Pen(-6,21,6,35,1,0x976138);
   A(3,34,10,10,Ink);A(4,35,8,7,0x593326);A(4,35,8,3,0x955335);A(7,37,2,2,Yellow);
  }else if(uniform){
   A(-waist,21,waist*2,15,0x182329);A(-waist+1,22,waist*2-2,12,0x313d40);
   Pen(-shoulder+3,18,-6,32,3,Ink);Pen(shoulder-1,18,6,32,3,Ink);
   for(int j=-1;j<=1;j+=2){A(6*j-2,30,5,6,Ink);A(6*j-2,30,5,2,Steel);}
   A(-waist-1,36,2*waist+2,3,Ink);A(-3,36,5,2,Steel);
   A(-5,24,11,4,Ink);A(-4,25,9,2,type==8?Red:Yellow);
   if(type==8){A(-1,20,2,16,DarkRed);A(-10,30,21,1,0x8a4140);}
  }else{
   A(0,20,2,20,shadow);A(2,21,1,16,shine);A(-waist,35,waist*2,3,Ink);
   A(0,35,4,2,0x9d8b63);
   if(type==1){A(-7,23,15,2,Paper);A(-6,26,13,1,Silver);}
   if(type==5){A(-5,21,10,22,0x532723);A(-4,23,8,12,0x843832);A(2,24,5,3,Paper);}
   if(type==4){A(-5,22,9,8,0x79735c);Pen(-4,20,1,29,2,Wood);}
  }
  for(int j=-1;j<=1;j+=2){
   int dx=j*shoulder,elbow=dx+j*3-j*stride/2,hand=dx-j*stride;
   int ey=29+(j==1?-(int)(attack*6):0),hy=37;
   if(j==1){
    elbow+=(int)(attack*5);hand+=4+(int)(attack*10);hy-=(int)(attack*18);
    if(type==0||type==1)hy-=4;
   }
   Pen(dx,21,elbow,ey,9,Ink);Pen(elbow,ey,hand,hy,8,Ink);
   Pen(dx,21,elbow,ey,6,j<0?shadow:baseColor);Pen(elbow,ey,hand,hy-1,5,baseColor);
   Pen(dx+j*2,19,elbow+j*2,ey-1,1,shine);
   A(dx-2,22,5,2,uniform?type==8?Red:Golden:type==1?Silver:shine);
   O(hand,hy,4,4,Ink);O(hand,hy,2,3,uniform?0x323a3e:skinLow);A(hand-1,hy-2,4,2,uniform?Steel:lit);
   if(type==1)Pen(dx+1,20,elbow+1,ey-1,1,White);
   if(j==1&&uniform){Pen(hand,hy+2,hand+4,hy-15,4,Ink);Pen(hand+1,hy-3,hand+4,hy-14,1,Steel);}
  }
  // Small offset skull, angular nose, hard brow and weathered fabric.
  x+=headX*sign*s/2;
  int scarf=type==0?0xac2920:0x57494b,fold=type==0?0x611b1e:0x382d36;
  if(grandma){
   int flap=(int)(Math.Sin(step)*3);
   Pen(-4,16,-14,22,6,Ink);Pen(-14,22,-19,30+flap,4,Ink);
   Pen(-4,16,-14,22,4,fold);Pen(-14,22,-19,29+flap,2,scarf);
   Pen(-14,21,-20,22+flap,2,scarf);
   O(-2,10,11,11,Ink);O(-2,10,10,10,fold);O(-3,8,9,8,scarf);
   Pen(-10,5,-4,1,2,type==0?0xf05a36:0x9c806d);
   for(int q=0;q<4;q++)A(-10+q*4,5+q%2,1,2,0xe29b55);
   Pen(-9,9,-7,15,2,type==0?0xe13f2e:0xa27d6b);
  }
  O(1,11,8,9,Ink);O(1,11,7,8,skinLow);O(3,11,5,7,skin);
  A(1,9,7,4,lit);A(6,12,3,2,skinLow);A(7,12,2,1,lit);
  A(4,15,4,1,Ink);A(3,16,3,1,lit);
  if(grandma){
   Pen(-5,11,-2,6,3,Silver);Pen(-2,6,4,4,3,White);
   Pen(4,4,7,7,2,Silver);A(-5,11,2,4,White);
   A(-3,10,12,1,Ink);A(-1,10,5,4,Ink);A(5,10,4,4,Ink);
   A(0,11,3,2,Steel);A(6,11,2,2,Steel);A(1,11,2,1,Snow);A(7,11,1,1,Snow);
   Pen(-2,8,3,9,1,Ink);A(5,8,3,1,White);A(1,14,2,1,skinLow);
   Pen(-8,15,-1,20,6,Ink);Pen(-8,15,-1,20,4,scarf);Pen(-1,20,6,18,4,fold);
   Pen(-4,18,2,21,1,type==0?0xf76a3d:0x978975);
   if(type==0)A(-4,1,7,1,Red);
  }else{
   int hair=type==4?Silver:type==5?0x4e261f:0x392c27;
   if(type!=4){O(0,6,8,5,Ink);A(-7,4,12,5,hair);A(-6,3,10,2,Lift(hair,24));}
   A(-6,7,3,7,hair);A(-5,11,2,3,skin);
   Pen(0,9,4,10,2,Ink);A(6,9,2,2,Ink);A(2,11,2,1,White);
   if(type==4||type==2){A(-3,15,6,3,hair);A(0,17,7,2,hair);A(2,14,6,1,hair);}
   if(uniform||type==1||type==5){
    int hat=type==5?DarkRed:type==1?0x1c2429:0x2d3e44;
    O(-1,6,9,7,Ink);O(-1,6,8,6,hat);A(-8,6,17,3,Ink);
    A(-7,4,14,2,type==5?Red:type==1?Silver:Steel);A(0,7,12,2,Ink);
    if(uniform){
     A(-5,9,14,4,Ink);A(-2,10,9,1,type==8?Red:Blue);A(4,10,2,1,White);
     A(-4,14,12,6,0x171f23);A(2,15,6,2,Steel);A(-9,8,3,7,Steel);
    }
    if(type==8){A(-7,-1,12,3,DarkRed);A(0,1,3,4,Red);}
   }
  }
 }
 void Tool(int x,int y,int id,int sign=1,int s=1){
  void A(int u,int v,int w,int h,int c){R(x+(sign>0?u:-u-w)*s,y+v*s,w*s,h*s,c);}
  void B(int u,int v,int w,int h,int c){A(u-1,v-1,w+2,h+2,Ink);A(u,v,w,h,c);}
  if(id==0){B(-5,-6,10,10,0xef976e);A(-4,-6,7,5,Paper);A(-1,-2,7,3,0xfabe7c);for(int k=-4;k<3;k+=3)A(k,-6,1,3,Wood);return;}
  if(id==2){
   L(x-sign*6*s,y+9*s,x+sign*3*s,y-2*s,Ink,5*s);L(x-sign*6*s,y+9*s,x+sign*3*s,y-2*s,Wood,2*s);
   x+=3*s*sign;y-=5*s;Oval(x,y,9*s,9*s,Ink);Oval(x,y,8*s,8*s,Steel);Oval(x,y,7*s,7*s,Plum);Oval(x,y,5*s,5*s,Shade);
   A(-4,-6,6,1,White);A(-6,-5,2,2,Silver);return;
  }
  if(id==5){A(-5,3,10,6,Ink);A(-4,4,8,4,Blue);Oval(x,y-3*s,6*s,9*s,Ink);Oval(x,y-3*s,5*s,8*s,Green);A(0,-9,4,11,Mint);A(-2,-8,3,3,White);A(-2,-8,2,2,Ink);A(-4,-4,6,1,Teal);return;}
  if(id==9){B(-4,-9,8,8,Wood);A(-3,-8,6,7,Ink);B(-9,-4,18,11,DarkRed);A(-8,-3,16,5,Red);A(-2,0,4,3,Yellow);return;}
  if(id==10){B(-4,-9,9,16,0xd86062);B(-5,-6,11,8,Pink);A(-3,-4,8,2,White);return;}
  if(id==1){B(-2,-4,4,8,Steel);for(int k=-4;k<=3;k+=7){B(k,-10,2,6,Silver);B(k,1,2,8,Red);}A(-1,-2,2,2,Ink);return;}
  if(id==4){B(-4,-11,8,20,Golden);A(-3,-11,5,18,Yellow);for(int k=-8;k<6;k+=5)A(-4,k,5,2,Wood);return;}
  B(-1,-12,2,22,Golden);
  if(id==3){B(-4,-9,8,15,0xc86d43);A(-3,-8,2,13,Paper);}
  if(id==6){B(-5,-10,10,6,Red);B(-7,-12,14,2,DarkRed);}
  if(id==7){B(-3,-11,6,16,Blue);A(-4,0,8,5,Teal);B(-3,9,4,2,Golden);}
  if(id==8){B(-6,-13,12,8,Yellow);for(int k=-5;k<6;k+=3)A(k,-13,1,7,Golden);A(-6,-7,12,2,DarkRed);}
  if(id>=11&&id<=20){B(-7,-9,14,17,0xab5982);C(x,y-6,"?",White,2);}
  if(id==21||id==23||id==24){B(-6,-7,12,14,Red);A(-6,-7,12,2,Silver);A(-6,5,12,2,Silver);A(-6,-2,12,4,Yellow);}
  if(id==22){B(-8,-6,16,12,White);A(-1,-4,3,9,Red);A(-4,-1,9,3,Red);}
 }
}
}
