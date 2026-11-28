using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Synkoz {
 // Track deletion is occasional. Retain source lists by reference, never clone MIDI data.
 sealed class TrackUndoA01 {
  readonly List<Track> tracks;readonly int reference;readonly Dictionary<Track,Device> audioDevices;readonly Dictionary<GraphNode15,string> audioSources;
  readonly List<AudioChoiceR3> audio;
  readonly List<MidiSpan> notes;readonly List<Cc936> cc;
  readonly List<Program940> programs;readonly List<Trigger936> triggers;
  public TrackUndoA01(Montage m){tracks=m.Tracks.ToList();audioDevices=tracks.ToDictionary(t=>t,t=>t.Audio);audioSources=tracks.Select(t=>t.Fx).Concat(m.Blocks.Select(b=>b.Fx939)).Where(f=>f!=null&&f.Graph15!=null).SelectMany(f=>f.Graph15.Nodes).Where(n=>n.Kind==GraphKind15.Audio).Distinct().ToDictionary(n=>n,n=>n.MediaTrack);reference=m.ReferenceAudio;audio=m.PreviewAudio939.PreviewAudio.Select(x=>UiR2.Copy(x)).ToList();notes=m.Notes;cc=m.CC;programs=m.Programs940;triggers=m.Triggers;}
  public void Restore(Montage m){foreach(var item in audioDevices)item.Key.Audio=item.Value;foreach(var item in audioSources)item.Key.MediaTrack=item.Value;foreach(var block in m.Blocks){block.Track=block.Track>=0&&block.Track<m.Tracks.Count?tracks.IndexOf(m.Tracks[block.Track]):-1;}m.Tracks=tracks;m.ReferenceAudio=reference;m.PreviewAudio939.PreviewAudio=audio;m.Notes=notes;m.CC=cc;m.Programs940=programs;m.Triggers=triggers;}
 }
 public sealed partial class MontagePanel {
  void TrackMenuA01(ToolStripMenuItem menu){menu.DropDownItems.Clear();if(Current==null||Current.Tracks.Count==0){ItemA01(menu.DropDownItems,"Aucune piste").Enabled=false;return;}for(int i=0;i<Current.Tracks.Count;i++){int index=i;var track=Current.Tracks[i];ItemA01(menu.DropDownItems,(i+1)+" — "+(track.Midi945?"MIDI":Sources936.Label(track)),()=>DeleteTrackA01(index));}}
  bool TrackHasContentA01(int index){var track=Current.Tracks[index];var blocks=Current.Blocks.Where(b=>b.Track==index).ToArray();if(track.MidiDataR8!=null)return track.MidiDataR8.Notes.Count+track.MidiDataR8.CC.Count+track.MidiDataR8.Programs940.Count+track.MidiDataR8.Triggers.Count>0;if(track.Midi945)return Current.Notes.Count+Current.CC.Count+Current.Programs940.Count+Current.Triggers.Count>0;if(blocks.Any(b=>!string.IsNullOrEmpty(b.File)||b.Imported942||b.Sprite942)||(!track.MontageTbo15&&blocks.Any(b=>b.Video||b.Audio)))return true;return blocks.Any(b=>{var fx=b.Fx939??track.Fx;return fx!=null&&fx.Graph15!=null&&fx.Graph15.Nodes.Any(n=>n.Kind!=GraphKind15.Output);});}
  void DeleteTrackA01(int index){if(Current==null||occupied()||index<0||index>=Current.Tracks.Count)return;var blocks=Current.Blocks.Where(b=>b.Track==index).ToArray();bool graphConfirmed=blocks.Any(b=>MontageTbo15.Is(Current,b)&&DeleteBlockR11.Connected(b.Fx939??Current.Tracks[index].Fx)>0);if(!ConfirmBlocksR11(blocks))return;if(TrackHasContentA01(index)&&!graphConfirmed&&MessageBox.Show(FindForm(),"Cette piste contient des médias ou des données. Les supprimer de ce montage ?","Supprimer la piste",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes)return;if(!CompositionWorkspaceR60.CloseForTrackChangeR70(Current))return;foreach(var window in windowsR11.Values.ToArray())if(!window.IsDisposed)window.Close();if(windowsR11.Values.Any(w=>!w.IsDisposed))return;Remember940(true);bool midi=Current.Tracks[index].Midi945&&Current.Tracks[index].MidiDataR8==null;
   if(Current.Tracks[index].MontageTbo15)Current.OrderR5=null;Current.Blocks.RemoveAll(b=>b.Track==index);Current.Tracks.RemoveAt(index);foreach(var b in Current.Blocks)if(b.Track>index)b.Track--;
   if(Current.ReferenceAudio==index)Current.ReferenceAudio=-1;else if(Current.ReferenceAudio>index)Current.ReferenceAudio--;
   Current.PreviewAudio939.PreviewAudio.RemoveAll(a=>a.Track==index);foreach(var a in Current.PreviewAudio939.PreviewAudio)if(a.Track>index)a.Track--;
   if(midi){Current.Notes=new List<MidiSpan>();Current.CC=new List<Cc936>();Current.Programs940=new List<Program940>();Current.Triggers=new List<Trigger936>();}
   RemixModelR40.RemoveMissing(Current);CloseDeletedR11();selection940.Clear();clipboardA01=null;clipboardSourceA01=null;previewConfirm940=-1;
   Current.Duration=Current.Blocks.Select(b=>b.Start+b.Duration).DefaultIfEmpty(0).Max();cursor940=Math.Min(cursor940,Current.Duration);
   Changed941(Language945.T("Piste supprimée."));
  }
 }
}

