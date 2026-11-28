using System;using System.Linq;using System.Collections.Generic;using System.Windows.Forms;
namespace Synkoz {
 // Read-only interpretation: never rewrite recorded marks. The legacy writer
 // subtracted uint ticks before converting to double (2^32 / 384 beats).
 internal static class MusicRepairR59 {
  internal const double Period=4294967296.0/384.0;
  internal static bool Finite(double n){return !double.IsNaN(n)&&!double.IsInfinity(n);}
  internal static Beat936[] Read(IEnumerable<Beat936> source){
   var raw=source.Where(x=>x!=null&&Finite(x.Time)&&Finite(x.Beat)).OrderBy(x=>x.Time).GroupBy(x=>x.Time).Select(g=>g.Last()).ToArray();
   var result=new List<Beat936>();var rates=new Queue<double>();double offset=0;int repaired=0;
   for(int i=0;i<raw.Length;i++){
    double beat=raw[i].Beat;
    if(i>0){double dt=raw[i].Time-raw[i-1].Time,delta=beat-raw[i-1].Beat;
     // Only unwrap a half-period discontinuity: ordinary tempo changes stay exact.
     if(Math.Abs(delta)>Period/2){delta-=Math.Round(delta/Period)*Period;repaired++;}
     if(delta<=0){var ordered=rates.OrderBy(x=>x).ToArray();double rate=ordered.Length==0?2:ordered[ordered.Length/2];delta=dt*rate;repaired++;}
     else {double rate=delta/dt;if(Finite(rate)&&rate>0){rates.Enqueue(rate);if(rates.Count>24)rates.Dequeue();}}
     double expected=result[result.Count-1].Beat+delta;
     // Preserve the original doubles exactly until a discontinuity occurs.
     if(repaired>0)offset=expected-beat;
    }
    result.Add(new Beat936{Time=raw[i].Time,Beat=beat+offset});
   }
   return result.ToArray();
  }
 }
 internal static class StudioBoundsR59 {
  internal static decimal Value(double value,NumericUpDown control){if(!MusicRepairR59.Finite(value))return control.Minimum;return (decimal)Math.Max((double)control.Minimum,Math.Min((double)control.Maximum,value));}
  internal static void SetEnd(Montage m,NumericUpDown end,params NumericUpDown[] others){double value=MusicalTimeR11.Beat(m,Math.Max(.001,m.Duration))+1;decimal max=MusicRepairR59.Finite(value)?(decimal)Math.Min(1e20,Math.Max(10000000,Math.Ceiling(value))):10000000;end.Maximum=max;foreach(var n in others)n.Maximum=max;end.Value=Value(value,end);}
 }
}
