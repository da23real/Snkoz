using System;
using System.Linq;
using System.Collections.Generic;

namespace Synkoz {
 internal static class GlobalMidiR12 {
  internal static Track Find(Montage m){
   if(m==null)return null;
   return m.Tracks.FirstOrDefault(t=>t.Midi945&&t.MidiDataR8==null&&string.Equals(t.ShortName,"MIDI",StringComparison.OrdinalIgnoreCase))
    ??m.Tracks.FirstOrDefault(t=>t.Midi945&&t.MidiDataR8==null)
    ??m.Tracks.FirstOrDefault(t=>t.Midi945);
  }

  internal static void Insert(Montage m,Montage data,double origin){
   if(m==null||data==null)return;
   int montageTrack=MontageTbo15.EnsureMontage(m);
   var blocks=montageTrack<0?new MediaBlock[0]:m.Blocks.Where(b=>b.Track==montageTrack&&b.Video&&b.Start<origin+data.Duration&&b.Start+b.Duration>origin).OrderBy(b=>b.Start).ToArray();
   if(blocks.Length==0)blocks=new[]{new MediaBlock{Track=Math.Max(0,montageTrack),Start=origin,Duration=Math.Max(.001,data.Duration),Video=true,TransparentR7=true}};
   if(!data.CC.Any(c=>c.Time<data.Duration)&&!data.Notes.Any(n=>n.Start<data.Duration)&&!data.Triggers.Any(n=>n.Time<data.Duration)&&!data.Programs940.Any(p=>p.Time<data.Duration)&&!data.ToolMidiR78.Any(e=>e.Time<data.Duration))return;
   var midi=Find(m);
   var target=midi!=null&&midi.MidiDataR8!=null?midi.MidiDataR8:m;
   foreach(var block in blocks){double at=Math.Max(origin,block.Start),duration=Math.Min(data.Duration,block.Start+block.Duration-at);if(duration>0)AddEvents(target,data,at,duration);}
   if(midi==null){MidiBlocks945.Ensure(m);midi=Find(m);}
   if(midi==null)throw new InvalidOperationException("Piste MIDI globale absente.");
   int midiTrack=m.Tracks.IndexOf(midi);
   foreach(var block in blocks){double at=Math.Max(origin,block.Start),duration=Math.Min(data.Duration,block.Start+block.Duration-at);if(duration<=0)continue;if(!m.Blocks.Any(b=>b.Track==midiTrack&&b.Start<at+duration-1e-9&&b.Start+b.Duration>at+1e-9))m.Blocks.Add(new MediaBlock{Track=midiTrack,Start=at,Duration=duration,File=""});}
   m.Duration=Math.Max(m.Duration,origin+data.Duration);
  }

  static void AddEvents(Montage target,Montage data,double at,double duration){
   if(target==null)return;
   foreach(var cc in data.CC.Where(c=>c.Time<duration)){var copy=cc.CopyR58();copy.Time+=at;target.CC.Add(copy);}
   foreach(var note in data.Notes.Where(n=>n.Start<duration)){var copy=note.CopyR58();copy.Start+=at;copy.Duration=Math.Max(.001,Math.Min(copy.Duration,duration-note.Start));target.Notes.Add(copy);}
   foreach(var note in data.Triggers.Where(n=>n.Time<duration)){var copy=note.CopyR58();copy.Time+=at;target.Triggers.Add(copy);}
   foreach(var program in data.Programs940.Where(p=>p.Time<duration)){var copy=UiR2.Copy(program);copy.Time+=at;target.Programs940.Add(copy);}
   foreach(var tool in data.ToolMidiR78.Where(e=>e.Time<duration)){var copy=tool.Copy();copy.Time+=at;copy.End=Math.Min(duration,tool.End>tool.Time?tool.End:duration)+at;target.ToolMidiR78.Add(copy);}
   target.Duration=Math.Max(target.Duration,at+duration);
  }
 }
}
