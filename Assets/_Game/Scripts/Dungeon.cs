using System;
using System.Collections.Generic;
using System.Linq;

namespace Bablo {
public partial class Room {
 // 0 north, 1 east, 2 south, 3 west. Each connector owns a distinct child seed.
 public static readonly string[] Routes={"Market","Arsenal","First aid","Bablo","Vault","Frenzy","Relics"};
 public static readonly string[] Plans={"Loading bay","Crossroads","Cold storage","Concourse","Stockroom","Maintenance","Checkouts","Showroom"};
 public static readonly V[] Out={new V(0,-1),new V(1,0),new V(0,1),new V(-1,0)};
 public int entry,entrySide,plan,route;
 public List<Prop> doors=new List<Prop>(3);
 public int Population(float time)=>Budget(number,time)+(route==5?3:0);
 public static int Port(int side,int slot)=>side==0?slot:side==2?133+slot:slot*19+(side==1?18:0);
 public static int Offset(int side,int index)=>side%2==0?index%19:index/19;
 public static int Mix(int a,int b){
  unchecked{
   uint x=(uint)a^(0x9e3779b9u*(uint)(b+1));
   x=(x^(x>>16))*0x7feb352du;x=(x^(x>>15))*0x846ca68bu;
   return (int)(x^(x>>16))&0x7fffffff;
  }
 }
 public Room Follow(int root,Prop door,float time){
  if(door==null||!doors.Contains(door))throw new ArgumentException("Foreign door");
  return new Room(root,number+1,time,door.nextSeed,(door.id+2)%4,Offset(door.id,Index(door.pos)),door.art,door.area,plan);
 }
 public Room(int root,int n,float time):this(root,n,time,Mix(root,n),2,9,0,-1,-1){}
 Room(int root,int depth,float time,int branchSeed,int from,int offset,int kind,int dept,int prior){
  number=depth;region=(depth-1)/7;seed=branchSeed;entrySide=from;entry=Port(from,offset);route=kind;
  var layout=new Random(seed);loot=new Random(Mix(seed,41));ai=new Random(Mix(seed,83));
  int cycle=(depth-1)%7,phase=new Random(Mix(root,region)).Next(2);
  boss=cycle==2+phase?7:cycle==5+phase?8:0;
  theme=dept>=0?dept:layout.Next(8);
  plan=(layout.Next(Plans.Length-1)+prior+1)%Plans.Length;
  if(prior<0)plan=layout.Next(Plans.Length);
  if(boss==8)plan=7;
  Reserve(entry);
  if(number==1)for(int y=5;y<=7;y++)for(int x=7;x<=11;x++)taken[x+y*19]=true;
  var sides=new List<int>{0,1,2,3};sides.Remove(from);
  var choices=new List<int>{1,2,3,4,5,6};
  var themes=new List<int>{0,1,2,3,4,5,6,7};themes.Remove(theme);
  int count=number==1||layout.Next(100)<42?3:2;
  for(int j=0;j<count;j++){
   int side=Take(sides,layout),slot=side%2==0?layout.Next(7,12):layout.Next(2,6);
   int pos=Port(side,slot);
   var portal=Add(Kind.Next,pos,Take(choices,layout),1,side);
   portal.nextSeed=Mix(seed,21+side);portal.area=Take(themes,layout);
   doors.Add(portal);Reserve(pos);
  }
  BuildPlan(layout);
  if(cycle%2==0||kind==4||layout.Next(3)==0)Add(Kind.Safe,Free(layout,19,133),layout.Next(3));
  if(depth>1&&(cycle%3==2||layout.Next(4)==0))Add(Kind.Exit,Free(layout,19,133));
  Add(Kind.Chest,Free(layout,19,132));
  Add(Kind.Till,Free(layout,19,132));
  Add(Kind.Pickup,depth==1?143:Free(layout),0,1,loot.Next(1,11));
  Add(Kind.Pickup,Free(layout),0,1,loot.Next(21,23));
  Add(Kind.Coin,Free(layout));
  switch(kind){
   case 1:for(int k=0;k<2;k++)Add(Kind.Pickup,Free(layout),0,1,loot.Next(1,11));break;
   case 2:Add(Kind.Pickup,Free(layout),0,1,22);Add(Kind.Pickup,Free(layout),0,1,21);break;
   case 3:for(int k=0;k<3;k++)Add(Kind.Till,Free(layout));break;
   case 4:Add(Kind.Chest,Free(layout));break;
   case 5:Add(Kind.Pickup,Free(layout),0,1,25);break;
   case 6:Add(Kind.Pickup,Free(layout),0,1,loot.Next(11,21));break;
  }
  if(boss>0)Spawn(boss,SpawnPoint(layout,true),region,time);
  while(npcs.Count<Population(time)+(boss==0?0:1))AddShopper(time);
 }
 static int Take(List<int> pool,Random random){
  int i=random.Next(pool.Count),v=pool[i];pool.RemoveAt(i);return v;
 }
 public void AddShopper(float t){
  Spawn(ai.Next(2,7),SpawnPoint(ai,false),region,t);
  if(route==5||number>=2&&npcs.Count==1)npcs[npcs.Count-1].mad=true;
 }
 int SpawnPoint(Random r,bool big){
  for(int k=0;k<36;k++){
   int c=r.Next(19,133);
   if(taken[c]||(Cell(c)-Cell(entry)).Len<112||big&&(c<38||c%19<3||c%19>15))continue;
   taken[c]=true;return c;
  }
  return Free(r,19,133);
 }
 void Reserve(int tile){
  V door=Cell(tile);
  for(int n=0;n<152;n++)if((Cell(n)-door).Len<61)taken[n]=true;
 }
 // Only commit a module if all remaining walkable cells still form one component.
 bool Module(int x,int y,int w,int h,Kind kind,Random r){
  if(x<0||y<0||x+w>19||y+h>8)return false;
  for(int j=0;j<h;j++)for(int i=0;i<w;i++)if(taken[x+i+19*(y+j)])return false;
  int mark=props.Count;
  for(int j=0;j<h;j++)Add(kind,x+19*(y+j),r.Next(64),w);
  if(Valid())return true;
  props.RemoveRange(mark,props.Count-mark);
  for(int j=0;j<h;j++)for(int i=0;i<w;i++)closed[x+i+19*(y+j)]=taken[x+i+19*(y+j)]=false;
  return false;
 }
 void BuildPlan(Random r){
  int mx=r.Next(2),my=r.Next(2);
  void Place(int x,int y,int w,int h=1,Kind type=Kind.Wall){
   Module(mx==0?x:19-x-w,my==0?y:8-y-h,w,h,type,r);
  }
  switch(plan){
   case 0:
    Place(0,0,5,2);Place(13,6,6,2);Place(3,5,3,1,Kind.Rack);Place(12,2,4,1,Kind.Rack);
    Place(8,3,3,2);break;
   case 1:
    for(int y=1;y<=5;y+=4)for(int x=2;x<=12;x+=10){
     Place(x,y,5);Place(x+(y==1?0:3),y+1,2);
     Place(x+(y==1?2:0),y+1,3,1,Kind.Rack);
    }break;
   case 2:
    for(int i=0;i<4;i++){int x=3+4*i;
     Place(x,i%2==0?0:3,1,5);Place(x+1,i%2==0?4:3,2,1,Kind.Rack);}
    break;
   case 3:
    for(int corner=0;corner<4;corner++){
     bool right=(corner&1)!=0,bottom=(corner&2)!=0;
     for(int size=6;size>=3;size--){
      int h=size==6?3:size>3?2:1;
      if(Module(right?19-size:0,bottom?8-h:0,size,h,Kind.Wall,r))break;
     }
    }
    Place(8,3,3,1,Kind.Rack);break;
   case 4:
    for(int k=0;k<8;k++)Place(r.Next(1,16),r.Next(1,6),r.Next(1,4),2);
    break;
   case 5:
    Place(0,2,8);Place(11,2,8);Place(3,5,13);Place(6,0,2,2);
    Place(13,6,2,2);Place(9,3,2,1,Kind.Rack);break;
   case 6:
    for(int x=2;x<=16;x+=3){Place(x,2,1,3);Place(x,5,2,1,Kind.Rack);}
    break;
   default:
    for(int x=2;x<18;x+=12){Place(x,1,3,1,Kind.Rack);Place(x,6,3,1,Kind.Rack);}
    Place(4,3,1,2);Place(14,3,1,2);break;
  }
  int wanted=boss==8?4:plan==4?3:r.Next(4,7);
  for(int i=0;i<35&&props.Count(b=>b.kind==Kind.Rack)<wanted;i++){
   int x=r.Next(1,16),y=r.Next(1,7),w=r.Next(2,5);
   if(boss==8&&x<13&&x+w>6)continue;
   if(props.Any(b=>b.kind==Kind.Rack&&Math.Abs(b.pos.y-Cell(y*19).y)<35&&Math.Abs(b.pos.x-Cell(y*19+x).x)<104))continue;
   Module(x,y,w,1,Kind.Rack,r);
  }
  int boxes=r.Next(2,6);
  for(int k=0;k<boxes;k++)Module(r.Next(1,18),r.Next(1,7),1,1,Kind.Box,r);
 }
}
}
