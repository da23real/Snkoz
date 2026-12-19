using System;using System.Linq;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
namespace Synkoz {
 internal static class RenderAudioR24 {
  internal static List<AudioChoiceR3> Choices(Montage m){return AudioMixR10.Choices(m);}
  internal static List<AudioChoiceR3> Choices(Montage m,bool usePreview){return Choices(m);}
  internal static Montage Selected(Montage m,bool usePreview=true){var copy=Engine.Snapshot936(m);ConfigureExport(copy);return copy;}
  internal static void ConfigureExport(Montage m,bool usePreview=false){m.PreviewAudio939=m.PreviewAudio939??new TrackFx936();m.PreviewAudio939.PreviewAudio=Choices(m);m.PreviewAudio939.PreviewAudioMode=2;}
  internal static string Summary(Montage m){var choices=Choices(m);int videos=m.Tracks.Select((t,i)=>new{t,i}).Count(x=>x.t.Video!=null&&!x.t.MontageTbo15&&!x.t.Muted940&&m.Blocks.Any(b=>b.Track==x.i&&b.Video&&!b.Muted940));return "Sources : "+choices.Count+" audio, "+videos+" vidéos\nMixage audio"+(choices.Count>0?" : "+string.Join(", ",choices.Select(c=>Sources936.Label(m.Tracks[c.Track]))):" : silence")+"\n"+(m.RemixAudioFollowsR24?"Audio selon l’ordre des blocs":"Audio dans l’ordre d’origine ; silence après sa fin");}
 }
}
