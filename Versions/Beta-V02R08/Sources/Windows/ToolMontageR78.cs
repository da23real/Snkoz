using System;using System.Linq;
namespace Synkoz {
 public sealed partial class MediaBlock {public string ReplacesCompositionR78;}
 public sealed partial class Montage {public bool ToolCompositionDetachedR78;}
 internal static class ToolMontageR78 {
  internal static bool HiddenSource(Montage model,int track,double time){if(CompositionIndependenceR64.IsSource(model,track))return true;var source=model.Blocks.FirstOrDefault(b=>b.Track==track&&b.Fx939!=null&&b.Fx939.Graph15!=null&&b.Fx939.Graph15.Nodes.Any(n=>n.Id==model.StudioModuleR49));return source!=null&&model.Blocks.Any(b=>b.ReplacesCompositionR78==model.StudioModuleR49&&time>=b.Start&&time<b.Start+b.Duration&&!b.Muted940&&!Mute940.VideoR21(model,b.Track,time));}
 }
}
