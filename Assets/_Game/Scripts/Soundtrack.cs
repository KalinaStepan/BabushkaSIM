using System;
namespace Bablo {
// Two oscillators, a bass voice and a percussion track. Generated at the device rate.
public sealed class Soundtrack {
 public volatile int mood,gain=5;
 readonly int[] tunes={69,72,76,72,71,69,67,64,65,69,72,76,74,72,71,68,
                       69,69,76,72,74,71,72,68,65,72,69,65,68,71,74,76,
                       81,79,77,76,74,72,71,68,69,72,76,79,77,74,71,68,
                       57,69,63,69,64,69,60,67,59,68,64,71,65,64,62,56};
 readonly int[] chords={45,40,41,40};
 readonly double[] freq=new double[128];
 readonly float[] voices=new float[28];
 readonly int[] pending=new int[28];
 double pulse,lead,bass;int step;uint noise=1;
 public Soundtrack(){for(int i=0;i<128;i++)freq[i]=440*Math.Pow(2,(i-69)/12.0);}
 public void Play(int id){System.Threading.Interlocked.Exchange(ref pending[id],1);}
 public void Mix(float[] target,int channels,int rate){
  int state=mood;float volume=gain*.024f;
  for(int j=0;j<pending.Length;j++)if(System.Threading.Interlocked.Exchange(ref pending[j],0)==1)voices[j]=.0001f;
  double inv=1.0/rate;
  double tempo=(state==0?4.12:state==1?6.45:state==2?7.2:6.95)*inv;
  for(int i=0;i<target.Length;i+=channels){
   pulse+=tempo;if(pulse>=1){pulse-=1;step=(step+1)%32;}
   int key=tunes[state*16+step%16];
   lead+=freq[key-12]*inv;bass+=freq[chords[(step/4)%4]]*inv;
   lead-=Math.Floor(lead);bass-=Math.Floor(bass);
   noise=noise*1664525u+1013904223u;double hiss=(noise>>8)/8388608.0-1;
   double v=(lead<.26?1:-1)*.073*(1-pulse)*Math.Min(1,pulse*35)+(.5-Math.Abs(bass*2-1))*.55;
   if(step%2==0)v+=.39*Math.Sin(pulse*(65-69*pulse))*Math.Max(0,1-pulse*2.7);else if(pulse<.09)v+=.065*hiss;
   for(int j=0;j<voices.Length;j++){
    float t=voices[j];if(t==0)continue;
    double duration=j==5?.48:j==6?.6:j>=10?.25:.14;
    if(t>=duration){voices[j]=0;continue;}
    double f=j==0?450:j==1?(t<.06?840:1250):j==4?310+600*t:j==5?freq[72+(int)(t*8)*3]:j==6?830+180*Math.Sin(t*37):j>=10?160+(j-12)*32+22*Math.Sin(t*40):140-t*600;
    double wave=Math.Sin(6.283185*t*f);
    if(j==3||j==7)wave+=hiss*.64;
    if(j==2)wave=hiss*.35;
    if(j==4)wave=.57*Math.Sin(t*6.28*(89-t*210))+.13*hiss;
    if(j>=10)wave=wave*.5+.28*Math.Sin(t*f*12.566);
    if(j==8)wave=.8*Math.Sin(t*6.283*(172-564*t))+.55*hiss;
    if(j==9)wave=.58*Math.Sin(t*6.283*(230-800*t))+.57*hiss*Math.Sin(t*380);
    if(j==10)wave=Math.Sin(t*6.283*(690+630*t))*.65;
    if(j>=20)wave=.55*Math.Sin(t*6.283*freq[67+(j-20)*2])+.19*Math.Sin(t*12.566*freq[67+(j-20)*2]);
    v+=wave*(1-t/duration)*.58;
    voices[j]+=1f/rate;
   }
   float sample=(float)Math.Max(-.95,Math.Min(.95,v*volume));
   for(int k=0;k<channels;k++)target[i+k]=sample;
  }
 }
}
}
