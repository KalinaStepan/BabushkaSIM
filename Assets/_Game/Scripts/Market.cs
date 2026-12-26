using System;
using System.Collections.Generic;
using System.Linq;
namespace Bablo {
public struct V {
 public float x,y;
 public V(float x,float y){this.x=x;this.y=y;}
 public float Len=>(float)Math.Sqrt(x*x+y*y);
 public V Unit=>Len<.001f?new V():this*(1/Len);
 public static V operator +(V a,V b)=>new V(a.x+b.x,a.y+b.y);
 public static V operator -(V a,V b)=>new V(a.x-b.x,a.y-b.y);
 public static V operator *(V a,float b)=>new V(a.x*b,a.y*b);
 public float Dot(V b)=>x*b.x+y*b.y;
 public static V Polar(float angle)=>new V((float)Math.Cos(angle),(float)Math.Sin(angle));
}
public enum Kind {Rack,Box,Safe,Chest,Next,Exit,Pickup,Coin,Till,Wall}
public class Prop {
 public V pos;
 public Kind kind;
 public int cells,art,hp=22,id,area,nextSeed;
 public bool done;
 public bool Solid=>kind==Kind.Wall||kind==Kind.Rack||kind==Kind.Box&&!done;
 public string Label{get{
 switch(kind){case Kind.Rack:return "Search shelf";case Kind.Chest:return "Open crate";case Kind.Safe:return "Secure bag";case Kind.Till:return "Take cash";case Kind.Exit:return "Leave with loot";case Kind.Next:return Room.Routes[art]+" / "+Book.Dept[area];case Kind.Pickup:return "Take "+Book.Name(id);case Kind.Coin:return "Take coin";default:return "Smash";}}
 }
}
public class Mob {
 public int type,hp,max,mode;
 public V pos,goal,target;
 public Mob rival;
 public float cd,wind,flash,step,plan,stun,wander,alert;
 public bool mad,face,walking;
 public int reach=>type==8?(mode%2==1?86:57):type==7?56:33;
 public bool phase=>type==8&&hp<=max/2;
}
public partial class Room {
 public int seed,number,theme,boss,region;
 public List<Mob> npcs=new List<Mob>();
 public List<Prop> props=new List<Prop>();
 public Random loot,ai;
 public bool Locked=>npcs.Any(m=>m.type==8&&m.hp>0);
 public static V Cell(int i)=>new V(41+31*(i%19),99+29*(i/19));
 public int Index(V p)=>Math.Max(0,Math.Min(18,(int)((p.x-25)/31)))+19*Math.Max(0,Math.Min(7,(int)((p.y-84)/29)));
 public bool[] closed=new bool[152],taken=new bool[152];
 int[] distance=new int[152],fifo=new int[152];
 static readonly int[] directions={-19,19,-1,1};
 public bool CanStand(V p){
  if(p.x<29||p.x>611||p.y<90||p.y>311)return false;
  for(int i=0;i<props.Count;i++){
   Prop b=props[i];
   if(b.Solid&&Math.Abs(p.x-b.pos.x)<15.5f*b.cells+7&&Math.Abs(p.y-b.pos.y)<17)return false;
  }
  return true;
 }
 public V Move(V p,V d){
  int steps=1+(int)(d.Len/5);
  d=d*(1f/steps);
  for(int i=0;i<steps;i++){
   if(CanStand(new V(p.x+d.x,p.y)))p.x+=d.x;
   if(CanStand(new V(p.x,p.y+d.y)))p.y+=d.y;
  }
  return p;
 }
 public bool Visible(V from,V to){
  int n=(int)((to-from).Len/7);
  for(int i=1;i<n;i++)if(closed[Index(from+(to-from)*((float)i/n))])return false;
  return true;
 }
 bool Adj(int a,int b)=>b>=0&&b<152&&!closed[b]&&Math.Abs(a%19-b%19)<=1;
 int Fill(int start){
  for(int i=0;i<152;i++)distance[i]=-1;
  int tail=1;fifo[0]=start;distance[start]=0;
  for(int h=0;h<tail;h++){
   int c=fifo[h];
   foreach(int dir in directions){
    int k=c+dir;
    if(Adj(c,k)&&distance[k]<0){distance[k]=distance[c]+1;fifo[tail++]=k;}
   }
  }
  return tail;
 }
 public bool Valid()=>!closed[entry]&&Fill(entry)==closed.Count(c=>!c)&&props.All(b=>b.kind!=Kind.Next||!closed[Index(b.pos)]);
 public V Path(V p,V goal){
  int i=Index(p),j=Index(goal);
  if(i==j)return goal;
  Fill(j);
  foreach(int d in directions){
   int k=i+d;
   if(Adj(i,k)&&distance[k]>=0&&distance[k]<distance[i]){
    V mid=Cell(i);
    if(Math.Abs(d)==1&&Math.Abs(mid.y-p.y)>7||Math.Abs(d)>1&&Math.Abs(mid.x-p.x)>6)return mid;
    return Cell(k);
   }
  }
  return goal;
 }
 public int Free(Random r,int start=0,int end=152){
  int n=r.Next(start,end);
  for(int i=0;i<end-start;i++){
   if(!taken[n]){taken[n]=true;return n;}
   n++;if(n>=end)n=start;
  }
  if(start>0||end<152)return Free(r);
  throw new Exception("Department full");
 }
 Prop Add(Kind kind,int n,int art=0,int size=1,int id=0){
  var b=new Prop{kind=kind,pos=Cell(n)+new V((size-1)*15.5f,0),art=art,cells=size,id=id};
  for(int j=n;j<n+size;j++){taken[j]=true;if(b.Solid)closed[j]=true;}
  props.Add(b);return b;
 }
 public void Spawn(int type,int n,int area,float time){
  int hp=(int)(Book.Max[type]*(1+.12f*Math.Min(16,area)+Math.Min(time/1800,.5f)));
  npcs.Add(new Mob{pos=Cell(n),type=type,hp=hp,max=hp,mad=type>=7||time>=600||ai.NextDouble()<time/660,
   cd=.6f,wander=(float)ai.NextDouble()*2,face=n%19>9});
 }
 public static int Budget(int n,float t)=>Math.Min(16,4+(n-1)/2+(int)(t/90)+(t>=600?3:0));
}
}
