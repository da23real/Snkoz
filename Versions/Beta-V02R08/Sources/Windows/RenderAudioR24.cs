using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal static class RenderAudioR24 {
  internal static List<AudioChoiceR3> Choices(Montage m){var fx=m.PreviewAudio939??new TrackFx936();var result=fx.PreviewAudioMode==2?fx.PreviewAudio.ToList():fx.PreviewAudioMode==0&&m.ReferenceAudio>=0?new List<AudioChoiceR3>{new AudioChoiceR3{Track=m.ReferenceAudio}}:new List<AudioChoiceR3>();return Filter(m,result);}
  internal static List<AudioChoiceR3> Choices(Montage m,bool usePreview){return usePreview?Choices(m):Filter(m,Enumerable.Range(0,m.Tracks.Count).Select(i=>new AudioChoiceR3{Track=i}).ToList());}
  static List<AudioChoiceR3> Filter(Montage m,List<AudioChoiceR3> choices){return choices.Where(c=>c.Track>=0&&c.Track<m.Tracks.Count&&Engine.HasAudio(m.Tracks[c.Track])&&!m.Tracks[c.Track].Muted940&&!m.Tracks[c.Track].MuteAudioR21&&m.Blocks.Any(b=>b.Track==c.Track&&b.Audio&&!b.Muted940)).GroupBy(c=>c.Track).Select(g=>g.First()).ToList();}
  internal static Montage Selected(Montage m,bool usePreview=true){var copy=Engine.Snapshot936(m);ConfigureExport(copy,usePreview);return copy;}
  internal static void ConfigureExport(Montage m,bool usePreview){m.PreviewAudio939=m.PreviewAudio939??new TrackFx936();m.PreviewAudio939.PreviewAudio=Choices(m,usePreview);m.PreviewAudio939.PreviewAudioMode=2;}
  internal static string Summary(Montage m){var choices=Choices(m);int videos=m.Tracks.Select((t,i)=>new{t,i}).Count(x=>x.t.Video!=null&&!x.t.MontageTbo15&&!x.t.Muted940&&m.Blocks.Any(b=>b.Track==x.i&&b.Video&&!b.Muted940));string mode=m.PreviewAudio939.PreviewAudioMode==0?"Audio de référence":m.PreviewAudio939.PreviewAudioMode==1?"Audio désactivé":"Audio des pistes sélectionnées";return "Sources : "+choices.Count+" audio, "+videos+" vidéos\n"+mode+(choices.Count>0?" : "+string.Join(", ",choices.Select(c=>Sources936.Label(m.Tracks[c.Track]))):"")+"\n"+(m.RemixAudioFollowsR24?"Audio selon l’ordre des blocs":"Audio dans l’ordre d’origine ; silence après sa fin");}
 }
}
