using System;using System.Linq;using System.Drawing;using System.Windows.Forms;using System.Web.Script.Serialization;
namespace Synkoz {
 public sealed partial class Montage {internal Montage PreviewAudioOwnerR23;}
 internal static class PreviewAudioContextR23 {
  internal static Montage Owner(Montage m){while(m.PreviewAudioOwnerR23!=null&&m.PreviewAudioOwnerR23!=m)m=m.PreviewAudioOwnerR23;return m;}
  internal static void Copy(Montage from,Montage to){var owner=Owner(from);to.PreviewAudio939=UiR2.Copy(owner.PreviewAudio939??new TrackFx936());to.ReferenceAudio=owner.ReferenceAudio;
   // Track identities, rather than row numbers, keep choices correct in an editor model.
   foreach(var choice in to.PreviewAudio939.PreviewAudio){choice.Track=choice.Track>=0&&choice.Track<owner.Tracks.Count?to.Tracks.FindIndex(t=>t.SourceKey15==owner.Tracks[choice.Track].SourceKey15):-1;}
   to.ReferenceAudio=owner.ReferenceAudio>=0&&owner.ReferenceAudio<owner.Tracks.Count?to.Tracks.FindIndex(t=>t.SourceKey15==owner.Tracks[owner.ReferenceAudio].SourceKey15):-1;
   if(owner!=from)foreach(var t in to.Tracks){var source=owner.Tracks.FirstOrDefault(x=>x.SourceKey15==t.SourceKey15);if(source==null)continue;t.Audio=source.Audio;t.Muted940=source.Muted940;t.MuteAudioR21=source.MuteAudioR21;t.Fx.Audio=UiR2.Copy(source.Fx.Audio);t.Fx.AudioDelayR5=source.Fx.AudioShift;}
  }
  internal static string Signature(Montage m){return new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Serialize(new{m.PreviewAudio939.PreviewAudioMode,m.PreviewAudio939.PreviewAudio,m.ReferenceAudio,Tracks=m.Tracks.Select(t=>new{t.SourceKey15,Device=t.Audio,t.Muted940,t.MuteAudioR21,Fx=t.Fx.Audio,t.Fx.AudioShift}),Blocks=m.Blocks.Where(b=>b.Audio).Select(b=>new{b.Track,b.File,b.Start,b.Duration,b.MediaOffset939,b.RawFile,b.RawAudioZero,b.RawDuration,b.Muted940})});}
  internal static string Description(Montage m,int track){var fx=m.PreviewAudio939;if(fx.PreviewAudioMode==1)return "audio désactivé";if(fx.PreviewAudioMode==2)return "audio : "+fx.PreviewAudio.Count(c=>c.Track>=0&&c.Track<m.Tracks.Count&&Engine.HasAudio(m.Tracks[c.Track]))+" piste(s) sélectionnée(s)";int i=Engine.HasAudio(m.Tracks[track])?track:m.ReferenceAudio;return i>=0&&i<m.Tracks.Count?"audio : "+Sources936.Label(m.Tracks[i]):"audio : aucune piste de référence";}
 }
 internal static class CompositionRangeR23 {
  internal static double End(Montage m){return Math.Min(m.Duration,m.EditorEndR9>m.EditorOriginTbo15?m.EditorEndR9:m.Duration);}
  internal static double Start(Montage m,double requested){double lo=m.EditorOriginTbo15,hi=End(m);if(hi<=lo)throw new Exception("Ce bloc n’a pas de durée disponible.");double last=MusicalTimeR11.Time(m,Math.Floor(MusicalTimeR11.Beat(m,Math.Max(lo,hi-1.0/30))*96)/96);return Math.Max(lo,Math.Min(Math.Max(lo,last),requested));}
 }
 public sealed partial class Preview936 {
  Panel inlineTransportR23;FlowLayoutPanel transportButtonsR23;
  void InlineTransportR23(bool compact){if(midiLayoutR11==null)return;if(inlineTransportR23==null){transportButtonsR23=play.Parent as FlowLayoutPanel;if(transportButtonsR23==null)return;inlineTransportR23=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};inlineTransportR23.Resize+=delegate{ArrangeTransportR23();};transportButtonsR23.ControlAdded+=delegate{ArrangeTransportR23();};}
   if(compact){midiLayoutR11.Controls.Remove(seek);midiLayoutR11.Controls.Remove(transportButtonsR23);inlineTransportR23.Controls.Add(transportButtonsR23);inlineTransportR23.Controls.Add(seek);midiLayoutR11.Controls.Add(inlineTransportR23,0,3);midiLayoutR11.RowStyles[2].Height=0;midiLayoutR11.RowStyles[3].Height=36;inlineTransportR23.Visible=true;ArrangeTransportR23();}
   else{inlineTransportR23.Controls.Remove(seek);inlineTransportR23.Controls.Remove(transportButtonsR23);midiLayoutR11.Controls.Remove(inlineTransportR23);midiLayoutR11.Controls.Add(seek,0,2);midiLayoutR11.Controls.Add(transportButtonsR23,0,3);seek.Dock=DockStyle.Fill;transportButtonsR23.Dock=DockStyle.Fill;midiLayoutR11.RowStyles[2].Height=35;midiLayoutR11.RowStyles[3].Height=32;}
  }
  void ArrangeTransportR23(){if(CompositionModeR26)return;if(inlineTransportR23==null||seek.Parent!=inlineTransportR23)return;int width=transportButtonsR23.Controls.Cast<Control>().Where(c=>c.Visible).Sum(c=>c.Width+c.Margin.Horizontal)+4;width=Math.Min(width,Math.Max(70,inlineTransportR23.Width-90));transportButtonsR23.Dock=DockStyle.None;transportButtonsR23.SetBounds(0,2,width,32);seek.Dock=DockStyle.None;seek.SetBounds(width,0,Math.Max(1,inlineTransportR23.Width-width),35);}
  internal void AddCompositionCommandR23(Button button){transportButtonsR23.Controls.Add(button);ArrangeTransportR23();}
 }
}

