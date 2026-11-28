using System;using System.Linq;using System.Collections.Generic;using System.Runtime.CompilerServices;using System.Web.Script.Serialization;
namespace Synkoz {
 internal sealed class MidiSourceCacheR58 {
  static readonly ConditionalWeakTable<Montage,MidiSourceCacheR58> caches=new ConditionalWeakTable<Montage,MidiSourceCacheR58>();
  readonly Dictionary<string,List<GraphEvent15>> values=new Dictionary<string,List<GraphEvent15>>();
  MidiSpan[] notes;Cc936[] cc;Trigger936[] triggers;Beat936[] beats;double duration;int retained;
  internal int Builds;long revision;
  internal static MidiSourceCacheR58 For(Montage m){return caches.GetValue(m,x=>new MidiSourceCacheR58());}
  internal static List<GraphEvent15> Source(MidiFilterR4 f,Montage m,string id,bool catalog){return For(m).Get(f,m,id,catalog);}
  bool Same(Montage m){
   if(notes==null||duration!=m.Duration||notes.Length!=m.Notes.Count||cc.Length!=m.CC.Count||triggers.Length!=m.Triggers.Count||beats.Length!=m.Beats.Count)return false;
   for(int i=0;i<notes.Length;i++){var a=notes[i];var b=m.Notes[i];if(a.Start!=b.Start||a.Duration!=b.Duration||a.Note!=b.Note||a.Velocity!=b.Velocity||a.Channel!=b.Channel||a.Track940!=b.Track940||a.Delay07!=b.Delay07||a.Repeat07!=b.Repeat07||a.Output54!=b.Output54||a.Origin54!=b.Origin54)return false;}
   for(int i=0;i<cc.Length;i++){var a=cc[i];var b=m.CC[i];if(a.Time!=b.Time||a.Number!=b.Number||a.Value!=b.Value||a.Channel!=b.Channel||a.Track940!=b.Track940||a.Bits15!=b.Bits15||a.StateOnlyR9!=b.StateOnlyR9||a.Output54!=b.Output54||a.Origin54!=b.Origin54)return false;}
   for(int i=0;i<triggers.Length;i++){var a=triggers[i];var b=m.Triggers[i];if(a.Time!=b.Time||a.Note!=b.Note||a.VelocityA01!=b.VelocityA01||a.Channel!=b.Channel||a.Track940!=b.Track940||a.Delay07!=b.Delay07||a.Repeat07!=b.Repeat07||a.Output54!=b.Output54||a.Origin54!=b.Origin54)return false;}
   for(int i=0;i<beats.Length;i++)if(beats[i].Time!=m.Beats[i].Time||beats[i].Beat!=m.Beats[i].Beat)return false;
   return true;
  }
  void Ensure(Montage m){if(!Same(m)){values.Clear();retained=0;notes=m.Notes.Select(x=>x.CopyR58()).ToArray();cc=m.CC.Select(x=>x.CopyR58()).ToArray();triggers=m.Triggers.Select(x=>x.CopyR58()).ToArray();beats=m.Beats.Select(x=>x.CopyR58()).ToArray();duration=m.Duration;revision++;}}
  internal long DataRevision(Montage m){lock(this){Ensure(m);return revision;}}
  List<GraphEvent15> Get(MidiFilterR4 f,Montage m,string id,bool catalog){lock(this){
   Ensure(m);
   string key=new JavaScriptSerializer().Serialize(new object[]{id,catalog,f});List<GraphEvent15> result;
   if(!values.TryGetValue(key,out result)){result=MidiScopeR9.SourceUncachedR58(f,m,id,catalog);Builds++;
    // Bound retained streams. A very large source still works without retention.
    if(result.Count<=250000){if(values.Count>=4||retained+result.Count>250000){values.Clear();retained=0;}values[key]=result;retained+=result.Count;}
   }
   // Callers may alter events; cached instances never escape.
   return result.Select(x=>x.Copy()).ToList();
  }}
 }
}
