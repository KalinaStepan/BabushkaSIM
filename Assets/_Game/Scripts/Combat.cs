using System;
using System.Linq;
namespace Bablo {
public partial class Game {
 Weapon strike;
 public float windMax;
 public void Tick(float dt){
  dodge-=dt;invul-=dt;stDelay-=dt;cd-=dt;hit-=dt;slash-=dt;shake-=dt;rest+=dt;
  for(int i=fx.Count-1;i>=0;i--){
   var f=fx[i];f.ttl-=dt;f.pos+=f.vel*dt;
   if(f.ttl<0)fx.RemoveAt(i);
  }
  if(rest>3.4f)hp=Math.Min(p.MaxHp,hp+dt*.9f);
  if(stDelay<=0)st=Math.Min(p.MaxSt,st+dt*(p.Has(9)?70:47));
  aim=(key.mouse-(ScreenFeet-new V(0,22))).Unit;
  if(aim.Len<.2f)aim=new V(0,-1);
  if(dashBuffer>0&&dodge<=0&&st>=p.Dodge&&wind<=0){
   dashBuffer=0;dash=key.move.Len>.1f?key.move.Unit:aim;dodge=.16f;invul=Math.Max(.12f,invul);
   Spend(p.Dodge);Burst(player,Mint);Sfx(2);StartDash();
  }
  walking=key.move.Len>.1f;if(walking)walk+=dt*21;
  V delta=dodge>0?dash*690:key.move.Unit*(p.Speed*(1+Math.Min(.36f,.06f*boots))*(wind>0?.89f:1));
  March(delta*dt);
  if(dodge>0)RecordTrail(dt);
  if(wind>0){
   wind-=dt;
   if(wind<=0)Swing();
  }
  if(panel==Panel.None&&cd<=0&&dodge<=0&&(key.lmb||key.rmb)&&(!key.rmb||st>=20)){
   heavy=key.rmb;strike=Book.W[p.hand.id];direction=aim;
   if(heavy)Spend(20);
   cd=strike.delay*(heavy?.91f:.525f)/p.Haste;wind=windMax=cd*(heavy?.26f:.16f);swingHand*=-1;
   foreach(var m in room.npcs)if(m.hp>0&&!m.mad&&(player-m.pos).Len<228&&room.Visible(player,m.pos)){m.alert=.125f;m.mad=true;Sfx(10+m.type);}
  }
  foreach(Mob m in room.npcs){
   if(m.hp<=0)continue;
   Brain(m,dt);if(view!=View.Run)return;
  }
 }
 void Spend(int n){st-=n;stDelay=p.Has(11)?.065f:.22f;}
 bool Cone(V pos){
  V d=pos-player;
  return d.Len<(strike.reach+(heavy?18:5)) && (d.Len<16||d.Unit.Dot(direction)>=Math.Cos((strike.arc+(heavy?36:0))*Math.PI/360));
 }
 void Swing(){
  slash=heavy?.155f:.117f;Sfx(2);
  bool landed=false;
  int damage=(int)Math.Round(strike.damage*p.Power*(1+.1f*protein)*(heavy?(p.Has(3)?3:2):1));
  crit=p.Has(2)&&rng.Next(100)<20;
  if(crit)damage*=2;
  damage=(int)Math.Round(damage*(1+Math.Min(combo,10)*.025f));
  int struck=0;
  foreach(Mob m in room.npcs){
   if(m.hp<=0||!Cone(m.pos)||!room.Visible(player,m.pos))continue;
   landed=true;struck++;Damage(m,damage,true);
   m.pos=room.Move(m.pos,(m.pos-player).Unit*(strike.push*(heavy?2.05f:1.28f)*(m.type>=7?.25f:1)));
   if(m.type<7){m.stun=heavy?.27f:.09f;if(heavy)m.wind=0;}
  }
  foreach(var b in room.props)if(b.kind==Kind.Box&&!b.done&&Cone(b.pos)){
   landed=true;b.hp-=damage;Burst(b.pos,Yellow);Shatter(b.pos);
   if(b.hp<=0){b.done=true;room.closed[room.Index(b.pos)]=false;Collect(Loot(false));}
  }
  if(!landed)return;
  combat=5;freeze=Math.Max(freeze,heavy?.031f:.011f);shake=Math.Max(shake,heavy?.21f:.105f);Sfx(3);
  if(struck>=2){Word(player-new V(0,65),"MULTI X"+struck,Mint);Sfx(10);}
  if(p.hand.id>0&&(!p.Has(12)||rng.Next(100)>=30)&&--p.hand.hp<=0){
   p.hand=new Item(0);Tell("Weapon broke / Fists equipped");Sfx(7);
  }
 }
 void Damage(Mob m,int damage,bool byPlayer){
  m.hp-=damage;m.mad=true;m.flash=.14f;
  Impact(m,damage,byPlayer);
  if(byPlayer)Chain(m);
  if(m.hp>0)return;
  if(byPlayer){
   int value=m.type==8?120:m.type==7?65:m.type*2+5;
   int before=p.level;xpGain+=value;p.Earn(value);if(before!=p.level){levelBanner=1.1f;Reward(player,Yellow);Sfx(5);}p.kills++;slain++;int bounty=room.loot.Next(3,10)+(m.type>=7?40:0)+(room.route==5?5:0);
   if(p.Has(16))bounty=(int)Math.Ceiling(1.3*bounty);
   p.cash+=bounty;CoinRush(m.pos,bounty);
   if(m.type==7)p.security++;
   if(m.type==8){p.mods++;Tell("Moderator down / Passages clear");}
  }
  if(m.type>=7||room.loot.Next(100)<52)
   room.props.Add(new Prop{kind=Kind.Pickup,pos=m.pos,cells=1,id=m.type>=7?room.loot.Next(1,11):Loot(false)});
 }
 void Injure(int damage){
  if(invul>0)return;
  if(p.Has(5))damage=(int)Math.Round(.82f*damage);
  hp-=damage;rest=0;hit=.18f;shake=.2f;invul=.48f;combat=6;combo=0;chainTime=0;Sfx(7);Spill(player,aim*(-1),false,false);
  if(opt.numbers)Pop(player-new V(0,52),"-"+damage,Red);
  Burst(player-new V(0,18),Red);
  if(hp>0)return;
  if(p.Has(7)&&!second){hp=35;invul=2;second=true;Tell("Second wind");return;}
  End(1);
 }
 public void Brain(Mob m,float dt){
  m.cd-=dt;m.flash-=dt;m.plan-=dt;m.stun-=dt;m.wander-=dt;m.alert-=dt;
  bool sprint=sale>0&&(m.type==3||m.type==4);
  if(!m.mad&&(sprint||elapsed>=600||m.wander<=0&&room.ai.NextDouble()<elapsed/4500)){
   m.mad=true;m.alert=.35f;Sfx(10+m.type);
  }
  m.walking=false;
  if(m.stun>0||m.alert>0)return;
  if(m.wind>0){
   m.wind-=dt;
   if(m.wind<=0){
    V center=m.mode%2==1&&m.type==8?m.target:m.pos;
    if(m.rival!=null){if(m.rival.hp>0&&(m.rival.pos-center).Len<m.reach)Damage(m.rival,12,false);}
    else if((player-center).Len<m.reach+3&&(passage==null||(player-passage.pos).Dot(Room.Out[passage.id])<22)&&room.Visible(center,player))Injure(m.type==8?22:m.type==7?18:5+m.type);
    Burst(center,m.type>=7?Red:White);m.mode++;m.cd=m.phase?.27f:m.type>=7?.43f:.57f;
   }
   return;
  }
  if(!m.mad&&m.wander<=0){
   m.wander=.9f+.075f*room.ai.Next(18);
   m.target=room.Move(m.pos,V.Polar((float)room.ai.NextDouble()*6.28f)*room.ai.Next(16,54));
  }
  if(m.mad){
   if(m.plan<=0){
    m.rival=null;float nearest=Math.Min(89,(player-m.pos).Len);
    if(elapsed>390&&m.type<7&&m.type%2==0)
     foreach(Mob a in room.npcs)if(a!=m&&a.hp>0&&a.type<7&&a.type!=m.type&&(a.pos-m.pos).Len<nearest){
      m.rival=a;nearest=(a.pos-m.pos).Len;
     }
   }
   m.target=m.rival==null?(passage==null?player:passage.pos):m.rival.pos;
  }else if(m.target.Len<1)return;
  V diff=m.target-m.pos;
  if(diff.Len>2)m.face=diff.x<0;
  if(m.mad&&diff.Len<(m.type==8&&m.mode%2==1?250:m.reach-3)&&room.Visible(m.pos,m.target)){
   if(m.cd<=0){m.wind=m.phase?.29f:m.type>=7?.435f:.235f;Sfx(10+m.type);}
   return;
  }
  if(m.plan<=0){
   m.plan=.075f;
   m.goal=room.Visible(m.pos,m.target)&&room.CanStand(m.pos+diff.Unit*9)?m.target:room.Path(m.pos,m.target);
  }
  V dir=(m.goal-m.pos).Unit;
  foreach(Mob b in room.npcs)if(b!=m&&b.hp>0&&(b.pos-m.pos).Len<23)dir+=(m.pos-b.pos).Unit*.58f;
  if((m.goal-m.pos).Len<2||diff.Len<2)return;
  float speed=m.mad?(sprint?230:m.phase?204:m.type==7?167:89+m.type*7):44;
  m.pos=room.Move(m.pos,dir.Unit*(dt*speed));m.step+=dt*18;m.walking=true;
 }
}
}
