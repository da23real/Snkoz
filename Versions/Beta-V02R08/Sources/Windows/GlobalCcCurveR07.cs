using System;
using System.Collections.Generic;
using System.Linq;

namespace Synkoz {
 public sealed class GlobalCcCurveR07 {
  public int Channel;
  public int CC;
  public List<AudioAutomationPointR06> Points=new List<AudioAutomationPointR06>();
 }
 public sealed partial class Montage {
  public List<GlobalCcCurveR07> GlobalCcCurvesR07=new List<GlobalCcCurveR07>();
 }
 internal static class GlobalCcCurveStoreR07 {
  internal static List<GlobalCcCurveR07> All(Montage model){
   if(model.GlobalCcCurvesR07==null)model.GlobalCcCurvesR07=new List<GlobalCcCurveR07>();
   return model.GlobalCcCurvesR07;
  }
  internal static GlobalCcCurveR07 Find(Montage model,int channel,int cc){
   return All(model).FirstOrDefault(x=>x.Channel==channel&&x.CC==cc);
  }
  internal static bool Contains(Montage model,int channel,int cc){
   return Find(model,channel,cc)!=null;
  }
  internal static void Set(Montage model,int channel,int cc,IEnumerable<AudioAutomationPointR06> points){
   if(channel<1||channel>32||cc<0||cc>127||points==null)throw new InvalidOperationException("Courbe CC globale invalide.");
   var source=points.ToList();
   if(source.Any(p=>p==null))throw new InvalidOperationException("Points de courbe CC globale invalides.");
   var copy=source.Select(p=>new AudioAutomationPointR06{Time=p.Time,Value=p.Value}).OrderBy(p=>p.Time).ToList();
   if(copy.Count>2000000||copy.Any(p=>double.IsNaN(p.Time)||double.IsInfinity(p.Time)||p.Time<0||double.IsNaN(p.Value)||double.IsInfinity(p.Value)||p.Value<0||p.Value>127)||copy.Zip(copy.Skip(1),(a,b)=>a.Time>=b.Time).Any(x=>x))throw new InvalidOperationException("Points de courbe CC globale invalides.");
   var curve=Find(model,channel,cc);
   if(curve==null){curve=new GlobalCcCurveR07{Channel=channel,CC=cc};All(model).Add(curve);}
   curve.Points=copy;
  }
  internal static void Validate(Montage model){
   var curves=All(model);
   if(curves.Count>4096||curves.Any(x=>x==null)||curves.GroupBy(x=>Tuple.Create(x.Channel,x.CC)).Any(g=>g.Count()>1))throw new InvalidOperationException("Courbes CC globales invalides.");
   foreach(var curve in curves){
    if(curve.Channel<1||curve.Channel>32||curve.CC<0||curve.CC>127||curve.Points==null||curve.Points.Count>2000000||curve.Points.Any(p=>p==null||double.IsNaN(p.Time)||double.IsInfinity(p.Time)||p.Time<0||double.IsNaN(p.Value)||double.IsInfinity(p.Value)||p.Value<0||p.Value>127||p.ResetR06)||curve.Points.Zip(curve.Points.Skip(1),(a,b)=>a.Time>=b.Time).Any(x=>x))throw new InvalidOperationException("Points de courbe CC globale invalides.");
   }
  }
 }
}
