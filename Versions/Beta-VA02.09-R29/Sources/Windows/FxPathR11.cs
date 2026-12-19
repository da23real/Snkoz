using System;
using System.IO;
using System.Linq;

namespace Synkoz {
 internal static class FxPathR11 {
  internal static bool FastAllowed(Montage m,int track,string output){
   if(m==null||track<0||track>=m.Tracks.Count)return false;
   if(!Path.GetExtension(output).Equals(".mp4",StringComparison.OrdinalIgnoreCase))return false;
   var t=m.Tracks[track];if(t.Video==null||t.Fx==null)return false;
   if(t.Video.TextSource!=null&&t.Video.TextSource.Length>0)return false;
   if(t.Fx.Graphic||t.Fx.Graph15!=null||OrientationR2.Degrees(t)!=0||t.Fx.MirrorX939||t.Fx.MirrorY939)return false;
   if(t.Fx.Effects!=null&&t.Fx.Effects.Any(e=>e!=null&&e.Enabled))return false;
   foreach(var b in m.Blocks.Where(b=>b.Track==track)){
    if(b.TransitionR34!=null)return false;
    var fx=b.Fx939;if(fx==null)continue;
    if(fx.Graphic||fx.Graph15!=null||((fx.Rotation%360)+360)%360!=0||fx.MirrorX939||fx.MirrorY939||fx.Effects!=null&&fx.Effects.Any(e=>e!=null&&e.Enabled))return false;
   }
   return true;
  }
 }
}
