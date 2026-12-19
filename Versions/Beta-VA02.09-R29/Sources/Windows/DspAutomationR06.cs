using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed class Dsp941 {
  sealed class Band {double b0,b1,b2,a1,a2;readonly double[] z1=new double[2],z2=new double[2];internal void Update(EqBandR2 b){double a=Math.Pow(10,b.GainDb/40),w=2*Math.PI*b.Frequency/48000,alpha=Math.Sin(w)/(2*b.Q),a0=1+alpha/a;b0=(1+alpha*a)/a0;b1=-2*Math.Cos(w)/a0;b2=(1-alpha*a)/a0;a1=b1;a2=(1-alpha/a)/a0;}internal double Sample(double x,int c){double y=b0*x+z1[c];z1[c]=b1*x-a1*y+z2[c];z2[c]=b2*x-a2*y;return y;}}
  sealed class Cursor {internal AudioAutomationR06 A;internal int Index;internal bool Has;internal double Value;}
  const double SilentPercentR06=10.0,ThresholdR06=0.11512925464970229;
  AudioFxR2 fx,baseline;Band[] bands;Cursor[] cursors=new Cursor[0];string[] order;double envelope,limiterGain=1,lastTime=double.NaN,gainFactor=1,inputFactor=1,compAttackC,compReleaseC,makeupFactor=1,limitLinear=1,limiterReleaseC=1;bool gainDirty=true,inputDirty=true,eqDirty=true,compDirty=true,limitDirty=true,silentR06;int delayAt;readonly double[] delayL=new double[240],delayR=new double[240];readonly Dictionary<string,double> applied=new Dictionary<string,double>();
  internal IDictionary<string,double> LiveR06;
  internal long AutomationEvaluations206,CoefficientRefreshes206,ProcessedSamples206,PreviewSamplesSkipped206; double nextChange206=double.NegativeInfinity;IDictionary<string,double> lastLive206;
  internal int LatencyFramesR06{get{return fx.Enabled&&fx.Limiter?240:0;}}
  public Dsp941(AudioFxR2 settings){Update(settings);}
  static void MarkDirty(string parameter,ref bool gain,ref bool eq,ref bool comp,ref bool limit,ref bool input){if(parameter=="Gain (dB)")gain=true;else if(parameter=="Volume d’entrée (%)")input=true;else if(parameter.StartsWith("EQ/"))eq=true;else if(parameter=="Seuil (dB)"||parameter=="Ratio"||parameter=="Attaque (ms)"||parameter=="Relâchement (ms)"||parameter=="Compensation (dB)")comp=true;else if(parameter=="Plafond (dB)")limit=true;}
  void Recompute(){if(gainDirty||inputDirty||eqDirty||compDirty||limitDirty)CoefficientRefreshes206++;if(gainDirty){gainFactor=Math.Pow(10,fx.GainDb/20);gainDirty=false;}if(inputDirty){inputFactor=fx.InputVolumeR06/100.0;silentR06=fx.InputVolumeR06<SilentPercentR06;inputDirty=false;}if(compDirty){compAttackC=Math.Exp(-1/(48000*Math.Max(.00001,fx.AttackMs/1000)));compReleaseC=Math.Exp(-1/(48000*Math.Max(.00001,fx.ReleaseMs/1000)));makeupFactor=Math.Pow(10,fx.MakeupDb/20);compDirty=false;}if(limitDirty){limitLinear=Math.Pow(10,fx.LimitDb/20);limiterReleaseC=Math.Exp(-1/(48000*.05));limitDirty=false;}if(eqDirty){int at=0;foreach(var b in fx.Bands.Where(b=>b.Enabled)){if(at<bands.Length)bands[at++].Update(b);}eqDirty=false;}}
  void ResetDynamics(){envelope=0;limiterGain=1;delayAt=0;Array.Clear(delayL,0,240);Array.Clear(delayR,0,240);}
  void Reset(){nextChange206=double.NegativeInfinity;lastLive206=null;fx=UiR2.Copy(baseline);order=fx.OrderedR21();var enabled=fx.Bands.Where(b=>b.Enabled).ToArray();bands=enabled.Select(b=>{var x=new Band();x.Update(b);return x;}).ToArray();cursors=(fx.AutomationsR06??new List<AudioAutomationR06>()).Select(a=>new Cursor{A=a}).ToArray();ResetDynamics();applied.Clear();gainDirty=inputDirty=eqDirty=compDirty=limitDirty=true;silentR06=fx.InputVolumeR06<SilentPercentR06;lastTime=double.NaN;Recompute();}
  public void Update(AudioFxR2 settings){settings.Validate();baseline=UiR2.Copy(settings);Reset();}
  public void Process(ref double left,ref double right){Apply(ref left,ref right,true);}
  public void Process(ref double left,ref double right,double time){
   if(!double.IsNaN(time)){
    if(!double.IsNaN(lastTime)&&time<lastTime)Reset();lastTime=time;
    if(time>=nextChange206||!object.ReferenceEquals(lastLive206,LiveR06)){
     nextChange206=double.PositiveInfinity;lastLive206=LiveR06;
     foreach(var c in cursors){AutomationEvaluations206++;var points=c.A.Points;
      if(points!=null){while(c.Index<points.Count&&points[c.Index].Time<=time){var point=points[c.Index++];c.Has=!point.ResetR06;c.Value=point.Value;}if(c.Index<points.Count)nextChange206=Math.Min(nextChange206,points[c.Index].Time);}
      double value=c.Has?c.Value:baseline.ReadParameterR06(c.A.Parameter),live;
      if(LiveR06!=null&&LiveR06.TryGetValue(c.A.Parameter,out live))value=live;
      double previous;if(!applied.TryGetValue(c.A.Parameter,out previous)||previous!=value){fx.ApplyParameterR06(c.A.Parameter,value);applied[c.A.Parameter]=value;MarkDirty(c.A.Parameter,ref gainDirty,ref eqDirty,ref compDirty,ref limitDirty,ref inputDirty);}
     }
     Recompute();
    }
   }
   Apply(ref left,ref right,true);
  }
  internal void PreviewUpdate(double time,IDictionary<string,double> live,bool force){bool gain=false,eq=false,comp=false,limit=false,input=false;foreach(var a in baseline.AutomationsR06){AutomationEvaluations206++;double value;double direct;if(live!=null&&live.TryGetValue(a.Parameter,out direct))value=direct;else if(!a.ValueAt(time,out value))value=baseline.ReadParameterR06(a.Parameter);double previous;if(force||!applied.TryGetValue(a.Parameter,out previous)||previous!=value){fx.ApplyParameterR06(a.Parameter,value);applied[a.Parameter]=value;MarkDirty(a.Parameter,ref gain,ref eq,ref comp,ref limit,ref input);}}if(gain)gainDirty=true;if(eq)eqDirty=true;if(comp)compDirty=true;if(limit)limitDirty=true;if(input)inputDirty=true;bool wasSilent=silentR06;Recompute();if(wasSilent&&!silentR06)ResetDynamics();}
  internal void ProcessPreview(ref double left,ref double right){if(silentR06){PreviewSamplesSkipped206++;left=0;right=0;return;}Apply(ref left,ref right,false);}
  void Apply(ref double left,ref double right,bool exact){ProcessedSamples206++;
   if(!exact&&silentR06){left=0;right=0;return;}
   double l=silentR06?0:left*inputFactor,r=silentR06?0:right*inputFactor;
   if(fx.Enabled)foreach(var stage in order){if(stage=="Gain"){l*=gainFactor;r*=gainFactor;}else if(stage=="Égaliseur"){foreach(var b in bands){l=b.Sample(l,0);r=b.Sample(r,1);}}else if(stage=="Compresseur"&&fx.Compressor){double power=Math.Max(l*l,r*r),c=power>envelope?compAttackC:compReleaseC;envelope=c*envelope+(1-c)*power;double db=10*Math.Log10(Math.Max(1e-24,envelope)),reduction=db>fx.ThresholdDb?(fx.ThresholdDb+(db-fx.ThresholdDb)/fx.Ratio)-db:0,gain=Math.Exp(reduction*ThresholdR06)*makeupFactor;l*=gain;r*=gain;}else if(stage=="Limiteur"&&fx.Limiter){double peak=Math.Max(Math.Abs(l),Math.Abs(r)),target=peak>limitLinear?limitLinear/peak:1;limiterGain=target<limiterGain?target:1-(1-limiterGain)*limiterReleaseC;double dl=delayL[delayAt],dr=delayR[delayAt];delayL[delayAt]=l;delayR[delayAt]=r;delayAt=(delayAt+1)%240;double safe=Math.Max(Math.Abs(dl),Math.Abs(dr)),gain=Math.Min(limiterGain,safe>limitLinear?limitLinear/safe:1);l=dl*gain;r=dr*gain;}}
   left=silentR06?0:l;right=silentR06?0:r;
  }
 }
 public static class AudioParameterHelpersR06 {
  public static double ReadParameterR06(this AudioFxR2 fx,string parameter){switch(parameter){case "Volume d’entrée (%)":return fx.InputVolumeR06;case "Gain (dB)":return fx.GainDb;case "Seuil (dB)":return fx.ThresholdDb;case "Ratio":return fx.Ratio;case "Attaque (ms)":return fx.AttackMs;case "Relâchement (ms)":return fx.ReleaseMs;case "Compensation (dB)":return fx.MakeupDb;case "Plafond (dB)":return fx.LimitDb;}var p=parameter.Split('/');if(p.Length==3&&p[0]=="EQ"){var band=fx.Bands.FirstOrDefault(b=>b.IdR06==p[1]);if(band!=null)return p[2]=="Gain (dB)"?band.GainDb:p[2]=="Q"?band.Q:band.Frequency;}throw new InvalidOperationException("Paramètre audio absent : "+parameter);}
 }
}
