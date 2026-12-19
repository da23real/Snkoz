using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 internal sealed class AudioTargetR06 {internal Track Track;internal string SourceId;internal AudioAutomationR06 Assignment;}
 internal static class AudioTargetsR06 {
  internal static IEnumerable<AudioTargetR06> All(Montage model,CompositionSettingsR21 composition){foreach(var track in ProjectMidiR60.Owner(model).Tracks){if(track.Fx==null||track.Fx.Audio==null||track.Fx.Audio.AutomationsR06==null)continue;var source=composition.AllSourcesR24().FirstOrDefault(n=>n.MediaTrack==track.SourceKey15);string id=source==null?"audio:"+track.SourceKey15:source.Id;foreach(var a in track.Fx.Audio.AutomationsR06)yield return new AudioTargetR06{Track=track,SourceId=id,Assignment=a};}}
 }
 internal sealed class AutomationPassR67 {
  sealed class VisualState {internal SourceBindingR12 Binding;internal bool Local;internal List<GraphEvent15> OldTake,OriginalRaw;internal readonly List<GraphEvent15> NewRaw=new List<GraphEvent15>();internal List<AudioAutomationPointR06> OldPoints,Original,New=new List<AudioAutomationPointR06>();}
  sealed class AudioState {internal AudioAutomationR06 Assignment;internal List<AudioAutomationPointR06> Old,New=new List<AudioAutomationPointR06>();}
  readonly Montage owner;readonly CompositionSettingsR21 settings;readonly List<GraphEvent15> input;readonly double origin;readonly Dictionary<SourceBindingR12,VisualState> visual=new Dictionary<SourceBindingR12,VisualState>();readonly Dictionary<AudioAutomationR06,AudioState> audio=new Dictionary<AudioAutomationR06,AudioState>();bool remembered;internal readonly bool Erase;
  internal AutomationPassR67(Montage m,CompositionSettingsR21 s,List<GraphEvent15> events,double begin,bool erase){owner=ProjectMidiR60.Owner(m);settings=s;input=events;origin=begin;Erase=erase;}
  IEnumerable<SourceBindingR12> Targets(bool all=false){return settings.AllSourcesR24().Where(n=>all||settings.FlagsR67(n.Id).Record).SelectMany(n=>n.ControlsR12).Distinct();}
  IEnumerable<AudioAutomationR06> AudioTargets(){return AudioTargetsR06.All(owner,settings).Where(t=>settings.FlagsR67(t.SourceId).RecordAudio&&t.Assignment.Armed&&!t.Assignment.Manual).Select(t=>t.Assignment).Distinct();}
  void Remember(){if(remembered)return;remembered=true;owner.AutomationHistoryR62.Remember(()=>{foreach(var s in visual.Values){s.Binding.LocalR67=s.Local;s.Binding.TakeR67=s.OldTake;s.Binding.PointsR06=s.OldPoints;s.Binding.CachedTakeR67=null;}foreach(var s in audio.Values)s.Assignment.Points=s.Old;});}
  VisualState State(SourceBindingR12 b){VisualState s;if(visual.TryGetValue(b,out s))return s;var points=b.LocalR67&&b.PointsR06!=null?ParameterAutomationR06.Copy(b.PointsR06):(b.LocalR67?b.TakeR67:input.Where(e=>b.Input!=null&&b.Input.Matches(e))).Select(e=>new AudioAutomationPointR06{Time=b.LocalR67?e.Time:e.Time-origin,Value=e.Kind=="ResetR67"?0:e.CC==Motion27.Pitch?Motion27.Raw(e.CC,e.Value):ParameterAutomationR06.Map(b,(int)Math.Round(TboSignal15.Normalize(e)*127)),ResetR06=e.Kind=="ResetR67"}).OrderBy(p=>p.Time).ToList();points=ParameterAutomationR06.Local(points,0);s=new VisualState{Binding=b,Local=b.LocalR67,OldTake=b.TakeR67,OldPoints=b.PointsR06,Original=points,OriginalRaw=(b.LocalR67?b.TakeR67:input.Where(e=>b.Input!=null&&b.Input.Matches(e))).Select(e=>{var copy=e.Copy();if(!b.LocalR67){copy.Time-=origin;copy.End-=origin;}return copy;}).OrderBy(e=>e.Time).ToList()};visual.Add(b,s);Remember();b.LocalR67=true;b.PointsR06=ParameterAutomationR06.Copy(points);b.TakeR67=b.TakeR67.ToList();return s;}
  AudioState State(AudioAutomationR06 a){AudioState s;if(audio.TryGetValue(a,out s))return s;s=new AudioState{Assignment=a,Old=ParameterAutomationR06.Copy(a.Points)};audio.Add(a,s);Remember();a.Points=ParameterAutomationR06.Copy(a.Points);return s;}
  internal static int Bound27<T>(List<T> list,double t,Func<T,double> time,bool upper=false){
   int l=0,r=list.Count;while(l<r){int mid=l+(r-l)/2;double at=time(list[mid]);if(at<t||upper&&at==t)l=mid+1;else r=mid;}return l;
  }
  static void Put(List<AudioAutomationPointR06> points,AudioAutomationPointR06 point){
   int i=Bound27(points,point.Time-1e-7,x=>x.Time);
   if(i<points.Count&&Math.Abs(points[i].Time-point.Time)<1e-7)points[i]=point;else points.Insert(i,point);
  }
  static void Raw27(List<GraphEvent15> points,GraphEvent15 point){
   int i=Bound27(points,point.Time-1e-7,x=>x.Time);
   if(i<points.Count&&Math.Abs(points[i].Time-point.Time)<1e-7)points[i]=point;else points.Insert(i,point);
  }
  static AudioAutomationPointR06 Held27(List<AudioAutomationPointR06> points,double at){
   int i=Bound27(points,at,x=>x.Time,true)-1;
   return new AudioAutomationPointR06{Time=at,ResetR06=i<0||points[i].ResetR06,Value=i<0?0:points[i].Value};
  }
  internal void Receive(int channel,int cc,int value,double time){
   if(Erase)ErasePointR95(time);
   foreach(var a in AudioTargets().Where(a=>a.Channel==channel-1&&a.CC==cc)){var s=State(a);var p=new AudioAutomationPointR06{Time=Math.Max(0,time),Value=a.Map(value)};Put(s.New,p);Put(a.Points,new AudioAutomationPointR06{Time=p.Time,Value=p.Value});}
   var ev=new GraphEvent15{Kind="CC",Channel=channel<=16?channel-1:0,Track=channel>16?channel:-1,CC=cc,Value=value,Bits=cc==Motion27.Pitch?14:7,Time=Math.Max(0,time-origin),End=Math.Max(0,time-origin)+.001};
   foreach(var b in Targets().Where(b=>b.Input!=null&&b.Input.Matches(ev))){var s=State(b);var p=new AudioAutomationPointR06{Time=ev.Time,Value=cc==Motion27.Pitch?Motion27.Raw(cc,value):ParameterAutomationR06.Map(b,value)};Put(s.New,p);Raw27(s.NewRaw,ev.Copy());Put(b.PointsR06,new AudioAutomationPointR06{Time=p.Time,Value=p.Value});Raw27(b.TakeR67,ev.Copy());}
  }
  void ErasePointR95(double absolute){foreach(var b in Targets(true)){State(b);b.PointsR06.RemoveAll(p=>Math.Abs(p.Time-(absolute-origin))<.0005);b.TakeR67.RemoveAll(p=>Math.Abs(p.Time-(absolute-origin))<.0005);}foreach(var a in AudioTargets()){State(a);a.Points.RemoveAll(p=>Math.Abs(p.Time-absolute)<.0005);}}
  static List<AudioAutomationPointR06> Splice(List<AudioAutomationPointR06> current,List<AudioAutomationPointR06> original,List<AudioAutomationPointR06> incoming,double from,double to,bool erase){int left=Bound27(current,from,x=>x.Time),right=Bound27(current,to,x=>x.Time,true);
   var p=new List<AudioAutomationPointR06>{Held27(incoming,from)};
   for(int i=Bound27(incoming,from,x=>x.Time,true);i<incoming.Count&&incoming[i].Time<to;i++)p.Add(new AudioAutomationPointR06{Time=incoming[i].Time,Value=incoming[i].Value,ResetR06=incoming[i].ResetR06});
   p.Add(Held27(original,to));current.RemoveRange(left,right-left);current.InsertRange(left,p);return current;}
  internal void Advance(double from,double to){if(to<=from+1e-9)return;if(Erase){LayoutsR91.EraseCalls(settings,Math.Max(0,from-origin),Math.Max(0,to-origin));foreach(var b in Targets(true))State(b);foreach(var a in AudioTargets())State(a);}var armed=new HashSet<SourceBindingR12>(Targets(Erase));foreach(var s in visual.Values.Where(s=>armed.Contains(s.Binding))){double a=Math.Max(0,from-origin),z=Math.Max(0,to-origin);s.Binding.PointsR06=Splice(s.Binding.PointsR06,s.Original,s.New,a,z,Erase);int ix=Bound27(s.OriginalRaw,z,e=>e.Time,true)-1;var last=ix<0?null:s.OriginalRaw[ix];var boundary=last==null?new GraphEvent15{Kind="ResetR67",Value=-1,Time=z,End=z+.001}:last.Copy();boundary.Time=z;boundary.End=z+.001;var raw=s.Binding.TakeR67;int at=Bound27(raw,a,e=>e.Time),first=Bound27(s.NewRaw,a,e=>e.Time);raw.RemoveRange(at,Bound27(raw,z,e=>e.Time,true)-at);var add=s.NewRaw.GetRange(first,Bound27(s.NewRaw,z,e=>e.Time)-first);add.Add(boundary);raw.InsertRange(at,add);s.Binding.CachedTakeR67=null;}var armedAudio=new HashSet<AudioAutomationR06>(AudioTargets());foreach(var s in audio.Values.Where(s=>armedAudio.Contains(s.Assignment)))s.Assignment.Points=Splice(s.Assignment.Points.ToList(),s.Old,s.New,from,to,Erase);}
 }
}
