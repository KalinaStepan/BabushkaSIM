using System;
namespace Bablo {
public partial class Game {
 // A single coordinate system spans the active room, the passage and its neighbour.
 // Movement drives camera progress in both directions. No timed tween or capture.
 Prop passage;
 V origin;
 float threshold;
 public bool InPassage=>passage!=null;
 public V WorldPosition=>origin+player;
 V RoomShift(int side)=>Room.Out[side]*(side%2==0?362:706);
 float ExitPlane(int side)=>side%2==0?159:148;
 float Progress{
  get{
   if(passage==null)return 0;
   float x=(player-passage.pos).Dot(Room.Out[passage.id]);
   return Math.Max(0,Math.Min(1,(x-threshold)/(ExitPlane(passage.id)+12-threshold)));
  }
 }
 V Scroll{
  get{
   if(passage==null)return new V();
   float u=Progress;
   return RoomShift(passage.id)*(u*(.24f+.76f*u*(3-2*u)));
  }
 }
 public V ScreenFeet=>player-Scroll;
 public V CameraPosition=>origin+Scroll;
 void March(V move){
  if(move.Len<.0001f)return;
  if(passage==null){
   V next=room.Move(player,move);
   if(panel==Panel.None&&!room.Locked)foreach(var door in room.doors){
    V normal=Room.Out[door.id],across=new V(normal.y,-normal.x);
    if(move.Dot(normal)<=0||Math.Abs((next-door.pos).Dot(across))>21)continue;
    if((next-door.pos).Dot(normal)<-9)continue;
    threshold=Math.Max(-9,(player-door.pos).Dot(normal));
    passage=door;Sfx(4);break;
   }
   player=next;
   if(passage==null)return;
  }else{
   V d=Room.Out[passage.id],axis=new V(d.y,-d.x);
   float drift=(player+move-passage.pos).Dot(axis);
   player+=move+axis*(Math.Max(-21,Math.Min(21,drift))-drift);
  }
  int side=passage.id;
  float distance=(player-passage.pos).Dot(Room.Out[side]);
  if(distance<=threshold&&move.Dot(Room.Out[side])<0){
   passage=null;return;
  }
  if(distance<ExitPlane(side)+12)return;
  // Only rebase the local coordinates. Neither world position nor camera jumps.
  V offset=RoomShift(side);
  player-=offset;origin+=offset;
  EnterRoom(branches[side],side);
 }
 readonly int[] corridorA=new int[640*293],corridorB=new int[640*293];
 bool lookingAhead;
 void Layer(int[] layer,int x,int y){
  int from=Math.Max(0,-x),to=Math.Min(640,640-x);
  if(from>=to)return;
  for(int j=Math.Max(0,-y);j<Math.Min(293,293-y);j++)
   Array.Copy(layer,j*640+from,frame,(32+j+y)*640+x+from,to-from);
 }
 void PassageView(){
  int side=passage.id;
  Room previous=room;
  V offset=RoomShift(side),camera=Scroll;
  int sx=-(int)Math.Round(camera.x),sy=-(int)Math.Round(camera.y);
  SceneLayer(true);Array.Copy(frame,32*640,corridorA,0,corridorA.Length);
  room=branches[side];lookingAhead=true;
  SceneLayer(true);Array.Copy(frame,32*640,corridorB,0,corridorB.Length);
  room=previous;lookingAhead=false;
  ox=oy=0;
  R(0,32,640,293,0x080d10);
  for(int i=-2;i<26;i++){
   int u=(sx%32)+i*32,v=(sy%32)+i*32;
   R(u,32,3,293,0x10191b);R(0,v,640,2,0x121a1d);
  }
  // Recessed service pipes behind the walkway, fixed to the surrounding building.
  bool horizontal=side%2==1;
  int baseX=sx+(side==1?640:-66),baseY=sy+(side==2?325:-37);
  for(int j=0;j<3;j++){
   int u=11+j*17;
   if(horizontal){
    R(baseX+u,32,8,293,0x151f23);R(baseX+u+1,32,1,293,0x314047);
    for(int k=44;k<324;k+=47)Box(baseX+u-2,k,12,4,0x283335);
   }else{
    R(0,baseY+u,640,8,0x151f23);R(0,baseY+u,640,1,0x314047);
    for(int k=14;k<640;k+=47)Box(k,baseY+u-2,4,12,0x283335);
   }
  }
  Layer(corridorA,sx,sy);Layer(corridorB,sx+(int)offset.x,sy+(int)offset.y);
  ox=sx;oy=sy;
  Bridge(passage.pos,side,routeColors[passage.art]);
  DrawTrail();Hero();ox=oy=0;
 }
 void Bridge(V at,int side,int col){
  int len=(int)ExitPlane(side);
  bool vertical=side%2==0;
  int x=(int)at.x-(side==3?len:0),y=(int)at.y-(side==0?len:0);
  void Slab(int a,int b,int w,int h,int c){
   if(vertical)R(x+b,y+a,h,w,c);else R(x+a,y+b,w,h,c);
  }
  Slab(0,-42,len,84,Dark);
  Slab(0,-33,len,66,0x3e4748);
  for(int i=1;i<len-3;i+=8){
   Slab(i,-32,7,64,0x283336);Slab(i,-31,1,62,0x586165);
   for(int k=-28;k<=28;k+=6)Slab(i+2,k,3,3,0x161e23);
  }
  for(int i=-1;i<=1;i+=2){
   Slab(0,i*35-4,len,8,0x1c2429);Slab(0,i*35-4,len,1,0x99a397);
   for(int j=0;j<len-12;j+=15)Slab(j,i*29-1,8,2,0xd19340);
   for(int j=8;j<len-18;j+=42){
    Slab(j-2,i*35-3,22,6,Ink);Slab(j,i*35-2,18,3,col);Slab(j+1,i*35-2,14,1,Snow);
   }
  }
  for(int i=6;i<len-5;i+=len-12)Slab(i,-27,2,54,0x727975);
 }
}
}
