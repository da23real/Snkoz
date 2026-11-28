using System;using System.Linq;using System.Collections.Generic;using UrbanKaoz.DisplayRecorder;
namespace Synkoz {
 internal sealed class ModulationOutputR34:IDisposable {
  readonly Dictionary<string,MidiOutput.Session> ports=new Dictionary<string,MidiOutput.Session>();readonly Dictionary<string,int> values=new Dictionary<string,int>();Montage model;List<GraphEvent15> events=new List<GraphEvent15>();int cursor;double previous=-1;bool failed;
  internal static List<GraphEvent15> Gather(Montage m){if(m.ModulationEventsR34!=null)return m.ModulationEventsR34;var all=new List<GraphEvent15>();foreach(var b in m.Blocks.Where(b=>MontageTbo15.Is(m,b)&&!b.Muted940&&!m.Tracks[b.Track].Muted940)){var fx=b.Fx939??m.Tracks[b.Track].Fx;if(fx.Graph15==null)continue;var scope=MontageTbo15.Events(m,b);scope.EditorEndR9=b.Start+b.Duration;foreach(var n in fx.Graph15.Nodes.Where(n=>n.Kind==GraphKind15.Trigger&&!n.MutedR4))all.AddRange(n.ModulationR34.Generate(scope,n.Id,b.Start).Where(e=>e.Track<17&&!string.IsNullOrEmpty(e.PortR34)));}return all.OrderBy(e=>e.Time).ToList();}
  internal void Tick(Montage m,double time,bool playing){if(m==null||!playing)return;try{if(model!=m){Dispose();model=m;events=Gather(m);cursor=0;previous=-1;failed=false;}if(failed)return;if(time<previous||time-previous>.5){cursor=0;values.Clear();}var latest=new Dictionary<string,GraphEvent15>();while(cursor<events.Count&&events[cursor].Time<=time){var e=events[cursor++];latest[e.PortR34+"/"+e.Channel+"/"+e.CC]=e;}foreach(var pair in latest){var e=pair.Value;int v=(int)e.Value,old;if(values.TryGetValue(pair.Key,out old)&&old==v)continue;MidiOutput.Session port;if(!ports.TryGetValue(e.PortR34,out port)){int device=Array.IndexOf(MidiOutput.Devices(),e.PortR34);if(device<0)throw new Exception("Sortie MIDI absente : "+e.PortR34);port=new MidiOutput.Session(device);ports[e.PortR34]=port;}port.ControlR34(e.Channel+1,e.CC,v);values[pair.Key]=v;}previous=time;}catch(Exception ex){failed=true;LogR9.Write("Modulation MIDI : "+ex);Dispose();}}
  public void Dispose(){foreach(var p in ports.Values)p.Dispose();ports.Clear();values.Clear();}
 }
 public sealed partial class Montage {[System.Web.Script.Serialization.ScriptIgnore] public List<GraphEvent15> ModulationEventsR34;}
 public sealed partial class Preview936 {readonly ModulationOutputR34 modulationOutputR34=new ModulationOutputR34();}
}

