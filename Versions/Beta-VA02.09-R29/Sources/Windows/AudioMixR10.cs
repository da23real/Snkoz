using System.Collections.Generic;
using System.Linq;

namespace Synkoz {
 public sealed partial class Track {public bool AudioMixOffR10;}
 internal static class AudioMixR10 {
  internal static bool Enabled(Track track){return track!=null&&!track.AudioMixOffR10;}
  internal static bool Mixable(Montage m,int index){
   if(m==null||index<0||index>=m.Tracks.Count)return false;
   var track=m.Tracks[index];
   return Enabled(track)&&Engine.HasAudio(track)&&!track.Muted940&&!track.MuteAudioR21&&m.Blocks.Any(b=>b.Track==index&&b.Audio&&!b.Muted940);
  }
  internal static List<AudioChoiceR3> Choices(Montage m){
   var result=new List<AudioChoiceR3>();
   if(m==null)return result;
   for(int i=0;i<m.Tracks.Count;i++)if(Mixable(m,i))result.Add(new AudioChoiceR3{Track=i,GainDb=0});
   return result;
  }
  internal static void SilenceAll(Montage m){foreach(var track in m.Tracks)track.AudioMixOffR10=true;}
  internal static void CopyAudioSettings(Montage from,Montage to){
   if(from==null||to==null)return;
   foreach(var target in to.Tracks){var source=from.Tracks.FirstOrDefault(t=>t.SourceKey15==target.SourceKey15);if(source==null)continue;target.AudioMixOffR10=source.AudioMixOffR10;target.Muted940=source.Muted940;target.MuteAudioR21=source.MuteAudioR21;if(target.Fx==null)target.Fx=new TrackFx936();if(source.Fx!=null&&source.Fx.Audio!=null)target.Fx.Audio=UiR2.Copy(source.Fx.Audio);}
  }
  internal static string Summary(Montage m){var choices=Choices(m);return choices.Count==0?"Aucune piste audio active":string.Join(", ",choices.Select(c=>Sources936.Label(m.Tracks[c.Track])));}
 }
}
