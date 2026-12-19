using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace Synkoz {
 public sealed class MidiRouteR52 {public string Track="",Device="";public int Channel=-1;}
 public sealed partial class TrackFx936 {public List<MidiRouteR52> MidiPreviewR52=new List<MidiRouteR52>();}
 internal interface IMidiPortR52:IDisposable {void Send(int message);void Reset();}
 internal sealed class MidiPortR52:IMidiPortR52 {
  IntPtr handle;
  [DllImport("winmm.dll")]static extern int midiOutOpen(out IntPtr h,int id,IntPtr cb,IntPtr instance,int flags);
  [DllImport("winmm.dll")]static extern int midiOutShortMsg(IntPtr h,int msg);
  [DllImport("winmm.dll")]static extern int midiOutReset(IntPtr h);
  [DllImport("winmm.dll")]static extern int midiOutClose(IntPtr h);
  internal MidiPortR52(string name){int id=Array.IndexOf(UrbanKaoz.DisplayRecorder.MidiOutput.Devices(),name);if(id<0)throw new IOException("Sortie MIDI absente : "+name);Check(midiOutOpen(out handle,id,IntPtr.Zero,IntPtr.Zero,0));}
  static void Check(int value){if(value!=0)throw new IOException("Sortie MIDI Windows : erreur "+value);}
  public void Send(int message){if(handle==IntPtr.Zero)throw new ObjectDisposedException("MIDI");Check(midiOutShortMsg(handle,message));}
  public void Reset(){if(handle!=IntPtr.Zero){midiOutReset(handle);for(int c=0;c<16;c++){midiOutShortMsg(handle,0xB0|c|(64<<8));midiOutShortMsg(handle,0xB0|c|(123<<8));midiOutShortMsg(handle,0xB0|c|(120<<8));}}}
  public void Dispose(){if(handle!=IntPtr.Zero){Reset();midiOutClose(handle);handle=IntPtr.Zero;}}
 }
 internal sealed class MidiPreviewEventR52 {internal string Device;internal double Time;internal int Message,Order;}
 internal sealed class MidiPlaybackR52:IDisposable {
  readonly object gate=new object();readonly Func<string,IMidiPortR52> open;
  readonly Dictionary<string,IMidiPortR52> ports=new Dictionary<string,IMidiPortR52>();
  List<MidiPreviewEventR52> events=new List<MidiPreviewEventR52>();readonly System.Threading.Timer timer;
  Montage model;int cursor;bool playing,failed,disposed;double anchor,wall,end=double.PositiveInfinity;string routing="";readonly Stopwatch watch=Stopwatch.StartNew();
  internal string Error {get;private set;}
  internal MidiPlaybackR52(Func<string,IMidiPortR52> factory=null,bool background=true){open=factory??(name=>new MidiPortR52(name));if(background)timer=new System.Threading.Timer(_=>Pump(),null,0,4);}
  internal static List<MidiPreviewEventR52> Gather(Montage m){var all=new List<MidiPreviewEventR52>();foreach(var route in m.PreviewAudio939.MidiPreviewR52){if(string.IsNullOrEmpty(route.Device))continue;int index=m.Tracks.FindIndex(t=>t.SourceKey15==route.Track&&t.Midi945);if(index<0||m.Tracks[index].Muted940)continue;var source=m.Tracks[index].MidiDataR8??m;double shift=MidiShiftR21Util.Of(m.Tracks[index]);Func<int,int> channel=c=>route.Channel>=0?route.Channel:c;
    foreach(var b in m.Blocks.Where(b=>b.Track==index&&!b.Muted940)){double begin=b.Start+b.EventOffset941,end=begin+b.Duration;Action<double,int,int> add=(time,msg,order)=>all.Add(new MidiPreviewEventR52{Device=route.Device,Time=time-b.EventOffset941,Message=msg,Order=order});
     foreach(var n in source.Notes.Where(n=>n.Start<end&&n.Start+n.Duration>begin&&n.Velocity>0&&n.Channel>=0&&n.Channel<16)){int ch=channel(n.Channel);add(Math.Max(begin,n.Start)+shift,0x90|ch|(n.Note<<8)|(Math.Min(127,n.Velocity)<<16),2);add(Math.Min(end,n.Start+n.Duration)+shift,0x80|ch|(n.Note<<8),0);}
     foreach(var c in source.CC.Where(c=>c.Time>=begin&&c.Time<end&&c.Value>=0&&c.Channel>=0&&c.Channel<16))add(c.Time+shift,0xB0|channel(c.Channel)|(c.Number<<8)|(Math.Min(127,c.Value)<<16),1);
     foreach(var p in source.Programs940.Where(p=>p.Time>=begin&&p.Time<end&&p.Channel>=0&&p.Channel<16))add(p.Time+shift,0xC0|channel(p.Channel)|(p.Value<<8),1);
    }
   }return all.OrderBy(e=>e.Time).ThenBy(e=>e.Order).ToList();}
  void Reset(){foreach(var p in ports.Values){try{p.Dispose();}catch(Exception ex){LogR9.Write("Arrêt preview MIDI : "+ex);}}ports.Clear();}
  int Lower(double time){int lo=0,hi=events.Count;while(lo<hi){int mid=(lo+hi)/2;if(events[mid].Time<time-1e-8)lo=mid+1;else hi=mid;}return lo;}
  internal void Sync(Montage m,double time,bool run,bool discontinuity=false,double limit=double.PositiveInfinity){lock(gate){if(disposed)return;end=limit;string key=m==null?"":string.Join("|",m.PreviewAudio939.MidiPreviewR52.Select(r=>r.Track+":"+r.Device+":"+r.Channel));bool changed=model!=m||key!=routing;if(changed){Reset();model=m;routing=key;events=m==null?new List<MidiPreviewEventR52>():Gather(m);playing=false;failed=false;Error=null;}
    if(!run){if(playing)Reset();playing=false;failed=false;anchor=time;return;}
    double predicted=anchor+watch.Elapsed.TotalSeconds-wall;
    if(!playing||discontinuity||Math.Abs(predicted-time)>.15){Reset();if(!playing&&m!=null)events=Gather(m);cursor=Lower(time);anchor=time;wall=watch.Elapsed.TotalSeconds;failed=false;RestoreState(time);}else if(Math.Abs(predicted-time)>.025){anchor=time;wall=watch.Elapsed.TotalSeconds;}
    playing=true;SendDue(time);
  }}
  void Send(MidiPreviewEventR52 e){IMidiPortR52 port;if(!ports.TryGetValue(e.Device,out port)){port=open(e.Device);ports[e.Device]=port;}port.Send(e.Message);}
  void Fail(Exception ex){failed=true;Error=ex.Message;LogR9.Write("Preview MIDI : "+ex);Reset();}
  void RestoreState(double time){try{var state=new Dictionary<string,MidiPreviewEventR52>();var held=new Dictionary<string,MidiPreviewEventR52>();for(int i=0;i<cursor;i++){var e=events[i];int kind=e.Message&240,ch=e.Message&15,n=e.Message>>8&127;string k=e.Device+":"+ch+":"+n;if(kind==0xB0||kind==0xC0)state[k+":"+kind]=e;else if(kind==0x90)held[k]=e;else if(kind==0x80)held.Remove(k);}foreach(var e in state.Values.OrderBy(x=>x.Time))Send(e);foreach(var e in held.Values.Where(e=>(e.Message&15)!=9))Send(e);}catch(Exception ex){Fail(ex);}}
  void SendDue(double time){if(failed)return;try{while(cursor<events.Count&&events[cursor].Time<=time+1e-8&&events[cursor].Time<end){Send(events[cursor++]);}if(time>=end){Reset();playing=false;}}catch(Exception ex){Fail(ex);}}
  void Pump(){lock(gate){if(playing&&!failed&&!disposed)SendDue(anchor+watch.Elapsed.TotalSeconds-wall);}}
  internal void AdvanceForTest(double time){lock(gate)SendDue(time);}
  public void Dispose(){lock(gate){if(disposed)return;disposed=true;playing=false;Reset();}if(timer!=null)timer.Dispose();}
 }
 internal static class MidiPreviewSettingsR52 {
  internal static Action Add(FlowLayoutPanel panel,Montage m,TrackFx936 fx){panel.Controls.Add(new Label{Text="Sorties MIDI pendant la lecture du preview",AutoSize=true});
   string[] devices;try{devices=UrbanKaoz.DisplayRecorder.MidiOutput.Devices();}catch(Exception ex){devices=new string[0];LogR9.Write("Liste sorties MIDI : "+ex);}
   var rows=new List<Tuple<string,ComboBox,ComboBox>>();foreach(var t in m.Tracks.Where(t=>t.Midi945&&!t.MidiArchiveR9)){var route=fx.MidiPreviewR52.FirstOrDefault(x=>x.Track==t.SourceKey15);var row=new FlowLayoutPanel{Width=640,Height=58,WrapContents=false};var name=new Label{Text=Sources936.Label(t),Width=190,Height=50};var port=new ScrollComboR8{DropDownStyle=ComboBoxStyle.DropDownList,Width=280};port.Items.Add("Désactivée");port.Items.AddRange(devices);if(route!=null&&!string.IsNullOrEmpty(route.Device)&&!devices.Contains(route.Device))port.Items.Add(route.Device);port.SelectedIndex=route==null?0:Math.Max(0,port.Items.IndexOf(route.Device));var channel=new ScrollComboR8{DropDownStyle=ComboBoxStyle.DropDownList,Width=130};channel.Items.Add("Canal original");for(int i=1;i<=16;i++)channel.Items.Add("Canal "+i);channel.SelectedIndex=route==null?0:route.Channel+1;row.Controls.AddRange(new Control[]{name,port,channel});panel.Controls.Add(row);EffectsForm936.ThemeR52(row);rows.Add(Tuple.Create(t.SourceKey15,(ComboBox)port,(ComboBox)channel));}
   panel.Controls.Add(new Label{Text="Ports physiques ou synthétiseurs Windows, dont Microsoft GS Wavetable s’il est disponible.\nLe MIDI est joué à la lecture ; son audio n’est pas incorporé au fichier vidéo exporté.",AutoSize=true,MaximumSize=new System.Drawing.Size(630,0)});
   return ()=>{fx.MidiPreviewR52=rows.Where(x=>x.Item2.SelectedIndex>0).Select(x=>new MidiRouteR52{Track=x.Item1,Device=x.Item2.Text,Channel=x.Item3.SelectedIndex-1}).ToList();};
  }
 }
 public sealed partial class Preview936 {
  Montage midiModelR52;bool midiStartingR52;
  readonly MidiPlaybackR52 midiPlaybackR52=new MidiPlaybackR52();System.Windows.Forms.Timer midiClockR52;
  void InitMidiOutputR52(){midiClockR52=new System.Windows.Forms.Timer{Interval=20};midiClockR52.Tick+=delegate{SyncMidiOutputR52(false);};midiClockR52.Start();Disposed+=delegate{midiClockR52.Dispose();midiPlaybackR52.Dispose();};}
  void SyncMidiOutputR52(bool jump){if(player==null)return;double p=player.Position;bool running=!rendering&&!dragging&&player.PlayingR10&&p<duration;if(running&&midiStartingR52){midiStartingR52=false;if(p<.1)midiPlaybackR52.Sync(midiModelR52??timingR11,timelineOrigin,true,true,timelineOrigin+duration);}midiPlaybackR52.Sync(midiModelR52??timingR11,timelineOrigin+p,running,jump,timelineOrigin+duration);if(midiPlaybackR52.Error!=null)status.Text="Preview MIDI : "+midiPlaybackR52.Error;}
 }
}
