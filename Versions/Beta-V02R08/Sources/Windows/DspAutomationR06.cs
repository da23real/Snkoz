using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed class Dsp941 {
  sealed class Band {double b0,b1,b2,a1,a2;readonly double[] z1=new double[2],z2=new double[2];internal void Update(EqBandR2 b){double a=Math.Pow(10,b.GainDb/40),w=2*Math.PI*b.Frequency/48000,alpha=Math.Sin(w)/(2*b.Q),a0=1+alpha/a;b0=(1+alpha*a)/a0;b1=-2*Math.Cos(w)/a0;b2=(1-alpha*a)/a0;a1=b1;a2=(1-alpha/a)/a0;}internal double Sample(double x,int c){double y=b0*x+z1[c];z1[c]=b1*x-a1*y+z2[c];z2[c]=b2*x-a2*y;return y;}}
  AudioFxR2 fx,baseline;Band[] bands;string[] order;double envelope,limiterGain=1,lastTime=double.NaN;int delayAt;readonly double[] delayL=new double[240],delayR=new double[240];readonly Dictionary<string,double> applied=new Dictionary<string,double>();
  internal IDictionary<string,double> LiveR06;
  internal int LatencyFramesR06{get{return fx.Enabled&&fx.Limiter?240:0;}}
  public Dsp941(AudioFxR2 settings){Update(settings);}
  void Reset(){fx=UiR2.Copy(baseline);order=fx.OrderedR21();bands=fx.Bands.Where(b=>b.Enabled).Select(b=>{var x=new Band();x.Update(b);return x;}).ToArray();envelope=0;limiterGain=1;delayAt=0;Array.Clear(delayL,0,240);Array.Clear(delayR,0,240);applied.Clear();lastTime=double.NaN;}
  public void Update(AudioFxR2 settings){settings.Validate();baseline=UiR2.Copy(settings);Reset();}
  public void Process(ref double left,ref double right){Process(ref left,ref right,double.NaN);}
  public void Process(ref double left,ref double right,double time){
   if(!double.IsNaN(time)){if(!double.IsNaN(lastTime)&&time<lastTime)Reset();lastTime=time;bool eq=false;foreach(var a in fx.AutomationsR06){double value;if(!a.ValueAt(time,out value))value=baseline.ReadParameterR06(a.Parameter);double live;if(LiveR06!=null&&LiveR06.TryGetValue(a.Parameter,out live))value=live;double previous;if(!applied.TryGetValue(a.Parameter,out previous)||previous!=value){fx.ApplyParameterR06(a.Parameter,value);applied[a.Parameter]=value;if(a.Parameter.StartsWith("EQ/"))eq=true;}}if(eq){int at=0;foreach(var b in fx.Bands.Where(b=>b.Enabled))bands[at++].Update(b);}}
   if(!fx.Enabled)return;foreach(var stage in order){if(stage=="Gain"){double gain=Math.Pow(10,fx.GainDb/20);left*=gain;right*=gain;}else if(stage=="Égaliseur"){foreach(var b in bands){left=b.Sample(left,0);right=b.Sample(right,1);}}else if(stage=="Compresseur"&&fx.Compressor){double power=Math.Max(left*left,right*right),c=Math.Exp(-1/(48000*Math.Max(.00001,(power>envelope?fx.AttackMs:fx.ReleaseMs)/1000)));envelope=c*envelope+(1-c)*power;double db=10*Math.Log10(Math.Max(1e-24,envelope)),reduction=db>fx.ThresholdDb?(fx.ThresholdDb+(db-fx.ThresholdDb)/fx.Ratio)-db:0,gain=Math.Pow(10,(reduction+fx.MakeupDb)/20);left*=gain;right*=gain;}else if(stage=="Limiteur"&&fx.Limiter){double peak=Math.Max(Math.Abs(left),Math.Abs(right)),limit=Math.Pow(10,fx.LimitDb/20),target=peak>limit?limit/peak:1;limiterGain=target<limiterGain?target:1-(1-limiterGain)*Math.Exp(-1/(48000*.05));double l=delayL[delayAt],r=delayR[delayAt];delayL[delayAt]=left;delayR[delayAt]=right;delayAt=(delayAt+1)%240;double safe=Math.Max(Math.Abs(l),Math.Abs(r)),gain=Math.Min(limiterGain,safe>limit?limit/safe:1);left=l*gain;right=r*gain;}}
  }
 }
 public static class AudioParameterHelpersR06 {
  public static double ReadParameterR06(this AudioFxR2 fx,string parameter){switch(parameter){case "Gain (dB)":return fx.GainDb;case "Seuil (dB)":return fx.ThresholdDb;case "Ratio":return fx.Ratio;case "Attaque (ms)":return fx.AttackMs;case "Relâchement (ms)":return fx.ReleaseMs;case "Compensation (dB)":return fx.MakeupDb;case "Plafond (dB)":return fx.LimitDb;}var p=parameter.Split('/');if(p.Length==3&&p[0]=="EQ"){var band=fx.Bands.FirstOrDefault(b=>b.IdR06==p[1]);if(band!=null)return p[2]=="Gain (dB)"?band.GainDb:p[2]=="Q"?band.Q:band.Frequency;}throw new InvalidOperationException("Paramètre audio absent : "+parameter);}
 }
}
