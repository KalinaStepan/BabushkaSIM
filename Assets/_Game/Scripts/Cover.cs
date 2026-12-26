using System;
namespace Bablo {
public partial class Game {
 int[] art;
 bool cleanCover;
 // Original screen-printed title illustration. Rasterize the ink layers once per palette.
 void Shape(int color,params int[] pts){
  int lo=360,hi=0;
  for(int k=1;k<pts.Length;k+=2){lo=Math.Min(lo,pts[k]);hi=Math.Max(hi,pts[k]);}
  int[] cuts=new int[pts.Length/2];
  for(int y=Math.Max(0,lo);y<Math.Min(360,hi);y++){
   int count=0;
   for(int a=0,b=pts.Length-2;a<pts.Length;b=a,a+=2){
    int u=pts[a+1],v=pts[b+1];if((u>y)==(v>y))continue;
    cuts[count++]=pts[a]+(y-u)*(pts[b]-pts[a])/(v-u);
   }
   Array.Sort(cuts,0,count);
   for(int j=0;j+1<count;j+=2)R(cuts[j],y,cuts[j+1]-cuts[j]+1,1,color);
  }
 }
 void Skyline(){
  if(art==null||cleanCover!=opt.noBlood){MakeCover();cleanCover=opt.noBlood;}
  Array.Copy(art,frame,frame.Length);
  if(!opt.lowFx)for(int i=0;i<60;i++){
   int z=i%3,x=224+(int)((i*83+clock*(7+z*9))%424),y=362-(int)((i*127+clock*(16+z*8))%373);
   if(x<382||y>257||x>592)L(x,y,x+z,y-z, i%4==0?Yellow:0xb44e31);
  }
 }
 void MakeCover(){
  var r=new Random(3711);
  for(int y=0;y<360;y++)R(0,y,640,1,MixColor(0x121f25,0x92745b,Math.Min(255,y*256/283)));
  Pool(446,122,258,233,0xdf5c35,162);Oval(457,152,146,146,0xc4321a);Oval(457,152,143,143,0xe54422);
  for(int j=0;j<90;j++){
   int x=r.Next(226,620),y=r.Next(8,215);
   R(x,y,r.Next(6,89),r.Next(1,4),j%3==0?0x992d21:0x5b3931);
  }
  for(int d=0;d<2;d++)for(int k=0;k<11;k++){
   int x=105+k*57+d*15,y=99+r.Next(69)+d*57,co=d==0?0x34282a:0x141d21;
   R(x,y,55,360-y,co);R(x+7,y-7,37,8,co);R(x+6,y-16,2,17,co);
   R(x+12,y-18,1,16,co);R(x+40,y-4,9,5,co);
   for(int row=0;row<12;row++)for(int col=0;col<6;col++){
    int c=r.Next(17)==0?0xdc8b43:r.Next(4)==0?0x492f27:0x10191d;
    R(x+3+col*9,y+6+row*13,5,7,c);
   }
  }
  for(int j=0;j<3;j++){
   int x=300+j*152,y=101-j*19;
   R(x,y,5,235,Ink);R(x-17,y+5,37,4,Ink);R(x-13,y+15,29,2,Ink);
   for(int a=0;a<3;a++)for(int i=-151;i<153;i++)R(x+i,y+5+a*9+(int)(Math.Abs(Math.Sin(i*.02065))*21)-i*19/152,1,1,Ink);
  }
  for(int j=0;j<360;j++)for(int i=0;i<640;i++){
   int index=j*640+i;
   int t=Math.Max(0,Math.Min(256,(366-i)*2+Math.Max(0,j-219)));
   frame[index]=MixColor(frame[index],0x090f13,t);
  }
  for(int i=0;i<9;i++){
   int x=337+r.Next(77),y=31+r.Next(92);
   L(x-6,y-3,x,y,Ink,2);L(x,y,x+5,y-5,Ink,2);
  }
  Portrait();
  int[] pigments={0xede6cb,0xe6dcc0,0xebe4ca,0xdedbc8};
  // Narrow, distressed block lettering with a red registration shadow.
  string word="BABUSHKA";
  for(int i=0;i<word.Length;i++){
   int x=32+38*i;
   for(int yy=0;yy<7;yy++)for(int xx=0;xx<5;xx++)if((bits[word[i],yy]&(16>>xx))!=0)
    R(x+xx*6,48+yy*9,10,10,pigments[i%4]);
   Scar(x,49,32,62,20,0x333333,12+i);
  }
  R(33,119,216,2,0x8e3727);R(33,124,159,1,0x733125);
  Shape(0xc5301c,259,117,332,117,328,145,255,145);
  T(268,120,"SIM",White,3,2);
  T(34,26,"BABLO   /   NIGHT SHIFT",0xbfc4b7);
  for(int i=0;i<34;i++)R(242+i*2,24,1+(i%3==1?1:0),10,0x847968);
  uint n=616;
  for(int i=0;i<frame.Length;i++){
   n=unchecked(n*1664525u+1013904223u);
   int f=(int)(n>>27)-16;
   if((frame[i]&255)<27)f/=3;
   frame[i]=unchecked((int)0xff000000)|Lift(frame[i],f);
  }
  art=(int[])frame.Clone();
 }
 void Portrait(){
  int black=0x090f12,red=0xb5271e,low=0x641d19,flare=0xf4582e,deep=0x3e201b,light=0xf4c489,skin=0xc78054,mid=0x945334;
  // Coat and the two tails of her kerchief.
  Shape(black,337,360,382,267,416,239,449,196,537,174,567,199,618,224,659,270,650,370);
  Shape(0x222c2d,369,357,397,274,439,235,463,251,487,360);
  Shape(0x3f4641,365,364,412,273,449,249,433,288,448,283,408,357);
  Shape(0x293533,483,359,517,248,553,214,613,233,644,275,640,359);
  Shape(0x4c5349,568,221,610,231,639,263,603,252,569,287,551,327,552,276);
  Shape(black,535,358,581,269,609,257,591,280,620,267,640,273,650,382);
  Shape(0x192325,565,363,609,280,631,270,604,316,646,287,642,372);
  Shape(black,539,177,567,162,608,175,664,143,642,205,589,231,542,215);
  Shape(red,550,180,582,175,613,183,648,160,638,187,610,202,576,194,548,207);
  Shape(low,557,193,610,203,657,182,621,212,641,230,587,211,556,224);
  Shape(flare,577,176,610,182,645,163,612,187);
  Shape(0x111718,471,240,535,198,573,222,515,270,538,279,489,358,494,285);
  Shape(0x485349,515,243,568,215,503,275,520,280,487,327);
  L(566,219,508,274,0x97977a,2);L(521,281,487,328,Steel,2);
  for(int k=0;k<28;k++)L(593+k*2,242+k,573+k*2,271+k,0x11191b,1);
  // Hood silhouette, silver fringe, face in three ink tones.
  Shape(black,410,111,407,88,422,56,452,31,504,19,544,24,573,52,589,109,586,149,569,194,523,239,457,217,423,164);
  Shape(low,414,108,412,88,426,59,462,33,507,23,542,29,568,55,584,113,578,149,552,188,503,216);
  Shape(red,414,95,425,65,461,35,494,27,539,30,566,58,555,60,578,101,552,87,570,147,539,183,544,122,511,60,453,64);
  Shape(flare,412,98,427,56,459,35,495,26,536,28,549,37,497,32,461,47,471,46,443,65,431,84);
  Shape(0x4a1515,451,63,485,42,538,70,562,104,550,149,527,185);
  for(int j=0;j<9;j++){
   int u=441+15*j,v=51+(j-4)*(j-4)*2;
   for(int k=0;k<4;k++)Oval(u+(k==0?-4:k==2?4:0),v+(k==1?4:k==3?-4:0),2,2,0xdd733b);
   Oval(u,v,1,1,Paper);
  }
  Shape(black,409,106,431,75,461,59,488,55,524,72,546,113,540,148,505,200,464,226,444,208,440,187,431,176,430,168,411,159,414,147);
  Shape(mid,417,110,433,88,473,63,505,82,525,115,513,171,491,199,464,219,448,205,444,183,433,174,435,165,416,158,429,139);
  Shape(skin,415,112,438,83,474,67,485,87,487,115,466,142,495,134,479,158,462,162,473,186,457,188,467,196,463,214,450,205,445,181,435,171,437,162,415,158,433,133);
  Shape(light,416,111,442,90,466,84,446,109,443,142,485,132,467,150,452,146,458,163,443,150,425,157,414,155,431,134);
  Shape(deep,491,144,514,126,510,166,482,192,488,164,472,171);
  Shape(black,434,158,441,153,449,157,446,161);
  Shape(mid,441,125,446,145,437,138,420,155,432,126);
  Shape(black,435,180,445,173,452,174,459,170,473,175,451,177,440,180);
  Shape(0x682f23,442,182,459,181,470,178,457,185);
  Shape(light,447,189,460,188,456,198,463,210,451,204);
  L(449,157,459,168,deep,2);L(455,152,470,162,mid,2);L(468,164,477,177,deep,2);
  L(448,99,474,91,mid,2);L(447,96,460,89,mid);
  L(469,148,489,138,mid,2);L(474,149,489,143,deep);
  Shape(0xbab5a5,416,101,432,73,468,56,494,56,522,74,540,113,522,137,509,151,511,127,497,102,478,75,448,85);
  Shape(0xf0dcaf,421,93,444,67,482,57,465,65,485,65,451,76,437,91,442,80);
  Shape(0x6a726a,484,64,506,75,526,103,532,125,514,138,517,114,506,94,511,111);
  for(int j=0;j<5;j++){L(486+j*4,68+j*2,506+j*4,94+j*3,0x343e3b,2);L(489+j*4,67+j*2,509+j*4,93+j*3,Paper);}
  Shape(black,408,107,417,101,443,111,440,117,415,111);
  Shape(black,445,111,491,92,478,105,447,118);
  L(485,113,523,101,Ink,6);L(485,111,522,99,0x957554,2);
  L(432,124,451,122,Ink,6);
  for(int i=0;i<2;i++){
   int x=422+45*i,y=127-5*i,w=i==0?15:22;
   Oval(x,y,w+4,19,black);Oval(x,y,w,15,0x2a3738);
   Shape(0x131b1c,x-w,y,x+w,y-4,x+w-5,y+10,x,y+14,x-w+4,y+9);
   L(x-w+2,y-5,x+w-4,y-8,Paper,3);L(x-w+5,y-3,x+w-7,y-6,Steel,2);
   L(x-5,y-9,x-10,y+2,White,2);L(x,y-9,x-4,y-3,White,1);
   Oval(x-4,y+2,2,1,Red);
  }
  Shape(black,504,187,551,151,565,186,519,237,489,256,443,224,435,202,470,216);
  Shape(red,492,205,550,169,556,185,512,225,484,242,454,224);
  Shape(flare,479,214,544,177,507,203,522,199,485,223,450,220);
  Shape(low,454,225,482,242,515,223,505,244,541,219,492,262,449,235);
  L(563,204,540,226,Red,3);L(562,217,550,230,Golden,2);
  // Scarred cast iron and the grip.
  L(365,270,460,366,black,31);L(365,270,460,366,0x5d4936,20);
  L(368,274,455,360,0x292124,12);L(360,258,422,315,0xb28c55,3);
  Oval(335,231,68,72,black);Oval(335,230,63,68,0x525651);Oval(334,229,61,65,0xafab8b);
  Oval(335,232,60,65,0x1d2829);Oval(334,231,53,57,0x0e171c);Oval(334,235,48,52,0x192327);
  Pool(325,209,59,79,0x637169,73);
  for(int i=0;i<27;i++)L(302+i*2,214+i%5,321+i*2,196+i%5,0x273234);
  Ring(334,232,54,57,0x505953);Ring(334,232,59,63,black);
  L(278,199,302,174,Paper,2);L(301,174,328,164,White,2);
  Oval(367,265,4,4,Steel);Oval(359,274,4,4,Steel);
  if(!opt.noBlood){
   var splatter=new Random(211);
   for(int k=0;k<99;k++){
    int a=splatter.Next(-38,42),b=splatter.Next(-24,29),rad=splatter.Next(1,5);
    int xx=324+a,yy=233+b-a/2;
    Oval(xx,yy,rad+1,rad,k%3==0?0xae261c:0x6d1d1b);
    if(k%11==0)R(xx,yy,2,splatter.Next(8,33),0x8e211c);
   }
   L(308,265,364,198,DarkRed,5);L(307,268,354,215,Red,2);
   for(int k=0;k<6;k++)R(329+k*4,275-k*3,2,13+k*2,0x761210);
  }
  Shape(black,389,328,418,296,440,307,470,337,479,364,401,362);
  for(int k=0;k<4;k++){
   int x=396+k*10,y=335+k*9;
   L(x,y,x+25,y-23,black,16);L(x+1,y,x+25,y-23,mid,11);L(x+4,y-4,x+21,y-20,skin,8);
   L(x+6,y-8,x+16,y-18,light,4);L(x+14,y-7,x+9,y-12,deep,2);
  }
  L(434,315,455,342,Ink,16);L(435,315,455,342,skin,10);L(434,315,448,332,light,4);
 }
 bool CoverChoice(int i,string title){
  int y=164+i*39,x=33,width=195,h=31;
  bool over=Over(x,y,width,h),primary=i==0;
  int color=over?White:primary?Red:0x162125;
  R(x,y,width,h,color);R(x,y,3,h,over?Yellow:primary?0xf47342:0x465659);
  T(x+11,y+12,"0"+(i+1),over?Dark:primary?Paper:Silver);
  R(x+31,y+7,1,17,over?Steel:primary?0x9b2516:0x354244);
  T(x+43+(over?4:0),y+9,title,over?Dark:White,2,1);
  if(primary||over)T(x+width-21,y+9,">",over?Ink:White,2);
  if(over&&key.click){key.click=false;Sfx(0);return true;}return false;
 }
 void Title(){
  Skyline();
  if(panel!=Panel.None)return;
  if(CoverChoice(0,"Play")||key.enter){Pick(opt.last);return;}
  if(CoverChoice(1,"Saves")){CacheSlots();view=View.Slots;return;}
  if(CoverChoice(2,"Settings")){back=Panel.None;Open(Panel.Settings);}
  if(CoverChoice(3,"Exit"))quit=true;
  R(33,326,195,1,0x3c4749);T(34,336,"BETA 0.3",Silver);T(185,336,"SLOT 0"+opt.last,Paper);
 }
}
}
