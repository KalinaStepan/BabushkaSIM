using System;
namespace Bablo {
public partial class Game {
 static int[] routeColors={Mint,0xf09a56,0x71d0a6,0xecc156,0x7dc5db,0xeb6049,0xc1a6c8};
 void Gate(int side,V pos,Prop door){
  // The shared aperture is drawn exactly once, in the same space as the catwalk.
  bool joining=InPassage&&(lookingAhead?door==null:door==passage);
  if(joining)return;
  bool entry=door==null,locked=entry||room.Locked,vertical=side%2==0;
  int color=entry?0x85908c:locked?Red:routeColors[door.art];
  string name=entry?"SEALED":locked?"LOCKED":Room.Routes[door.art];
  int x=(int)pos.x,y=(int)pos.y;
  int cx=side==1?609:side==3?31:x;
  int u=vertical?x-39:cx-31,v=vertical?(side==0?32:291):y-39;
  int w=vertical?78:62,h=vertical?(side==0?63:34):78;
  Box(u,v,w,h,Ink,Dark,2);
  if(vertical){
   for(int a=0;a<2;a++){
    int p=u+a*(w-7);Bulkwall(p,v,7,h,0x394244);R(p+2,v+4,2,h-8,color);
   }
   for(int i=1;i<h;i+=5)R(u+8,v+i,w-16,3,locked?0x434b4c:0x202c2e);
   if(!locked)for(int j=0;j<2;j++)R(u+14+j*47,v+2,1,h-4,0x5c6963);
  }else{
   for(int i=2;i<w;i+=5)R(u+i,v,3,h,locked?0x42494a:0x202b2c);
   for(int j=0;j<2;j++){
    int p=v+j*(h-7);R(u,p,w,7,0x394244);R(u+4,p+2,w-8,2,color);
   }
  }
  int top=vertical?(side==0?38:307):v-10;
  Box(cx-29,top,58,13,Ink,0x57615c);
  R(cx-28,top,56,1,color);C(cx,top+4,name,color);
  if(!locked){
   V dir=Room.Out[side],normal=new V(dir.y,-dir.x);
   int light=opt.lowFx?0:(int)((Math.Sin(clock*5)+1)*15);
   Pool(x,y,vertical?55:48,35,color,45+light);
   for(int j=0;j<2;j++){
    V q=pos-dir*(6+j*8);
    for(int k=-1;k<=1;k+=2){
     V a=q-dir*5+normal*(6*k);
     L((int)a.x,(int)a.y,(int)q.x,(int)q.y,Ink,4);L((int)a.x,(int)a.y,(int)q.x,(int)q.y,color,2);
    }
   }
  }else{
   int py=side==0?68:side==2?298:y;
   Stripes(cx-21,py-4,42,7,0x1c2326,entry?Steel:Red);
  }
 }
 // Show actual neighbouring layouts. Holding M freezes simulation but leaves the UI live.
 void FloorMap(){
  Tint(0,32,640,293);
  for(int x=0;x<640;x+=12)for(int y=34;y<325;y+=12)R(x,y,1,1,0x526265);
  Box(15,48,179,73,Ink,Shade,2);
  T(26,57,"FLOOR MAP",Yellow,2,1);
  T(26,81,"DEPTH "+room.number+"   /   "+Timer(),White);
  T(26,100,"RELEASE M TO RESUME",Silver);
  Box(445,48,179,73,Ink,Shade,2);
  int[] colors={White,Mint,Yellow,Red};
  string[] names={"You","Safe","Exit","Boss"};
  for(int i=0;i<4;i++){
   int x=461+(i%2)*77,y=66+i/2*26;
   R(x,y,7,7,colors[i]);T(x+13,y,names[i],Paper);
  }
  int blink=(int)(clock*27)%18;
  foreach(Prop b in room.doors){
   V v=Room.Out[b.id];int dx=(int)v.x,dy=(int)v.y;
   int color=room.Locked?Red:routeColors[b.art];
   L(320,178,320+dx*213,178+dy*101,Ink,9);
   L(320,178,320+dx*213,178+dy*101,color,3);
   int pos=(dy==0?97:42)+blink;
   R(318+dx*pos,176+dy*pos,5,5,White);
   Diagram(branches[b.id],320+dx*213,178+dy*101,color,Room.Routes[b.art]);
  }
  Diagram(room,320,178,White,"YOU");
  if(room.Locked)Tag(105,266,"DEFEAT MODERATOR",Pink);
  else Tag(105,266,"ONE WAY PASSAGES",Yellow);
  Tag(105,286,"BACKTRACK IN PASSAGE",Silver);
  Tag(533,267,"NEXT ROOMS",Paper);
  Tag(533,287,room.doors.Count+" ROUTES",Mint);
 }
 void Diagram(Room r,int x,int y,int c,string label){
  bool here=r==room;
  Box(x-89,y-42,178,84,Dark,c,2);
  R(x-89,y-42,178,14,c);
  C(x,y-38,label+" / "+Book.Dept[r.theme],Ink);
  int left=x-57,top=y-25;
  R(left-1,top-1,116,50,Steel);
  for(int j=0;j<152;j++){
   int xx=left+6*(j%19),yy=top+6*(j/19);
   R(xx,yy,6,6,r.closed[j]?Steel:0x162024);
   if(!r.closed[j])R(xx,yy,5,5,0x1d2b2e);
  }
  foreach(var b in r.props){
   if(b.done||b.kind!=Kind.Safe&&b.kind!=Kind.Exit&&b.kind!=Kind.Next)continue;
   int n=r.Index(b.pos),xx=left+6*(n%19),yy=top+6*(n/19);
   int col=b.kind==Kind.Exit?Yellow:b.kind==Kind.Safe?Mint:routeColors[b.art];
   Box(xx,yy,5,5,col);
  }
  foreach(var m in r.npcs)if(m.type>=7&&m.hp>0){
   int n=r.Index(m.pos);Box(left+6*(n%19)-1,top+6*(n/19)-1,7,7,Red);
  }
  if(here){
   int n=r.Index(player);int u=left+6*(n%19)+2,v=top+6*(n/19)+2;
   Oval(u,v,5,5,Ink);Oval(u,v,3,3,Snow);
   if(!opt.lowFx)Ring(u,v,6+(int)(clock*6)%4,6+(int)(clock*6)%4,Yellow);
  }
  C(x,y+29,Room.Plans[r.plan],Silver);
 }
 void Bulkhead(Prop b,int x,int y){
  int w=31*b.cells,l=x-w/2;
  int tone=room.plan==2?0x425d65:room.plan==4?0x644933:0x41494b;
  Box(l,y-22,w-1,31,Ink,Ink,1);R(l,y-22,w-1,6,Lift(tone,17));R(l,y-22,w-1,1,Lift(tone,45));
  for(int i=0;i<b.cells;i++){
   int u=l+31*i;
   Bulkwall(u,y-16,31,23,tone);
   if(room.plan==4){
    R(u+12,y-21,5,24,0x917753);Box(u+3,y-9,8,7,0xb7b195);R(u+4,y-8,6,2,Wood);
   }else if(room.plan==2){
    Box(u+3,y-14,24,13,0x26373e);L(u+6,y-4,u+14,y-11,Steel,2);
    R(u+4,y-14,21,1,Blue);R(u+4,y+2,5,1,Mint);
   }else if((i+b.art)%3==0){
    for(int k=0;k<5;k++)R(u+6+4*k,y-11,2,9,0x1b2629);
   }else{
    R(u+4,y-10,2,2,Silver);R(u+23,y-10,2,2,Silver);
    Stripes(u+3,y,25,4,0x282f30,room.boss==8?DarkRed:0x8e6e44);
   }
  }
 }
}
}
