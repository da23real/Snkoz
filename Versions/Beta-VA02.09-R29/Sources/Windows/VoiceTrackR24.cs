using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Synkoz {
 internal sealed class VoiceTargetR24 {internal bool NewTrack;internal string Name = "";}
 internal sealed class VoiceSegmentR24 {internal string File;internal double Zero,Start,Duration;}
 // Voice MIDI from a project audio track: the media is read only, never rewritten.
 internal static class VoiceTrackR24 {
  internal static List<VoiceSegmentR24> Segments(Montage m,int track){
   var list=new List<VoiceSegmentR24>();
   if(m==null||track<0||track>=m.Tracks.Count)return list;
   foreach(var b in m.Blocks.Where(b=>b.Track==track&&b.Audio&&!b.Muted940&&!MontageTbo15.Is(m,b)).OrderBy(b=>b.Start)){
    string relative=string.IsNullOrEmpty(b.RawFile)?b.File:b.RawFile;
    if(string.IsNullOrEmpty(relative)||b.Duration<=0)continue;
    list.Add(new VoiceSegmentR24{File=relative,Zero=b.RawAudioZero??b.MediaOffset939,Start=b.Start,Duration=b.Duration});
   }
   return list;
  }
  internal static bool HasAudio(Montage m,int track){
   if(m==null||track<0||track>=m.Tracks.Count)return false;
   if(m.Tracks[track].Midi945)return false;
   return Engine.HasAudio(m.Tracks[track])||Segments(m,track).Count>0;
  }
  internal static void Append(Montage target,Montage part,double delta){
   foreach(var c in part.CC){var copy=UiR2.Copy(c);copy.Time=c.Time+delta;target.CC.Add(copy);}
   foreach(var n in part.Notes){var copy=n.CopyR58();copy.Start=n.Start+delta;target.Notes.Add(copy);}
   foreach(var t in part.Triggers){var copy=UiR2.Copy(t);copy.Time=t.Time+delta;target.Triggers.Add(copy);}
   foreach(var p in part.Programs940){var copy=UiR2.Copy(p);copy.Time=p.Time+delta;target.Programs940.Add(copy);}
   target.Duration=Math.Max(target.Duration,part.Duration+delta);
  }
  internal static void Retarget(Montage events,int track940){
   foreach(var c in events.CC)c.Track940=track940;
   foreach(var n in events.Notes)n.Track940=track940;
   foreach(var t in events.Triggers)t.Track940=track940;
   foreach(var p in events.Programs940)p.Track940=track940;
  }
  internal static MediaBlock Insert(Montage m,Montage events,double start,double end,VoiceTargetR24 target,int track940){
   if(m==null)throw new ArgumentNullException("m");
   if(events==null||events.Duration<=0)throw new InvalidOperationException("Aucun événement MIDI à insérer.");
   if(double.IsNaN(start)||double.IsInfinity(start)||start<0||end<=start)throw new InvalidOperationException("Plage audio invalide.");
   Retarget(events,track940);
   if(target!=null&&target.NewTrack){
    var relative=UiR2.Copy(events);Shift(relative,-start);relative.Duration=Math.Max(.001,end-start);
    string name=string.IsNullOrWhiteSpace(target.Name)?"Voix":target.Name.Trim();
    var block=MidiFileR8.Insert(m,relative,start,name);
    block.Duration=Math.Max(.001,end-start);block.EventOffset941=-start;
    m.Duration=Math.Max(m.Duration,block.Start+block.Duration);
    return block;
   }
   int main=m.Tracks.FindIndex(t=>t.Midi945&&t.MidiDataR8==null&&!t.MidiArchiveR9);
   if(main<0){main=m.Tracks.Count;m.Tracks.Add(new Track{Midi945=true,ShortName="MIDI"});}
   bool covered=m.Blocks.Any(b=>b.Track==main&&!b.Muted940&&Math.Abs(b.EventOffset941)<1e-9&&b.Start<=start+1e-6&&b.Start+b.Duration>=end-1e-6);
   if(!covered)m.Blocks.Add(new MediaBlock{Track=main,Start=start,Duration=end-start,EventOffset941=0,File=""});
   foreach(var c in events.CC)m.CC.Add(UiR2.Copy(c));
   foreach(var n in events.Notes)m.Notes.Add(n.CopyR58());
   foreach(var t in events.Triggers)m.Triggers.Add(UiR2.Copy(t));
   foreach(var p in events.Programs940)m.Programs940.Add(UiR2.Copy(p));
   m.Duration=Math.Max(m.Duration,end);
   return null;
  }
  internal static void Shift(Montage events,double delta){
   foreach(var c in events.CC)c.Time+=delta;
   foreach(var n in events.Notes)n.Start+=delta;
   foreach(var t in events.Triggers)t.Time+=delta;
   foreach(var p in events.Programs940)p.Time+=delta;
  }
 }
 public sealed partial class MontagePanel {
  async void GenerateVoiceMidiR24(int track){
   if(Current==null||occupied()||track<0||track>=Current.Tracks.Count)return;
   var m=Current;
   var segments=VoiceTrackR24.Segments(m,track);
   if(segments.Count==0){status.Text="Cette piste n’a pas d’audio à analyser.";ErrorR8.Show(this,"Cette piste n’a pas d’audio à analyser.","MIDI parl anim");return;}
   var settings=new Track();
   var destination=new VoiceTargetR24{NewTrack=!m.Tracks.Any(t=>t.Midi945&&t.MidiDataR8==null&&!t.MidiArchiveR9),Name="Voix · "+Sources936.Label(m.Tracks[track])};
   if(!VoiceSettingsR18.Show(this,settings,null,destination))return;
   try{
    var all=new Montage{Folder=m.Folder};
    foreach(var segment in segments){
     string path=Store934.MediaPath(m.Folder,segment.File);
     if(!System.IO.File.Exists(path))throw new Exception("Média introuvable : "+segment.File);
     status.Text="Analyse VoixMidi…";
     var part=await VoiceR8.AnalyzeWithUi(this,path,segment.Zero,segment.Duration,settings,"Analyse de la voix…");
     if(Current!=m)throw new Exception("Montage changé pendant l’analyse ; aucun événement inséré.");
     VoiceTrackR24.Append(all,part,segment.Start);
    }
    double start=segments.Min(s=>s.Start),end=segments.Max(s=>s.Start+s.Duration);
    int track940=settings.VoiceVirtualR8>=17?settings.VoiceVirtualR8:17+settings.VoiceChannelR8;
    VoiceTrackR24.Insert(m,all,start,end,destination,track940);
    Changed941(destination.NewTrack?"MIDI parl anim : nouvelle piste « "+destination.Name+" ».":"MIDI parl anim ajouté à la piste MIDI existante.");
   }catch(OperationCanceledException){status.Text="Analyse VoixMidi annulée.";}
   catch(Exception ex){status.Text=ex.Message;LogR9.Write(ex.ToString());ErrorR8.Show(this,ex.Message,"MIDI parl anim");}
  }
 }
}
