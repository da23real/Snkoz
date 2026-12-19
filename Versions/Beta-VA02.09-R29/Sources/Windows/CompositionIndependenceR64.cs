using System;using System.Linq;using System.Collections.Generic;
namespace Synkoz {
 public sealed partial class Montage {public bool DetachedCompositionR64;}
 public sealed partial class GraphNode15 {public bool DetachedSourceR64;public List<GraphEvent15> CompositionEventsR64;[System.Web.Script.Serialization.ScriptIgnore]public List<GraphEvent15> FrozenInputR64;}
 internal static class CompositionIndependenceR64 {
  internal static bool IsSource(Montage m,int track){return m.DetachedCompositionR64&&m.Blocks.Any(b=>b.Track==track&&b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.Id==m.StudioModuleR49));}
  internal static void Isolate(TrackFx936 fx,string id,Montage m,int track){var n=fx.Graph15.Nodes.First(x=>x.Id==id);n.MutedR4=false;n.DetachedSourceR64=false;n.ConditionR20=new ConditionSettingsR20();m.Tracks[track].Muted940=false;m.Tracks[track].MuteVideoR21=false;}
 }
 internal static partial class CompositionExportR62 {
  internal static MediaBlock Native(Montage m,CompositionSettingsR21 settings){
   if(!Virgin(m))throw new InvalidOperationException("Le montage est déjà découpé ou modifié.");
   var source=m.Blocks.FirstOrDefault(b=>b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.Id==m.StudioModuleR49));
   if(source==null)throw new InvalidOperationException("Composition générale absente.");
   var original=source.Fx939.Graph15.Nodes.First(n=>n.Id==m.StudioModuleR49);
   var fx=UiR2.Copy(source.Fx939);var node=fx.Graph15.Nodes.First(n=>n.Id==m.StudioModuleR49);node.CompositionR21=UiR2.Copy(settings);node.MutedR4=false;node.DetachedSourceR64=false;
   var projection=MidiProjection942.Build(m);using(var run=new GraphRun15(fx,projection)){node.CompositionEventsR64=run.Events(node.Id).Select(e=>e.Copy()).ToList();}
   var target=m.Blocks.FirstOrDefault(b=>b!=source&&m.Tracks[b.Track].MontageTbo15&&b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.All(n=>n.Kind==GraphKind15.Output)&&Math.Abs(b.Start)<.000001&&Math.Abs(b.Duration-m.Duration)<.001);
   if(target==null)target=source;
   target.Fx939=fx;target.Video=true;target.TransparentR7=true;target.Muted940=false;var t=m.Tracks[target.Track];t.Muted940=false;t.MuteVideoR21=false;t.Fx=UiR2.Copy(fx);t.ShortName="Montage";if(t.Video!=null)t.Video.Name="Montage";
   int column=0;foreach(var n in fx.Graph15.Nodes.OrderBy(n=>n.Kind==GraphKind15.Trigger?0:n.Kind==GraphKind15.Output?2:1)){n.X=50+column++*280;n.Y=120;}
   if(target!=source){int previous=source.Track;m.Blocks.Remove(source);if(!m.Blocks.Any(b=>b.Track==previous)){m.Tracks.RemoveAt(previous);foreach(var block in m.Blocks)if(block.Track>previous)block.Track--;if(m.ReferenceAudio==previous)m.ReferenceAudio=-1;else if(m.ReferenceAudio>previous)m.ReferenceAudio--;m.PreviewAudio939.PreviewAudio.RemoveAll(a=>a.Track==previous);foreach(var choice in m.PreviewAudio939.PreviewAudio)if(choice.Track>previous)choice.Track--;}}
   m.DetachedCompositionR64=false;m.MasterCompositionR60=false;m.MontageEditedR62=true;OrderR5.Ensure(m);m.Save();return target;
  }
 }
}



