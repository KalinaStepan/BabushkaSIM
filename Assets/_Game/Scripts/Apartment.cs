using System;
namespace Bablo {
public partial class Game {
 static int[] hx={79,198,320,442,558,79,205,435,558};
 static int[] hy={119,119,119,119,119,266,266,266,266};
 static string[] labels={"Bed / Save","Mirror","Market","Pantry","Wardrobe","PC / Shop","Skills","Weapons","Jobs"};
 int nearest=-1;
 void Station(int i){
  Sfx(0);
  if(i==0){if(Save())Tell(files.Guest?"Guest / progress lost on quit":"Game saved / Slot "+p.slot);return;}
  Open(new[]{Panel.None,Panel.Mirror,Panel.Setup,Panel.Pantry,Panel.Locker,Panel.Shop,Panel.Skills,Panel.Showcase,Panel.Tasks}[i]);
 }
 void HubStep(float dt){
  aim=key.mouse-player;
  walking=key.move.Len>.1f;if(walking)walk+=dt*17;
  player+=key.move.Unit*(dt*278);
  player.x=Math.Min(604,Math.Max(36,player.x));player.y=Math.Min(299,Math.Max(125,player.y));
  nearest=-1;float best=72;
  for(int i=0;i<9;i++){
   float d=(new V(hx[i],hy[i])-player).Len;
   if(d<best){nearest=i;best=d;}
  }
  if(key.e&&nearest>=0)Station(nearest);
  if(key.tab)Open(Panel.Locker);
  if(key.quests)Open(Panel.Tasks);
  if(key.enter){Open(Panel.Setup);key.enter=false;}
 }
 int[] flat;
 void BakeFlat(){
  R(0,0,640,360,Dark);
  for(int j=0;j<7;j++)for(int x=0;x<640;x+=24){
   int u=x-(j%2)*12,v=26+13*j;
   int c=Lift(0x444942,(x*11+j*7)%12);
   R(u,v,24,13,0x353934);R(u+1,v,23,12,c);Scar(u+2,v+2,18,8,7,Lift(c,-14),x+j);
  }
  for(int j=0;j<15;j++)for(int i=-1;i<8;i++){
   int c=(j*31+i*7)%6;int x=13+96*i+((j*37)%86),y=111+j*15;
   int tone=Lift(0x4d382b,c*3);
   Box(x,y,95,14,tone,0x191d1b);R(x+1,y+1,91,1,Lift(tone,13));
   R(x+6+c*8,y+5,23,1,Lift(tone,-7));R(x+27+c*9,y+8,35,1,Lift(tone,-9));
   Scar(x+2,y,92,14,25,Lift(tone,-10),y);R(x+3,y+3,1,1,Ink);R(x+91,y+11,1,1,Ink);
  }
  R(0,105,640,9,0x242522);R(0,106,640,2,0x76604a);
  for(int i=0;i<2;i++){
   int x=i==0?130:493;
   R(x,32,8,81,0x292c2a);R(x+1,32,2,81,0x716853);
   for(int k=0;k<3;k++)Box(x-1,45+k*29,10,3,Ink);
   for(int k=0;k<3;k++){R(x+13+k*6,84,5,21,0x2a2e2f);R(x+14+k*6,84,2,19,0x88765e);}
   int u=i==0?238:362;Box(u,46,40,44,0x151f23,Ink,3);
   for(int k=0;k<4;k++){
    R(u+k*10,66-k%2*6,9,24,0x303d43);
    for(int n=0;n<3;n++)R(u+k*10+2,69+n*6,3,3,k==n?0xdf8946:Ink);
   }
   R(u+18,46,4,44,Ink);R(u,61,40,3,Ink);R(u-3,89,46,4,0x827158);
   Pool(u+19,67,61,58,0x6da0a0,60);
  }
  Box(162,157,316,110,0x52241e,0x1d201e,2);
  Edge(165,160,310,104,0x8c5a36,3);Edge(173,168,294,88,0x8f5636,2);
  for(int a=0;a<3;a++)for(int i=0;i<4;i++){
   int x=218+a*102,w=43-8*i,h=31-6*i;
   for(int d=-1;d<=1;d+=2){
    L(x-w,212,x,212+d*h,0x271e1e,5);L(x,212+d*h,x+w,212,0x271e1e,5);
    int color=i%2==0?0x956442:0x772824;
    L(x-w,212,x,212+d*h,color,2);L(x,212+d*h,x+w,212,color,2);
   }
  }
  for(int j=0;j<108;j+=3){R(156,158+j,5,1,Paper);R(479,158+j,5,1,Paper);}
  Scar(166,158,305,106,1100,0x46241d,4);
  for(int i=0;i<9;i++)Pool(hx[i]+7,hy[i]+5,78,25,Dark,218);
  for(int i=0;i<4;i++){
   int u=i*165+64;
   Pool(u,37,150,149,0x161b1f,118);
   Pool(u,326,168,94,0x141b1c,171);
  }
  Pool(320,130,165,155,0xf5ab51,59);
  Pool(320,165,76,114,0xe68c3b,41);
  R(0,31,13,297,Ink);R(627,31,13,297,Ink);
  for(int j=0;j<9;j++){Bulkwall(1,j*33+32,11,33,0x3a3933);Bulkwall(628,j*33+32,11,33,0x3a3933);}
  for(int i=0;i<8;i++)R(24+i*75,36,72,1,0x171b1b);
  flat=(int[])frame.Clone();
 }
 void Apartment(){
  if(flat==null)BakeFlat();else Array.Copy(flat,frame,frame.Length);
  for(int i=0;i<9;i++){
   int x=hx[i],y=hy[i];bool active=panel==Panel.None&&(nearest==i||Over(x-52,y-75,104,97));
   int line=active?Yellow:Ink;
   if(active)Pool(x,y-27,86,78,Yellow,35);
   if(i==0){
    Box(x-42,y-52,84,53,Wood,line,2);Box(x-40,y-42,80,34,0xa7a289);
    Box(x-32,y-40,25,11,Paper);Box(x-35,y-30,70,25,0x374846);
    for(int k=-33;k<32;k+=11)R(x+k,y-29,2,24,0x526561);
    R(x-39,y-8,78,5,0x654432);
    R(x-35,y-17,70,2,0x29302a);Scar(x-33,y-28,62,20,50,0x293435,45);
    Box(x+29,y-54,9,8,0x925c32);R(x+33,y-45,2,6,Ink);Pool(x+34,y-47,35,37,Yellow,86);
   }else if(i==1){
    Box(x-21,y-67,42,66,Wood,line,2);Box(x-16,y-62,32,55,0x415358,Ink,2);
    L(x-13,y-17,x+13,y-43,0x718184,3);L(x-10,y-12,x+11,y-33,Steel,1);
    R(x-25,y-3,50,5,Shade);
   }else if(i==2){
    Box(x-34,y-79,68,80,0x2d251e,line,3);Box(x-29,y-74,58,74,Wood);
    Box(x-24,y-69,48,30,0x382e23);Box(x-24,y-29,48,23,0x382e23);
    Box(x-16,y-62,32,16,Yellow);C(x,y-57,"24/7",Ink);Box(x+19,y-38,5,6,Yellow);
    Scar(x-23,y-28,42,18,36,0x584233,441);
    R(x-27,y-2,54,2,Yellow);Lamp(x-22,y-83,44,0xf3bd68);
    Pool(x,y-60,61,56,0xff9638,46);
   }else if(i==3||i==7){
    Box(x-45,y-59,90,60,Wood,line,2);
    for(int j=0;j<2;j++){
     int yy=y-31+j*26;Box(x-42,yy-24,84,23,Plum);R(x-43,yy,86,2,Golden);
     for(int k=0;k<5;k++){
      int xx=x-34+k*17;
      if(i==7)Tool(xx,yy-12,1+j*5+k);
      else{Box(xx-6,yy-15,12,13,goods[(k+j*3)%8]);R(xx-5,yy-17,10,3,Yellow);R(xx-5,yy-10,10,4,Paper);}
     }
    }
   }else if(i==4){
    Box(x-40,y-75,80,76,Wood,line,2);R(x-44,y-78,88,5,Golden);
    for(int k=-1;k<=1;k+=2){Box(x+k*18-16,y-70,32,65,0x825c40);Box(x+k*18-12,y-65,24,51,Wood);Box(x+k*6-1,y-43,3,9,Yellow);}
   }else if(i==5){
    Box(x-39,y-21,78,23,Wood,line,2);Box(x-31,y-55,46,32,Silver,line,2);Box(x-27,y-51,38,24,Teal);C(x-8,y-46,"B",Mint,2);
    Box(x+19,y-50,18,28,Steel);R(x+22,y-45,12,2,Shade);R(x+22,y-34,3,3,Mint);
    Pool(x-10,y-38,71,55,0x50c5a8,59);Box(x-31,y-20,48,7,Silver);for(int k=0;k<10;k++)R(x-28+k*4,y-19,2,3,Steel);
   }else if(i==6){
    for(int k=-1;k<=1;k+=2)Box(x+k*31-4,y-19,9,22,Wood,line,2);
    Box(x-44,y-31,88,15,0x825135,line,2);Box(x-39,y-55,78,15,Wood,line,2);
    Box(x+4,y-41,22,9,DarkRed);R(x+5,y-39,19,4,Paper);Tool(x-13,y-41,1);
   }else{
    Box(x-39,y-59,78,59,Golden,line,2);Box(x-36,y-56,72,53,Wood);
    for(int k=-1;k<=1;k++){
     int xx=x+k*22;Box(xx-9,y-45+k*3,18,29,Paper);R(xx-2,y-46+k*3,4,4,Red);
     for(int j=0;j<4;j++)R(xx-6,y-38+k*3+j*5,10-j,2,Wood);
    }
   }
   if(i==6||i==7||i==4||i==3)Scar(x-38,y-4,73,4,18,0x472e1e,i);
   if(i==8||i==7||i==3||i==6)R(x-39,y+1,78,3,Ink);
   if(i==2){Box(x-33,y+8,66,14,Yellow,Ink,2);C(x,y+12,"MARKET  >",Ink);}
   else Tag(x,y+11,(nearest==i?"E ":"")+labels[i],active?Yellow:White);
   if(panel==Panel.None&&key.click&&Over(x-52,y-75,104,97)){Station(i);key.click=false;}
  }
  Pool((int)player.x,(int)player.y-15,59,53,0xab844b,40);Hero();
  R(0,0,640,31,Ink);R(0,328,640,32,Ink);
  T(14,9,"APT. 07",Paper,2,1);T(134,12,"SLOT "+p.slot+"   /   LV "+p.level+"   /   "+p.sp+" SP",Mint);
  T(350,12,Book.Names[p.hero]+"  /  "+Book.W[p.hand.id].name,White);Coin(563,15);T(576,8,p.cash.ToString(),Yellow,2);
  if(noticeTTL<=0)C(320,341,"WASD  MOVE     E / CLICK  USE     ENTER  GO SHOPPING     J  JOBS     ESC  MENU",White);
 }
 }
}
