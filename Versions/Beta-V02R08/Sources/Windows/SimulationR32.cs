using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;using System.Runtime.CompilerServices;using System.Globalization;using System.Windows.Forms;
namespace Synkoz {
 internal sealed class SimulationBindingR32 {
  internal object Owner;internal string Path,Label;internal double Min,Max;internal double? InitialValue;internal int Places;internal bool Duration;
  static readonly ConditionalWeakTable<Control,SimulationBindingR32> bindings=new ConditionalWeakTable<Control,SimulationBindingR32>();
  internal static void Attach(Control c,object owner,string path,double min,double max,int places,string label=null){if(owner==null||path==null)return;bindings.Remove(c);bindings.Add(c,new SimulationBindingR32{Owner=owner,Path=path,Min=min,Max=max,Places=places,Label=label});}
  internal static SimulationBindingR32 Get(Control c){SimulationBindingR32 b;return bindings.TryGetValue(c,out b)?b:null;}
  internal static void Title(Control c,string title){var b=Get(c);if(b!=null&&b.Label==null)b.Label=title;}
 }
 internal sealed class SimulationParameterR32 {
  internal string NodeId,EffectId,Path,Label,Module;internal bool Node,Duration;internal double Min,Max,Start,Delta=30;internal double? NullValue;internal int Places,Steps=3;
  internal string Key{get{return (Node?"N":"E")+(Node?NodeId:EffectId)+"/"+Path;}}
  internal object Root(TrackFx936 fx){object root=Node?(object)fx.Graph15.Nodes.FirstOrDefault(n=>n.Id==NodeId):fx.Effects.FirstOrDefault(e=>e.IdR8==EffectId);if(root==null)throw new InvalidOperationException("Module supprimé : "+Module);return root;}
  internal static MemberInfo Member(object o,string name){return (MemberInfo)o.GetType().GetField(name)??o.GetType().GetProperty(name);}
  internal static object Read(object o,MemberInfo m){if(m==null)throw new InvalidOperationException("Paramètre absent.");var f=m as FieldInfo;return f!=null?f.GetValue(o):((PropertyInfo)m).GetValue(o,null);}
  internal static void Write(object o,MemberInfo m,object value){var f=m as FieldInfo;if(f!=null)f.SetValue(o,value);else ((PropertyInfo)m).SetValue(o,value,null);}
  internal object Parent(TrackFx936 fx,out MemberInfo last){object o=Root(fx);var names=Path.Split('.');for(int i=0;i<names.Length-1;i++)o=o is IList?((IList)o)[int.Parse(names[i])]:Read(o,Member(o,names[i]));last=Member(o,names.Last());return o;}
  internal double Value(TrackFx936 fx){MemberInfo m;var o=Parent(fx,out m);var v=Read(o,m);return Duration?Array.IndexOf(Durations,(Length936)v):v==null&&NullValue.HasValue?NullValue.Value:Convert.ToDouble(v,CultureInfo.InvariantCulture);}
  internal static readonly Length936[] Durations={Length936.Tick,Length936.Octuple_croche,Length936.Quadruple_croche,Length936.Double_croche,Length936.Croche,Length936.Noire,Length936.Blanche,Length936.Mesure};
  internal void Set(TrackFx936 fx,double v){MemberInfo m;var o=Parent(fx,out m);Type type=m is FieldInfo?((FieldInfo)m).FieldType:((PropertyInfo)m).PropertyType;Write(o,m,Duration?(object)Durations[(int)v]:Convert.ChangeType(v,Nullable.GetUnderlyingType(type)??type,CultureInfo.InvariantCulture));}
  internal string Format(double v){return Duration?Durations[(int)v].ToString().Replace('_',' '):v.ToString("0.######",CultureInfo.CurrentCulture);}
  internal double[] Values(){if(Steps<1||Steps>100000)throw new InvalidOperationException("Choisis entre 1 et 100 000 crans.");if(double.IsNaN(Delta)||double.IsInfinity(Delta)||Start+Delta<Min-1e-8||Start+Delta>Max+1e-8)throw new InvalidOperationException(Module+" — "+Label+" : arrivée hors limites ("+Min+" à "+Max+").");if(Delta==0)return new[]{Start};var values=new List<double>{Start};var seen=new HashSet<double>{Start};for(int i=1;i<=Steps;i++){double v=Math.Round(Start+Delta*i/Steps,Places,MidpointRounding.AwayFromZero);if(v>=Min&&v<=Max&&seen.Add(v))values.Add(v);}return values.ToArray();}
  internal SimulationParameterR32 Copy(){return (SimulationParameterR32)MemberwiseClone();}
 }
 internal sealed class SimulationSessionR32 {
  internal bool Enabled;internal readonly Dictionary<string,SimulationParameterR32> Selected=new Dictionary<string,SimulationParameterR32>();internal event Action Changed;
  internal void Toggle(){Enabled=!Enabled;Notify();}internal void Notify(){if(Changed!=null)Changed();}
 }
 internal sealed class SimulationPlanR32 {
  internal readonly SimulationParameterR32[] Parameters;internal readonly double[][] Values;internal readonly int Mode;internal readonly long Count,Total;internal readonly int Seed;
  internal SimulationPlanR32(IEnumerable<SimulationParameterR32> parameters,int mode,int randomCount,int seed){Parameters=parameters.Select(p=>p.Copy()).ToArray();if(Parameters.Length==0)throw new InvalidOperationException("Coche au moins un paramètre dans un module.");Values=Parameters.Select(p=>p.Values()).ToArray();Mode=mode;Seed=seed;long product=1,sum=0;try{checked{foreach(var a in Values){product*=a.Length;sum+=a.Length-1;}}}catch(OverflowException){throw new InvalidOperationException("Trop de combinaisons : réduis le nombre de crans ou de paramètres.");}Total=product-1;Count=mode==0?sum:mode==1?Total:Math.Min(Total,Math.Max(0,randomCount));if(Count==0)throw new InvalidOperationException("Aucune variation distincte : augmente l’écart ou réduis les crans.");}
  internal double[] Decode(long id){var a=new double[Values.Length];for(int i=0;i<a.Length;i++){a[i]=Values[i][id%Values[i].Length];id/=Values[i].Length;}return a;}
  static long Below(Random random,long max){var bytes=new byte[8];ulong bound=(ulong)max,limit=ulong.MaxValue-(ulong.MaxValue%bound),v;do{random.NextBytes(bytes);v=BitConverter.ToUInt64(bytes,0);}while(v>=limit);return (long)(v%bound);}
  internal IEnumerable<double[]> Runs(){if(Mode==0){for(int p=0;p<Values.Length;p++)for(int j=1;j<Values[p].Length;j++){var a=Values.Select(v=>v[0]).ToArray();a[p]=Values[p][j];yield return a;}yield break;}if(Mode==1){for(long i=1;i<=Total;i++)yield return Decode(i);yield break;}var random=new Random(Seed);var swaps=new Dictionary<long,long>();for(long i=0;i<Count;i++){long remaining=Total-i,pick=Below(random,remaining),value,last;value=swaps.TryGetValue(pick,out value)?value:pick;last=swaps.TryGetValue(remaining-1,out last)?last:remaining-1;swaps[pick]=last;swaps.Remove(remaining-1);yield return Decode(value+1);}}
 }
}
